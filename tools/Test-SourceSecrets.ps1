# Run from the repository root. Report locations without printing credential values.
$ErrorActionPreference = 'Stop'
$patterns = @(
    '-----BEGIN (?:[A-Z0-9]+ )*PRIVATE KEY-----'
    '\b(?:gh[pousr]_[A-Za-z0-9]{30,}|github_pat_[A-Za-z0-9_]{30,})\b'
    '\b(?:AKIA|ASIA)[A-Z0-9]{16}\b'
    '\bsk-(?:proj-|svcacct-)?[A-Za-z0-9_-]{20,}\b'
    '(?i)["'']?(?:password|client[_-]?secret|api[_-]?key|access[_-]?token)["'']?\s*[:=]\s*["''][^"''\s]{16,}["'']'
)
$paths = git -c core.quotePath=false ls-files --cached --others --exclude-standard -- .github src tests tools .gitignore global.json Directory.Build.props Directory.Packages.props ProjectOS.sln docs/dev/DEVELOPMENT.md docs/dev/reports/T002.md
if ($LASTEXITCODE -ne 0) { throw 'Could not enumerate source files.' }

$findings = @(foreach ($path in ($paths | Sort-Object -Unique)) {
    if ($path -eq 'tools/Test-SourceSecrets.ps1' -or !(Test-Path -LiteralPath $path -PathType Leaf)) { continue }
    Select-String -LiteralPath $path -Pattern $patterns | ForEach-Object {
        Write-Output ("${path}:$($_.LineNumber)")
    }
})
if ($findings.Count -gt 0) {
    throw ("Potential hard-coded credentials at " + ($findings -join ', '))
}
Write-Output 'No matches for the configured secret patterns.'
