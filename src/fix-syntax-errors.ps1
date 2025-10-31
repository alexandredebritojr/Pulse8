# Script para corrigir erros de sintaxe causados pelo script anterior
Write-Host "Corrigindo erros de sintaxe..." -ForegroundColor Green

# Lista de arquivos com problemas
$problemFiles = @(
    "Pulse8.Application/Finance/Commands/CreateExpense/CreateExpenseCommandHandler.cs",
    "Pulse8.Application/Organizations/Queries/GetOrganizationById/GetOrganizationByIdQueryHandler.cs",
    "Pulse8.Application/Guests/Commands/CreateGuest/CreateGuestCommandHandler.cs",
    "Pulse8.Application/Finance/Queries/GetAllExpenses/GetAllExpensesQueryHandler.cs",
    "Pulse8.Application/Events/Commands/CreateEvent/CreateEventCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/DeleteMarketingCampaign/DeleteMarketingCampaignCommandHandler.cs",
    "Pulse8.Application/Suppliers/Queries/GetSupplierById/GetSupplierByIdQueryHandler.cs",
    "Pulse8.Application/Guests/Commands/DeleteGuest/DeleteGuestCommandHandler.cs",
    "Pulse8.Application/Finance/Commands/CreateRevenue/CreateRevenueCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/UpdateAsset/UpdateAssetCommandHandler.cs",
    "Pulse8.Application/Events/Commands/UpdateEvent/UpdateEventCommandHandler.cs",
    "Pulse8.Application/Finance/Queries/GetBudgetById/GetBudgetByIdQueryHandler.cs",
    "Pulse8.Application/Organizations/Queries/GetOrganizations/GetOrganizationsQueryHandler.cs",
    "Pulse8.Application/Finance/Commands/DeleteBudget/DeleteBudgetCommandHandler.cs",
    "Pulse8.Application/Suppliers/Queries/GetSuppliers/GetSuppliersQueryHandler.cs",
    "Pulse8.Application/Marketing/Commands/UpdateMarketingCampaign/UpdateMarketingCampaignCommandHandler.cs",
    "Pulse8.Application/Guests/Commands/UpdateGuest/UpdateGuestCommandHandler.cs",
    "Pulse8.Application/Events/Queries/GetEventById/GetEventByIdQueryHandler.cs",
    "Pulse8.Application/Finance/Commands/DeleteExpense/DeleteExpenseCommandHandler.cs",
    "Pulse8.Application/Finance/Queries/GetBudgets/GetBudgetsQueryHandler.cs",
    "Pulse8.Application/Promoters/Commands/CreatePromoter/CreatePromoterCommandHandler.cs",
    "Pulse8.Application/Users/Commands/CreateUserOrganization/CreateUserOrganizationCommandHandler.cs",
    "Pulse8.Application/Marketing/Queries/GetAssets/GetAssetsQueryHandler.cs",
    "Pulse8.Application/Guests/Queries/GetAllGuests/GetAllGuestsQueryHandler.cs",
    "Pulse8.Application/Finance/Commands/UpdateBudget/UpdateBudgetCommandHandler.cs",
    "Pulse8.Application/Promoters/Commands/DeletePromoter/DeletePromoterCommandHandler.cs",
    "Pulse8.Application/Events/Queries/GetEvents/GetEventsQueryHandler.cs",
    "Pulse8.Application/Users/Commands/CreateUser/CreateUserCommandHandler.cs",
    "Pulse8.Application/Finance/Queries/GetExpenseById/GetExpenseByIdQueryHandler.cs",
    "Pulse8.Application/Marketing/Queries/GetMarketingCampaignById/GetMarketingCampaignByIdQueryHandler.cs",
    "Pulse8.Application/Guests/Queries/GetGuestById/GetGuestByIdQueryHandler.cs",
    "Pulse8.Application/Finance/Commands/UpdateExpense/UpdateExpenseCommandHandler.cs",
    "Pulse8.Application/Promoters/Commands/UpdatePromoter/UpdatePromoterCommandHandler.cs",
    "Pulse8.Application/Users/Commands/DeleteUser/DeleteUserCommandHandler.cs",
    "Pulse8.Application/Finance/Queries/GetExpenses/GetExpensesQueryHandler.cs",
    "Pulse8.Application/Finance/Commands/UpdateRevenue/UpdateRevenueCommandHandler.cs",
    "Pulse8.Application/Guests/Queries/GetGuests/GetGuestsQueryHandler.cs",
    "Pulse8.Application/Marketing/Queries/GetMarketingCampaigns/GetMarketingCampaignsQueryHandler.cs",
    "Pulse8.Application/Finance/Queries/GetRevenue/GetRevenueQueryHandler.cs",
    "Pulse8.Application/Marketing/Commands/DeleteAsset/DeleteAssetCommandHandler.cs",
    "Pulse8.Application/Promoters/Queries/GetPromoters/GetPromotersQueryHandler.cs",
    "Pulse8.Application/Finance/Queries/GetRevenueById/GetRevenueByIdQueryHandler.cs",
    "Pulse8.Application/Users/Commands/UpdateUser/UpdateUserCommandHandler.cs",
    "Pulse8.Application/Organizations/Commands/CreateOrganization/CreateOrganizationCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/CreateAsset/CreateAssetCommandHandler.cs",
    "Pulse8.Application/Users/Queries/GetUsers/GetUsersQueryHandler.cs",
    "Pulse8.Application/Organizations/Commands/DeleteOrganization/DeleteOrganizationCommandHandler.cs",
    "Pulse8.Application/Users/Queries/GetUserOrganizations/GetUserOrganizationsQueryHandler.cs",
    "Pulse8.Application/Organizations/Commands/UpdateOrganization/UpdateOrganizationCommandHandler.cs",
    "Pulse8.Application/Suppliers/Commands/CreateSupplier/CreateSupplierCommandHandler.cs",
    "Pulse8.Application/Auth/Commands/RegisterCommandHandler.cs",
    "Pulse8.Application/Marketing/Commands/CreateMarketingCampaign/CreateMarketingCampaignCommandHandler.cs",
    "Pulse8.Application/Suppliers/Commands/DeleteSupplier/DeleteSupplierCommandHandler.cs",
    "Pulse8.Application/Suppliers/Commands/UpdateSupplier/UpdateSupplierCommandHandler.cs",
    "Pulse8.Application/Auth/Commands/LoginCommandHandler.cs",
    "Pulse8.Application/Auth/Queries/GetMeQueryHandler.cs"
)

foreach ($file in $problemFiles) {
    $fullPath = Join-Path $PWD $file
    if (Test-Path $fullPath) {
        Write-Host "Corrigindo: $file" -ForegroundColor Yellow
        
        $content = Get-Content $fullPath -Raw
        
        # Corrigir problemas comuns
        $content = $content -replace 'await await', 'await'
        $content = $content -replace '\.\.', '.'
        $content = $content -replace ',,', ','
        $content = $content -replace ';;', ';'
        $content = $content -replace '\(\s*\)', '()'
        $content = $content -replace '\{\s*\}', '{}'
        
        # Remover linhas vazias extras
        $content = $content -replace '\r?\n\s*\r?\n\s*\r?\n', "`r`n`r`n"
        
        Set-Content $fullPath -Value $content -NoNewline
    }
}

Write-Host "Correções aplicadas!" -ForegroundColor Green
