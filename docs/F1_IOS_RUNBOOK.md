# F1 iOS Flutter + Unity Embed Runbook

目标：在 Mac 上用 `flutter_unity_embedding` A1 sidecar 仓库最短路径验证 Flutter + Unity embed iOS 真机。  
边界：这是 sidecar 验证，不改 `BridgeContract`、不改 Portola、不改 M4。不要把 Android A1 成功直接外推到 iOS/F1。

参考：

- A1 Android spike：`A1_SPIKE_NOTES.md`
- Upstream risk review：`docs/flutter_embed_unity_upstream_risk_report.md`
- 当前评级：**Yellow**。Android A1 passed，但 iOS/F1 与 fork/vendor gates 是 M6 host-shell 决策前置条件。

## 0. Repo 状态

在 Mac 上先确认进入 sidecar 仓库：

```bash
cd /path/to/flutter_unity_embedding
git status --short --branch
```

Mac 开始 F1 前先创建 sidecar 分支，不直接在 `main` 上做 Unity iOS export 或 Xcode 工程接入：

```bash
git fetch origin
git switch main
git pull --ff-only
git switch -c f1-ios-spike
git status --short --branch
```

期望：

- 当前仓库是 `flutter_unity_embedding` / A1 sidecar。
- 当前分支是 `f1-ios-spike`，不是 `main`。
- 不在 Portola、BridgeContract、M4 仓库内操作。
- 本次 F1 可以产生 iOS sidecar 本地改动，但不要提交到 Portola/M4。

当前 A1 已有：

- Flutter UI：`lib/main.dart`
- Unity mini project：`unity/A1MiniUnity`
- Android Unity export：`android/unityLibrary`
- iOS Flutter shell：`ios/Runner.xcworkspace`

当前 A1 缺少：

- iOS Unity export：`ios/unityLibrary`
- 当前 Windows 检查未发现 `ios/Podfile`，Mac 上需要先确认/生成 Flutter iOS CocoaPods 配置。

## 1. Mac 从零安装 Flutter / iOS 环境

Mac 上如果完全没有 Flutter 环境，按本节从头做。参考官方文档：

- Flutter macOS install：`https://docs.flutter.dev/get-started/install/macos`
- Flutter iOS setup：`https://docs.flutter.dev/platform-integration/ios/setup`
- CocoaPods guides：`https://guides.cocoapods.org/using/getting-started.html`

### 1.1 安装基础工具

确认 macOS 版本、Git、shell：

```bash
sw_vers
git --version
echo $SHELL
```

如果没有 Git，先安装 Xcode Command Line Tools 或完整 Xcode：

```bash
xcode-select --install
```

如果使用 Homebrew，确认：

```bash
brew --version
```

没有 Homebrew 也可以继续，Flutter 不强依赖 Homebrew。

### 1.2 安装 Xcode

从 App Store 安装完整 Xcode。安装后执行：

```bash
sudo sh -c 'xcode-select -s /Applications/Xcode.app/Contents/Developer && xcodebuild -runFirstLaunch'
sudo xcodebuild -license
xcodebuild -version
xcode-select -p
```

要求：

- `xcode-select -p` 输出 `/Applications/Xcode.app/Contents/Developer`。
- `xcodebuild -version` 能看到 Xcode 版本。
- Xcode license 已接受。

如果 Xcode 未安装 iOS platform，可执行：

```bash
xcodebuild -downloadPlatform iOS
```

### 1.3 安装 Flutter SDK

建议把 Flutter SDK 放到固定路径，例如 `~/dev/flutter`：

```bash
mkdir -p ~/dev
git clone https://github.com/flutter/flutter.git -b stable ~/dev/flutter
```

把 Flutter 加到 PATH。默认 zsh：

```bash
echo 'export PATH="$HOME/dev/flutter/bin:$PATH"' >> ~/.zshrc
source ~/.zshrc
```

验证：

```bash
which flutter
flutter --version
flutter doctor -v
```

要求：

- `which flutter` 指向 `~/dev/flutter/bin/flutter`。
- `flutter doctor -v` 能运行。
- Android 可有 warning；F1 只要求 iOS/Xcode/CocoaPods/iPhone 相关项没有 blocking error。

如需确保 stable 最新：

```bash
flutter channel stable
flutter upgrade
flutter doctor -v
```

