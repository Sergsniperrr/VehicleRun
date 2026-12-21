using System;
using System.Collections.Generic;

namespace _Project.Core.Analytics.Events
{
    public class GameStartedEvent : IAnalyticsEvent
    {
        private readonly PlayerSnapshot _snapshot;
        private readonly bool _isNewPlayer;
        private readonly string _save;

        public GameStartedEvent(PlayerSnapshot snapshot, bool isNewPlayer, string save)
        {
            _snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
            _isNewPlayer = isNewPlayer;
            _save = save;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            Dictionary<string, string> data = _snapshot.ToData();
            data["new_player"] = _isNewPlayer ? "true" : "false";
            data["save"] = _save;

            reporter.ReportDesignEvent("game_start", data);
        }
    }
}
