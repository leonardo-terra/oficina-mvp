# Mede a cobertura, exige 80% de linhas em Domain e em Application e grava docs/qualidade/cobertura.md.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
Set-Location $raiz
$saida = Join-Path $raiz 'TestResults\cobertura'
if (Test-Path $saida) { Remove-Item -Recurse -Force $saida }

$criticos = '-p:Include=[Oficina.Domain]*%2c[Oficina.Application]*'

# Domínios críticos, só com testes unitários. O limite vale para cada módulo (minimum).
dotnet test tests/Oficina.UnitTests -p:CollectCoverage=true $criticos '-p:ExcludeByFile=**/*.g.cs' `
    -p:Threshold=80 -p:ThresholdType=line -p:ThresholdStat=minimum `
    -p:CoverletOutputFormat=cobertura "-p:CoverletOutput=$saida\unit.cobertura.xml"
if ($LASTEXITCODE -ne 0) { throw 'Testes unitários falharam ou a cobertura ficou abaixo de 80%.' }

# Testes de integração (exigem Docker), apenas informativo.
dotnet test tests/Oficina.IntegrationTests --collect:"XPlat Code Coverage" --results-directory "$saida\integracao"
if ($LASTEXITCODE -ne 0) { throw 'Testes de integração falharam.' }

dotnet tool restore
$filtros = '-assemblyfilters:+Oficina.*;-Oficina.*Tests', '-filefilters:-*.g.cs;-*Migrations*'
dotnet reportgenerator "-reports:$saida\unit.cobertura.xml" "-targetdir:$saida\unitarios" `
    '-reporttypes:MarkdownSummaryGithub;Html' @filtros
dotnet reportgenerator "-reports:$saida\unit.cobertura.xml;$saida\integracao\*\coverage.cobertura.xml" `
    "-targetdir:$saida\total" '-reporttypes:MarkdownSummaryGithub;Html' @filtros
if ($LASTEXITCODE -ne 0) { throw 'Falha ao gerar o relatório.' }

$commit = (git rev-parse --short HEAD)
$destino = Join-Path $raiz 'docs\qualidade\cobertura.md'
New-Item -ItemType Directory -Force (Split-Path $destino) | Out-Null
$texto = @(
    '# Cobertura de testes', '',
    "Gerado por ``scripts/cobertura.ps1`` sobre o commit ``$commit``.", '',
    'Os **domínios críticos** são `Oficina.Domain` e `Oficina.Application`. O build falha se qualquer um',
    'deles ficar abaixo de 80% de linhas, medidos apenas pelos testes unitários.', '',
    '## Domínios críticos (testes unitários)', '',
    (Get-Content -Raw -Encoding utf8 "$saida\unitarios\SummaryGithub.md"), '',
    '## Solução inteira (unitários e integração)', '',
    (Get-Content -Raw -Encoding utf8 "$saida\total\SummaryGithub.md")
)
[IO.File]::WriteAllLines($destino, [string[]]$texto)
Write-Host "Relatório: $destino (HTML em $saida)"
