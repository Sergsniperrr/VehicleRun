using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class BoxPurchaseFailedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly int _rank;
        private readonly string _reason;

        public BoxPurchaseFailedEvent(PlayerSnapshot snapshot, int rank, string reason)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _rank = rank;
            _reason = reason;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["rank"] = _rank.ToString();
            data["reason"] = _reason;

            reporter.ReportDesignEvent("box_buy_failed", data);
        }
    }
}
