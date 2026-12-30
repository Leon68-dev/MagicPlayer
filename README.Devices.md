# RetroPlayer.Devices • Єдина платформа усіх магнітофонів (2D / 3D)

Специфікація архітектури та план міграції окремих моделей магнітофонів у єдиний WPF-додаток **`RetroPlayer.Devices`** зі спільною базовою інфраструктурою, безшовним перемиканням пристроїв та новим проєктом **`RetroPlayer.Base3D`** для 3D-девайсів.

---

## 1. Цільова структура Solution (`RetroPlayer.slnx`)

Базові бібліотеки залишаються окремими проєктами, усі 3D-утиліти виносяться в **`RetroPlayer.Base3D`**, а всі моделі техніки (касетні та котушкові, 2D та 3D) об'єднуються в єдиний виконуваний проєкт **`RetroPlayer.Devices`**.

```text
RetroPlayer.slnx
│
├── RetroPlayer.Audio.Native/      # Нативний C++ WASAPI / DSP рушій (без змін)
├── RetroPlayer.Audio/             # IAudioPlayerService, IGraphicEqualizerService, NAudioPlayerService (без змін)
├── RetroPlayer.Elements/          # 2D-віджети, ReelFlangeLibrary, DeckHostRenderer, DeckButtonAction.SwitchDeck (без змін)
├── RetroPlayer.Base/              # Спільна WPF/MVVM-база (ОНОВЛЕНО: SharedPlaybackContext, пошук у ViewModel, Behavior)
│   ├── Behaviors/
│   │   └── ControlDoubleClickBehavior.cs
│   ├── Services/                  # IDeckSettingsService, IFilePickerService, IScreenSaverInhibitor, JsonDeckSettingsService, PlaylistFileService, WindowsScreenSaverInhibitor, WpfFilePickerService
│   ├── ViewModels/                # SharedPlaybackContext, DeckMainViewModelBase, IDeckHostViewModel, IPlaylistViewModel, ObservableObject, RelayCommand
│   └── Views/                     # DeckCanvasView, PlaylistWindow
│
├── RetroPlayer.Base3D/            # ЗАПЛАНОВАНО: спільна 3D-інфраструктура (SRP/ISP для 3D-девайсів)
│   ├── Abstractions/              # IDeck3DPart, Deck3DHitZone, Deck3DHitTarget, IDeck3DScene, Deck3DGeometryProfile, Deck3DPartBase
│   ├── Core/                      # MeshBuilder3D, SkiaTextureHelper
│   └── Views/                     # Deck3DViewportView
│
└── RetroPlayer.Devices/           # Єдиний WPF-додаток (WinExe) для всієї техніки (СТВОРЕНО КАРКАС + Vesna211)
    ├── App.xaml(.cs)              # Composition Root (ShutdownMode.OnMainWindowClose, реєстрація IDeviceModule)
    ├── Models/
    │   ├── DeviceEnums.cs         # DeviceCategory, DeviceRenderMode
    │   ├── DeviceDescriptor.cs    # Незмінний опис моделі та розмірів вікна
    │   ├── IDeviceModule.cs       # Поліморфний контракт модуля пристрою (без switch)
    │   ├── DeviceCatalogItem.cs   # Елемент відображення у списку каталогу
    │   └── DevicesAppSettings.cs  # Загальні налаштування додатка та спільний плейліст
    ├── Services/
    │   ├── SharedPlaybackSession.cs
    │   ├── IDeviceCatalog.cs
    │   ├── DeviceCatalog.cs
    │   ├── IDeviceCatalogDialogService.cs
    │   ├── WpfDeviceCatalogDialogService.cs
    │   ├── IPlaylistWindowService.cs
    │   └── WpfPlaylistWindowService.cs
    ├── ViewModels/
    │   ├── MainShellViewModel.cs
    │   └── DeviceCatalogViewModel.cs
    ├── Views/
    │   ├── MainWindow.xaml(.cs)          # Хост рендерингу + кнопка "⇄ Devices" + Ctrl+D / F2 (мінімальний code-behind)
    │   └── DeviceCatalogWindow.xaml(.cs) # Модальний каталог пристроїв (без логіки у code-behind)
    └── Devices/
        ├── Cassette/
        │   ├── Vesna211/          # ГОТОВО: Vesna211ViewModel, Vesna211DeviceModule, Decks/, Services/, Widgets/
        │   └── Vesna207/          # Очікує перегляду файлів та міграції
        ├── Cassette/ або ReelToReel/
        │   └── Mayak232/          # Очікує перегляду файлів та міграції
        ├── ReelToReel/
        │   ├── Jupiter106/        # Наступний 2D-девайс (5-смуговий EQ)
        │   ├── Mayak205/          # Очікує перегляду файлів та міграції
        │   └── Nota203/           # Очікує перегляду файлів та міграції
        └── ReelToReel3D/
            ├── Jupiter2033D/      # Очікує створення RetroPlayer.Base3D
            └── Astra11013D/       # Очікує створення RetroPlayer.Base3D та перегляду файлів
```

