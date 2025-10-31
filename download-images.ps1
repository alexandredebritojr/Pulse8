# Script para baixar imagens Docker manualmente
# Execute este script se o docker-compose não conseguir baixar as imagens

Write-Host "📥 Baixando imagens Docker manualmente..." -ForegroundColor Green

# Lista de imagens necessárias
$images = @(
    "postgres:15-alpine",
    "dpage/pgadmin4:latest"
)

foreach ($image in $images) {
    Write-Host "⬇️ Baixando $image..." -ForegroundColor Yellow
    
    # Tentar diferentes estratégias de download
    $strategies = @(
        "docker pull $image",
        "docker pull --platform linux/amd64 $image",
        "docker pull --disable-content-trust $image"
    )
    
    $success = $false
    foreach ($strategy in $strategies) {
        Write-Host "   Tentando: $strategy" -ForegroundColor Gray
        try {
            Invoke-Expression $strategy
            if ($LASTEXITCODE -eq 0) {
                Write-Host "   ✅ Sucesso!" -ForegroundColor Green
                $success = $true
                break
            }
        } catch {
            Write-Host "   ❌ Falhou" -ForegroundColor Red
        }
    }
    
    if (-not $success) {
        Write-Host "❌ Não foi possível baixar $image" -ForegroundColor Red
        Write-Host "   Tente executar manualmente: docker pull $image" -ForegroundColor Yellow
    }
}

Write-Host "`n🎯 Após baixar as imagens, execute:" -ForegroundColor Cyan
Write-Host "cd C:\Users\DELL\src" -ForegroundColor White
Write-Host "docker-compose up -d" -ForegroundColor White








