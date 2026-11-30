# Regenera as evidências da análise de vulnerabilidades em docs/seguranca/evidencias.
# Pré-requisito: .env preenchido e o ambiente no ar (docker compose up --build -d).
# O OWASP ZAP faz varredura ativa e grava dados no banco local; recrie o volume depois, se quiser.
$ErrorActionPreference = 'Stop'
# As ferramentas escrevem em UTF-8; sem isto o PowerShell 5.1 corrompe os acentos.
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$raiz = Split-Path -Parent $PSScriptRoot
Set-Location $raiz
$evidencias = Join-Path $raiz 'docs\seguranca\evidencias'
$temp = Join-Path $raiz 'TestResults\seguranca'
if (Test-Path $temp) { Remove-Item -Recurse -Force $temp }
New-Item -ItemType Directory -Force $evidencias, "$temp\fonte", "$temp\zap" | Out-Null

# Imagens oficiais fixadas por digest. Antes de atualizar, leia os avisos de segurança de cada projeto
# (releases do Trivy foram comprometidas em março de 2026: GHSA-69fq-xp46-6x23).
$trivy = 'aquasec/trivy@sha256:8f6bb947dbc528902e11f2f5be52f7b519f6a39d5d148f41166f2040499768fb'          # 0.76.2
$gitleaks = 'ghcr.io/gitleaks/gitleaks@sha256:c00b6bd0aeb3071cbcb79009cb16a60dd9e0a7c60e2be9ab65d25e6bc8abbb7f' # v8.30.1
$zap = 'ghcr.io/zaproxy/zaproxy@sha256:d0fa70b1d435b883ed66ab97f8b50a5406dc75e9fbaeef80a8884293c8f9437c'       # 2.17.1

function Save-Evidencia([string]$nome, $linhas) {
    [IO.File]::WriteAllLines((Join-Path $evidencias $nome), [string[]]$linhas)
}

Write-Host '== 1/4 Dependências NuGet'
$saida = dotnet list package --vulnerable --include-transitive
if ($LASTEXITCODE -ne 0) { throw 'dotnet list package falhou.' }
Save-Evidencia 'dotnet-dependencias.txt' ($saida | ForEach-Object { $_.Replace($raiz, '.') })

Write-Host '== 2/4 Trivy (imagem e código versionado)'
# A imagem é entregue como arquivo: o scanner não recebe o socket do Docker.
docker save -o "$temp\imagem.tar" oficina-api
if ($LASTEXITCODE -ne 0) { throw 'Imagem oficina-api não encontrada. Rode docker compose build.' }
# Apenas o que está no git: o .env local fica de fora.
git archive --format=zip -o "$temp\fonte.zip" HEAD
if ($LASTEXITCODE -ne 0) { throw 'git archive falhou.' }
Expand-Archive -Path "$temp\fonte.zip" -DestinationPath "$temp\fonte" -Force
if (-not (Test-Path "$temp\fonte\Dockerfile")) { throw 'A cópia do código para análise está vazia.' }

$saida = docker run --rm -v oficina-trivy-cache:/root/.cache -v "${temp}:/alvo:ro" $trivy image `
    --input /alvo/imagem.tar --scanners vuln,secret --no-progress --quiet
if ($LASTEXITCODE -ne 0) { throw 'Trivy (imagem) falhou.' }
Save-Evidencia 'trivy-imagem.txt' $saida

$saida = docker run --rm -v oficina-trivy-cache:/root/.cache -v "${temp}\fonte:/alvo:ro" $trivy fs `
    --scanners vuln,secret,misconfig --no-progress --quiet /alvo
if ($LASTEXITCODE -ne 0) { throw 'Trivy (código) falhou.' }
Save-Evidencia 'trivy-repositorio.txt' $saida

Write-Host '== 3/4 Gitleaks (todo o histórico)'
docker run --rm -v "${raiz}:/repo:ro" -v "${temp}:/saida:rw" $gitleaks git /repo --redact `
    --no-banner --no-color --report-format json --report-path /saida/gitleaks.json --exit-code 0
if ($LASTEXITCODE -ne 0) { throw 'Gitleaks falhou.' }
Copy-Item "$temp\gitleaks.json" "$evidencias\gitleaks.json" -Force

Write-Host '== 4/4 OWASP ZAP (varredura ativa autenticada da API)'
$config = @{}
Get-Content "$raiz\.env" | Where-Object { $_ -match '^[A-Z_]+=' } | ForEach-Object {
    $chave, $valor = $_ -split '=', 2
    $config[$chave] = $valor
}
$corpo = @{ email = $config.ADMIN_EMAIL; senha = $config.ADMIN_SENHA } | ConvertTo-Json
$login = Invoke-RestMethod -Method Post -Uri 'http://localhost:8080/api/auth/login' `
    -ContentType 'application/json' -Body $corpo
# O token vai por variável de ambiente, para não aparecer na linha de comando nem nos relatórios.
$env:ZAP_AUTH_HEADER_VALUE = "Bearer $($login.token)"
try {
    docker run --rm --network oficina_default -e ZAP_AUTH_HEADER_VALUE -v "${temp}\zap:/zap/wrk:rw" $zap `
        zap-api-scan.py -t http://api:8080/swagger/v1/swagger.json -f openapi -w zap.md -J zap.json -I |
        Tee-Object -Variable saida | Out-Null
    # 0 = sem falhas; 1 = há falhas; 2 = há avisos; 3 = a varredura não rodou.
    if ($LASTEXITCODE -ge 3) { throw 'ZAP não conseguiu executar a varredura.' }
}
finally {
    Remove-Item Env:ZAP_AUTH_HEADER_VALUE
}
Save-Evidencia 'zap-console.txt' $saida
Copy-Item "$temp\zap\zap.md" "$evidencias\zap-relatorio.md" -Force

Write-Host "Evidências em $evidencias (commit analisado: $(git rev-parse --short HEAD))."
