$ErrorActionPreference = 'Stop'

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..')
$firmwareRoot = Join-Path $repoRoot 'firmware\esp32'

$env:IDF_TOOLS_PATH = 'C:\Users\UITAEK\Espressif\tools'
$env:Path = 'C:\Users\UITAEK\AppData\Local\Programs\Python\Python312;C:\Users\UITAEK\AppData\Local\Programs\Python\Python312\Scripts;' + $env:Path

. 'C:\Users\UITAEK\Espressif\esp-idf-v5.5\export.ps1'

Push-Location $firmwareRoot
try {
    idf.py build
}
finally {
    Pop-Location
}
