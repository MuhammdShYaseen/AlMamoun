using System.Globalization;
using System.Text.Json.Serialization;
using AlMamoun.Application.Common;
using AlMamoun.Domain.Resources;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace AlMamoun.Presentation.Hosting;

public static class ApiSetup
{
    /// <summary>لما لا يجوز لمفتاح القراءة حتى لو كان الطلب GET، مثل تنزيل نسخة احتياطية كاملة.</summary>
    public const string FullAccess = "FullAccess";

    private static readonly string[] Languages = ["ar", "en", "tr"];

    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
            new BadRequestObjectResult(new ApiError("Validation", Messages.RequestInvalid,
                [.. context.ModelState.SelectMany(field => field.Value!.Errors.Select(e => $"{field.Key}: {e.ErrorMessage}"))])));

        // ── الدخول ────────────────────────────────────────────────────────────
        services.AddSingleton<ApiKeyStore>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddAuthentication(ApiKeyHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, ApiKeyHandler>(ApiKeyHandler.SchemeName, null);
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser()
                .RequireAssertion(context => !IsReadOnly(context)
                    || (context.Resource is HttpContext http && HttpMethods.IsGet(http.Request.Method)))
                .Build())
            .AddPolicy(FullAccess, policy => policy.RequireAuthenticatedUser().RequireAssertion(context => !IsReadOnly(context)));

        // ── لغة الرسائل من الترويسة Accept-Language، والعربية إذا لم تُرسل ────────
        services.AddRequestLocalization(options =>
        {
            options.SupportedUICultures = [.. Languages.Select(l => new CultureInfo(l))];
            // تنسيق الأرقام والتواريخ ثابت، حتى لا يتغير مع اللغة
            options.SupportedCultures = [CultureInfo.InvariantCulture];
            options.DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture, new CultureInfo("ar"));
        });

        services.AddHostedService<DatabaseRecovery>();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "AlMamoun API", Version = "v1" });
            foreach (var file in Directory.EnumerateFiles(AppContext.BaseDirectory, "AlMamoun.*.xml"))
                options.IncludeXmlComments(file);
            options.AddSecurityDefinition(ApiKeyHandler.SchemeName, new OpenApiSecurityScheme
            {
                Name = ApiKeyHandler.HeaderName, In = ParameterLocation.Header, Type = SecuritySchemeType.ApiKey
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(ApiKeyHandler.SchemeName, document)] = []
            });
        });
        return services;
    }

    public static void UseApi(this WebApplication app)
    {
        // حتى يُنشأ ملف المفاتيح عند التشغيل، لا عند أول طلب
        app.Services.GetRequiredService<ApiKeyStore>();

        app.UseRequestLocalization();
        app.UseMiddleware<ErrorHandlerMiddleware>();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseMiddleware<RestoreGuardMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }

    private static bool IsReadOnly(AuthorizationHandlerContext context) => context.User.HasClaim(ApiKeyHandler.ReadOnlyClaim, "true");
}
