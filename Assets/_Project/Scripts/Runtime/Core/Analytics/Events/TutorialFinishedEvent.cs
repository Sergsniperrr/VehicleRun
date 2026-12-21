using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class TutorialFinishedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly int _lastStep;
        private readonly bool _isSkipped;

        public TutorialFinishedEvent(PlayerSnapshot snapshot, int lastStep, bool isSkipped)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _lastStep = lastStep;
            _isSkipped = isSkipped;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["last_step"] = _lastStep.ToString();
            data["skipped"] = _isSkipped ? "true" : "false";

            reporter.ReportDesignEvent("tutorial_done", data);
        }
    }
}
