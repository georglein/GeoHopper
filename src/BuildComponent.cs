using System;
using System.IO;
using System.Threading.Tasks;
using Grasshopper.Kernel;
using Rhino;

namespace GeoHopper
{
    /// <summary>Explicit asynchronous transfer action, with optional mesh and phase preparation.</summary>
    public sealed class BuildComponent : DefinitionComponent
    {
        private bool busy;
        private ActionAutomation automation;
        /// <summary>Creates the shared action scheduler on first use.</summary>
        private ActionAutomation Automation { get { return automation??(automation=new ActionAutomation(this)); } }
        private string currentStatus="Ready.", resultKey="";
        private BuildResult result;
        /// <summary>Creates the model transfer component with explicit run-folder and button inputs.</summary>
        public BuildComponent():base("Build Model","Build","Rebuilds a marked project. With analysis inputs, prepares mesh and phases; Calculate runs the solver separately.","Model") {}
        /// <inheritdoc/>
        protected override void RegisterInputParams(GH_InputParamManager p)
        {
            p.AddGenericParameter("Model","Model","Validated Model output",GH_ParamAccess.item);
            p.AddGenericParameter("Connection","Connection","Connection settings from GeoHopper Connection",GH_ParamAccess.item);
            p.AddTextParameter("Folder","Folder","Absolute folder for saved models",GH_ParamAccess.item,
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"GeoHopper","Runs"));
            p.AddBooleanParameter("Build","Build","Button: rebuild the marked project once; no pre-build backup",GH_ParamAccess.item,false);
            p.AddTextParameter("Save mode","Save mode","New file: unique run path. Replace file: overwrite the fixed target without backup.",GH_ParamAccess.item,"New file");
            p[4].Optional=true;
            p.AddTextParameter("Base filename","Filename","Filename only, optional .p2dx extension. Empty uses Model ID.",GH_ParamAccess.item,"");
            p[5].Optional=true;
            p.AddTextParameter("Mode","Mode","Manual: Build button. Automatic: synchronously build changed valid inputs; button ignored. Rhino may be unresponsive during evaluation.",GH_ParamAccess.item,"Manual");
            p[6].Optional=true;
        }
        /// <inheritdoc/>
        protected override void RegisterOutputParams(GH_OutputParamManager p)
        {
            p.AddBooleanParameter("Success","Success","Last build succeeded for these exact inputs",GH_ParamAccess.item);
            p.AddTextParameter("Info","Info","Progress, semantic object map or stale-result notice",GH_ParamAccess.item);
            p.AddTextParameter("Project file","Project","Completed PLAXIS model path; empty after failure",GH_ParamAccess.item);
            p.AddTextParameter("Backup file","Backup","Deprecated: always empty; no automatic model backups",GH_ParamAccess.item);
            p.AddTextParameter("Error","Error","English failure diagnostic",GH_ParamAccess.item);
            p.AddGenericParameter("Built model","Built","Transient analysis receipt for Calculate; empty for geometry-only models",GH_ParamAccess.item);
        }
        /// <inheritdoc/>
        protected override void SolveInstance(IGH_DataAccess data)
        {
            try
            {
                bool trigger=false; data.GetData(3,ref trigger);
                string mode="Manual"; data.GetData(6,ref mode);
                bool automatic=BuildTrigger.IsAutomatic(mode);
                var model=Read<ModelData>(data,0); var connection=Read<ConnectionData>(data,1);
                string folder=""; if(!data.GetData(2,ref folder)) return;
                string saveMode="New file", baseFilename="";
                data.GetData(4,ref saveMode); data.GetData(5,ref baseFilename);
                var save=new ModelSaveOptions(saveMode,baseFilename,model.Id);
                string key=Rules.Hash(model.Fingerprint+"|"+connection.Fingerprint+"|"+folder+"|"+save.Mode+"|"+save.BaseFilename);
                if(automatic && result!=null && result.Success && result.Receipt!=null && !ModelBuilder.IsCurrent(result.Receipt,connection))
                    Automation.ForgetSuperseded();
                if(Automation.Observe(mode,key,trigger,busy,connection.Port,true))
                {
                    if(automatic)
                    {
                        result=null; resultKey="";
                        result=SynchronousEvaluation.Run(()=>ModelBuilder.BuildAsync(model,connection,folder,message=>{},save.Mode,save.BaseFilename,true));
                        resultKey=key;
                        Automation.CompleteSynchronous(result.Deferred);
                    }
                    else
                    {
                        var doc=OnPingDocument(); if(doc==null) return;
                        int jobLifetime=Automation.Lifetime;
                        busy=true; result=null; currentStatus="Starting build...";
                        Task.Run(async delegate
                        {
                            Action<string> progress=message=>RhinoApp.InvokeOnUiThread((Action)delegate
                            {
                                if(!Automation.Current(doc,jobLifetime)) return;
                                currentStatus=message;
                                Automation.Schedule(20);
                            });
                            var completed=await ModelBuilder.BuildAsync(model,connection,folder,progress,save.Mode,save.BaseFilename,automatic).ConfigureAwait(false);
                            RhinoApp.InvokeOnUiThread((Action)delegate
                            {
                                busy=false;
                                if(!Automation.Current(doc,jobLifetime))
                                {
                                    result=null;
                                    var attached=OnPingDocument(); if(attached!=null) Automation.Schedule(1);
                                    return;
                                }
                                result=completed.Deferred&&automatic?null:completed; resultKey=key;
                                Automation.Complete(completed.Deferred&&automatic);
                            });
                        });
                    }
                }
                bool valid=!busy&&result!=null&&resultKey==key&&(result.Receipt==null||ModelBuilder.IsCurrent(result.Receipt,connection));
                bool paused=Automation.PauseError.Length>0;
                string pauseInfo="Automatic paused after a failed job on this connection. Inspect PLAXIS, then switch to Manual and back to Automatic to retry.";
                string error=paused?Automation.PauseError:valid?result.Error:"";
                data.SetData(0,valid&&result.Success);
                data.SetData(1,busy?currentStatus:paused?pauseInfo:valid?result.Summary:(automatic?"Automatic: current inputs already evaluated.":"Manual: press Build."));
                data.SetData(2,valid?result.ProjectFile:""); data.SetData(3,valid?result.BackupFile:""); data.SetData(4,error);
                if(valid&&result.Success&&result.Receipt!=null) data.SetData(5,new DefinitionGoo<BuildReceipt>(result.Receipt));
                Message=(automatic?"Automatic | ":"Manual | ")+(busy?"Building...":paused?"Paused":valid&&result.Success?"Built":valid?"Failed":"Waiting");
                if(!String.IsNullOrEmpty(error)) AddRuntimeMessage(GH_RuntimeMessageLevel.Error,error);
            } catch(Exception ex) { Automation.Invalidate(); Message="Invalid inputs"; Report(ex); }
        }
        /// <summary>Invalidates pending callbacks on removal; submitted native work may finish.</summary>
        public override void RemovedFromDocument(GH_Document document)
        {
            Automation.Remove(); result=null; base.RemovedFromDocument(document);
        }

        /// <inheritdoc/>
        public override Guid ComponentGuid { get { return new Guid("84a71ed2-4b66-4ce5-972f-c35bab71ed05"); } }
    }
}

