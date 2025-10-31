# =============================================
# PowerShell Script: Execute Expense Categories Script (PostgreSQL)
# Description: Executes the SQL script to create expense categories
# Author: Pulse8 System
# Date: 2024
# =============================================

param(
    [Parameter(Mandatory=$true)]
    [string]$ConnectionString,
    
    [Parameter(Mandatory=$false)]
    [string]$ScriptPath = ".\CreateExpenseCategoriesSimplePostgreSQL.sql"
)

Write-Host "=============================================" -ForegroundColor Green
Write-Host "Pulse8 - Create Expense Categories Script" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green

try {
    # Check if psql is available
    $psqlPath = Get-Command psql -ErrorAction SilentlyContinue
    if (-not $psqlPath) {
        Write-Error "psql command not found. Please install PostgreSQL client tools."
        exit 1
    }
    
    # Check if script file exists
    if (-not (Test-Path $ScriptPath)) {
        Write-Error "Script file not found: $ScriptPath"
        exit 1
    }
    
    Write-Host "Executing script: $ScriptPath" -ForegroundColor Yellow
    Write-Host "Connection: $ConnectionString" -ForegroundColor Yellow
    
    # Execute the SQL script
    $result = & psql $ConnectionString -f $ScriptPath
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Script executed successfully!" -ForegroundColor Green
        Write-Host $result
    } else {
        Write-Error "❌ Script execution failed with exit code: $LASTEXITCODE"
        Write-Host $result
        exit 1
    }
    
} catch {
    Write-Error "❌ Error executing script: $($_.Exception.Message)"
    exit 1
}

Write-Host "=============================================" -ForegroundColor Green
Write-Host "Script execution completed!" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
