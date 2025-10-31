-- Script para criar tabelas faltantes no banco de dados Pulse8
-- Execute este script no PostgreSQL

-- 1. MarketingCampaigns (para Marketing-Campanhas)
CREATE TABLE IF NOT EXISTS "MarketingCampaigns" (
    "Id" UUID NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "Description" TEXT,
    "Type" VARCHAR(100) NOT NULL,
    "Status" VARCHAR(50) NOT NULL,
    "StartDate" TIMESTAMP WITH TIME ZONE NOT NULL,
    "EndDate" TIMESTAMP WITH TIME ZONE,
    "Budget" NUMERIC(18,2),
    "ActualCost" NUMERIC(18,2),
    "TargetAudience" VARCHAR(500),
    "Channels" TEXT[], -- Array de strings para canais
    "OrganizationId" UUID NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    "CreatedBy" TEXT,
    "UpdatedBy" TEXT,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT "PK_MarketingCampaigns" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_MarketingCampaigns_Organizations_OrganizationId" 
        FOREIGN KEY ("OrganizationId") REFERENCES "Organizations" ("Id") ON DELETE RESTRICT
);

-- Índices para MarketingCampaigns
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_OrganizationId" ON "MarketingCampaigns" ("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_Status" ON "MarketingCampaigns" ("Status");
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_Type" ON "MarketingCampaigns" ("Type");
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_StartDate" ON "MarketingCampaigns" ("StartDate");

-- 2. AuditLogs (se não existir)
CREATE TABLE IF NOT EXISTS "AuditLogs" (
    "Id" UUID NOT NULL,
    "EntityName" VARCHAR(100) NOT NULL,
    "EntityId" UUID NOT NULL,
    "Action" VARCHAR(50) NOT NULL, -- INSERT, UPDATE, DELETE
    "OldValues" TEXT,
    "NewValues" TEXT,
    "UserId" UUID,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "IpAddress" VARCHAR(45),
    "UserAgent" TEXT,
    CONSTRAINT "PK_AuditLogs" PRIMARY KEY ("Id")
);

-- Índices para AuditLogs
CREATE INDEX IF NOT EXISTS "IX_AuditLogs_EntityName_EntityId" ON "AuditLogs" ("EntityName", "EntityId");
CREATE INDEX IF NOT EXISTS "IX_AuditLogs_UserId" ON "AuditLogs" ("UserId");
CREATE INDEX IF NOT EXISTS "IX_AuditLogs_CreatedAt" ON "AuditLogs" ("CreatedAt");

-- 3. Verificar se a tabela Campaigns existe (pode ser diferente de MarketingCampaigns)
CREATE TABLE IF NOT EXISTS "Campaigns" (
    "Id" UUID NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "Description" TEXT,
    "Type" VARCHAR(100) NOT NULL,
    "Status" VARCHAR(50) NOT NULL,
    "StartDate" TIMESTAMP WITH TIME ZONE NOT NULL,
    "EndDate" TIMESTAMP WITH TIME ZONE,
    "Budget" NUMERIC(18,2),
    "ActualCost" NUMERIC(18,2),
    "TargetAudience" VARCHAR(500),
    "Channels" TEXT[],
    "OrganizationId" UUID NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    "CreatedBy" TEXT,
    "UpdatedBy" TEXT,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT "PK_Campaigns" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Campaigns_Organizations_OrganizationId" 
        FOREIGN KEY ("OrganizationId") REFERENCES "Organizations" ("Id") ON DELETE RESTRICT
);

-- Índices para Campaigns
CREATE INDEX IF NOT EXISTS "IX_Campaigns_OrganizationId" ON "Campaigns" ("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_Campaigns_Status" ON "Campaigns" ("Status");
CREATE INDEX IF NOT EXISTS "IX_Campaigns_Type" ON "Campaigns" ("Type");

-- 4. Verificar se todas as outras tabelas existem
-- As seguintes tabelas devem existir (conforme sua lista):
-- EventAttachments, EventExpenses, EventGuests, EventPromoters, EventRevenues, 
-- EventSchedules, EventTeams, Events, ExpenseCategories, MarketingAssets, 
-- MarketingPosts, Organizations, People, Permissions, PersonPersonRole, 
-- PersonRoles, PostingSchedules, PromoterSales, Revenues, RolePermissions, 
-- Roles, Schedules, SupplierProposalAttachments, SupplierProposals, 
-- Suppliers, UserPermissions, Users

-- Se alguma dessas tabelas não existir, execute:
-- dotnet ef database update -p Pulse8.Infrastructure -s Pulse8.API

-- Para verificar se as tabelas foram criadas corretamente:
-- SELECT table_name FROM information_schema.tables WHERE table_schema = 'public' ORDER BY table_name;
