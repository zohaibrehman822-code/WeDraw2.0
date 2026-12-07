$Root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $Root

Write-Host "============================================================"
Write-Host " AI PROJECT MEMORY - HOT CONTEXT"
Write-Host "============================================================"

function Show-FileSection($Title, $Path) {
    Write-Host ""
    Write-Host "--- $Title ---"
    if (Test-Path $Path) {
        Get-Content $Path
    } else {
        Write-Host "Missing: $Path"
    }
}

Show-FileSection "STATE" ".ai/STATE.md"
Show-FileSection "TASK" ".ai/TASK.md"

Write-Host ""
$insideGit = git rev-parse --is-inside-work-tree 2>$null
if ($LASTEXITCODE -eq 0) {
    Write-Host "--- GIT STATUS ---"
    git status --short
    Write-Host ""
    Write-Host "--- RECENT COMMITS ---"
    git log --oneline -8
} else {
    Write-Host "--- GIT ---"
    Write-Host "Not a Git repository."
}
