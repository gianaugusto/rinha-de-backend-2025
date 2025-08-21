CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE "Payments" (
    "CorrelationId" text NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "RequestedAt" timestamp with time zone NOT NULL,
    "ProcessorType" text NOT NULL,
    CONSTRAINT "PK_Payments" PRIMARY KEY ("CorrelationId")
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250814093521_InitialCreate', '9.0.0');

COMMIT;

