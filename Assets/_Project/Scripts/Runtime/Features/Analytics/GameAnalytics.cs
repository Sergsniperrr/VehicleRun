using System;
using _Project.Core.Analytics;
using _Project.Core.Analytics.Events;
using _Project.Features.Ads;
using _Project.Features.Boxes;
using _Project.Features.Commands;
using _Project.Features.Garage;
using _Project.Features.Offline;
using _Project.Features.Progression;
using _Project.Features.Save;
using _Project.Features.Session;
using _Project.Features.Turbo;
using _Project.Features.Tutorial;
using _Project.Features.Vehicles;
using VContainer.Unity;

namespace _Project.Features.Analytics
{
    public class GameAnalytics : IStartable, IDisposable
    {
        private const string RewardedFormat = "rewarded";
        private const string InterstitialFormat = "interstitial";
        private const string InterstitialPlacement = "shop";
        private const string UnknownStepName = "unknown";

        private readonly IAnalyticsService _analytics;
        private readonly PlayerSnapshots _snapshots;
        private readonly GameSession _session;
        private readonly TutorialService _tutorial;
        private readonly RankProgress _progress;
        private readonly PlayerLevel _playerLevel;
        private readonly BoxDelivery _delivery;
        private readonly AdPresenter _ads;
        private readonly OfflineIncome _offline;
        private readonly CollectionMilestones _milestones;
        private readonly TurboService _turbo;
        private readonly GarageBoard _garage;

        private int _lastTutorialStep;

        public GameAnalytics(
            IAnalyticsService analytics,
            PlayerSnapshots snapshots,
            GameSession session,
            TutorialService tutorial,
            RankProgress progress,
            PlayerLevel playerLevel,
            BoxDelivery delivery,
            AdPresenter ads,
            OfflineIncome offline,
            CollectionMilestones milestones,
            TurboService turbo,
            GarageBoard garage)
        {
            _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
            _snapshots = snapshots ?? throw new ArgumentNullException(nameof(snapshots));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _playerLevel = playerLevel ?? throw new ArgumentNullException(nameof(playerLevel));
            _delivery = delivery ?? throw new ArgumentNullException(nameof(delivery));
            _ads = ads ?? throw new ArgumentNullException(nameof(ads));
            _offline = offline ?? throw new ArgumentNullException(nameof(offline));
            _milestones = milestones ?? throw new ArgumentNullException(nameof(milestones));
            _turbo = turbo ?? throw new ArgumentNullException(nameof(turbo));
            _garage = garage ?? throw new ArgumentNullException(nameof(garage));
        }

        public void Start()
        {
            _lastTutorialStep = _tutorial.Step;

            Report(new GameStartedEvent(_snapshots.Take(), _session.IsNewGame, DescribeLoadOutcome()));

            if (_tutorial.IsActive)
            {
                ReportTutorialStep(_lastTutorialStep);
            }

            _tutorial.StepChanged += OnTutorialStepChanged;
            _progress.RankUnlocked += OnRankUnlocked;
            _playerLevel.LevelReached += OnLevelReached;
            _delivery.BoxBought += OnBoxBought;
            _delivery.PurchaseFailed += OnPurchaseFailed;
            _ads.RewardedShown += OnRewardedShown;
            _ads.RewardEarned += OnRewardEarned;
            _ads.InterstitialShown += OnInterstitialShown;
            _offline.RewardReady += OnOfflineRewardReady;
            _offline.RewardClaimed += OnOfflineRewardClaimed;
            _milestones.MilestoneClaimed += OnMilestoneClaimed;
            _turbo.TurboStarted += OnTurboStarted;
            _garage.VehicleRecycled += OnVehicleRecycled;
        }

        public void Dispose()
        {
            _tutorial.StepChanged -= OnTutorialStepChanged;
            _progress.RankUnlocked -= OnRankUnlocked;
            _playerLevel.LevelReached -= OnLevelReached;
            _delivery.BoxBought -= OnBoxBought;
            _delivery.PurchaseFailed -= OnPurchaseFailed;
            _ads.RewardedShown -= OnRewardedShown;
            _ads.RewardEarned -= OnRewardEarned;
            _ads.InterstitialShown -= OnInterstitialShown;
            _offline.RewardReady -= OnOfflineRewardReady;
            _offline.RewardClaimed -= OnOfflineRewardClaimed;
            _milestones.MilestoneClaimed -= OnMilestoneClaimed;
            _turbo.TurboStarted -= OnTurboStarted;
            _garage.VehicleRecycled -= OnVehicleRecycled;
        }

        private void Report(IAnalyticsEvent gameEvent)
        {
            _analytics.ReportEvent(gameEvent);
        }

        private void ReportTutorialStep(int step)
        {
            Report(new TutorialStepEvent(_snapshots.Take(), step, DescribeTutorialStep(step)));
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
            Report(new TutorialFinishedEvent(_snapshots.Take(), previousStep, isSkipped));
        }

        private void OnRankUnlocked(int rank)
        {
            Report(new RankReachedEvent(_snapshots.Take(), rank));
        }

        private void OnLevelReached(int level)
        {
            Report(new LevelReachedEvent(_snapshots.Take()));
        }

        private void OnBoxBought(int rank, long price, BoxSource source)
        {
            Report(new BoxBoughtEvent(_snapshots.Take(), rank, price, DescribeBoxSource(source)));
        }

        private void OnPurchaseFailed(int rank, FailureReason failureReason)
        {
            Report(new BoxPurchaseFailedEvent(_snapshots.Take(), rank, DescribeFailure(failureReason)));
        }

        private void OnRewardedShown(string rewardId)
        {
            Report(new AdShownEvent(_snapshots.Take(), RewardedFormat, rewardId));
        }

        private void OnRewardEarned(string rewardId)
        {
            Report(new AdRewardEarnedEvent(_snapshots.Take(), rewardId));
        }

        private void OnInterstitialShown()
        {
            Report(new AdShownEvent(_snapshots.Take(), InterstitialFormat, InterstitialPlacement));
        }

        private void OnOfflineRewardReady()
        {
            Report(new OfflineRewardShownEvent(_snapshots.Take(), _offline.PendingCoins));
        }

        private void OnOfflineRewardClaimed(long coins)
        {
            Report(new OfflineRewardClaimedEvent(_snapshots.Take(), coins));
        }

        private void OnMilestoneClaimed(int rank)
        {
            Report(new MilestoneClaimedEvent(_snapshots.Take(), rank));
        }

        private void OnTurboStarted()
        {
            Report(new TurboStartedEvent(_snapshots.Take()));
        }

        private void OnVehicleRecycled(int slot, Vehicle vehicle)
        {
            Report(new VehicleRecycledEvent(_snapshots.Take(), vehicle.Rank));
        }
    }
}