> **Примітка:** Існуючі окремі проєкти моделей у `RetroPlayer.slnx` тимчасово залишаються на період міграції та перевірки, після чого видаляються.

---

## 2. Ключові архітектурні рішення

### 2.1. ООП-дизайн, SOLID і чистий MVVM
* **Один інтерфейс / клас — один файл:** кожен інтерфейс, клас і модель виносяться в окремі файли (`IDeviceCatalog.cs` + `DeviceCatalog.cs`, `IDeviceCatalogDialogService.cs` + `WpfDeviceCatalogDialogService.cs`, `IPlaylistWindowService.cs` + `WpfPlaylistWindowService.cs`, `IDeviceModule.cs` + `DeviceDescriptor.cs` + `DeviceCatalogItem.cs`).
* **Вибір пристроїв без `switch` (Registry + Factory Method / Open-Closed Principle):**
  * кожна модель надає власну реалізацію **`IDeviceModule`** (`Descriptor` + `CreateViewModel(SharedPlaybackSession)`);
  * **`DeviceCatalog`** зберігає всі модулі у `Dictionary<string, IDeviceModule>` (case-insensitive) — додавання нової моделі не потребує змін існуючої логіки перемикання, лише реєстрації нового `IDeviceModule` у Composition Root (`App.xaml.cs`);
  * для 3D-девайсів перемикання поверхні рендерингу (`2D` / `3D`) також будуватиметься через поліморфний адаптер/стратегію без `switch`.
* **Уся логіка у ViewModel та сервісах (без логіки в code-behind):**
  * діалог вибору пристрою, керування спільним `PlaylistWindow`, фільтрація плейліста, контекстні дії треків, подвійний клік і гарячі клавіші реалізовані через ViewModel, сервіси, `InputBindings` та `ControlDoubleClickBehavior`;
  * у `.xaml.cs` залишається лише `InitializeComponent()`, прив'язка `DataContext`, UI-взаємодія зі `Slider` (`PlaylistWindow`) та прив'язка хост-контролу `DeckCanvasView` (`MainWindow`).

### 2.2. Вибір та перемикання пристроїв
* Єдине головне вікно (`MainWindow`) динамічно підключає активну поверхню рендерингу:
  * **2D-моделі** → `DeckCanvasView` (`RetroPlayer.Base`)
  * **3D-моделі** → `Deck3DViewportView` (`RetroPlayer.Base3D`)
