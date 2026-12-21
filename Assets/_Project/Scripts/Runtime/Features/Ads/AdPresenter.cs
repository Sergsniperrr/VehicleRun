using System;
using _Project.Core.Advertising;
using _Project.Core.Economy;

namespace _Project.Features.Ads
{
    public class AdPresenter
    {
        private readonly IAdvertisingService _advertising;
        private readonly EconomyConfig _economy;

        private float _secondsSinceInterstitial;

        public AdPresenter(IAdvertisingService advertising, EconomyConfig economy)
        {
            _advertising = advertising ?? throw new ArgumentNullException(nameof(advertising));
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
        }

        public event Action<string> RewardedShown;
        public event Action<string> RewardEarned;
        public event Action InterstitialShown;

        public bool IsInterstitialReady => _secondsSinceInterstitial >= _economy.InterstitialCooldownSeconds;

        public void Advance(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            }

            _secondsSinceInterstitial = Math.Min(_economy.InterstitialCooldownSeconds, _secondsSinceInterstitial + deltaTime);
        }

        public void ShowRewarded(string rewardId, Action rewarded, Action closed)
        {
            RewardedShown?.Invoke(rewardId);
            _advertising.ShowRewarded(rewardId, () => OnRewarded(rewardId, rewarded), () => OnRewardedClosed(closed));
        }

        public bool TryShowInterstitial()
        {
            if (IsInterstitialReady == false)
            {
                return false;
            }

            _secondsSinceInterstitial = 0f;
            _advertising.ShowInterstitial();
            InterstitialShown?.Invoke();

            return true;
        }

        private void OnRewarded(string rewardId, Action rewarded)
        {
            RewardEarned?.Invoke(rewardId);
            rewarded?.Invoke();
        }

        private void OnRewardedClosed(Action closed)
        {
            _secondsSinceInterstitial = 0f;
            closed?.Invoke();
        }
    }
}
