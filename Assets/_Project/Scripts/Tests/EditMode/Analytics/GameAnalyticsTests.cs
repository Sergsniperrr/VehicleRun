using System.Collections.Generic;
using _Project.Features.Ads;
using _Project.Features.Analytics;
using _Project.Features.Boxes;
using _Project.Features.Garage;
using _Project.Features.Save;
using _Project.Features.Session;
using _Project.Features.Tutorial;
using _Project.Tests.EditMode.Ads;
using _Project.Tests.EditMode.Configs;
using _Project.Tests.EditMode.Save;
using NUnit.Framework;

namespace _Project.Tests.EditMode.Analytics
{
    public class GameAnalyticsTests
    {
        private const int FirstRank = 1;
        private const string TurboRewardId = "turbo";

        private GameConfigFixture _fixture;
        private SaveTestGame _game;
        private FakeProgressStorage _storage;
        private SaveScheduler _scheduler;
        private GameSession _session;
        private FakeAdvertisingService _advertising;
        private AdPresenter _ads;
        private RecordingAnalytics _analytics;
        private GameAnalytics _reporter;

        [SetUp]
        public void SetUp()
        {
            _fixture = new GameConfigFixture();
            _game = new SaveTestGame(_fixture);
            _storage = new FakeProgressStorage();
            GameSaveValidator validator = new GameSaveValidator(_fixture.Vehicles, _fixture.Garage, _fixture.Track, new SaveLevelResolver(_fixture.Garage, _fixture.Track));
            ProgressLoader loader = new ProgressLoader(_storage, validator, _game.Restorer);
            _scheduler = new SaveScheduler(_storage, _game.Factory, _game.Garage, _game.Roster, _game.Turbo, _game.Milestones, _game.Level, _game.News, _game.Tutorial, _game.Offline, _game.TimeService);
            NewGameSetup newGameSetup = new NewGameSetup(_fixture.Economy, _fixture.Vehicles, _game.Garage, _game.Progress, _game.InstanceIds);
            _session = new GameSession(loader, _scheduler, newGameSetup, _game.Tutorial, _game.Offline);
            _advertising = new FakeAdvertisingService();
            _ads = new AdPresenter(_advertising, _fixture.Economy);
            _analytics = new RecordingAnalytics();
            _reporter = new GameAnalytics(
                _analytics,
                new PlayerSnapshots(_game.Progress, _game.Level, _game.Wallet, _game.TimeService),
                _session,
                _game.Tutorial,
                _game.Progress,
                _game.Level,
                _game.Delivery,
                _ads,
                _game.Offline,
                _game.Milestones,
                _game.Turbo,
                _game.Garage);
        }

        [TearDown]
        public void TearDown()
        {
            _reporter.Dispose();
            _scheduler.Dispose();
            _game.Dispose();
            _fixture.Dispose();
        }

        [Test]
        public void GameStartCarriesSaveStateAndCommonFields()
        {
            _reporter.Start();

            Assert.That(_analytics.Names[0], Is.EqualTo("game_start"));

            Dictionary<string, string> data = _analytics.GetData("game_start");

            Assert.That(data["new_player"], Is.EqualTo("true"));
            Assert.That(data["save"], Is.EqualTo("new"));
            Assert.That(data["max_rank"], Is.EqualTo(_game.Progress.MaxRank.ToString()));
            Assert.That(data["level"], Is.EqualTo(_game.Level.Level.ToString()));
            Assert.That(data["coins"], Is.EqualTo(_game.Wallet.Coins.ToString()));
            Assert.That(data["minutes"], Is.EqualTo("0"));
        }

        [Test]
        public void TutorialStepsAreReportedAsSeparateEvents()
        {
            _game.PlaceVehicle(0, FirstRank);
            _game.PlaceVehicle(1, FirstRank);
            _reporter.Start();
            _game.Tutorial.Begin();

            _game.Roster.SendToTrack(0);

            Assert.That(_analytics.Names, Is.EqualTo(new[] { "game_start", "tutorial_1_send_to_track", "tutorial_2_open_box" }));
            Assert.That(_analytics.GetData("tutorial_2_open_box")["step"], Is.EqualTo("2"));
        }

        [Test]
        public void SkippedTutorialIsReportedWithLastStep()
        {
            _game.PlaceVehicle(0, FirstRank);
            _game.PlaceVehicle(1, FirstRank);
            _reporter.Start();
            _game.Tutorial.Begin();
            _game.Roster.SendToTrack(0);
            _game.Garage.OpenBox(FindBoxSlot());

            GarageGestures gestures = new GarageGestures(_game.Garage, _game.Roster, _game.Tutorial);

            Assert.That(gestures.DropOnSlot(1, 0).IsSuccess, Is.True);
            Assert.That(_game.Tutorial.Step, Is.EqualTo(TutorialService.UpgradeTrackStep));
            Assert.That(_game.Tutorial.Skip().IsSuccess, Is.True);

            Dictionary<string, string> data = _analytics.GetData("tutorial_done");

            Assert.That(data["skipped"], Is.EqualTo("true"));
            Assert.That(data["last_step"], Is.EqualTo(TutorialService.UpgradeTrackStep.ToString()));
        }

        [Test]
        public void MergeToNewRankIsReported()
        {
            _game.PlaceVehicle(0, FirstRank);
            _game.PlaceVehicle(1, FirstRank);
            _reporter.Start();

            _game.Garage.Merge(1, 0);

            Assert.That(_analytics.GetData("rank_reached")["rank"], Is.EqualTo("2"));
        }

        [Test]
        public void BoughtBoxIsReportedWithPrice()
        {
            _reporter.Start();
            long price = _game.Delivery.BoxPrice;
            _game.Wallet.Add(price);

            Assert.That(_game.Delivery.BuyBox().IsSuccess, Is.True);

            Dictionary<string, string> data = _analytics.GetData("box_bought");

            Assert.That(data["price"], Is.EqualTo(price.ToString()));
            Assert.That(data["source"], Is.EqualTo("purchased"));
            Assert.That(data["rank"], Is.EqualTo(_game.Progress.QuickBuyRank.ToString()));
        }

        [Test]
        public void PurchaseWithoutCoinsIsReportedAsFailure()
        {
            _reporter.Start();

            Assert.That(_game.Delivery.BuyBox().IsSuccess, Is.False);

            Assert.That(_analytics.GetData("box_buy_failed")["reason"], Is.EqualTo("not_enough_coins"));
        }

        [Test]
        public void RewardedAdReportsShowAndReward()
        {
            _reporter.Start();

            _ads.ShowRewarded(TurboRewardId, null, null);

            Assert.That(_analytics.GetData("ad_shown")["format"], Is.EqualTo("rewarded"));
            Assert.That(_analytics.GetData("ad_shown")["placement"], Is.EqualTo(TurboRewardId));
            Assert.That(_analytics.GetData("ad_reward_earned")["placement"], Is.EqualTo(TurboRewardId));
        }

        [Test]
        public void ClosedRewardedAdWithoutRewardReportsShowOnly()
        {
            _advertising.GrantReward = false;
            _reporter.Start();

            _ads.ShowRewarded(TurboRewardId, null, null);

            Assert.That(_analytics.Contains("ad_shown"), Is.True);
            Assert.That(_analytics.Contains("ad_reward_earned"), Is.False);
        }

        private int FindBoxSlot()
        {
            for (int slot = 0; slot < _game.Garage.OpenSlotCount; slot++)
            {
                if (_game.Garage.TryGetBox(slot, out Box box))
                {
                    return slot;
                }
            }

            return -1;
        }
    }
}
