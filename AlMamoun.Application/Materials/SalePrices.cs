using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>أسعار البيع الستة في بطاقة المادة.</summary>
internal static class SalePrices
{
    public static readonly MaterialPriceType[] Types =
    [
        MaterialPriceType.Whole, MaterialPriceType.Half, MaterialPriceType.Export, MaterialPriceType.Vendor,
        MaterialPriceType.Retail, MaterialPriceType.EndUser
    ];

    public static MaterialPrices Read(Func<MaterialPriceType, decimal> priceOf) => new(
        priceOf(MaterialPriceType.Whole), priceOf(MaterialPriceType.Half), priceOf(MaterialPriceType.Export),
        priceOf(MaterialPriceType.Vendor), priceOf(MaterialPriceType.Retail), priceOf(MaterialPriceType.EndUser));

    public static decimal? Of(this MaterialPricesRequest? prices, MaterialPriceType type) => type switch
    {
        MaterialPriceType.Whole => prices?.Whole,
        MaterialPriceType.Half => prices?.Half,
        MaterialPriceType.Export => prices?.Export,
        MaterialPriceType.Vendor => prices?.Vendor,
        MaterialPriceType.Retail => prices?.Retail,
        MaterialPriceType.EndUser => prices?.EndUser,
        _ => null
    };
}
