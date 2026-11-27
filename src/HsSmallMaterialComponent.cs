using System;
using System.Drawing;
using Grasshopper.Kernel;

namespace GeoHopper
{
    /// <summary>Drained HSsmall editor sharing the existing continuum material output contract.</summary>
    public sealed class HsSmallMaterialComponent : DefinitionComponent
    {
        /// <summary>Creates a general material editor; geometry-only transfer is supported in WP1.</summary>
        public HsSmallMaterialComponent():base("Material - HSsmall","HSsmall",
            "Drained HSsmall in SI. K0nc = 1 - sin(phi), POP = 0. WP1: geometry/material transfer only.","Materials") {}
        /// <inheritdoc/>
        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddTextParameter("ID","ID","Unique material identifier",GH_ParamAccess.item,"LabSoil");
            p.AddNumberParameter("E50ref [Pa]","E50","Secant stiffness at reference pressure [Pa]",GH_ParamAccess.item,30000000.0);
            p.AddNumberParameter("Eoedref [Pa]","Eoed","Oedometer stiffness at reference pressure [Pa]",GH_ParamAccess.item,30000000.0);
            p.AddNumberParameter("Eurref [Pa]","Eur","Unloading/reloading stiffness at reference pressure [Pa]",GH_ParamAccess.item,90000000.0);
            p.AddNumberParameter("nuUr","nuUr","Unloading/reloading Poisson ratio [-]",GH_ParamAccess.item,0.2);
            p.AddNumberParameter("Power m","m","Stress dependency exponent [-], supported 0 to 1",GH_ParamAccess.item,0.5);
            p.AddNumberParameter("Reference pressure [Pa]","pRef","Positive reference pressure [Pa]",GH_ParamAccess.item,100000);
            p.AddNumberParameter("G0ref [Pa]","G0","Very-small-strain shear stiffness [Pa]; Gurref <= G0ref <= 10 Gurref",GH_ParamAccess.item,100000000.0);
            p.AddNumberParameter("gamma0.7 [-]","gamma07","Shear strain at approximately 0.722 G0; not percent and not axial strain",GH_ParamAccess.item,0.0001);
            p.AddNumberParameter("Unit weight [N/m3]","gamma","Unsaturated unit weight [N/m3]; zero for the idealized weightless specimen",GH_ParamAccess.item,0);
            p.AddNumberParameter("Saturated weight [N/m3]","gammaSat","Saturated unit weight [N/m3], at least unsaturated weight",GH_ParamAccess.item,0);
            p.AddNumberParameter("Cohesion [Pa]","c","Effective cohesion [Pa]",GH_ParamAccess.item,1000);
            p.AddNumberParameter("Friction [rad]","phi","Effective friction angle [rad]; pi/6 equals 30 degrees",GH_ParamAccess.item,0.5235987755982988);
            p.AddNumberParameter("Dilatancy [rad]","psi","Dilatancy angle [rad], between 0 and phi",GH_ParamAccess.item,0);
            p.AddNumberParameter("Failure ratio","Rf","Failure ratio [-], strictly between 0 and 1",GH_ParamAccess.item,0.9);
            p.AddNumberParameter("OCR","OCR","Overconsolidation ratio [-], at least 1; POP is fixed to zero",GH_ParamAccess.item,1);
            p.AddColourParameter("Colour","Colour","Rhino preview only",GH_ParamAccess.item,Color.FromArgb(163,120,74));
        }
        /// <inheritdoc/>
        protected override void RegisterOutputParams(GH_OutputParamManager p)
        { p.AddGenericParameter("Material","Material","Validated drained HSsmall definition for Region",GH_ParamAccess.item); }
        /// <inheritdoc/>
        protected override void SolveInstance(IGH_DataAccess data)
        {
            try
            {
                string id=""; Color colour=Color.Gray;
                if(!data.GetData(0,ref id)) return;
                var values=new double[15];
                for(int i=0;i<values.Length;i++) if(!data.GetData(i+1,ref values[i])) return;
                if(!data.GetData(16,ref colour)) return;
                var small=new HsSmallData(values[0],values[1],values[2],values[3],values[4],values[5],values[6],values[7],values[13],values[14]);
                var material=new MaterialData(id,small,values[8],values[9],values[10],values[11],values[12],colour.ToArgb());
                data.SetData(0,new DefinitionGoo<MaterialData>(material));
            } catch(Exception ex) { Report(ex); }
        }
        /// <inheritdoc/>
        public override Guid ComponentGuid { get { return new Guid("7bcad175-64c1-40a3-9050-43efc55b136a"); } }
    }
}
