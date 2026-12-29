# 1.2.0 · 启动、鼠标与快捷键 / Startup, mouse and shortcuts

- 新增登录后后台启动、横向三屏默认鼠标范围。默认不自启，鼠标自由跨屏。
- Added optional tray startup at sign-in and center mouse lock on confirmed three-column layouts. Both default to off.
- 设置改为单页，恢复默认快捷键仅重置键位。恢复预设尺寸移到尺寸栏，运行报告、安装包和退出操作统一放在托盘菜单。
- Settings now use one page. Shortcut reset preserves display and capture choices. Size reset sits beside dimensions. Reports, installer launch and exit are in the tray menu.
- 快捷键集中配置，支持录制、检测冲突、回退、按键送达测试和备份。打印屏幕键默认由系统处理。
- 复位按钮不依赖全局快捷键。新增独立恢复进程、可取消延时截图和本地诊断。简化面板与设置文案。
- 缓存分区坐标，更新全屏通知区及跨桌面截图识别。升级须同步更新合成器，并保留 PaneKiteGuard。
- Centralized keyboard settings, conflict rollback, system-default Print Screen, local diagnostics, cancellable capture and independent recovery. Updated compositor required.

# 屏鸢 PaneKiteX 1.1.1

## 微信 Alt+A 截图修复

- 修复微信截图选框只显示虚拟桌面、遗漏实体屏前台窗口的问题。全桌面截图层出现后，画面和鼠标使用同一块实体输出区域。按 Esc 退出后恢复分屏坐标。
- 保留 Ctrl + Alt + F9 的锁定状态。锁定时选框仍限制在中屏，解锁后可跨三屏选取。

**升级需要更新合成器。** 只替换 Panel 不会生效。下载 PaneKiteX-BackendChanges.zip，按照[升级说明](https://github.com/xynico/PaneKiteX/blob/v1.1.1/BACKEND.md)重新构建 dscomp.exe。已应用 1.1.0 后端改动的源码可使用 `-From110` 增量更新。无需重装驱动。

**验证范围**　真实微信 Alt+A 配合模拟实体窗口，锁定与解锁两种模式均通过。Windows 阻止了向高权限前台模拟按键，因此未完成真实任务管理器的端到端验证。详见[测试报告](https://github.com/xynico/PaneKiteX/blob/v1.1.1/TESTING.md)。

## WeChat Alt+A capture fix

- Desktop-wide capture overlays now use the physical output for both the image and pointer. This keeps native foreground windows visible in the selection view. Esc restores split coordinates.
- Center lock is preserved. Unlock with Ctrl + Alt + F9 to select across all three regions.

**Update the compositor.** The Panel ZIP alone does not include this fix. Download PaneKiteX-BackendChanges.zip and [rebuild dscomp.exe](https://github.com/xynico/PaneKiteX/blob/v1.1.1/BACKEND.md). Use `-From110` on a source tree already patched for 1.1.0. No driver reinstall is needed.

**Verification**　WeChat Alt+A passed with a simulated native window in both pointer modes. Windows blocked simulated input with elevated Task Manager in focus, so that exact end-to-end case remains unverified. See the [test report](https://github.com/xynico/PaneKiteX/blob/v1.1.1/TESTING.md).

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
