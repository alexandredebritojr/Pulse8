-- Create Expense Categories Table and Insert Default Data
-- Organization ID: b7d52c8d-88c4-41eb-a71d-ff190b60f03b

-- 1. Create table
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

-- 2. Create indexes
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_OrganizationId" ON "ExpenseCategories"("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_IsActive" ON "ExpenseCategories"("IsActive");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_IsDeleted" ON "ExpenseCategories"("IsDeleted");

-- 3. Insert categories with all required fields
INSERT INTO "ExpenseCategories" ("Id", "Name", "Description", "Color", "IsActive", "OrganizationId", "CreatedAt", "CreatedBy", "IsDeleted")
VALUES 
    (gen_random_uuid(), 'Local', 'Aluguel de espaços para eventos', '#3B82F6', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Equipamentos', 'Som, iluminação, equipamentos técnicos', '#10B981', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Marketing', 'Publicidade, promoção e divulgação', '#F59E0B', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Segurança', 'Segurança e vigilância do evento', '#EF4444', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Alimentação', 'Comida, bebidas e catering', '#8B5CF6', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Decoração', 'Decoração e ambientação do evento', '#EC4899', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Transporte', 'Transporte e logística', '#06B6D4', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Hospedagem', 'Hospedagem e acomodação', '#84CC16', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false),
    (gen_random_uuid(), 'Outros', 'Outras despesas não categorizadas', '#6B7280', true, 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b', NOW(), 'SYSTEM', false);

-- 4. Verify
SELECT "Name", "Description", "Color", "IsActive" 
FROM "ExpenseCategories" 
WHERE "OrganizationId" = 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b' 
  AND "IsDeleted" = false 
ORDER BY "Name";
