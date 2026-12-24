
$ErrorActionPreference = 'Stop'

$workflow = ".github/workflows/studio-pc-11.yml"

if (!(Test-Path $workflow)) {
    throw "Falta el workflow original: $workflow"
}

if (!(Test-Path "publish/DiciembreStudio.exe")) {
    throw "Falta DiciembreStudio.exe. No se puede crear el instalador."
}

$lines = Get-Content $workflow -Encoding UTF8

$a = 0..($lines.Length-1) |
    Where-Object {
        $lines[$_].Trim() -eq "- name: Crear instalador PC 1.1"
    } | Select-Object -First 1

$b = 0..($lines.Length-1) |
    Where-Object {
        $lines[$_].Trim() -eq "- name: Subir instalador PC 1.1"
    } | Select-Object -First 1

if ($null -eq $a -or $null -eq $b -or $b -le $a+3) {
    throw "No se encontraron correctamente los pasos del instalador original."
}

$script = (
    $lines[($a+3)..($b-1)] |
    ForEach-Object {
        $_ -replace '^ {10}', ''
    }
) -join "`n"

$script = $script.Replace("1.1","1.7.4.9")

New-Item -ItemType Directory -Force installer | Out-Null

$block = [scriptblock]::Create($script)

& $block

if ($LASTEXITCODE -ne 0) {
    throw "Error al ejecutar Inno Setup: $LASTEXITCODE"
}

$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"

if (!(Test-Path $iscc)) {
    throw "No se encuentra Inno Setup."
}

$installer = Get-ChildItem installer -Filter "*.exe" -File

if (!$installer -or $installer.Count -eq 0) {
    throw "No se genero el instalador."
}

Write-Host "INSTALADOR 1.7.4.9 GENERADO CORRECTAMENTE"
$installer | ForEach-Object {
    Write-Host $_.FullName
    Write-Host "Tamano: $($_.Length) bytes"
}
 
