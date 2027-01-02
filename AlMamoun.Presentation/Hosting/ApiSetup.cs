using System.Globalization;
using System.Text.Json.Serialization;
using AlMamoun.Application.Common;
using AlMamoun.Contracts.Common;
using AlMamoun.Kernel.Resources;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.OpenApi;

namespace AlMamoun.Presentation.Hosting;

public static class ApiSetup
{
    private static readonly string[] Languages = ["ar", "en", "tr"];

    public static IServiceCollection AddApi(this IServiceCollection services, AuthOptions? auth = null)
    {
        auth ??= new AuthOptions();
        // كل الردود JSON، حتى النص المفرد، ليقرأها الـ client بالطريقة نفسها
        services.AddControllers(options =>
            {
                options.OutputFormatters.RemoveType<StringOutputFormatter>();
                options.Filters.Add<ScreenFilter>();
                options.ModelMetadataDetailsProviders.Add(new RequiredDates());
            })
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
            new BadRequestObjectResult(new ApiError("Validation", Messages.RequestInvalid,
                [.. context.ModelState.SelectMany(field => field.Value!.Errors.Select(e => $"{field.Key}: {e.ErrorMessage}"))])));

        services.AddScoped<ICurrentUser, CurrentUser>();
        LoginCookie.Register(services, auth);
        services.AddLoginLimit(auth.LoginsPerMinute);

        // ── لغة الرسائل من الترويسة Accept-Language، والعربية إذا لم تُرسل ────────
        services.AddRequestLocalization(options =>
        {
            options.SupportedUICultures = [.. Languages.Select(l => new CultureInfo(l))];
            // تنسيق الأرقام والتواريخ ثابت، حتى لا يتغير مع اللغة
            options.SupportedCultures = [CultureInfo.InvariantCulture];
            options.DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture, new CultureInfo("ar"));
        });

        services.AddHostedService<DatabaseRecovery>();
        services.AddHostedService<BackupTimer>();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "AlMamoun API", Version = "v1" });
            foreach (var file in Directory.EnumerateFiles(AppContext.BaseDirectory, "AlMamoun.*.xml"))
                options.IncludeXmlComments(file);
        });
        return services;
    }

    public static void UseApi(this WebApplication app)
    {
        app.UseRequestLocalization();
        app.UseMiddleware<ErrorHandlerMiddleware>();
        app.Use(Network.RequireHttpsAsync);
        // وصف العمليات كلها لا يُعرض لمن على الشبكة
        app.UseWhen(Network.IsLocal, local =>
        {
            local.UseSwagger();
            local.UseSwaggerUI();
        });
        // قبل فحص المستخدم، لأنه يقرأ من القاعدة التي تُستبدل
        app.UseMiddleware<RestoreGuardMiddleware>();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseMiddleware<LinkedDatabaseMiddleware>();
        app.MapControllers();
    }
}

/// <summary>تاريخ في العنوان لا قيمة افتراضية له يجب أن يُرسل. دون ذلك يصل إلى القاعدة تاريخ لا تقبله.</summary>
internal sealed class RequiredDates : IBindingMetadataProvider
{
    public void CreateBindingMetadata(BindingMetadataProviderContext context)
    {
        if (context.Key is { MetadataKind: ModelMetadataKind.Parameter, ParameterInfo.HasDefaultValue: false } && context.Key.ModelType == typeof(DateTime))
            context.BindingMetadata.IsBindingRequired = true;
    }
}
