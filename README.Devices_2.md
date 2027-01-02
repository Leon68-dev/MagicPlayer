Ось переклад стислої версії **`README.Devices.md`** англійською:

```markdown
# RetroPlayer.Devices • Unified Tape Deck Platform (2D / 3D)

A unified WPF application (`RetroPlayer.Devices`) for all 2D/3D models with a shared audio and playlist context, seamless device switching without interrupting playback, and a planned shared 3D base **`RetroPlayer.Base3D`**.

---

## 1. Solution Structure (`RetroPlayer.slnx`)

```text
RetroPlayer.slnx
├── RetroPlayer.Audio.Native/   # C++ WASAPI / DSP (unchanged)
├── RetroPlayer.Audio/          # IAudioPlayerService, IGraphicEqualizerService, NAudioPlayerService (unchanged)
├── RetroPlayer.Elements/       # 2D widgets, ReelFlangeLibrary, DeckHostRenderer, SwitchDeck (unchanged)
├── RetroPlayer.Base/           # Shared WPF/MVVM base (UPDATED)
│   ├── Behaviors/              # ControlDoubleClickBehavior
│   ├── Services/               # IDeckSettingsService, JsonDeckSettingsService, PlaylistFileService, WpfFilePickerService, WindowsScreenSaverInhibitor
│   ├── ViewModels/             # SharedPlaybackContext, DeckMainViewModelBase, IDeckHostViewModel, IPlaylistViewModel, ObservableObject, RelayCommand
│   └── Views/                  # DeckCanvasView, PlaylistWindow
├── RetroPlayer.Base3D/         # PLANNED: 3D infrastructure (SRP/ISP, no Media3D in RetroPlayer.Base)
│   ├── Abstractions/           # IDeck3DPart, Deck3DHitZone, Deck3DHitTarget, IDeck3DScene, Deck3DGeometryProfile, Deck3DPartBase
│   ├── Core/                   # MeshBuilder3D, SkiaTextureHelper
│   └── Views/                  # Deck3DViewportView
└── RetroPlayer.Devices/        # Unified WPF WinExe (SKELETON + Vesna211 DONE)
    ├── App.xaml(.cs)           # Composition Root (ShutdownMode.OnMainWindowClose, IDeviceModule registration)
    ├── Models/                 # DeviceEnums, DeviceDescriptor, IDeviceModule, DeviceCatalogItem, DevicesAppSettings
    ├── Services/               # SharedPlaybackSession, IDeviceCatalog/DeviceCatalog, IDeviceCatalogDialogService/WpfDeviceCatalogDialogService, IPlaylistWindowService/WpfPlaylistWindowService
    ├── ViewModels/             # MainShellViewModel, DeviceCatalogViewModel
    ├── Views/                  # MainWindow.xaml(.cs), DeviceCatalogWindow.xaml(.cs)
    └── Devices/
        ├── Cassette/           # Vesna211 (DONE), Vesna207 (pending)
        ├── ReelToReel/         # Jupiter106 (NEXT, 5-band EQ), Mayak205, Mayak232, Nota203 (pending)
        └── ReelToReel3D/       # Jupiter2033D, Astra11013D (awaiting RetroPlayer.Base3D)
