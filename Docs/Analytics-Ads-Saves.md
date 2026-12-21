# Аналитика, реклама и сохранения

Как устроены три платформенных сервиса, как ими пользоваться из игрового кода и как их дополнять.

Elora SDK 1.7.2 (пакет `com.elora.sdk`), контейнер зависимостей VContainer 1.19.0, асинхронность на UniTask.

Документация Elora SDK: [meepifiev.github.io/elora-sdk](https://meepifiev.github.io/elora-sdk/), всё одним файлом для ИИ-ассистента: [llms.txt](https://meepifiev.github.io/elora-sdk/llms.txt)

---

## 1. Как всё устроено

Правило одно: **интерфейс лежит в `Core`, реализация в `Infrastructure`, регистрация в `Composition`**. Игровой код никогда не обращается к `EloraSDK` напрямую, только через интерфейсы из `_Project.Core`.

```
Assets/_Project/Scripts/Runtime/
├── Core/                          сборка _Project.Core, на Elora SDK НЕ ссылается
│   ├── Advertising/IAdvertisingService.cs
│   ├── Analytics/IAnalyticsService.cs, IAnalyticsReporter.cs, IAnalyticsEvent.cs, IAnalyticsTracker.cs, PlayerSnapshot.cs
│   ├── Analytics/Events/ события хода игры и игровые события (раздел 2.6)
│   ├── Purchasing/IPurchaseService.cs
│   ├── Leaderboards/ILeaderboardService.cs, LeaderboardRow.cs, LeaderboardTable.cs
│   ├── Save/IProgressStorage.cs, GameSave.cs и вложенные DTO
│   └── Platform/IPlatformInitializer.cs
├── Infrastructure/                сборка _Project.Infrastructure, ссылается на Elora.SDK и AppMetrica
│   ├── Analytics/AppMetricaTracker.cs
│   ├── EloraSdk/EloraAdvertisingService.cs
│   ├── EloraSdk/EloraAnalyticsService.cs
│   ├── EloraSdk/EloraPurchaseService.cs
│   ├── EloraSdk/EloraProgressStorage.cs
│   ├── EloraSdk/EloraLeaderboardService.cs
│   └── EloraSdk/EloraSdkInitializer.cs
├── Features/                      сборка _Project.Features
│   └── Analytics/GameAnalytics.cs
├── UI/                            сборка _Project.UI
│   └── Windows/WindowGameplayReporter.cs
└── Composition/
    ├── RootLifetimeScope.cs       здесь регистрируются все сервисы
    ├── GameLifetimeScope.cs       здесь регистрируются сборщики событий
    └── Startup/                   BootstrapState → LoadRunState → RunState
```

**Почему так.** У сборки `_Project.Core` нет ссылки на `Elora.SDK`, это сделано специально, чтобы типы SDK не попадали в игровой код. Если новому интерфейсу в `Core` вдруг понадобился тип из SDK, значит интерфейс спроектирован неправильно: заведите свой простой класс с данными в `Core`.

### Порядок запуска

| Шаг | Где | Что происходит |
|---|---|---|
| 1 | Сцена `Bootstrap` | `BootstrapLifetimeScope` регистрирует `Bootstrapper`; `RootLifetimeScope` (префаб `Assets/_Project/Prefabs/RootLifetimeScope.prefab`) регистрирует все сервисы |
| 2 | `Bootstrapper.Start()` | Вход в состояние `BootstrapState` |
| 3 | `BootstrapState` | `await IPlatformInitializer.InitializeAsync()`, внутри `EloraSDK.Create()` и `EloraSDK.WhenReady(...)` |
| 4 | `LoadRunState` | Загрузка сцены `Game` |
| 5 | `RunState` | `analytics.ReportEvent(new GameReadyEvent())`, затем `GameplayStartedEvent`: игрок на поле |

Главное правило Elora SDK: **до `EloraSDK.Create()` любое обращение к модулям бросает `InvalidOperationException`**. Без исключений читаются только `EloraSDK.IsCreated`, `IsReady`, `Version` и `LogLevel`. Создание SDK спрятано в `EloraSdkInitializer`, а ожидание стоит в `BootstrapState`, поэтому весь код, который запускается со сцены `Game`, уже в безопасности.

`InitializeAsync` можно вызывать сколько угодно раз: SDK создаётся один раз, все вызовы ждут одну и ту же готовность. Сервисы рекламы и покупок пользуются этим в своём `Start()`. Готовность приходит всегда: модуль, который не ответил за 15 секунд, помечается `Failed` и дальше отвечает безопасными значениями, без исключений.

---

## 2. Аналитика

### 2.1 Два канала

| Канал | Через что | Что отправляет | Где работает |
|---|---|---|---|
| Elora SDK | `EloraSDK.GameEvents` | Ход игры: `GameReady`, `GameplayStarted`, `GameplayStopped` | Везде. В редакторе работает симуляция SDK |
| Свои события | `IAnalyticsTracker` → AppMetrica, плюс строка в консоль с префиксом `[Analytics]` | Любые свои цели с параметрами | Уходят из Android-сборки. В редакторе пакет подставляет пустую реализацию, поэтому видна только строка в консоли |

Оба канала спрятаны за одним классом `EloraAnalyticsService`. Он реализует сразу два интерфейса: `IAnalyticsService` (его видит игровой код) и `IAnalyticsReporter` (через него события отправляют себя). Свои события он отдаёт трекеру `IAnalyticsTracker`, за которым стоит AppMetrica (раздел 2.5).

### 2.2 Как это работает

```
Игровой код → IAnalyticsService.ReportEvent(событие)
                    ↓
              событие.Report(reporter)      ← событие само знает, ЧТО и с какими данными отправить
                    ↓
              EloraAnalyticsService           ← сервис знает, КУДА отправить
                    ↓
              EloraSDK.GameEvents | IAnalyticsTracker → AppMetrica
```

Каждое событие это отдельный маленький класс. Данные передаются ему в конструкторе. Игровому коду не нужно знать ни названий событий, ни того, в какую систему они уходят.

### 2.3 Как пользоваться

Запросите `IAnalyticsService` через конструктор (обычный класс):

```csharp
using _Project.Core.Analytics;
using _Project.Core.Analytics.Events;

public class LevelSession
{
    private readonly IAnalyticsService _analytics;

    public LevelSession(IAnalyticsService analytics)
    {
        _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
    }

    public void StartLevel()
    {
        _analytics.ReportEvent(new GameplayStartedEvent());
    }

    public void StopLevel()
    {
        _analytics.ReportEvent(new GameplayStoppedEvent());
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Или через `[Inject]` (если это MonoBehaviour и на сцене есть `LifetimeScope`):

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

`GameplayStarted` и `GameplayStopped` вызываются при старте и завершении уровня, а также при открытии и закрытии своего меню паузы. В нашей игре уровней нет: `GameplayStarted` отправляет `RunState` сразу после `GameReady`, когда игрок попал на поле, а `GameplayStopped` — выход из `RunState`. На время полноэкранного окна (каталог, окружение, магазин, настройки) геймплей останавливает `WindowGameplayReporter`: он слушает очередь окон `WindowQueue` и отправляет `GameplayStoppedEvent`, когда наверху полноэкранное окно, и `GameplayStartedEvent`, когда его не стало (решение 19 тех.плана, [Gameplay.md](Gameplay.md), раздел 13). Небольшие окна — карточка машины, подтверждение, сообщение — геймплей не останавливают. Яндекс получает их как `GameplayAPI.start()` и `stop()`, на YouTube меняется только внутреннее состояние SDK. На время рекламы и паузы площадки SDK сам останавливает геймплей и возобновляет его после, вручную это делать не нужно. Повторный вызов с тем же состоянием ничего не отправляет.

### 2.4 Как добавить своё событие

**Шаг 1.** Создайте класс события в `Core/Analytics/Events/`:

```csharp
namespace _Project.Core.Analytics.Events
{
    public class LevelCompletedEvent : IAnalyticsEvent
    {
        private readonly int _levelIndex;
        private readonly float _damage;
        private readonly int _throwsLeft;

        public LevelCompletedEvent(int levelIndex, float damage, int throwsLeft)
        {
            _levelIndex = levelIndex;
            _damage = damage;
            _throwsLeft = throwsLeft;
        }

        public void Report(IAnalyticsReporter reporter)
        {
            reporter.ReportDesignEvent("level_completed", new Dictionary<string, string>
            {
                ["level"] = _levelIndex.ToString(),
                ["damage"] = Mathf.RoundToInt(_damage).ToString(),
                ["throws_left"] = _throwsLeft.ToString(),
            });
        }
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

**Шаг 2.** Вызовите его из игрового кода:

```csharp
_analytics.ReportEvent(new LevelCompletedEvent(_levelIndex, _session.CurrentDamage, _session.ThrowsLeft));
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Всё. Регистрировать событие в контейнере не нужно, оно создаётся обычным `new`. Если событию нужны общие поля (раздел 2.6), первым параметром берите `PlayerSnapshot` и начинайте `Report` со строки `Dictionary<string, string> data = _snapshot.ToData();`, а отправляйте событие из `GameAnalytics`, а не из игровой механики: механика поднимает обычное C#-событие, аналитика на него подписывается. Прежде чем добавлять событие, ответьте, какое решение вы примете по его данным: список держим коротким намеренно.

> **А когда добавлять новый метод в `IAnalyticsReporter`?** Почти никогда. Свой метод нужен, только если событие должно уйти в особый метод SDK, как `GameplayStarted`, который площадка понимает по-своему. Обычные игровые события отправляйте через `ReportDesignEvent`, иначе интерфейс разрастётся до сотни методов.
>
> Если всё же добавили метод в `IAnalyticsReporter`, не забудьте реализовать его в `EloraAnalyticsService`, иначе проект не соберётся.

Значения параметров всегда строки. Числа приводите к строке сами (`ToString()`).

### 2.5 Куда уходят свои события

В AppMetrica. Между игрой и SDK Яндекса стоит маленький контракт `IAnalyticsTracker` (`Core/Analytics`) с реализацией `AppMetricaTracker` (`Infrastructure/Analytics`).

```csharp
public void ReportDesignEvent(string eventName, Dictionary<string, string> eventData)
{
    Debug.Log(LogPrefix + eventName + " " + Describe(eventData));
    _tracker.Track(eventName, eventData);
}
```

*Это фактический код проекта, а не пример.*

**Пакет.** `io.appmetrica.analytics` 6.10.0 из OpenUPM (реестр уже был заведён ради рекламы). Нативные зависимости ставит External Dependency Manager: в `Assets/Plugins/Android/mainTemplate.gradle` он прописал `io.appmetrica.analytics:analytics:8.4.1` и `androidx.annotation`. Версию 8.0.0, которую тянул пакет рекламы Yandex Mobile Ads, он закомментировал сам — конфликта нет. Метаданные плагина в `AndroidManifest.xml` пакет добавляет при сборке, руками манифест править не нужно.

**Ключ приложения** лежит константой `ApiKey` в `AppMetricaTracker`: сгенерированный SDK файл с настройками в наши сборки не попадает, а ключ AppMetrica и так уходит в APK. Менять ключ — одна строка в этом классе.

**Когда включается.** `AppMetricaTracker` зарегистрирован точкой входа в `RootLifetimeScope` и в `Start()` вызывает `AppMetrica.Activate(new AppMetricaConfig(ApiKey))`. Это происходит на сцене `Bootstrap`, то есть при запуске игры. Ждать Elora SDK не нужно: AppMetrica от него не зависит.

**Параметры события.** AppMetrica принимает их строкой JSON, поэтому `AppMetricaTracker` сам собирает `Dictionary<string, string>` в плоский JSON и экранирует кавычки, слеши и управляющие символы.

**В редакторе ничего не отправляется.** Пакет выбирает реализацию по платформе: вне Android и iOS это пустая заглушка `AppMetricaDummy`, все вызовы молча проходят мимо. Поэтому проверять события нужно на Android-сборке, а в редакторе смотреть на строки `[Analytics]` в консоли.

**Доход с рекламы.** Пакет Yandex Mobile Ads тянет адаптер `com.yandex.mobileads.appmetrica.adrevenue.adapter`, и AppMetrica умеет собирать доход от показов автоматически. Это не проверено на сборке: включение смотреть в окне `Assets › AppMetrica › Settings`.

**Что было.** До перехода на RuStore свои цели уходили в Яндекс.Метрику: класс `YandexMetrica` поднимал счётчик через `Assets/_Project/Plugins/WebGL/YandexMetrica.jslib`, номер счётчика задавался на префабе `RootLifetimeScope`. На Android этот путь не работает — `[DllImport("__Internal")]` есть только в WebGL, — поэтому класс, jslib и поле на префабе убраны. Веб-Метрика и AppMetrica это разные системы: поле `Yandex Metrica Counter` в конфигурации площадки к AppMetrica отношения не имеет и оставлено пустым.

**Какие события шлёт игра** — раздел 2.6, воронка отвалов — раздел 2.7.

### 2.6 Какие события шлёт игра

Событий намеренно мало: только то, по чему принимают решения. Общие поля есть у каждого: их кладёт `PlayerSnapshot` (`Core/Analytics`), а снимок делает `GameAnalytics` в момент отправки.

| Поле | Что в нём |
|---|---|
| `max_rank` | высший открытый ранг машины, `RankProgress.MaxRank` |
| `level` | уровень игрока |
| `coins` | монеты в кошельке |
| `minutes` | полные минуты с начала сессии |

Все события собирает `GameAnalytics` (`Features/Analytics`): он подписан на игровые системы и создаёт классы событий из `Core/Analytics/Events`.

| Событие | Когда | Свои поля |
|---|---|---|
| `game_start` | старт игровой сцены | `new_player`, `save` (`new`, `loaded`, `backup`, `broken`) |
| `tutorial_1_send_to_track` … `tutorial_9_collector` | игрок вошёл в шаг обучения | `step` |
| `tutorial_done` | обучение кончилось | `last_step`, `skipped` |
| `rank_reached` | открыт новый ранг машины | `rank` |
| `box_bought` | коробка куплена за монеты | `rank`, `price`, `source` |
| `box_buy_failed` | покупка отклонена | `rank`, `reason` (`not_enough_coins`, `no_free_slot`, `rank_locked`) |
| `ad_reward_earned` | награда за ролик выдана | `placement` |

`placement` — это id награды из вызова `AdPresenter.ShowRewarded`: `turbo`, награда магазина.

**Чего намеренно нет** (владелец попросил 21.12.2026 оставить только основное): уровней игрока, кубков, переработки, турбо, открытия окон и самих показов рекламы. Уровень, ранг, монеты и минуты и так приходят в общих полях, а показы рекламы AppMetrica собирает сама через адаптер дохода от Yandex Mobile Ads. Вернуть любое из них — это класс события в `Core/Analytics/Events` и одна подписка в `GameAnalytics`; как было устроено, видно в коммите `a3be642`.

### 2.7 Воронка отвалов

Первая сессия читается по шагам обучения: игрок, который ушёл на третьем шаге, прислал `game_start`, `tutorial_1_send_to_track`, `tutorial_2_open_box`, `tutorial_3_merge` и больше ничего. Шаги вынесены в отдельные имена событий именно ради воронки: в отчёте AppMetrica их можно поставить шагами друг за другом, не настраивая условия по параметрам.

Порядок шагов: отправить машину на трассу → открыть коробку → слить две машины → улучшить трассу → купить коробку → переработать машину → подтвердить переработку → тап по машине на трассе → собрать заряд коллектора. Дальше `tutorial_done`, где `skipped` отделяет «прошёл» от «пропустил», а `last_step` показывает, на каком шаге нажали «пропустить».

После обучения воронка идёт по `rank_reached` с полем `rank`: это ответ на вопрос, до какого ранга игрок дожил. Сегменты по `max_rank`, `level` и `minutes` есть у любого события, поэтому отвал на конкретной покупке или награде за рекламу тоже виден.

Чего в воронке пока нет: событий конца сессии (их шлёт сам SDK как `GameplayStopped`) и подсказок при бездействии (задача VEH-57) — когда они появятся, под них нужно отдельное событие.

---

## 3. Реклама

### 3.1 Интерфейс

`Core/Advertising/IAdvertisingService.cs`:

```csharp
public interface IAdvertisingService
{
    void ShowInterstitial();
    void ShowRewarded(string rewardId, Action rewarded, Action closed);
}
```

*Это фактический код проекта, а не пример.*

`ShowInterstitial` показывает рекламу между уровнями, `ShowRewarded` рекламу за награду.

### 3.2 Реализация

`Infrastructure/EloraSdk/EloraAdvertisingService.cs`, обёртка над `EloraSDK.Ads`. Обычный singleton: баннером он больше не занимается, этим занят `EloraScreenBanner` (раздел 3.6).

```csharp
builder.Register<EloraAdvertisingService>(Lifetime.Singleton).As<IAdvertisingService>();
```

*Это фактический код проекта, а не пример.*

Что она делает сверх простого проброса вызовов:

1. **Смотрит на «без рекламы».** Если товар куплен (`IPurchaseService.AdsDisabled`), `ShowInterstitial()` просто ничего не делает.
2. **Упрощает награду.** SDK отдаёт один колбэк с `AdResult`. Сервис превращает его в два понятных: `rewarded` (вызывается только при `AdResult.Rewarded`) и `closed` (вызывается всегда).

Обратите внимание: реклама за награду **не** проверяет «без рекламы». Так и задумано: покупка не должна отбирать у игрока возможность получить награду за просмотр.

Остальное SDK делает сам. Пока реклама на экране, игра стоит на паузе: `Time.timeScale` равен 0, звук выключен, ввод не доходит до игры, геймплей для площадки остановлен.

**Своего интервала у рекламы на RuStore нет.** На Яндекс Играх интервалы между показами держала сама площадка (interstitial не чаще раза в 60 секунд). Yandex Mobile Ads так не делает: `ShowInterstitial()` показывает рекламу каждый раз, когда объявление загружено. Поэтому единственный ограничитель частоты — наш `AdPresenter` ниже, и его откат надо держать осознанно.

**Откуда реклама на RuStore.** Своей рекламы у площадки нет, её даёт отдельный пакет `com.elora.sdk.yandexmobileads` (Yandex Mobile Ads на Android) — провайдер `YandexMobileAdsProvider` выбирается в окне SDK, раздел Modules, Ads. Это рекламная сеть, а не площадка Яндекс Игр. Блоки задаются там же тремя полями (interstitial, rewarded, banner); пока в них демо-блоки Яндекса, которые всегда отдают тестовое объявление. Пустое поле выключает свой вид рекламы: `IsInterstitialSupported` и соседние считаются по непустому id.

### 3.3 Как пользоваться

Реклама за награду:

```csharp
public class ExtraThrowsButton : MonoBehaviour
{
    private const string RewardId = "extra_throws";
    private const int RewardedThrows = 3;

    [SerializeField] private Button _button;

    private IAdvertisingService _ads;
    private LevelSession _session;

    [Inject]
    public void Construct(IAdvertisingService ads, LevelSession session)
    {
        _ads = ads ?? throw new ArgumentNullException(nameof(ads));
        _session = session ?? throw new ArgumentNullException(nameof(session));
    }

    public void OnClick()
    {
        _button.interactable = false;

        _ads.ShowRewarded(
            rewardId: RewardId,
            rewarded: () => _session.AddThrows(RewardedThrows),
            closed: () => _button.interactable = true);
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Реклама между уровнями вызывается одной строкой и ничего не возвращает. Если куплено «без рекламы», вызов просто не сработает:

```csharp
_ads.ShowInterstitial();
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

**Что важно помнить:**

- `rewardId` обязателен: пустая строка даёт `ArgumentException` из SDK. На YouTube он уходит в `requestRewardedAd`, на Яндексе не используется. Храните такие метки константами в одном месте, не пишите строки прямо в местах вызова.
- `rewarded` обязателен: если передать `null`, вылетит `ArgumentNullException`. `closed` можно не передавать.
- Награду выдавайте **только** в `rewarded`, а кнопки и интерфейс возвращайте в рабочее состояние в `closed`. После успешного просмотра вызываются оба.
- Не показывайте рекламу между уровнями сразу после рекламы за награду и не ставьте её на каждый перезапуск уровня: площадки за это снижают доход.

**Общий таймер рекламы (`AdPresenter`, задача VEH-26).** Игровой код не вызывает `IAdvertisingService` напрямую, а идёт через `AdPresenter` (`Features/Ads`). Он держит общий таймер «сколько прошло с последней рекламы» (активное время, продвигает `EconomyTicker`) и гейтит интерстишел:

- `ShowRewarded(id, rewarded, closed)` показывает ревард и **сбрасывает таймер, когда показ закрылся** (решение владельца 20.12.2026; с 16.12.2026 по 20.12.2026 таймер не трогался). Сброс идёт в `OnRewardedClosed`, то есть на любом исходе показа, включая закрытие без награды;
- `TryShowInterstitial()` показывает интерстишел, только если с последней рекламы прошло не меньше `EconomyConfig.InterstitialCooldownSeconds` (240 секунд); показ сбрасывает таймер, метод возвращает, показали ли рекламу;
- `IsInterstitialReady` — готовность.

Таймер считает время с последней показанной рекламы: и интерстишел, и ревард отодвигают следующий интерстишел на полные 240 секунд, чтобы игрок не получал интер сразу после ролика за награду (решение владельца 20.12.2026). Поле осталось с прежним именем `_secondsSinceInterstitial`.

**Интерстишел показывает только магазин** (решение владельца 20.12.2026): `ShopWindow.OnRowBuyClicked` зовёт `TryShowInterstitial()` **после успешной покупки**, когда обучение не идёт. Кнопка коробки на основном экране рекламу больше не показывает: она нажимается чаще всего, и именно она делала рекламу навязчивой. Заодно ушёл старый изъян магазина — реклама больше не играет перед отказом покупки («Освободите место», «Не хватает N»).

Таймер стартует «не готов», то есть первые 240 секунд сессии интерстишела не будет; в сейв он не пишется, поэтому каждая сессия начинается с этой передышки. Через `AdPresenter` идут ещё ревард турбо (`TurboButtonView`) и ревард магазина (`ShopWindow`); у кнопок нет анимации нажатия, поэтому «реклама до анимации кнопки» выполняется тем, что показ идёт синхронно в обработчике клика. Откат рекламных предложений магазина (`ShopRewards`, видимость кнопок «беспл.»/«−50%») — отдельный таймер, не связан с этим.

### 3.4 Рядом: покупки

**Покупки отложены** (решение владельца 20.12.2026): они будут, но позже. Сервис, товар `no_ads` в настройках SDK и модуль RuStore Pay остаются в проекте; в конфигурации площадки пока стоит `UnsupportedPaymentsProvider`, поэтому сервис отдаёт `Unsupported`, а сборка не требует данных консоли RuStore. Как включить покупки обратно — в [журнале](Journal.md), раздел «Покупки отложены».

`Core/Purchasing/IPurchaseService.cs`:

```csharp
public interface IPurchaseService
{
    bool AdsDisabled { get; }

    string RemoveAdsPrice { get; }

    event Action Changed;

    void BuyRemoveAds();
}
```

*Это фактический код проекта, а не пример.*

Реализация `Infrastructure/EloraSdk/EloraPurchaseService.cs`. Сейчас поддержан один товар: `NoAdsProductId` это id товара в каталоге Elora SDK, `NoAdsOwnedKey` это отметка в сохранениях.

```csharp
private const string NoAdsProductId = "no_ads";
private const string NoAdsOwnedKey = "no_ads.owned";
```

*Это фактический код проекта, а не пример.*

Товар `no_ads` нужно объявить в окне Elora SDK, раздел Purchases, с типом Non-consumable. Без этого `Purchase` сразу уходит в ошибку: товара нет в каталоге. Если id на Яндексе другой, он задаётся в поле Yandex Games id. Кнопка Generate constants в том же разделе пишет классы `ProductIds` в `Assets/Scripts/Generated/`, но этот файл попадает в `Assembly-CSharp`, а наши сборки на неё сослаться не могут, поэтому id храните константами в `Infrastructure`.

Свойство `AdsDisabled` возвращает `true`, если сработало хотя бы одно из двух: в сохранениях есть отметка или площадка подтверждает покупку через `IsAlreadyPurchased`. После успешной покупки отметка записывается в `EloraSDK.Data` и поднимается событие `Changed`, на него реагирует рекламный сервис и прячет баннер. Сохраняет сейв и помечает покупку выданной сам SDK.

Свойство `RemoveAdsPrice` отдаёт цену `no_ads` строкой, которую уже отформатировала площадка: её выводят на кнопку покупки как есть. Вернётся пустая строка, если товара нет в каталоге Elora SDK, модуль покупок не в состоянии Ready (ещё не готов, не ответил или площадка без покупок, как YouTube) или площадка не вернула этот товар. Кнопку с пустой ценой лучше спрятать, чем показывать без цены.

Сервис зарегистрирован как точка входа: в `Start()` он ждёт SDK и вызывает `RestorePurchases`, а в `Dispose()` отменяет ожидание. Так возвращается покупка, которую игрок оплатил, но не получил: оборвалась связь или закрылась вкладка. На площадках без покупок (YouTube) восстановление пропускается.

Если понадобится второй товар, вынесите id товаров в настройку (ScriptableObject) и замените `BuyRemoveAds()` на `BuyProduct(string productId, Action onSuccess)`. Восстановление при этом тоже должно уметь выдавать любой товар, а не только `no_ads`. Расходуемые товары (монеты) начисляйте прибавлением к значению в `EloraSDK.Data`, а не присваиванием: SDK списывает такую покупку только после сохранения.

---

## 3.5 Лидерборд

> ⚠️ **На RuStore лидерборда нет, и с 21.12.2026 он выключен совсем** (указание владельца «лидерборд нужно отключить»): объект `Canvas/Hud/LeaderboardButton` в сцене `Game` выключен, а `LeaderboardScoreSubmitter` при `CanLoad = false` не зовёт `SetScore`. Чтобы вернуть лидерборд на площадке, где он есть, объект кнопки надо включить руками: на выключенном объекте `Start` не вызывается. Остальной код оставлен спящим: у мобильной площадки в Elora SDK нет провайдера лидербордов, и в Play Mode модуль сообщает `Leaderboards is Unsupported`, поэтому `CanLoad` возвращает `false`. Там же и вход в аккаунт: модуль `Player` на RuStore тоже `Unsupported`, поэтому `IPlayerAccount.IsSupported` равен `false` и окно не просит игрока войти. Ниже описано поведение на площадке, где лидерборд есть (Яндекс Игры) — оно вернётся, как только появится такая конфигурация.

`Core/Leaderboards/ILeaderboardService.cs`:

```csharp
public interface ILeaderboardService
{
    bool CanLoad { get; }

    void SubmitScore(long score);

    UniTask<LeaderboardTable> LoadAsync(CancellationToken cancellationToken);
}
```

*Это фактический код проекта, а не пример.*

Реализация `Infrastructure/EloraSdk/EloraLeaderboardService.cs` над `EloraSDK.Leaderboards` (задача владельца VEH-19). Лидерборд один, по всего заработанным монетам (`Wallet.TotalEarned`), id `total_coins`. `SubmitScore` вызывает `SetScore`, `LoadAsync` оборачивает колбэк `Load` (`topCount = 3`, `aroundCount = 3`) в `UniTask` через `UniTaskCompletionSource`. Строки SDK (`LeaderboardEntry`, `LeaderboardPage`) переводятся в свои модели `Core` (`LeaderboardRow`, `LeaderboardTable`), чтобы игровой код не видел типы SDK. `CanLoad` отражает готовность модуля площадки: по нему прячется кнопка лидерборда, молчит `LeaderboardScoreSubmitter` и окно показывает «Рейтинг пока пуст». На площадке без лидерборда (`Load` вернёт пустую страницу) кнопка не показывается.

**Что показывается: топ-3 и по три соседа игрока** (указание владельца 21.11.2026; до него — окно из 8 строк с игроком пятым). У площадки запрашиваются три лучших игрока и по три записи вокруг текущего. `SelectVisibleRows` оставляет строки с местом не ниже `TopCount = 3` и строки, чьё место отличается от места игрока не больше чем на `AroundCount = 3`; строки идут по месту. В общем случае это 10 строк: три лучших, три выше игрока, игрок (четвёртый снизу), три ниже. Если игрок близко к вершине, группы пересекаются и строк меньше (игрок на 2-м месте — пять строк: места 1–5); в конце таблицы ниже игрока строк меньше трёх. Между третьим местом и соседями игрока разделителя нет, разрыв виден по номерам мест. В редакторе-прототипе SDK отдаёт сплошной список: не больше трёх игроков выше (игрок четвёртый) и не больше трёх ниже, то есть до семи строк; разрыв мест и десять строк видны только на площадке. Число строк прототипа задаёт настройка симуляции SDK (`Elora SDK › Toolkit`, Simulation, Leaderboard entries above/below).

**Аватар игрока.** У записи SDK есть `AvatarUrl` (фото игрока с площадки), оно проброшено в `LeaderboardRow.AvatarUrl`. Картинку по URL грузит `IAvatarLoader` (`Core/Leaderboards`) / `AvatarLoader` (`Infrastructure/Leaderboards`) через `UnityWebRequestTexture`, с кэшем по URL; пустой или сорвавшийся URL даёт запасной значок. В редакторе-прототипе URL пустые, поэтому всегда виден запасной значок (силуэт `PictoIcon_User`); реальные аватары появляются только в сборке на площадке.

Счёт шлёт `LeaderboardScoreSubmitter` (`Features/Leaderboards`): раз в 30 секунд активного времени и при открытии окна, только если `TotalEarned` вырос. UI — `LeaderboardWindow` ([Gameplay.md](Gameplay.md), раздел 13).

**Лидерборд объявлен** в окне Elora SDK, раздел Modules, Leaderboards: игровой id `total_coins`, без имени площадки. `LeaderboardsService.ResolvePlatformId` подменяет игровой id именем площадки, если оно задано, поэтому в коде остаётся нейтральный `total_coins`. Прежняя привязка к техническому имени Яндекса `MaxMoneyLeaders` (16.12.2026) при переходе на RuStore убрана: вернуть её нужно будет вместе с конфигурацией Яндекс Игр. У YouTube Playables лидерборд один и id ему не нужен. SDK генерирует класс `LeaderboardIds` в `Assets/Scripts/Generated/`, но он попадает в `Assembly-CSharp`, а наши сборки его не видят, поэтому id хранится константой в `EloraLeaderboardService`.

Настройки лидерборда в консоли Яндекс Игр: название «Richest players», тип результата «Число», лучший результат — больше очков, точность 0. Переключатель «Основной лидерборд» выключен, то есть на карточке игры в каталоге лидерборд не показывается.

**Счёт уходит только у авторизованного игрока.** `LeaderboardsService.SetScore` у неавторизованного складывает счёт в `_deferredScores` и отправляет его, когда игрок авторизуется (событие `Authorized`). Поэтому окно лидерборда просит игрока войти (16.12.2026, решение владельца).

`IPlayerAccount` (`Core/Platform`) даёт три члена: `IsSupported`, `IsAuthorized` и `AuthorizeAsync`. Реализация `EloraPlayerAccount` (`Infrastructure/EloraSdk`) оборачивает `EloraSDK.Player`, колбэк `Authorize` превращается в `UniTask` через `UniTaskCompletionSource`. Регистрация — в `RootLifetimeScope.RegisterPlatform`.

`LeaderboardWindow` при открытии проверяет `IsSupported && IsAuthorized == false`: если так, вместо таблицы показывается текст `popup.leaderboard.signInHint` и зелёная кнопка «Войти» (`SignInButton` в сцене, подпись по ключу `popup.leaderboard.signIn` через `LocalizedText`). Нажатие зовёт `AuthorizeAsync`, на время запроса кнопка недоступна. При успехе кнопка прячется, счёт отправляется и грузится таблица; при отказе окно остаётся с кнопкой, и игрок может попробовать снова. Там, где модуль игрока не поддерживается (`IsSupported == false`), запроса нет и таблица грузится сразу.

### 3.6 Баннер внизу экрана

Баннер показывает `EloraScreenBanner` (`Infrastructure/EloraSdk`) за контрактом `Core/Advertising/IScreenBanner.cs`:

```csharp
public interface IScreenBanner
{
    bool IsVisible { get; }

    float HeightPixels { get; }
}
```

*Это фактический код проекта, а не пример.*

Интерфейс только рассказывает о баннере, команд в нём нет: показ — дело самого сервиса, игре решать нечего.

```csharp
builder.Register<StickyBannerMetrics>(Lifetime.Singleton);
builder.RegisterEntryPoint<EloraScreenBanner>().As<IScreenBanner>();
```

*Это фактический код проекта, а не пример.*

Как он работает:

1. В `Start()` ждёт `IPlatformInitializer.InitializeAsync()` и подписывается на `IPurchaseService.Changed`. Токен отмены отменяется в `Dispose()`.
2. Как только SDK готов, зовёт `EloraSDK.Ads.ShowBanner()` — баннер висит всю игру, отдельной команды из геймплея нет. Если куплено «без рекламы» или площадка баннера не даёт (`IsBannerSupported` равен `false`), вместо показа идёт `HideBanner()`, а `HeightPixels` остаётся нулём.
3. Покупка «без рекламы» во время игры убирает баннер тем же путём: событие `Changed` → `HideBanner()` → высота 0 → кадр игры сразу занимает весь экран.

**Высоту баннера считает `StickyBannerMetrics`.** Провайдер `YandexMobileAdsProvider` создаёт sticky-баннер (`BannerAdSize.Sticky(ширина)`, `AdPosition.BottomCenter`), но ни SDK, ни провайдер высоту наружу не отдают. Поэтому на Android она берётся у того же нативного класса через JNI: `com.yandex.mobile.ads.banner.BannerAdSize.sticky(activity, ширина в dp)`, затем `getHeightInPixels(activity)`. Ширина считается как у провайдера — по безопасной зоне, делённой на плотность экрана. Если вызов не прошёл или дело не на Android (редактор), берётся оценка 6,25% высоты экрана (50 dp из 800), и в любом случае высота не больше четверти экрана.

> Имена нативного класса и методов взяты из исходников пакета `com.yandex.mobileads` (`Platforms/Android/BannerAdSizeUtils.cs` и `BannerAdSizeClient.cs`). При обновлении пакета это место стоит сверить: другого способа узнать высоту у SDK пока нет.

**Игра не лезет под баннер.** На `Main Camera` сцены `Game` висит `BannerSafeAreaView` (`UI/Viewport`). Каждый кадр он сравнивает `IScreenBanner.HeightPixels` и высоту экрана с тем, что уже применено, и при изменении выставляет камере `rect` с отступом снизу. Поскольку `Canvas` сцены работает в режиме Screen Space - Camera, вместе с миром поднимается и весь интерфейс: нижняя граница кадра ложится ровно на верх баннера. Под кадром экран чистит вторая камера `BackgroundCamera` (depth на единицу меньше, culling mask пустой, тот же цвет песка) — без неё полоса под игрой была бы чёрной, пока баннер не загрузился.

В редакторе баннера нет, но симуляция SDK считает его показанным, поэтому полоса видна и в Play Mode: кадр поднимается на оценочные 6,25% высоты окна Game.

---

## 4. Сохранения

### 4.1 Интерфейс

Прогресс игры хранит одно хранилище. `Core/Save/IProgressStorage.cs`:

```csharp
public interface IProgressStorage
{
    bool TryReadState(out GameSave save);

    bool TryReadBackup(out GameSave save);

    void WriteState(GameSave save, bool isImportant);

    void WriteBackup(GameSave save);
}
```

*Это фактический код проекта, а не пример.*

Реализация `Infrastructure/EloraSdk/EloraProgressStorage.cs` пишет весь сейв `GameSave` одним объектом под ключ `progress.state`, а последнюю загруженную копию под `progress.backup`:

**Сохранение прогресса снова включено 25.11.2026 по указанию владельца.** `TryRead*` читают существующие значения из `EloraSDK.Data`, а `Write` записывает прогресс через SDK. Временная блокировка чтения и записи удалена.

```csharp
public bool TryReadState(out GameSave save)
{
    _isStateReadFromFailedLoad = EloraSDK.Data.LoadState == DataState.Failed;

    return TryRead(StateKey, out save);
}

public bool TryReadBackup(out GameSave save)
{
    return TryRead(BackupKey, out save);
}

public void WriteState(GameSave save, bool isImportant)
{
    Write(StateKey, save, isImportant);
}

private bool TryRead(string key, out GameSave save)
{
    save = EloraSDK.Data.GetObject<GameSave>(key);

    return save != null;
}

private void Write(string key, GameSave save, bool isImportant)
{
    if (save == null)
    {
        throw new ArgumentNullException(nameof(save));
    }

    if (_isStateReadFromFailedLoad)
    {
        return;
    }

    EloraSDK.Data.SetObject(key, save, isImportant);
}
```

*Это фактический код проекта, а не пример.*

`_isStateReadFromFailedLoad` ставит `TryReadState`, если `EloraSDK.Data.LoadState` в этот момент `Failed`. Тогда игра начинается заново, а запись выключена до конца сцены: SDK повторяет загрузку каждые 30 секунд, и без этой защиты после удачной повторной загрузки новая игра перетёрла бы облако.

Что лежит в `GameSave`, когда его пишут и как проверяют при загрузке, описано в [Gameplay.md](Gameplay.md), раздел 14. Хранилище зарегистрировано в `RootLifetimeScope.RegisterStorage`, а игровая сцена получает его из родительского контейнера.

**Если сейв не прошёл проверку,** игрок ничего об этом не узнаёт: сообщение об откате убрано 24.11.2026 по указанию владельца. `ProgressLoader.Load()` возвращает итог `LoadOutcome`, и игра молча продолжает с тем, что удалось поднять:
- состояние битое, резерв подошёл (`RestoredFromBackup`) — прогресс восстановлен из резервной копии;
- битые оба (`Broken`) — начинается новая игра;
- сейва нет совсем (`NotFound`) — это первый запуск. Так же выглядит неудачная загрузка SDK: `GetObject` возвращает `null`, и начинается новая игра без записи до конца сцены.

### 4.2 Как работает `EloraSDK.Data`

Все ключи лежат в памяти и уходят на площадку одним JSON-документом целиком:

| Где запускаем | Куда физически попадает | Лимит |
|---|---|---|
| Редактор Unity | `PlayerPrefs`, ключ `EloraSDK.Data` | как у площадки активной конфигурации |
| **RuStore** | **Память устройства (`LocalDataProvider`), облака нет** | **без лимита площадки** |
| Яндекс Игры | Облако игрока: `player.getData` и `player.setData` | 200 KiB, предупреждение после 100 KiB |
| YouTube Playables | Облако: `ytgame.game.loadData` и `saveData` | 3 MiB, предупреждение после 500 KiB |

Документ больше лимита не отправляется, в консоли будет ошибка. Резервной копии в `localStorage` нет.

> ⚠️ **На RuStore сейв живёт только на устройстве.** Переноса прогресса между устройствами нет, и сейвы, накопленные игроками на Яндексе, в приложение RuStore не попадут: это другая площадка и другое хранилище. Сам формат ключей при переходе с JTL SDK на Elora SDK не менялся (префикс `jtlsdk.` сохранён намеренно), поэтому игра, вышедшая на веб-площадке, продолжает читать старые сейвы.

**Загрузка.** SDK загружает сейв при старте, модуль становится готовым только после первой загрузки, а `InitializeAsync` ждёт и его. До готовности чтение возвращает значение по умолчанию с предупреждением, а запись не выполняется. Если загрузка не удалась, запись блокируется, чтобы не затереть прогресс в облаке, и загрузка повторяется каждые 30 секунд.

**Параметр `important`** (по умолчанию `true`):

- `important: true`: значение меняется в памяти и запускает автосохранение, документ уйдёт на площадку через 2 секунды после последнего важного изменения;
- `important: false`: значение меняется только в памяти и уйдёт на площадку со следующим важным изменением, при `Save()` или когда игрок скроет вкладку.

**`Save(onSaved)` отправляет сразу**, вместе со всеми неважными изменениями. Колбэк получает `false`, если сейв ещё не загружен или загрузился с ошибкой. Если уже идёт другая запись, новая встаёт в очередь.

**Правило на практике:** монеты, открытые уровни и покупки пишите как есть, с `important` по умолчанию. С `important: false` пишите то, что меняется часто: прогресс внутри уровня, позицию игрока, счётчики. В конце важного момента (завершение уровня, выход в меню) вызывайте `Save()`.

Закрытие вкладки SDK ловит сам: когда страница скрывается, изменённый сейв уходит на площадку. Если игрок на Яндексе войдёт в аккаунт, SDK перечитает сейв уже с аккаунта. На RuStore ни того, ни другого нет: запись идёт в память устройства.

### 4.3 Как добавить своё сохраняемое значение

Прогресс игры: добавить поле в `GameSave` (или вложенный DTO), заполнить его в `GameSaveFactory`, проверить в `GameSaveValidator` и восстановить в `GameStateRestorer`. Если старый сейв без поля нельзя прочитать как есть, поднимите `GameSave.CurrentSchemaVersion` и добавьте миграцию (задача 4.5). Порядок описан в [Gameplay.md](Gameplay.md), раздел 14.

Другая область (настройки, отладка): завести отдельный класс хранилища по образцу `EloraProgressStorage`, а не раздувать сейв прогресса. Интерфейс `Core/Settings/ISettingsStorage.cs`:

```csharp
namespace _Project.Core.Settings
{
    public interface ISettingsStorage
    {
        bool IsMusicOn { get; set; }

        bool IsSoundOn { get; set; }
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Реализация `Infrastructure/EloraSdk/EloraSettingsStorage.cs`:

```csharp
public class EloraSettingsStorage : ISettingsStorage
{
    private const string MusicKey = "settings.music";
    private const string SoundKey = "settings.sfx";

    public bool IsMusicOn
    {
        get => EloraSDK.Data.GetBool(MusicKey, true);
        set => EloraSDK.Data.SetBool(MusicKey, value);
    }

    public bool IsSoundOn
    {
        get => EloraSDK.Data.GetBool(SoundKey, true);
        set => EloraSDK.Data.SetBool(SoundKey, value);
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

И зарегистрируйте его в `RootLifetimeScope.RegisterStorage`, рядом с `EloraProgressStorage`:

```csharp
builder.Register<EloraSettingsStorage>(Lifetime.Singleton).As<ISettingsStorage>();
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Ключи именуйте с префиксом области (`progress.`, `settings.`), так их легко найти и не пересечься с чужими. Ключи `jtlsdk.*` занимает сам SDK.

### 4.4 Сохранение сложных данных

Для целых структур есть `GetObject<T>` и `SetObject<T>`. Внутри обычный `JsonUtility`, со всеми его ограничениями: класс должен быть помечен `[Serializable]`, сохраняются только поля, которые сериализует `JsonUtility` (открытые и `[SerializeField]`, не свойства), `Dictionary` не поддерживается.

`JsonUtility` пишет `double` 16 значащими цифрами, этого не хватает для точного возврата: 0,99999999999999989 возвращается как 1, а в 17-й цифре бывают расхождения. `long` и `float` возвращаются точно. Поэтому проверка дробного поля после загрузки не должна требовать строгого неравенства: так `Wallet.Restore` принимает остаток 1 и превращает его в монету ([Gameplay.md](Gameplay.md), раздел 6).

Такой класс это чистая модель данных, поэтому открытые поля в нём допустимы:

```csharp
[Serializable]
public class ProfileData
{
    public int Coins;
    public int LastLevel;
    public int[] Stars;
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Запись и чтение внутри класса хранилища в `Infrastructure`:

```csharp
private const string ProfileKey = "profile";

public void SaveProfile(ProfileData profile)
{
    EloraSDK.Data.SetObject(ProfileKey, profile);
    EloraSDK.Data.Save();
}

public ProfileData LoadProfile()
{
    return EloraSDK.Data.GetObject(ProfileKey, new ProfileData());
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Ещё есть `HasKey`, `DeleteKey` и `DeleteAll`, удобно для кнопки «сбросить прогресс» в отладочном меню. Учтите: `DeleteAll` сотрёт и отметку о покупке `no_ads.owned`, и служебную отметку SDK о выданных покупках `jtlsdk.granted`.

### 4.5 Как очистить сохранения

Во время разработки постоянно нужно пройти игру «с нуля»: проверить первый запуск, туториал, выдачу стартовых монет. В редакторе сейв лежит в `PlayerPrefs`, а смотреть и чистить его удобнее всего в окне SDK:

**Elora SDK → Toolkit → Saves**: значения можно поправить руками, очистить, выгрузить и загрузить JSON. В разделе Simulation есть `Simulate load failure` и `Empty save on start`.

Пункт **Edit → Clear All PlayerPrefs** тоже работает, но стирает вообще всё: сейв, симуляцию покупок редактора (`EloraSDK.Prototype.Purchases`) и настройки. Игру после очистки нужно перезапустить: SDK читает сейв один раз при старте и дальше держит его в памяти.

Чтобы начать игру заново, но сохранить покупки и настройки, достаточно стереть ключи `progress.state` и `progress.backup` в окне SDK, раздел Saves, и перезапустить Play. Без них `ProgressLoader` не найдёт сейв, и сцена начнётся с новой игры.

Если нужно стереть не всё, а только часть, сделайте кнопку в отладочном меню. `DeleteKey` стирает одно значение, `DeleteAll` все данные; после них вызывайте `Save()`. Методы живут в классе хранилища в `Infrastructure`, а кнопка вызывает их через интерфейс из `Core`. Сцена после сброса держит старое состояние в памяти и запишет его снова, поэтому после сброса её нужно перезагрузить:

```csharp
public void ResetProgress()
{
    EloraSDK.Data.DeleteKey(StateKey);
    EloraSDK.Data.DeleteKey(BackupKey);
    EloraSDK.Data.Save();
}

public void ResetAll()
{
    EloraSDK.Data.DeleteAll();
    EloraSDK.Data.Save();
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Так же это работает и в собранной игре, где меню редактора недоступно.

---

## 5. Как проверить, что всё работает

| Что проверяем | Как |
|---|---|
| Реклама | В Play Mode SDK показывает во вкладке Game окно с вариантами ответа площадки, обработчики вызываются по-настоящему. Ответы настраиваются в окне Elora SDK, раздел Simulation |
| Игровые события | В консоли строки `[Elora SDK]` о `GameReady` и смене геймплея (при уровне логов «Всё») |
| Свои события | Строка `[Analytics] имя` в консоли. Дальше консоли они пока не уходят, см. 2.5 |
| Сохранения | Окно Elora SDK, раздел Saves: ключи `progress.state` и `progress.backup`. Перезапуск Play восстанавливает гараж, трассу и монеты ([Gameplay.md](Gameplay.md), раздел 16). Как сбросить, см. 4.5 |
| Покупки | Без настоящей оплаты: Simulation, Purchases, `Ask every time` или `Use selected result`. Вариант `paid, restored on next launch` проверяет восстановление: товар придёт через `RestorePurchases` при следующем запуске Play Mode |

Сообщения SDK в консоли начинаются с `[Elora SDK]`. Уровень логов задаётся в окне SDK (Configurations, General settings, Logging level) или из кода через `EloraSDK.LogLevel`.

Если ответа на вопрос нет в этом документе, смотрите официальную документацию Elora SDK: [meepifiev.github.io/com.elora.sdk](https://meepifiev.github.io/elora-sdk/).
