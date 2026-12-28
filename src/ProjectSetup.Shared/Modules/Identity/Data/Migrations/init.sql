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

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116180006_Add_Roles') THEN
    CREATE TABLE identity_roles (
        "Id" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Description" text,
        "CreatedDate" timestamp with time zone NOT NULL,
        "ModifiedDate" timestamp with time zone,
        "DeletedDate" timestamp with time zone,
        CONSTRAINT "PK_identity_roles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116180006_Add_Roles') THEN
    CREATE TABLE identity_user_roles (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "RoleId" uuid NOT NULL,
        "AssignedDate" timestamp with time zone NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedDate" timestamp with time zone NOT NULL,
        "ModifiedDate" timestamp with time zone,
        CONSTRAINT "PK_identity_user_roles" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_identity_user_roles_identity_roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES identity_roles ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_identity_user_roles_identity_users_UserId" FOREIGN KEY ("UserId") REFERENCES identity_users ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116180006_Add_Roles') THEN
    CREATE UNIQUE INDEX "IX_identity_roles_Name" ON identity_roles ("Name") WHERE "DeletedDate" IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116180006_Add_Roles') THEN
    CREATE INDEX "IX_identity_user_roles_RoleId" ON identity_user_roles ("RoleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116180006_Add_Roles') THEN
    CREATE UNIQUE INDEX "IX_identity_user_roles_UserId_RoleId" ON identity_user_roles ("UserId", "RoleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261116180006_Add_Roles') THEN
    INSERT INTO __ef_migrations_identity ("MigrationId", "ProductVersion")
    VALUES ('20261116180006_Add_Roles', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261214053251_Add_User_ProfilePicture') THEN
    ALTER TABLE identity_users ADD "ProfilePicture" character varying(260);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM __ef_migrations_identity WHERE "MigrationId" = '20261214053251_Add_User_ProfilePicture') THEN
    INSERT INTO __ef_migrations_identity ("MigrationId", "ProductVersion")
    VALUES ('20261214053251_Add_User_ProfilePicture', '10.0.0');
    END IF;
END $EF$;
COMMIT;

