using AlMamoun.Application;
using AlMamoun.Infrastructure;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Presentation.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddInfrastructure(
        builder.Configuration.GetConnectionString("AlMamoun")
            ?? throw new InvalidOperationException("ConnectionStrings:AlMamoun is missing in appsettings.json."),
        builder.Configuration.GetSection("Backup").Get<BackupOptions>() ?? new BackupOptions())
    .AddApplication()
    .AddApi();

var app = builder.Build();
app.UseApi();
app.Run();
