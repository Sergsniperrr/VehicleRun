using System;
using _Project.Core.Analytics;
using _Project.Core.Analytics.Events;
using _Project.Core.Time;
using _Project.Features.Ads;
using _Project.Features.Boxes;
using _Project.Features.Commands;
using _Project.Features.Economy;
using _Project.Features.Offline;
using _Project.Features.Progression;
using _Project.Features.Save;
using _Project.Features.Session;
using _Project.Features.Tutorial;
using VContainer.Unity;

namespace _Project.Features.Analytics
{
    public class GameAnalytics : IStartable, IDisposable
    {
        private const float SecondsInMinute = 60f;
        private const string UnknownStepName = "unknown";

        private readonly IAnalyticsService _analytics;
        private readonly GameSession _session;
        private readonly TutorialService _tutorial;
        private readonly RankProgress _progress;
        private readonly PlayerLevel _playerLevel;
        private readonly Wallet _wallet;
        private readonly ITimeService _time;
        private readonly BoxDelivery _delivery;
        private readonly AdPresenter _ads;
        private readonly OfflineIncome _offline;

        private float _startTime;
        private int _lastTutorialStep;

        public GameAnalytics(
            IAnalyticsService analytics,
            GameSession session,
            TutorialService tutorial,
            RankProgress progress,
            PlayerLevel playerLevel,
            Wallet wallet,
            ITimeService time,
            BoxDelivery delivery,
            AdPresenter ads,
            OfflineIncome offline)
        {
            _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _playerLevel = playerLevel ?? throw new ArgumentNullException(nameof(playerLevel));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _time = time ?? throw new ArgumentNullException(nameof(time));
            _delivery = delivery ?? throw new ArgumentNullException(nameof(delivery));
            _ads = ads ?? throw new ArgumentNullException(nameof(ads));
            _offline = offline ?? throw new ArgumentNullException(nameof(offline));
        }

        public void Start()
        {
            _startTime = _time.Time;
            _lastTutorialStep = _tutorial.Step;

            Report(new GameStartedEvent(Take(), _session.IsNewGame, DescribeLoadOutcome()));

            if (_tutorial.IsActive)
            {
                ReportTutorialStep(_lastTutorialStep);
            }

            _tutorial.StepChanged += OnTutorialStepChanged;
            _progress.RankUnlocked += OnRankUnlocked;
            _delivery.BoxBought += OnBoxBought;
            _delivery.PurchaseFailed += OnPurchaseFailed;
            _ads.RewardEarned += OnRewardEarned;
            _offline.RewardClaimed += OnOfflineRewardClaimed;
        }

        public void Dispose()
        {
            _tutorial.StepChanged -= OnTutorialStepChanged;
            _progress.RankUnlocked -= OnRankUnlocked;
            _delivery.BoxBought -= OnBoxBought;
            _delivery.PurchaseFailed -= OnPurchaseFailed;
            _ads.RewardEarned -= OnRewardEarned;
            _offline.RewardClaimed -= OnOfflineRewardClaimed;
        }

        private PlayerSnapshot Take()
        {
            int minutes = (int)((_time.Time - _startTime) / SecondsInMinute);

            return new PlayerSnapshot(_progress.MaxRank, _playerLevel.Level, _wallet.Coins, minutes);
        }

        private void Report(IAnalyticsEvent gameEvent)
        {
            _analytics.ReportEvent(gameEvent);
        }

        private void ReportTutorialStep(int step)
        {
            Report(new TutorialStepEvent(Take(), step, DescribeTutorialStep(step)));
        }

        private string DescribeLoadOutcome()
        {
            switch (_session.LoadOutcome)
            {
                case LoadOutcome.Loaded:
                    return "loaded";
                case LoadOutcome.RestoredFromBackup:
                    return "backup";
                case LoadOutcome.Broken:
                    return "broken";
                default:
                    return "new";
            }
        }

        private string DescribeTutorialStep(int step)
        {
            switch (step)
            {
                case TutorialService.SendToTrackStep:
                    return "send_to_track";
                case TutorialService.OpenBoxStep:
                    return "open_box";
                case TutorialService.MergeStep:
                    return "merge";
                case TutorialService.UpgradeTrackStep:
                    return "upgrade_track";
                case TutorialService.BuyBoxStep:
                    return "buy_box";
                case TutorialService.RecycleStep:
                    return "recycle";
                case TutorialService.RecycleConfirmStep:
                    return "recycle_confirm";
                case TutorialService.TrackTapStep:
                    return "track_tap";
                case TutorialService.CollectorStep:
                    return "collector";
                default:
                    return UnknownStepName;
            }
        }

        private string DescribeBoxSource(BoxSource source)
        {
            switch (source)
            {
                case BoxSource.Purchased:
                    return "purchased";
                case BoxSource.Free:
                    return "free";
                case BoxSource.Tutorial:
                    return "tutorial";
                default:
                    return "emergency";
            }
        }

        private string DescribeFailure(FailureReason failureReason)
        {
            switch (failureReason)
            {
                case FailureReason.NotEnoughCoins:
                    return "not_enough_coins";
                case FailureReason.NoFreeSlot:
                    return "no_free_slot";
                case FailureReason.BoxRankLocked:
                    return "rank_locked";
                default:
                    return failureReason.ToString().ToLowerInvariant();
            }
        }

        private void OnTutorialStepChanged()
        {
            int step = _tutorial.Step;

            if (step == _lastTutorialStep)
            {
                return;
            }

            int previousStep = _lastTutorialStep;
            _lastTutorialStep = step;

            if (step != TutorialService.CompletedStep)
            {
                ReportTutorialStep(step);

                return;
            }

            bool isSkipped = previousStep != TutorialService.CollectorStep;
            Report(new TutorialFinishedEvent(Take(), previousStep, isSkipped));
        }

        private void OnRankUnlocked(int rank)
        {
            Report(new RankReachedEvent(Take(), rank));
        }

        private void OnBoxBought(int rank, long price, BoxSource source)
        {
            Report(new BoxBoughtEvent(Take(), rank, price, DescribeBoxSource(source)));
        }

        private void OnPurchaseFailed(int rank, FailureReason failureReason)
        {
            Report(new BoxPurchaseFailedEvent(Take(), rank, DescribeFailure(failureReason)));
        }

        private void OnRewardEarned(string rewardId)
        {
            Report(new AdRewardEarnedEvent(Take(), rewardId));
        }

        private void OnOfflineRewardClaimed(long coins)
        {
            Report(new OfflineRewardClaimedEvent(Take(), coins));
        }
    }
}
