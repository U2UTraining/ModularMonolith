using Aspire.Hosting.Azure;
using Aspire.Hosting.Docker;
using Aspire.Hosting.Dotnet;

using Microsoft.Extensions.Hosting;
using ModularMonolith.Smtp4Dev.Hosting;

namespace ModularMonolith.AppHost;

internal static class Program
{
  private static void Main(string[] args)
  {
    IDistributedApplicationBuilder builder =
      DistributedApplication.CreateBuilder(args);

    IResourceBuilder<AzureSqlServerResource> sql =
      builder.AddAzureSqlServer("sql");
    if (builder.Environment.IsDevelopment())
    {
      _ = sql.RunAsContainer(sql =>
        sql.WithDataVolume("modularmonolith")
           .WithLifetime(ContainerLifetime.Persistent)
           // Pass the parameter resource (not a raw string) to WithPassword.
           //.WithPassword(sqlPassword)
      );
    }

    IResourceBuilder<AzureSqlDatabaseResource> currencyDb =
      sql.AddDatabase("mm-currency-db");
    IResourceBuilder<AzureSqlDatabaseResource> gamesDb =
      sql.AddDatabase("mm-games-db");
    IResourceBuilder<AzureSqlDatabaseResource> shoppingDb =
      sql.AddDatabase("mm-shopping-db");

    IResourceBuilder<DotnetProjectResource> migrations =
      builder.AddDotnetProject("migrationservice", "../ModularMonolith.MigrationService/ModularMonolith.MigrationService.csproj")
        .WithReference(currencyDb)
        .WaitFor(currencyDb)
        .WithReference(gamesDb)
        .WaitFor(gamesDb)
        .WithReference(shoppingDb)
        .WaitFor(shoppingDb)
        ;

    IResourceBuilder<DotnetProjectResource> apis =
      builder.AddDotnetProject("modular-monolith-apis", "../ModularMonolith.APIs/ModularMonolith.APIs.csproj")
        .WithReference(currencyDb)
        .WithReference(gamesDb)
        .WithReference(shoppingDb)
        .WaitForCompletion(migrations)
        ;

    IResourceBuilder<DotnetProjectResource> ui =
      builder.AddDotnetProject("modular-monolith-ui", "../ModularMonolith.BlazorApp/ModularMonolith.BlazorApp.csproj")
        .WithReference(apis)
        .WaitFor(apis)
        ;

    if (builder.Environment.IsDevelopment())
    {
      IResourceBuilder<Smtp4DevResource> smtp4dev = 
        builder.AddSmtp4dev(name: "smtp4dev", httpPort: 5000, smtpPort: 5001);
      _ = apis.WithReference(smtp4dev);

    }
      // Allow docker compose
      IResourceBuilder<DockerComposeEnvironmentResource> compose = 
        builder.AddDockerComposeEnvironment("docker-env");

    builder.Build().Run();
  }
}