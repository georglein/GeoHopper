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

        /// <summary>Stops automatic follow-up after failure until an explicit mode change.</summary>
        internal void PauseAfterFailure() { Paused=true; Start=false; WaitMilliseconds=0; }

        /// <summary>Forgets pending changes after invalid inputs or document removal; retains attempted-key protection.</summary>
        internal void Invalidate()
        {
            observedKey=null; Start=false; WaitMilliseconds=0;
        }
    }
}
