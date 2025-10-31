# Script simples para corrigir erros básicos
Write-Host "Aplicando correções simples..." -ForegroundColor Green

# Lista de todos os arquivos com problemas
$allFiles = Get-ChildItem -Path "Pulse8.Application" -Recurse -Filter "*.cs" | Where-Object { $_.Name -like "*Handler.cs" }

foreach ($file in $allFiles) {
    Write-Host "Corrigindo: $($file.Name)" -ForegroundColor Yellow
    
    $content = Get-Content $file.FullName -Raw
    
    # Correções básicas
    $content = $content -replace 'await await', 'await'
    $content = $content -replace '\.\.', '.'
    $content = $content -replace ',,', ','
    $content = $content -replace ';;', ';'
    $content = $content -replace 'await\s*;', 'await _context.SaveChangesAsync(cancellationToken);'
    
    Set-Content $file.FullName -Value $content -NoNewline
}

Write-Host "Correções aplicadas!" -ForegroundColor Green
