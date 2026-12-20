using System;
using _Project.Core.Platform;
using VContainer.Unity;

namespace _Project.Features.Offline
{
    public class OfflinePauseWatcher : IStartable, IDisposable
    {
        private readonly IPlatformPause _pause;
        private readonly OfflineIncome _offline;

        public OfflinePauseWatcher(IPlatformPause pause, OfflineIncome offline)
        {
            _pause = pause ?? throw new ArgumentNullException(nameof(pause));
            _offline = offline ?? throw new ArgumentNullException(nameof(offline));
        }

        public void Start()
        {
            _pause.AwayChanged += OnAwayChanged;
        }

        public void Dispose()
        {
            _pause.AwayChanged -= OnAwayChanged;
        }

        private void OnAwayChanged(bool isAway)
        {
            if (isAway)
            {
                _offline.MarkActive();

                return;
            }

            _offline.Evaluate();
        }
    }
}
