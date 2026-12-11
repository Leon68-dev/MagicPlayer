# RetroPlayer • Платформа ретро-аудіоплеєрів на C# / WPF / SkiaSharp

Модульний програмний комплекс із процедурною векторною 2D-візуалізацією класичних касетних і котушкових аудіомагнітофонів на базі **.NET 10.0**, **WPF**, **SkiaSharp** та **NAudio**.

Усі магнітофони малюються на 100% процедурно у векторному просторі через **SkiaSharp** прямо у буфер пам'яті `WriteableBitmap` (`PixelFormats.Pbgra32`) без використання рамок Windows (чесна альфа-прозорість навколо корпусу, ручок перенесення, котушок та ніжок; підтримка фізичного перетягування вікна за корпус).

Архітектура побудована за принципами **SOLID**, патернів **Composite (Widget Tree)**, **Template Method**, **Flyweight** та **Inversion of Control**, що дозволяє легко додавати будь-яку нову модель магнітофона без дублювання коду.

---

## 1. Архітектурні шари платформи

Solution розділений на три чітко розмежовані шари відповідальності:

```text
RetroPlayer.sln
│
├── 1. RetroPlayer.Elements/         # БІБЛІОТЕКА ВІДЖЕТІВ ТА ВЕКТОРНОГО РЕНДЕРИНГУ
│   │                                # (Чиста бібліотека класів, .NET 10, SkiaSharp)
│   ├── Models/                      # Енуми взаємодії та імутабельні знімки стану
│   ├── Abstractions/                # Інтерфейси віджетів, дек та базові класи
│   ├── Core/                        # Шрифтовий кеш, матриці повороту та хост-диспетчер
│   └── Widgets/                     # Каталог процедурних віджетів (корпуси, кнопки, повзунки, шкали)
│
├── 2. RetroPlayer.Audio/            # АУДІО-РУШІЙ ТА DSP-ОБРОБКА
│   │                                # (Бібліотека класів, .NET 10-windows, NAudio)
│   ├── Models/                      # Енуми відтворення та модель аудіотреку
│   ├── Abstractions/                # Контракт IAudioPlayerService
│   └── Services/                    # NAudio WaveOut, ISampleProvider, еквалайзер та VU-телеметрія
│
└── 3. RetroPlayer.[ModelName]/      # КІНЦЕВИЙ ДОДАТОК МАГНІТОФОНА (Startup Project, WPF)
    │                                # Наприклад: RetroPlayer.Vesna211, RetroPlayer.Mayak205
    ├── Decks/                       # Складальне креслення деки (декларативна збірка з віджетів)
    ├── Widgets/                     # Модель-специфічні віджети (нащадки базових віджетів)
    ├── Services/                    # Сервіси збереження налаштувань та вибору файлів
    ├── ViewModels/                  # MVVM-координація аудіо, подій та знімків стану деки
    └── Views/                       # Прозоре WPF-вікно хоста SkiaSharp та вікно касети/бобін
```

---

## 2. Бібліотека віджетів (`RetroPlayer.Elements`)

### 2.1. Контракти та базові класи
* **`IDeckElement`**: Базовий контракт будь-якого візуального елемента магнітофона (`Bounds`, `ZIndex`, `HitTest`, `Render`, `OnPointerDown`, `OnPointerMove`, `OnPointerUp`, `IsInteractive`, `IsHovered`, `IsPressed`).
* **`DeckElementBase`**: Шаблонний клас (`Template Method`), що інкапсулює розрахунок підписів `Label` (положення зверху, знизу, зліва, справа) та керування станами миші.
* **`DeckButtonBase : DeckElementBase, IActionDeckElement`**: Базовий клас кнопок із підтримкою тактильного втоплення, фіксації (`LatchVisual`), передачі подій `ActionTriggered` та дії `DeckButtonAction`.
* **`DeckAdjustableBase : DeckElementBase, IAdjustableDeckElement`**: Базовий клас регуляторів із підтримкою плавного перетягування мишею, скидання правою кнопкою у `DefaultValue` та передачі значення через `ValueChanged` на ціль `DeckControlTarget`.
* **`IDeckDefinition` / `DeckDefinition`**: Креслення магнітофона, яке декларує логічні розміри (`LogicalWidth`, `LogicalHeight`), орієнтацію за замовчуванням (`DefaultRotation`), режим гучності (`DeckVolumeMode`) та містить упорядкований список елементів `Elements`.

### 2.2. Головні підсистеми Core
* **`DeckRenderState`**: Імутабельний знімок стану деки (`record`), що передається від `MainViewModel` до кожного віджета під час рендеру кадру (статус відтворення, трек, позиція, кут обертання котушок, рівні VU Left/Right, піки, значення повзунків, прапорці моно/муте/СШП). Віджети **не мають прямого доступу до аудіосервісу** — рендер повністю детермінований.
* **`DeckHostRenderer`**: Диспетчер взаємодії. Організовує Z-сортування, трансляцію координат миші з екрана у логічний простір деки, визначення зон перетягування вікна (DragMove за корпус або ручку) та перенаправлення кліків.
* **`DeckTransformHelper`**: Матрична геометрія повороту (0°, 90°, 180°, 270°) зі збереженням пропорцій і зворотним перетворенням координат курсора.
* **`DeckFonts`**: Патерн **Flyweight** для кешування об'єктів `SKFont` і `SKTypeface` без алокації пам'яті під час анімацій.

