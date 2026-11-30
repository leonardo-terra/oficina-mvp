# Copia os valores do .env para o "user-secrets" do .NET, usado quando a API roda fora do Docker.
# Os segredos ficam no seu perfil do Windows (%APPDATA%\Microsoft\UserSecrets), fora do repositório.
# Rode uma vez, e de novo sempre que mudar o .env.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$arquivo = Join-Path $raiz '.env'
if (-not (Test-Path $arquivo)) { throw 'Crie o arquivo .env a partir do .env.example e preencha os valores.' }

# 1. Lê o .env no formato NOME=valor, ignorando comentários.
$env_ = @{}
Get-Content $arquivo -Encoding UTF8 | Where-Object { $_ -match '^[A-Z_]+=' } | ForEach-Object {
    $nome, $valor = $_ -split '=', 2
    $env_[$nome] = $valor
}
foreach ($nome in 'POSTGRES_PASSWORD', 'JWT_CHAVE', 'ADMIN_EMAIL', 'ADMIN_SENHA') {
    if (-not $env_[$nome]) { throw "A variável $nome está vazia no .env." }
}

# 2. Traduz para os nomes que a API lê. Fora do Docker, o banco é acessado por localhost:5433.
$segredos = @{
    'ConnectionStrings:Oficina' =
        "Host=localhost;Port=5433;Database=oficina;Username=oficina;Password=$($env_.POSTGRES_PASSWORD)"
    'Jwt:Chave'   = $env_.JWT_CHAVE
    'Admin:Email' = $env_.ADMIN_EMAIL
    'Admin:Senha' = $env_.ADMIN_SENHA
}

# 3. Envia como JSON pela entrada padrão, para os valores não aparecerem na linha de comando.
$OutputEncoding = New-Object System.Text.UTF8Encoding $false
$segredos | ConvertTo-Json | dotnet user-secrets set --project (Join-Path $raiz 'src\Oficina.Api') | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'Falha ao gravar os segredos.' }

Write-Host "Pronto: $($segredos.Count) segredos gravados. Agora aperte F5 no VS Code."
