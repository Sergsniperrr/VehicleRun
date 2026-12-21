using System;
using System.Threading;
using _Project.Core.Advertising;
using _Project.Core.Platform;
using _Project.Core.Purchasing;
using Cysharp.Threading.Tasks;
using Elora.SDK;
using VContainer.Unity;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraScreenBanner : IScreenBanner, IStartable, IDisposable
    {
        private readonly IPlatformInitializer _platformInitializer;
        private readonly IPurchaseService _purchases;
        private readonly StickyBannerMetrics _metrics;
        private readonly CancellationTokenSource _lifetimeCancellation = new CancellationTokenSource();

        private bool _isReady;

        public EloraScreenBanner(IPlatformInitializer platformInitializer, IPurchaseService purchases, StickyBannerMetrics metrics)
        {
            _platformInitializer = platformInitializer ?? throw new ArgumentNullException(nameof(platformInitializer));
            _purchases = purchases ?? throw new ArgumentNullException(nameof(purchases));
            _metrics = metrics ?? throw new ArgumentNullException(nameof(metrics));
        }

        public event Action Changed;

        public bool IsVisible { get; private set; }

        public float HeightPixels { get; private set; }

        public void Start()
        {
            _purchases.Changed += OnPurchasesChanged;
            ApplyWhenReady(_lifetimeCancellation.Token).Forget();
        }

        public void Dispose()
        {
            _purchases.Changed -= OnPurchasesChanged;
            _lifetimeCancellation.Cancel();
            _lifetimeCancellation.Dispose();
        }

        private async UniTaskVoid ApplyWhenReady(CancellationToken cancellationToken)
        {
            await _platformInitializer.InitializeAsync(cancellationToken);

            _isReady = true;
            Apply();
        }

        private void Apply()
        {
            if (_isReady == false)
            {
                return;
            }

            if (_purchases.AdsDisabled || EloraSDK.Ads.IsBannerSupported == false)
            {
                Hide();
                Changed?.Invoke();

                return;
            }

            Show();
            Changed?.Invoke();
        }

        private void Show()
        {
            EloraSDK.Ads.ShowBanner();

            IsVisible = EloraSDK.Ads.IsBannerVisible;
            HeightPixels = IsVisible ? _metrics.MeasureHeightPixels() : 0f;
        }

        private void Hide()
        {
            EloraSDK.Ads.HideBanner();

            IsVisible = false;
            HeightPixels = 0f;
        }

        private void OnPurchasesChanged()
        {
            Apply();
        }
    }
}