### 2.3. Каталог готових віджетів

| Віджет | Призначення | Основні параметри |
|---|---|---|
| **`ChassisElement`** | Корпус приладу | `CornerRadius`, `BodyColor`, `BevelColor`, `HasWoodenSides`, `HasRubberFeet`, `HasDropShadow` |
| **`HandleElement`** | Ручка для перенесення | `ArmWidth`, `BarThickness`, `HasGripRibs`, `HasMetallicMounts`, `IsBottomAttached` |
| **`PanelPlateElement`** | Металеві або пластикові накладки | `PlateColor`, `HasBrushedTexture`, `Lines` (`PanelLine`), `Brackets` (`PanelBracket`), `Captions` (`PanelCaption`) |
| **`TransportLegendPlateElement`** | Смужка з піктограмами ЛПМ | `Icons` (`TransportIconKind`), `IconSize`, `IconStrokeWidth`, `EdgeInset` (суто векторні піктограми) |
| **`BadgeElement`** | Заводський шильдик моделі | `BrandText`, `ModelTag`, `SubtitleText`, `HasPlateBackground`, `HasEmblemMark` |
| **`SpeakerGrilleElement`** | Решітка динаміка | `Columns`, `Rows`, `Style` (`RoundedSlots`, `HorizontalRibs`, `DotMatrix`) |
| **`PushButtonElement`** | Кнопки керування | `Shape` (`Circle`, `Rectangle`, `Pill`), `Action`, `Symbol`, `CornerRadius` |
| **`MechanicalKeyElement`** | Клавіші магнітофонної панелі | `Style` (`PianoRect`, `PillRibbed`), `KeyWellColor`, `ChamferHighlightColor`, 3D-втоплення |
| **`SliderElement`** | Лінійні повзунки гучності/тембру | `IsHorizontal`, `TickCount`, `ShowScale`, `ShowScaleNumbers`, шкала, колір бігунка |
| **`KnobElement`** | Поворотні регулятори | `StartAngle`, `SweepAngle`, кругова шкала 270°, насічки, металевий ковпачок |
| **`VuMeterElement`** | Стрілочні індикатори рівня | `Style` (`WideDial`, `EdgewiseSlot`, `LedBar`), `Source`, підсвічування шкали, зона перевантаження |
| **`PeakLedElement`** | Оптичний світлодіод піку/мережі | `Source`, `LedColor`, оптичний ореол світіння (`GlowBlur`) |
| **`MechanicalCounterElement`** | Барабанний 3-значний лічильник | `Digits`, барабани з цифрами, рамка оглядового віконця |
| **`CassetteBayElement`** | Касетоприймач | Прозоре вікно, анімовані бобіни, що обертаються, стрічка прогресу, клік для виклику плейліста |
| **`ReelToReelElement`** | Відкриті великі бобіни (для котушкових магнітофонів) | Трьохпроменеві металеві спиці, намотування стрічки, адаптивні швидкості |

---

## 3. Аудіо-рушій та DSP (`RetroPlayer.Audio`)

* **`IAudioPlayerService`**: Єдиний контракт аудіосервісу (відтворення, пауза, стоп, перемотка, визначення тривалості, біканали гучності, тембри НЧ/ВЧ, рівні VU-метрів).
* **`TapeDspSampleProvider`**: Реалізація `ISampleProvider` на базі `Span<float>`:
  * **Низькочастотний шельфовий фільтр** (`BiQuadFilter.LowShelf` на 140 Гц);
  * **Високочастотний шельфовий фільтр** (`BiQuadFilter.HighShelf` на 4500 Гц);
  * **Динамічний фільтр шуму СШП** (`BiQuadFilter.LowPassFilter`);
  * **Режими топології гучності**: роздільні стереоканали (`DualChannels`) або майстер-гучність + баланс (`MasterAndBalance`);
  * **Режим `IsMono`**: фізичне змішування каналів `(L + R) * 0.5` з керуванням гучністю тільки лівим регулятором;
  * **Режим `IsMuted`**: вимикання вбудованого динаміка (Mute);
  * **Балістика VU-індикаторів**: точний розрахунок піків з часом атаки 32 мс та часом спаду 160 мс (відповідає поведінці стрілочних вольтметрів).

---

## 4. Покроковий посібник: Як створити новий магнітофон (наприклад, Маяк-205 чи Юпітер-203)

Завдяки модульній структурі, створення нової моделі магнітофона не потребує переписування рушія.

