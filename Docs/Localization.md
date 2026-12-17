# Локализация

Как устроены переводы, где заводить ключи, как повесить текст на элемент интерфейса и как всё это дополнять.

Язык игрок не выбирает: его сообщает площадка через Elora SDK. Поддержаны два варианта текста, русский и английский.

---

## 1. Из чего всё состоит

```
Assets/_Project/
├── Configs/Localization/LocalizationConfig.asset   таблица переводов
├── Prefabs/RootLifetimeScope.prefab                в нём поле с ссылкой на этот ассет
└── Scripts/Runtime/
    ├── Core/Localization/
    │   ├── ILocalizationService.cs                 интерфейс, который видит игровой код
    │   └── LocalizationConfig.cs                   описание таблицы (ScriptableObject)
    ├── Infrastructure/EloraSdk/
    │   └── EloraLocalizationService.cs               реализация, берёт язык у Elora SDK
    └── UI/Localization/
        └── LocalizedText.cs                        компонент для текста на сцене
```

Регистрация в `RootLifetimeScope`:

```csharp
builder.RegisterInstance(_localizationConfig);
builder.Register<EloraLocalizationService>(Lifetime.Singleton).As<ILocalizationService>();
```

*Это фактический код проекта, а не пример.*

Ассет с переводами лежит в поле `_localizationConfig` на префабе `RootLifetimeScope` и попадает в сервис через конструктор.

**Шрифт.** Все тексты игры набраны шрифтом `Assets/_Project/Fonts/Kabel_1.asset` (решение владельца 11.11.2026): это TMP Font Asset владельца на шрифте Kabel Ult BT Cyrillic Ultra, у его материала тёмная обводка (ширина 0,223, утолщение 0,15). Новому тексту назначайте `Kabel_1` и его материал по умолчанию. Рядом лежит `Kabel_2` — тот же шрифт без обводки, в игре он не используется. Стандартный `LiberationSans SDF` кириллицу не содержит, вместо русских букв в нём будут квадраты. Настройки TMP в `Assets/TextMesh Pro/` не меняли, поэтому шрифт назначайте в каждом `TextMeshProUGUI` явно, лучше один раз в префабе.

Что сделано с `Kabel_1` при замене:
- **Источник шрифта.** Ассет ссылался на файл шрифта, которого в проекте нет, и не мог добавлять символы. Источником назначен `Kabel Ult BT Cyrillic Ultra.otf` из той же папки.
- **Добавлены символы**, которых не было, а игре они нужны: `/` («14/20», «6/8»), неразрывный пробел (разделитель разрядов), `«»`, `×`, а также остальной ASCII, `Ёё`, `Ъ`, `—–…•°·’“`. Всего 175 символов. В файле шрифта нет `№`, `₽`, `”` и `„`.
- Режим Dynamic: символ, которого нет в атласе, добавится сам при первом показе, если он есть в файле шрифта.

До 11.11.2026 шрифтом игры был Nunito ExtraBold. Он остался в проекте: на него как на запасной ссылаются шрифты референса (ниже), а его материал с коричневой обводкой больше не используется.

