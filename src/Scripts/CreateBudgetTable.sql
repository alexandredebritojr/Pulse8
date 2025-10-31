-- Create Budget table
CREATE TABLE IF NOT EXISTS "Budgets" (
    "Id" uuid NOT NULL DEFAULT gen_random_uuid(),
    "EventId" uuid NOT NULL,
    "Category" varchar(100) NOT NULL,
    "PlannedAmount" decimal(18,2) NOT NULL,
    "ActualAmount" decimal(18,2) NOT NULL DEFAULT 0,
    "Description" varchar(500) NOT NULL,
    "Notes" varchar(1000),
    "OrganizationId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL DEFAULT NOW(),
    "UpdatedAt" timestamp with time zone NOT NULL DEFAULT NOW(),
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "CreatedBy" uuid,
    "UpdatedBy" uuid,
    CONSTRAINT "PK_Budgets" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Budgets_Events_EventId" FOREIGN KEY ("EventId") REFERENCES "Events" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Budgets_Organizations_OrganizationId" FOREIGN KEY ("OrganizationId") REFERENCES "Organizations" ("Id") ON DELETE RESTRICT
);

-- Create indexes
CREATE INDEX IF NOT EXISTS "IX_Budgets_EventId" ON "Budgets" ("EventId");
CREATE INDEX IF NOT EXISTS "IX_Budgets_OrganizationId" ON "Budgets" ("OrganizationId");
CREATE INDEX IF NOT EXISTS "IX_Budgets_Category" ON "Budgets" ("Category");
CREATE INDEX IF NOT EXISTS "IX_Budgets_IsDeleted" ON "Budgets" ("IsDeleted");

-- Add comments
COMMENT ON TABLE "Budgets" IS 'Budget items for events';
COMMENT ON COLUMN "Budgets"."EventId" IS 'Reference to the event this budget item belongs to';
COMMENT ON COLUMN "Budgets"."Category" IS 'Budget category (Local, Equipment, Marketing, etc.)';
COMMENT ON COLUMN "Budgets"."PlannedAmount" IS 'Planned budget amount';
COMMENT ON COLUMN "Budgets"."ActualAmount" IS 'Actual spent amount';
COMMENT ON COLUMN "Budgets"."Description" IS 'Description of the budget item';
COMMENT ON COLUMN "Budgets"."Notes" IS 'Additional notes for the budget item';
COMMENT ON COLUMN "Budgets"."OrganizationId" IS 'Reference to the organization';



