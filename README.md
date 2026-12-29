# 屏鸢 · PaneKiteX

Windows 超宽屏中文控制面板。把游戏放在中间，两侧留给聊天和资料。支持编辑各区分辨率、预览主屏位置、确认分屏和一键还原。

[下载 v1.0.0](https://github.com/xynico/PaneKiteX/releases/tag/v1.0.0) · [实机测试报告](TESTING.md) · [反馈问题](https://github.com/xynico/PaneKiteX/issues)

![屏鸢中文面板，青色区域为中间主屏](panel.png)

## 先选下载包

| 文件 | 适用情况 | 能否改变 Windows 显示布局 |
| --- | --- | --- |
| PaneKiteX-Preview-x64.zip | 只想体验、尚未配置驱动 | 只能预览和编辑，按模拟 3840 × 1080 计算 |
| PaneKiteX-Panel-x64.zip | 已有兼容的 DesktopSplitter 0.5.6 后端 | 能，依赖另行安装的后端、合成器和虚拟显示驱动 |
| SHA256SUMS.txt | 核对上述压缩包 | 用 PowerShell 的 Get-FileHash 核对 SHA-256 |

**两个包都不包含驱动。** 需要 Windows x64 和 [.NET 8 桌面运行时 x64](https://dotnet.microsoft.com/download/dotnet/8.0)。发布包未做代码签名。请从本仓库下载，核对校验值，不要导入来历不明的证书。

## 安装与首次使用

1. 预览版解压至独立目录，双击 PaneKiteX.exe。仅使用预览版可以跳过其余步骤。
2. 完整面板需要先准备 [DesktopSplitter 后端](https://github.com/swiiftex/DesktopSplitter/tree/25043a827138b48b6a09f06ead40ba340af60c82)。先查看[上游构建与安装说明](https://github.com/swiiftex/DesktopSplitter/blob/25043a827138b48b6a09f06ead40ba340af60c82/docs/BUILDING.md)。请先在原面板验证分屏和还原正常，关闭实验性隐藏物理屏功能。未经测试的版本可能不兼容。
3. 恢复单屏并从托盘退出原控制程序。将 Panel 压缩包内的四个 PaneKiteX 程序文件一并解压到可信后端目录，与 DesktopSplitter.dll 和 dscomp.exe 同级。保留后端原文件，不要同时运行两套面板。
4. 启动 PaneKiteX.exe，选择显示器与布局。青色为主屏。修改尺寸后确认总宽高能铺满屏幕，点「应用分屏」。
5. 检查三块画面和鼠标，再点「保留分屏」。15 秒内不确认将还原此前布局。退出前可点「恢复单屏」。要保留分屏运行，请用「收至托盘」，双击托盘图标返回。
6. 更新或移除时，先恢复单屏并退出，删除 PaneKiteX 开头的四个程序文件即可。后端与驱动独立维护，删除面板不会卸载驱动。

## 预设与快捷键

在 3840 × 1080 面板上，各区高度均为 1080 像素。

| 启动参数 | 左 | 中间主屏 | 右 |
| --- | ---: | ---: | ---: |
| 默认或 --exact | 660 | 2520（严格 21:9） | 660 |
| --standard | 960 | 1920（16:9） | 960 |
| --three | 640 | 2560（64:27） | 640 |

启动参数只选择预设，仍需手动点「应用分屏」。还可以选择左右双屏、上下双屏、三列等宽、左大右双、四宫格、四列等宽。单区宽高各至少 640 像素。上下两排要求屏幕高度至少 1280 像素。宽度不足时，请更改布局。高宽输入框按位置排列，左大右双按左、右上、右下排列。

- **Ctrl + Alt + F8** 由面板注册，恢复单屏。快捷键被占用时，面板会阻止应用新布局。
- **Ctrl + Alt + F9** 由支持中屏锁定的定制合成器提供。三列默认锁定，再按可跨屏。只有面板右上角出现锁定或跨屏提示时才可用。原版上游合成器不保证具备此功能。
- **Alt + Tab** 用于切换窗口。若窗口不可见，先尝试 Win + Shift + 左右方向键，必要时用 F8 组合键恢复。

## 已知边界

- Windows 可能列出三块虚拟屏和一块承载画面的物理屏。请勿手动断开承载屏。
- 屏鸢不修改系统启动安全设置，不安装驱动。应用布局时后端会更新显示配置。建议先保存工作，避免在远程会话或游戏中首次试用。
- 捕获和合成会引入延迟。建议先试无边框窗口。120 Hz 是显示模式，不能据此推断游戏帧率或实际输入延迟。
- 测试机使用带窗口找回、中屏锁定、计时和排队优化的本地后端。公开包仅提供中文面板，不能给原版后端补上这些功能。具体测试范围见 [TESTING.md](TESTING.md)。

## 从源码构建

使用 Windows x64、.NET 8 SDK 和 PowerShell。默认构建预览版。面板版需将 EngineDir 指向可信的后端目录。

~~~powershell
dotnet build -c Release -o ..\preview
dotnet build -c Release -p:EngineDir="D:\Apps\DesktopSplitter" -o ..\panel
~~~

在预览版输出目录运行自检，检查 check.txt 是否为 PASS。附加 --snapshot 可在当前目录生成面板截图。请使用可写的临时目录。

~~~powershell
Start-Process .\PaneKiteX.exe -ArgumentList "--check --snapshot" -Wait
Get-Content .\check.txt
~~~

## 项目关系

屏鸢是独立中文前端，与上游作者无隶属关系。显示器枚举、设备通信、画面合成与回退依赖 [swiiftex/DesktopSplitter](https://github.com/swiiftex/DesktopSplitter)。本仓库不托管其源码、二进制、驱动或签名材料。反馈时请注明面板版本、后端版本、显卡、屏幕尺寸和复现步骤，不要上传私钥或含用户信息的日志。