### Крок 1. Створити новий WPF-проєкт
1. Додай у Solution новий проєкт WPF (`net10.0-windows`): наприклад, `RetroPlayer.Mayak205`.
2. Підключи посилання на проєкти:
   * `..\RetroPlayer.Elements\RetroPlayer.Elements.csproj`
   * `..\RetroPlayer.Audio\RetroPlayer.Audio.csproj`
3. Додай NuGet-пакети `SkiaSharp.Views.WPF` та `NAudio`.

### Крок 2. Описати креслення деки (`Mayak205DeckDefinition.cs`)
Створи клас, успадкований від `DeckDefinition`:
```csharp
public sealed class Mayak205DeckDefinition : DeckDefinition
{
    public Mayak205DeckDefinition()
    {
        Id = "mayak-205";
        DisplayName = "Маяк-205";
        LogicalWidth = 800.0f;
        LogicalHeight = 560.0f;
        DefaultRotation = DeckRotation.Deg0;
        VolumeMode = DeckVolumeMode.MasterAndBalance;

        BuildDeck();
    }

    private void BuildDeck()
    {
        // 1. Корпус із дерев'яними боковинами
        Add(new ChassisElement
        {
            Id = "chassis",
            Bounds = new SKRect(20, 20, 780, 540),
            HasWoodenSides = true,
            WoodSideWidth = 24.0f,
            WoodColor = new SKColor(118, 66, 36),
            ZIndex = 0
        });

        // 2. Дві відкриті бобіни зі спицями (ліва подавальна, права приймальна)
        Add(new ReelToReelElement
        {
            Id = "reel_left",
            Bounds = new SKRect(120, 80, 360, 320),
            IsTakeUpReel = false,
            ZIndex = 2
        });

        Add(new ReelToReelElement
        {
            Id = "reel_right",
            Bounds = new SKRect(440, 80, 680, 320),
            IsTakeUpReel = true,
            ZIndex = 2
        });

        // 3. Великий стрілочний індикатор
        Add(new VuMeterElement
        {
            Id = "vu_meter",
            Bounds = new SKRect(340, 350, 460, 430),
            Style = VuMeterStyle.WideDial,
            Source = DeckIndicatorSource.MonoMix,
            ZIndex = 3
        });

        // 4. Поворотні регулятори гучності та тембрів
        Add(new KnobElement
        {
            Id = "knob_volume",
            Bounds = new SKRect(160, 380, 230, 450),
            Target = DeckControlTarget.MasterVolume,
            DefaultValue = 0.7f,
            Label = "ГРОМКОСТЬ",
            ZIndex = 3
        });

        // 5. Клавіші управління відтворенням та шильдик
        Add(new BadgeElement
        {
            Id = "badge",
            Bounds = new SKRect(540, 360, 700, 410),
            BrandText = "МАЯК",
            ModelTag = "205",
            SubtitleText = "МАГНИТОФОН",
            ZIndex = 3
        });
    }
}
```

### Крок 3. Створити модель-специфічні віджети (за необхідності)
Якщо новий магнітофон має унікальні деталі форми ручок чи рамок (як скошені повзунки чи ніжки Весни), вони створюються в папці `Widgets/` нового проєкту через успадкування від базових класів бібліотеки `RetroPlayer.Elements.Rendering.Widgets`.

### Крок 4. Підключити сервіс збереження налаштувань
Скопіюй універсальний `JsonDeckSettingsService` та налаштуй потрібні дефолтні значення у моделі `DeckSettings`.

### Крок 5. Скопіювати легкі хости WPF (`MainWindow` та `CassetteWindow`)
Вікна `MainWindow.xaml` (із рендерингом у `WriteableBitmap`) та `CassetteWindow.xaml` (вікно керування плейлістом) універсальні для будь-якої деки.

### Крок 6. Додати універсальний `publish.cmd`
Скопіюй файл `publish.cmd` у папку нового проєкту: він автоматично виявить ім'я нового `.csproj`, збере self-contained реліз для Windows x64 та проведе обфускацію збірок.

---

## 5. Загальні гарячі клавіші та керування деками

* **ЛКМ на корпусі / ручці:** Перетягування вікна плеєра по екрану.
* **`Tab` (або службова кнопка `R`):** Фізичний розворот на 180° (положення ручкою догори / донизу).
* **`Space` (Пробіл):** Play / Pause.
* **Клік по касеті / бобінах:** Відкриває вікно плейліста.
* **Drag & Drop файлів:** Перетягни аудіофайли (MP3, WAV, FLAC, M4A, WMA) прямо на корпус деки.
* **Клавіші `◄◄` та `►►`:**
  * **ЛКМ:** Попередній / наступний трек;
  * **ПКМ:** Швидка перемотка назад / вперед на 5 секунд.
* **Повзунки та поворотні регулятори:**
  * **ЛКМ Drag:** Плавне регулювання;
  * **ПКМ Клік:** Скидання регулятора у заводське нейтральне значення (`DefaultValue`).
