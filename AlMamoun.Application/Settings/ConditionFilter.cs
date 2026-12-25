using System.Globalization;
using System.Linq.Expressions;
using AlMamoun.Application.Materials;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Settings.Conditions;

namespace AlMamoun.Application.Settings;

/// <summary>
/// يطبّق الشرط المحفوظ على المواد أو الزبائن.
/// المصدر: prcGetMatsList و fnGetConditionStr2 و fnGetGroupAndParentsCond، و prcGetCustsList و fnGetCustConditionStr و fnGetCustDefPeiceCond.
/// </summary>
public sealed class ConditionFilter(IRepository<SavedCondition> conditions, IRepository<MaterialGroup> groups, IRepository<Account> accounts)
{
    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<Material>> ApplyAsync(IQueryable<Material> materials, Guid? conditionId, CancellationToken ct) =>
        await LoadAsync(conditionId, SavedConditionKind.Material, ct) is { } condition
            ? materials.Where(await BuildMaterialTestAsync(condition, ct))
            : materials;

    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<Customer>> ApplyAsync(IQueryable<Customer> customers, Guid? conditionId, CancellationToken ct) =>
        await LoadAsync(conditionId, SavedConditionKind.Customer, ct) is { } condition
            ? customers.Where(BuildCustomerTest(condition))
            : customers;

    /// <summary>يرمي خطأ إذا كان في الشرط ما لا يمكن تطبيقه.</summary>
    internal async Task EnsureApplicableAsync(SavedCondition condition, CancellationToken ct)
    {
        if (condition.Kind == SavedConditionKind.Material)
            await BuildMaterialTestAsync(condition, ct);
        else
            BuildCustomerTest(condition);
    }

    private async Task<SavedCondition?> LoadAsync(Guid? id, SavedConditionKind kind, CancellationToken ct)
    {
        if (id is null || id == Guid.Empty)
            return null;
        var condition = await conditions.GetRequiredAsync(id.Value, ct);
        if (condition.Kind != kind)
            throw new DomainException("ConditionKind", Messages.ConditionKindMismatch, condition);
        // الشرط الذي ليس فيه بنود يشمل الكل
        return condition.Items.Count > 0 ? condition : null;
    }

    // ── المواد ───────────────────────────────────────────────────────────────

    private async Task<Expression<Func<Material, bool>>> BuildMaterialTestAsync(SavedCondition condition, CancellationToken ct)
    {
        var groupTests = new Dictionary<Guid, Expression<Func<Material, bool>>>();
        foreach (var item in condition.Items)
            if ((MaterialConditionField)item.FieldNumber is MaterialConditionField.GroupName or MaterialConditionField.GroupCode)
            {
                var groupIds = await FindGroupsAsync(item, ct);
                groupTests[item.Id] = m => groupIds.Contains(m.GroupId);
            }

        return condition.Combine(
            item => groupTests.TryGetValue(item.Id, out var test) ? test : Test(condition, item, TextOf, NumberOf),
            Predicates.And, Predicates.Or);

        static Expression<Func<Material, string>>? TextOf(int field) => (MaterialConditionField)field switch
        {
            MaterialConditionField.Code => m => m.Code,
            MaterialConditionField.Name => m => m.Name,
            MaterialConditionField.LatinName => m => m.LatinName,
            MaterialConditionField.Barcode => m => m.Barcode,
            MaterialConditionField.Barcode2 => m => m.Barcode2,
            MaterialConditionField.Barcode3 => m => m.Barcode3,
            MaterialConditionField.Specification => m => m.Specification,
            MaterialConditionField.Dimensions => m => m.Dimensions,
            MaterialConditionField.Origin => m => m.Origin,
            MaterialConditionField.Position => m => m.Position,
            MaterialConditionField.Company => m => m.Company,
            MaterialConditionField.Model => m => m.Model,
            MaterialConditionField.Quality => m => m.Quality,
            MaterialConditionField.Provenance => m => m.Provenance,
            MaterialConditionField.Color => m => m.Color,
            _ => null
        };

        static Expression<Func<Material, decimal>>? NumberOf(int field) => (MaterialConditionField)field switch
        {
            MaterialConditionField.Whole => m => m.Whole,
            MaterialConditionField.Half => m => m.Half,
            MaterialConditionField.Retail => m => m.Retail,
            MaterialConditionField.Export => m => m.Export,
            MaterialConditionField.Vendor => m => m.Vendor,
            MaterialConditionField.EndUser => m => m.EndUser,
            MaterialConditionField.LowLimit => m => m.LowLimit,
            MaterialConditionField.HighLimit => m => m.HighLimit,
            MaterialConditionField.Vat => m => m.Vat,
            MaterialConditionField.Whole2 => m => m.Whole2,
            MaterialConditionField.Half2 => m => m.Half2,
            MaterialConditionField.Retail2 => m => m.Retail2,
            MaterialConditionField.Export2 => m => m.Export2,
            MaterialConditionField.Vendor2 => m => m.Vendor2,
            MaterialConditionField.EndUser2 => m => m.EndUser2,
            MaterialConditionField.Whole3 => m => m.Whole3,
            MaterialConditionField.Half3 => m => m.Half3,
            MaterialConditionField.Retail3 => m => m.Retail3,
            MaterialConditionField.Export3 => m => m.Export3,
            MaterialConditionField.Vendor3 => m => m.Vendor3,
            MaterialConditionField.EndUser3 => m => m.EndUser3,
            _ => null
        };
    }

