$ErrorActionPreference = 'Stop'
$project = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) { throw 'The Windows .NET Framework C# compiler was not found. Run the Unity EditMode tests instead.' }
$outputDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ('GiantMomentCoreTests-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $outputDirectory | Out-Null
$output = Join-Path $outputDirectory 'CoreTests.exe'
$files = @((Join-Path $project 'Assets\GiantMoment\Core\CombatRules.cs'), (Join-Path $project 'Assets\GiantMoment\Tests\EditMode\CoreChecks.cs'), (Join-Path $PSScriptRoot 'CoreTestMain.cs'))
& $csc /nologo /target:exe "/out:$output" $files
if ($LASTEXITCODE -ne 0) { throw 'Core test compilation failed.' }
& $output
if ($LASTEXITCODE -ne 0) { throw 'Core rule checks failed.' }
Write-Output 'Only pure C# rules were compiled and tested. Unity runtime, rendering, packages and XR are NOT verified by this command.'
