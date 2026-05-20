# A1 Flutter Unity Android Embed Spike

Date: 2026-05-20

## Scope

- Flutter app: `F:\flutter\flutter_unity_embed_a1`
- Unity mini project: `F:\flutter\flutter_unity_embed_a1\unity\A1MiniUnity`
- Target device: Pixel 2 `FA7971A05664`, Android Q API 28
- Android only. No changes made to `portola-p0` or `unity/m3-gm-panel-cube-vis`.

## Result

PASS for A1 Android device spike.

- Flutter app builds, installs, and opens on Pixel 2.
- Unity view is embedded in the Flutter page and is not black.
- Minimal Unity scene renders `Main Camera`, `Directional Light`, cube, and 3D text.
- Flutter -> Unity commands verified:
  - `ping`
  - `changeColor`
  - `rotate`
- Unity -> Flutter events verified:
  - `ready`
  - `pong`
  - `color:<index>`
  - `rotate:on`
- Cube tap / `clicked` was implemented in Unity, but an adb tap against the embedded view did not trigger it during this pass. Stopped here per A1 boundary because `ready` and `pong` validate Unity -> Flutter messaging.

Windows desktop quick check:

- `flutter build windows`: builds successfully.
- `flutter run -d windows --no-resident`: launches the Flutter desktop shell.
- Unity embed is not supported on Windows by `flutter_embed_unity` 2.0.0; the app shows `Unsupported operation: Unsupported platform: TargetPlatform.windows`.
- Evidence screenshot: `logs/windows_desktop_after_run.png`.

## Versions

- Flutter: 3.44.0 stable, Dart 3.12.0
- Unity Editor: 2022.3.62f3
- `flutter_embed_unity`: 2.0.0
- `flutter_embed_unity_2022_3_android`: 2.0.0
- Device: Pixel 2 `FA7971A05664`, Android Q API 28

Note: `flutter_embed_unity` 2.0.0 pulls the Unity 6000 Android implementation by default, so this spike explicitly adds `flutter_embed_unity_2022_3_android`.

## Upstream Risk Review

- Report: [`flutter_embed_unity` upstream risk report](docs/flutter_embed_unity_upstream_risk_report.md)
- Final rating: **Yellow**. Android A1 passed, but iOS/F1 and fork/vendor gates are required before any M6 host-shell decision.
- F1 iOS verification should follow `docs/F1_IOS_RUNBOOK.md`.

## How Embedding Works

- Unity exports an Android Library into `android/unityLibrary`.
- Flutter Android includes that Gradle module with `include(":unityLibrary")`.
- `android/app` depends on `project(":unityLibrary")`.
- `MainActivity` extends `FakeUnityPlayerActivity` from the plugin so Unity lifecycle hooks can attach to the Flutter activity.
- Flutter renders `EmbedUnity`, which creates the Android Unity platform view.
- Flutter sends messages with `sendToUnity("A1Bridge", "ReceiveFromFlutter", command)`.
- Unity sends messages back with `SendToFlutter.Send(message)`.

## Key Files

- Flutter UI: `lib/main.dart`
- Flutter activity: `android/app/src/main/kotlin/com/example/flutter_unity_embed_a1/MainActivity.kt`
- Android settings: `android/settings.gradle.kts`
- Android app Gradle: `android/app/build.gradle.kts`
- Unity Android library: `android/unityLibrary`
- Unity scene: `unity/A1MiniUnity/Assets/A1/Scenes/A1MinimalScene.unity`
- Unity bridge: `unity/A1MiniUnity/Assets/A1/Scripts/A1Bridge.cs`
- Directory structure snapshot: `logs/directory_structure.txt`

## Evidence

- Unity export log: `logs/unity_export_android.log`
  - Contains `Build Finished, Result: Success.`
  - Contains `Transforming Unity export for Flutter integration complete`
- Flutter run log: `logs/flutter_run_pixel2.log`
  - Contains `Built build\app\outputs\flutter-apk\app-debug.apk`
  - Contains `Installing build\app\outputs\flutter-apk\app-debug.apk`
  - Contains `FlutterEmbed: onPlatformViewCreated(0)`
- Filtered adb log: `logs/adb_logcat_filtered.txt`
  - Contains `A1Bridge received: ping`
  - Contains `A1Bridge received: changeColor`
  - Contains `A1Bridge received: rotate`
  - Contains Unity runtime info for 2022.3.62f3 / arm64-v8a / il2cpp
- Key log excerpt: `logs/key_log_excerpt.txt`

## Screenshots

- `logs/a1_pixel2_app.png`
  - App open, Unity view visible, cube visible, `lastEvent: ready`.
- `logs/a1_pixel2_after_actions.png`
  - `changeColor` and `rotate` applied; cube is red and `lastEvent: rotate:on`.
- `logs/a1_pixel2_pong.png`
  - `Send Ping` applied; `lastCommand: ping`, `lastEvent: pong`.
- `logs/windows_desktop_after_run.png`
  - Windows Flutter shell starts, but `EmbedUnity` shows unsupported-platform red screen.

## Verification Commands

```powershell
F:\flutter\flutter\bin\flutter.bat analyze
F:\flutter\flutter\bin\flutter.bat test
F:\flutter\flutter\bin\flutter.bat run -d FA7971A05664 --no-resident
```

Observed:

- `flutter analyze`: passed
- `flutter test`: passed
- `flutter run -d FA7971A05664 --no-resident`: built, installed, and launched
- `flutter doctor` with `F:\flutter\flutter\bin` on PATH: no issues found
- `flutter build windows`: passed
- `flutter run -d windows --no-resident`: launched, but `EmbedUnity` is unsupported on Windows

## Pitfalls

- Unity Hub Android Build Support, SDK/NDK, OpenJDK, and command-line tools had to be installed for Unity 2022.3.62f3. Restarting Unity cleared the command-line tools warning.
- The copied Unity example project had URP renderer assets referencing missing RendererFeatures. Cleared stale feature references in the A1 copied project.
- `flutter_embed_unity` default Android implementation targets Unity 6000; A1 needed explicit `flutter_embed_unity_2022_3_android`.
- Kotlin incremental compilation failed on Windows because plugin source was in `C:` Pub cache and project build output was in `F:`. Fixed with `kotlin.incremental=false`.
- Unity 2022.3 exported Gradle script needed AGP/Gradle 9 compatibility fixes:
  - Converted `BuildIl2Cpp(...)` helper into a closure.
  - Replaced removed `Project.exec {}` with `providers.exec {}`.
- AGP 9 rejected `-ignorewarnings` in `consumerProguardFiles`; removed that line from `android/unityLibrary/proguard-unity.txt`.
- Flutter warns that the plugin declares NDK `28.2.13676358` while the app uses NDK `23.1.7779620`; build still succeeded with 23.1, which matches Unity 2022.3 better.
- The device was locked after install; adb wake/unlock was needed before taking app screenshots.
- `flutter doctor` in a bare Codex shell reports PATH warnings unless `F:\flutter\flutter\bin` is on PATH. With that path present, doctor is fully green.
- Windows is not an implementation target for `flutter_embed_unity` 2.0.0. Its package metadata declares only Android/iOS, and `EmbedUnity.build()` throws for `TargetPlatform.windows`.
