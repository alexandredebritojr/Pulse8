-- =============================================
-- Script: Create Expense Categories Table and Default Data (PostgreSQL)
-- Description: Creates the ExpenseCategories table and inserts default categories
-- Author: Pulse8 System
-- Date: 2024
-- Database: PostgreSQL
-- =============================================

-- Create ExpenseCategories table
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
    "DeletedBy" VARCHAR(100),
    
    -- Constraints
    CONSTRAINT "CK_ExpenseCategories_Color" CHECK ("Color" ~ '^#[0-9A-Fa-f]{6}$'),
    CONSTRAINT "CK_ExpenseCategories_Name" CHECK (LENGTH("Name") > 0)
);

-- Create indexes for better performance
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_OrganizationId" ON "ExpenseCategories"("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_IsActive" ON "ExpenseCategories"("IsActive");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_IsDeleted" ON "ExpenseCategories"("IsDeleted");
CREATE INDEX IF NOT EXISTS "IX_ExpenseCategories_Name" ON "ExpenseCategories"("Name");

-- Add foreign key constraint (assuming Organizations table exists)
-- Note: Uncomment the line below if you have the Organizations table
-- ALTER TABLE "ExpenseCategories" ADD CONSTRAINT "FK_ExpenseCategories_Organizations" 
--     FOREIGN KEY ("OrganizationId") REFERENCES "Organizations"("Id") ON DELETE CASCADE;

-- =============================================
-- Insert Default Categories
-- =============================================

-- Use specific organization ID
DO $$
DECLARE
    default_org_id UUID := 'b7d52c8d-88c4-41eb-a71d-ff190b60f03b';
BEGIN
    -- Verify that the organization exists
    IF NOT EXISTS (SELECT 1 FROM "Organizations" WHERE "Id" = default_org_id AND "IsDeleted" = false) THEN
        RAISE EXCEPTION 'Organization with ID % does not exist or is deleted', default_org_id;
    END IF;
    
    RAISE NOTICE 'Using organization ID: %', default_org_id;
    
    -- Insert default expense categories
    INSERT INTO "ExpenseCategories" (
        "Name", "Description", "Color", "IsActive", "OrganizationId", 
        "CreatedAt", "CreatedBy"
    )
    VALUES 
        ('Local', 'Aluguel de espaços para eventos', '#3B82F6', true, default_org_id, NOW(), 'SYSTEM'),
        ('Equipamentos', 'Som, iluminação, equipamentos técnicos', '#10B981', true, default_org_id, NOW(), 'SYSTEM'),
        ('Marketing', 'Publicidade, promoção e divulgação', '#F59E0B', true, default_org_id, NOW(), 'SYSTEM'),
        ('Segurança', 'Segurança e vigilância do evento', '#EF4444', true, default_org_id, NOW(), 'SYSTEM'),
        ('Alimentação', 'Comida, bebidas e catering', '#8B5CF6', true, default_org_id, NOW(), 'SYSTEM'),
        ('Decoração', 'Decoração e ambientação do evento', '#EC4899', true, default_org_id, NOW(), 'SYSTEM'),
        ('Transporte', 'Transporte e logística', '#06B6D4', true, default_org_id, NOW(), 'SYSTEM'),
        ('Hospedagem', 'Hospedagem e acomodação', '#84CC16', true, default_org_id, NOW(), 'SYSTEM'),
        ('Outros', 'Outras despesas não categorizadas', '#6B7280', true, default_org_id, NOW(), 'SYSTEM');
    
    RAISE NOTICE 'Default expense categories inserted successfully.';
END $$;

-- =============================================
-- Verification Queries
-- =============================================

-- Check if the table was created
SELECT 
    table_name,
    table_type
FROM information_schema.tables 
WHERE table_name = 'ExpenseCategories';

-- Check the structure of the table
SELECT 
    column_name,
    data_type,
    is_nullable,
    column_default
FROM information_schema.columns 
WHERE table_name = 'ExpenseCategories'
ORDER BY ordinal_position;

-- Check the inserted categories
SELECT 
    "Id",
    "Name",
    "Description",
    "Color",
    "IsActive",
    "OrganizationId",
    "CreatedAt"
FROM "ExpenseCategories"
WHERE "IsDeleted" = false
ORDER BY "Name";

-- Success message
DO $$
BEGIN
    RAISE NOTICE 'Script execution completed successfully!';
END $$;
