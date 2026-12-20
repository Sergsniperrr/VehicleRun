using System;
using _Project.Tests.EditMode.Configs;
using _Project.Tests.EditMode.Save;
using NUnit.Framework;

namespace _Project.Tests.EditMode.Offline
{
    public class OfflineIncomeTests
    {
        private const int FirstSlot = 0;
        private const int SecondSlot = 1;
        private const int EarningRank = 4;
        private const long StartUnixSeconds = 1_700_000_000;
        private const double IncomeRate = 0.5;
        private const int DoubledReward = 2;

        private GameConfigFixture _fixture;
        private SaveTestGame _game;

        [SetUp]
        public void SetUp()
        {
            _fixture = new GameConfigFixture();
            _game = new SaveTestGame(_fixture);
            _game.Clock.Now = DateTimeOffset.FromUnixTimeSeconds(StartUnixSeconds);
        }

        [TearDown]
        public void TearDown()
        {
            _game.Dispose();
            _fixture.Dispose();
        }

        [Test]
        public void ShortAwayGivesNothing()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromSeconds(59));

            _game.Offline.Evaluate();

            Assert.That(_game.Offline.HasPendingReward, Is.False);
        }

        [Test]
        public void HourAwayGivesHalfOfIncome()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromHours(1));

            _game.Offline.Evaluate();

            Assert.That(_game.Offline.PendingCoins, Is.EqualTo(ExpectedCoins(TimeSpan.FromHours(1))));
        }

        [Test]
        public void LongAwayIsCappedByConfig()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromHours(10));

            _game.Offline.Evaluate();

            TimeSpan cap = TimeSpan.FromSeconds(_fixture.Economy.OfflineMaxAwaySeconds);
            Assert.That(_game.Offline.PendingCoins, Is.EqualTo(ExpectedCoins(cap)));
        }

        [Test]
        public void EmptyTrackGivesNothing()
        {
            StartAwayFrom(TimeSpan.FromHours(1));

            _game.Offline.Evaluate();

            Assert.That(_game.Offline.HasPendingReward, Is.False);
        }

        [Test]
        public void TurboDoesNotGrowOfflineReward()
        {
            SendTwoVehicles();
            _game.Turbo.StartTurbo();
            StartAwayFrom(TimeSpan.FromHours(1));

            _game.Offline.Evaluate();

            Assert.That(_game.Offline.PendingCoins, Is.EqualTo(ExpectedCoins(TimeSpan.FromHours(1))));
        }

        [Test]
        public void ClaimAddsCoinsAndClearsReward()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromHours(1));
            _game.Offline.Evaluate();

            long coinsBefore = _game.Wallet.Coins;
            long reward = _game.Offline.PendingCoins;
            _game.Offline.Claim(1);

            Assert.That(_game.Wallet.Coins, Is.EqualTo(coinsBefore + reward));
            Assert.That(_game.Offline.HasPendingReward, Is.False);
            Assert.That(_game.Offline.PendingRewardId, Is.Empty);
        }

        [Test]
        public void DoubledClaimAddsTwiceTheReward()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromHours(1));
            _game.Offline.Evaluate();

            long coinsBefore = _game.Wallet.Coins;
            long reward = _game.Offline.PendingCoins;
            _game.Offline.Claim(DoubledReward);

            Assert.That(_game.Wallet.Coins, Is.EqualTo(coinsBefore + reward * DoubledReward));
        }

        [Test]
        public void ClaimWithoutRewardThrows()
        {
            Assert.Throws<InvalidOperationException>(() => _game.Offline.Claim(1));
        }

        [Test]
        public void RestartOnUnclaimedRewardDoesNotPayTwice()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromHours(1));
            _game.Offline.Evaluate();

            long reward = _game.Offline.PendingCoins;
            _game.Offline.Restore(_game.Offline.CurrentUnixSeconds, reward, _game.Offline.PendingRewardId);
            _game.Offline.Evaluate();

            Assert.That(_game.Offline.PendingCoins, Is.EqualTo(reward));
        }

        [Test]
        public void SaveKeepsUnclaimedReward()
        {
            SendTwoVehicles();
            StartAwayFrom(TimeSpan.FromHours(1));
            _game.Offline.Evaluate();

            long reward = _game.Offline.PendingCoins;

            Assert.That(_game.Factory.Create().PendingOfflineCoins, Is.EqualTo(reward));
            Assert.That(_game.Factory.Create().LastActiveUnixSeconds, Is.EqualTo(_game.Offline.CurrentUnixSeconds));
        }

        private void SendTwoVehicles()
        {
            _game.PlaceVehicle(FirstSlot, EarningRank);
            _game.PlaceVehicle(SecondSlot, EarningRank);
            _game.Roster.SendToTrack(FirstSlot);
            _game.Roster.SendToTrack(SecondSlot);
        }

        private void StartAwayFrom(TimeSpan away)
        {
            _game.Offline.Restore(StartUnixSeconds, 0, string.Empty);
            _game.Clock.Advance(away);
        }

        private long ExpectedCoins(TimeSpan away)
        {
            return (long)(_game.Income.CalculateIncomePerSecondWithoutTurbo() * away.TotalSeconds * IncomeRate);
        }
    }
}
