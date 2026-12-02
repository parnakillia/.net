$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $args" }
}
Run-Dotnet tool restore
Set-Location (Join-Path $PSScriptRoot 'Library')
Run-Dotnet restore
Run-Dotnet build
if (-not (Get-ChildItem -Path Migrations -Filter '*_Init.cs' -ErrorAction SilentlyContinue)) {
    Run-Dotnet ef migrations add Init
}
Run-Dotnet ef database update
Run-Dotnet ef migrations list
Write-Host 'LR03: database setup complete.'
