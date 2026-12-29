param([Parameter(Mandatory)][string]$OutDir,[int]$Minutes=480)
$ErrorActionPreference="Stop"
if($Minutes -notin 1..480){throw "Invalid duration"}
$dir=(Resolve-Path -LiteralPath $OutDir).Path
$csv=Join-Path $dir "resources.csv"
$status=Join-Path $dir "observation.txt"
$clock=[Diagnostics.Stopwatch]::StartNew()
$apps=Get-Process PaneKiteX,PaneKiteGuard,dscomp
$records=0
function Write-Observation($state){
    $rows=@("运行状态  $state","累计采样  $records 轮","经过时间  $([Math]::Round($clock.Elapsed.TotalMinutes,1)) 分钟","监测进程  $PID")
    foreach($app in $apps){
        if(!$app.HasExited){
            $rows+="$($app.ProcessName)   内存 $([Math]::Round($app.WorkingSet64/1MB,1)) 兆字节   句柄 $($app.HandleCount)"
        }
    }
    $rows | Set-Content $status -Encoding utf8BOM
}
try{
    while($true){
        foreach($app in $apps){
            $app.Refresh()
            if($app.HasExited){Write-Observation "程序已退出，提前结束";return}
            [pscustomobject]@{
                time=[datetime]::Now.ToString('o');app=$app.ProcessName
                workingBytes=$app.WorkingSet64;privateBytes=$app.PrivateMemorySize64
                cpuSeconds=$app.TotalProcessorTime.TotalSeconds;handles=$app.HandleCount
                threads=$app.Threads.Count;responding=$app.Responding
            } |Export-Csv $csv -Append -NoTypeInformation
        }
        $records++
        if($clock.Elapsed.TotalMinutes -ge $Minutes){Write-Observation "采样完成，待分析";return}
        Write-Observation "采样中"
        Start-Sleep 60
    }
}catch{Write-Observation "采样中断";throw}
