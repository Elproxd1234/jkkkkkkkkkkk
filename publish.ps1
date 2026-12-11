$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'IgnisOptimizer.csproj'
$publishDir = Join-Path $PSScriptRoot 'dist'

Write-Host 'Ignis Optimizer - publicación Release x64' -ForegroundColor Cyan
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'No se encontró dotnet. Instala el SDK de .NET 8 desde https://dotnet.microsoft.com/download/dotnet/8.0 y vuelve a ejecutar publish.ps1.'
}

if (Test-Path $publishDir) {
    Remove-Item $publishDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publishDir | Out-Null

dotnet publish $project `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:PublishTrimmed=false `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $publishDir

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish terminó con código $LASTEXITCODE"
}

Write-Host "\nListo: $publishDir\IgnisOptimizer.exe" -ForegroundColor Green
