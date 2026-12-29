# 屏鸢 PaneKiteX 1.1.0

## 简体中文

**升级提示**　仅替换面板即可获得界面和后台运行改进。鼠标、截图、窗口和通知区修复需要同时更新定制后端和合成器。请下载 PaneKiteX-BackendChanges.zip，按 [构建说明](https://github.com/xynico/PaneKiteX/blob/v1.1.0/BACKEND.md) 在本地应用改动。发行包不含驱动、证书或上游二进制。

### 面板
- 主操作精简为「应用」和「复位」。安装包、重置尺寸及退出操作收进「设置」。打开安装包前等待单屏稳定。
- 关闭窗口后继续在托盘运行，再次启动唤回同一实例。托盘菜单可延迟 5 秒截取实体屏，方便切到其他应用。
- 默认保留实体屏为系统主屏，减少管理员授权时的主屏切换。设置中可以关闭此选项。

### 配套后端
- 三列默认允许跨屏，Ctrl + Alt + F9 切换中屏锁定，Ctrl + Alt + F8 恢复单屏。保留游戏主动设置的较小鼠标范围。
- 按各分区位置和尺寸双向换算指针坐标，进入 Alt+Tab 或通知区时保留屏幕上的位置。显示实体任务栏的通知区，锁中屏时需先解锁。
- 按 DWM 可见边界处理前台窗口，减少边缘露出其他应用的问题。普通弹窗切换不停止渲染。截图覆盖层不再被强制缩到中屏。
- 分屏时单按 Print Screen 将实体屏复制到剪贴板。备用键为 Ctrl + Alt + Print Screen。单键处理仅在合成器运行期间启用，不记录按键。

### 测试范围
[测试报告](https://github.com/xynico/PaneKiteX/blob/v1.1.0/TESTING.md) 包含三块任务栏、截图尺寸、窗口边界和 12 轮无边框全屏模拟。高权限前台下的物理按键、UAC 安全桌面指针、PUBG 独占全屏及实际闪烁程度仍需验证。

## English

**Upgrade**　The panel ZIP updates the UI and tray behavior. Pointer, capture, notification area and window fixes also require rebuilding the modified backend and compositor. Use PaneKiteX-BackendChanges.zip and the [build guide](https://github.com/xynico/PaneKiteX/blob/v1.1.0/BACKEND.md). No drivers, certificates or upstream binaries are bundled.

- Apply and Reset remain on the main screen. Settings contains layout reset, installer launch and exit. The launcher waits for single-display mode.
- Closing keeps the panel running in the tray. Relaunching restores the same instance. The tray offers a five-second delayed capture.
- The physical display stays primary by default. Three columns start unlocked. Ctrl + Alt + F9 toggles center lock and Ctrl + Alt + F8 restores a single display.
- Pointer mapping preserves position across taskbars, Alt+Tab and the physical notification area. Unlock the center to reach the tray. Smaller in-game cursor limits are respected.
- Foreground windows use DWM visible bounds. Rendering continues while switching ordinary dialogs. Desktop capture overlays retain their full geometry.
- Print Screen copies the physical display to the clipboard. Ctrl + Alt + Print Screen is the fallback. The compositor handles bare Print Screen only while active and does not log keys.
- See [test results](https://github.com/xynico/PaneKiteX/blob/v1.1.0/TESTING.md) for limitations. Exclusive PUBG, physical key delivery under elevated focus, secure desktop pointer placement and optical flicker remain unverified.
