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
├── RetroPlayer.Base/              # Спільна WPF/MVVM-база (мінімальні точкові правки для спільної сесії)
├── RetroPlayer.Base3D/            # НОВИЙ ПРОЄКТ: спільна 3D-інфраструктура (SRP/ISP для 3D-девайсів)
│
└── RetroPlayer.Devices/           # НОВИЙ ПРОЄКТ (WinExe): єдиний додаток для всієї техніки
    ├── Models/                    # DeviceCategory, DeviceRenderMode, DeviceDescriptor, DevicesAppSettings
    ├── Services/                  # SharedPlaybackSession, DeviceCatalog, DeviceFactory
    ├── Views/                     # MainWindow (хост 2D/3D + утилітні кнопки), DeviceCatalogWindow
    └── Devices/
        ├── Cassette/
        │   ├── Vesna211/          # Етап 1 (файли вже переглянуто)
        │   └── Vesna207/          # Етап 2 (очікує перегляду файлів)
        ├── Cassette/ або ReelToReel/
        │   └── Mayak232/          # Етап 2 (очікує перегляду файлів)
        ├── ReelToReel/
        │   ├── Jupiter106/        # Етап 1 (файли вже переглянуто)
        │   ├── Mayak205/          # Етап 2 (очікує перегляду файлів)
        │   └── Nota203/           # Етап 2 (очікує перегляду файлів)
        └── ReelToReel3D/
            ├── Jupiter2033D/      # Етап 1 (файли вже переглянуто)
            └── Astra11013D/       # Етап 2 (очікує перегляду файлів)
