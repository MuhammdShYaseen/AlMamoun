using AlMamoun.Application;
using AlMamoun.Infrastructure;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Infrastructure.Pictures;
using AlMamoun.Presentation.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddInfrastructure(
        builder.Configuration.GetConnectionString("AlMamoun")
            ?? throw new InvalidOperationException("ConnectionStrings:AlMamoun is missing in appsettings.json."),
        builder.Configuration.GetSection("Backup").Get<BackupOptions>() ?? new BackupOptions(),
        builder.Configuration.GetSection("Pictures").Get<PictureOptions>() ?? new PictureOptions())
    .AddApplication()
    .AddApi(builder.Configuration.GetValue("Auth:Required", true));

var app = builder.Build();
app.UseApi();
app.Run();
