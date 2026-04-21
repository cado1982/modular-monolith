var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var db = postgres.AddDatabase("modularmonolith");

builder.AddProject<Projects.ModularMonolith_Host>("api")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
