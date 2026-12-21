using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class AdRewardEarnedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly string _placement;

        public AdRewardEarnedEvent(PlayerSnapshot snapshot, string placement)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _placement = placement;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["placement"] = _placement;

            reporter.ReportDesignEvent("ad_reward_earned", data);
        }
    }
}
