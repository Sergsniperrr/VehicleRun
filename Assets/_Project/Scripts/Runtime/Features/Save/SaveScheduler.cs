using System;
using _Project.Core.Save;
using _Project.Core.Time;
using _Project.Features.Boxes;
using _Project.Features.Garage;
using _Project.Features.Offline;
using _Project.Features.Progression;
using _Project.Features.Track;
using _Project.Features.Turbo;
using _Project.Features.Tutorial;
using _Project.Features.Vehicles;
using VContainer.Unity;

namespace _Project.Features.Save
{
    public class SaveScheduler : ILateTickable, IDisposable
    {
        private const float PeriodicWriteIntervalSeconds = 5f;

        private readonly IProgressStorage _storage;
        private readonly GameSaveFactory _factory;
        private readonly GarageBoard _garage;
        private readonly TrackRoster _roster;
        private readonly TurboService _turbo;
        private readonly CollectionMilestones _milestones;
        private readonly PlayerLevel _playerLevel;
        private readonly CatalogNews _catalogNews;
        private readonly TutorialService _tutorial;
        private readonly OfflineIncome _offline;
        private readonly ITimeService _time;

        private bool _isWriting;
        private bool _hasImportantChanges;
        private float _secondsSinceWrite;

        public SaveScheduler(
            IProgressStorage storage,
            GameSaveFactory factory,
            GarageBoard garage,
            TrackRoster roster,
            TurboService turbo,
            CollectionMilestones milestones,
            PlayerLevel playerLevel,
            CatalogNews catalogNews,
            TutorialService tutorial,
            OfflineIncome offline,
            ITimeService time)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _garage = garage ?? throw new ArgumentNullException(nameof(garage));
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
            _turbo = turbo ?? throw new ArgumentNullException(nameof(turbo));
            _milestones = milestones ?? throw new ArgumentNullException(nameof(milestones));
            _playerLevel = playerLevel ?? throw new ArgumentNullException(nameof(playerLevel));
            _catalogNews = catalogNews ?? throw new ArgumentNullException(nameof(catalogNews));
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _offline = offline ?? throw new ArgumentNullException(nameof(offline));
            _time = time ?? throw new ArgumentNullException(nameof(time));
        }

        public void StartWriting()
        {
            if (_isWriting)
            {
                throw new InvalidOperationException(nameof(_isWriting));
            }

            _isWriting = true;
            _garage.VehiclePlaced += OnVehiclePlaced;
            _garage.BoxPlaced += OnBoxPlaced;
            _garage.BoxOpened += OnBoxOpened;
            _garage.VehicleMoved += OnVehicleMoved;
            _garage.VehicleMerged += OnVehicleMerged;
            _garage.VehicleRecycled += OnVehicleRecycled;
            _garage.BoxRecycled += OnBoxRecycled;
            _roster.VehicleSent += OnVehicleSent;
            _roster.VehicleReturned += OnVehicleReturned;
            _turbo.TurboStarted += OnTurboStarted;
            _milestones.MilestoneClaimed += OnMilestoneClaimed;
            _playerLevel.RewardClaimed += OnRewardClaimed;
            _catalogNews.Seen += OnCatalogSeen;
            _tutorial.StepChanged += OnTutorialStepChanged;
            _offline.RewardReady += OnOfflineRewardChanged;
            _offline.RewardClaimed += OnOfflineRewardClaimed;
        }

        public void LateTick()
        {
            if (_isWriting == false)
            {
                return;
            }

            _secondsSinceWrite += _time.DeltaTime;

            if (_hasImportantChanges)
            {
                Write(true);
            }
            else if (_secondsSinceWrite >= PeriodicWriteIntervalSeconds)
            {
                Write(false);
            }
        }

        public void Dispose()
        {
            if (_isWriting == false)
            {
                return;
            }

            _isWriting = false;
            _garage.VehiclePlaced -= OnVehiclePlaced;
            _garage.BoxPlaced -= OnBoxPlaced;
            _garage.BoxOpened -= OnBoxOpened;
            _garage.VehicleMoved -= OnVehicleMoved;
            _garage.VehicleMerged -= OnVehicleMerged;
            _garage.VehicleRecycled -= OnVehicleRecycled;
            _garage.BoxRecycled -= OnBoxRecycled;
            _roster.VehicleSent -= OnVehicleSent;
            _roster.VehicleReturned -= OnVehicleReturned;
            _turbo.TurboStarted -= OnTurboStarted;
            _milestones.MilestoneClaimed -= OnMilestoneClaimed;
            _playerLevel.RewardClaimed -= OnRewardClaimed;
            _catalogNews.Seen -= OnCatalogSeen;
            _tutorial.StepChanged -= OnTutorialStepChanged;
            _offline.RewardReady -= OnOfflineRewardChanged;
            _offline.RewardClaimed -= OnOfflineRewardClaimed;
        }

        private void Write(bool isImportant)
        {
            _storage.WriteState(_factory.Create(), isImportant);
            _hasImportantChanges = false;
            _secondsSinceWrite = 0;
        }

        private void MarkImportantChange()
        {
            _hasImportantChanges = true;
        }

        private void OnVehiclePlaced(int slot, Vehicle vehicle)
        {
            MarkImportantChange();
        }

        private void OnBoxPlaced(int slot, Box box)
        {
            MarkImportantChange();
        }

        private void OnBoxOpened(int slot, Vehicle vehicle)
        {
            MarkImportantChange();
        }

        private void OnVehicleMoved(int fromSlot, int toSlot)
        {
            MarkImportantChange();
        }

        private void OnVehicleMerged(int fromSlot, int toSlot, Vehicle result)
        {
            MarkImportantChange();
        }

        private void OnVehicleRecycled(int slot, Vehicle vehicle)
        {
            MarkImportantChange();
        }

        private void OnBoxRecycled(int slot, Box box)
        {
            MarkImportantChange();
        }

        private void OnVehicleSent(TrackRunner runner)
        {
            MarkImportantChange();
        }

        private void OnVehicleReturned(TrackRunner runner)
        {
            MarkImportantChange();
        }

        private void OnTurboStarted()
        {
            MarkImportantChange();
        }

        private void OnMilestoneClaimed(int rank)
        {
            MarkImportantChange();
        }

        private void OnRewardClaimed(int level, long coins)
        {
            MarkImportantChange();
        }

        private void OnCatalogSeen()
        {
            MarkImportantChange();
        }

        private void OnTutorialStepChanged()
        {
            MarkImportantChange();
        }

        private void OnOfflineRewardChanged()
        {
            MarkImportantChange();
        }

        private void OnOfflineRewardClaimed(long coins)
        {
            MarkImportantChange();
        }
    }
}
