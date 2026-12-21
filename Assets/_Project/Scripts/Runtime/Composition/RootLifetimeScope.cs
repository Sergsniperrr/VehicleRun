using _Project.Core.Advertising;
using _Project.Core.Analytics;
using _Project.Core.Audio;
using _Project.Core.Leaderboards;
using _Project.Core.Localization;
using _Project.Core.Platform;
using _Project.Core.Purchasing;
using _Project.Core.Randomness;
using _Project.Composition.Startup;
using _Project.Core.Save;
using _Project.Core.SceneManagement;
using _Project.Core.StateMachine;
using _Project.Core.Time;
using _Project.Infrastructure.Analytics;
using _Project.Infrastructure.Audio;
using _Project.Infrastructure.EloraSdk;
using _Project.Infrastructure.Leaderboards;
using _Project.Infrastructure.Randomness;
using _Project.Infrastructure.SceneManagement;
using _Project.Infrastructure.StateMachine;
using _Project.Infrastructure.Time;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Composition
{
    public class RootLifetimeScope : LifetimeScope
    {
        [SerializeField] private LocalizationConfig _localizationConfig;
        [SerializeField] private AudioAsset _gameplayMusic;

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterConfigs(builder);
            RegisterServices(builder);
            RegisterPlatform(builder);
            RegisterStorage(builder);
            RegisterStateMachine(builder);
            RegisterStates(builder);
        }

        private void RegisterConfigs(IContainerBuilder builder)
        {
            builder.RegisterInstance(_localizationConfig);
        }

        private void RegisterStorage(IContainerBuilder builder)
        {
            builder.Register<EloraProgressStorage>(Lifetime.Singleton).As<IProgressStorage>();
            builder.Register<EloraSettingsStorage>(Lifetime.Singleton).As<ISettingsStorage>();
        }

        private void RegisterPlatform(IContainerBuilder builder)
        {
            builder.Register<EloraSdkInitializer>(Lifetime.Singleton).As<IPlatformInitializer>();
            builder.Register<EloraPlayerAccount>(Lifetime.Singleton).As<IPlayerAccount>();
            builder.RegisterEntryPoint<AppMetricaTracker>().As<IAnalyticsTracker>();
            builder.Register<EloraAnalyticsService>(Lifetime.Singleton).As<IAnalyticsService>();
            builder.Register<EloraLocalizationService>(Lifetime.Singleton).As<ILocalizationService>();
            builder.Register<EloraLeaderboardService>(Lifetime.Singleton).As<ILeaderboardService>();
            builder.RegisterEntryPoint<EloraPurchaseService>().As<IPurchaseService>();
            builder.Register<EloraAdvertisingService>(Lifetime.Singleton).As<IAdvertisingService>();
            builder.Register<StickyBannerMetrics>(Lifetime.Singleton);
            builder.RegisterEntryPoint<EloraScreenBanner>().As<IScreenBanner>();
        }

        private void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<SceneLoader>(Lifetime.Singleton).As<ISceneLoader>();
            builder.Register<LoadingProgress>(Lifetime.Singleton);
            builder.Register<AudioService>(Lifetime.Singleton).As<IAudioService>();
            builder.Register<UnityRandomSource>(Lifetime.Singleton).As<IRandomSource>();
            builder.Register<TimeService>(Lifetime.Singleton).As<ITimeService>();
            builder.Register<EloraClock>(Lifetime.Singleton).As<IClock>();
            builder.RegisterEntryPoint<EloraPlatformPause>().As<IPlatformPause>();
            builder.Register<AvatarLoader>(Lifetime.Singleton).As<IAvatarLoader>();
        }

        private void RegisterStateMachine(IContainerBuilder builder)
        {
            builder.Register<StateFactory>(Lifetime.Singleton).As<IStateFactory>();
            builder.Register<GameStateMachine>(Lifetime.Singleton).As<IGameStateMachine>();
        }

        private void RegisterStates(IContainerBuilder builder)
        {
            builder.Register<BootstrapState>(Lifetime.Transient);
            builder.Register<LoadRunState>(Lifetime.Transient);
            builder.Register<RunState>(Lifetime.Transient).WithParameter<AudioAsset>(_gameplayMusic);
        }
    }
}
