param([string]$UnityPath)
$ErrorActionPreference = 'Stop'
$project = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if (-not $UnityPath) {
    foreach ($candidate in @('D:\Unity\6000.6.12f1\Editor\Unity.exe','C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe')) {
        if (Test-Path -LiteralPath $candidate) { $UnityPath = $candidate; break }
    }
}
if (-not $UnityPath -or -not (Test-Path -LiteralPath $UnityPath)) { throw 'Install Unity 6000.6.12f1 in Unity Hub, then pass -UnityPath with the full path to Editor\Unity.exe. This script does not download or install software.' }
# This is an interactive editor intentionally opened for the user.
Start-Process -FilePath $UnityPath -ArgumentList @('-projectPath', ('"' + $project + '"'))

