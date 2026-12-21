using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class MilestoneClaimedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly int _rank;

        public MilestoneClaimedEvent(PlayerSnapshot snapshot, int rank)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _rank = rank;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["rank"] = _rank.ToString();

            reporter.ReportDesignEvent("milestone_claimed", data);
        }
    }
}
