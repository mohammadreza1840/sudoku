param([switch]$Stop)
$ErrorActionPreference = 'Stop'
$runtimeDir = Join-Path $env:LOCALAPPDATA 'SudokuDesktopInput'
$stateFile = Join-Path $runtimeDir 'bridge.json'
if (Test-Path -LiteralPath $stateFile) {
    $state = Get-Content -LiteralPath $stateFile -Raw | ConvertFrom-Json
    $existing = Get-Process -Id $state.BridgePid -ErrorAction SilentlyContinue
    if ($existing -and $existing.Path -eq $state.Executable) {
        if ($Stop) {
            $stopEvent = [System.Threading.EventWaitHandle]::OpenExisting('Local\SudokuMiddleClick-Stop-' + $state.PlayerPid)
            try { $stopEvent.Set() | Out-Null } finally { $stopEvent.Dispose() }
            if (-not $existing.WaitForExit(5000)) { throw 'The bridge did not exit after the stop request.' }
            Write-Output "Stopped Sudoku middle-click bridge: $($existing.Id)"
            return
        }
        $existingPlayer = Get-Process -Id $state.PlayerPid -ErrorAction SilentlyContinue
        if ($existingPlayer) {
            Write-Output "Sudoku middle-click bridge is already running: $($existing.Id)"
            return
        }
        throw 'The previous bridge is shutting down; run this command again after it exits.'
    }
}
if ($Stop) { Write-Output 'Sudoku middle-click bridge is not running.'; return }

$sourceProject = Split-Path $PSScriptRoot -Parent
$sourceFile = Join-Path $sourceProject 'index.html'
$players = @(Get-CimInstance Win32_Process | Where-Object {
    $_.Name -eq 'Lively.Player.WebView2.exe' -and $_.CommandLine.Contains($sourceFile)
})
if ($players.Count -ne 1) { throw 'Expected exactly one running player for this Sudoku HTML file.' }
$livelyData = Split-Path (Split-Path (Split-Path $sourceProject -Parent) -Parent) -Parent
$layout = Get-Content -LiteralPath (Join-Path $livelyData 'WallpaperLayout.json') -Raw | ConvertFrom-Json
$target = @($layout | Where-Object {
    $_.LivelyScreen.Index -eq 1 -and $_.LivelyInfoPath -like '*\wallpapers\sudoku' -and
    $players[0].CommandLine.Contains($_.LivelyScreen.DeviceId)
})
if ($target.Count -ne 1) { throw 'Sudoku must be running on monitor 1 before starting the bridge.' }

New-Item -ItemType Directory -Path $runtimeDir -Force | Out-Null
$outputDir = Join-Path $runtimeDir 'bin'
$artifactsDir = Join-Path $runtimeDir 'artifacts'
dotnet build (Join-Path $PSScriptRoot 'SudokuMiddleClick.csproj') --configuration Release --output $outputDir --artifacts-path $artifactsDir --nologo
if ($LASTEXITCODE -ne 0) { throw 'Building the Sudoku middle-click bridge failed.' }
$executable = Join-Path $outputDir 'SudokuMiddleClick.exe'
$logFile = Join-Path $runtimeDir 'bridge.log'
$bridge = Start-Process -FilePath $executable -ArgumentList @($players[0].ProcessId, ('"' + $logFile + '"')) -PassThru
[pscustomobject]@{ BridgePid=$bridge.Id; PlayerPid=$players[0].ProcessId; Executable=$executable; Log=$logFile } |
    ConvertTo-Json | Set-Content -LiteralPath $stateFile -Encoding UTF8
Start-Sleep -Milliseconds 700
$bridge.Refresh()
if ($bridge.HasExited) { throw 'The Sudoku middle-click bridge exited; inspect bridge.log and Windows application events.' }
Write-Output "Sudoku middle-click bridge running: $($bridge.Id); player: $($players[0].ProcessId)"
Write-Output "Log: $logFile"
if (Test-Path -LiteralPath $logFile) { Get-Content -LiteralPath $logFile -Tail 5 }
