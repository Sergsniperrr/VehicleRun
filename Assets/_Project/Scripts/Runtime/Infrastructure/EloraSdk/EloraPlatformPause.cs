using System;
using System.Threading;
using _Project.Core.Platform;
using Cysharp.Threading.Tasks;
using Elora.SDK;
using VContainer.Unity;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraPlatformPause : IPlatformPause, IStartable, IDisposable
    {
        private readonly IPlatformInitializer _platformInitializer;
        private readonly CancellationTokenSource _lifetimeCancellation = new CancellationTokenSource();

        private bool _isSubscribed;

        public EloraPlatformPause(IPlatformInitializer platformInitializer)
        {
            _platformInitializer = platformInitializer ?? throw new ArgumentNullException(nameof(platformInitializer));
        }

        public event Action<bool> AwayChanged;

        public bool IsAway { get; private set; }

        public void Start()
        {
            SubscribeWhenReady(_lifetimeCancellation.Token).Forget();
        }

        public void Dispose()
        {
            if (_isSubscribed)
            {
                EloraSDK.Pause.Changed -= OnPauseChanged;
                _isSubscribed = false;
            }

            _lifetimeCancellation.Cancel();
            _lifetimeCancellation.Dispose();
        }

        private async UniTaskVoid SubscribeWhenReady(CancellationToken cancellationToken)
        {
            await _platformInitializer.InitializeAsync(cancellationToken);

            EloraSDK.Pause.Changed += OnPauseChanged;
            _isSubscribed = true;
        }

        private void OnPauseChanged(bool isPaused)
        {
            bool isAway = HasAwaySource();

            if (isAway == IsAway)
            {
                return;
            }

            IsAway = isAway;
            AwayChanged?.Invoke(isAway);
        }

        private bool HasAwaySource()
        {
            foreach (string source in EloraSDK.Pause.Sources)
            {
                if (source == PauseSources.Focus || source == PauseSources.Platform)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
