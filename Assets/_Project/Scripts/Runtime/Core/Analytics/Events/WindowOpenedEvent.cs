using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class WindowOpenedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly string _window;

        public WindowOpenedEvent(PlayerSnapshot snapshot, string window)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _window = window;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["window"] = _window;

            reporter.ReportDesignEvent("window_opened", data);
        }
    }
}
