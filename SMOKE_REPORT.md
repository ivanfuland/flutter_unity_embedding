# A1 Smoke Report

Date: 2026-05-20

## Scope

- Repo workspace: `F:\flutter\flutter_unity_embed_a1`
- Device: Pixel 2 `FA7971A05664`
- Android version: Android Q, API 28
- Unity: 2022.3.62f3
- Flutter: 3.44.0 stable
- Plugin: `flutter_embed_unity` 2.0.0 with `flutter_embed_unity_2022_3_android` 2.0.0

## Result

PASS.

- Flutter app built, installed, and launched on Pixel 2.
- Embedded Unity view was visible and not black.
- Unity scene rendered 3D text and cube.
- Flutter -> Unity commands worked: `ping`, `changeColor`, `rotate`.
- Unity -> Flutter events worked: `ready`, `pong`, `color:<index>`, `rotate:on`.

## Evidence

- Ready screenshot: `logs/a1_pixel2_app.png`
- Action screenshot: `logs/a1_pixel2_after_actions.png`
- Pong screenshot: `logs/a1_pixel2_pong.png`
- Key logs: `logs/key_log_excerpt.txt`
- Full Android run log: `logs/flutter_run_pixel2.log`
- Unity export log: `logs/unity_export_android.log`

## Notes

- Windows desktop was only checked as a sanity pass. `flutter_embed_unity` 2.0.0 does not implement Windows embed, so no Windows embed work was pursued.
- iOS was not pursued.
- No changes were made to `portola-p0` or `unity/m3-gm-panel-cube-vis`.