* **Динамічний розмір вікна:** при перемиканні моделі `MainShellViewModel` оновлює `WindowWidth`, `WindowHeight` і `WindowTitle` з `DeviceDescriptor` конкретної моделі (`MainWindow` підлаштовує `Width` і `Height` автоматично).
* **Старт додатка:** одразу відкривається остання вибрана модель (`LastDeviceId` із загальних налаштувань додатка). Якщо значення відсутнє або недійсне — відкривається перша зареєстрована модель із `DeviceCatalog`.
* **Окреме вікно-каталог (`DeviceCatalogWindow` + `DeviceCatalogViewModel`):**
  * відображає зареєстровані пристрої з комбінованою фільтрацією за типом (**All Types**, **Cassette**, **Reel-to-Reel**) та режимом (**All Modes**, **2D**, **3D**);
  * позначає поточну активну модель бейджем `ACTIVE`;
  * вибір виконується по подвійному кліку, `Enter` або кнопці `Select` (`Escape` або `Cancel` скасовує);
  * відкривається за допомогою:
    1. гарячих клавіш **`Ctrl+D`** або **`F2`** (`Window.InputBindings` у `MainWindow.xaml`);
    2. **видимої кнопки `⇄ Devices`** у правому верхньому куті `MainWindow`;
    3. дії **`DeckButtonAction.SwitchDeck`** (для сумісності з `DeckEnums.cs`).

### 2.3. Спільна аудіо- та плейліст-сесія (`SharedPlaybackSession`)
* В межах запуску `RetroPlayer.Devices` створюється **один спільний екземпляр `NAudioPlayerService`** (`IsExclusiveMode = false`), `WpfFilePickerService`, `WinampPlaylistFileService`, `WindowsScreenSaverInhibitor`, `SharedPlaybackContext` та `JsonDeckSettingsService<DevicesAppSettings>`.
* **При перемиканні моделі:**
  * відтворення **не переривається** (поточний трек і позиція зберігаються);
  * `ObservableCollection<TrackItem> Playlist`, `CurrentTrack`, `SelectedTrack`, `CurrentPlaylistPath`, `IsPlaylistDirty`, `IsShuffleEnabled`, `RepeatMode`, `IsPlaylistOpen` залишаються **спільними** через `SharedPlaybackContext`;
  * один спільний екземпляр **`PlaylistWindow`** (утримується `WpfPlaylistWindowService`, `Owner` призначається безпечно після `IsLoaded` головного вікна) переприв'язується до активної `ViewModel` без втрати стану;
  * попередня `ViewModel` коректно від'єднує свої обробники подій (`DeckCanvasView.Detach(disposeViewModel: false)`) і зберігає свої налаштування (`SaveSettings()`), **не викликаючи `Dispose()`** на спільному `IAudioPlayerService`, `IScreenSaverInhibitor` та плейлісті;
  * `ShutdownMode = ShutdownMode.OnMainWindowClose` гарантує, що прихований `PlaylistWindow` не блокує вихід, а `Dispose()` спільних ресурсів виконується лише при повному закритті `MainWindow`.

### 2.4. Збереження стану та налаштувань (JSON)
Використовується існуючий `JsonDeckSettingsService<T>`:

1. **Загальні налаштування додатка та спільний плейліст** (`%LocalAppData%\RetroPlayer.Devices\settings.json` — клас `DevicesAppSettings`):
   * `LastDeviceId`
   * `CurrentPlaylistPath`
   * `CurrentTrackIndex`
   * `IsShuffleEnabled`
   * `RepeatMode`
   * `SavedPlaylistTracks`
2. **Індивідуальні налаштування кожної моделі** (`%LocalAppData%\RetroPlayer.Devices\<DeviceId>\settings.json`):
   * для кожної моделі ізольовано через `session.CreateDeviceSettingsService<TSettings>(Descriptor.Id)` зберігається останній стан її **гучності, балансу, тембру (`Bass`, `Treble`, `VolumeLeft`, `VolumeRight`, `MasterVolume`), СШП (`IsNoiseReductionEnabled`, `NoiseReductionAmount`), `IsMono`, `IsMuted`, `IsPowered`, `TapeSpeed`, `Rotation`, `ReelStyle`**, 3D-кута (`YawAngleDegrees`) та 5-смугового еквалайзера (лише для моделей із EQ, як `Jupiter106`);
   * **під час старту та кожного перемикання** на модель беруться і застосовуються саме її власні збережені налаштування гучності та тембру (а для моделей із EQ — їхні власні збережені значення смуг еквалайзера);
   * **без скидання еквалайзера:** жодне скидання `IGraphicEqualizerService` у `0.5f` не виконується; еквалайзер існує, зберігається та застосовується виключно в тих моделях магнітофонів, де він передбачений.

