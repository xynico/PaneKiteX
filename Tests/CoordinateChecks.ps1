param([Parameter(Mandatory)][string]$Source)
$ErrorActionPreference="Stop"
$text=Get-Content (Join-Path $Source compositor/src/Main.cpp) -Raw
$i=$text.IndexOf('bool MapPoint(')
$map=$text.Substring($i,$text.IndexOf('void PlacePoint(',$i)-$i)
$code=(Get-Content (Join-Path $PSScriptRoot Coordinates.cpp.in) -Raw).Replace('__MAP_FUNCTION__',$map)
$dir=New-Item -Type Directory (Join-Path $env:TEMP ([guid]::NewGuid().ToString()))
Push-Location $dir
try{
    $code | Set-Content test.cpp
    cl.exe /nologo /EHsc /std:c++17 test.cpp user32.lib
    if($LASTEXITCODE){throw "Build failed"}
    & .\test.exe
    if($LASTEXITCODE){throw "Coordinate test failed"}
}finally{Pop-Location}
