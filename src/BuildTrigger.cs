using System;

namespace GeoHopper
{
    /// <summary>UI-thread-only trigger policy; stores no model data and never performs server writes.</summary>
    internal sealed class BuildTrigger
    {
        internal const int DelayMilliseconds=500;
        private bool automatic, previousButton;
        private string observedKey, attemptedKey, runningKey;
        private long changedAt;
        internal bool Start { get; private set; }
        internal bool Paused { get; private set; }
        internal int WaitMilliseconds { get; private set; }

        /// <summary>Validates the explicit mode without interpreting an absent button as automatic.</summary>
        internal static bool IsAutomatic(string mode)
        {
            if(String.Equals((mode??"").Trim(),"Manual",StringComparison.OrdinalIgnoreCase)) return false;
            if(String.Equals((mode??"").Trim(),"Automatic",StringComparison.OrdinalIgnoreCase)) return true;
            throw new ArgumentException("Mode must be Manual or Automatic.");
        }

        /// <summary>
        /// Observes current valid inputs using a monotonic millisecond clock. A start is consumed
        /// before execution, including failed attempts. Busy observations replace the pending key.
        /// </summary>
        internal void Observe(bool auto, string key, bool button, bool busy, long now)
        {
            Start=false; WaitMilliseconds=0;
            bool rising=button&&!previousButton;
            previousButton=button;
            if(auto!=automatic)
            {
                automatic=auto; observedKey=null; Paused=false;
                // Entering Automatic evaluates once, unless that same snapshot is already running.
                if(auto) attemptedKey=busy?runningKey:null;
            }
            if(key!=observedKey) { observedKey=key; changedAt=now; }
            if(busy || (auto && Paused)) return;
            if(!auto) Start=rising;
            else if(key!=attemptedKey)
            {
                long remaining=DelayMilliseconds-(now-changedAt);
                if(remaining>0) WaitMilliseconds=(int)Math.Min(DelayMilliseconds,remaining);
                else Start=true;
            }
            if(Start) { attemptedKey=key; runningKey=key; }
        }

        /// <summary>Allows one explicit retry after contention or a connection-wide rearm.</summary>
        internal void Retry() { attemptedKey=null; Paused=false; Start=false; }

        /// <summary>Stops automatic follow-up after failure until an explicit mode change.</summary>
        internal void PauseAfterFailure() { Paused=true; Start=false; WaitMilliseconds=0; }

        /// <summary>Forgets pending changes after invalid inputs or document removal; retains attempted-key protection.</summary>
        internal void Invalidate()
        {
            observedKey=null; Start=false; WaitMilliseconds=0;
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