Что лежит в папке шрифта:
- `Nunito-ExtraBold.ttf` — статическое начертание 800. Получено из вариативного `Nunito[wght].ttf` из [google/fonts](https://github.com/google/fonts/tree/main/ofl/nunito) командой `fonttools varLib.instancer "Nunito[wght].ttf" wght=800 --update-name-table -o Nunito-ExtraBold.ttf`.
- `Nunito - OFL.txt` — лицензия SIL OFL 1.1. Она разрешает использовать шрифт в игре и создавать такие производные.

Как устроен Font Asset:
- **Режим Dynamic.** Символ, которого нет в атласе, добавляется сам при первом показе, и ассет при этом меняется.
- **Атлас** один, 1024 × 1024, выборка 72 pt, отступ 7.
- **Набор символов заранее:** латиница, весь русский алфавит, украинские буквы и знаки `«»—–…№₽•×°·’“”„`, неразрывный пробел.

Другая толщина делается той же командой с другим `wght`, от 200 до 1000.

**Шрифты референса** (11.11.2026, указание владельца). Из выгрузки `D:\AndroidGames\Vehicle\Unpacked` взяты два шрифта интерфейса Merge Dinosaurs:

| Шрифт | Где лежит | Что в нём | Лицензия |
|---|---|---|---|
| VAG Rundschrift D — основной шрифт интерфейса референса | `Assets/_Project/Fonts/VAG Rundschrift/`: `VAG-Rundschrift-D.ttf` и `VAG-Rundschrift-D SDF.asset` | латиница и цифры, кириллицы нет | коммерческий, URW (риск — [TechPlan.md](TechPlan.md), раздел 8) |
| Baloo Regular — второй шрифт референса | `Assets/_Project/Fonts/Baloo/`: `Baloo-Regular.ttf`, `Baloo-Regular SDF.asset`, `Baloo - OFL.txt` | латиница, цифры и деванагари, кириллицы нет | SIL OFL 1.1, Ek Type |

- **Кириллицы в обоих нет.** Поэтому у каждого Font Asset в `Fallback Font Assets` стоит `Nunito-ExtraBold SDF`: русские буквы рисуются шрифтом Nunito, латиница и цифры — своим. Цифры, монеты и английский текст выглядят как у референса, русский текст — нет.
- **Font Asset** создан кодом (`TMP_FontAsset.CreateFontAsset`): режим Dynamic, выборка 90 pt, отступ 9, атлас 1024 × 1024, заранее добавлены ASCII и знаки `«»—–…•×°·’“”„` и неразрывный пробел. Знака `№` в шрифтах нет, он возьмётся из Nunito.
- **В сцене они не назначены**: все тексты игры набраны `Kabel_1`. Назначить можно в компоненте `TextMeshProUGUI` или `TextMeshPro`.
- **Не взяты** три других шрифта выгрузки: `FZHei` (3 МБ, коммерческий), `GenJyuuGothic-P-Bold` (11,7 МБ) и `sjis_sp_setofont` (4,2 МБ). Это запасные шрифты референса для китайского и японского, игре с RU и EN они не нужны и утяжелили бы сборку на 19 МБ.

---

## 2. Где заводить ключи

Все тексты игры лежат в одном ассете: `Assets/_Project/Configs/Localization/LocalizationConfig.asset`. Откройте его и заполняйте список `Entries`. У каждой записи три поля:

| Поле | Что в нём |
|---|---|
| `Key` | Название строки, по которому её запрашивает код. Например `ui.menu.play` |
| `Russian` | Русский текст |
| `English` | Английский текст |

Оба текстовых поля многострочные, так что длинные описания и текст в несколько абзацев вставляются нормально.

Сейчас в ассете 58 записей:
- имена 20 машин с ключами `vehicle.<id>.name` (см. [Configs.md](Configs.md));
- тексты окна переработки:
  - `popup.recycle.title` — «Переработка»;
  - `popup.recycle.vehicle_question` — «Переработать «{0}»?», где `{0}` — имя машины;
  - `popup.recycle.box_question` — «Переработать коробку ранга {0}?», где `{0}` — ранг;
  - `popup.recycle.no_reward` — «Монет за это не будет»;
- общие тексты:
  - `ui.common.yes`, `ui.common.no`, `ui.common.ok` — «Да», «Нет», «Хорошо» / «Yes», «No», «OK»;
  - `ui.common.claim` — «Забрать» / «Claim»: кнопка награды в окне левелапа;
  - `ui.common.rank` — «Ранг {0}» / «Rank {0}»: строка ранга в карточке машины и порог на замке турбо;
- HUD ([Gameplay.md](Gameplay.md), раздел 13):
  - `ui.hud.no_free_slot` — «Освободите место»;
  - `ui.hud.not_enough_coins` — «Не хватает {0}», где `{0}` — недостающая сумма точным числом с разделителем разрядов;
  - `ui.hud.best_lineup` — «Лучший состав» / «Best lineup»;
  - `ui.hud.turbo_track_empty` — «Отправьте машину на трассу» / «Send a vehicle to the track»: нажатие турбо без машин на трассе;
- запись чисел (`CoinsFormatter`, [Gameplay.md](Gameplay.md), раздел 13):
  - `ui.number.decimal_separator` — «,» / «.»;
  - `ui.number.thousand`, `ui.number.million`, `ui.number.billion`, `ui.number.trillion`, `ui.number.quadrillion` — «{0}K», «{0}M», «{0}B», «{0}T», «{0}Qa» в обоих языках (задача владельца VEH-22, 17.11.2026; квадриллион добавлен 20.11.2026; до VEH-22 по-русски было «тыс.», «млн», «млрд», ключей триллионов и квадриллионов не было). Сокращение единицы одинаково во всех локализациях. `{0}` — число с одним знаком после запятой или целое, пробела перед буквой нет;
- карточка машины: `popup.vehicle.income` — «Доход: {0} в секунду» / «Income: {0} per second»;
- подпись на закрытой карточке каталога (задача VEH-32): `popup.catalog.locked` — «Закрыто» / «Closed». Стоит снизу карточки; с 19.11.2026 заменила условие слияния;
- `popup.catalog.unlock_condition` — «Объедините две машины ранга {0}» / «Merge two rank {0} vehicles». С 19.11.2026 в коде не используется (закрытая карточка показывает «Закрыто»), ключ оставлен в ассете;
- подпись бесплатной рекламной кнопки в магазине (задача VEH-30): `shop.reward.free` — «беспл.» / «free». Кнопка «−50%» подписывается числом из конфига, своего ключа у неё нет;
- заглушки разделов: `popup.section.coming_soon` — «Раздел появится позже» / «Coming soon» и названия `popup.catalog.title`, `popup.decor.title`, `popup.shop.title`, `popup.settings.title` — «Достижения» / «Achievements» (задача VEH-21, до 19.11.2026 — «Каталог» / «Catalog»), «Окружение», «Магазин», «Настройки»;
- окно настроек звука ([Gameplay.md](Gameplay.md), раздел 13): `popup.settings.music` — «Музыка» / «Music», `popup.settings.sfx` — «Эффекты» / «Effects»;
- окно левелапа игрока ([Gameplay.md](Gameplay.md), раздел 13): `popup.levelup.title` — «Новый уровень!» / «Level up!», кнопка — `ui.common.claim`;
- окно новой машины: `popup.newvehicle.title` — «Новая машина!» / «New vehicle!». Строки ранга и дохода в нём берутся из `ui.common.rank` и `popup.vehicle.income`, кнопка — `ui.common.ok`;
- окно лидерборда ([Gameplay.md](Gameplay.md), раздел 13): `popup.leaderboard.title` — «Рейтинг» / «Leaderboard», `popup.leaderboard.loading` — «Загрузка…» / «Loading…», `popup.leaderboard.empty` — «Рейтинг пока пуст» / «No scores yet», `popup.leaderboard.anonymous` — «Игрок» / «Player» (имя игрока без имени);
- подсказки обучения ([Gameplay.md](Gameplay.md), раздел 15а, задача 2.3): `tutorial.step1`…`tutorial.step9` — текст над подсветкой на каждом шаге; `tutorial.step5.open` — «Откройте купленную коробку» / «Open the box you bought» (вторая фаза шага 5, после покупки). `tutorial.step6` просит перетащить нижнюю машину первого ранга в зону удаления; `tutorial.step7` поясняет возможность удалять лишние машины и просит нажать «Нет»; `tutorial.step8` — «Нажмите на машину, чтобы временно ускорить её» / «Tap a vehicle to speed it up temporarily»; `tutorial.step9` — «Нажимайте на золотой фургон, пока он не исчезнет, чтобы заработать монеты» / «Tap the golden van until it disappears to earn coins». Ключ `tutorial.skip` («Пропустить» / «Skip») удалён 24.11.2026 вместе с кнопкой. Номер в ключе совпадает с `TutorialService.Step`, презентер строит ключ как `tutorial.step` + номер шага и добавляет `.open`, когда купленная коробка ждёт открытия.

Остальные тексты добавляются по мере их появления в игре.

**Про названия ключей.** Ключ это не сам текст, а его адрес, поэтому пишите его латиницей и по смыслу, от общего к частному:

```
ui.menu.play
ui.menu.settings
ui.level.throws_left
popup.no_ads.title
popup.no_ads.button
```

Договоритесь внутри команды об одном стиле и держитесь его. Разнобой вроде `MenuPlay`, `ui_menu_play` и `play_button` в одном файле быстро превращается в кашу, а найти нужную строку среди сотни становится тяжело.

Ещё пара правил, которые экономят время:

- один текст равно один ключ, не заводите две записи с одинаковым содержимым;
- не подставляйте в ключ номер уровня или счёт, для подстановок есть `string.Format`, об этом ниже;
- если нужен второй ассет с переводами (например отдельный для дев-меню), он создаётся через **Create → _Project → Localization Config**, но по умолчанию хватает одного.

---

## 3. Текст на сцене: компонент LocalizedText

Это самый частый способ. Компонент вешается на объект, у которого уже есть `TMP_Text` (обычный `Text` из старого UI не подойдёт), и в поле `Key` вписывается ключ из таблицы.

```csharp
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string _key;

    private TMP_Text _label;
    private ILocalizationService _localization;

    private void Awake()
    {
        _label = GetComponent<TMP_Text>();
    }

    private void Start()
    {
        _label.text = _localization.Get(_key);
    }

    [Inject]
    public void Construct(ILocalizationService localization)
    {
        _localization = localization ?? throw new ArgumentNullException(nameof(localization));
    }
}
```

*Это фактический код проекта, а не пример.*

**Важный шаг, без которого компонент не заработает.** Сервис приходит в компонент через `[Inject]`, а VContainer сам по себе не раздаёт зависимости всем объектам сцены. Он внедряет их только в те объекты, которые указаны в списке `Auto Inject Game Objects` у `LifetimeScope` на сцене.

Поэтому порядок такой:

1. Повесьте `LocalizedText` на объект с `TMP_Text`, впишите ключ.
2. Выберите на сцене объект с `LifetimeScope` (например `GameLifetimeScope`).
3. В его инспекторе разверните список `Auto Inject Game Objects` и добавьте туда корневой `Canvas`.

Внедрение идёт вглубь по всей иерархии, поэтому одного `Canvas` в списке достаточно для всех текстов внутри него. Если этого не сделать, в `Start` вы получите `NullReferenceException`: сервис не пришёл.

---

## 4. Текст из кода

Когда текст собирается в коде (например счёт или сообщение о победе), запросите сервис напрямую:

```csharp
public class ResultScreen : MonoBehaviour
{
    private const string VictoryTitleKey = "level.victory.title";

    [SerializeField] private TMP_Text _title;

    private ILocalizationService _localization;

    [Inject]
    public void Construct(ILocalizationService localization)
    {
        _localization = localization ?? throw new ArgumentNullException(nameof(localization));
    }

    public void ShowVictory(int levelIndex)
    {
        string title = string.Format(_localization.Get(VictoryTitleKey), levelIndex);
        _title.text = title;
    }
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

В таблице при этом лежит строка с местом для подстановки:

| Key | Russian | English |
|---|---|---|
| `level.victory.title` | `Уровень {0} пройден` | `Level {0} complete` |

Следите, чтобы `{0}` был в обоих переводах, иначе в одном из языков число просто пропадёт.

У сервиса есть и второй метод, `Localize(russian, english)`. Он возвращает нужный вариант без всякой таблицы:

```csharp
_title.text = _localization.Localize("Победа", "Victory");
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Это быстрый способ для одноразовых строк, до которых руки не дошли. Злоупотреблять им не стоит: тексты расползаются по коду, и потом их не собрать в одном месте. Всё, что видит игрок в готовой игре, должно жить в таблице.

---

## 5. Как это работает внутри

При первом же обращении к сервису происходит следующее. Он спрашивает у Elora SDK текущий язык (`EloraSDK.Language.Current`). Если это русский, дальше берётся колонка `Russian`, во всех остальных случаях `English`. Затем все записи из ассета складываются в словарь, и дальше запросы идут уже к нему, а не к ассету.

Какой язык вернёт SDK, решают его настройки: окно Elora SDK, раздел Modules, Languages. Там задаются языки проекта, Default language и Replacements, замены для языков, которых в проекте нет. SDK берёт код языка у площадки и ищет его среди языков проекта; если не нашёл, берёт первую подходящую замену, иначе Default language. В проекте стоят Russian и English, Default language English.

Откуда берётся код языка, зависит от площадки. На RuStore его даёт `DeviceLanguageProvider`: язык из настроек устройства. На веб-площадках его сообщает сама площадка.

Отсюда три следствия, которые стоит держать в голове.

**Язык определяется один раз.** Он запоминается при первом обращении и больше не проверяется. SDK умеет менять язык на ходу (`EloraSDK.Language.Set` и событие `Changed`), но сервис на это событие не подписан, поэтому для смены языка нужен перезапуск игры.

**Языков ровно два.** Elora SDK знает 26 языков, но у нас всё, что не русский, показывается по-английски.

**Пропущенный ключ не роняет игру.** Если ключа нет в таблице, `Get` вернёт сам ключ. На экране вы увидите надпись вроде `ui.menu.play` вместо текста. Это удобно: опечатка или забытая строка видны сразу, без чтения логов.

---

## 6. Как проверить

Язык в редакторе задаётся в настройках Elora SDK, а не в системе. В Play Mode игра стартует на Default language (окно **Elora SDK → Toolkit**, раздел Modules, Languages); отдельного поля Start language в Elora SDK больше нет. Переключатель языка в углу вкладки Game меняет язык на ходу, а сервис запоминает язык при первом обращении, поэтому после переключения нужен перезапуск Play Mode.

| Что проверяем | Как |
|---|---|
| Ключ найден | На экране осмысленный текст, а не сам ключ |
| Переключение языка | Смените Start language в окне Elora SDK, перезапустите игру, текст поменялся |
| Внедрение сработало | Нет `NullReferenceException` в `Start` у `LocalizedText`, объект добавлен в `Auto Inject Game Objects` |
| Длинные строки | Проверяйте на английском и на русском: русский текст обычно длиннее, кнопки от него расползаются |

В собранной игре язык приходит от площадки и настройками редактора уже не управляется.

---

## 7. Как дополнять

**Добавить третий язык.** Сейчас в записи два текстовых поля. Для третьего языка добавьте поле в `Entry`, разберите язык в сервисе и включите язык в окне Elora SDK, раздел Modules, Languages:

```csharp
private string Pick(LocalizationConfig.Entry entry)
{
    return _language switch
    {
        Language.Russian => entry.Russian,
        Language.Turkish => entry.Turkish,
        _ => entry.English,
    };
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

Если языков становится больше трёх, поля в инспекторе перестают быть удобными. Тогда лучше перейти на список пар «язык и текст» внутри записи, на таблицу из внешнего файла или на пакет Elora SDK `com.elora.sdk.localization`: в нём таблицы ключей, компонент `Localized Text`, шрифты по языкам и автоперевод пустых строк. Пакет ставится из окна SDK, раздел Package Manager.

**Обновлять текст при смене языка.** Нужно, если появится переключатель языка в настройках. Сервис подписывается на `EloraSDK.Language.Changed`, пересобирает словарь и поднимает своё событие. В интерфейс `Core/Localization/ILocalizationService.cs` добавляется:

```csharp
event Action LanguageChanged;
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

А `UI/Localization/LocalizedText.cs` подписывается на него и перечитывает свой ключ. Подписка стоит в `Start`, а не в `OnEnable`: к `Start` сервис уже внедрён, а `OnEnable` может сработать раньше внедрения.

```csharp
private void Start()
{
    _localization.LanguageChanged += OnLanguageChanged;
    ApplyText();
}

private void OnDestroy()
{
    _localization.LanguageChanged -= OnLanguageChanged;
}

private void ApplyText()
{
    _label.text = _localization.Get(_key);
}

private void OnLanguageChanged()
{
    ApplyText();
}
```

*Пример условный: в вашем проекте имена, параметры и логика могут отличаться.*

**Локализовать не только текст.** Картинки с надписями, озвучка, иконки валюты делаются по тому же принципу: свой ассет с записями и свой компонент рядом с `LocalizedText`.

**Найти забытые ключи.** Когда текстов станет много, полезен редакторский скрипт: собрать все `LocalizedText` в сценах и префабах и сверить их ключи с таблицей. Всё, что не нашлось, вывести списком в консоль. Это дешевле, чем искать глазами надпись `popup.no_ads.titel` на скриншоте перед релизом.

**Тексты для объявлений площадки.** Название игры и описание в кабинете площадки живут отдельно от этой таблицы, их заполняют при публикации.
