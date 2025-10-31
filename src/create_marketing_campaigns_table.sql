-- Script simplificado para criar apenas a tabela MarketingCampaigns
-- Execute este script no PostgreSQL

-- Criar tabela MarketingCampaigns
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

-- Criar índices para performance
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_OrganizationId" ON "MarketingCampaigns" ("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_Status" ON "MarketingCampaigns" ("Status");
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_Type" ON "MarketingCampaigns" ("Type");
CREATE INDEX IF NOT EXISTS "IX_MarketingCampaigns_StartDate" ON "MarketingCampaigns" ("StartDate");

-- Verificar se a tabela foi criada
SELECT 'MarketingCampaigns table created successfully' as result;







