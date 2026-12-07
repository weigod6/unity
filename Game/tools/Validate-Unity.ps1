param(
    [string]$UnityPath='C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe',
    [switch]$Build
)
$ErrorActionPreference='Stop'
$project=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$output=[IO.Path]::GetFullPath((Join-Path $project '..\deliverables\validation'))
New-Item -ItemType Directory -Path $output -Force | Out-Null
function Invoke-Unity([string]$Name,[string]$Arguments) {
    $log=Join-Path $output "$Name.log"
    $p=Start-Process -FilePath $UnityPath -ArgumentList "-batchmode -projectPath `"$project`" -logFile `"$log`" $Arguments" -WindowStyle Hidden -PassThru
    $p.WaitForExit()
    if($p.ExitCode -ne 0){throw "Unity $Name failed ($($p.ExitCode)); inspect $log"}
}
Invoke-Unity 'editmode' "-force-d3d11 -runTests -testPlatform EditMode -testResults `"$output\editmode.xml`""
Invoke-Unity 'playmode' "-force-d3d11 -runTests -testPlatform PlayMode -testResults `"$output\playmode.xml`""
if($Build){Invoke-Unity 'build-windows' '-executeMethod GiantMoment.Editor.ProjectSetup.BuildWindows -quit -force-d3d11'}
Write-Output 'Unity validation completed. XR hardware is not tested.'
