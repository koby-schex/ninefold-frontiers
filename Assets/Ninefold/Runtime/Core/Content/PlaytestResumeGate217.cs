namespace Ninefold.Core.Content
{
    /// <summary>
    /// Pure app-lifecycle decision shared by runtime UI and Core regression
    /// tests. No gameplay or saved profile state belongs to this policy.
    /// Unity may report pause/focus in either order; reload only once after
    /// both indicate a usable foreground session.
    /// </summary>
    public static class PlaytestResumeGate217
    {
        public readonly struct Decision
        {
            public readonly bool Suspended;
            public readonly bool Restore;
            public Decision(bool suspended,bool restore)
            {Suspended=suspended;Restore=restore;}
        }

        public static Decision Evaluate(bool previouslySuspended,
            bool paused,bool focused,bool restorePending)
        {
            bool suspended=paused||!focused;
            return new Decision(suspended,
                previouslySuspended&&!suspended&&restorePending);
        }
    }
}
