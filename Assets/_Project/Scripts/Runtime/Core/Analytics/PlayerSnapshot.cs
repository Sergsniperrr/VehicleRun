using System.Collections.Generic;

namespace _Project.Core.Analytics
{
    public class PlayerSnapshot
    {
        public PlayerSnapshot(int maxRank, int level, long coins, int minutes)
        {
            MaxRank = maxRank;
            Level = level;
            Coins = coins;
            Minutes = minutes;
        }

        public int MaxRank { get; }
        public int Level { get; }
        public long Coins { get; }
        public int Minutes { get; }

        public Dictionary<string, string> ToData()
        {
            return new Dictionary<string, string>
            {
                ["max_rank"] = MaxRank.ToString(),
                ["level"] = Level.ToString(),
                ["coins"] = Coins.ToString(),
                ["minutes"] = Minutes.ToString(),
            };
        }
    }
}
