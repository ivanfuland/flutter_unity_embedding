# flutter_embed_unity 上游风险研究报告

检查日期：2026-05-20。  
A1 仓库：`F:\flutter\flutter_unity_embed_a1`。  
上游源码：`F:\flutter\flutter_embed_unity`。

## Executive Verdict

最终评级：**Yellow**。

`flutter_embed_unity` 不建议作为黑盒 pub.dev 依赖直接进入生产，但可以继续作为 Portola Flutter Host Shell 的受控 spike 依赖。前提是：生产前 fork/vendor、固定版本/SHA、补齐 iOS、生命周期和消息协议验证。

低 star 不是结论依据。关键判断依据是：

- 代码体量小、结构清楚：Dart/API 胶水约 217 行，Unity 2022.3 Android 实现约 701 行，Unity 6000 Android 实现约 714 行，iOS Swift 约 389 行，Unity exporter/message helper C# 约 678 行。
- 插件做的是高脆弱度平台胶水：把 Unity as a Library 嵌入 Flutter PlatformView，需要处理 UnityPlayer、Activity、UIViewController、UnityFramework、Gradle、Xcode、触控和生命周期 workaround。
- A1 已证明 Android + Unity 2022.3 的窄路径可跑通。
- A1 完全没有覆盖 iOS；而 iOS 是最大风险面，包括 UnityFramework 链接、SPM/CocoaPods、archive/release、UIScene lifecycle、Unity -> Flutter 回调线程。
- 消息通道是 fire-and-forget，没有 ack、队列、重试、类型协议、ready gate 或生命周期保护。

工程定位：这不是可放心托管给社区维护的 SDK，而是**可以接管的 vendor 平台胶水**。

## Package / Repository Facts

### pub.dev 包信息

来源：`https://pub.dev/packages/flutter_embed_unity`、`https://pub.dev/api/packages/flutter_embed_unity`、`https://pub.dev/api/packages/flutter_embed_unity/score`。

- 包名：`flutter_embed_unity`
- 最新版本：`2.0.0`
- 发布时间：`2026-04-13T15:10:57.802951Z`
- Publisher：pub.dev score tag 显示为 `learntoflutter.com`
- Likes：`44`
- Downloads：pub.dev score API 显示 30 天下载量 `566`
- Pub points：`160 / 160`
- 支持平台：Android、iOS
- SDK constraints：Dart `>=3.9.0 <4.0.0`，Flutter `>=3.35.0`
- 包类型：federated Flutter plugin
- License tag：MIT
- 主包依赖：
  - `flutter_embed_unity_platform_interface: ^2.0.0`
  - `flutter_embed_unity_6000_0_android: ^2.0.0`
  - `flutter_embed_unity_2022_3_ios: ^2.0.0`

重要版本点：`flutter_embed_unity` 2.0.0 默认 Android implementation 是 `flutter_embed_unity_6000_0_android`。如果项目使用 Unity 2022.3，必须像 A1 一样显式加入 `flutter_embed_unity_2022_3_android` 覆盖默认 Android 实现。

### GitHub 仓库信息

来源：`https://github.com/learntoflutter/flutter_embed_unity` 和 GitHub REST API。

- 仓库：`learntoflutter/flutter_embed_unity`
- Owner：`learntoflutter`
- Stars：`55`
- Forks：`14`
- 默认分支：`main`
- 最新 commit：`32d6b2d28c15616a274853631942dcff4dcffed2`
- 最新 commit 时间：`2026-04-13T14:40:21Z`
- 最新 commit message：`Updated versions to 2.0.0 stable. Consolidated change logs for 2.0.0 prereleases into 2.0.0 stable`
- 最新 release/tag：`v2.0.0`
- Release 发布时间：`2026-04-13T15:15:39Z`
- Open issues：`9`
- Total issues：`57`
- Open PRs：`0`
- Total PRs：`15`
- 近期 open issues 包括：
  - `#77 [iOS] Framework 'Pods_UnityFramework' not found`
  - `#71 [IOS] Explore UIScene Lifecycle requirements in iOS 27.`
  - `#76 [Android] Hard crash when detaching EmbedUnity from the tree`
  - `#65 [iOS] Runtime Crash when Unity Sends Message to Flutter`
  - `#59 [Android] unity white screen issue`
- 贡献者集中度：
  - `jamesncl`：175 contributions
  - `timbotimbo`：26 contributions
  - `learntoflutter`：3 contributions
- CI：`.github` 下未发现 workflow，只看到 issue template。
- GitHub API license 字段为 null，但主包 `LICENSE` 文件是 MIT，copyright 2023 James Allen。

