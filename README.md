# Flutter Unity Embedding

Android spike for embedding a Unity 2022.3 scene inside a Flutter app with [`flutter_embed_unity`](https://pub.dev/packages/flutter_embed_unity).

This repository contains:

- Flutter app source.
- A minimal Unity 2022.3 project at `unity/A1MiniUnity`.
- Exported Android Unity Library at `android/unityLibrary`.
- Pixel 2 screenshots, logs, and spike notes under `logs/` and `A1_SPIKE_NOTES.md`.

## Verified Result

Tested on Pixel 2 `FA7971A05664`, Android Q API 28:

- Flutter app opens on device.
- Unity view renders inside the Flutter page.
- Cube and 3D text are visible.
- Flutter sends `ping`, `changeColor`, and `rotate` to Unity.
- Unity sends `ready`, `pong`, `color:<index>`, and `rotate:on/off` back to Flutter.

Windows desktop was checked only as a sanity pass. The Flutter desktop shell builds and launches, but `flutter_embed_unity` 2.0.0 only implements Android/iOS, so Windows shows `Unsupported platform: TargetPlatform.windows`.

## Risk Review

- [`flutter_embed_unity` upstream risk report](docs/flutter_embed_unity_upstream_risk_report.md): Yellow — Android A1 passed, but iOS/F1 and fork/vendor gates are required before any M6 host-shell decision.
- [F1 iOS Unity embed runbook](docs/F1_IOS_RUNBOOK.md)

## Main Files

- Flutter UI: `lib/main.dart`
- Android activity: `android/app/src/main/kotlin/com/example/flutter_unity_embed_a1/MainActivity.kt`
- Android Unity library: `android/unityLibrary`
- Unity scene: `unity/A1MiniUnity/Assets/A1/Scenes/A1MinimalScene.unity`
- Unity bridge script: `unity/A1MiniUnity/Assets/A1/Scripts/A1Bridge.cs`
- Smoke report: `SMOKE_REPORT.md`
- Full notes: `A1_SPIKE_NOTES.md`

## Requirements

- Flutter 3.44.0 or compatible.
- Unity 2022.3 LTS with Android Build Support.
- Android SDK/NDK available to Flutter.
- Git LFS for large Unity/Android native artifacts.

## Run Android

```powershell
F:\flutter\flutter\bin\flutter.bat clean
F:\flutter\flutter\bin\flutter.bat pub get
F:\flutter\flutter\bin\flutter.bat run -d FA7971A05664
```

Use your own Android device id in place of `FA7971A05664`.

## Re-export Unity Android Library

The repository includes the exported `android/unityLibrary`. To regenerate it from Unity:

```powershell
& "C:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe" `
  -projectPath F:\flutter\flutter_unity_embed_a1\unity\A1MiniUnity `
  -batchmode `
  -nographics `
  -buildTarget Android `
  -executeMethod ProjectExporterBatchmode.ExportProject `
  -exportPath F:\flutter\flutter_unity_embed_a1\android\unityLibrary `
  -quit `
  -logFile F:\flutter\flutter_unity_embed_a1\logs\unity_export_android.log
```

## Evidence

- Android ready screenshot: `logs/a1_pixel2_app.png`
- Android action screenshot: `logs/a1_pixel2_after_actions.png`
- Android pong screenshot: `logs/a1_pixel2_pong.png`
- Key log excerpt: `logs/key_log_excerpt.txt`
- Directory snapshot: `logs/directory_structure.txt`
