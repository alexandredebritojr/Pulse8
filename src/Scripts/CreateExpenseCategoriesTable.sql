-- =============================================
-- Script: Create Expense Categories Table and Default Data
-- Description: Creates the ExpenseCategories table and inserts default categories
-- Author: Pulse8 System
-- Date: 2024
-- =============================================

-- Create ExpenseCategories table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ExpenseCategories' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[ExpenseCategories] (
        [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [Name] NVARCHAR(100) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [Color] NVARCHAR(7) NOT NULL DEFAULT '#000000',
        [IsActive] BIT NOT NULL DEFAULT 1,
        [OrganizationId] UNIQUEIDENTIFIER NOT NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt] DATETIME2 NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [UpdatedBy] NVARCHAR(100) NULL,
        [IsDeleted] BIT NOT NULL DEFAULT 0,
        [DeletedAt] DATETIME2 NULL,
        [DeletedBy] NVARCHAR(100) NULL,
        
        -- Constraints
        CONSTRAINT [CK_ExpenseCategories_Color] CHECK ([Color] LIKE '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'),
        CONSTRAINT [CK_ExpenseCategories_Name] CHECK (LEN([Name]) > 0),
        
        -- Foreign Key (assuming Organizations table exists)
        CONSTRAINT [FK_ExpenseCategories_Organizations] 
            FOREIGN KEY ([OrganizationId]) 
            REFERENCES [Organizations]([Id]) 
            ON DELETE CASCADE
    );
    
    -- Create indexes for better performance
    CREATE INDEX [IX_ExpenseCategories_OrganizationId] ON [ExpenseCategories]([OrganizationId]);
    CREATE INDEX [IX_ExpenseCategories_IsActive] ON [ExpenseCategories]([IsActive]);
    CREATE INDEX [IX_ExpenseCategories_IsDeleted] ON [ExpenseCategories]([IsDeleted]);
    CREATE INDEX [IX_ExpenseCategories_Name] ON [ExpenseCategories]([Name]);
    
    PRINT 'ExpenseCategories table created successfully.';
END
ELSE
BEGIN
    PRINT 'ExpenseCategories table already exists.';
END
GO

-- =============================================
-- Insert Default Categories
-- =============================================

-- Note: You need to replace @DefaultOrganizationId with an actual Organization ID from your database
-- This script assumes you have at least one organization in the Organizations table

DECLARE @DefaultOrganizationId UNIQUEIDENTIFIER;

-- Get the first organization ID (you may want to modify this logic)
SELECT TOP 1 @DefaultOrganizationId = [Id] FROM [Organizations] WHERE [IsDeleted] = 0;

-- If no organization exists, create a default one
IF @DefaultOrganizationId IS NULL
BEGIN
    INSERT INTO [Organizations] (
        [Id], [Name], [Cnpj], [Address], [City], [State], [ZipCode], 
        [Phone], [Email], [Timezone], [Currency], [Language], [IsActive],
        [CreatedAt], [CreatedBy]
    )
    VALUES (
        NEWID(), 
        'Organização Padrão', 
        '00.000.000/0001-00', 
        'Endereço Padrão', 
        'São Paulo', 
        'SP', 
        '00000-000', 
        '(11) 0000-0000', 
        'contato@organizacao.com', 
        'America/Sao_Paulo', 
        'BRL', 
        'pt-BR', 
        1,
        GETUTCDATE(),
        'SYSTEM'
    );
    
    SELECT @DefaultOrganizationId = [Id] FROM [Organizations] WHERE [Name] = 'Organização Padrão';
    PRINT 'Default organization created.';
END

-- Insert default expense categories
INSERT INTO [ExpenseCategories] (
    [Id], [Name], [Description], [Color], [IsActive], [OrganizationId], 
    [CreatedAt], [CreatedBy]
)
VALUES 
    (NEWID(), 'Local', 'Aluguel de espaços para eventos', '#3B82F6', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Equipamentos', 'Som, iluminação, equipamentos técnicos', '#10B981', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Marketing', 'Publicidade, promoção e divulgação', '#F59E0B', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Segurança', 'Segurança e vigilância do evento', '#EF4444', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Alimentação', 'Comida, bebidas e catering', '#8B5CF6', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Decoração', 'Decoração e ambientação do evento', '#EC4899', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Transporte', 'Transporte e logística', '#06B6D4', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Hospedagem', 'Hospedagem e acomodação', '#84CC16', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM'),
    (NEWID(), 'Outros', 'Outras despesas não categorizadas', '#6B7280', 1, @DefaultOrganizationId, GETUTCDATE(), 'SYSTEM');

PRINT 'Default expense categories inserted successfully.';
GO

-- =============================================
-- Verification Queries
-- =============================================

-- Check if the table was created
SELECT 
    TABLE_NAME,
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME = 'ExpenseCategories';

-- Check the structure of the table
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'ExpenseCategories'
ORDER BY ORDINAL_POSITION;

-- Check the inserted categories
SELECT 
    [Id],
    [Name],
    [Description],
    [Color],
    [IsActive],
    [OrganizationId],
    [CreatedAt]
FROM [ExpenseCategories]
WHERE [IsDeleted] = 0
ORDER BY [Name];

PRINT 'Script execution completed successfully.';
GO
