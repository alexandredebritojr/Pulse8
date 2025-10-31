# Script para resolver problemas de conectividade do Docker
# Execute como Administrador

Write-Host "🔧 Configurando Docker para resolver problemas de conectividade..." -ForegroundColor Green

# 1. Parar o Docker Desktop
Write-Host "⏹️ Parando Docker Desktop..." -ForegroundColor Yellow
Stop-Process -Name "Docker Desktop" -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 5

# 2. Configurar DNS alternativo no Docker
Write-Host "🌐 Configurando DNS alternativo..." -ForegroundColor Yellow

# Criar diretório de configuração do Docker se não existir
$dockerConfigPath = "$env:USERPROFILE\.docker"
if (-not (Test-Path $dockerConfigPath)) {
    New-Item -ItemType Directory -Path $dockerConfigPath -Force
}

# Configurar daemon.json com mirrors alternativos
$daemonConfig = @{
    "registry-mirrors" = @(
        "https://mirror.gcr.io",
        "https://dockerhub.azk8s.cn",
        "https://reg-mirror.qiniu.com"
    )
    "dns" = @("8.8.8.8", "8.8.4.4", "1.1.1.1")
    "insecure-registries" = @("localhost:5000")
    "max-concurrent-downloads" = 3
    "max-concurrent-uploads" = 3
} | ConvertTo-Json -Depth 10

$daemonConfig | Out-File -FilePath "$dockerConfigPath\daemon.json" -Encoding UTF8

Write-Host "✅ Configuração salva em: $dockerConfigPath\daemon.json" -ForegroundColor Green

# 3. Configurar proxy se necessário (descomente se usar proxy corporativo)
# $proxyConfig = @{
#     "proxies" = @{
#         "default" = @{
#             "httpProxy" = "http://proxy.empresa.com:8080"
#             "httpsProxy" = "http://proxy.empresa.com:8080"
#             "noProxy" = "localhost,127.0.0.1"
#         }
#     }
# } | ConvertTo-Json -Depth 10
# $proxyConfig | Out-File -FilePath "$dockerConfigPath\config.json" -Encoding UTF8

# 4. Reiniciar Docker Desktop
Write-Host "🔄 Reiniciando Docker Desktop..." -ForegroundColor Yellow
Start-Process -FilePath "C:\Program Files\Docker\Docker\Docker Desktop.exe"

# Aguardar Docker inicializar
Write-Host "⏳ Aguardando Docker inicializar (30 segundos)..." -ForegroundColor Yellow
Start-Sleep -Seconds 30

# 5. Testar conectividade
Write-Host "🧪 Testando conectividade..." -ForegroundColor Yellow
try {
    $result = docker pull hello-world 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Docker funcionando corretamente!" -ForegroundColor Green
        docker rmi hello-world -f
    } else {
        Write-Host "❌ Ainda há problemas de conectividade" -ForegroundColor Red
        Write-Host "Tente as soluções manuais abaixo:" -ForegroundColor Yellow
    }
} catch {
    Write-Host "❌ Erro ao testar Docker: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n📋 Próximos passos:" -ForegroundColor Cyan
Write-Host "1. Execute: cd C:\Users\DELL\src" -ForegroundColor White
Write-Host "2. Execute: docker-compose up -d" -ForegroundColor White
Write-Host "3. Se ainda houver erro, tente: docker-compose -f docker-compose-alternative.yml up -d" -ForegroundColor White

Write-Host "`n🔧 Soluções manuais se o problema persistir:" -ForegroundColor Yellow
Write-Host "• Verifique se há proxy corporativo bloqueando" -ForegroundColor White
Write-Host "• Configure DNS público (8.8.8.8, 1.1.1.1)" -ForegroundColor White
Write-Host "• Desative temporariamente antivírus/firewall" -ForegroundColor White
Write-Host "• Reinicie o roteador/modem" -ForegroundColor White