### 是否官方

明确结论：**不是 Flutter 官方插件，也不是 Unity 官方插件**。

依据：

- GitHub owner 是 `learntoflutter`，不是 `flutter`、`dart-lang`、`Unity-Technologies` 或其他官方组织。
- pub.dev publisher 是 `learntoflutter.com`。
- 原生包 namespace 是 `com.learntoflutter`。
- LICENSE copyright 是 James Allen。

## Source Architecture

上游仓库是 federated plugin 结构：

- `flutter_embed_unity`：面向 app 的 Dart package 和 widget。
- `flutter_embed_unity_platform_interface`：平台接口和默认 method-channel 实现。
- `flutter_embed_unity_2022_3_android`：Unity 2022.3 LTS Android implementation。
- `flutter_embed_unity_6000_0_android`：Unity 6000.0/6000.3 LTS Android implementation。
- `flutter_embed_unity_2022_3_ios`：iOS implementation，README/注释说明兼容 Unity 2022.3 和 Unity 6。
- `example_unity_2022_3_project`、`example_unity_6000_0_project`：Unity 示例项目，包含 exporter scripts 和 `SendToFlutter.cs`。

### Flutter Dart API 层

核心文件：

- `flutter_embed_unity/lib/flutter_embed_unity.dart`
- `flutter_embed_unity/lib/src/embed_unity.dart`
- `flutter_embed_unity/lib/src/embed_unity_preferences.dart`
- `flutter_embed_unity/lib/src/unity_message_listener.dart`
- `flutter_embed_unity/lib/src/unity_message_listeners.dart`
- `flutter_embed_unity_platform_interface/lib/flutter_embed_unity_platform_interface.dart`
- `flutter_embed_unity_platform_interface/lib/method_channel_flutter_embed_unity.dart`
- `flutter_embed_unity_platform_interface/lib/flutter_embed_constants.dart`

公开 API：

- `EmbedUnity`：`StatefulWidget`，Android 上创建 `AndroidView`，iOS 上创建 `UiKitView`。
- `sendToUnity(String gameObjectName, String methodName, String data)`：顶层 Dart 函数，把字符串发给 active scene 中指定 GameObject 上的 public MonoBehaviour method。
- `pauseUnity()`
- `resumeUnity()`
- `EmbedUnityPreferences.messageFromUnityListeningBehaviour`
- `MessageFromUnityListeningBehaviour.allWidgetsReceiveMessages`
- `MessageFromUnityListeningBehaviour.onlyMostRecentlyCreatedWidgetReceivesMessages`

`EmbedUnity` 在 `initState` 中注册到 Dart 侧 singleton listener list，在 `dispose` 中移除。Native -> Flutter 的消息通过同一个 `MethodChannel` 名称回调：

`com.learntoflutter/flutter_embed_unity`

Dart API 很薄，没有 controller object，没有显式 Unity ready state，没有 typed message model，也没有 lifecycle state machine。

## Android Integration Risk

检查路径：

- `flutter_embed_unity_2022_3_android/android/src/main/...`
- `flutter_embed_unity_6000_0_android/android/src/main/...`

### Android 怎么嵌 Unity

Android 插件：

- 实现 `FlutterPlugin` 和 `ActivityAware`。
- 在 `com.learntoflutter/flutter_embed_unity` 下注册 `PlatformViewFactory`。
- Dart 渲染 `AndroidView` 时创建 `UnityView`。
- 使用进程级 singleton：`UnityPlayerSingleton`。
- 把 Unity view 附到一个中间 Android view 中：
  - Unity 2022.3：`UnityPlayerSingleton` 继承 `com.unity3d.player.UnityPlayer`。
  - Unity 6000：`UnityPlayerSingleton` 继承 `UnityPlayerForActivityOrService`，并通过 `getFrameLayout()` 暴露 Unity 内容。
- 用 `UnityViewStack` 跟踪当前活跃 Flutter platform views，因为 Unity 同一时间只能附到一个 view。
- 提供 `FakeUnityPlayerActivity` / `IFakeUnityPlayerActivity`，让 host `MainActivity` 暴露 Unity 某些 XR/native 路径需要的 public `mUnityPlayer` 字段。

这里没有 Fragment。Android 嵌入方式是：Activity + PlatformView + singleton UnityPlayer。

### Android Gradle / Manifest

插件自己的 manifest 是空的。真正集成发生在 consuming Flutter app：

- Unity export 到 `android/unityLibrary`。
- `settings.gradle(.kts)` 加 `include(":unityLibrary")`。
- app module 加 `implementation(project(":unityLibrary"))`。
- host activity 需要避免会销毁 Activity 的 config changes。
- 如果使用 XR，需要继承 `FakeUnityPlayerActivity` 或实现 `IFakeUnityPlayerActivity`。