    /// <summary>المجموعات التي تحقق الشرط هي أو إحدى المجموعات فوقها، أي كل ما تحت المجموعات المطابقة.</summary>
    private async Task<List<Guid>> FindGroupsAsync(SavedConditionItem item, CancellationToken ct)
    {
        Expression<Func<MaterialGroup, string>> field =
            (MaterialConditionField)item.FieldNumber == MaterialConditionField.GroupCode ? g => g.Code : g => g.Name;
        var matched = await groups.Query().Where(field.Then(TextTest(item.Operator, item.Value))).Select(g => g.Id).ToListAsync(ct);
        var children = (await groups.Query().AsNoTracking()
            .Select(g => new CardParent(g.Id, g.ParentId)).ToListAsync(ct)).ToLookup(g => g.ParentId, g => g.Id);
        return [.. Hierarchy.Expand(matched, id => children[id]).Select(g => g.Id)];
    }

    // ── الزبائن ──────────────────────────────────────────────────────────────

    private Expression<Func<Customer, bool>> BuildCustomerTest(SavedCondition condition)
    {
        var allAccounts = accounts.Query();
        return condition.Combine(
            item => (CustomerConditionField)item.FieldNumber == CustomerConditionField.DefaultPrice
                ? DefaultPriceTest(item)
                : Test(condition, item, TextOf, NumberOf),
            Predicates.And, Predicates.Or);

        Expression<Func<Customer, string>>? TextOf(int field) => (CustomerConditionField)field switch
        {
            CustomerConditionField.Name => c => c.CustomerName,
            CustomerConditionField.LatinName => c => c.LatinName,
            CustomerConditionField.Notes => c => c.Notes,
            CustomerConditionField.Phone => c => c.Phone1,
            CustomerConditionField.Phone2 => c => c.Phone2,
            CustomerConditionField.Mobile => c => c.Mobile,
            CustomerConditionField.Fax => c => c.Fax,
            CustomerConditionField.Telex => c => c.Telex,
            CustomerConditionField.Pager => c => c.Pager,
            CustomerConditionField.Email => c => c.Email,
            CustomerConditionField.HomePage => c => c.HomePage,
            CustomerConditionField.Country => c => c.Country,
            CustomerConditionField.City => c => c.City,
            CustomerConditionField.Area => c => c.Area,
            CustomerConditionField.Street => c => c.Street,
            CustomerConditionField.Address => c => c.Address,
            CustomerConditionField.PostBox => c => c.PostBox,
            CustomerConditionField.ZipCode => c => c.ZipCode,
            CustomerConditionField.Prefix => c => c.Prefix,
            CustomerConditionField.Suffix => c => c.Suffix,
            CustomerConditionField.Nationality => c => c.Nationality,
            CustomerConditionField.Gender => c => c.Gender,
            CustomerConditionField.Certificate => c => c.Certificate,
            CustomerConditionField.Job => c => c.Job,
            CustomerConditionField.JobCategory => c => c.JobCategory,
            CustomerConditionField.Hobbies => c => c.Hobbies,
            CustomerConditionField.UserField1 => c => c.UserField1,
            CustomerConditionField.UserField2 => c => c.UserField2,
            CustomerConditionField.UserField3 => c => c.UserField3,
            CustomerConditionField.UserField4 => c => c.UserField4,
            CustomerConditionField.AccountCode => c => allAccounts.Where(a => a.Id == c.AccountId).Select(a => a.Code).FirstOrDefault()!,
            _ => null
        };

        static Expression<Func<Customer, decimal>>? NumberOf(int field) =>
            (CustomerConditionField)field == CustomerConditionField.DiscountRatio ? c => c.DiscountRatio : null;
    }

