# Borra ProyectoFinal y vuelve a ejecutar los scripts de esta carpeta.
# Desde la raíz del repositorio:
#   powershell -ExecutionPolicy Bypass -File .\Atlas.Database\recrear.ps1

$ErrorActionPreference = 'Stop'
$servidor = 'localhost'
$here = $PSScriptRoot
$raiz = Split-Path $here -Parent
$stl = Join-Path $raiz 'Atlas.Resources\STL Examples'

if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    throw 'No está sqlcmd.'
}

if (-not (Test-Path -LiteralPath $stl)) {
    throw "No está la carpeta de STL: $stl"
}

function Invoke-Sqlcmd {
    param([string[]]$Argumentos)
    $parametros = @('-S', $servidor, '-E', '-C', '-b', '-f', '65001') + $Argumentos
    & sqlcmd @parametros
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

Write-Host 'Eliminando ProyectoFinal...'
$borrar = @"
IF DB_ID(N'ProyectoFinal') IS NOT NULL
BEGIN
    ALTER DATABASE ProyectoFinal SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ProyectoFinal;
END
"@
Invoke-Sqlcmd -Argumentos @('-Q', $borrar)

$scripts = @(
    '01_esquema.sql',
    '02_procedimientos.sql',
    '03_usuario.sql',
    '04_datos_prueba.sql'
)

foreach ($nombre in $scripts) {
    $ruta = Join-Path $here $nombre
    Write-Host "Ejecutando $nombre"
    if ($nombre -eq '04_datos_prueba.sql') {
        Invoke-Sqlcmd -Argumentos @('-v', "Dir=`"$stl`"", '-i', $ruta)
    }
    else {
        Invoke-Sqlcmd -Argumentos @('-i', $ruta)
    }
}

Write-Host 'Base ProyectoFinal recreada.'
