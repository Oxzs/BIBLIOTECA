param(
    [string]$Configuration = "Debug",
    [string[]]$Projects
)

# Si no se pasan proyectos, buscar todos los .csproj bajo la carpeta raíz de la solución
if (-not $Projects -or $Projects.Count -eq 0) {
    $root = Resolve-Path (Join-Path $PSScriptRoot "..")
    $Projects = Get-ChildItem -Path $root -Recurse -Filter *.csproj | Select-Object -ExpandProperty FullName | Sort-Object
}

Write-Host "Compilando solución (configuración: $Configuration)..."
foreach ($p in $Projects) {
    Write-Host ""
    Write-Host "Compilando $p ..."
    dotnet build $p -c $Configuration
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Error al compilar $p (exit code $LASTEXITCODE). Abortando."
        exit $LASTEXITCODE
    }
}
Write-Host ""
Write-Host "Compilación finalizada."