```

> **Примітка:** Існуючі окремі проєкти моделей у `RetroPlayer.slnx` тимчасово залишаються на період міграції та перевірки, після чого видаляються.

---

## 2. Ключові архітектурні рішення

### 2.1. Вибір та перемикання пристроїв
* Єдине головне вікно (`MainWindow`) динамічно перемикає активну поверхню рендерингу:
  * **2D-моделі** → `DeckCanvasView` (`RetroPlayer.Base`)
  * **3D-моделі** → `Deck3DViewportView` (`RetroPlayer.Base3D`)
* **Динамічний розмір вікна:** при перемиканні моделі `MainWindow` автоматично підлаштовує `Width` і `Height` під розміри з `DeviceDescriptor` конкретної моделі.
* **Старт додатка:** одразу відкривається остання вибрана модель (`LastDeviceId` із загальних налаштувань додатка). Якщо значення відсутнє або недійсне — відкривається модель за замовчуванням із каталогу.
* **Окреме вікно-каталог (`DeviceCatalogWindow`):**
  * відображає зареєстровані пристрої з фільтрацією за типом (**Касетні** / **Котушкові**) і режимом (**2D** / **3D**);
  * відкривається за допомогою:
    1. гарячих клавіш **`Ctrl+D`** або **`F2`**;
    2. **видимої кнопки поруч із кнопками `-` та `X`** у правому верхньому куті головного вікна;
    3. дії **`DeckButtonAction.SwitchDeck`** (для сумісності з `DeckEnums.cs`).

### 2.2. Спільна аудіо- та плейліст-сесія (`SharedPlaybackSession`)
* В межах запуску `RetroPlayer.Devices` створюється **один спільний екземпляр `NAudioPlayerService`** (`IAudioPlayerService`, `IGraphicEqualizerService`).
* **При перемиканні моделі:**
  * відтворення **не переривається** (поточний трек і позиція зберігаються);
  * `ObservableCollection<TrackItem> Playlist`, `CurrentTrack`, `SelectedTrack`, `CurrentPlaylistPath`, `IsPlaylistDirty`, `IsShuffleEnabled`, `RepeatMode` залишаються **спільними**;
  * одне спільне вікно **`PlaylistWindow`** переприв'язується до активної `ViewModel` без втрати стану;
  * попередня `ViewModel` коректно від'єднує свої обробники подій і зберігає свої налаштування, **не викликаючи `Dispose()`** на спільному `IAudioPlayerService`, `IScreenSaverInhibitor` та плейлісті;
  * `Dispose()` спільних ресурсів виконується лише при повному закритті `MainWindow`.

### 2.3. Збереження стану та налаштувань (JSON)
Використовується існуючий `JsonDeckSettingsService<T>`:

1. **Загальні налаштування додатка та спільний плейліст** (`%LocalAppData%\RetroPlayer.Devices\settings.json`):
   * `LastDeviceId`
   * `CurrentPlaylistPath`
   * `CurrentTrackIndex`
   * `IsShuffleEnabled`
   * `RepeatMode`
   * `SavedPlaylistTracks`
2. **Індивідуальні налаштування кожної моделі** (`%LocalAppData%\RetroPlayer.Devices\<DeviceId>\settings.json`):
   * для кожної моделі зберігається останній стан її **гучності, балансу, тембру (`Bass`, `Treble`, `VolumeLeft`, `VolumeRight`, `MasterVolume`), СШП (`IsNoiseReductionEnabled`, `NoiseReductionAmount`), `IsMono`, `IsMuted`, `IsPowered`, `TapeSpeed`, `Rotation`, `ReelStyle`**, 3D-кута (`YawAngleDegrees`) та 5-смугового еквалайзера (лише для моделей із EQ, як `Jupiter106`);
   * **під час старту та кожного перемикання** на модель беруться і застосовуються саме її власні збережені налаштування гучності та тембру (а для моделей із EQ — їхні власні збережені значення смуг еквалайзера);
   * **без скидання еквалайзера:** жодне скидання `IGraphicEqualizerService` у `0.5f` не виконується; еквалайзер існує, зберігається та застосовується виключно в тих моделях магнітофонів, де він передбачений.

---

## 3. Мінімальні точкові правки в `RetroPlayer.Base`

1. **Новий контракт/клас спільної сесії** (наприклад, `SharedPlaybackContext`):
   * тримає спільні `Playlist`, `CurrentTrack`, `SelectedTrack`, `CurrentPlaylistPath`, `IsPlaylistDirty`, `IsShuffleEnabled`, `RepeatMode`, `IsPlaylistOpen`, `IScreenSaverInhibitor` та події змін (відповідає **SRP** та **DIP**).
2. **`DeckMainViewModelBase<TSettings>`:**
   * опційний конструктор/параметр для роботи зі спільним `SharedPlaybackContext` (`ownsAudioService: false`, без повторного завантаження треку в `RestorePlaylist` при перемиканні моделі);
   * гарантоване застосування `VolumeMode`, гучності та власних збережених налаштувань тембру конкретної моделі (без жодного скидання `IGraphicEqualizerService`; еквалайзер завантажують і застосовують тільки ті моделі, де він є);
   * подія `RequestSwitchDeck` та обробка `DeckButtonAction.SwitchDeck` у `HandleDeckAction`;
   * відсутність виклику `Dispose()` для спільного `IAudioPlayerService` та `IScreenSaverInhibitor` при перемиканні деки (збереження налаштувань моделі й відписка від подій залишаються обов'язковими).
3. **`DeckCanvasView`:**
   * додати метод **`Detach()`** для чистого від'єднання старої `ViewModel` та подій `DeckHostRenderer` без закриття хост-вікна і без знищення спільного `PlaylistWindow` (або передавати зовнішній `PlaylistWindow` у `Attach`).
   * підтримка гарячих клавіш `Ctrl+D` / `F2` (або на рівні `MainWindow` в `RetroPlayer.Devices`, щоб працювало однаково і для 2D, і для 3D).

> **`RetroPlayer.Elements`**, **`RetroPlayer.Audio`** та **`RetroPlayer.Audio.Native`** залишаються без змін.

---

## 4. Новий проєкт `RetroPlayer.Base3D`

Виокремлення 3D-інфраструктури за принципами **SRP** та **ISP**, щоб не забруднювати `RetroPlayer.Base` класами `Media3D`.

Залежності `RetroPlayer.Base3D`:
* `RetroPlayer.Base`
* `RetroPlayer.Elements`

Склад проєкту (перенесено та узагальнено з `RetroPlayer.Jupiter2033D`):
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

Залежності `RetroPlayer.Devices`:
* `RetroPlayer.Audio`
* `RetroPlayer.Base`
* `RetroPlayer.Base3D`
* `RetroPlayer.Elements`

### 5.1. `Models/`
* **`DeviceCategory`**: `Cassette`, `ReelToReel`
* **`DeviceRenderMode`**: `Mode2D`, `Mode3D`
* **`DeviceDescriptor`** (незмінний опис моделі):
  * `Id` (наприклад: `"vesna-211"`, `"jupiter-mk106s"`, `"jupiter-203-3d"`)
  * `DisplayName`
  * `Category` (`DeviceCategory`)
  * `RenderMode` (`DeviceRenderMode`)
  * `WindowWidth`, `WindowHeight`
  * `PlaylistTitle`, `PlaylistHeader`
  * `CreateViewModel` (фабричний делегат `Func<IAudioPlayerService, IFilePickerService, SharedPlaybackContext, IDeckHostViewModel>`)
  * `Create3DScene` (опційний делегат для 3D-моделей)
* **`DevicesAppSettings`**: `LastDeviceId` + спільний стан плейліста (`CurrentPlaylistPath`, `CurrentTrackIndex`, `IsShuffleEnabled`, `RepeatMode`, `SavedPlaylistTracks`).

### 5.2. `Services/`
* **`IDeviceCatalog` / `DeviceCatalog`**: реєстр усіх моделей із фільтрацією за `DeviceCategory` та `DeviceRenderMode`.
* **`SharedPlaybackSession`**: володіє єдиними `NAudioPlayerService`, `WpfFilePickerService`, `WinampPlaylistFileService`, `WindowsScreenSaverInhibitor`, `SharedPlaybackContext` та `JsonDeckSettingsService<DevicesAppSettings>`. Виконує відновлення та автозбереження спільного плейліста при старті/закритті.

### 5.3. `Views/`
* **`MainWindow.xaml(.cs)`**:
  * контейнер (`ContentControl` або перемикання `DeckCanvasView` / `Deck3DViewportView`);
  * спільний оверлей у правому верхньому куті з **видимою кнопкою відкриття каталогу пристроїв поруч із кнопками `-` та `X`**;
  * глобальна обробка клавіш **`Ctrl+D`** і **`F2`**;
  * динамічна зміна `Width`/`Height` під активний `DeviceDescriptor`;
  * єдиний екземпляр `PlaylistWindow`, який переприв'язується при зміні моделі.
* **`DeviceCatalogWindow.xaml(.cs)`**:
  * окреме вікно вибору моделі у темній стилістиці платформи (узгодженій із `PlaylistWindow`);
  * фільтри: `All`, `Cassette`, `Reel-to-Reel`, `2D`, `3D`;
  * індикація поточного активного пристрою та запуск обраного по подвійному кліку або кнопці `Select`.

---

## 6. Етапи реалізації (покроково, 1 крок = 1 файл)

### Етап 1 — Точкові зміни в `RetroPlayer.Base`
1. Створити `SharedPlaybackContext` у `RetroPlayer.Base/ViewModels/`.
2. Адаптувати `DeckMainViewModelBase<TSettings>` під спільний контекст, не-власний `IAudioPlayerService`, застосування власних збережених налаштувань тембру моделі (без скидання EQ) та подію `RequestSwitchDeck`.
3. Оновити `IDeckHostViewModel` (додати `RequestSwitchDeck`).
4. Оновити `DeckCanvasView.xaml.cs` (додати `Detach()`, підтримку зовнішнього `PlaylistWindow`, проброс `RequestSwitchDeck`).

### Етап 2 — Створення `RetroPlayer.Base3D`
1. Створити `RetroPlayer.Base3D.csproj` і додати до `RetroPlayer.slnx`.
2. Перенести/узагальнити `IDeck3DPart.cs`, `Deck3DGeometryProfile.cs`, `Deck3DPartBase.cs`, `IDeck3DScene.cs`.
3. Перенести `MeshBuilder3D.cs` та `SkiaTextureHelper.cs`.
4. Створити універсальний `Deck3DViewportView.xaml(.cs)` із `Detach()` та підтримкою спільного `PlaylistWindow`.

### Етап 3 — Каркас `RetroPlayer.Devices` і міграція 3 готових моделей
1. Створити `RetroPlayer.Devices.csproj` і додати до `RetroPlayer.slnx`.
2. Додати `Models/` (`DeviceCategory`, `DeviceRenderMode`, `DeviceDescriptor`, `DevicesAppSettings`).
3. Додати `Services/` (`SharedPlaybackSession`, `DeviceCatalog`).
4. Додати `Views/` (`DeviceCatalogWindow.xaml(.cs)`, `MainWindow.xaml(.cs)`).
5. Перенести та зареєструвати в `DeviceCatalog`:
   * **`Vesna211`** (Касетний, 2D, `DualChannels`) — власний `settings.json` у `RetroPlayer.Devices\vesna-211`;
   * **`Jupiter106`** (Котушковий, 2D, `MasterAndBalance` + 5-смуговий EQ) — власний `settings.json` у `RetroPlayer.Devices\jupiter-mk106s`;
   * **`Jupiter2033D`** (Котушковий, 3D, `MasterAndBalance`) — на базі `RetroPlayer.Base3D`, власний `settings.json` у `RetroPlayer.Devices\jupiter-203-3d`.
6. Зібрати й перевірити плавне перемикання без обриву музики, підміну розміру вікна, збереження/застосування власних налаштувань гучності та тембру/EQ кожної моделі.

### Етап 4 — Міграція решти моделей (після надання їхніх файлів)
* Перенести та зареєструвати **`Vesna207`**, **`Mayak205`**, **`Mayak232`**, **`Nota203`**, **`Astra11013D`** (для `Astra11013D` використати спільний `RetroPlayer.Base3D`).

### Етап 5 — Завершення
* Прибрати старі окремі проєкти моделей із `RetroPlayer.slnx`.
* Оновити скрипти збірки/публікації (`publish-all.cmd` / `publish.cmd` для `RetroPlayer.Devices`).
```