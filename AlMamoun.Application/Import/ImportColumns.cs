using AlMamoun.Contracts.DTOs.Import;

namespace AlMamoun.Application.Import;

/// <summary>الأعمدة المقبولة لكل نوع، واللازم منها. المصدر: الوثائق الرسمية، دون ما لا حقل له في القاعدة.</summary>
internal static class ImportColumns
{
    private static readonly Dictionary<ImportKind, (ImportColumn Column, bool IsRequired, int? Group)[]> All = new()
    {
        [ImportKind.Customers] =
        [
            (ImportColumn.Name, true, null), (ImportColumn.AccountCode, false, null), (ImportColumn.ParentCode, false, null),
            (ImportColumn.ParentName, false, null), (ImportColumn.FinalAccountCode, false, null), (ImportColumn.BudgetCredit, false, null),
            (ImportColumn.BudgetDebit, false, null), (ImportColumn.CurrencyCode, false, null), (ImportColumn.LatinName, false, null),
            (ImportColumn.Prefix, false, null), (ImportColumn.Suffix, false, null), (ImportColumn.Nationality, false, null),
            (ImportColumn.Phone, false, null), (ImportColumn.Phone2, false, null), (ImportColumn.Fax, false, null),
            (ImportColumn.Telex, false, null), (ImportColumn.Mobile, false, null), (ImportColumn.Pager, false, null),
            (ImportColumn.Email, false, null), (ImportColumn.HomePage, false, null), (ImportColumn.Notes, false, null),
            (ImportColumn.DiscountRatio, false, null), (ImportColumn.DefaultPrice, false, null), (ImportColumn.Gender, false, null),
            (ImportColumn.Certificate, false, null), (ImportColumn.Job, false, null), (ImportColumn.JobCategory, false, null),
            (ImportColumn.DateOfBirth, false, null), (ImportColumn.Barcode, false, null), (ImportColumn.UserField1, false, null),
            (ImportColumn.UserField2, false, null), (ImportColumn.UserField3, false, null), (ImportColumn.UserField4, false, null),
            (ImportColumn.IsHidden, false, null), (ImportColumn.Head, false, null), (ImportColumn.Country, false, null),
            (ImportColumn.City, false, null), (ImportColumn.Area, false, null), (ImportColumn.Street, false, null),
            (ImportColumn.Address, false, null), (ImportColumn.PostBox, false, null), (ImportColumn.ZipCode, false, null)
        ],
        [ImportKind.Accounts] =
        [
            (ImportColumn.Code, true, null), (ImportColumn.Name, true, null), (ImportColumn.FinalAccountCode, true, null),
            (ImportColumn.ParentCode, false, null), (ImportColumn.LatinName, false, null), (ImportColumn.AccountType, false, null),
            (ImportColumn.Notes, false, null), (ImportColumn.CurrencyCode, false, null), (ImportColumn.BudgetSide, false, null),
            (ImportColumn.Budget, false, null)
        ],
        [ImportKind.Materials] =
        [
            (ImportColumn.Code, true, null), (ImportColumn.Name, true, null), (ImportColumn.GroupCode, true, 1),
            (ImportColumn.GroupName, true, 1), (ImportColumn.GroupLatinName, false, null), (ImportColumn.LatinName, false, null),
            (ImportColumn.Barcode, false, null), (ImportColumn.Barcode2, false, null), (ImportColumn.Barcode3, false, null),
            (ImportColumn.Specification, false, null), (ImportColumn.MaterialType, false, null), (ImportColumn.Unit1, false, null),
            (ImportColumn.Unit2, false, null), (ImportColumn.Unit2Factor, false, null), (ImportColumn.Unit2FactorIsVariable, false, null),
            (ImportColumn.Unit3, false, null), (ImportColumn.Unit3Factor, false, null), (ImportColumn.Unit3FactorIsVariable, false, null),
            (ImportColumn.DefaultUnit, false, null), (ImportColumn.WholePrice, false, null), (ImportColumn.HalfPrice, false, null),
            (ImportColumn.ExportPrice, false, null), (ImportColumn.VendorPrice, false, null), (ImportColumn.RetailPrice, false, null),
            (ImportColumn.EndUserPrice, false, null), (ImportColumn.WholePrice2, false, null), (ImportColumn.HalfPrice2, false, null),
            (ImportColumn.ExportPrice2, false, null), (ImportColumn.VendorPrice2, false, null), (ImportColumn.RetailPrice2, false, null),
            (ImportColumn.EndUserPrice2, false, null), (ImportColumn.WholePrice3, false, null), (ImportColumn.HalfPrice3, false, null),
            (ImportColumn.ExportPrice3, false, null), (ImportColumn.VendorPrice3, false, null), (ImportColumn.RetailPrice3, false, null),
            (ImportColumn.EndUserPrice3, false, null), (ImportColumn.LastPrice, false, null), (ImportColumn.CurrencyCode, false, null),
            (ImportColumn.CurrencyRate, false, null), (ImportColumn.PriceBasis, false, null), (ImportColumn.Bonus, false, null),
            (ImportColumn.BonusOne, false, null), (ImportColumn.IsHidden, false, null), (ImportColumn.Dimensions, false, null),
            (ImportColumn.Position, false, null), (ImportColumn.Company, false, null), (ImportColumn.Origin, false, null),
            (ImportColumn.Model, false, null), (ImportColumn.Quality, false, null), (ImportColumn.Provenance, false, null),
            (ImportColumn.Color, false, null), (ImportColumn.VatRatio, false, null), (ImportColumn.OrderLimit, false, null),
            (ImportColumn.LowLimit, false, null), (ImportColumn.HighLimit, false, null), (ImportColumn.HasExpireDate, false, null),
            (ImportColumn.HasProductionDate, false, null), (ImportColumn.Security, false, null), (ImportColumn.HasSerialNumbers, false, null),
            (ImportColumn.ForceSerialOnInput, false, null), (ImportColumn.ForceSerialOnOutput, false, null)
        ],
        [ImportKind.Bills] =
        [
            (ImportColumn.BillNumber, true, null), (ImportColumn.Date, true, null), (ImportColumn.AccountCode, true, 1),
            (ImportColumn.AccountName, true, 1), (ImportColumn.StoreCode, true, 2), (ImportColumn.StoreName, true, 2),
            (ImportColumn.MaterialCode, true, 3), (ImportColumn.MaterialName, true, 3), (ImportColumn.Quantity, true, null),
            (ImportColumn.CustomerName, false, null), (ImportColumn.BranchCode, false, 4), (ImportColumn.BranchName, false, 4),
            (ImportColumn.CostCenterCode, false, 5), (ImportColumn.CostCenterName, false, 5), (ImportColumn.CurrencyCode, false, null),
            (ImportColumn.CurrencyRate, false, null), (ImportColumn.PaymentType, false, null), (ImportColumn.DueDate, false, null),
            (ImportColumn.Notes, false, null), (ImportColumn.ItemNotes, false, null), (ImportColumn.Quantity2, false, null),
            (ImportColumn.Quantity3, false, null), (ImportColumn.Price, false, null), (ImportColumn.Unit, false, null),
            (ImportColumn.BonusQuantity, false, null), (ImportColumn.DiscountPercent, false, 6), (ImportColumn.Discount, false, 6),
            (ImportColumn.ExtraPercent, false, 7), (ImportColumn.Extra, false, 7), (ImportColumn.ExpireDate, false, null),
            (ImportColumn.Class, false, null)
        ]
    };

    public static IReadOnlyList<ImportColumnInfo> Of(ImportKind kind) =>
        [.. All[kind].Select(c => new ImportColumnInfo(c.Column, c.Column.ToText(), c.IsRequired, c.Group))];
}