---

## 3. Реалізовані точкові правки в `RetroPlayer.Base`

1. **`ViewModels/SharedPlaybackContext.cs` (новий):**
   * тримає спільні `Playlist`, `CurrentTrack`, `SelectedTrack`, `CurrentPlaylistPath`, `IsPlaylistDirty`, `CurrentPlaylistTitle`, `IsShuffleEnabled`, `RepeatMode`, `IsPlaylistOpen`, `IPlaylistFileService`, `IScreenSaverInhibitor` та події змін (`PropertyChanged`, `PlaylistSummaryChanged`).
2. **`ViewModels/DeckMainViewModelBase.cs` (оновлено):**
   * другий конструктор приймає `SharedPlaybackContext` і `ownsAudioService = false` (при роботі у спільній сесії не виконує повторний `RestorePlaylist` при перемиканні моделі та не перезаписує спільний плейліст у `settings.json` окремої моделі);
   * гарантовано застосовує `VolumeMode`, гучність і власні збережені налаштування тембру конкретної моделі (без жодного скидання `IGraphicEqualizerService`);
   * подія `RequestSwitchDeck` та обробка `DeckButtonAction.SwitchDeck` у `HandleDeckAction`;
   * відсутність виклику `Dispose()` для спільного `IAudioPlayerService` та `SharedPlaybackContext` при перемиканні деки, із повним збереженням налаштувань моделі й відпискою від подій `_animationTimer`, `PlaybackEnded` та `_sharedContext`;
   * перенесено логіку вікна плейліста у ViewModel: `SearchQuery`, `HasSearchQuery`, фільтрація через `CollectionViewSource.GetDefaultView(Playlist)`, `ClearSearchCommand`, `PlayTrackCommand`, `OpenTrackLocationCommand`, `CopyTrackPathCommand`.
3. **`ViewModels/IDeckHostViewModel.cs` (оновлено):**
   * додано `event Action? RequestSwitchDeck;`.
4. **`ViewModels/IPlaylistViewModel.cs` (оновлено):**
   * додано `SearchQuery`, `HasSearchQuery`, `ClearSearchCommand`, `PlayTrackCommand`, `OpenTrackLocationCommand`, `CopyTrackPathCommand`.
5. **`Views/DeckCanvasView.xaml.cs` (оновлено):**
   * додано метод **`Detach(bool disposeViewModel = false)`** для чистого від'єднання старої `ViewModel`, зняття захоплення миші та відписки від `DeckHostRenderer` і `_hostWindow` без закриття хост-вікна і без знищення спільного `PlaylistWindow`;
   * у `Attach(...)` додано опційний параметр `PlaylistWindow? sharedPlaylistWindow = null`; при роботі зі спільним `PlaylistWindow` (`_ownsPlaylistWindow == false`) зберігається зовнішній `DataContext` хост-вікна (`MainShellViewModel`), а для вже завантаженого вікна (`IsLoaded`) одразу оновлюється `SurfaceBitmap` і кадр;
   * проброс `RequestSwitchDeck` та дефолтний заголовок `"Playlist"`.
6. **`Behaviors/ControlDoubleClickBehavior.cs` (новий):**
   * attached behavior (`Command`, `CommandParameter`) для обробки `Control.MouseDoubleClick` лівою кнопкою миші з перевіркою `ItemsControl.ContainerFromElement` (щоб подвійний клік по порожньому місцю чи скролбару не запускав команду).
