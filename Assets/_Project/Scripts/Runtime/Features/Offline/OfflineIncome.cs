using System;
using _Project.Core.Economy;
using _Project.Core.Time;
using _Project.Features.Economy;

namespace _Project.Features.Offline
{
    public class OfflineIncome
    {
        private const string RewardIdPrefix = "offline.";
        private const int SingleReward = 1;

        private readonly EconomyConfig _economy;
        private readonly IncomeService _income;
        private readonly Wallet _wallet;
        private readonly IClock _clock;

        public OfflineIncome(EconomyConfig economy, IncomeService income, Wallet wallet, IClock clock)
        {
            _economy = economy ?? throw new ArgumentNullException(nameof(economy));
            _income = income ?? throw new ArgumentNullException(nameof(income));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));

            PendingRewardId = string.Empty;
        }

        public event Action RewardReady;

        public event Action<long> RewardClaimed;

        public long PendingCoins { get; private set; }

        public string PendingRewardId { get; private set; }

        public long LastActiveUnixSeconds { get; private set; }

        public bool HasPendingReward => PendingCoins > 0;

        public long CurrentUnixSeconds => _clock.Now.ToUnixTimeSeconds();

        public void Restore(long lastActiveUnixSeconds, long pendingCoins, string pendingRewardId)
        {
            if (lastActiveUnixSeconds < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lastActiveUnixSeconds));
            }

            if (pendingCoins < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pendingCoins));
            }

            LastActiveUnixSeconds = lastActiveUnixSeconds;
            PendingCoins = pendingCoins;
            PendingRewardId = pendingRewardId ?? string.Empty;
        }

        public void MarkActive()
        {
            LastActiveUnixSeconds = CurrentUnixSeconds;
        }

        public void Evaluate()
        {
            long awaySeconds = CalculateAwaySeconds();

            if (awaySeconds < _economy.OfflineMinAwaySeconds)
            {
                return;
            }

            long earned = CalculateEarnedCoins(awaySeconds);

            if (earned <= 0)
            {
                return;
            }

            PendingCoins += earned;
            PendingRewardId = RewardIdPrefix + LastActiveUnixSeconds;
            MarkActive();
            RewardReady?.Invoke();
        }

        public void Claim(int multiplier)
        {
            if (multiplier < SingleReward)
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }

            if (HasPendingReward == false)
            {
                throw new InvalidOperationException(nameof(PendingCoins));
            }

            long coins = PendingCoins * multiplier;

            PendingCoins = 0;
            PendingRewardId = string.Empty;

            _wallet.Add(coins);
            RewardClaimed?.Invoke(coins);
        }

        private long CalculateAwaySeconds()
        {
            if (LastActiveUnixSeconds <= 0)
            {
                return 0;
            }

            long away = CurrentUnixSeconds - LastActiveUnixSeconds;

            if (away <= 0)
            {
                return 0;
            }

            return Math.Min(away, (long)_economy.OfflineMaxAwaySeconds);
        }

        private long CalculateEarnedCoins(long awaySeconds)
        {
            double earned = _income.CalculateIncomePerSecondWithoutTurbo() * awaySeconds * _economy.OfflineIncomeRate;

            if (double.IsNaN(earned) || double.IsInfinity(earned) || earned <= 0)
            {
                return 0;
            }

            return (long)earned;
        }
    }
}
