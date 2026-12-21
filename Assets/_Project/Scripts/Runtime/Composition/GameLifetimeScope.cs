using System;
using _Project.Composition.Startup;
using _Project.Core.Audio;
using _Project.Core.Configs;
using _Project.Features.Ads;
using _Project.Features.Analytics;
using _Project.Features.Boxes;
using _Project.Features.Collector;
using _Project.Features.Economy;
using _Project.Features.Garage;
using _Project.Features.Instances;
using _Project.Features.Leaderboards;
using _Project.Features.Offline;
using _Project.Features.Progression;
using _Project.Features.Save;
using _Project.Features.Session;
using _Project.Features.Settings;
using _Project.Features.Shop;
using _Project.Features.Sounds;
using _Project.Features.Track;
using _Project.Features.Turbo;
using _Project.Features.Tutorial;
using _Project.Infrastructure.Audio;
using _Project.UI.Boxes;
using _Project.UI.Sounds;
using _Project.UI.Windows;
using UnityEngine;
using UnityEngine.Audio;
using VContainer;
using VContainer.Unity;

namespace _Project.Composition
{
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private GameSoundsConfig _gameSounds;
        [SerializeField] private RecycleConfirmWindow _recycleConfirmWindow;
        [SerializeField] private VehicleCardWindow _vehicleCardWindow;

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterConfigs(builder);
            RegisterAudio(builder);
            RegisterGameplay(builder);
            RegisterSave(builder);
            RegisterUI(builder);
            RegisterStartup(builder);
        }

        private void RegisterAudio(IContainerBuilder builder)
        {
            if (_audioMixer == null)
            {
                throw new InvalidOperationException(nameof(_audioMixer));
            }

            if (_gameSounds == null)
            {
                throw new InvalidOperationException(nameof(_gameSounds));
            }

            builder.RegisterInstance(_audioMixer);
            builder.RegisterInstance(_gameSounds);
            builder.Register<AudioMixerControl>(Lifetime.Singleton).As<IAudioMixerControl>();
            builder.RegisterEntryPoint<AudioVolumeSettings>().AsSelf();
            builder.RegisterEntryPoint<GameplaySounds>();
        }

        private void RegisterConfigs(IContainerBuilder builder)
        {
            if (_gameConfig == null)
            {
                throw new InvalidOperationException(nameof(_gameConfig));
            }

            builder.RegisterInstance(_gameConfig);
            builder.RegisterInstance(_gameConfig.Vehicles);
            builder.RegisterInstance(_gameConfig.Economy);
            builder.RegisterInstance(_gameConfig.Garage);
            builder.RegisterInstance(_gameConfig.Track);
            builder.RegisterInstance(_gameConfig.Turbo);
            builder.RegisterInstance(_gameConfig.PlayerLevel);
            builder.RegisterInstance(_gameConfig.Collector);
        }

        private void RegisterGameplay(IContainerBuilder builder)
        {
            builder.Register<InstanceIdGenerator>(Lifetime.Singleton);
            builder.Register<GarageBoard>(Lifetime.Singleton);
            builder.Register<RankProgress>(Lifetime.Singleton);
            builder.Register<Wallet>(Lifetime.Singleton);
            builder.Register<PlayerLevel>(Lifetime.Singleton);
            builder.Register<CollectionMilestones>(Lifetime.Singleton);
            builder.Register<CatalogNews>(Lifetime.Singleton);
            builder.Register<BoxPricing>(Lifetime.Singleton);
            builder.Register<BoxDelivery>(Lifetime.Singleton);
            builder.Register<ShopRewards>(Lifetime.Singleton);
            builder.Register<AdPresenter>(Lifetime.Singleton);
            builder.Register<TrackPath>(Lifetime.Singleton);
            builder.Register<TrackRoster>(Lifetime.Singleton);
            builder.Register<TurboService>(Lifetime.Singleton);
            builder.Register<CollectorService>(Lifetime.Singleton);
            builder.Register<TutorialService>(Lifetime.Singleton).AsSelf().As<IDropRestriction>();
            builder.Register<GarageGestures>(Lifetime.Singleton);
            builder.Register<IncomeService>(Lifetime.Singleton);
            builder.Register<OfflineIncome>(Lifetime.Singleton);
            builder.RegisterEntryPoint<OfflinePauseWatcher>();
            builder.RegisterEntryPoint<EconomyTicker>();
            builder.RegisterEntryPoint<LeaderboardScoreSubmitter>().AsSelf();
            builder.Register<PlayerSnapshots>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameAnalytics>();
        }

        private void RegisterSave(IContainerBuilder builder)
        {
            builder.Register<GameSaveFactory>(Lifetime.Singleton);
            builder.Register<SaveLevelResolver>(Lifetime.Singleton);
            builder.Register<GameSaveValidator>(Lifetime.Singleton);
            builder.Register<GameStateRestorer>(Lifetime.Singleton);
            builder.Register<ProgressLoader>(Lifetime.Singleton);
            builder.RegisterEntryPoint<SaveScheduler>().AsSelf();
        }

        private void RegisterStartup(IContainerBuilder builder)
        {
            builder.Register<NewGameSetup>(Lifetime.Singleton);
            builder.Register<GameSession>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameStartup>();
        }

        private void RegisterUI(IContainerBuilder builder)
        {
            if (_recycleConfirmWindow == null)
            {
                throw new InvalidOperationException(nameof(_recycleConfirmWindow));
            }

            if (_vehicleCardWindow == null)
            {
                throw new InvalidOperationException(nameof(_vehicleCardWindow));
            }

            builder.Register<CoinsFormatter>(Lifetime.Singleton);
            builder.Register<BoxPurchaseFailureText>(Lifetime.Singleton);
            builder.Register<UiSounds>(Lifetime.Singleton);
            builder.Register<WindowQueue>(Lifetime.Singleton).AsSelf().As<IFieldInputBlocker>();
            builder.RegisterEntryPoint<WindowGameplayReporter>();
            builder.RegisterEntryPoint<WindowAnalytics>();
            builder.RegisterInstance(_recycleConfirmWindow).As<IRecycleConfirmation>();
            builder.RegisterInstance(_vehicleCardWindow).As<IVehicleCard>();
        }
    }
}
