CREATE TABLE IF NOT EXISTS __ef_migrations_identity (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___ef_migrations_identity" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116091134_Init_Identity') THEN
    CREATE TABLE identity_users (
        "Id" uuid NOT NULL,
        "Email" character varying(254) NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Disabled" boolean NOT NULL,
        "LastLogin" timestamp with time zone,
        "CreatedDate" timestamp with time zone NOT NULL,
        "ModifiedDate" timestamp with time zone,
        "DeletedDate" timestamp with time zone,
        CONSTRAINT "PK_identity_users" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116091134_Init_Identity') THEN
    CREATE UNIQUE INDEX "IX_identity_users_Email" ON identity_users ("Email") WHERE "DeletedDate" IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116091134_Init_Identity') THEN
    INSERT INTO __ef_migrations_identity ("MigrationId", "ProductVersion")
    VALUES ('20261116091134_Init_Identity', '10.0.0');
    END IF;
END $EF$;
COMMIT;

