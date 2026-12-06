param(
    [string]$Output = (Join-Path (Split-Path $PSScriptRoot -Parent) 'build\键盘小黑猫.exe')
)
$ErrorActionPreference = 'Stop'
. (Join-Path (Split-Path $PSScriptRoot -Parent) 'toolchain.ps1')

$framework = Get-KeycatFrameworkDirectory
$outputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
[void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($outputPath))
$references = foreach ($name in 'PresentationCore', 'PresentationFramework', 'WindowsBase', 'UIAutomationClient', 'UIAutomationTypes') {
    '/reference:' + (Join-Path $framework "WPF\$name.dll")
}
$commitSha = ''
if (-not [string]::IsNullOrWhiteSpace($env:GITHUB_SHA) -and $env:GITHUB_SHA.Length -ge 7) {
    $commitSha = $env:GITHUB_SHA.Substring(0, 7).ToLowerInvariant()
} else {
    try {
        $gitSha = (git -C (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) rev-parse --short=7 HEAD 2>$null)
        if ($LASTEXITCODE -eq 0 -and -not [string]::IsNullOrWhiteSpace($gitSha)) {
            $commitSha = $gitSha.Trim().ToLowerInvariant()
        }
    } catch { }
}
if ($commitSha -notmatch '^[0-9a-f]{7}$') { $commitSha = 'dev' }
$genFile = Join-Path $PSScriptRoot 'BuildInfo.generated.cs'
try {
    [IO.File]::WriteAllText(
        $genFile,
        "internal static partial class BuildInfo { static partial void GetInjectedCommitSha(ref string sha) { sha = `"$commitSha`"; } }`r`n",
        (New-Object System.Text.UTF8Encoding($false))
    )
    $sources = (Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' -File | Sort-Object Name).FullName
    & (Join-Path $framework 'csc.exe') /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /utf8output /reference:System.Xaml.dll /reference:Accessibility.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll `
        ('/win32manifest:' + (Join-Path $PSScriptRoot 'desktop.manifest')) `
        ('/win32icon:' + (Join-Path $PSScriptRoot 'cat.ico')) ('/out:' + $outputPath) @references @sources
    if ($LASTEXITCODE -ne 0) { throw "Application build failed ($LASTEXITCODE)." }
} finally {
    if (Test-Path -LiteralPath $genFile) { Remove-Item -LiteralPath $genFile -Force -ErrorAction SilentlyContinue }
}
Get-Item -LiteralPath $outputPath
