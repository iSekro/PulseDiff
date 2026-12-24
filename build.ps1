$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force bin,docs | Out-Null
& $csc /nologo /codepage:65001 /optimize+ /target:winexe /out:bin\PulseDiff.exe Meter.cs Dashboard.cs
if ($LASTEXITCODE) { throw 'Build failed' }
& $csc /nologo /codepage:65001 /out:bin\Tests.exe Meter.cs Tests.cs
if ($LASTEXITCODE) { throw 'Test build failed' }
& .\bin\Tests.exe
if ($LASTEXITCODE) { throw 'Tests failed' }
