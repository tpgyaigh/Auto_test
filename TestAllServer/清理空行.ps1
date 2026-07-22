# Clean empty lines in C# files
# This script automatically detects its own directory and removes ALL empty lines from .cs files recursively

# Get the directory where this script is located
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$projectPath = $scriptDir
$fileCount = 0
$totalLineRemoved = 0

Write-Host "========================================"
Write-Host "C# File Empty Line Remover"
Write-Host "Remove ALL empty lines"
Write-Host "========================================"
Write-Host "Working directory: $projectPath"
Write-Host ""

Get-ChildItem -Path $projectPath -Filter "*.cs" -Recurse | ForEach-Object {
    $filePath = $_.FullName
    $content = Get-Content $filePath -Raw -Encoding UTF8
    $originalLines = ($content -split "`n").Count
    
    # Remove ALL empty lines
    $cleaned = $content -replace '(\r?\n\s*)+\r?\n', "`r`n"
    
    if ($content -ne $cleaned) {
        [System.IO.File]::WriteAllText($filePath, $cleaned, [System.Text.Encoding]::UTF8)
        $newLines = ($cleaned -split "`n").Count
        $removed = $originalLines - $newLines
        $totalLineRemoved += $removed
        Write-Host "[OK] $($_.Name) (-$removed lines)"
        $fileCount++
    }
}

Write-Host ""
Write-Host "========================================"
Write-Host "Summary"
Write-Host "========================================"
Write-Host "Total files cleaned: $fileCount"
Write-Host "Total lines removed: $totalLineRemoved"
Write-Host "========================================"
