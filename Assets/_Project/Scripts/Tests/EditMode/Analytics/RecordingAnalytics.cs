using System.Collections.Generic;
using _Project.Core.Analytics;

namespace _Project.Tests.EditMode.Analytics
{
    public class RecordingAnalytics : IAnalyticsService, IAnalyticsReporter
    {
        private readonly List<string> _names = new List<string>();
        private readonly List<Dictionary<string, string>> _payloads = new List<Dictionary<string, string>>();

        public IReadOnlyList<string> Names => _names;

        public void ReportEvent(IAnalyticsEvent analyticsEvent)
        {
            analyticsEvent.Report(this);
        }

        public void ReportDesignEvent(string eventName)
        {
            _names.Add(eventName);
            _payloads.Add(new Dictionary<string, string>());
        }

        public void ReportDesignEvent(string eventName, Dictionary<string, string> eventData)
        {
            _names.Add(eventName);
            _payloads.Add(new Dictionary<string, string>(eventData));
        }

        public void ReportGameReady()
        {
        }

        public void ReportGameplayStart()
        {
        }

        public void ReportGameplayStop()
        {
        }

        public bool Contains(string eventName)
        {
            return _names.Contains(eventName);
        }

        public Dictionary<string, string> GetData(string eventName)
        {
            int index = _names.LastIndexOf(eventName);

            if (index < 0)
            {
                return null;
            }

            return _payloads[index];
        }

        public void Clear()
        {
            _names.Clear();
            _payloads.Clear();
        }
    }
}
