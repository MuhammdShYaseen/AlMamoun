using AlMamoun.Application;
using AlMamoun.Infrastructure;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Infrastructure.Pictures;
using AlMamoun.Presentation.Hosting;
using AlMamoun.Presentation.Security;
using Microsoft.Extensions.Hosting.WindowsServices;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    // خدمة ويندوز تبدأ من مجلد النظام، والإعدادات بجانب البرنامج
    ContentRootPath = WindowsServiceHelpers.IsWindowsService() ? AppContext.BaseDirectory : null
});
builder.Services.AddWindowsService(options => options.ServiceName = "AlMamoun");
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    // مرشحات التقارير في العنوان، وقد تحمل مئات المعرّفات
    options.Limits.MaxRequestLineSize = 128 * 1024;
});

var auth = builder.Configuration.GetSection("Auth").Get<AuthOptions>() ?? new AuthOptions();
// الـ API المفتوح للتجارب على جهاز المطوّر وحده، مهما كُتب في الإعدادات
auth.Required |= !builder.Environment.IsDevelopment();

builder.Services
    .AddInfrastructure(
        builder.Configuration.GetConnectionString("AlMamoun")
            ?? throw new InvalidOperationException("ConnectionStrings:AlMamoun is missing in appsettings.json."),
        builder.Configuration.GetSection("Backup").Get<BackupOptions>() ?? new BackupOptions(),
        builder.Configuration.GetSection("Pictures").Get<PictureOptions>() ?? new PictureOptions())
    .AddApplication()
    .AddApi(auth);

var app = builder.Build();
app.UseApi();
app.Run();
