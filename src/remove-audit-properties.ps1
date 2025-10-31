# Script para remover propriedades de auditoria dos handlers
# Executa substituições em massa para remover referências a IsDeleted, CreatedBy, CreatedAt, UpdatedAt

Write-Host "Removendo propriedades de auditoria dos handlers..." -ForegroundColor Green

# Lista de arquivos para processar
$files = Get-ChildItem -Path "Pulse8.Application" -Recurse -Filter "*.cs" | Where-Object { $_.Name -like "*Handler.cs" }

foreach ($file in $files) {
    Write-Host "Processando: $($file.FullName)" -ForegroundColor Yellow
    
    $content = Get-Content $file.FullName -Raw
    
    # Remover verificações de IsDeleted
    $content = $content -replace '&& !\w+\.IsDeleted', ''
    $content = $content -replace '&& !\w+\.IsDeleted', ''
    $content = $content -replace '\.IsDeleted', ''
    
    # Remover atribuições de CreatedBy
    $content = $content -replace '\.CreatedBy = [^;]+;', ''
    $content = $content -replace 'CreatedBy = [^;]+;', ''
    
    # Remover atribuições de CreatedAt
    $content = $content -replace '\.CreatedAt = [^;]+;', ''
    $content = $content -replace 'CreatedAt = [^;]+;', ''
    
    # Remover atribuições de UpdatedAt
    $content = $content -replace '\.UpdatedAt = [^;]+;', ''
    $content = $content -replace 'UpdatedAt = [^;]+;', ''
    
    # Remover atribuições de UpdatedBy
    $content = $content -replace '\.UpdatedBy = [^;]+;', ''
    $content = $content -replace 'UpdatedBy = [^;]+;', ''
    
    # Remover linhas vazias extras
    $content = $content -replace '\r?\n\s*\r?\n\s*\r?\n', "`r`n`r`n"
    
    Set-Content $file.FullName -Value $content -NoNewline
}

Write-Host "Propriedades de auditoria removidas com sucesso!" -ForegroundColor Green
