param(
    [string]$Configuration = "Release",
    [string]$OutputRoot,
    [string[]]$Projects
)

# Default OutputRoot relativo a la raíz de la solución
if (-not $OutputRoot) {
    $OutputRoot = Join-Path (Resolve-Path (Join-Path $PSScriptRoot "..")) 'publish'
}

# Si no se pasan proyectos, buscar todos los .csproj bajo la carpeta raíz (excluye carpetas "test" por convención)
if (-not $Projects -or $Projects.Count -eq 0) {
    $root = Resolve-Path (Join-Path $PSScriptRoot "..")
    $Projects = Get-ChildItem -Path $root -Recurse -Filter *.csproj |
                Where-Object { $_.FullName -notmatch '(?i)\\test(s)?\\' } |
                Select-Object -ExpandProperty FullName | Sort-Object
}

Write-Host "Publicando proyectos (configuración: $Configuration) en: $OutputRoot"
foreach ($p in $Projects) {
    $name = [System.IO.Path]::GetFileNameWithoutExtension($p)
    $out = Join-Path $OutputRoot $name
    New-Item -ItemType Directory -Force -Path $out | Out-Null
    Write-Host ""
    Write-Host "Publicando $p -> $out ..."
    dotnet publish $p -c $Configuration -o $out
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Error al publicar $p (exit code $LASTEXITCODE). Abortando."
        exit $LASTEXITCODE
    }
}
Write-Host ""
Write-Host "Publicación finalizada."
