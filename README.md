# 屏鸢 · PaneKiteX

[简体中文](#zh-cn) · [English](#en) · [MIT + NO CLAUDE · MITNC-1.0](LICENSE)

<a id="zh-cn"></a>
## 简体中文

### 1.3.0 给作者买杯咖啡

设置左下角可打开支付宝赞助页。赞助自愿，不影响任何功能。已有 1.2.1 后端只需更新面板。

### 1.2.1 任务栏与弹窗

面板和预览包沿用 1.2.0。请按[后端升级指南](BACKEND.md)使用 -From120 重新编译合成器。要将原生托盘放在中屏，选择「设置 → 常规 → 下次分屏时的主屏 → 布局中的主区域」，再应用中屏布局。缩略图、开始菜单和管理员授权仍待复测，详见[更新日志](CHANGELOG.md)。

### 1.2.0 更新

「设置 → 常规」中可开启登录 Windows 后在托盘启动屏鸢，默认关闭。启动时不自动应用分屏。「三屏默认鼠标范围」默认自由跨屏，选中「锁定在中屏」后，下次确认保留横向三屏时生效。请保留鼠标解锁快捷键。当前会话仍用快捷键临时切换。

从「设置 → 快捷键」修改组合键，点击当前键位录制，Esc 取消录制，点击「取消绑定」清空当前键位。「恢复默认快捷键」保留主屏和截图设置。恢复键必须保留。测试按钮只验证已保存的屏鸢快捷键，单独打印屏幕键除外。Windows 和微信的快捷键仍由各应用处理。暂停恢复、锁鼠、实体截图、延时截图和复位都可自定义。延时截图倒计时期间再次选择可取消。

右键托盘图标，选择「查看运行报告」查看内存和句柄，或导出本地文本。配置位于 %LOCALAPPDATA%\PaneKiteX\settings.json。单独打印屏幕键默认放行；手动接管仅适用于分屏期间。强制终止合成进程、面板崩溃或持续无响应可能触发独立进程复位。不要移除 PaneKiteGuard 文件。旧版 1.1.1 后端使用 -From111 升级，必须重新编译合成器。

Windows 超宽屏中文控制面板。把游戏放在中间，两侧留给聊天和资料。支持编辑各区分辨率、预览主屏位置、确认分屏和一键还原。

[下载 v1.3.0](https://github.com/xynico/PaneKiteX/releases/tag/v1.3.0) · [实机测试报告](TESTING.md) · [反馈问题](https://github.com/xynico/PaneKiteX/issues)

![屏鸢中文面板，青色区域为中间区域](panel.png)

**[更新日志](CHANGELOG.md) · [后端升级指南](BACKEND.md)**

微信 Alt+A 修复需要新版合成器。已应用 1.1.0 的源码可用 `-From110` 增量升级。仅更新面板不会改变截图、鼠标或通知区。请使用同版后端改动包，在自己的 DesktopSplitter 源码副本上应用并重新编译。实体屏仍承担显示输出，Windows 会同时列出实体屏和虚拟屏。三列解锁状态下可在实体屏右下角使用通知区。

打印屏幕键默认跟随 Windows，可在设置中主动开启实体屏截取。独立截图键为 Ctrl + Alt + Print Screen，或右键屏鸢托盘图标，选择「5 秒后截取实体屏到剪贴板」。其他截图工具可能仍会截取所有显示器。此功能不截取 UAC 安全桌面。

![快捷键设置](settings.png)

### 选择下载包

| 文件 | 适用情况 | 能否改变 Windows 显示布局 |
| --- | --- | --- |
| PaneKiteX-Preview-x64.zip | 只想体验、尚未配置驱动 | 只能预览和编辑，按模拟 3840 × 1080 计算 |
| PaneKiteX-Panel-x64.zip | 已有兼容的 DesktopSplitter 0.5.6 后端 | 能，依赖另行安装的后端、合成器和虚拟显示驱动 |
| PaneKiteX-BackendChanges.zip | 配套后端改动、校验脚本和说明 | 仅修改另备的匹配版本源码 |
| SHA256SUMS.txt | 核对上述压缩包 | 用 PowerShell 的 Get-FileHash 核对 SHA-256 |

**发行包均不包含驱动。** 需要 Windows x64 和 [.NET 8 桌面运行时 x64](https://dotnet.microsoft.com/download/dotnet/8.0)。发布包未做代码签名。请从本仓库下载，核对校验值，不要导入来历不明的证书。

### 安装与首次使用

1. 预览版解压至独立目录，双击 PaneKiteX.exe。仅使用预览版可以跳过其余步骤。
2. 完整面板需要先准备 [DesktopSplitter 后端](https://github.com/swiiftex/DesktopSplitter/tree/25043a827138b48b6a09f06ead40ba340af60c82)。先查看[上游构建与安装说明](https://github.com/swiiftex/DesktopSplitter/blob/25043a827138b48b6a09f06ead40ba340af60c82/docs/BUILDING.md)。请先在原面板验证分屏和还原正常，关闭实验性隐藏物理屏功能。未经测试的版本可能不兼容。
3. 恢复单屏并从托盘退出原控制程序。将 Panel 压缩包内的 PaneKiteX 和 PaneKiteGuard 全部程序文件一并解压到可信后端目录，与 DesktopSplitter.dll 和 dscomp.exe 同级。保留后端原文件，不要同时运行两套面板。
4. 启动 PaneKiteX.exe，选择显示器与布局。青色为主要区域。默认由定制后端保持实体屏为系统主屏，设置中可关闭。修改尺寸后确认总宽高能铺满屏幕，点「应用」。
5. 检查三块画面和鼠标，再点「保留分屏」。15 秒内不确认将还原此前布局。退出前可点「复位」。关闭窗口后保留分屏，双击托盘图标返回。「恢复预设尺寸」位于区域尺寸旁。右键托盘图标可以切回单屏并打开安装包，或退出并恢复单屏。
6. 更新或移除时，先恢复单屏并退出，删除 PaneKiteX 和 PaneKiteGuard 开头的程序文件即可。后端与驱动独立维护，卸载前请关闭开机启动。删除面板不会卸载驱动。

### 预设与快捷键

在 3840 × 1080 面板上，各区高度均为 1080 像素。

| 启动参数 | 左 | 中间区域 | 右 |
| --- | ---: | ---: | ---: |
| 默认或 --exact | 660 | 2520（严格 21:9） | 660 |
| --standard | 960 | 1920（16:9） | 960 |
| --three | 640 | 2560（64:27） | 640 |

启动参数只选择预设，仍需手动点「应用」。还可以选择左右双屏、上下双屏、三列等宽、左大右双、四宫格、四列等宽。单区宽高各至少 640 像素。上下两排要求屏幕高度至少 1280 像素。宽度不足时，请更改布局。宽高输入框按位置排列，左大右双按左、右上、右下排列。

- **Ctrl + Alt + F8** 由面板注册，恢复单屏。快捷键被占用时，面板会阻止应用新布局。
- **Ctrl + Alt + F9** 由面板注册并交给新版合成器执行。三列默认可跨屏，按一次锁定中屏，再按解锁。只有面板右上角出现锁定或跨屏提示时才可用。原版上游合成器不保证具备此功能。
- **Alt + Tab** 用于切换窗口。若窗口不可见，先尝试 Win + Shift + 左右方向键，必要时用 F8 组合键恢复。

### 使用限制

- Windows 可能列出三块虚拟屏和一块承载画面的物理屏。请勿手动断开承载屏。
- 屏鸢不修改系统启动安全设置，不安装驱动。应用布局时后端会更新显示配置。建议先保存工作，避免在远程会话或游戏中首次试用。
- 捕获和合成会引入延迟。建议先试无边框窗口。120 Hz 是显示模式，不能据此推断游戏帧率或实际输入延迟。
- 测试机使用带窗口找回、中屏锁定、计时和排队优化的本地后端。公开包仅提供中文面板，不能给原版后端补上这些功能。具体测试范围见 [TESTING.md](TESTING.md)。

### 从源码构建

使用 Windows x64、.NET 8 SDK 和 PowerShell。默认构建预览版。面板版需将 EngineDir 指向可信的后端目录。

~~~powershell
dotnet build -c Release -o ..\preview
dotnet build -c Release -p:EngineDir="D:\Apps\DesktopSplitter" -o ..\panel
dotnet build Guard/PaneKiteGuard.csproj -c Release -p:EngineDir="D:\Apps\DesktopSplitter" -o ..\panel
~~~

在预览版输出目录运行自检，检查 check.txt 是否为 PASS。附加 --snapshot 可在当前目录生成面板截图。请使用可写的临时目录。

~~~powershell
Start-Process .\PaneKiteX.exe -ArgumentList "--check --snapshot" -Wait
Get-Content .\check.txt
~~~

### 许可证

本项目的原创代码、文档和图标采用 [MIT + NO CLAUDE License（MITNC-1.0）](LICENSE)。这是附带排除条款的源码可用许可证。第 2 条界定了 Anthropic 等被排除方及相关权利保留。再分发时请保留版权声明、许可条款和排除条款。第三方依赖及上游 DesktopSplitter 仍适用各自的许可条件。

### 项目关系

屏鸢是独立中文前端，与上游作者无隶属关系。显示器枚举、设备通信、画面合成与回退依赖 [swiiftex/DesktopSplitter](https://github.com/swiiftex/DesktopSplitter)。本仓库不托管其源码、二进制、驱动或签名材料。反馈时请注明面板版本、后端版本、显卡、屏幕尺寸和复现步骤，不要上传私钥或含用户信息的日志。

[English ↓](#en) · [返回中文开头 ↑](#zh-cn)

---

<a id="en"></a>
## English

### 1.3.0 Buy the author a coffee

The optional Alipay page opens from the lower left of Settings. All features remain free. With the 1.2.1 backend only the panel needs updating.

### 1.2.1 taskbar and pop-ups

Panel and Preview are unchanged. [Rebuild the compositor](BACKEND.md) with -From120 for 1.2.0 sources. Select 布局中的主区域 as the next primary display for the native center tray. See [known limitations](CHANGELOG.md) for thumbnails, Start and elevation prompts.

### What’s new in 1.2.0

In 设置 → 常规, enable startup to launch the tray app at Windows sign-in without applying a layout. Choose free movement (default) or center lock for the next confirmed three-column split. Center lock requires a working unlock shortcut.

Edit and test bindings in 设置 → 快捷键. Select a binding to record it, or use Escape to cancel. The recovery binding is required. Windows and app shortcuts retain their normal behavior. Press the delayed capture command again to cancel. The tray menu provides local diagnostic export (查看运行报告) and installer launch in single-screen mode. Resetting shortcuts preserves display and capture preferences. Keep the PaneKiteGuard files beside the panel for emergency recovery. Rebuild the compositor with -From111 for 1.1.1 sources.

PaneKiteX is a Chinese-language control panel for ultrawide monitors on Windows. Keep your game on the center display and use the side displays for chat or reference material. You can edit each display’s resolution, preview the layout, and restore a single desktop with a shortcut.

[Download v1.3.0](https://github.com/xynico/PaneKiteX/releases/tag/v1.3.0) · [Hardware test report (Chinese)](TESTING.md) · [Report an issue](https://github.com/xynico/PaneKiteX/issues)

**[Release notes](CHANGELOG.md) · [Backend upgrade guide](BACKEND.md)**

The WeChat Alt+A fix requires the new compositor. Use `-From110` for a 1.1.0 source tree. Rebuild your own DesktopSplitter checkout with the matching change set for pointer mapping, capture and tray support. Windows still lists the physical output alongside the virtual displays. Unlock the center to reach the notification area.

Print Screen follows Windows by default. Opt in to physical capture in Settings. Use Ctrl + Alt + Print Screen or the five-second capture in the tray menu as a fallback. Other capture tools may include every display. Secure desktop capture is unsupported.

![PaneKiteX preview with the main region highlighted in turquoise](panel.png)

### Choose a download

| File | Who should use it | What it does |
| --- | --- | --- |
| PaneKiteX-Preview-x64.zip | Anyone exploring layouts without a driver | Simulates a 3840 × 1080 monitor. Editing the preview leaves your Windows desktop unchanged. |
| PaneKiteX-Panel-x64.zip | Users with a compatible DesktopSplitter 0.5.6 installation | Applies layouts through a separately installed backend, compositor, and virtual display driver. |
| PaneKiteX-BackendChanges.zip | Backend changes and verification script | Requires a separate source checkout and rebuild. |
| SHA256SUMS.txt | Anyone verifying a download | Lists the SHA-256 hashes for all archives. Compare them with the output of PowerShell’s Get-FileHash. |

**No archive includes a driver.** The apps require Windows x64 and the [.NET 8 Desktop Runtime for x64](https://dotnet.microsoft.com/download/dotnet/8.0). The binaries are unsigned. Download from this repository, verify the hashes, and avoid importing certificates from unknown sources.

### Install and get started

The interface is in Chinese. The steps below pair the buttons you see on screen with their English meanings.

**Preview only** — Extract the Preview archive into its own folder and run PaneKiteX.exe. You can skip the remaining installation steps.

**Full panel**

1. Prepare the [DesktopSplitter backend](https://github.com/swiiftex/DesktopSplitter/tree/25043a827138b48b6a09f06ead40ba340af60c82) using the [upstream build and installation guide](https://github.com/swiiftex/DesktopSplitter/blob/25043a827138b48b6a09f06ead40ba340af60c82/docs/BUILDING.md). Verify that splitting and restoring work in the original panel. Turn off experimental physical display hiding. Other backend versions may be incompatible.
2. Restore a single display and exit the original controller from the system tray. Extract all PaneKiteX and PaneKiteGuard files from the Panel archive into the trusted backend folder beside DesktopSplitter.dll and dscomp.exe. Keep the existing backend files. Run only one controller at a time.
3. Open PaneKiteX.exe. Choose **物理显示器** (physical monitor) and **布局预设** (layout preset). Turquoise marks the main region. The updated local backend keeps the physical display primary by default. Check that the regions fill the entire screen, then select **应用** (Apply split).
4. Check the picture and mouse movement across the displays. Select **保留分屏** (Keep split) within 15 seconds or the previous layout returns automatically.
5. Select **复位** (Restore single display) to undo the split. Closing the window keeps the split running in the tray. Right-click the tray icon and choose 退出并恢复单屏 to exit. Double-click the tray icon to reopen the panel.
6. Before removal, turn off startup at sign-in. To update or remove the panel, restore a single display, exit, and replace or delete all files beginning with PaneKiteX and PaneKiteGuard. The backend and driver remain installed.

### Presets and shortcuts

On a 3840 × 1080 monitor, each of these three-column presets uses the full 1080-pixel height. The table shows widths in pixels.

| Launch option | Left | Center | Right |
| --- | ---: | ---: | ---: |
| Default or --exact | 660 | 2520 (exact 21:9) | 660 |
| --standard | 960 | 1920 (16:9) | 960 |
| --three | 640 | 2560 (64:27) | 640 |

Launch options select a preset. Click **应用** (Apply split) to activate it. Other layouts include side-by-side or stacked pairs, three or four equal columns, a large left display with two stacked on the right, and a 2 × 2 grid.

Each region must be at least 640 pixels wide and 640 pixels tall. Two rows require at least 1280 pixels of screen height. Choose a different layout if the screen is too narrow. Size fields follow the display positions. For the asymmetric layout, enter sizes in left, upper-right, lower-right order.

- **Ctrl + Alt + F8** restores a single display. If another application has claimed the shortcut, PaneKiteX blocks new splits.
- **Ctrl + Alt + F9** toggles the mouse lock with a compatible custom compositor. Three-column layouts start unlocked. Look for **鼠标已锁中屏** (center locked) or **可自由跨屏** (free movement) in the upper-right corner. The stock upstream compositor may lack this feature.
- **Alt + Tab** switches windows. If a window is out of view, try **Win + Shift + Left/Right Arrow** to move it to another display. Use **Ctrl + Alt + F8** if needed.

### Limitations

- Windows may list three virtual displays plus the physical monitor that shows their combined output. Leave that physical monitor connected in Display Settings.
- PaneKiteX leaves boot security settings unchanged and installs no drivers. The backend changes the display configuration when you apply a layout. Save your work and try the first split locally, outside a game or remote session.
- Capture and composition add latency. Try borderless windowed mode first. A 120 Hz display mode alone tells you neither the game’s frame rate nor its end-to-end input latency.
- The [test system](TESTING.md) used a locally customized backend with window recovery, center mouse locking, and timing and frame queue optimizations. The public panel packages do not add those capabilities to a stock backend.

### Build from source

Use Windows x64, the .NET 8 SDK, and PowerShell. The first command builds the preview. For the full panel, set EngineDir to your trusted backend folder.

~~~powershell
dotnet build -c Release -o ..\preview
dotnet build -c Release -p:EngineDir="D:\Apps\DesktopSplitter" -o ..\panel
dotnet build Guard/PaneKiteGuard.csproj -c Release -p:EngineDir="D:\Apps\DesktopSplitter" -o ..\panel
~~~

From a writable preview output folder, run the self-check and look for PASS in check.txt. The optional --snapshot flag also saves a screenshot of the panel in the current folder.

~~~powershell
Start-Process .\PaneKiteX.exe -ArgumentList "--check --snapshot" -Wait
Get-Content .\check.txt
~~~

### License

The original code, documentation, and icons in this repository are available under the [MIT + NO CLAUDE License (MITNC-1.0)](LICENSE). This source-available license excludes Anthropic and other parties defined in Section 2. Redistributors must retain the copyright notice, permission notice, and exclusion terms. Third-party dependencies and the upstream DesktopSplitter project remain subject to their own terms.

### Project and support

PaneKiteX is an independent frontend unaffiliated with the upstream author. It relies on [swiiftex/DesktopSplitter](https://github.com/swiiftex/DesktopSplitter) for display enumeration, device communication, composition, and rollback. This repository does not redistribute upstream source code, binaries, drivers, or signing materials.

When [reporting an issue](https://github.com/xynico/PaneKiteX/issues), include your panel and backend versions, GPU, display dimensions, and steps to reproduce the problem. Remove personal details from logs and never upload private keys.

[简体中文 ↑](#zh-cn) · [Back to English ↑](#en)
