# 1.1.1 → 1.2.0 增量升级 / Incremental upgrade

1.1.0 请改用 -From110。For a 1.1.0 source tree, substitute -From110.

仅适用于已经应用 1.1.1 改动的源码副本。先备份，在 VS 2022 开发人员 PowerShell 运行下列命令。若使用全新上游源码，请跳至下方完整流程。

Use this only on a backup copy of a source tree patched for 1.1.1. Run in a VS 2022 Developer PowerShell. For a clean upstream checkout use the full procedure below.

~~~powershell
pwsh -File ./Apply-BackendChanges.ps1 -Source ./engine -From111 -CheckOnly
pwsh -File ./Apply-BackendChanges.ps1 -Source ./engine -From111
pwsh -File ./Apply-BackendChanges.ps1 -Source ./engine -CheckOnly
$env:CL = "/utf-8"
msbuild ./engine/compositor/dscomp.vcxproj /p:Configuration=Release /p:Platform=x64
~~~

确认全量检查显示 0 个待改文件。复位并退出屏鸢，备份原 dscomp.exe，再用 engine/compositor/build/x64/Release/dscomp.exe 替换。保留原驱动和 DesktopSplitter.dll。

Confirm that the full check reports zero pending changes. Reset and exit PaneKiteX, back up dscomp.exe and replace it with engine/compositor/build/x64/Release/dscomp.exe. Keep the existing driver and DesktopSplitter.dll.

# 定制后端 / Backend changes

## 简体中文

仅在单独的干净源码副本中运行。需要 PowerShell 7.2+、[上游构建工具](https://github.com/swiiftex/DesktopSplitter/blob/25043a827138b48b6a09f06ead40ba340af60c82/docs/BUILDING.md)及自己有权使用的上游代码。先核对发行包 SHA256SUMS.txt。脚本检查全部输入及预期输出的 SHA-256，规范化换行后比较，通过后才修改 13 个文件。它不会安装驱动或修改系统配置。

## English

Use a separate clean checkout you have permission to modify. Install PowerShell 7.2+ and the [upstream build prerequisites](https://github.com/swiiftex/DesktopSplitter/blob/25043a827138b48b6a09f06ead40ba340af60c82/docs/BUILDING.md). Verify the release archive against SHA256SUMS.txt. The script checks normalized input and output hashes before writing 13 files. It does not install drivers or change system settings.

~~~powershell
git clone https://github.com/swiiftex/DesktopSplitter.git engine
git -C engine checkout --detach 25043a827138b48b6a09f06ead40ba340af60c82
pwsh -File ./Apply-BackendChanges.ps1 -Source ./engine -CheckOnly
pwsh -File ./Apply-BackendChanges.ps1 -Source ./engine

$env:CL = "/utf-8"
pwsh -File ./engine/build.ps1 -Configuration Release -NoVersionBump
~~~

在 VS 2022 开发人员终端运行。先复位并退出屏鸢，备份原目录。将构建生成的 DesktopSplitter.dll 和 dscomp.exe 更新到已有兼容后端目录，保留原运行时文件并解压 Panel 包。首次应用后确认鼠标位置和显示效果。异常时按 Ctrl + Alt + F8 单屏复位，退出后还原备份。

Run in a VS 2022 Developer shell. Reset and exit PaneKiteX, back up the installation, then replace DesktopSplitter.dll and dscomp.exe in the compatible engine folder with the build outputs. Keep the runtime files and extract the Panel archive there. Check the layout before confirming. Use Ctrl + Alt + F8 to revert, exit and restore the backup if needed.
