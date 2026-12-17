using System;
using System.Threading;
using _Project.Core.Platform;
using _Project.Core.Purchasing;
using Cysharp.Threading.Tasks;
using Elora.SDK;
using VContainer.Unity;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraPurchaseService : IPurchaseService, IStartable, IDisposable
    {
        private const string NoAdsProductId = "no_ads";
        private const string NoAdsOwnedKey = "no_ads.owned";

        private readonly IPlatformInitializer _platformInitializer;
        private readonly CancellationTokenSource _lifetimeCancellation = new CancellationTokenSource();

        public EloraPurchaseService(IPlatformInitializer platformInitializer)
        {
            _platformInitializer = platformInitializer ?? throw new ArgumentNullException(nameof(platformInitializer));
        }

        public event Action Changed;

        public bool AdsDisabled =>
            EloraSDK.Data.GetBool(NoAdsOwnedKey) ||
            EloraSDK.Payments.IsAlreadyPurchased(NoAdsProductId);

        public string RemoveAdsPrice
        {
            get
            {
                ProductData data = EloraSDK.Payments.GetProductData(NoAdsProductId);
                return data.IsValid ? data.Formatted : string.Empty;
            }
        }

        public void Start()
        {
            RestorePurchasesWhenReady(_lifetimeCancellation.Token).Forget();
        }

        public void Dispose()
        {
            _lifetimeCancellation.Cancel();
            _lifetimeCancellation.Dispose();
        }

        public void BuyRemoveAds()
        {
            EloraSDK.Payments.Purchase(NoAdsProductId, GrantRemoveAds);
        }

        private async UniTaskVoid RestorePurchasesWhenReady(CancellationToken cancellationToken)
        {
            await _platformInitializer.InitializeAsync(cancellationToken);

            if (EloraSDK.Payments.IsSupported == false)
            {
                return;
            }

            EloraSDK.Payments.RestorePurchases(OnRestoreData);
        }

        private void GrantRemoveAds()
        {
            EloraSDK.Data.SetBool(NoAdsOwnedKey, true);
            Changed?.Invoke();
        }

        private void OnRestoreData(IRestoreData restoreData)
        {
            if (restoreData == null)
            {
                return;
            }

            foreach (string productId in restoreData.PendingProducts)
            {
                if (productId == NoAdsProductId)
                {
                    restoreData.RestoreProduct(productId, GrantRemoveAds);
                }
            }
        }
    }
}
