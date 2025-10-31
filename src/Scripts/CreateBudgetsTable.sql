-- Script para criar a tabela Budgets no PostgreSQL
-- Execute este script no seu banco de dados PostgreSQL

-- Criar a tabela Budgets
CREATE TABLE "Budgets" (
    "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
    "EventId" uuid NOT NULL,
    "Category" varchar(100) NOT NULL,
    "PlannedAmount" decimal(18,2) NOT NULL,
    "ActualAmount" decimal(18,2) NOT NULL,
    "Description" varchar(500) NOT NULL,
    "Notes" varchar(1000),
    "OrganizationId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL DEFAULT now(),
    "UpdatedAt" timestamp with time zone,
    "CreatedBy" varchar(255),
    "UpdatedBy" varchar(255),
    "IsDeleted" boolean NOT NULL DEFAULT false,
    CONSTRAINT "PK_Budgets" PRIMARY KEY ("Id")
);

-- Criar índices para melhor performance
CREATE INDEX "IX_Budgets_EventId" ON "Budgets" ("EventId");
CREATE INDEX "IX_Budgets_OrganizationId" ON "Budgets" ("OrganizationId");
CREATE INDEX "IX_Budgets_Category" ON "Budgets" ("Category");
CREATE INDEX "IX_Budgets_IsDeleted" ON "Budgets" ("IsDeleted");

-- Adicionar foreign keys (assumindo que as tabelas Events e Organizations existem)
-- Descomente as linhas abaixo se as tabelas Events e Organizations existirem:

-- ALTER TABLE "Budgets" 
-- ADD CONSTRAINT "FK_Budgets_Events_EventId" 
-- FOREIGN KEY ("EventId") REFERENCES "Events" ("Id") 
-- ON DELETE RESTRICT;

-- ALTER TABLE "Budgets" 
-- ADD CONSTRAINT "FK_Budgets_Organizations_OrganizationId" 
-- FOREIGN KEY ("OrganizationId") REFERENCES "Organizations" ("Id") 
-- ON DELETE RESTRICT;

-- Inserir alguns dados de exemplo (opcional)
INSERT INTO "Budgets" (
    "Id", 
    "EventId", 
    "Category", 
    "PlannedAmount", 
    "ActualAmount", 
    "Description", 
    "Notes", 
    "OrganizationId", 
    "CreatedAt"
) VALUES 
(
    gen_random_uuid(),
    '00000000-0000-0000-0000-000000000001', -- EventId (substitua por um ID válido)
    'Local',
    5000.00,
    0.00,
    'Aluguel do local para o evento',
    'Local com capacidade para 200 pessoas',
    '00000000-0000-0000-0000-000000000000', -- OrganizationId (substitua por um ID válido)
    now()
),
(
    gen_random_uuid(),
    '00000000-0000-0000-0000-000000000001', -- EventId (substitua por um ID válido)
    'Equipamentos',
    2000.00,
    0.00,
    'Som e iluminação',
    'Equipamentos profissionais',
    '00000000-0000-0000-0000-000000000000', -- OrganizationId (substitua por um ID válido)
    now()
),
(
    gen_random_uuid(),
    '00000000-0000-0000-0000-000000000001', -- EventId (substitua por um ID válido)
    'Marketing',
    1000.00,
    0.00,
    'Divulgação do evento',
    'Redes sociais e materiais gráficos',
    '00000000-0000-0000-0000-000000000000', -- OrganizationId (substitua por um ID válido)
    now()
);

-- Verificar se a tabela foi criada corretamente
SELECT 
    column_name, 
    data_type, 
    is_nullable, 
    column_default
FROM information_schema.columns 
WHERE table_name = 'Budgets' 
ORDER BY ordinal_position;



