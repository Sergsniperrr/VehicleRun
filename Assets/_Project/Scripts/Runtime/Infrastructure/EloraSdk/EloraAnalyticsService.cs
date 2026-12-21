using System;
using System.Collections.Generic;
using System.Text;
using _Project.Core.Analytics;
using Elora.SDK;
using UnityEngine;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraAnalyticsService : IAnalyticsService, IAnalyticsReporter
    {
        private const string LogPrefix = "[Analytics] ";

        private readonly IAnalyticsTracker _tracker;

        public EloraAnalyticsService(IAnalyticsTracker tracker)
        {
            _tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
        }

        public void ReportEvent(IAnalyticsEvent analyticsEvent)
        {
            if (analyticsEvent == null)
            {
                throw new ArgumentNullException(nameof(analyticsEvent));
            }

            analyticsEvent.Report(this);
        }

        public void ReportDesignEvent(string eventName)
        {
            Debug.Log(LogPrefix + eventName);
            _tracker.Track(eventName);
        }

        public void ReportDesignEvent(string eventName, Dictionary<string, string> eventData)
        {
            Debug.Log(LogPrefix + eventName + " " + Describe(eventData));
            _tracker.Track(eventName, eventData);
        }

        public void ReportGameReady()
        {
            EloraSDK.GameEvents.GameReady();
        }

        public void ReportGameplayStart()
        {
            EloraSDK.GameEvents.GameplayStarted();
        }

        public void ReportGameplayStop()
        {
            EloraSDK.GameEvents.GameplayStopped();
        }

        private string Describe(Dictionary<string, string> eventData)
        {
            if (eventData == null || eventData.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();

            foreach (KeyValuePair<string, string> pair in eventData)
            {
                if (builder.Length > 0)
                {
                    builder.Append(", ");
                }

                builder.Append(pair.Key);
                builder.Append('=');
                builder.Append(pair.Value);
            }

            return builder.ToString();
        }
    }
}
