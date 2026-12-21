using System;
using _Project.Core.Analytics;
using _Project.Core.Time;
using _Project.Features.Economy;
using _Project.Features.Progression;

namespace _Project.Features.Analytics
{
    public class PlayerSnapshots
    {
        private const float SecondsInMinute = 60f;

        private readonly RankProgress _progress;
        private readonly PlayerLevel _playerLevel;
        private readonly Wallet _wallet;
        private readonly ITimeService _time;
        private readonly float _startTime;

        public PlayerSnapshots(RankProgress progress, PlayerLevel playerLevel, Wallet wallet, ITimeService time)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _playerLevel = playerLevel ?? throw new ArgumentNullException(nameof(playerLevel));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _time = time ?? throw new ArgumentNullException(nameof(time));
            _startTime = _time.Time;
        }

        public PlayerSnapshot Take()
        {
            int minutes = (int)((_time.Time - _startTime) / SecondsInMinute);

            return new PlayerSnapshot(_progress.MaxRank, _playerLevel.Level, _wallet.Coins, minutes);
        }
    }
}
