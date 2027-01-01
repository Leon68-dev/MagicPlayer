# RetroPlayer Migration Map
Base (5): Elements (SkiaSharp), Audio (NAudio), Audio.Native (C++ WASAPI/MF), Base (WPF/MVVM/Playlist), Devices (shell + catalog + Devices/Cassette|Reel).
Legacy apps (8): Astra11013D (3D), Jupiter106, Jupiter2033D (3D), Mayak205, Mayak232, Nota203, Vesna207, Vesna211.
Target layout inside Devices: Devices/<Type>/<Model>/{<Model>DeviceModule.cs, <Model>ViewModel.cs, Decks/, Services/, Widgets/}.
Reference: Devices/Cassette/Vesna211.
Rules: keep namespaces/IDs unique for catalog; do not touch Audio.Native unless asked; output only requested files/diffs.