    /// <summary>
    /// السعر الافتراضي يُختار باسمه، فيُبحث عن الاسم في لغات البرنامج كلها. النفي يستثني الأسعار التي طابقها الإثبات.
    /// </summary>
    private static Expression<Func<Customer, bool>> DefaultPriceTest(SavedConditionItem item)
    {
        // كل عملية نفي رقمها فردي ويسبقها إثباتها، حتى "لا يساوي"
        var isNegative = item.Operator <= ConditionOperator.NotEqual && (int)item.Operator % 2 == 1;
        var positive = isNegative ? item.Operator - 1 : item.Operator;
        var matched = SalePrices.Types.Where(type => NamesOf(type).Any(name => Matches(name, positive, item.Value))).Select(t => (int)t).ToList();
        if (matched.Count == 0)
            throw new DomainException("ConditionValue", Messages.ConditionPriceUnknown, item.Value);
        return isNegative ? c => !matched.Contains(c.DefaultPrice) : c => matched.Contains(c.DefaultPrice);
    }

    private static IEnumerable<string> NamesOf(MaterialPriceType type) =>
        new[] { "ar", "en", "tr" }.Select(language =>
            Messages.ResourceManager.GetString($"{nameof(MaterialPriceType)}_{type}", CultureInfo.GetCultureInfo(language))!);

    private static bool Matches(string name, ConditionOperator @operator, string value)
    {
        var compare = CultureInfo.InvariantCulture.CompareInfo;
        const CompareOptions options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        return @operator switch
        {
            ConditionOperator.Contains => compare.IndexOf(name, value, options) >= 0,
            ConditionOperator.StartsWith => compare.IsPrefix(name, value, options),
            ConditionOperator.EndsWith => compare.IsSuffix(name, value, options),
            ConditionOperator.Equal => compare.Compare(name, value, options) == 0,
            ConditionOperator.Greater => compare.Compare(name, value, options) > 0,
            ConditionOperator.GreaterOrEqual => compare.Compare(name, value, options) >= 0,
            ConditionOperator.Less => compare.Compare(name, value, options) < 0,
            _ => compare.Compare(name, value, options) <= 0
        };
    }

    // ── البند الواحد ─────────────────────────────────────────────────────────

    private static Expression<Func<T, bool>> Test<T>(
        SavedCondition condition, SavedConditionItem item,
        Func<int, Expression<Func<T, string>>?> textOf, Func<int, Expression<Func<T, decimal>>?> numberOf)
    {
        if (textOf(item.FieldNumber) is { } text)
            return text.Then(TextTest(item.Operator, item.Value));
        if (numberOf(item.FieldNumber) is not { } number)
            throw new DomainException("ConditionField", Messages.ConditionFieldNotSupported, condition, item.FieldNumber);
        // "يحتوي" و "يبدأ" و "ينتهي" على رقم تُطبَّق على نصه
        return item.Operator < ConditionOperator.Equal
            ? number.Then(n => n.ToString()).Then(TextTest(item.Operator, item.Value.Replace(",", "")))
            : number.Then(NumberTest(item.Operator, item.NumericValue ?? -1));
    }

    private static Expression<Func<string, bool>> TextTest(ConditionOperator @operator, string value)
    {
        var pattern = @operator switch
        {
            ConditionOperator.Contains or ConditionOperator.NotContains => $"%{value}%",
            ConditionOperator.StartsWith or ConditionOperator.NotStartsWith => $"{value}%",
            _ => $"%{value}"
        };
        return @operator switch
        {
            ConditionOperator.Contains or ConditionOperator.StartsWith or ConditionOperator.EndsWith => s => EF.Functions.Like(s, pattern),
            ConditionOperator.NotContains or ConditionOperator.NotStartsWith or ConditionOperator.NotEndsWith => s => !EF.Functions.Like(s, pattern),
            ConditionOperator.Equal => s => s == value,
            ConditionOperator.NotEqual => s => s != value,
            ConditionOperator.Greater => s => string.Compare(s, value) > 0,
            ConditionOperator.GreaterOrEqual => s => string.Compare(s, value) >= 0,
            ConditionOperator.Less => s => string.Compare(s, value) < 0,
            _ => s => string.Compare(s, value) <= 0
        };
    }

    private static Expression<Func<decimal, bool>> NumberTest(ConditionOperator @operator, decimal value) => @operator switch
    {
        ConditionOperator.Equal => n => n == value,
        ConditionOperator.NotEqual => n => n != value,
        ConditionOperator.Greater => n => n > value,
        ConditionOperator.GreaterOrEqual => n => n >= value,
        ConditionOperator.Less => n => n < value,
        _ => n => n <= value
    };
}
