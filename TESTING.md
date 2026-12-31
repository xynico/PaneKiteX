# 屏鸢 1.3.0 测试报告 / Test report

面板与预览版编译通过。已从设置打开赞助页，四档缩放（100%、125%、150%、200%）解码结果与原始支付宝收款码逐字节一致，未发起付款。

Panel and Preview built successfully. Settings opened the support page. The rendered QR payload matched the original at four scales. No payment was made.

# 屏鸢 1.2.1 测试报告 / Test report

- 已从发布包解压补丁，在原始 25043a8、1.1.0、1.1.1、1.2.0 对应文件副本上分别应用并复查。四组输出校验通过，重复检查均为零处待修改。
- Windows 11 上已验证中屏 2520 × 1080 为主屏，左右各 660 × 1080，三屏 120 Hz。检查了通知区域、展开箭头和网络面板。手动暂停时实体屏接管主屏，恢复后中屏重新成为主屏。
- 暂停与恢复测试不能证明真实管理员授权窗口可见。缩略图悬停及点击、逐屏开始菜单和真实授权仍待复测。下方为旧版本记录。

The packaged patch passed all four source upgrade checks, including a second run. The center tray and manual primary-display handoff were checked. Thumbnail interaction, per-monitor Start and real elevation prompts remain unverified.

# 屏鸢 1.2.0 测试报告 / Test report

Windows 11 Pro、N49A 3840 × 1080、120 Hz，实体屏为主屏，三列 660 + 2520 + 660。以下是本轮记录。旧版测试单独保留，不能替代本版验证。

| 检查 | 结果 | 证据与边界 |
|---|---|---|
| 面板、预览、恢复程序和合成器 | 通过 | 托管构建 0 警告、0 错误，原生合成器编译成功。实际应用后探针显示三块虚拟屏均为 120 Hz |
| 开机启动 | 通过（模拟登录） | 实测当前账户启动项创建、回读、删除。使用 --background 启动时没有可见主窗口，再次打开时原进程显示面板。未重启 Windows |
| 三屏默认锁鼠 | 通过 | 旧配置默认自由跨屏。开启后确认保留三屏，鼠标范围为 4500 至 7019，按 Ctrl + Alt + F9 后恢复 3840 至 7679。已将默认值改回自由跨屏 |
| 设置页整理 | 通过 | 检查主面板与设置窗口截图。切换主屏和截图选项后执行解绑与恢复默认快捷键，两项选择都保留。关闭不保存再打开，两项恢复原值。复测改键、占用回退和锁鼠范围 |
| 启动冲突 | 通过 | 占用 Ctrl + Alt + F8 启动，应用禁用、复位可用，解除占用重新保存后恢复应用 |
| 动态改键 | 通过 | F9 组合改 F7，旧键释放，录入 F5 后在保存前由测试程序占用，保存失败且旧 F7 仍有效。已恢复默认 |
| 按键测试、保存和回退 | 通过 | 设置页测试键回显，未执行锁鼠。自检覆盖互换、重复键、写入异常、配置损坏读取备份 |
| 实机恢复 | 通过 | 模拟合成器意外关闭后约 7.1 秒恢复 3840 × 1080 单屏，面板仍响应。F8 正常复位后守护进程退出。未模拟真实 GPU 故障 |
| 坐标函数 | 通过 | Tests/CoordinateChecks.ps1 提取当前 MapPoint，9 种布局 × 4 组坐标环境，360,432 次往返和额外越界判断，含负坐标和 2 倍缩放。不是多台实机 DPI 测试 |
| 布局预览 | 通过 | 50 轮 × 9 布局，核对当前屏幕可用性和 21∶9 默认值。未在用户主桌面做 50 次真实驱动重排 |
| 模拟游戏 | 通过 | 2520 × 1080 无边框测试窗，100/100 轮焦点切换、命中和返回，100 次弹窗关闭。未采到合成窗口隐藏，不证明零闪烁 |
| 截图处理 | 通过 | 直接调用截图处理 100 次，100 次均更新剪贴板并返回 3840 × 1080。图形对象计数 2 → 2，未保存桌面图像 |
| 打印屏幕键 | 通过 | 系统未明确设置时默认交给 Windows，实测打开系统截图工具。启用接管后复制单屏，关闭后独立组合键仍有效 |
| 微信 Alt+A | 部分 | 真实选框配合模拟窗口，实体画面相关系数 1.000。未验证高权限前台实键触发或真实粘贴成品 |
| 长稳采样 | 未完成 | 发布前已开始采样，尚无完整八小时结果。使用 Tests/Observe.ps1 生成 observation.txt 和 resources.csv。每分钟采样，进程退出即提前结束，不记录按键、图像或窗口标题 |
| 仍待验证 | 未执行 | 真实 PUBG、独占全屏、防作弊、UAC 指针、锁屏及跨用户、远程桌面、混合 DPI 和屏幕热插拔、HDR/VRR、帧时间及端到端光学延迟等 |

