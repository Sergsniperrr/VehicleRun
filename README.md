# UnityTemplate: устройство шаблона

Заготовка Unity-проекта под WebGL для площадок, подключённых через Elora SDK (Яндекс Игры, YouTube Playables). В шаблоне готовы контейнер зависимостей, конечный автомат запуска, загрузка сцен и платформенные сервисы. Игрового кода нет: он пишется в сборках `Features` и `UI`.

Unity 2022.3.62f2 (LTS), цель сборки WebGL, 2D-проект на Built-in Render Pipeline.

Здесь описан каркас: структура, композиция, запуск, сцены и старт нового проекта. Отдельные документы по системам лежат в `Docs/`:

- [Тех.план игры](Docs/TechPlan.md)
- [Игровые конфиги](Docs/Configs.md)
- [Игровая логика](Docs/Gameplay.md)
- [Локализация](Docs/Localization.md)
- [Звук: AudioService](Docs/Audio.md)
- [Аналитика, реклама и сохранения](Docs/Analytics-Ads-Saves.md)

---

## 1. Стек

| Компонент | Версия | Назначение | Документация |
|---|---|---|---|
| VContainer | 1.19.0 | контейнер зависимостей, композиция | [vcontainer.hadashikick.jp](https://vcontainer.hadashikick.jp) |
| UniTask | 2.5.11 | async/await без аллокаций | [github.com/Cysharp/UniTask](https://github.com/Cysharp/UniTask) |
| Elora SDK | 1.7.2 | реклама, покупки, сохранения, язык, пауза, игровые события площадки; свой WebGL-шаблон с экраном загрузки | [meepifiev.github.io/com.elora.sdk](https://meepifiev.github.io/elora-sdk/) |
| Яндекс.Метрика | jslib | свои события в WebGL-сборке | [yandex.com/support/metrica](https://yandex.com/support/metrica/) |
| 2D (`com.unity.feature.2d`) | 2.0.1 | спрайты, Sprite Atlas, Tilemap, Sprite Shape, 2D Animation, импорт PSD и Aseprite, Pixel Perfect | [docs.unity3d.com](https://docs.unity3d.com/2022.3/Documentation/Manual/2DFeature.html) |
| TextMeshPro | 3.0.7 | текст, TMP Essentials импортированы | [docs.unity3d.com](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html) |
| DOTween Pro | 1.0.430 (DOTween 1.3.030) | твины и анимации | [dotween.demigiant.com](https://dotween.demigiant.com/documentation.php) |
| Odin Inspector | 4.0.2.3 | инспекторы, сериализация, editor-тулзы | [odininspector.com](https://odininspector.com/documentation) |
| FlatKit | 4.9.12 | стилизованный шейдинг, импортирован вариант Built-in RP | [flatkit.dustyroom.com](https://flatkit.dustyroom.com) |
| SceneSwitcher Pro | 1.x | переключение сцен из тулбара редактора | [Asset Store](https://assetstore.unity.com/packages/tools/gui/scene-switcher-pro-313355) |
| MCP for Unity (CoplayDev) | git, ветка main | управление открытым редактором из AI-агента | [github.com/CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp) |

Наши системы: Audio (`Core/Audio` + `Infrastructure/Audio`), Analytics (`Core/Analytics` + `Infrastructure/EloraSdk`, репортеры Яндекс.Метрика и Elora SDK), FSM (`Core/StateMachine` + `Composition/Startup`).

---

## 2. Структура проекта

```
Assets/
├── _Project/                          весь код и данные игры
│   ├── Art/Placeholders/              ассеты из выгрузки референса, большая часть остаётся в игре (Docs/TechPlan.md, 3.3)
│   ├── Audio/                         AudioMixers/AudioMixer.mixer (Master, Music, SFX), Music/ (музыка геймплея), VFX/ (звуки игры и GameSoundsConfig)
│   ├── Configs/Game/                  GameConfig и конфиги машин, экономики, гаража, трассы, турбо и уровня игрока (Docs/Configs.md; IapCatalogConfig — витрина покупок)
│   ├── Configs/Localization/          LocalizationConfig.asset, таблица переводов
│   ├── Fonts/                         Kabel_1.asset — шрифт игры; Nunito/, Baloo/ — прежний шрифт и шрифт референса (Docs/Localization.md, раздел 1)
│   ├── Plugins/WebGL/                 YandexMetrica.jslib
│   ├── Prefabs/                       RootLifetimeScope.prefab (корневой контейнер); Game/: GarageSlot, TrackVehicle, PayoutPopup; UI/: ShopRow, CatalogCard, IapProductCard
│   ├── Scenes/                        Bootstrap.unity, Loading.unity, Game.unity
│   ├── Sprites/                       листы машин VehicleSideView и VehicleTopView (спрайты Vehicle_NN_Garage и Vehicle_NN_Track), коробка Box_Closed и Box_Open
│   └── Scripts/
│       ├── Editor/                    сборка _Project.Editor: проверка конфигов, симулятор баланса
│       ├── Tests/EditMode/            сборка _Project.Tests.EditMode
│       └── Runtime/
│           ├── Core/                  интерфейсы и модели, не знает про SDK
│           ├── Infrastructure/        реализации: Elora SDK, аудио, сцены, время, случайные числа, FSM, время для шейдеров
│           ├── Features/              игровые механики: гараж и раскладка полок, ранги и уровень игрока, монеты, поставка коробок, трасса и доход, турбо, звуки игры, настройки громкости, экземпляры, команды, сохранение прогресса; виды гаража и трассы, всплывающая надпись (Docs/Gameplay.md)
│           ├── UI/                    интерфейс: LocalizedText, отступ кадра под баннер рекламы; HUD: монеты, доход, уровень игрока, кнопка коробки, таймер поставки, турбо; очередь окон и окна: переработка, карточка машины, магазин, каталог, настройки, левелап, новая машина; звуки интерфейса
│           └── Composition/           LifetimeScope, стартовые состояния, старт сцены Game
├── FlatKit/                           шейдеры и демо, unitypackage-файлы в git не попадают
├── Plugins/                           DOTween Pro, Odin Inspector, UniTask
├── Resources/                         DOTweenSettings.asset; EloraSDK/EloraSDKSettings.asset после создания конфигурации
├── SceneSwitcherPro/                  редакторская тулза
├── Settings/                          VContainerSettings.asset; EloraSDK/Configurations, конфигурации площадок
├── TextMesh Pro/                      ресурсы TMP Essentials
└── WebGLTemplates/EloraSDK/             шаблон страницы WebGL, ставится из окна Elora SDK
```

Папки `EloraSDK` в `Resources`, `Settings` и `WebGLTemplates` создаёт окно Elora SDK, в свежем шаблоне их нет (см. раздел 7).

Сборки (asmdef) и их ссылки:

| Сборка | Ссылается на | Что сюда кладём |
|---|---|---|
| `_Project.Core` | UniTask | интерфейсы сервисов, события аналитики, модели данных, ScriptableObject-конфиги |
| `_Project.Infrastructure` | Core, VContainer, UniTask, Elora.SDK | реализации интерфейсов Core, обёртки над SDK и Unity API |
| `_Project.Features` | Core, VContainer, UniTask, Unity.TextMeshPro, UnityEngine.UI | игровые механики и виды мира рядом с ними: гараж, трасса, экономика. `UnityEngine.UI` нужен ради `EventSystem`: через него идёт ввод гаража. Тряску коробки в слоте анимирует DOTween: его `DOTween.dll` подключается автоматически, отдельной ссылки в asmdef нет |
| `_Project.UI` | Core, Features, VContainer, UniTask, Unity.TextMeshPro, UnityEngine.UI | экраны, окна, компоненты интерфейса. Появление окон анимирует DOTween: его `DOTween.dll` подключается автоматически, отдельной ссылки в asmdef нет |
| `_Project.Composition` | Core, Infrastructure, Features, UI, VContainer, UniTask | регистрация в контейнере, состояния запуска |
| `_Project.Editor` | все сборки выше, только Editor | редакторские скрипты и тулзы |
| `_Project.Tests.EditMode` | Core, Features, UI, Test Framework, только Editor | EditMode-тесты логики. `UI` нужен тестам очереди окон |

Правила, которые держат структуру:

- интерфейс лежит в `Core`, реализация в `Infrastructure`, регистрация в `Composition`;
- `Core` не ссылается на Elora SDK. Если интерфейсу нужен тип из SDK, заведите свой класс данных в `Core`;
- игровой код (`Features`, `UI`) работает только через интерфейсы из `Core`;
- namespace повторяет путь папки: `Core/Localization` даёт `_Project.Core.Localization`, `UI/Localization` даёт `_Project.UI.Localization`.

---

## 3. Композиция: VContainer

### 3.1 Три контейнера

| Контейнер | Где | Что регистрирует |
|---|---|---|
| `RootLifetimeScope` | префаб `Assets/_Project/Prefabs/RootLifetimeScope.prefab` | все сервисы, автомат состояний и состояния |
| `BootstrapLifetimeScope` | сцена `Bootstrap` | точку входа `Bootstrapper` |
| `GameLifetimeScope` | сцена `Game` | `GameConfig` и его части, логику гаража, рангов, уровня игрока, экономики, трассы, турбо и инкассатора, правила жестов гаража, тик экономики, звуки игры и громкость, загрузку и запись сейва, новую игру, форматирование монет, очередь окон, окно подтверждения переработки и карточку машины, витрину покупок `IapCatalogConfig` с поддельным магазином `SimulatedIapShop`, старт сцены `GameStartup` → `GameSession` ([Docs/Gameplay.md](Docs/Gameplay.md), разделы 13 и 14) |

Корневой контейнер указан в `Assets/Settings/VContainerSettings.asset`. VContainer создаёт его один раз при старте, помечает `DontDestroyOnLoad` и делает родителем каждого `LifetimeScope` на сценах. Поле `Parent` у сценовых контейнеров оставляйте пустым: родитель приходит из настроек.

### 3.2 Что регистрирует RootLifetimeScope

```csharp
protected override void Configure(IContainerBuilder builder)
{
    RegisterConfigs(builder);
    RegisterServices(builder);
    RegisterAnalytics(builder);
    RegisterPlatform(builder);
    RegisterStorage(builder);
    RegisterStateMachine(builder);
    RegisterStates(builder);
}
```

*Это фактический код проекта, а не пример.*

| Интерфейс | Реализация | Lifetime | Метод регистрации |
|---|---|---|---|
| `LocalizationConfig` (инстанс) | ассет из поля `_localizationConfig` | Singleton | `RegisterConfigs` |
| `ISceneLoader` | `SceneLoader` | Singleton | `RegisterServices` |
| `LoadingProgress` (сам класс) | `LoadingProgress` | Singleton | `RegisterServices` |
| `IAudioService` | `AudioService` | Singleton | `RegisterServices` |
| `ITimeService` | `TimeService` | Singleton | `RegisterServices` |
| `FrameRateLimiter` (сам класс) | `FrameRateLimiter` | EntryPoint | `RegisterServices` |
| `IRandomSource` | `UnityRandomSource` | Singleton | `RegisterServices` |
| `YandexMetrica` (сам класс) | `YandexMetrica`, номер счётчика из поля `_yandexMetricaCounterId` | EntryPoint | `RegisterAnalytics` |
| `IPlatformInitializer` | `EloraSdkInitializer` | Singleton | `RegisterPlatform` |
| `IAnalyticsService` | `EloraAnalyticsService` | Singleton | `RegisterPlatform` |
| `ILocalizationService` | `EloraLocalizationService` | Singleton | `RegisterPlatform` |
| `IPurchaseService` | `EloraPurchaseService` | EntryPoint | `RegisterPlatform` |
| `IAdvertisingService` | `EloraAdvertisingService` | Singleton | `RegisterPlatform` |
| `StickyBannerMetrics` (сам класс) | `StickyBannerMetrics` (высота баннера) | Singleton | `RegisterPlatform` |
| `IScreenBanner` | `EloraScreenBanner` | EntryPoint | `RegisterPlatform` |
| `IProgressStorage` | `EloraProgressStorage` | Singleton | `RegisterStorage` |
| `ISettingsStorage` | `EloraSettingsStorage` | Singleton | `RegisterStorage` |
| `IStateFactory` | `StateFactory` | Singleton | `RegisterStateMachine` |
| `IGameStateMachine` | `GameStateMachine` | Singleton | `RegisterStateMachine` |
| `BootstrapState`, `LoadRunState`, `RunState` | сами классы | Transient | `RegisterStates` |

`BootstrapLifetimeScope` регистрирует одну строку:

```csharp
builder.RegisterEntryPoint<Bootstrapper>();
```

*Это фактический код проекта, а не пример.*

### 3.3 Куда регистрировать новое

| Что добавляете | Куда | Как |
|---|---|---|
| Сервис на всю игру | `RootLifetimeScope`, подходящий `Register*` | `builder.Register<Impl>(Lifetime.Singleton).As<IInterface>();` |
| Класс с `Start`, `Tick`, `Dispose` | `RootLifetimeScope` или `GameLifetimeScope` | `builder.RegisterEntryPoint<Impl>().As<IInterface>();` |
| Состояние автомата | `RootLifetimeScope.RegisterStates` | `builder.Register<MyState>(Lifetime.Transient);` |
| Объект только для игровой сцены | `GameLifetimeScope` | `builder.Register<LevelSession>(Lifetime.Singleton);` |
| Компонент со сцены | `GameLifetimeScope` | `builder.RegisterComponentInHierarchy<Hud>();` |

Точка входа (`RegisterEntryPoint`) нужна классу, который должен получать `Initialize()`, `Start()`, `Tick()` или `Dispose()` от контейнера без своего MonoBehaviour. Так зарегистрированы:

- `YandexMetrica`: в `Initialize()` поднимает счётчик Метрики;
- `EloraPurchaseService`: в `Start()` ждёт SDK и восстанавливает невыданные товары, в `Dispose()` отменяет ожидание;
- `EloraScreenBanner`: в `Start()` ждёт SDK и показывает баннер внизу экрана (прячет его, если куплено «без рекламы»), в `Dispose()` отменяет ожидание и отписывается от покупок.

### 3.4 Зависимости в MonoBehaviour

Обычные классы получают зависимости через конструктор. У MonoBehaviour конструктора нет, поэтому используется метод с атрибутом `[Inject]`:

```csharp
public class ResultScreen : MonoBehaviour
{
    private IAnalyticsService _analytics;

    [Inject]
    public void Construct(IAnalyticsService analytics)
    {
        _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

VContainer внедряет зависимости только в объекты, перечисленные в списке `Auto Inject Game Objects` у `LifetimeScope` на сцене. Добавьте туда корневой объект (например `Canvas`), внедрение пройдёт по всей его иерархии. Объекты, созданные в рантайме, создавайте через `IObjectResolver.Instantiate`, тогда внедрение сработает само.

---

## 4. Запуск: конечный автомат

### 4.1 Порядок запуска

| Шаг | Где | Что происходит |
|---|---|---|
| 1 | сцена `Bootstrap` | создаётся `RootLifetimeScope` со всеми сервисами, затем `BootstrapLifetimeScope` регистрирует `Bootstrapper` |
| 2 | `Bootstrapper.Start()` | вход в `BootstrapState` |
| 3 | `BootstrapState` | `await IPlatformInitializer.InitializeAsync()`, внутри `EloraSDK.Create()` и ожидание `EloraSDK.WhenReady` |
| 4 | `LoadRunState` | `await ISceneLoader.LoadAsync(SceneId.Game)` |
| 5 | `RunState` | `IAnalyticsService.ReportEvent(new GameReadyEvent())` и `GameplayStartedEvent`, площадка получает `GameReady` и старт геймплея. Сейв сцена `Game` загрузила раньше, при сборке своего контейнера |

До `EloraSDK.Create()` любое обращение к модулям SDK бросает `InvalidOperationException`. Весь код, который живёт на сцене `Game`, запускается уже после шага 3. `InitializeAsync` можно вызывать сколько угодно раз: SDK создаётся один раз, все вызовы ждут одну и ту же готовность. Этим пользуются сервисы рекламы и покупок в своём `Start()`.

`WhenReady` приходит всегда: модуль, который не ответил за 15 секунд, помечается `Failed` и дальше отвечает безопасными значениями.

```csharp
public async UniTask Enter()
{
    await _platformInitializer.InitializeAsync();

    _stateMachine.Enter<LoadRunState>();
}
```

*Это фактический код проекта (`BootstrapState`), приведён сокращённо.*

### 4.2 Из чего состоит автомат

```
Core/StateMachine/
├── IExitableState.cs      UniTask Exit()
├── IState.cs              UniTask Enter()
├── IPayloadState.cs       UniTask Enter(TPayload payload)
├── IStateFactory.cs       TState Create<TState>()
├── IGameStateMachine.cs   Enter<TState>(), Enter<TState, TPayload>(payload)
└── GameStateMachine.cs    реализация

Infrastructure/StateMachine/
└── StateFactory.cs        берёт состояние из контейнера через IObjectResolver
```

Смена состояния: автомат ждёт `Exit()` текущего состояния, создаёт новое через фабрику и вызывает его `Enter()`. Вызов `Enter<T>()` не ждёт завершения перехода, это `Forget()`, поэтому исключение внутри состояния попадёт в консоль через обработчик UniTask, а не в вызывающий код.

### 4.3 Как добавить состояние

Шаг 1. Класс состояния. Зависимости через конструктор, проверка на `null`:

```csharp
public class MenuState : IState
{
    private readonly IGameStateMachine _stateMachine;
    private readonly IAudioService _audio;
    private readonly AudioAsset _menuMusic;

    public MenuState(IGameStateMachine stateMachine, IAudioService audio, AudioAsset menuMusic)
    {
        _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        _audio = audio ?? throw new ArgumentNullException(nameof(audio));
        _menuMusic = menuMusic ?? throw new ArgumentNullException(nameof(menuMusic));
    }

    public UniTask Enter()
    {
        _audio.PlayMusic(_menuMusic);

        return UniTask.CompletedTask;
    }

    public UniTask Exit()
    {
        return UniTask.CompletedTask;
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Шаг 2. Регистрация в `RootLifetimeScope.RegisterStates`:

```csharp
builder.Register<MenuState>(Lifetime.Transient);
```

Шаг 3. Переход из другого состояния или из игрового кода:

```csharp
_stateMachine.Enter<MenuState>();
```

Состояние с данными реализует `IPayloadState<T>` и вызывается с аргументом:

```csharp
public class LoadLevelState : IPayloadState<int>
{
    private readonly IGameStateMachine _stateMachine;
    private readonly ISceneLoader _sceneLoader;

    public LoadLevelState(IGameStateMachine stateMachine, ISceneLoader sceneLoader)
    {
        _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
    }

    public async UniTask Enter(int levelIndex)
    {
        await _sceneLoader.LoadAsync(SceneId.Game);

        _stateMachine.Enter<PlayState, int>(levelIndex);
    }

    public UniTask Exit()
    {
        return UniTask.CompletedTask;
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Незарегистрированное состояние даст `VContainerException` при первом `Enter`: фабрика не найдёт тип в контейнере.

---

## 5. Сцены

| Сцена | Индекс в Build Settings | Что на ней |
|---|---|---|
| `Bootstrap` | 0 | `BootstrapLifetimeScope` |
| `Loading` | 1 | экран загрузки (задача владельца VEH-25), с 21.11.2026 оформлен как экран студии JTL и повторяет загрузчик страницы WebGL: `Main Camera`, `LoadingLifetimeScope`, `Canvas` с фоном `Background` (радиальный голубой градиент `Art/Branding/LoaderGradient.png`), логотипом `Logo` (`Art/Branding/JTLStudioLogo.png`, 480 × 480) и тонкой полосой загрузки `ProgressBar` 432 × 18 — `Slider`, синяя заливка на белой дорожке (`LoadingScreenView`). До этого на экране были название игры и мотороллер на фоне цвета песка. Показывается, пока грузится сцена `Game` |
| `Game` | 2 | `Main Camera` (ортографическая, базовый size 9,6, позиция (0, 0, -10), фон Solid Color цветом песка; `BannerSafeAreaView` поднимает её кадр над баннером рекламы, `WorldWidthFitter` отдаляет камеру на узких экранах, а `BackgroundCamera` чистит полосу под кадром), `GameLifetimeScope`, мир `World` (трасса, гараж, зона переработки) и `Canvas` с HUD. Устройство в [Docs/TechPlan.md](Docs/TechPlan.md), раздел 4.6 |

Переход между сценами с экраном загрузки делает `LoadRunState`: сообщает прогресс через `LoadingProgress` (`Core/SceneManagement`, singleton корневого контейнера), грузит `Loading`, затем `Game` с прогрессом. `SceneLoader.LoadAsync` принимает `IProgress<float>` и нормирует прогресс Unity (0…0,9) к 0…1, по нему `LoadingScreenView` заполняет полосу.

Проект настроен под 2D. В Project Settings, Editor стоят Default Behavior Mode 2D (картинки импортируются как спрайты, новые сцены создаются с ортографической камерой и без света) и Sprite Packer Mode Sprite Atlas V2. На сцене `Game` нет `Directional Light` и скайбокса, Environment Lighting задан цветом. 2D-света (`Light 2D`) в Built-in RP нет, он работает только в URP с 2D Renderer, поэтому спрайты рисуются материалом `Sprites-Default` без освещения.

Сцены загружаются по имени: `SceneLoader` вызывает `SceneManager.LoadSceneAsync(sceneId.ToString(), LoadSceneMode.Single)`. Значение перечисления `SceneId` обязано совпадать с именем файла сцены.

```csharp
public interface ISceneLoader
{
    UniTask LoadAsync(SceneId sceneId, Action loaded = null, CancellationToken cancellationToken = default);

    UniTask LoadAsync(SceneId sceneId, IProgress<float> progress, CancellationToken cancellationToken = default);
}
```

*Это фактический код проекта, а не пример.*

Колбэк `loaded` вызывается после загрузки сцены, если ожидание не отменили. Внутри состояний автомата он не нужен: код после `await` выполняется в тот же момент. При отмене `cancellationToken` метод бросает `OperationCanceledException`, но сцена всё равно догрузится: Unity не умеет прерывать `LoadSceneAsync`, отменяется только ожидание.

Как добавить сцену:

1. Создайте файл в `Assets/_Project/Scenes/`, например `Menu.unity`.
2. Добавьте `Menu` в `Core/SceneManagement/SceneId.cs`.
3. Добавьте сцену в File, Build Settings.
4. Положите на сцену объект с `LifetimeScope` (свой класс в `Composition`), иначе внедрение на этой сцене работать не будет.

Play Mode запускайте со сцены `Bootstrap`, переключаться удобно через тулбар SceneSwitcher Pro. Если стартовать сразу с `Game`, корневой контейнер создастся, но `Bootstrapper` не запустится: SDK не создан, загрузка сейва в `GameSession` бросит `InvalidOperationException`, автомат не стартует и `GameReady` площадке не уйдёт.

---

## 6. Сервисы

| Интерфейс | Реализация | Где описан |
|---|---|---|
| `IAnalyticsService`, `IAdvertisingService`, `IPurchaseService`, `IProgressStorage` | `Infrastructure/EloraSdk/*` | [Аналитика, реклама и сохранения](Docs/Analytics-Ads-Saves.md) |
| `ILocalizationService` | `EloraLocalizationService` | [Локализация](Docs/Localization.md) |
| `IAudioService` | `AudioService` | [Звук: AudioService](Docs/Audio.md) |
| `ISceneLoader` | `SceneLoader` | раздел 5 |
| `IPlatformInitializer` | `EloraSdkInitializer` | раздел 4.1 |
| `ITimeService` | `TimeService` | ниже |

`ITimeService` отдаёт `DeltaTime` и `Time` из `UnityEngine.Time`. Смысл обёртки в том, что игровая логика не зависит от статики Unity: в тестах сервис подменяется, а замедление времени делается в одном месте.

Частоту кадров задаёт `FrameRateLimiter` (`Infrastructure/Time`) — entry point `RootLifetimeScope`, который в `Start` ставит `Application.targetFrameRate = 60`. Без этого Android рисует 30 кадров в секунду: по умолчанию `targetFrameRate` равен −1, и на мобильных платформах это фиксированные 30 кадров ради батареи. `QualitySettings.vSyncCount` на Android и iOS игнорируется, поэтому уровни качества не трогаем. В редакторе значение действует только на окно Game.

Анимированным UI-шейдерам время даёт `ShineEffectClock` (`Infrastructure/Rendering`) — entry point `RootLifetimeScope`, который каждый кадр пишет `Shader.SetGlobalFloat("_UnscaledTime", Time.unscaledTime)`. Встроенное `_Time` для таких эффектов не годится: оно замирает вместе с `timeScale`, который SDK обнуляет на время рекламы и паузы. Шейдер подхватывает глобальную переменную только если она не объявлена в блоке Properties: у объявленного свойства материал всегда держит своё значение.

`Time.timeScale`, `AudioListener.volume` и `AudioListener.pause` принадлежат Elora SDK: он останавливает игру на время рекламы, оплаты и паузы площадки, а потом возвращает значения игры. Прямая запись в них перезапишется при следующей паузе. Понадобится замедление или своё меню паузы, добавьте в `ITimeService` свойство `Scale` и реализуйте его через `EloraSDK.Time.Scale`; громкость и тишину меню так же через `EloraSDK.Audio.Volume` и `EloraSDK.Audio.Paused`.

```csharp
public class TimeService : ITimeService
{
    public float DeltaTime => UnityEngine.Time.deltaTime;

    public float Time => UnityEngine.Time.time;
}
```

*Это фактический код проекта, а не пример.*

Микшер `Assets/_Project/Audio/AudioMixers/AudioMixer.mixer` с группами `Music` и `SFX` внутри `Master` уже создан (задача 0.6), его описывает [документ по звуку](Docs/Audio.md). В свежем шаблоне папки `Assets/_Project/Audio` нет: там микшер создаётся через Create, Audio Mixer.

---

## 7. Новый проект из шаблона

1. Клонируйте репозиторий в папку с именем игры и уберите привязку к шаблону:

    ```bash
    git clone https://github.com/meepifiev/UnityTemplate.git MyGame
    cd MyGame
    git remote remove origin
    ```

2. Project Settings, Player: `Product Name`, `Company Name` (сейчас `GOLTECH STUDIO`), `Version`.
3. Проект уже настроен под 2D (см. раздел 5). Для 3D-игры верните `Edit, Project Settings, Editor, Default Behavior Mode` в 3D, сделайте камеру на сцене `Game` перспективной, добавьте `Directional Light` и уберите пакет `com.unity.feature.2d`, если он не нужен.
4. В Unity Hub у редактора 2022.3.62f2 должен стоять модуль целевой площадки: Android Build Support (с OpenJDK и Android SDK & NDK Tools) для RuStore, WebGL Build Support для веб-площадок.
5. Elora SDK, окно `Elora SDK, Toolkit`:
    - Configurations, New configuration: выберите площадку. Первая конфигурация становится активной, ставит define-символ (`ELORASDK_RUSTORE`, `ELORASDK_YANDEX_GAMES` и подобные) и пресет Player Settings, создаёт `Resources/EloraSDK/EloraSDKSettings.asset`;
    - Modules: для RuStore выберите провайдеров Purchases (`RuStorePaymentsProvider`, нужны Console Application Id и Deeplink Scheme из консоли RuStore), Review и Ads (`YandexMobileAdsProvider`, по умолчанию демо-блоки Яндекса);
    - Template, Install: только для веб-площадок, шаблон страницы в `Assets/WebGLTemplates/EloraSDK`;
    - Languages: языки проекта Russian и English, Default language English (см. [Локализация](Docs/Localization.md));
    - Purchases: товар `no_ads`, тип Non-consumable, если в игре будет покупка «без рекламы».
6. Аналитика: сейчас `EloraAnalyticsService` только пишет события в лог. Систему аналитики для Android ещё не выбрали.
7. Заполните `LocalizationConfig.asset`, создайте микшер и ассеты звуков.
8. FlatKit: импортирован вариант Built-in RP. Файлы `[Render Pipeline] *.unitypackage` в git не хранятся (`.gitignore`), при необходимости берите их из Asset Store.
9. Сборка: окно Elora SDK, раздел Build, кнопка Build Project. Красная проверка в этом разделе блокирует сборку.

Бинарные файлы (`png`, `psd`, `fbx`, `wav`, `dll`, `pdf` и другие) идут через Git LFS по правилам из `.gitattributes`. `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj`, `*.sln` в git не попадают.

---

## 8. Инструменты редактора

| Инструмент | Как пользоваться |
|---|---|
| Elora SDK Toolkit | меню `Elora SDK, Toolkit`: конфигурации площадок, сборка, симуляция ответов площадки в редакторе, шаблон страницы, товары, языки, просмотр и очистка сейва |
| Проверка конфигов | меню `_Project, Validate Game Config`. Та же проверка запускается перед каждой сборкой и останавливает её при ошибке, см. [Docs/Configs.md](Docs/Configs.md) |
| Симулятор баланса | меню `_Project, Balance, Run Simulation`: проигрывает сценарии ГДД 10 ботом на логике игры и пишет отчёт `Docs/Balance/SimulationReport.md`, см. [Docs/Configs.md](Docs/Configs.md), раздел 4 |
| SceneSwitcher Pro | кнопки сцен в тулбаре редактора, список настраивается в `Assets/SceneSwitcherPro/` |
| Odin Inspector | атрибуты `[Button]`, `[ShowInInspector]`, `[Required]` в любых MonoBehaviour и ScriptableObject |
| DOTween Pro | настройки в `Assets/Resources/DOTweenSettings.asset`; после обновления пакета откройте `Tools, Demigiant, DOTween Utility Panel` и нажмите Setup |
| TextMeshPro | шрифт игры `Assets/_Project/Fonts/Kabel_1.asset` с кириллицей (до 11.11.2026 — `Fonts/Nunito/Nunito-ExtraBold SDF.asset`), назначается в компоненте явно; шрифт по умолчанию в настройках TMP остался `LiberationSans SDF` без кириллицы (см. [Docs/Localization.md](Docs/Localization.md), раздел 1) |
| MCP for Unity | пакет `com.coplaydev.unity-mcp` подключает открытый редактор к AI-агенту: сцены, объекты, консоль, тесты. Сервер запускается вместе с редактором и слушает `http://127.0.0.1:8080/mcp`. Claude Code подключается к нему локальной настройкой: откройте `Window, MCP for Unity, Toggle MCP Window` (Ctrl+Shift+M), выберите Claude Code и нажмите Configure. Окно выполнит `claude mcp add --scope local` для сервера `UnityMCP` и уберёт его из остальных областей, в том числе из `.mcp.json`, поэтому в репозитории этой настройки нет и каждый делает её у себя. Инструменты появляются в сессии, начатой при открытом редакторе |

---

## 9. Как проверить, что шаблон работает

| Что проверяем | Как |
|---|---|
| Запуск | Play со сцены `Bootstrap`: через секунду загружается `Game`, ошибок в консоли нет |
| Контейнер | в иерархии в `DontDestroyOnLoad` есть объект `RootLifetimeScope` |
| SDK | в консоли строки с префиксом `[Elora SDK]`: старт с версией и площадкой, состояние модулей. Ошибка `Settings were not found at Resources/EloraSDK/EloraSDKSettings` значит, что конфигурация ещё не создана, SDK работает без площадки |
| Компиляция | после перекомпиляции в консоли нет ошибок и предупреждений. В пустой сборке без скриптов Unity предупреждает «Assembly for Assembly Definition File ... will not be compiled», это не ошибка |
| Площадка | в строке старта SDK указана активная площадка: `[Elora SDK] Elora SDK 0.0.2 starts on RuStore.` |

---

## 10. Типичные ошибки

| Что произойдёт | Причина | Как исправить |
|---|---|---|
| `NullReferenceException` в `Start` у компонента с `[Inject]` | объект не в `Auto Inject Game Objects` | добавьте корневой объект в список у `LifetimeScope` сцены |
| `VContainerException: No such registration of type` при `Enter<T>` | состояние не зарегистрировано | добавьте `builder.Register<T>(Lifetime.Transient)` в `RegisterStates` |
| `InvalidOperationException` из `SceneLoader` | имя сцены не совпадает с `SceneId` или сцены нет в Build Settings | проверьте имя файла и Build Settings |
| `VContainerParentTypeReferenceNotFound`, сцена не стартует | у `LifetimeScope` заполнено поле `Parent` типом, которого нет на сцене | очистите поле, родитель приходит из `VContainerSettings` |
| `InvalidOperationException: EloraSDK.Create() must run before the SDK is used.` | код обратился к `EloraSDK` раньше `IPlatformInitializer.InitializeAsync()` | вызывайте SDK только через сервисы и только со сцены `Game` или после `await InitializeAsync()` |
| `[Elora SDK] Settings were not found at Resources/EloraSDK/EloraSDKSettings` | не создана конфигурация площадки | окно Elora SDK, Configurations, New configuration |
| Покупка сразу уходит в ошибку | товара нет в каталоге Elora SDK | объявите его в окне Elora SDK, раздел Purchases |
| Play со сцены `Game` ничего не запускает | `Bootstrapper` живёт на сцене `Bootstrap` | стартуйте с `Bootstrap` |
| В WebGL-сборке `VContainerException: Type does not found injectable constructor`, в Play Mode всё работает | IL2CPP вырезал конструктор: его вызывает только контейнер через рефлексию. Сборки проекта защищает `Assets/_Project/link.xml` | новую сборку (asmdef) с классами для контейнера добавьте в `link.xml` строкой `<assembly fullname="..." preserve="all" />` |
| Ошибки компиляции после добавления папки в `Features` | скрипт ссылается на сборку, которой нет в asmdef | добавьте ссылку в `_Project.Features.asmdef` или вынесите интерфейс в `Core` |
