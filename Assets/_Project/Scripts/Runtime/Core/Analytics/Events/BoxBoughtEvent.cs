using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class BoxBoughtEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly int _rank;
        private readonly long _price;
        private readonly string _source;

        public BoxBoughtEvent(PlayerSnapshot snapshot, int rank, long price, string source)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _rank = rank;
            _price = price;
            _source = source;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["rank"] = _rank.ToString();
            data["price"] = _price.ToString();
            data["source"] = _source;

            reporter.ReportDesignEvent("box_bought", data);
        }
    }
}
