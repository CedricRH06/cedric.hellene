// .NET Aspire host for local development: PostgreSQL + the two APIs.
var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL: parameters postgres-user / postgres-password (appsettings.Development.json or user secrets).
// The first AddPostgres argument is the Aspire *resource name*, not the DB user.
var postgresUser = builder.AddParameter("postgres-user");
var postgresPassword = builder.AddParameter("postgres-password", secret: true);
var postgresServer = builder.AddPostgres("postgres", userName: postgresUser, password: postgresPassword, port: 5432)
    .WithDataVolume();
var db = postgresServer.AddDatabase("projectsetup");

builder.AddProject<Projects.ProjectSetup_AppApi>("appapi")
    .WithReference(db, connectionName: "App").WaitFor(db)
    .WithExternalHttpEndpoints();

builder.AddProject<Projects.ProjectSetup_BackOfficeApi>("backofficeapi")
    .WithReference(db, connectionName: "BackOffice").WaitFor(db)
    .WithExternalHttpEndpoints();

builder.Build().Run();