上游 Android package build 设置：

- Unity 2022.3 Android package：
  - `compileSdk = 35`
  - `minSdk = 22`
  - AGP `8.7.0`
  - Kotlin Gradle Plugin `1.8.22`
  - Java source/target `11`
  - `compileOnly` Unity classes：`unity_classes_2022.3.LTS.jar`
- Unity 6000 Android package：
  - `compileSdk = 35`
  - `minSdk = 23`
  - AGP `8.7.2`
  - Kotlin Gradle Plugin `2.1.20`
  - Java source/target `17`
  - `compileOnly` Unity classes：`unity_classes_6000.0.LTS.jar`

插件有 consumer ProGuard rules，保留 Unity plugin classes；Android `SendToFlutter.java` 上也使用了 `@Keep`，防止反射入口在 release/minify 中被改名或删除。

### Android 生命周期风险

Android 代码包含多个务实 workaround：

- static singleton UnityPlayer 和 static Activity reference。
- `EmbedUnity` dispose 后 Unity 不卸载，只 pause；后续 widget 再出现时重新 attach。
- 多处用 `pause()` 再 `resume()` 解决 Unity view freeze/visibility 问题。
- config-change detach 被明确警告为高风险。
- full Activity detach 时调用 `destroy()`，用于避免退出后重开 crash；但源码注释也显示 Unity destroy/reinitialize 是脆弱区。
- 触控事件在部分路径会被重写，因为 Flutter 创建的 deviceId `0` 事件无法被 Unity new input system 正确识别。

结论：Android 胶水可读、可接管，但并不稳定简单。生产风险主要来自 Flutter engine/platform views、UnityPlayer 内部行为、Android API level、AGP/KGP/NDK 和 app lifecycle 矩阵。

## iOS Integration Risk

检查路径：

- `flutter_embed_unity_2022_3_ios/ios/flutter_embed_unity_2022_3_ios/Sources/flutter_embed_unity_2022_3_ios/...`

### iOS 怎么嵌 Unity

iOS 插件：

- 注册 `FlutterMethodChannel`，名称同样是 `com.learntoflutter/flutter_embed_unity`。
- 设置 `SendToFlutter.methodChannel`。
- 注册 `FlutterPlatformViewFactory`。
- 创建 `UnityViewController`，包装成 `UnityPlatformView`，再把 controller view 返回给 Flutter。
- 用 `UnityPlayerSingleton` 从 `/Frameworks/UnityFramework.framework` 加载 `UnityFramework`。
- 调用 `UnityFramework.runEmbedded(...)`。
- 设置 Unity data bundle id：`com.unity3d.framework`。
- 把 Unity app controller window level 设为 `-1`，作为 workaround，避免 Unity window 抢掉 Flutter touch。

渲染层级：

`UiKitView` -> `UnityViewFactory` -> `UnityPlatformView` -> `UnityViewController` -> `UnityView` -> `UnityFramework.appController().rootView`

### iOS 生命周期风险

`UnityViewStack` 用 `viewDidDisappear` 当作 dispose 信号，但源码注释明确说这是 workaround。`viewDidDisappear` 可能表示 view 被销毁，也可能只是被另一个 route/modal 遮住。代码通过 `viewDidAppear` 再 push 回 stack 来补偿。

这类实现对 spike 合理，但对生产是 gate：route transition、modal、background/foreground、Flutter engine lifecycle、iOS scene lifecycle 都可能影响它。

### iOS build/link 风险

2.0.0 对 iOS 有 breaking migration：

- app 需要把 Unity export 出来的 `UnityFramework.framework` embed 到 Runner target。
- `Package.swift` 声明 dynamic SPM library，因为 archive/release build 可能遇到 `_FlutterEmbedUnityIos_sendToFlutter` symbol 缺失。
- Unity exporter script 会添加 `-Wl,-U,_FlutterEmbedUnityIos_sendToFlutter`。
- Unity exporter script 会把 Unity `Data` target membership 移到 `UnityFramework`。
- README/changelog 记录了常见失败：`UnityFramework.framework`、`Pods_UnityFramework`、Runner build cycle、undefined symbol。

近期 open iOS issues 正好集中在这些区域。A1 没跑 iOS，所以 iOS 是当前最大未消除风险。

## Messaging / Lifecycle Risk

### Channel 实现

Flutter、Android、iOS 共用 channel name：

`com.learntoflutter/flutter_embed_unity`

Method names：

- `sendToUnity`
- `sendToFlutter`
- `pauseUnity`
- `resumeUnity`

