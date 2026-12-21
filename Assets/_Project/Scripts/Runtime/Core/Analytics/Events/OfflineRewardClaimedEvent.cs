using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class OfflineRewardClaimedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly long _coins;

        public OfflineRewardClaimedEvent(PlayerSnapshot snapshot, long coins)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _coins = coins;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["reward"] = _coins.ToString();

            reporter.ReportDesignEvent("offline_claimed", data);
        }
    }
}
