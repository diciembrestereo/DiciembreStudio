$lines = Get-Content `
  ".github/workflows/studio-pc-11.yml" `
  -Encoding UTF8

$a = 0..($lines.Length-1) |
  Where-Object {
    $lines[$_].Trim() -eq `
      "- name: Crear instalador PC 1.1"
  } | Select-Object -First 1

$b = 0..($lines.Length-1) |
  Where-Object {
    $lines[$_].Trim() -eq `
      "- name: Subir instalador PC 1.1"
  } | Select-Object -First 1

if ($null -eq $a -or $null -eq $b) {
  throw "Instalador no encontrado"
}

$script = (
  $lines[($a+3)..($b-1)] |
  ForEach-Object {
    $_ -replace '^ {10}', ''
  }
) -join "`n"

$script=$script.Replace("1.1","1.7.4.12")

& ([scriptblock]::Create($script))

if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
