#requires -Version 7.2
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Source,[switch]$CheckOnly,[switch]$From110,[switch]$From111,[switch]$From120)
$ErrorActionPreference="Stop"
function Get-SourceDigest([string]$s) {
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($s)))
}
$root=(Resolve-Path -LiteralPath $Source).Path
if(([int]$From110.IsPresent + [int]$From111.IsPresent + [int]$From120.IsPresent) -gt 1){throw "Select a single source version"}
$manifest=if($From120){"From120.json"}elseif($From111){"From111.json"}elseif($From110){"From110.json"}else{"BackendChanges.json"}
$changes=Get-Content -LiteralPath (Join-Path $PSScriptRoot $manifest) -Raw | ConvertFrom-Json
$pending=@{}
foreach($change in $changes) {
    if($change.path -notmatch '^(app|compositor)/(\w+/)*[\w.]+\.(cpp|h|cs)$'){throw "Unexpected source path"}
    $file=Join-Path $root $change.path
    $text=[IO.File]::ReadAllText($file).Replace("`r","")
    $hash=Get-SourceDigest $text
    if($hash -eq $change.after){continue}
    if($hash -ne $change.before){throw "Unrecognized source at $file. Use a clean 25043a8 checkout."}
    $lines=[Collections.Generic.List[string]]::new([string[]]$text.Split("`n"))
    for($i=$change.edits.Count-1;$i -ge 0;$i--){
        $op=$change.edits[$i]
        $lines.RemoveRange($op.at,$op.remove)
        $lines.InsertRange($op.at,[string[]]$op.insert)
    }
    $result=$lines -join "`n"
    if((Get-SourceDigest $result) -ne $change.after){throw "Output verification failed for $file"}
    $pending[$file]=$result
}
if(!$CheckOnly){
    foreach($file in $pending.Keys){[IO.File]::WriteAllText($file,$pending[$file])}
}
"Verified $($changes.Count) files. Changes required before run = $($pending.Count). CheckOnly = $CheckOnly"
