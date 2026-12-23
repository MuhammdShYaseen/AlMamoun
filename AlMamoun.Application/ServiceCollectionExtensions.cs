using AlMamoun.Application.Accounts;
using AlMamoun.Application.Bills;
using AlMamoun.Application.Cheques;
using AlMamoun.Application.CostCenters;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Customers;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Reports;
using AlMamoun.Application.Stores;
using AlMamoun.Application.Vouchers;
using Microsoft.Extensions.DependencyInjection;

namespace AlMamoun.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// يسجل خدمات التطبيق. يلزم معها AddInfrastructure، وتسجيل ICurrentUser في طبقة الـ API.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // ── البطاقات ──────────────────────────────────────────────────────────
        services.AddScoped<AccountService>();
        services.AddScoped<CostCenterService>();
        services.AddScoped<CurrencyService>();
        services.AddScoped<CustomerService>();
        services.AddScoped<MaterialService>();
        services.AddScoped<MaterialGroupService>();
        services.AddScoped<StoreService>();

        // ── الأنماط ───────────────────────────────────────────────────────────
        services.AddScoped<BillTypeService>();
        services.AddScoped<VoucherTypeService>();
        services.AddScoped<ChequeTypeService>();

        // ── الحركات ───────────────────────────────────────────────────────────
        services.AddScoped<JournalEntryService>();
        services.AddScoped<VoucherService>();
        services.AddScoped<BillService>();
        services.AddScoped<ChequeService>();
        services.AddScoped<ReportService>();

        // ── أدوات مشتركة بين الخدمات ──────────────────────────────────────────
        services.AddScoped<Ledger>();
        services.AddScoped<BillStock>();
        return services;
    }
}
