#:package Aspire.Hosting.AppHost@17.0.0
#:package Aspire.Hosting.Dotnet@17.0.0
#:package Aspire.Hosting.PostgreSQL@17.0.0
#:package Aspire.Hosting.Redis@17.0.0
#:project WebApi.Sample

var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("redis")
    .WithRepl();

var postgres = builder.AddPostgres("postgres")
    .WithRepl();
var postgresdb = postgres.AddDatabase("postgresdb");

builder.AddDotnetProject("WebApiSample", "WebApi.Sample\\WebApi.Sample.csproj")
    .WithReference(postgresdb)
    .WithReference(redis)
    .WaitFor(postgresdb)
    .WaitFor(redis)
    .WithUrl("/scalar");

builder.Build().Run();