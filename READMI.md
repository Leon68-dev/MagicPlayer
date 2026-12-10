# MagicPlayer • Ретро-магнітофони на C# / WPF / SkiaSharp

Модульний аудіоплеєр з процедурною векторною візуалізацією радянських і класичних магнітофонів на базі **.NET 10.0**, **WPF**, **SkiaSharp 4.157.0** та **NAudio 3.3.0**.

Корпус кожного магнітофона малюється повністю процедурно через **SkiaSharp** без рамок Windows (з чесною прозорістю навколо корпусу та ручки перенесення, можливістю перетягування вікна за корпус або ручку). 

Архітектура розділена на 3 незалежні проєкти: чистий конструктор візуальних елементів, окремий аудіо-рушій та кастомізовані WPF-додатки магнітофонів.

---

## 1. Структура Solution (`MagicPlayer.sln`)

```text
MagicPlayer.sln
│
├── 1. MagicPlayer.Elements/         # БІБЛІОТЕКА ЕЛЕМЕНТІВ (Class Library, .NET 10, SkiaSharp)
│   ├── Models/
│   │   ├── DeckEnums.cs             # Дії кнопок, цілі регуляторів, джерела індикаторів, поворот
│   │   └── DeckRenderState.cs       # Імутабельний знімок стану деки для SkiaSharp (snapshot)
│   │
│   ├── Abstractions/
│   │   ├── IDeckElement.cs          # Контракти IDeckElement, IActionDeckElement, IAdjustableDeckElement
│   │   ├── IDeckDefinition.cs       # Контракт IDeckDefinition та базовий клас DeckDefinition
│   │   └── DeckElementBase.cs       # Базовий клас віджета (хіт-тест, стани, підписи Label)
│   │
│   ├── Core/
│   │   ├── DeckFonts.cs             # Flyweight-кеш шрифтів SkiaSharp (Segoe UI, Consolas)
│   │   ├── DeckTransformHelper.cs   # Матриці повороту (0°/90°/180°/270°) та зворотний мапінг миші
│   │   └── DeckHostRenderer.cs      # Хост-рендерер і універсальний диспетчер взаємодії миші
│   │
│   └── Widgets/                     # БАЗОВІ ВІЗУАЛЬНІ КОМПОНЕНТИ-ВІДЖЕТИ
│       ├── ChassisElement.cs        # Корпус (пластик, метал, дерев'яні боковини, фаска, ніжки)
│       ├── HandleElement.cs         # Ручка перенесення з прозорим внутрішнім отвором
│       ├── PanelPlateElement.cs     # Металева накладка з написами, лініями та дужками груп
│       ├── BadgeElement.cs          # Металевий шильдик бренду/моделі ("ВЕСНА 211 СТЕРЕО" тощо)
│       ├── SpeakerGrilleElement.cs  # Решітка динаміка (RoundedSlots, HorizontalRibs, DotMatrix)
│       ├── DeckButtonBase.cs        # Базовий клас кнопок із фіксацією та натисканням
│       ├── PushButtonElement.cs     # Круглі, прямокутні та капсульні кнопки
│       ├── MechanicalKeyElement.cs  # Клавіші ЛПМ із 3D-втопленням (PianoRect, PillRibbed)
│       ├── DeckAdjustableBase.cs    # Базовий клас регуляторів (drag мишею, скидання ПКМ)
│       ├── SliderElement.cs         # Повзунок (вертикальний/горизонтальний, шкала 10..0, насічки)
│       ├── KnobElement.cs           # Поворотна крутилка (радіальна шкала 270°, металева спідниця)
│       ├── VuMeterElement.cs        # Індикатор рівня (WideDial, EdgewiseSlot, LedBar)
│       ├── PeakLedElement.cs        # Світлодіод піків / живлення з оптичним світінням
│       ├── MechanicalCounterElement.cs # 3-значний барабанний лічильник витрати стрічки
│       ├── CassetteBayElement.cs    # Касетоприймач з анімованими котушками та кліком для плейліста
│       └── ReelToReelElement.cs     # Великі відкриті бобіни зі спицями (для Маяка-205, Юпітера-203)
│
├── 2. MagicPlayer.Audio/            # АУДІО-РУШІЙ (Class Library, .NET 10-windows, NAudio 3.3.0)
│   ├── Models/
│   │   ├── AudioEnums.cs            # AudioPlaybackStatus, AudioVolumeMode
│   │   └── TrackItem.cs             # Модель аудіотреку з плейліста
│   │
│   ├── Abstractions/
│   │   └── IAudioPlayerService.cs   # Єдиний контракт аудіосервісу (можна замінити на C++)
│   │
│   └── Services/
│       ├── TapeDspSampleProvider.cs # ISampleProvider: BiQuadFilter (НЧ/ВЧ/СШП), Span<float> VU-піки
│       └── NAudioPlayerService.cs   # Реалізація аудіоплеєра через NAudio WaveOut
│
└── 3. MagicPlayer.Vesna211/         # КАСТОМІЗОВАНИЙ ПЛЕЄР (WPF Application, Startup Project)
    ├── Decks/
    │   └── Vesna211DeckDefinition.cs# Збірка магнітофона «Весна-211 Стерео» з компонентів
    ├── Services/
    │   ├── IFilePickerService.cs    # Контракт вибору файлів
    │   └── WpfFilePickerService.cs  # Реалізація діалогу вибору аудіофайлів
    ├── ViewModels/
    │   ├── ObservableObject.cs      # Базовий клас INPC
    │   ├── RelayCommand.cs          # Команди ICommand
    │   └── MainViewModel.cs         # Головна ViewModel плеєра
    ├── Views/
    │   ├── CassetteWindow.xaml      # Вікно касети (таймер, прогрес, плейліст, додавання треків)
    │   ├── CassetteWindow.xaml.cs   # Code-behind вікна касети
    │   ├── MainWindow.xaml          # Прозоре вікно плеєра
    │   └── MainWindow.xaml.cs       # SkiaSharp WriteableBitmap host, миша та Drag & Drop
    ├── App.xaml
    └── App.xaml.cs
```

