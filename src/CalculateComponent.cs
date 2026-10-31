using System;
using System.Threading.Tasks;
using Grasshopper.Kernel;
using Rhino;

namespace GeoHopper
{
    /// <summary>Explicit asynchronous solver action for the current prepared build receipt.</summary>
    public sealed class CalculateComponent : DefinitionComponent
    {
        private bool busy;
        private ActionAutomation automation;
        /// <summary>Creates the shared action scheduler on first use.</summary>
        private ActionAutomation Automation { get { return automation??(automation=new ActionAutomation(this)); } }
        private string status="Ready.",resultKey="";
        private CalculationResult result;
        /// <summary>Creates the calculation component without initiating any work.</summary>
        public CalculateComponent():base("Calculate","Calculate","Calculates prepared dry phases one at a time and verifies native result codes.","Analysis") {}
        /// <inheritdoc/>
        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddGenericParameter("Built model","Built","Current analysis receipt from Build Model",GH_ParamAccess.item);
            p.AddGenericParameter("Connection","Connection","Same connection used to build the model",GH_ParamAccess.item);
            p.AddBooleanParameter("Calculate","Calculate","Button: calculate the current prepared phases",GH_ParamAccess.item,false);
            p.AddBooleanParameter("Open Output","Output","Open Output immediately after calculation. Result readers may open it independently; the managed project is released before the next build or calculation",GH_ParamAccess.item,true);
            p.AddIntegerParameter("Timeout [min]","Timeout","Maximum time per server request; no automatic retry",GH_ParamAccess.item,30);
            p.AddTextParameter("Mode","Mode","Manual: button. Automatic: complete changed inputs synchronously; button ignored. Rhino may be unresponsive.",GH_ParamAccess.item,"Manual");
            p[5].Optional=true;
        }
        /// <inheritdoc/>
        protected override void RegisterOutputParams(GH_OutputParamManager p)
        {
            p.AddBooleanParameter("Success","Success","Every phase completed with native result code 1",GH_ParamAccess.item);
            p.AddTextParameter("Info","Info","Progress and completion summary",GH_ParamAccess.item);
            p.AddTextParameter("Phase status","Phases","Per-phase OK or failure log",GH_ParamAccess.list);
            p.AddTextParameter("Project file","Project","Prepared/calculated project path; inspect phase status for success",GH_ParamAccess.item);
            p.AddTextParameter("Error","Error","English diagnostic; empty on success",GH_ParamAccess.item);
            p.AddGenericParameter("Calculated model","Calculated","Transient successful solve receipt for Read Results",GH_ParamAccess.item);
        }
        /// <inheritdoc/>
        protected override void SolveInstance(IGH_DataAccess d)
        {
            try
            {
                bool trigger=false,output=true; int timeout=30; d.GetData(2,ref trigger);
                string mode="Manual"; d.GetData(5,ref mode);
                bool automatic=BuildTrigger.IsAutomatic(mode);
                var receipt=Read<BuildReceipt>(d,0); var connection=Read<ConnectionData>(d,1);
                if(!d.GetData(3,ref output)||!d.GetData(4,ref timeout)) return;
                if(timeout<1||timeout>180) throw new ArgumentException("Timeout must be 1 to 180 minutes.");
                string key=receipt.RunId+"|"+connection.Fingerprint+"|"+timeout+"|"+output;
                if(automatic && result!=null && result.Success && result.Receipt!=null && !ModelBuilder.IsCurrent(result.Receipt,connection))
                    Automation.ForgetSuperseded();
                if(Automation.Observe(mode,key,trigger,busy,connection.Port,ModelBuilder.IsCurrent(receipt,connection)))
                {
                    if(automatic)
                    {
                        result=null; resultKey="";
                        result=SynchronousEvaluation.Run(()=>ModelBuilder.CalculateAsync(receipt,connection,timeout,output,message=>{},true));
                        resultKey=key;
                        Automation.CompleteSynchronous(result.Deferred);
                    }
                    else
                    {
                        var doc=OnPingDocument(); if(doc==null) return;
                        int token=Automation.Lifetime;
                        busy=true; result=null; status="Starting calculation...";
                        Task.Run(async delegate
                        {
                            Action<string> progress=message=>RhinoApp.InvokeOnUiThread((Action)delegate
                            {
                                if(!Automation.Current(doc,token)) return;
                                status=message; Automation.Schedule(20);
                            });
                            var completed=await ModelBuilder.CalculateAsync(receipt,connection,timeout,output,progress,automatic).ConfigureAwait(false);
                            RhinoApp.InvokeOnUiThread((Action)delegate
                            {
                                busy=false; if(!Automation.Current(doc,token)) { result=null; Automation.Schedule(1); return; }
                                result=completed.Deferred&&automatic?null:completed; resultKey=key;
                                Automation.Complete(completed.Deferred&&automatic);
                            });
                        });
                    }
                }
                bool valid=!busy&&result!=null&&key==resultKey&&(!result.Success||ModelBuilder.IsCurrent(receipt,connection));
                string error=Automation.PauseError.Length>0?Automation.PauseError:valid?result.Error:"";
                d.SetData(0,valid&&result.Success);
                d.SetData(1,busy?status:Automation.PauseError.Length>0?Automation.Idle("Calculate "):valid?result.Summary:Automation.Idle("Calculate"));
                if(valid) d.SetDataList(2,result.PhaseStatus);
                d.SetData(3,valid?result.ProjectFile:""); d.SetData(4,error);
                if(valid&&result.Success&&result.Receipt!=null) d.SetData(5,new DefinitionGoo<CalculationReceipt>(result.Receipt));
                Message=Automation.Prefix+(Automation.PauseError.Length>0?"Paused":busy?"Calculating...":valid&&result.Success?"Calculated":valid?"Failed":"Ready");
                if(!String.IsNullOrEmpty(error)) AddRuntimeMessage(GH_RuntimeMessageLevel.Error,error);
            } catch(Exception ex) { Automation.Invalidate(); Report(ex); }
        }
        /// <summary>Invalidates delayed callbacks on removal; submitted native work may finish.</summary>
        public override void RemovedFromDocument(GH_Document document)
        {
            Automation.Remove(); result=null; base.RemovedFromDocument(document);
        }
        /// <inheritdoc/>
        public override Guid ComponentGuid { get { return new Guid("84a71ed2-4b66-4ce5-972f-c35bab71ed10"); } }
    }
}
