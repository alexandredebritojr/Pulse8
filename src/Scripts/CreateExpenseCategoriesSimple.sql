-- =============================================
-- Simple Script: Create Expense Categories Table and Default Data
-- Execute this script in SQL Server Management Studio
-- =============================================

-- Step 1: Create the table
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
    [DeletedBy] NVARCHAR(100) NULL
);

-- Step 2: Create indexes
CREATE INDEX [IX_ExpenseCategories_OrganizationId] ON [ExpenseCategories]([OrganizationId]);
CREATE INDEX [IX_ExpenseCategories_IsActive] ON [ExpenseCategories]([IsActive]);
CREATE INDEX [IX_ExpenseCategories_IsDeleted] ON [ExpenseCategories]([IsDeleted]);

-- Step 3: Get or create a default organization
DECLARE @OrganizationId UNIQUEIDENTIFIER;

-- Try to get an existing organization
SELECT TOP 1 @OrganizationId = [Id] FROM [Organizations] WHERE [IsDeleted] = 0;

-- If no organization exists, create one
IF @OrganizationId IS NULL
BEGIN
    SET @OrganizationId = NEWID();
    INSERT INTO [Organizations] (
        [Id], [Name], [Cnpj], [Address], [City], [State], [ZipCode], 
        [Phone], [Email], [Timezone], [Currency], [Language], [IsActive],
        [CreatedAt], [CreatedBy]
    )
    VALUES (
        @OrganizationId,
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
END

-- Step 4: Insert default categories
INSERT INTO [ExpenseCategories] (
    [Name], [Description], [Color], [IsActive], [OrganizationId], 
    [CreatedAt], [CreatedBy]
)
VALUES 
    ('Local', 'Aluguel de espaços para eventos', '#3B82F6', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Equipamentos', 'Som, iluminação, equipamentos técnicos', '#10B981', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Marketing', 'Publicidade, promoção e divulgação', '#F59E0B', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Segurança', 'Segurança e vigilância do evento', '#EF4444', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Alimentação', 'Comida, bebidas e catering', '#8B5CF6', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Decoração', 'Decoração e ambientação do evento', '#EC4899', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Transporte', 'Transporte e logística', '#06B6D4', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Hospedagem', 'Hospedagem e acomodação', '#84CC16', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM'),
    ('Outros', 'Outras despesas não categorizadas', '#6B7280', 1, @OrganizationId, GETUTCDATE(), 'SYSTEM');

-- Step 5: Verify the results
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

PRINT 'Expense categories created successfully!';
