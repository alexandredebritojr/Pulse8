-- =============================================
-- Fixed Script: Create Expense Categories for Organization b7d52c8d-88c4-41eb-a71d-ff190b60f03b
-- =============================================

-- Step 1: Create the table
CREATE TABLE IF NOT EXISTS "ExpenseCategories" (
    "Id" UUID NOT NULL PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500),
    "Color" VARCHAR(7) NOT NULL DEFAULT '#000000',
    "IsActive" BOOLEAN NOT NULL DEFAULT true,
    "OrganizationId" UUID NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    "CreatedBy" VARCHAR(100),
    "UpdatedBy" VARCHAR(100),
    "IsDeleted" BOOLEAN NOT NULL DEFAULT false,
    "DeletedAt" TIMESTAMP WITH TIME ZONE,
    "DeletedBy" VARCHAR(100)
);

-- Step 2: Create indexes
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_OrganizationId" ON "ExpenseCategories"("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_IsActive" ON "ExpenseCategories"("IsActive");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_IsDeleted" ON "ExpenseCategories"("IsDeleted");

-- Step 3: Insert categories for specific organization
INSERT INTO "ExpenseCategories" (
    "Name", "Description", "Color", "IsActive", "OrganizationId", 
    "CreatedAt", "CreatedBy"
)
VALUES 
    ('Local', 'Aluguel de espaços para eventos', '#3B82F6', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Equipamentos', 'Som, iluminação, equipamentos técnicos', '#10B981', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Marketing', 'Publicidade, promoção e divulgação', '#F59E0B', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Segurança', 'Segurança e vigilância do evento', '#EF4444', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Alimentação', 'Comida, bebidas e catering', '#8B5CF6', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Decoração', 'Decoração e ambientação do evento', '#EC4899', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Transporte', 'Transporte e logística', '#06B6D4', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Hospedagem', 'Hospedagem e acomodação', '#84CC16', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM'),
    ('Outros', 'Outras despesas não categorizadas', '#6B7280', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM');

-- Step 4: Verify the results
SELECT 
    "Id",
    "Name",
    "Description",
    "Color",
    "IsActive",
    "OrganizationId",
    "CreatedAt"
FROM "ExpenseCategories"
WHERE "OrganizationId" = 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b'
  AND "IsDeleted" = false
ORDER BY "Name";