Tests used the local Windows machine. Synthetic checks passed for mapping, 100 borderless window cycles and 100 physical captures. The 50 preview passes are not 50 driver changes. The eight-hour sample has started. Exclusive games, hardware latency, secure desktop and real elevated capture still require verification.

# 1.1.1 · 微信截图 / WeChat capture

在 3840 × 1080 实体屏放置测试窗口，使用真实微信 Alt+A 打开选框。对同一位置的 5,060 个绿色通道采样值计算皮尔逊相关系数，在内存中比较，未保存截图。相关性衡量图案相似度，不代表逐像素相等。

| 对照 / Comparison | 修复前 / Before | 修复后 / After |
| --- | --- | --- |
| 选框与实体窗口 / Selection vs. native window | 0.025 | 1.000 |
| 选框与下层虚拟桌面 / Selection vs. underlying desktop | 1.000 | 0.025 |

锁定时选框鼠标范围为实体屏 x=660、宽 2520，Esc 后返回虚拟中屏 x=4500、宽 2520。解锁后恢复三屏。模拟输入无法在真实高权限任务管理器前台触发微信，本次验证仅覆盖模拟窗口和选框预览。

Both cursor modes passed with a test window and the actual WeChat overlay. Correlation measures pattern similarity, not pixel equality. The elevated Task Manager case and final saved image were not verified. Full and incremental patch paths produced matching hashes for all 13 tracked backend files.

# 屏鸢 PaneKiteX 1.1.0 测试报告 / Test report

Windows 11 Pro x64，N49A 3840 × 1080，120 Hz。三列为 660、2520、660 像素，实体屏为系统主屏。配套后端按 BACKEND.md 构建。下方 1.0.0 记录只用于历史对照。

| 检查 / Check | 本机观察 / Observation |
| --- | --- |
| 构建 / Build | Panel、Preview 均为 0 错误、0 警告。预览自检 PASS。后端 13 个文件改动前后均核对 SHA-256，并验证重复运行不会再次修改。 |
| 后台 / Tray | 关闭窗口保留合成进程，再次打开只有一个实例。通知区随宽度变化更新，模拟点击展开隐藏图标。 |
| 鼠标 / Pointer | 三个任务栏分别模拟右键和 Esc，前后坐标一致。Alt+Tab 往返保留相同物理像素。默认跨屏，F9 组合键锁中屏再释放。 |
| 截图 / Capture | 普通前台下模拟 Print Screen 和备用键均更新剪贴板，3840 × 1080。高权限窗口前台时模拟按键被阻止，直接测试截图处理后 300 个采样点与对应窗口画面一致。 |
| 窗口 / Windows | 按可见边界检测任务管理器左右两侧，外侧 2 像素命中合成器，内侧命中应用。雷蛇安装器在前一轮通过 Alt+Tab 切到前台，未安装软件。 |
| 全屏模拟 / Simulation | 高权限窗口持有焦点的首次模拟 0/12。普通桌面重测 2520 × 1080 无边框窗口，焦点、弹窗命中及关闭 12/12，采样未发现合成器隐藏。 |
| 限制 / Limits | 未测试 PUBG 独占全屏、高权限前台下真实键盘触发、UAC 指针定位或实际闪烁程度。无法据此保证无闪烁。 |

Normal desktop key simulation produced 3840 × 1080 images. The elevated window check verified image content through the capture handler, not physical key delivery. All 12 borderless foreground cycles passed on the ordinary desktop. This does not establish exclusive fullscreen, secure desktop or frame pacing behavior.

---
# 屏鸢 PaneKiteX 1.0.0 测试报告