---

## 2. Технологічний стек і патерни

* **.NET 10.0** (`net10.0` / `net10.0-windows`), C# 13/14, Visual Studio 2026.
* **Рендеринг:** чистий векторний рендер **SkiaSharp 4.157.0** прямо в WPF `WriteableBitmap` (`PixelFormats.Pbgra32`).
* **Аудіо & DSP:** **NAudio 3.3.0** (`WaveOut`, `ISampleProvider.Read(Span<float>)`, фільтри `BiQuadFilter.LowShelf`, `BiQuadFilter.HighShelf`, `BiQuadFilter.LowPassFilter`).
* **Мови інтерфейсу:**
  * Написи на панелі магнітофона — **автентичні заводські** (`ВЕСНА 211 СТЕРЕО`, `ГРОМКОСТЬ ЛЕВ/ПРАВ`, `ТЕМБР ВЧ`, `УРОВ ЗАПИСИ`, `СШП`, `СБРОС`, `КАНАЛ 1/2`).
  * Інтерфейс програми, вікно касети, діалоги та підказки — **англійською мовою**.
* **Патерни проектування:**
  * **Composite / Widget Pattern:** будь-який магнітофон складається з ієрархії віджетів `IDeckElement`.
  * **Template Method:** `DeckElementBase`, `DeckButtonBase`, `DeckAdjustableBase`.
  * **Builder / Fluent Registration:** `DeckDefinition.Add(...)` збирає вузли магнітофона у C# з повною перевіркою типів під час компіляції.
  * **Flyweight:** `DeckFonts` кешує `SKFont` без повторних алокацій пам'яті.
  * **Decoupled Audio Core:** шар `MagicPlayer.Audio` повністю ізольований від UI і в майбутньому може бути легко замінений на C++-рушій без змін в інтерфейсі плеєра.

---

## 3. Керування та гарячі клавіші

* **Перетягування магнітофона:** затиснути ліву кнопку миші на корпусі або ручці перенесення.
* **`Tab` або кнопка `[⇅]` на корпусі:** фізичний розворот на **180°** (перемикання між положенням ручкою вгору і горизонтальним положенням).
* **Клік по касеті або клавіша `⏏`:** відкриває вікно **«Audio Cassette • Playlist»** із повзунком треку, таймерами та списком композицій.
* **Drag & Drop:** перетягни аудіофайли (MP3, WAV, FLAC, M4A, WMA) прямо на корпус магнітофона.
* **Клавіші `◄◄` та `►►`:**
  * **ЛКМ:** попередній / наступний трек;
  * **ПКМ:** швидка перемотка назад / вперед на 5 секунд.
* **Пробіл (`Space`):** Play / Pause.
* **Кнопка біля лічильника (`СБРОС`):** скидає лічильник витрати стрічки.
* **Повзунки:** регулювання лівою кнопкою миші; клік правою кнопкою — скидання у нейтральне положення (`DefaultValue`).
* **Кнопки `[—]` та `[✕]`:** згорнути / закрити плеєр.

---

## 4. Як додати новий магнітофон (наприклад, Маяк-205 або Юпітер-203)

Усі необхідні деталі для котушкових і касетних магнітофонів уже є в бібліотеці `MagicPlayer.Elements`!
Щоб створити нову модель (наприклад, **Маяк-205**):
1. Створи новий WPF-проєкт (наприклад, `MagicPlayer.Mayak205`) та підключи посилання на `MagicPlayer.Elements` і `MagicPlayer.Audio`.
2. Створи клас деки, наслідуючись від `DeckDefinition`:
   * Додай корпус `ChassisElement` із дерев'яними боковинами (`HasWoodenSides = true`);
   * Додай дві великі відкриті бобіни `ReelToReelElement` (ліва та права приймальна `IsTakeUpReel = true`);
   * Додай стрілочні індикатори `VuMeterElement` (`Style = VuMeterStyle.WideDial`);
   * Додай поворотні крутилки `KnobElement` для гучності та тембрів;
   * Додай клавіші, шильдик `BadgeElement` ("МАЯК 205") та лічильник.
3. Скопіюй легкий хост `MainWindow` і `CassetteWindow` — і новий магнітофон готовий!

---

## 5. Правила розробки для наступних сесій

* **Мова коментарів у коді:** виключно англійська (коментарі не видаляти).
* **Сигнатури методів:** пишуться виключно в один рядок без переносу параметрів.
* **Формат правок:** покроково (1 крок = зміна в одному файлі); повний код надається тільки для нових файлів або при зміні більше 3 функцій.
* **Принципи:** строге дотримання ООП, SOLID та архітектури віджетів.
```