### 1.4 安装 CocoaPods

优先用 Homebrew：

```bash
brew install cocoapods
pod --version
```

如果不用 Homebrew，可用 RubyGems：

```bash
sudo gem install cocoapods
pod --version
```

更新 specs：

```bash
pod repo update
```

Apple Silicon 上如果 pod 安装 native gem 失败，先确认当前架构：

```bash
uname -m
```

再按错误选择：

```bash
arch -arm64 pod install --repo-update
```

必要时再尝试 Rosetta：

```bash
softwareupdate --install-rosetta --agree-to-license
arch -x86_64 pod install --repo-update
```

说明：Flutter 新版本的 iOS build 通常不再需要 Rosetta；只有 CocoaPods、老 Ruby gem 或 Unity 相关工具报架构问题时再装。

### 1.5 安装 Unity / iOS Build Support

F1 需要从 A1 Unity project 导出 iOS，所以 Mac 上也需要 Unity：

- Unity Hub
- Unity Editor 2022.3.62f3 或同一 2022.3 LTS 兼容版本
- iOS Build Support module

打开 Unity Hub 后确认：

- `unity/A1MiniUnity` 能打开。
- `File -> Build Settings` 中能切换到 iOS。
- Player Settings 中能使用 IL2CPP。

## 2. 前置环境检查

### Flutter

```bash
flutter --version
flutter doctor -v
flutter devices
```

要求：

- Flutter 能识别 iOS toolchain。
- `flutter doctor -v` 中 Xcode、CocoaPods、connected device 不能有 blocking error。
- `flutter devices` 能看到 iPhone 真机。

### Xcode / xcode-select

```bash
xcodebuild -version
xcode-select -p
sudo xcode-select -s /Applications/Xcode.app/Contents/Developer
xcodebuild -runFirstLaunch
```

要求：

- 使用完整 Xcode，不是 Command Line Tools 路径。
- Xcode 已同意 license，首次组件已安装。
- Xcode 里 Apple Developer Team 可用于 signing。

### CocoaPods

```bash
pod --version
pod repo update
```

如果使用 Apple Silicon 且遇到 pod 依赖安装问题，可尝试：

```bash
arch -arm64 pod install --repo-update
```

必要时再尝试 Rosetta 路径：

```bash
arch -x86_64 pod install --repo-update
```

### iPhone 信任 / Developer Mode

在 iPhone 上确认：

- USB 连接后点 Trust This Computer。
- Settings -> Privacy & Security -> Developer Mode 已开启。
- iPhone 解锁状态下运行：

```bash
flutter devices
xcrun devicectl list devices
```

如果 Xcode/Flutter 看不到设备，先在 Xcode `Window -> Devices and Simulators` 中确认设备可用。

## 3. A1 Dart / Flutter 侧可复用内容

`lib/main.dart` 可直接复用。它已经覆盖 F1 最小验证所需的 Flutter UI 和消息入口：

- `EmbedUnity(onMessageFromUnity: ...)`
- `sendToUnity("A1Bridge", "ReceiveFromFlutter", command)`
- `resumeUnity()`
- UI 上显示 `lastCommand` 和 `lastEvent`
- 按钮覆盖：
  - `Load/Resume`
  - `Send Ping`
  - `Change Color`
  - `Rotate`

F1 不需要改 Dart API 才能验证 iOS 真机路径。验收时重点看 UI 中：

- `lastEvent: ready`
- `lastEvent: pong`
- `lastEvent: color:<index>`
- `lastEvent: rotate:on` / `rotate:off`

注意：`sendToUnity(...)` 在 upstream Dart API 中返回 `void`，不提供 ack。F1 只验证 smoke path，不把它当生产消息协议。

## 4. Unity 侧可复用与必须重新导出内容

### 可复用

A1 Unity project 可复用：

- `unity/A1MiniUnity/Assets/A1/Scripts/A1Bridge.cs`
- `unity/A1MiniUnity/Assets/FlutterEmbed/SendToFlutter/SendToFlutter.cs`
- A1 minimal scene / cube / text / color / rotate 逻辑

`A1Bridge` 已实现：

- `Start()` 发送 `ready`
- `ReceiveFromFlutter("ping")` 发送 `pong`
- `ReceiveFromFlutter("changeColor")` 改色并发送 `color:<index>`
- `ReceiveFromFlutter("rotate")` 切换旋转并发送 `rotate:on/off`