7. **`Views/PlaylistWindow.xaml(.cs)` (оновлено):**
   * у `PlaylistWindow.xaml` перенесено гарячі клавіші (`Ctrl+N/O/S`, `Ctrl+Shift+S`, `Alt+Up/Down`, `Delete`, `Enter`, `Escape`), меню `List ▾` (через `Menu`/`MenuItem` із `Popup`), пошук (`Text="{Binding SearchQuery, UpdateSourceTrigger=PropertyChanged}"`), контекстне меню треку та подвійний клік (`ControlDoubleClickBehavior`);
   * у `PlaylistWindow.xaml.cs` залишилися лише `OnClosing`, синхронізація та перетягування `Slider`, а також `Drag & Drop`.

> **`RetroPlayer.Elements`**, **`RetroPlayer.Audio`** та **`RetroPlayer.Audio.Native`** залишаються без змін.

---

## 4. Запланований проєкт `RetroPlayer.Base3D`

Виокремлення 3D-інфраструктури за принципами **SRP** та **ISP**, щоб не забруднювати `RetroPlayer.Base` класами `Media3D`.

Залежності `RetroPlayer.Base3D`:
* `RetroPlayer.Base`
* `RetroPlayer.Elements`

Склад проєкту (буде перенесено та узагальнено з `RetroPlayer.Jupiter2033D`):
* **`Abstractions/`**
  * `IDeck3DPart` (інтерфейс 3D-вузла: `Model`, `Update(DeckRenderState)`, `RegisterHitTargets(...)`);
  * `Deck3DHitZone`, `Deck3DHitTarget`;
  * `IDeck3DScene` (спільний контракт 3D-сцени: `Camera`, `LightsGroup`, `DeckRootGroup`, `YawAngleDegrees`, `Update`, `UpdateViewportAspect`, `ResolveHit`);
  * `Deck3DGeometryProfile` (конфіг координат і площин панелі: `WorldScale`, `LogicalCenterX/Y`, `WoodBackZ/FrontZ`, `FrontFaceZ`, параметри похилої панелі — щоб одна база працювала для `Jupiter2033D` та майбутньої `Astra11013D`);
  * `Deck3DPartBase` (патерн `Template Method`, використовує `Deck3DGeometryProfile`).
* **`Core/`**
  * `MeshBuilder3D` (процедурна побудова мешів);
  * `SkiaTextureHelper` (рендеринг текстур SkiaSharp у `WriteableBitmap` / WPF `Material`).
* **`Views/`**
  * `Deck3DViewportView.xaml(.cs)` (універсальний хост `Viewport3D`, raycast, обертання по осі Y, drag-and-drop, метод `Detach()` і робота зі спільним `PlaylistWindow` та `RequestSwitchDeck`).

---

## 5. Структура та ключові типи `RetroPlayer.Devices`

Поточні залежності `RetroPlayer.Devices`:
* `RetroPlayer.Audio`
* `RetroPlayer.Base`
* `RetroPlayer.Elements`
*(після створення `RetroPlayer.Base3D` додасться залежність від `RetroPlayer.Base3D`)*

### 5.1. `Models/` (усі типи в окремих файлах)
* **`DeviceEnums.cs`**: `DeviceCategory` (`Cassette`, `ReelToReel`), `DeviceRenderMode` (`Mode2D`, `Mode3D`).
* **`DeviceDescriptor.cs`**: незмінний `record` з `Id`, `DisplayName`, `Category`, `RenderMode`, `WindowWidth`, `WindowHeight`, `PlaylistTitle`, `PlaylistHeader`.
* **`IDeviceModule.cs`**: контракт `DeviceDescriptor Descriptor { get; }` та `IDeckHostViewModel CreateViewModel(SharedPlaybackSession session)`.
* **`DeviceCatalogItem.cs`**: проекція для списку в каталозі (`Module`, `IsActive`, `DisplayName`, `CategoryLabel`, `RenderModeLabel`, `DimensionsLabel`).
* **`DevicesAppSettings.cs`**: `LastDeviceId` + спільний стан плейліста (`CurrentPlaylistPath`, `CurrentTrackIndex`, `IsShuffleEnabled`, `RepeatMode`, `SavedPlaylistTracks`).

