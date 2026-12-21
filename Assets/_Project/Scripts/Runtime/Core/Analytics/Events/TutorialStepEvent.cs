using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class TutorialStepEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly int _step;
        private readonly string _stepName;

        public TutorialStepEvent(PlayerSnapshot snapshot, int step, string stepName)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _step = step;
            _stepName = stepName;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["step"] = _step.ToString();

            reporter.ReportDesignEvent("tutorial_" + _step + "_" + _stepName, data);
        }
    }
}