`SendToFlutter.cs` 已包含 iOS 分支：

- `UNITY_IOS` 下通过 `[DllImport("__Internal")]` 调 `FlutterEmbedUnityIos_sendToFlutter(data)`

### 不可复用

`android/unityLibrary` 不可用于 iOS。它只证明 Android Gradle + UnityPlayer path。

### 必须重新导出

必须从 Unity 重新导出 iOS project / UnityFramework：

- 导出目标目录：`ios/unityLibrary`
- Unity build target：iOS
- 输出中应包含 `Unity-iPhone.xcodeproj`
- 输出中应包含 `UnityFramework.framework` / UnityFramework target
- exporter 应处理：
  - `Data` target membership
  - linker flag：`-Wl,-U,_FlutterEmbedUnityIos_sendToFlutter`

Unity GUI 路径：

1. 用 Unity 2022.3.62f3 或兼容 2022.3 LTS 打开 `unity/A1MiniUnity`。
2. `File -> Build Settings`，切到 iOS。
3. Player Settings 确认：
   - Scripting Backend：IL2CPP
   - Target SDK：Device SDK
   - iOS minimum version 至少满足 Unity 2022.3 要求；建议与 Podfile 统一到 iOS 13.0。
4. 创建目录：`ios/unityLibrary`。
5. 菜单：`Flutter Embed -> Export project to Flutter app`。
6. 选择 `ios/unityLibrary`。
7. 等 Unity export 完成，检查 Unity Console 没有 error。

命令行路径：

```bash
"/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity" \
  -projectPath "$PWD/unity/A1MiniUnity" \
  -batchmode \
  -nographics \
  -buildTarget iOS \
  -executeMethod ProjectExporterBatchmode.ExportProject \
  -exportPath "$PWD/ios/unityLibrary" \
  -quit \
  -logFile "$PWD/logs/unity_export_ios.log"
```

如果 Unity 版本不同，替换 Unity.app 路径；不要改 Portola/M4 Unity 项目。

## 5. flutter_embed_unity iOS 接入步骤

### 5.1 pubspec dependency 注意项

当前 A1 `pubspec.yaml` 已有：

```yaml
flutter_embed_unity: ^2.0.0
flutter_embed_unity_2022_3_android: ^2.0.0
```

iOS 不需要额外添加 `flutter_embed_unity_2022_3_ios`，因为 `flutter_embed_unity` 2.0.0 默认依赖 iOS implementation。

保留 `flutter_embed_unity_2022_3_android` 是为了 Android Unity 2022.3；它不应影响 iOS 选择。

在 Mac 上运行：

```bash
flutter pub get
```

如果 `ios/Podfile` 缺失，先用当前 Flutter 版本补齐 iOS scaffolding，再人工复核 diff：

```bash
git status --short
flutter create --platforms=ios .
git diff -- ios
git status --short
```

只接受 sidecar iOS scaffolding 补齐。如果 diff 触及 `lib/`、`android/`、`unity/`、Portola、BridgeContract 或 M4 相关内容，停止并回退这一步；不要把这些改动移植到 Portola/M4。

### 5.2 Podfile / pod install

确认 `ios/Podfile` 中 iOS platform 至少满足 Unity 2022.3。建议：

```ruby
platform :ios, '13.0'
```

然后：

```bash
cd ios
pod install --repo-update
cd ..
```

之后必须打开 workspace，不要打开 project：

```bash
open ios/Runner.xcworkspace
```

### 5.3 将 Unity-iPhone project 加入 workspace

在 Xcode 中：

1. 打开 `ios/Runner.xcworkspace`。
2. Project navigator 中不要选中具体 target。
3. `File -> Add Files to "Runner"...`
4. 选择：

```text
ios/unityLibrary/Unity-iPhone.xcodeproj
```

期望 workspace 同级看到：

- `Runner`
- `Pods`
- `Unity-iPhone`

### 5.4 Embed UnityFramework.framework

在 Xcode 中：

1. 选择 `Runner` project。
2. 选择 `Targets -> Runner`。
3. 打开 `General`。
4. 找到 `Frameworks, Libraries, and Embedded Content`。
5. 点击 `+`。
6. 选择 `Workspace -> Unity-iPhone -> UnityFramework.framework`。
7. Embed 选项保持 `Embed & Sign`。