### 5.2. `Services/` (інтерфейси й реалізації в окремих файлах)
* **`IDeviceCatalog.cs` / `DeviceCatalog.cs`**: реєстр усіх `IDeviceModule` на базі `Dictionary<string, IDeviceModule>` із фільтрацією за `DeviceCategory` та `DeviceRenderMode`, пошуком `FindById` і fallback `ResolveOrDefault`.
* **`SharedPlaybackSession.cs`**: володіє єдиними `NAudioPlayerService` (`IsExclusiveMode = false`), `WpfFilePickerService`, `WinampPlaylistFileService`, `WindowsScreenSaverInhibitor`, `SharedPlaybackContext` та `JsonDeckSettingsService<DevicesAppSettings>`; виконує `Restore()`, `Save()`, `CreateDeviceSettingsService<TSettings>(deviceId)` і `Dispose()`.
* **`IDeviceCatalogDialogService.cs` / `WpfDeviceCatalogDialogService.cs`**: показ модального `DeviceCatalogWindow` із `MainShellViewModel` без залежності ViewModel від WPF `Window`.
* **`IPlaylistWindowService.cs` / `WpfPlaylistWindowService.cs`**: утримує єдиний `PlaylistWindow`, оновлює заголовок при перемиканні деки й безпечно призначає `Owner`, коли `MainWindow.IsLoaded == true`.

### 5.3. `ViewModels/` та `Views/`
* **`MainShellViewModel.cs`**: керує активним `IDeviceModule`, поточною `IDeckHostViewModel`, динамічними `WindowWidth`, `WindowHeight`, `WindowTitle`, командою `OpenCatalogCommand` та перемиканням пристроїв без розриву музики.
* **`DeviceCatalogViewModel.cs`**: фільтрація категорій/режимів (`IsCategoryAll`, `IsCategoryCassette`, `IsCategoryReel`, `IsModeAll`, `IsMode2D`, `IsMode3D`), вибір `SelectedItem`, `SelectCommand`, `CancelCommand`.
* **`MainWindow.xaml(.cs)`**:
  * контейнер із `DeckCanvasView` (згодом — перемикання 2D/3D-поверхонь без `switch`);
  * кнопка **`⇄ Devices`** у правому верхньому куті;
  * глобальні `InputBindings` **`Ctrl+D`** і **`F2`**;
  * динамічні `Width`/`Height`/`Title` з `MainShellViewModel`;
  * мінімальний code-behind: лише прив'язка `DeckCanvas.Attach/Detach` до спільного `IPlaylistWindowService.SharedWindow` і проброс `RequestSwitchDeck`.
* **`DeviceCatalogWindow.xaml(.cs)`**:
  * темна стилістика платформи (узгоджена з `PlaylistWindow`);
  * повна прив'язка до `DeviceCatalogViewModel` (`Items`, `SelectedItem`, подвійний клік, `Return`, `Escape`, фільтри);
  * у code-behind лише `InitializeComponent()`, `DataContext` і `RequestClose -> DialogResult`.

---

## 6. Етапи реалізації та поточний статус

### Етап 1 — Точкові зміни в `RetroPlayer.Base` ✅ (ВИКОНАНО)
1. ✅ Створено `SharedPlaybackContext` у `RetroPlayer.Base/ViewModels/`.
2. ✅ Адаптовано `DeckMainViewModelBase<TSettings>` під спільний контекст, не-власний `IAudioPlayerService`, власні налаштування моделі (без скидання EQ), пошук/команди плейліста та `RequestSwitchDeck`.
3. ✅ Оновлено `IDeckHostViewModel` (`RequestSwitchDeck`) та `IPlaylistViewModel` (`SearchQuery`, `HasSearchQuery`, `ClearSearchCommand`, `PlayTrackCommand`, `OpenTrackLocationCommand`, `CopyTrackPathCommand`).
4. ✅ Оновлено `DeckCanvasView.xaml.cs` (`Detach`, підтримка спільного `PlaylistWindow`, збереження зовнішнього `DataContext`, проброс `RequestSwitchDeck`).
5. ✅ Створено `ControlDoubleClickBehavior` і перенесено логіку з `PlaylistWindow.xaml.cs` у `PlaylistWindow.xaml` та `DeckMainViewModelBase`.

