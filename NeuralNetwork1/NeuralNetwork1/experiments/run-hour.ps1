# Драйвер часового сбора данных: сегменты планов выполняются по очереди,
# результаты каждого пишутся в experiments\results\<сегмент>.csv,
# ход работы – в experiments\results\run-hour.log.
#
# Пример запуска:
#   pwsh -File run-hour.ps1 -Minutes 52
param(
    [int] $Minutes = 52,
    [string] $Exe = (Join-Path $PSScriptRoot "..\bin\Debug\NeuralNetwork1.exe"),
    [string] $Results = (Join-Path $PSScriptRoot "results")
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $Exe)) {
    throw "Не найден NeuralNetwork1.exe: $Exe (сначала соберите проект)"
}

$deadline = (Get-Date).AddMinutes($Minutes)
New-Item -ItemType Directory -Force -Path $Results | Out-Null
$log = Join-Path $Results 'run-hour.log'

function Write-Log([string] $text) {
    $text | Out-File -LiteralPath $log -Append -Encoding utf8
}

"=== старт $(Get-Date -Format s), лимит $Minutes мин ===" | Out-File -LiteralPath $log -Encoding utf8
Write-Log "exe: $Exe"

$total = [System.Diagnostics.Stopwatch]::StartNew()

foreach ($plan in Get-ChildItem -LiteralPath $PSScriptRoot -Filter 'segment*.ini' | Sort-Object Name) {
    if ((Get-Date) -gt $deadline) {
        Write-Log "пропущен по лимиту времени: $($plan.Name)"
        continue
    }

    $segment = [System.IO.Path]::GetFileNameWithoutExtension($plan.Name)
    $out = Join-Path $Results "$segment.csv"
    $console = Join-Path $Results "$segment.console.txt"
    $started = Get-Date
    Write-Log "--- $segment старт $(Get-Date -Format T) ---"

    $process = Start-Process -FilePath $Exe -NoNewWindow -Wait -PassThru `
        -ArgumentList @('--experiments', '--plan', $plan.FullName, '--out', $out) `
        -RedirectStandardOutput $console

    $rows = if (Test-Path -LiteralPath $out) { (Get-Content -LiteralPath $out).Count - 1 } else { -1 }
    $spent = [math]::Round(((Get-Date) - $started).TotalMinutes, 1)
    Write-Log "--- $segment готово $(Get-Date -Format T): exit=$($process.ExitCode), строк=$rows, прошло $spent мин ---"
}

$total.Stop()
Write-Log "=== финиш $(Get-Date -Format s), всего $([math]::Round($total.Elapsed.TotalMinutes,1)) мин ==="
