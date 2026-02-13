var builder = DistributedApplication.CreateBuilder(args);

// Postgres Resource
var db = builder.AddPostgres("postgres").AddDatabase("catalogdb");

// API ko DB ka reference dena
builder.AddProject<Projects.MyAspireApp_ApiService>("apiservice")
       .WithReference(db);

builder.Build().Run();