### Етап 2 — Каркас `RetroPlayer.Devices` і перший 2D-пристрій (`Vesna211`) ✅ (ВИКОНАНО)
1. ✅ Створено `RetroPlayer.Devices.csproj` (додано в Solution у MSVS2026).
2. ✅ Створено `Models/` (`DeviceEnums`, `DeviceDescriptor`, `IDeviceModule`, `DeviceCatalogItem`, `DevicesAppSettings`).
3. ✅ Створено `Services/` (`SharedPlaybackSession`, `IDeviceCatalog`, `DeviceCatalog`, `IDeviceCatalogDialogService`, `WpfDeviceCatalogDialogService`, `IPlaylistWindowService`, `WpfPlaylistWindowService`).
4. ✅ Створено `ViewModels/` (`MainShellViewModel`, `DeviceCatalogViewModel`) і `Views/` (`MainWindow.xaml(.cs)`, `DeviceCatalogWindow.xaml(.cs)`) без логіки в code-behind.
5. ✅ Налаштовано `App.xaml(.cs)` (`ShutdownMode.OnMainWindowClose`).
6. ✅ Перенесено та зареєстровано **`Vesna211`** (`Devices/Cassette/Vesna211/`: `Vesna211ViewModel`, `Vesna211DeviceModule`, `Decks/`, `Services/`, `Widgets/`) — `"vesna-211"`, `820×580`, `DualChannels`, ізольований `settings.json` у `%LocalAppData%\RetroPlayer.Devices\vesna-211\`.

### Етап 3 — Міграція решти 2D-моделей у `RetroPlayer.Devices` ⏳ (ДАЛІ)
1. Перенести та зареєструвати **`Jupiter106`** (Котушковий, 2D, `MasterAndBalance` + власний 5-смуговий EQ, власний `settings.json` у `RetroPlayer.Devices\jupiter-mk106s`).
2. Перевірити перемикання `Vesna211 <-> Jupiter106`: без обриву музики, автоматичний ресайз вікна, збереження/застосування власних налаштувань гучності, тембру та 5-смугового EQ.
3. Після надання файлів перенести та зареєструвати **`Vesna207`**, **`Mayak205`**, **`Mayak232`**, **`Nota203`**.

### Етап 4 — Створення `RetroPlayer.Base3D` та міграція 3D-моделей ⏳
1. Створити `RetroPlayer.Base3D.csproj` і додати до `RetroPlayer.slnx`.
2. Перенести/узагальнити `IDeck3DPart.cs`, `Deck3DHitZone.cs`, `Deck3DHitTarget.cs`, `Deck3DGeometryProfile.cs`, `Deck3DPartBase.cs`, `IDeck3DScene.cs`.
3. Перенести `MeshBuilder3D.cs` та `SkiaTextureHelper.cs`.
4. Створити універсальний `Deck3DViewportView.xaml(.cs)` із `Detach()`, підтримкою спільного `PlaylistWindow` та `RequestSwitchDeck`.
5. Додати посилання на `RetroPlayer.Base3D` у `RetroPlayer.Devices.csproj` і поліморфне перемикання 2D/3D-поверхні в `MainWindow` (без `switch`).
6. Перенести та зареєструвати **`Jupiter2033D`** (власний `settings.json` у `RetroPlayer.Devices\jupiter-203-3d`) і **`Astra11013D`** (після надання файлів).

### Етап 5 — Завершення ⏳
1. Прибрати старі окремі проєкти моделей із `RetroPlayer.slnx`.
2. Оновити скрипти збірки/публікації (`publish-all.cmd` / `publish.cmd` для `RetroPlayer.Devices`) та додати `app.ico`.
```