这是 `flutter_embed_unity` 2.0.0 的必要步骤。

### 5.5 Data target membership

正常情况下，A1 Unity project 内的 Flutter Embed exporter 会自动处理 `Data` target membership。

如果运行时出现：

```text
ERROR: could not open UnityFramework.framework/Data/Managed/Metadata/global-metadata.dat
IL2CPP initialization failed
```

在 Xcode 中检查：

1. 展开 `Unity-iPhone` project。
2. 找到 `Data`。
3. Inspector -> Target Membership。
4. 确认 `UnityFramework` 被勾选。
5. 如果 `Unity-iPhone` main target 被勾选而 `UnityFramework` 没勾，说明 exporter 没处理成功。

### 5.6 Linker flag / `_FlutterEmbedUnityIos_sendToFlutter`

正常情况下，Unity exporter 会给 Unity-iPhone project 加：

```text
-Wl,-U,_FlutterEmbedUnityIos_sendToFlutter
```

如果 build/link 报：

```text
Undefined symbol: _FlutterEmbedUnityIos_sendToFlutter
symbol not found in flat namespace '_FlutterEmbedUnityIos_sendToFlutter'
```

检查 Xcode：

1. 选择 `Unity-iPhone` project。
2. Build Settings。
3. 搜索 `Other Linker Flags`。
4. 确认存在 `-Wl,-U,_FlutterEmbedUnityIos_sendToFlutter`。
5. 确认 `Runner` 已 embed `UnityFramework.framework`。

### 5.7 Build phase 顺序 / build cycle

如果 Xcode 报：

```text
Cycle inside Runner; building could produce unreliable results
```

处理：

1. 选择 `Runner -> Targets -> Runner`。
2. 打开 `Build Phases`。
3. 将 `Thin Binary` phase 拖到 `Embed Frameworks` 之后，尽量放到底部。
4. 如果仍失败，检查自定义 Run Script 是否读取 `$TARGET_BUILD_DIR`、`$FULL_PRODUCT_NAME`、`$CODESIGNING_FOLDER_PATH` 等最终产物路径；这些 script 也应放到 embed 之后。

### 5.8 常见 `Pods_UnityFramework` 问题

如果出现：

```text
Framework 'Pods_UnityFramework' not found
```

优先检查：

- 是否对 `ios/unityLibrary` 下 Unity-iPhone project 运行过 Unity 需要的 pod install。
- 是否把 Unity-iPhone project 正确加入了 `Runner.xcworkspace`。
- 是否打开的是 `Runner.xcworkspace` 而不是 `Runner.xcodeproj`。
- 是否需要在 `ios/unityLibrary` 或 Unity export 内部执行 `pod install`，尤其 Unity project 引入 Firebase/其他 iOS pods 时。

可尝试：

```bash
cd ios
pod install --repo-update
cd ..
```

如果 Unity export 内存在自己的 Podfile：

```bash
cd ios/unityLibrary
pod install --repo-update
cd ../..
```

### 5.9 Signing / bundle id

在 Xcode 中：

- `Runner -> Signing & Capabilities`
- Team 选择可用于真机的 Apple Developer Team。
- Bundle Identifier 如果与已有 app 冲突，改成 sidecar 专用 id，例如：

```text
com.ivanfuland.flutterUnityEmbedA1.f1
```

这只属于 sidecar 验证，不同步到 Portola/M4。

## 6. 真机运行步骤

第一次必须优先用 Xcode 打开 `Runner.xcworkspace` 跑通真机 build/run。不要先用 `flutter run` 作为首个验证入口，因为 UnityFramework embed、signing、workspace 项目关系在 Xcode 中更直观：

1. `open ios/Runner.xcworkspace`
2. 选择 Runner scheme。
3. 选择 iPhone 真机。
4. Product -> Clean Build Folder。
5. Product -> Run。

只有 Xcode `Runner.xcworkspace` 真机跑通后，再用 Flutter CLI 验证：

```bash
flutter devices
flutter run -d <iphone-device-id>
```

如果 CLI 失败但 Xcode 成功，优先记录差异，不要马上改业务代码。

## 7. F1 验收标准