### Flutter -> Unity

Dart `sendToUnity` 调 `_channel.invokeMethod(...)`，但公开函数返回 `void`，没有把 `Future` 暴露给调用方。

Android `SendToUnity`：

- 把 `call.arguments` cast/filter 成 string list。
- 调 `UnityPlayer.UnitySendMessage(gameObject, method, data)`。
- 已处理方法没有调用 `result.success(...)`。
- 没有校验参数数量。
- 没有 Unity readiness 判断。
- 没有 queue、timeout、ack 或 retry。

iOS `SendToUnity`：

- `call.arguments as! [String]`。
- Unity initialized 时调用 `UnityFramework.sendMessageToGO(...)` 并返回 `true`。
- Unity 未 initialized 时打印 dropped message 并返回 `false`。
- Dart 顶层 API 返回 `void`，所以 app 侧拿不到这个 boolean。

### Unity -> Flutter

Unity C# `SendToFlutter.Send(string)`：

- Android：通过 `AndroidJavaClass("com.learntoflutter.flutter_embed_unity_android.messaging.SendToFlutter")` 调 static `sendToFlutter`。
- iOS：通过 `[DllImport("__Internal")]` 调 `FlutterEmbedUnityIos_sendToFlutter`。

Android native `SendToFlutter`：

- static `MethodChannel`。
- 用 Android main looper post 后再 `invokeMethod`。
- channel null 时只 log。
- 没有 queue/ack/retry。

iOS native `SendToFlutter`：

- 顶层 `@_cdecl("FlutterEmbedUnityIos_sendToFlutter")` 收 C string。
- 调 `methodChannel.invokeMethod(...)`。
- 没有显式 dispatch 到 main queue。
- channel nil 时只 log。
- 没有 queue/ack/retry。

Dart `UnityMessageListeners`：

- 默认把 native 消息广播给所有 active `EmbedUnity` widgets。
- 可配置为只发给最近创建的 widget。
- 没有 schema、ack、replay，也没有比 widget 注册/移除更强的 lifecycle 保护。

### 工程含义

Portola 不应该直接把这个 channel 当生产协议。应在插件之上增加 app-level bridge：

- Unity 先发送 `ready(scene/version/correlationId)`，Flutter 收到后才发送业务 command。
- Flutter command 带 message ID。
- Unity 返回 ack/error。
- Flutter 保留 bounded queue，带 timeout 和 drop policy。
- 两侧输出结构化日志。
- native -> Flutter 的线程边界必须明确回到 UI/main thread。

## A1 Evidence vs Remaining Gaps

### A1 当前用了哪些 API

检查文件：

- `F:\flutter\flutter_unity_embed_a1\lib\main.dart`
- `F:\flutter\flutter_unity_embed_a1\pubspec.yaml`
- `F:\flutter\flutter_unity_embed_a1\android\app\src\main\kotlin\com\example\flutter_unity_embed_a1\MainActivity.kt`
- `F:\flutter\flutter_unity_embed_a1\SMOKE_REPORT.md`
- `F:\flutter\flutter_unity_embed_a1\A1_SPIKE_NOTES.md`

A1 使用了：

- `EmbedUnity(onMessageFromUnity: ...)`
- `sendToUnity("A1Bridge", "ReceiveFromFlutter", command)`
- `resumeUnity()`
- Android `MainActivity : FakeUnityPlayerActivity()`
- 显式 dependency override：`flutter_embed_unity_2022_3_android: ^2.0.0`

A1 没使用：

- `pauseUnity()`
- `EmbedUnityPreferences`
- 多个 `EmbedUnity` route/screen
- iOS
- Unity 6000 Android 默认 package

### A1 Android 成功说明了什么

A1 证明了一个窄 Android 路径可行：

- Flutter 3.44.0 stable
- Dart 3.12.0
- Unity 2022.3.62f3
- Pixel 2，Android Q/API 28
- `flutter_embed_unity` 2.0.0
- `flutter_embed_unity_2022_3_android` 2.0.0

已验证：

- Flutter app build/install/launch。
- Unity view 可见，不是黑屏。
- Unity scene 渲染 3D text 和 cube。
- Flutter -> Unity command 成功：`ping`、`changeColor`、`rotate`。
- Unity -> Flutter event 成功：`ready`、`pong`、`color:<index>`、`rotate:on`。

这对 Android PlatformView 创建、Unity export 后 Gradle module 集成、Unity runtime 启动、双向字符串消息是有效证据。

### A1 没覆盖什么风险

A1 没覆盖：

