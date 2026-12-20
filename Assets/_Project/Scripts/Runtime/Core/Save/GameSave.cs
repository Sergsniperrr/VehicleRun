using System;

namespace _Project.Core.Save
{
    [Serializable]
    public class GameSave
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion;
        public int ConfigVersion;
        public long Coins;
        public double CoinsRemainder;
        public long NextInstanceId;
        public int[] UnlockedRanks;
        public int[] BoxPurchaseCounts;
        public float FreeBoxRemainingSeconds;
        public bool HasReadyDelivery;
        public float TurboRemainingSeconds;
        public float TurboCooldownRemainingSeconds;
        public VehicleSave[] Vehicles;
        public BoxSave[] Boxes;
        public TrackRunnerSave[] TrackRunners;
        public int[] ClaimedMilestoneRanks = Array.Empty<int>();
        public int PlayerLevel;
        public long PlayerExperience;
        public int ClaimedRewardLevel;
        public int CatalogSeenRank;
        public long TotalEarnedCoins;
        public int TutorialStep;
        public long LastActiveUnixSeconds;
        public long PendingOfflineCoins;
        public string PendingOfflineRewardId = string.Empty;
    }
}
