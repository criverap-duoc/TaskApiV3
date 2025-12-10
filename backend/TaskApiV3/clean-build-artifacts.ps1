# Clean build artifacts for TaskApiV3 backend
# Usage: run from PowerShell in the repo root or in this directory

Param()

$paths = @(
    "$PSScriptRoot\..\TaskApiV3\bin",
    "$PSScriptRoot\..\TaskApiV3\obj"
)

foreach ($p in $paths) {
    if (Test-Path $p) {
        Write-Host "Removing: $p"
        Remove-Item $p -Recurse -Force -ErrorAction SilentlyContinue
    }
    else {
        Write-Host "Not found: $p"
    }
}

Write-Host "Clean complete. You can now run `dotnet build TaskApiV3.sln` in this folder."
