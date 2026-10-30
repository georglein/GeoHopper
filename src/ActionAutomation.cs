using System;
using System.Diagnostics;
using Grasshopper.Kernel;

namespace GeoHopper
{
    /// <summary>Shared GH scheduling policy for existing action components; never performs native calls.</summary>
    internal sealed class ActionAutomation
    {
        private readonly GH_Component owner;
        private readonly BuildTrigger trigger=new BuildTrigger();
        private readonly Stopwatch clock=Stopwatch.StartNew();
        private int lifetime,port,epoch;
        private bool seen,previousAutomatic;
        internal bool Automatic { get; private set; }
        internal string Prefix { get { return Automatic?"Automatic | ":"Manual | "; } }
        internal string PauseError { get { return Automatic?PortJobs.Error(port):""; } }
        internal int Lifetime { get { return lifetime; } }
        /// <summary>Binds the scheduler to one existing component.</summary>
        internal ActionAutomation(GH_Component component) { owner=component; }
        /// <summary>Observes valid inputs; waits for port availability without consuming an automatic attempt.</summary>
        internal bool Observe(string mode,string key,bool button,bool busy,int inputPort,bool current)
        {
            Automatic=BuildTrigger.IsAutomatic(mode); port=inputPort;
            if(seen && Automatic && !previousAutomatic) PortJobs.Rearm(port);
            int nextEpoch=PortJobs.Epoch(port);
            if(nextEpoch!=epoch) { trigger.Retry(); epoch=nextEpoch; }
            previousAutomatic=Automatic; seen=true;
            bool blocked=Automatic && (PauseError.Length>0 || !current);
            bool externalBusy=Automatic && PortJobs.Busy(port);
            trigger.Observe(Automatic,key,button,busy||blocked||externalBusy,clock.ElapsedMilliseconds);
            if(!busy && !blocked && externalBusy) Schedule(200);
            else if(trigger.WaitMilliseconds>0) Schedule(trigger.WaitMilliseconds);
            return trigger.Start;
        }
        /// <summary>Releases an unexecuted attempt after atomic contention; actual failures pause at the adapter.</summary>
        internal void Complete(bool deferred)
        {
            if(deferred) trigger.Retry();
            Schedule(deferred?200:1);
        }
        /// <summary>Produces a clear idle or paused status without hiding the cause.</summary>
        internal string Idle(string action)
        {
            return PauseError.Length>0?"Automatic paused: "+PauseError+
                " Inspect PLAXIS, then switch Manual -> Automatic to resume.":
                Automatic?"Automatic: waiting for current inputs or the PLAXIS connection.":"Manual: press "+action+".";
        }
        /// <summary>Expires the component only while attached to the same document and lifecycle.</summary>
        internal void Schedule(int delay)
        {
            var doc=owner.OnPingDocument(); if(doc==null) return;
            int token=lifetime;
            doc.ScheduleSolution(Math.Max(1,delay),delegate(GH_Document d)
            {
                if(Current(doc,token) && !owner.Locked) owner.ExpireSolution(false);
            });
        }
        /// <summary>Rejects callbacks from a detached or removed component instance.</summary>
        internal bool Current(GH_Document doc,int token) { return owner.OnPingDocument()==doc && lifetime==token; }
        /// <summary>Forgets invalid pending input without automatically retrying a failed snapshot.</summary>
        internal void Invalidate() { trigger.Invalidate(); }
        /// <summary>Invalidates all callbacks when removed; in-flight native work is allowed to finish.</summary>
        internal void Remove() { lifetime++; trigger.Invalidate(); }
    }
}