```

*(Standalone model projects temporarily remain in `RetroPlayer.slnx` until migration is complete.)*

---

## 2. Key Architectural Rules

* **OOP / SOLID / Pure MVVM:**
  * One interface / class = one file.
  * Device selection without `switch`: each model implements `IDeviceModule` (`Descriptor` + `CreateViewModel(SharedPlaybackSession)`), is registered in `App.xaml.cs`, and is stored in `DeviceCatalog` (`Dictionary<string, IDeviceModule>`, case-insensitive). 2D/3D render surfaces will also be switched polymorphically without `switch`.
  * All logic lives in ViewModels and services; `.xaml.cs` contains only `InitializeComponent()`, `DataContext`, `DialogResult`, `Slider` (`PlaylistWindow`), and `DeckCanvas.Attach/Detach` (`MainWindow`).
* **Deck Switching and Window:**
  * Starts with `LastDeviceId` (fallback — first model in `DeviceCatalog`).
  * `MainShellViewModel` dynamically updates `WindowWidth`, `WindowHeight`, and `WindowTitle` from `DeviceDescriptor`.
  * The `DeviceCatalogWindow` (`Ctrl+D`, `F2`, `⇄ Devices` button, `DeckButtonAction.SwitchDeck`) filters by `DeviceCategory` (`Cassette`/`ReelToReel`) and `DeviceRenderMode` (`Mode2D`/`Mode3D`), and marks the current model with an `ACTIVE` badge.
* **Shared Session (`SharedPlaybackSession`):**
  * Single instances of `NAudioPlayerService` (`IsExclusiveMode = false`), `WpfFilePickerService`, `WinampPlaylistFileService`, `WindowsScreenSaverInhibitor`, `SharedPlaybackContext`, and shared `PlaylistWindow` (`WpfPlaylistWindowService`, `Owner` assigned after `IsLoaded`).
  * Switching models does not interrupt the track: the previous `ViewModel` performs `DeckCanvasView.Detach(disposeViewModel: false)` and `SaveSettings()` without calling `Dispose()` on shared resources; `Dispose()` is called only when `MainWindow` closes.
* **Settings (`JsonDeckSettingsService<T>`):**
  * Shared + playlist → `%LocalAppData%\RetroPlayer.Devices\settings.json` (`DevicesAppSettings`: `LastDeviceId`, `CurrentPlaylistPath`, `CurrentTrackIndex`, `IsShuffleEnabled`, `RepeatMode`, `SavedPlaylistTracks`).
  * Per-device → `%LocalAppData%\RetroPlayer.Devices\<DeviceId>\settings.json` via `session.CreateDeviceSettingsService<TSettings>(Descriptor.Id)` (volume, balance, tone, noise reduction, `IsMono`, `IsMuted`, `IsPowered`, `TapeSpeed`, `Rotation`, `ReelStyle`, `YawAngleDegrees`, and EQ only for models with EQ).
  * On startup and every switch, the model's own saved parameters are applied. **No reset of `IGraphicEqualizerService` to `0.5f` is performed.**

---

## 3. Changes Made in `RetroPlayer.Base`

* **`SharedPlaybackContext`**: shared playlist state (`Playlist`, `CurrentTrack`, `SelectedTrack`, `CurrentPlaylistPath`, `IsPlaylistDirty`, `CurrentPlaylistTitle`, `IsShuffleEnabled`, `RepeatMode`, `IsPlaylistOpen`, `IPlaylistFileService`, `IScreenSaverInhibitor`).
* **`DeckMainViewModelBase<TSettings>`**: second constructor accepting `SharedPlaybackContext` (`ownsAudioService = false`, skipping repeated `RestorePlaylist` and not saving the playlist into the model's `settings.json`); applies the model's own settings without resetting EQ; `RequestSwitchDeck` + `DeckButtonAction.SwitchDeck`; clean detachment without calling `Dispose()` on the shared audio service; playlist search and commands (`SearchQuery`, `HasSearchQuery`, `ClearSearchCommand`, `PlayTrackCommand`, `OpenTrackLocationCommand`, `CopyTrackPathCommand`).
* **`IDeckHostViewModel` / `IPlaylistViewModel`**: added `RequestSwitchDeck` and search/track commands and properties.
* **`DeckCanvasView.xaml.cs`**: `Detach(bool disposeViewModel = false)` method, `sharedPlaylistWindow` parameter in `Attach(...)`, preserving the host's external `DataContext`, forwarding `RequestSwitchDeck`, updating an already-loaded window.
* **`ControlDoubleClickBehavior` + `PlaylistWindow.xaml(.cs)`**: hotkeys, `List ▾` menu, search filter, context menu, and double-click moved to XAML/ViewModel; `.xaml.cs` retains only `OnClosing`, `Slider`, and `Drag & Drop`.

---

## 4. Stages and Status

1. **Stage 1 (`RetroPlayer.Base`) — ✅ Completed.**
2. **Stage 2 (`RetroPlayer.Devices` skeleton + `Vesna211`) — ✅ Completed** (`"vesna-211"`, `820×580`, `DualChannels`, `Devices/Cassette/Vesna211/`: `Vesna211ViewModel`, `Vesna211DeviceModule`, `Decks/`, `Services/`, `Widgets/`).
3. **Stage 3 (Remaining 2D models) — ⏳ Next:**
   * Migrate **`Jupiter106`** (reel-to-reel 2D, `MasterAndBalance` + 5-band EQ, `RetroPlayer.Devices\jupiter-mk106s`), verify switching `Vesna211 <-> Jupiter106`.
   * Next migrate **`Vesna207`**, **`Mayak205`**, **`Mayak232`**, **`Nota203`**.
4. **Stage 4 (`RetroPlayer.Base3D` + 3D models) — ⏳ Pending:**
   * Create `RetroPlayer.Base3D` (depends on `RetroPlayer.Base`, `RetroPlayer.Elements`), generalize `IDeck3DPart`, `Deck3DGeometryProfile`, `Deck3DPartBase`, `IDeck3DScene`, `MeshBuilder3D`, `SkiaTextureHelper`, `Deck3DViewportView` with `Detach()`.
   * Polymorphic 2D/3D switching in `MainWindow` (without `switch`), migrate **`Jupiter2033D`** and **`Astra11013D`**.
