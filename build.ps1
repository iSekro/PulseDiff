$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force bin | Out-Null
& $csc /nologo /optimize+ /target:winexe /out:bin\PulseDiff.exe Meter.cs Dashboard.cs
if ($LASTEXITCODE) { throw 'Build failed' }
& $csc /nologo /out:bin\Tests.exe Meter.cs Tests.cs
if ($LASTEXITCODE) { throw 'Test build failed' }
& .\bin\Tests.exe
if ($LASTEXITCODE) { throw 'Tests failed' }
