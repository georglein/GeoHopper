using System;

namespace GeoHopper
{
    /// <summary>UI-thread trigger policy: manual rising edges or immediate changed-input evaluation.</summary>
    internal sealed class BuildTrigger
    {
        private bool automatic,previousButton;
        private string attemptedKey,runningKey;
        internal bool Start { get; private set; }
        /// <summary>Validates the two explicit execution modes.</summary>
        internal static bool IsAutomatic(string mode)
        {
            if(String.Equals((mode??"").Trim(),"Manual",StringComparison.OrdinalIgnoreCase)) return false;
            if(String.Equals((mode??"").Trim(),"Automatic",StringComparison.OrdinalIgnoreCase)) return true;
            throw new ArgumentException("Mode must be Manual or Automatic.");
        }
        /// <summary>Consumes one attempt immediately; no debounce, timer or pending-variant queue.</summary>
        internal void Observe(bool auto,string key,bool button,bool busy)
        {
            Start=false;
            bool rising=button&&!previousButton; previousButton=button;
            if(auto!=automatic)
            {
                automatic=auto;
                if(auto) attemptedKey=busy?runningKey:null;
            }
            if(busy) return;
            Start=auto?key!=attemptedKey:rising;
            if(Start) { attemptedKey=key; runningKey=key; }
        }
        /// <summary>Allows explicit recovery or retry of an attempt rejected before execution.</summary>
        internal void Retry() { attemptedKey=null; Start=false; }
        /// <summary>Clears the transient start flag without silently retrying failed work.</summary>
        internal void Invalidate() { Start=false; }
    }

    /// <summary>Completes an asynchronous adapter operation before returning to Grasshopper.</summary>
    internal static class SynchronousEvaluation
    {
        /// <summary>
        /// Runs adapter work without the caller's synchronization context and blocks until completion.
        /// The operation must not access Rhino/GH or dispatch UI callbacks. Native HTTP timeouts still apply.
        /// </summary>
        internal static T Run<T>(Func<System.Threading.Tasks.Task<T>> operation)
        {
            return System.Threading.Tasks.Task.Run(operation).GetAwaiter().GetResult();
        }
    }
}

namespace GeoHopper
{
    /// <summary>Process-local exclusive port access and shared automatic pause, independent of Rhino.</summary>
    internal static class PortJobs
    {
        /// <summary>Mutable state protected by the registry lock.</summary>
        private sealed class State
        {
            internal bool Busy;
            internal string Error="";
            internal int Epoch;
        }
        private static readonly object Sync=new object();
        private static readonly System.Collections.Generic.Dictionary<int,State> States=
            new System.Collections.Generic.Dictionary<int,State>();
        /// <summary>Gets a state while the caller holds Sync.</summary>
        private static State Get(int port)
        {
            State state;
            if(!States.TryGetValue(port,out state)) { state=new State(); States.Add(port,state); }
            return state;
        }
        /// <summary>Atomically reserves an idle port; automatic work cannot bypass a failure pause.</summary>
        internal static bool TryEnter(int port,bool automatic)
        {
            lock(Sync)
            {
                var s=Get(port);
                if(s.Busy || (automatic && s.Error.Length>0)) return false;
                if(!automatic && s.Error.Length>0) { s.Error=""; s.Epoch++; }
                s.Busy=true; return true;
            }
        }
        /// <summary>Records failure before releasing the port, closing the follow-up race.</summary>
        internal static void Exit(int port,string error)
        {
            lock(Sync) { var s=Get(port); if(!String.IsNullOrEmpty(error)) s.Error=error; s.Busy=false; }
        }
        /// <summary>Reports occupation by any build, solve or result read.</summary>
        internal static bool Busy(int port) { lock(Sync) return Get(port).Busy; }
        /// <summary>Returns the sanitized failure that pauses automatic work on this port.</summary>
        internal static string Error(int port) { lock(Sync) return Get(port).Error; }
        /// <summary>Returns the explicit recovery generation.</summary>
        internal static int Epoch(int port) { lock(Sync) return Get(port).Epoch; }
        /// <summary>Explicitly resumes an idle port after the user inspected PLAXIS.</summary>
        internal static void Rearm(int port)
        {
            lock(Sync) { var s=Get(port); if(!s.Busy && s.Error.Length>0) { s.Error=""; s.Epoch++; } }
        }
    }
}