F1 pass 必须同时满足：

- iPhone 真机能启动 Flutter App。
- Flutter 页面可见，未卡在 signing/install/launch。
- Unity view 可见，不是黑屏/白屏。
- Unity 场景可见：cube / 3D text 或等效 A1 minimal scene。
- Flutter UI 显示 Unity 首次回调：
  - `lastEvent: ready`
- 点击 `Send Ping` 后：
  - `lastCommand: ping`
  - `lastEvent: pong`
- 点击 `Change Color` 后：
  - cube 颜色变化
  - `lastEvent: color:<index>`
- 点击 `Rotate` 后：
  - cube 开始/停止旋转
  - `lastEvent: rotate:on` 或 `rotate:off`
- Home 切后台再回前台，App 不崩，Unity view 能恢复或至少可重新 resume。
- 锁屏/解锁后不出现立即 crash。

建议保存证据：

- `logs/f1_ios_xcode_build.log`
- `logs/f1_ios_flutter_run.log`
- `logs/f1_ios_ready.png`
- `logs/f1_ios_pong.png`
- `logs/f1_ios_after_actions.png`

## 8. F1 失败判定

以下任一项应判为 F1 fail，并停止向 M6 host-shell 外推：

- `UnityFramework.framework` 链接失败或 dyld runtime load 失败。
- `_FlutterEmbedUnityIos_sendToFlutter` undefined / symbol not found。
- `Pods_UnityFramework` not found，且无法通过 pod/workspace 修复。
- App 启动后 Unity view 黑屏/白屏。
- Unity view 可见但 `ready` 永远不到 Flutter。
- `Send Ping` 到 Unity 后没有 `pong`，且 Unity log 无 `A1Bridge received: ping`。
- Unity -> Flutter callback 触发 crash，尤其对应 upstream risk report 中的 iOS callback crash 风险。
- background/foreground 后 crash、Unity view 无法恢复、或再次点击 command 导致 crash。
- 只能 simulator 通过，真机不通过。

## 9. 不要做的事

- 不改 `BridgeContract`。
- 不改 Portola。
- 不改 M4。
- 不把 Android `android/unityLibrary` 复制/改名给 iOS 使用。
- 不把 F1 sidecar Xcode signing/bundle id 改动传播到生产仓库。
- 不把 `flutter_embed_unity` 视为生产 Green 依赖；当前 upstream risk review 仍是 Yellow。

## 10. Mac 上最短路径 checklist

1. 安装 Xcode，执行 `xcode-select` / `xcodebuild -runFirstLaunch` / license。
2. 安装 Flutter SDK 到 `~/dev/flutter`，写入 `~/.zshrc` PATH。
3. 安装 CocoaPods，确认 `pod --version`。
4. 安装 Unity 2022.3 LTS + iOS Build Support。
5. `flutter doctor -v`、`xcodebuild -version`、`pod --version`、`flutter devices` 全部过。
6. `flutter pub get`，确认/补齐 `ios/Podfile`。
7. Unity 打开 `unity/A1MiniUnity`，切 iOS，export 到 `ios/unityLibrary`。
8. `cd ios && pod install --repo-update`。
9. 打开 `ios/Runner.xcworkspace`。
10. Add Files：加入 `ios/unityLibrary/Unity-iPhone.xcodeproj`。
11. Runner embed `UnityFramework.framework`，Embed & Sign。
12. Thin Binary 放到 Embed Frameworks 后面。
13. Runner signing 选择真机可用 Team。
14. Xcode 真机 Run，验证 `ready` / `ping-pong` / `color` / `rotate` / background-foreground。

## 11. 产物边界

F1 期间产生的 `ios/unityLibrary`、`ios/Podfile`、`ios/Podfile.lock`、`ios/Runner.xcodeproj`、`ios/Runner.xcworkspace`、signing 设置和其他 Xcode 工程改动，先全部视为 **F1 本地验证产物**。

F1 PASS 后再单独决定哪些内容应该 commit 到 `flutter_unity_embedding` sidecar repo。不要在 F1 过程中默认把 Unity iOS export 或 Xcode 工程接入提交进主线。

这些产物绝不带入 `portola-p0`、BridgeContract 或 M4；M6 host-shell 决策前必须重新评估 vendor/fork、iOS lifecycle 和消息协议 gates。
