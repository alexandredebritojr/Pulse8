-- Script para adicionar todas as colunas necessárias à tabela Schedules
-- Execute este script no banco de dados PostgreSQL

-- Adicionar a coluna OrganizationId
ALTER TABLE "Schedules" 
ADD COLUMN "OrganizationId" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

-- Adicionar outras colunas necessárias
ALTER TABLE "Schedules" 
ADD COLUMN "Location" text DEFAULT '',
ADD COLUMN "Priority" integer DEFAULT 0,
ADD COLUMN "Color" text DEFAULT '',
ADD COLUMN "IsAllDay" boolean NOT NULL DEFAULT false,
ADD COLUMN "AssignedToId" uuid,
ADD COLUMN "AssignedTo" text;

-- Criar índices para melhor performance
CREATE INDEX "IX_Schedules_OrganizationId" ON "Schedules" ("OrganizationId");
CREATE INDEX "IX_Schedules_AssignedToId" ON "Schedules" ("AssignedToId");

-- Adicionar foreign key constraint para Organization
ALTER TABLE "Schedules" 
ADD CONSTRAINT "FK_Schedules_Organizations_OrganizationId" 
FOREIGN KEY ("OrganizationId") REFERENCES "Organizations" ("Id") ON DELETE CASCADE;

-- Atualizar registros existentes com um OrganizationId padrão (se necessário)
-- ATENÇÃO: Substitua 'SEU-ORGANIZATION-ID-AQUI' pelo ID real da organização
-- UPDATE "Schedules" SET "OrganizationId" = 'SEU-ORGANIZATION-ID-AQUI' WHERE "OrganizationId" = '00000000-0000-0000-0000-000000000000';

-- Remover o valor padrão após atualizar os registros existentes
-- ALTER TABLE "Schedules" ALTER COLUMN "OrganizationId" DROP DEFAULT;
