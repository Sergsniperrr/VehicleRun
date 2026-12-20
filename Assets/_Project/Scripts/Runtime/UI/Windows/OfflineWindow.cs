using System;
using _Project.Features.Ads;
using _Project.Features.Economy;
using _Project.Features.Offline;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace _Project.UI.Windows
{
    public class OfflineWindow : Window
    {
        private const int SingleReward = 1;
        private const int DoubledReward = 2;
        private const string RewardId = "offline_double";

        [SerializeField] private TMP_Text _rewardValue;
        [SerializeField] private Button _claimButton;
        [SerializeField] private Button _doubleButton;

        private OfflineIncome _offline;
        private CoinsFormatter _formatter;
        private AdPresenter _ads;
        private bool _isWatchingAd;

        protected override void Awake()
        {
            base.Awake();
            _claimButton.onClick.AddListener(OnClaimClicked);
            _doubleButton.onClick.AddListener(OnDoubleClicked);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _claimButton.onClick.RemoveListener(OnClaimClicked);
            _doubleButton.onClick.RemoveListener(OnDoubleClicked);
        }

        [Inject]
        public void Construct(OfflineIncome offline, CoinsFormatter formatter, AdPresenter ads)
        {
            _offline = offline ?? throw new ArgumentNullException(nameof(offline));
            _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
            _ads = ads ?? throw new ArgumentNullException(nameof(ads));
        }

        public void ShowPendingReward()
        {
            if (_offline.HasPendingReward == false)
            {
                throw new InvalidOperationException(nameof(_offline));
            }

            _isWatchingAd = false;
            _doubleButton.interactable = true;
            _rewardValue.text = "+" + _formatter.FormatShort(_offline.PendingCoins);
            Open();
        }

        public override void Dismiss()
        {
            Claim(SingleReward);
        }

        private void OnClaimClicked()
        {
            Claim(SingleReward);
        }

        private void OnDoubleClicked()
        {
            if (_isWatchingAd)
            {
                return;
            }

            _isWatchingAd = true;
            _doubleButton.interactable = false;
            _ads.ShowRewarded(RewardId, OnRewarded, OnAdClosed);
        }

        private void OnRewarded()
        {
            Claim(DoubledReward);
        }

        private void OnAdClosed()
        {
            _isWatchingAd = false;
            _doubleButton.interactable = true;
        }

        private void Claim(int multiplier)
        {
            if (_offline.HasPendingReward)
            {
                _offline.Claim(multiplier);
            }

            Close();
        }
    }
}
