using System;
using System.Collections.Generic;
using System.Drawing;
using Grasshopper.Kernel;
using Rhino;
using Rhino.Geometry;

namespace GeoHopper
{
    /// <summary>Shared schematic preview for load definitions, independent of phase activation and PLAXIS.</summary>
    public abstract class LoadPreviewComponent : DefinitionComponent
    {
        private readonly List<Line> glyphs=new List<Line>();
        /// <summary>Creates a load component whose preview follows standard Grasshopper visibility controls.</summary>
        protected LoadPreviewComponent(string name,string nickname,string description,string category)
            :base(name,nickname,description,category) {}
        /// <summary>Checks document units and returns the conversion from Rhino coordinates to metres.</summary>
        internal static double MetreScale()
        {
            var doc=RhinoDoc.ActiveDoc;
            if(doc==null || doc.ModelUnitSystem==UnitSystem.None || doc.ModelUnitSystem==UnitSystem.CustomUnits)
                throw new ArgumentException("Set a supported Rhino document unit system.");
            double scale=RhinoMath.UnitScale(doc.ModelUnitSystem,UnitSystem.Meters);
            Rules.Range(scale,1e-12,1e12,"Rhino-to-metre scale");
            return scale;
        }
        /// <summary>Converts validated glyphs to document units before adding one list/tree iteration's preview.</summary>
        internal void Preview(LoadData load,double length)
        {
            double scale=MetreScale();
            var next=new List<Line>();
            foreach(var segment in LoadGlyphs.Create(load,length))
                next.Add(new Line(new Point3d(segment.A.X/scale,segment.A.Y/scale,0),new Point3d(segment.B.X/scale,segment.B.Y/scale,0)));
            glyphs.AddRange(next);
        }
        /// <inheritdoc/>
        protected override void BeforeSolveInstance() { glyphs.Clear(); }
        /// <inheritdoc/>
        public override bool IsPreviewCapable { get { return true; } }
        /// <inheritdoc/>
        public override BoundingBox ClippingBox
        {
            get { var box=BoundingBox.Empty; foreach(var line in glyphs) { box.Union(line.From); box.Union(line.To); } return box; }
        }
        /// <inheritdoc/>
        public override void DrawViewportWires(IGH_PreviewArgs args)
        {
            if(Hidden || Locked) return;
            var colour=Attributes.Selected?Color.LimeGreen:Color.FromArgb(220,160,30);
            foreach(var line in glyphs) args.Display.DrawLine(line,colour,2);
        }
    }

    /// <summary>Concentrated plane-strain force on a region or plate, sharing the Model.Loads pipeline.</summary>
    public sealed class PointLoadComponent : LoadPreviewComponent
    {
        /// <summary>Creates an XY force editor; no moment or dynamic multiplier is introduced.</summary>
        public PointLoadComponent():base("Point Load","Point Load","Concentrated force per out-of-plane metre. Preview is schematic and does not show phase activation.","Loads") {}
        /// <inheritdoc/>
        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddTextParameter("ID","ID","Unique ID across point and line loads",GH_ParamAccess.item,"PointLoad");
            p.AddPointParameter("Point","Point","Load application point in World XY, Rhino document units",GH_ParamAccess.item);
            p.AddTextParameter("Host","Host","Region or plate ID; the host must be active in every phase activating this load",GH_ParamAccess.item,"Wall");
            p.AddNumberParameter("Fx [N/m]","Fx","Horizontal force per metre out of plane; positive is right",GH_ParamAccess.item,0);
            p.AddNumberParameter("Fy [N/m]","Fy","Vertical force per metre out of plane; negative is down",GH_ParamAccess.item,-10000);
            p.AddTextParameter("Host type","Type","Region: point in/on region; Plate: point on plate",GH_ParamAccess.item,"Region"); p[5].Optional=true;
            p.AddNumberParameter("Preview size [m]","Size","Schematic arrow length in metres; display only, independent of load magnitude",GH_ParamAccess.item,.75); p[6].Optional=true;
        }
        /// <inheritdoc/>
        protected override void RegisterOutputParams(GH_OutputParamManager p)
        { p.AddGenericParameter("Load","Load","Connect with line loads to Model.Loads; activate its ID through Phase.Loads",GH_ParamAccess.item); }
        /// <inheritdoc/>
        protected override void SolveInstance(IGH_DataAccess d)
        {
            try
            {
                string id="",host="",type="Region"; var point=Point3d.Unset; double fx=0,fy=0,size=.75;
                if(!d.GetData(0,ref id)||!d.GetData(1,ref point)||!d.GetData(2,ref host)||!d.GetData(3,ref fx)||!d.GetData(4,ref fy)) return;
                d.GetData(5,ref type); d.GetData(6,ref size);
                type=type.Trim();
                bool plate=String.Equals(type,"Plate",StringComparison.OrdinalIgnoreCase);
                if(!plate && !String.Equals(type,"Region",StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Host type must be Region or Plate.");
                if(!point.IsValid) throw new ArgumentException("Provide a finite World XY point.");
                double scale=MetreScale();
                Rules.Range(point.Z*scale,-Rules.Tolerance,Rules.Tolerance,"Point Z [m]; use World XY");
                var load=new LoadData(id,new XY(point.X*scale,point.Y*scale),host,fx,fy,plate);
                Preview(load,size);
                d.SetData(0,new DefinitionGoo<LoadData>(load));
            } catch(Exception ex) { Report(ex); }
        }
        /// <inheritdoc/>
        public override Guid ComponentGuid { get { return new Guid("ea4995a5-1df8-40be-a664-a98cb9ab2b60"); } }
    }
}
