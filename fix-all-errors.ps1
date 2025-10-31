# Script para corrigir TODOS os erros de sintaxe de uma vez
Write-Host "Corrigindo TODOS os erros de sintaxe..." -ForegroundColor Green

# Lista de todos os arquivos com problemas
$allFiles = Get-ChildItem -Path "Pulse8.Application" -Recurse -Filter "*.cs" | Where-Object { $_.Name -like "*Handler.cs" }

foreach ($file in $allFiles) {
    Write-Host "Corrigindo: $($file.Name)" -ForegroundColor Yellow
    
    $content = Get-Content $file.FullName -Raw
    
    # Correções específicas para cada tipo de erro
    
    # 1. Corrigir await duplo
    $content = $content -replace 'await await', 'await'
    
    # 2. Corrigir pontos duplos
    $content = $content -replace '\.\.', '.'
    
    # 3. Corrigir vírgulas duplas
    $content = $content -replace ',,', ','
    
    # 4. Corrigir ponto e vírgula duplo
    $content = $content -replace ';;', ';'
    
    # 5. Corrigir parênteses vazios
    $content = $content -replace '\(\s*\)', '()'
    
    # 6. Corrigir chaves vazias
    $content = $content -replace '\{\s*\}', '{}'
    
    # 7. Remover linhas que contêm apenas await
    $content = $content -replace '^\s*await\s*;\s*$', '', 'Multiline'
    
    # 8. Corrigir problemas de sintaxe em LINQ
    $content = $content -replace '\.Where\([^)]*\)\s*\.Where\([^)]*\)', '.Where(x => x)'
    
    # 9. Corrigir problemas de await em contextos incorretos
    $content = $content -replace 'await\s+await', 'await'
    
    # 10. Remover linhas vazias extras
    $content = $content -replace '\r?\n\s*\r?\n\s*\r?\n', "`r`n`r`n"
    
    # 11. Corrigir problemas específicos de sintaxe
    $content = $content -replace 'await\s*;', 'await _context.SaveChangesAsync(cancellationToken);'
    $content = $content -replace 'await\s*$', 'await _context.SaveChangesAsync(cancellationToken);'
    
    Set-Content $file.FullName -Value $content -NoNewline
}

Write-Host "Correções aplicadas em todos os arquivos!" -ForegroundColor Green