**结论**　中文面板在一台 Windows 11 专业版电脑上完成 21:9 三屏配置、保留、锁定切换、恢复及超时回退。没有进行跨设备兼容性认证。

## 测试环境

- Windows 11 Pro x64，.NET 8，构建 SDK 8.0.428。
- AMD Radeon RX 7900 XTX，N49A，3840 × 1080，120 Hz。
- 后端基于 DesktopSplitter 0.5.6，源码版本 25043a8，带本地定制的鼠标锁定、窗口找回和计时优化。发行包不含该后端。
- 通过 Windows UI Automation 操作中文面板。使用本地显示探针读取活动显示路径、坐标、主屏位与刷新率，使用系统鼠标裁剪矩形检查锁定。下表为整理后的结果，未收集用户桌面图像。

## 中文面板验证

| 检查 | 操作与观察 | 结果 |
| --- | --- | --- |
| 编译 | Release x64 预览版和面板版均为 0 错误、0 警告 | 通过 |
| 界面 | 检查程序渲染图、中文标题、预设、尺寸与操作按钮 | 通过 |
| 九种预设 | 3840 × 1080 下预览自检。六种单行布局有效，三种双行布局遇到最小高度约束，阻止应用 | 符合预期 |
| 实机分屏 | 选中屏 21:9，应用后读取下表，点击保留 | 通过 |
| 热键 | Ctrl + Alt + F9 连按两次，裁剪范围按下表切换 | 通过，需定制合成器 |
| 主动恢复 | Ctrl + Alt + F8 后只剩原物理屏，合成器退出 | 通过 |
| 无操作回退 | 从单屏应用分屏后不确认，15 秒倒计时结束后复查，只剩原单屏 | 通过 |
| 初次加载故障 | 集成版曾在加载后端前解析依赖失败，拆分启动入口后重新编译并完成实机复测 | 已修复 |

### 实测显示路径

| 设备 | 左上坐标 | 分辨率 | 刷新率 | 主屏 |
| --- | --- | --- | --- | --- |
| 物理承载屏 | −4500, 0 | 3840 × 1080 | 120 Hz | 否 |
| 左屏 | −660, 0 | 660 × 1080 | 120 Hz | 否 |
| 中屏 | 0, 0 | 2520 × 1080 | 120 Hz | 是 |
| 右屏 | 2520, 0 | 660 × 1080 | 120 Hz | 否 |
| 还原后唯一物理屏 | 0, 0 | 3840 × 1080 | 120 Hz | 是 |

锁定时鼠标矩形为 (0, 0, 2520, 1080)，解锁后为 (−660, 0, 3840, 1080)，再次锁定恢复第一个矩形。四个数依次代表左、上、宽、高。

## 先前本机后端测试

以下记录来自同一台机器的后端开发阶段。不能据此推断原版后端或任意游戏的表现。

- 两种中屏分别为 2520 × 1080 和 1920 × 1080。两次都验证左右越界、释放、重新锁定和退出。锁定后最右可达横坐标分别为 2519 和 1919。
- 已打开窗口和最小化窗口在测试中均能回到中屏，鼠标切换和 Alt + Tab 通过。
- 动态色条测试中，优化前连续采样段约 61～62 fps，调整合成器计时请求后连续三个 2 秒采样段约 113.5～117 fps。合成输出约 120 fps，图形设备最大排队帧数回读为 1。采集帧率受画面变化影响，静止桌面可能接近零。

## 如何复测

1. 保存工作，关闭其他分屏控制器，记录原屏幕位置与刷新率。确认已具备兼容驱动和合成器。
2. 运行预览自检，参照 README。打开完整面板，选择 21:9，核对左右 660、中间 2520。
3. 首次应用不保留，确认自动恢复。再次应用并保留，核对 Windows 显示设置、主屏和实际窗口位置。
4. 在支持锁定的后端上切换 F9 组合键，检查左右边界。按 F8 组合键后核对只剩原物理屏。
5. 对 16:9 重复上述操作。遇到任何异常应先恢复单屏并记录复现步骤。

**未覆盖**　未实测具体游戏、反作弊兼容性、独占全屏、端到端输入延迟、HDR、VRR、休眠唤醒、其他显卡或其他分辨率。中文面板的 16:9 与 2560 预设完成几何检查，未对这两个预设重复全部实机流程。没有验证全新电脑的后端安装。
