using System;
using _Project.Core.Advertising;
using _Project.Core.Purchasing;
using Elora.SDK;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraAdvertisingService : IAdvertisingService
    {
        private readonly IPurchaseService _purchases;

        public EloraAdvertisingService(IPurchaseService purchases)
        {
            _purchases = purchases ?? throw new ArgumentNullException(nameof(purchases));
        }

        public void ShowInterstitial()
        {
            if (_purchases.AdsDisabled)
            {
                return;
            }

            EloraSDK.Ads.ShowInterstitial();
        }

        public void ShowRewarded(string rewardId, Action rewarded, Action closed)
        {
            if (rewarded == null)
            {
                throw new ArgumentNullException(nameof(rewarded));
            }

            EloraSDK.Ads.ShowRewarded(rewardId, result =>
            {
                if (result == AdResult.Rewarded)
                {
                    rewarded();
                }

                closed?.Invoke();
            });
        }
    }
}
