using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class TurboStartedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;

        public TurboStartedEvent(PlayerSnapshot snapshot)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();

            reporter.ReportDesignEvent("turbo_started", data);
        }
    }
}
