# Script mais cuidadoso para corrigir erros de sintaxe
Write-Host "Corrigindo erros de sintaxe cuidadosamente..." -ForegroundColor Green

# Lista de arquivos com problemas conhecidos
$problemFiles = @(
    "Pulse8.Application/Auth/Commands/RegisterCommandHandler.cs",
    "Pulse8.Application/Auth/Queries/GetMeQueryHandler.cs",
    "Pulse8.Application/Events/Commands/CreateEvent/CreateEventCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/CreateExpense/CreateExpenseCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/CreateRevenue/CreateRevenueCommandHandler.cs",
    "Pulse8.Application/Events/Commands/UpdateEvent/UpdateEventCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/DeleteBudget/DeleteBudgetCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/DeleteExpense/DeleteExpenseCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/UpdateBudget/UpdateBudgetCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/UpdateExpense/UpdateExpenseCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/UpdateRevenue/UpdateRevenueCommandHandler.cs",
    "Pulse8.Application/Guests/Commands/CreateGuest/CreateGuestCommandHandler.cs",
    "Pulse8.Application/Guests/Commands/DeleteGuest/DeleteGuestCommandHandler.cs",
    "Pulse8.Application/Guests/Commands/UpdateGuest/UpdateGuestCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/DeleteAsset/DeleteAssetCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/UpdateAsset/UpdateAssetCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/DeleteMarketingCampaign/DeleteMarketingCampaignCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/UpdateMarketingCampaign/UpdateMarketingCampaignCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/CreateAsset/CreateAssetCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/CreateMarketingCampaign/CreateMarketingCampaignCommandHandler.cs",
    "Pulse8.Application/Organizations/Commands/CreateOrganization/CreateOrganizationCommandHandler.cs",
    "Pulse8.Application/Organizations/Commands/DeleteOrganization/DeleteOrganizationCommandHandler.cs",
    "Pulse8.Application/Organizations/Commands/UpdateOrganization/UpdateOrganizationCommandHandler.cs",
    "Pulse8.Application/Promoters/Commands/CreatePromoter/CreatePromoterCommandHandler.cs",
    "Pulse8.Application/Promoters/Commands/DeletePromoter/DeletePromoterCommandHandler.cs",
    "Pulse8.Application/Promoters/Commands/UpdatePromoter/UpdatePromoterCommandHandler.cs",
    "Pulse8.Application/Suppliers/Commands/CreateSupplier/CreateSupplierCommandHandler.cs",
    "Pulse8.Application/Suppliers/Commands/DeleteSupplier/DeleteSupplierCommandHandler.cs",
    "Pulse8.Application/Suppliers/Commands/UpdateSupplier/UpdateSupplierCommandHandler.cs",
    "Pulse8.Application/Users/Commands/CreateUser/CreateUserCommandHandler.cs",
    "Pulse8.Application/Users/Commands/CreateUserOrganization/CreateUserOrganizationCommandHandler.cs",
    "Pulse8.Application/Users/Commands/DeleteUser/DeleteUserCommandHandler.cs",
    "Pulse8.Application/Users/Commands/UpdateUser/UpdateUserCommandHandler.cs"
)

foreach ($file in $problemFiles) {
    $fullPath = Join-Path $PWD $file
    if (Test-Path $fullPath) {
        Write-Host "Corrigindo: $file" -ForegroundColor Yellow
        
        $content = Get-Content $fullPath -Raw
        
        # Corrigir problemas específicos
        $content = $content -replace 'await await', 'await'
        $content = $content -replace '\.\.', '.'
        $content = $content -replace ',,', ','
        $content = $content -replace ';;', ';'
        $content = $content -replace '\(\s*\)', '()'
        $content = $content -replace '\{\s*\}', '{}'
        
        # Corrigir vírgulas soltas
        $content = $content -replace ',\s*\n\s*//', ';\n            //'
        $content = $content -replace ',\s*\n\s*var', ';\n            var'
        $content = $content -replace ',\s*\n\s*await', ';\n            await'
        $content = $content -replace ',\s*\n\s*return', ';\n            return'
        $content = $content -replace ',\s*\n\s*_', ';\n            _'
        
        # Corrigir chaves malformadas
        $content = $content -replace '\}\s*,\s*$', '}'
        $content = $content -replace '\}\s*;\s*$', '}'
        
        # Remover linhas vazias extras
        $content = $content -replace '\r?\n\s*\r?\n\s*\r?\n', "`r`n`r`n"
        
        Set-Content $fullPath -Value $content -NoNewline
    }
}

Write-Host "Correções aplicadas!" -ForegroundColor Green
