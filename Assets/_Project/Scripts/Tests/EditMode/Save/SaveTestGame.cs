using System;
using System.Threading;
using _Project.Features.Boxes;
using _Project.Features.Collector;
using _Project.Features.Economy;
using _Project.Features.Garage;
using _Project.Features.Instances;
using _Project.Features.Offline;
using _Project.Features.Progression;
using _Project.Features.Save;
using _Project.Features.Shop;
using _Project.Features.Track;
using _Project.Features.Turbo;
using _Project.Features.Tutorial;
using _Project.Features.Vehicles;
using _Project.Tests.EditMode.Boxes;
using _Project.Tests.EditMode.Configs;
using Cysharp.Threading.Tasks;

namespace _Project.Tests.EditMode.Save
{
    public class SaveTestGame : IDisposable
    {
        private readonly GameConfigFixture _fixture;

        public SaveTestGame(GameConfigFixture fixture)
        {
            _fixture = fixture ?? throw new ArgumentNullException(nameof(fixture));
            InstanceIds = new InstanceIdGenerator();
            Garage = new GarageBoard(fixture.Garage, fixture.Vehicles, InstanceIds);
            Progress = new RankProgress(fixture.Vehicles, fixture.Economy, Garage);
            Wallet = new Wallet(fixture.Economy);
            Level = new PlayerLevel(fixture.PlayerLevel, fixture.Track, Garage, Wallet);
            Levels = new SaveLevelResolver(fixture.Garage, fixture.Track);
            Pricing = new BoxPricing(fixture.Economy, fixture.Vehicles);
            Random = new FakeRandomSource();
            Delivery = new BoxDelivery(fixture.Economy, fixture.Vehicles, Garage, Progress, Wallet, Pricing, InstanceIds, Random);
            Roster = new TrackRoster(Garage, Level, fixture.Track, Wallet);
            Turbo = new TurboService(fixture.Turbo, Progress, Roster);
            ShopRewards = new ShopRewards(fixture.Economy, Wallet, Delivery, Random);
            Collector = new CollectorService(fixture.Collector, fixture.Track, Garage, Wallet, Random);
            TimeService = new FakeTimeService();
            Milestones = new CollectionMilestones(Progress, Wallet, fixture.Economy);
            News = new CatalogNews(Progress, Milestones, fixture.Economy);
            Confirmation = new FakeRecycleConfirmation();
            Tutorial = new TutorialService(Garage, Roster, Delivery, Confirmation, Turbo, Collector, TimeService);
            Income = new IncomeService(Roster, fixture.Track, Turbo);
            Clock = new FakeClock();
            Offline = new OfflineIncome(fixture.Economy, Income, Wallet, Clock);
            Factory = new GameSaveFactory(fixture.Config, InstanceIds, Garage, Progress, Wallet, Pricing, Delivery, Roster, Turbo, Milestones, Level, News, Tutorial, Offline);
            Restorer = new GameStateRestorer(
                fixture.Vehicles,
                InstanceIds,
                Garage,
                Progress,
                Wallet,
                Pricing,
                Delivery,
                Roster,
                Turbo,
                Milestones,
                Level,
                Levels,
                News,
                Tutorial,
                Offline);
        }

        public InstanceIdGenerator InstanceIds { get; }
        public GarageBoard Garage { get; }
        public RankProgress Progress { get; }
        public Wallet Wallet { get; }
        public PlayerLevel Level { get; }
        public SaveLevelResolver Levels { get; }
        public BoxPricing Pricing { get; }
        public FakeRandomSource Random { get; }
        public BoxDelivery Delivery { get; }
        public TrackRoster Roster { get; }
        public TurboService Turbo { get; }
        public ShopRewards ShopRewards { get; }
        public CollectorService Collector { get; }
        public FakeTimeService TimeService { get; }
        public CollectionMilestones Milestones { get; }
        public CatalogNews News { get; }
        public FakeRecycleConfirmation Confirmation { get; }
        public TutorialService Tutorial { get; }
        public IncomeService Income { get; }
        public FakeClock Clock { get; }
        public OfflineIncome Offline { get; }
        public GameSaveFactory Factory { get; }
        public GameStateRestorer Restorer { get; }

        public Vehicle PlaceVehicle(int slot, int rank)
        {
            Vehicle vehicle = new Vehicle(InstanceIds.Create(), _fixture.Vehicles.GetByRank(rank));
            Garage.PlaceVehicle(slot, vehicle);

            return vehicle;
        }

        public Box PlaceBox(int slot, int rank, BoxSource source)
        {
            Box box = new Box(InstanceIds.Create(), source, _fixture.Vehicles.GetByRank(rank));
            Garage.PlaceBox(slot, box);

            return box;
        }

        public void ReachLevel(int level)
        {
            Level.Restore(level, 0, level);
        }

        public void Dispose()
        {
            Tutorial.Dispose();
            News.Dispose();
            Level.Dispose();
            Progress.Dispose();
        }

        public class FakeRecycleConfirmation : IRecycleConfirmation
        {
            public event Action PromptOpened;
            public event Action<bool, bool> PromptAnswered;

            public UniTask<bool> ConfirmVehicleAsync(Vehicle vehicle, CancellationToken cancellationToken)
            {
                PromptOpened?.Invoke();

                return UniTask.FromResult(false);
            }

            public UniTask<bool> ConfirmBoxAsync(Box box, CancellationToken cancellationToken)
            {
                PromptOpened?.Invoke();

                return UniTask.FromResult(false);
            }

            public void OpenPrompt()
            {
                PromptOpened?.Invoke();
            }

            public void AnswerPrompt(bool isConfirmed, bool isNoButton)
            {
                PromptAnswered?.Invoke(isConfirmed, isNoButton);
            }
        }
    }
}