- iOS build/run/archive/TestFlight-style release。
- iOS UnityFramework embed、`Pods_UnityFramework`、SPM/CocoaPods。
- upstream `#65` 代表的 iOS Unity -> Flutter runtime crash。
- upstream `#71` 代表的未来 iOS scene lifecycle 变化。
- Android release build + R8/minification + production signing。
- upstream `#76` 代表的 Android detach/reopen crash。
- 多 Flutter route 中的 `EmbedUnity` attach/detach/re-attach。
- background/foreground、app kill/reopen、rotation/config changes。
- 长时间运行和 memory pressure。
- AR/XR/camera permission 和 `mUnityPlayer` 行为。
- 触控完整性：A1 notes 中 cube tap / `clicked` 在 adb tap pass 中未触发。
- F1/Portola 真实 Host Shell 集成、routing、state ownership、telemetry、生产 UX。

## Fork / Vendor Strategy

建议：**如果 Portola 继续走这条路线，M6 前应 fork/vendor**。

推荐方式：

- 将 `learntoflutter/flutter_embed_unity` fork 到 `ivanfuland` 组织。
- 从 tag `v2.0.0` 建 vendor branch，例如 `vendor/flutter_embed_unity-v2.0.0`。
- 在 vendor branch 上创建 Portola patch branch，例如 `portola/m6`。
- 保留 upstream remote，后续只挑选/合并上游必要修复。
- 不只 vendor Flutter packages，也要 vendor Portola Unity 项目实际使用的 Unity exporter scripts。
- 生产 gate 开始后，不再依赖 floating pub semver；改用 git SHA 或 vendored path。
- Portola 仍在 Unity 2022.3 时，Android 必须继续显式使用 `flutter_embed_unity_2022_3_android`。

如果上游停止维护，接管成本评估：

- A1 当前 Android-only Unity 2022.3 路径：**中等**，大约 1-2 个 focused engineer-weeks，可完成 vendor、文档、明显协议缺口补丁和 build warning 处理。
- 生产 Android+iOS Host Shell：**中高**，初始 hardening 大约 4-8 个 engineer-weeks，之后还要持续跟 Flutter、Unity、Android Gradle、Xcode、App Store/Play policy 变化。
- 成本不主要来自代码量，而来自平台矩阵和 Unity 未文档化 lifecycle 行为。

结论：代码库小到可以接管；iOS 和 lifecycle 语义没有小到可以忽略。

## M6 Gate Recommendations

M6 前必须完成以下 gate，才能把插件视为生产可控依赖：

1. **iOS 真机 gate**：将 Portola Unity export 到 iOS，embed `UnityFramework.framework`，在真实 iPhone 上验证渲染和 Flutter <-> Unity 消息。
2. **iOS archive gate**：产出 archive/release build，确认没有 `_FlutterEmbedUnityIos_sendToFlutter` 缺失、UnityFramework dyld failure、Runner build-cycle 问题。
3. **消息协议 gate**：在插件上层增加 app-level `ready`、command ID、ack/error、timeout、bounded queue。
4. **生命周期 gate**：验证 route push/pop、`EmbedUnity` dispose/recreate、background/foreground、app kill/reopen、Android back。
5. **Android release gate**：跑 release/minified build，覆盖 R8/proguard、target SDK、ABI、64-bit 要求。
6. **Android 设备矩阵 gate**：至少一台接近支持下限的 Android 设备和一台现代 Android 设备；Pixel 2/API 28 只能算一个数据点。
7. **触控/input gate**：验证真机 tap、drag、必要时的 text/input focus，以及 Unity new input system；A1 没证明 object click。
8. **AR/XR/F1 gate**：如果 F1 需要 camera、ARFoundation、ARCore/ARKit、sensors、permissions，必须在双平台显式验证。
9. **Memory/performance gate**：量化 cold start、Unity load time、background memory、resume latency、route churn crash-free。
10. **Vendor gate**：fork 到 `ivanfuland`，pin SHA，保留 MIT notice，增加 Portola smoke tests/docs，停止依赖浮动 pub resolution。

## Final Decision

`flutter_embed_unity` 不是 **Green**：它不是官方插件，没有有效 CI/test safety net，依赖脆弱的 Unity/Flutter PlatformView workaround，并且把消息可靠性留给 app 自己处理。

它也不是 **Red**：源码小、MIT、可读、最近有 release 和维护活动；A1 已经证明 Android Unity 2022.3 的窄路径能跑通。

最终决策：**Yellow - 继续 spike，但不要直接把 pub.dev 包作为生产依赖押注。生产前 fork/vendor、固定版本，并把 iOS、生命周期、消息协议作为 M6 必过 gate。**
