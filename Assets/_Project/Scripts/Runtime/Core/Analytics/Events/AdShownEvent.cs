using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class AdShownEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly string _format;
        private readonly string _placement;

        public AdShownEvent(PlayerSnapshot snapshot, string format, string placement)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _format = format;
            _placement = placement;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["format"] = _format;
            data["placement"] = _placement;

            reporter.ReportDesignEvent("ad_shown", data);
        }
    }
}
