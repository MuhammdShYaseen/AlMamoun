using System.Globalization;
using System.Linq.Expressions;
using AlMamoun.Application.Materials;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Settings.Conditions;

namespace AlMamoun.Application.Settings;

/// <summary>
/// يطبّق الشرط المحفوظ على المواد أو الزبائن أو الفواتير أو الطلبيات أو السندات.
/// المصدر: prcGetMatsList و fnGetConditionStr2 و fnGetGroupAndParentsCond، و prcGetCustsList و fnGetCustConditionStr و fnGetCustDefPeiceCond،
/// و GetBillList و fnGetBillConditionStr، و prcGetOrdersList و fnGetOrderConditionStr، و prcGetEntriesList و fnGetEntryConditionStr. وللحقول الإضافية: fnGetCustFld و fnGetCustFldCondStr.
/// </summary>
public sealed class ConditionFilter(
    IRepository<SavedCondition> conditions,
    IRepository<MaterialGroup> groups,
    IRepository<Account> accounts,
    IRepository<Currency> currencies,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Material> allMaterials,
    IRepository<CostCenter> costCenters,
    IRepository<ChequeType> chequeTypes,
    IRepository<OrderInfo> orderInfos,
    CustomFieldEditor customFields,
    ICustomFieldStore customValues)
{
    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<Material>> ApplyAsync(IQueryable<Material> materials, Guid? conditionId, CancellationToken ct) =>
        await LoadAsync(conditionId, SavedConditionKind.Material, ct) is { } condition
            ? materials.Where(await BuildMaterialTestAsync(condition, ct))
            : materials;

    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<Customer>> ApplyAsync(IQueryable<Customer> customers, Guid? conditionId, CancellationToken ct) =>
        await LoadAsync(conditionId, SavedConditionKind.Customer, ct) is { } condition
            ? customers.Where(await BuildCustomerTestAsync(condition, ct))
            : customers;

    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<PaymentVoucher>> ApplyAsync(IQueryable<PaymentVoucher> vouchers, Guid? conditionId, CancellationToken ct) =>
        await LoadAsync(conditionId, SavedConditionKind.Voucher, ct) is { } condition
            ? vouchers.Where(await BuildVoucherTestAsync(condition, ct))
            : vouchers;

    /// <summary>الفواتير أو الطلبيات التي يحقق الشرط قلم واحد منها على الأقل.</summary>
    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<Bill>> ApplyAsync(
        IQueryable<Bill> bills, Guid? conditionId, CancellationToken ct, SavedConditionKind kind = SavedConditionKind.Bill)
    {
        if (conditionId is null || conditionId == Guid.Empty)
            return bills;
        var matched = (await ApplyAsync(BillLine.Of(bills), conditionId, ct, kind)).Select(l => l.Item.BillId);
        return bills.Where(b => matched.Contains(b.Id));
    }

    /// <param name="conditionId">إذا كان فارغاً تبقى القائمة كما هي.</param>
    internal async Task<IQueryable<BillLine>> ApplyAsync(
        IQueryable<BillLine> lines, Guid? conditionId, CancellationToken ct, SavedConditionKind kind = SavedConditionKind.Bill) =>
        await LoadAsync(conditionId, kind, ct) is { } condition
            ? lines.Where(await BuildBillTestAsync(condition, ct))
            : lines;

    /// <summary>يرمي خطأ إذا كان في الشرط ما لا يمكن تطبيقه.</summary>
    internal async Task EnsureApplicableAsync(SavedCondition condition, CancellationToken ct)
    {
        if (condition.Kind == SavedConditionKind.Material)
            await BuildMaterialTestAsync(condition, ct);
        else if (condition.Kind == SavedConditionKind.Customer)
            await BuildCustomerTestAsync(condition, ct);
        else if (condition.Kind is SavedConditionKind.Bill or SavedConditionKind.Order)
            await BuildBillTestAsync(condition, ct);
        else
            await BuildVoucherTestAsync(condition, ct);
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
        var ready = await BuildCustomFieldTestsAsync<Material>(condition, CustomFieldTarget.Material, ct);
        foreach (var item in condition.Items)
            if ((MaterialConditionField)item.FieldNumber is MaterialConditionField.GroupName or MaterialConditionField.GroupCode)
            {
                var groupIds = await FindGroupsAsync(item, ct);
                ready[item.Id] = m => groupIds.Contains(m.GroupId);
            }

        return condition.Combine(
            item => ready.TryGetValue(item.Id, out var test) ? test : Test(condition, item, TextOf, NumberOf),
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

    private async Task<Expression<Func<Customer, bool>>> BuildCustomerTestAsync(SavedCondition condition, CancellationToken ct)
    {
        var ready = await BuildCustomFieldTestsAsync<Customer>(condition, CustomFieldTarget.Customer, ct);
        var allAccounts = accounts.Query();
        return condition.Combine(
            item => ready.TryGetValue(item.Id, out var test) ? test
                : (CustomerConditionField)item.FieldNumber == CustomerConditionField.DefaultPrice ? DefaultPriceTest(item)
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
        var (isNegative, positive) = SplitNegation(item.Operator);
        var matched = SalePrices.Types.Where(type => InAllLanguages($"{nameof(MaterialPriceType)}_{type}").Any(name => Matches(name, positive, item.Value))).Select(t => (int)t).ToList();
        if (matched.Count == 0)
            throw new DomainException("ConditionValue", Messages.ConditionPriceUnknown, item.Value);
        return isNegative ? c => !matched.Contains(c.DefaultPrice) : c => matched.Contains(c.DefaultPrice);
    }

    // ── الفواتير والطلبيات ─────────────────────────────────────────────────────────────

    /// <summary>الشرط على القلم مع فاتورته. المبالغ بالعملة الأساسية كما هي مخزّنة.</summary>
    private async Task<Expression<Func<BillLine, bool>>> BuildBillTestAsync(SavedCondition condition, CancellationToken ct)
    {
        var (cards, centers, allCurrencies, infos) = (allMaterials.Query(), costCenters.Query(), currencies.Query(), orderInfos.Query());
        Expression<Func<BillLine, Bill>> billOf = l => l.Bill;
        var ready = (await BuildCustomFieldTestsAsync<Bill>(condition, CustomFieldTarget.Bill, ct)).ToDictionary(t => t.Key, t => billOf.Then(t.Value));
        foreach (var item in condition.Items)
            if (SameInBills(item.FieldNumber) == BillConditionField.PaymentMethod)
                ready[item.Id] = await PaymentMethodTestAsync(item, ct);
            else if (condition.IsDate(item) && item.Operator >= ConditionOperator.Equal)
                ready[item.Id] = DateOf(item.FieldNumber).Then(DateTest(item.Operator, item.DateValue ?? Entity.NoDate));

        return condition.Combine(item => ready.TryGetValue(item.Id, out var test) ? test : Test(condition, item, TextOf, NumberOf),
            Predicates.And, Predicates.Or);

        // حقول الطلبيات المشتركة مع الفواتير لها الاسم نفسه برقم آخر
        BillConditionField? SameInBills(int field) => condition.Kind != SavedConditionKind.Order ? (BillConditionField)field
            : Enum.TryParse<BillConditionField>(((OrderConditionField)field).ToString(), out var same) ? same : null;

        Expression<Func<BillLine, string>>? TextOf(int field) => SameInBills(field) switch
        {
            BillConditionField.CurrencyCode => l => allCurrencies.Where(c => c.Id == l.Item.CurrencyId).Select(c => c.Code).FirstOrDefault()!,
            BillConditionField.CurrencyName => l => allCurrencies.Where(c => c.Id == l.Item.CurrencyId).Select(c => c.Name).FirstOrDefault()!,
            BillConditionField.Class => l => l.Item.ClassName,
            BillConditionField.TextField1 => l => l.Bill.TextField1,
            BillConditionField.TextField2 => l => l.Bill.TextField2,
            BillConditionField.TextField3 => l => l.Bill.TextField3,
            BillConditionField.TextField4 => l => l.Bill.TextField4,
            // قلم بلا مركز كلفة يتبع مركز فاتورته
            BillConditionField.CostCenterCode => l => centers
                .Where(c => c.Id == (l.Item.CostCenterId == Guid.Empty ? l.Bill.CostCenterId : l.Item.CostCenterId)).Select(c => c.Code).FirstOrDefault() ?? "",
            BillConditionField.CostCenterName => l => centers
                .Where(c => c.Id == (l.Item.CostCenterId == Guid.Empty ? l.Bill.CostCenterId : l.Item.CostCenterId)).Select(c => c.Name).FirstOrDefault() ?? "",
            // "يحتوي" وأخواتها على نص التاريخ، بصيغة القيمة المحفوظة
            BillConditionField.ExpireDate or BillConditionField.ProductionDate => DateText(field),
            null => (OrderConditionField)field switch
            {
                OrderConditionField.Notes => l => l.Bill.Notes,
                OrderConditionField.ShippingCondition => l => infos.Where(i => i.OrderId == l.Bill.Id).Select(i => i.ShippingCondition).FirstOrDefault() ?? "",
                >= OrderConditionField.SuggestedShippingDate and <= OrderConditionField.ExpectedDeliveryDate => DateText(field),
                _ => null
            },
            _ => null
        };

        Expression<Func<BillLine, string>> DateText(int field) =>
            DateOf(field).Then(d => d.Day.ToString() + "-" + d.Month.ToString() + "-" + d.Year.ToString());

        Expression<Func<BillLine, decimal>>? NumberOf(int field) => SameInBills(field) switch
        {
            BillConditionField.Width => l => l.Item.Width,
            BillConditionField.Length => l => l.Item.Length,
            BillConditionField.Height => l => l.Item.Height,
            BillConditionField.BonusDiscount => l => l.Item.BonusDiscount,
            BillConditionField.Discount => l => l.Item.Discount,
            BillConditionField.Extra => l => l.Item.Extra,
            BillConditionField.SalesmanNumber => l => l.Bill.SalesmanNumber,
            BillConditionField.VendorNumber => l => l.Bill.VendorNumber,
            BillConditionField.UnitPrice => UnitPrice(),
            BillConditionField.DiscountRatio => DiscountRatio(),
            BillConditionField.Number => l => l.Bill.Number,
            BillConditionField.Vat => l => l.Bill.Vat,
            null when (OrderConditionField)field == OrderConditionField.Price => l => l.Item.Price,
            _ => null
        };

        Expression<Func<BillLine, decimal>> UnitPrice() => l => cards.Where(m => m.Id == l.Item.MaterialId)
            .Select(m => l.Item.Unit == MaterialUnit.Second && m.Unit2Factor != 0 ? l.Item.Price / m.Unit2Factor
                : l.Item.Unit == MaterialUnit.Third && m.Unit3Factor != 0 ? l.Item.Price / m.Unit3Factor : l.Item.Price).FirstOrDefault();

        Expression<Func<BillLine, decimal>> DiscountRatio() => l => cards.Where(m => m.Id == l.Item.MaterialId)
            .Select(m => l.Item.Quantity * l.Item.Price == 0 ? 0 : l.Item.Discount * 100 / (l.Item.Quantity * l.Item.Price)
                * (l.Item.Unit == MaterialUnit.Second && m.Unit2Factor != 0 ? m.Unit2Factor
                    : l.Item.Unit == MaterialUnit.Third && m.Unit3Factor != 0 ? m.Unit3Factor : 1)).FirstOrDefault();

        Expression<Func<BillLine, DateTime>> DateOf(int field) => SameInBills(field) switch
        {
            BillConditionField.ExpireDate => l => l.Item.ExpireDate,
            BillConditionField.ProductionDate => l => l.Item.ProductionDate,
            _ => (OrderConditionField)field switch
            {
                OrderConditionField.SuggestedShippingDate => InfoDate(i => i.SuggestedShippingDate),
                OrderConditionField.SuggestedArrivalDate => InfoDate(i => i.SuggestedArrivalDate),
                OrderConditionField.SuggestedDeliveryDate => InfoDate(i => i.SuggestedDeliveryDate),
                OrderConditionField.ApprovalDate => InfoDate(i => i.ApprovalDate),
                OrderConditionField.AgreedShippingDate => InfoDate(i => i.AgreedShippingDate),
                OrderConditionField.AgreedArrivalDate => InfoDate(i => i.AgreedArrivalDate),
                OrderConditionField.AgreedDeliveryDate => InfoDate(i => i.AgreedDeliveryDate),
                _ => InfoDate(i => i.ExpectedDeliveryDate)
            }
        };

        Expression<Func<BillLine, DateTime>> InfoDate(Expression<Func<OrderInfo, DateTime>> date) =>
            l => infos.Where(i => i.OrderId == l.Bill.Id).Select(date).FirstOrDefault();
    }

    private static Expression<Func<DateTime, bool>> DateTest(ConditionOperator @operator, DateTime value) => @operator switch
    {
        ConditionOperator.Equal => d => d == value,
        ConditionOperator.NotEqual => d => d != value,
        ConditionOperator.Greater => d => d > value,
        ConditionOperator.GreaterOrEqual => d => d >= value,
        ConditionOperator.Less => d => d < value,
        _ => d => d <= value
    };

    /// <summary>
    /// طريقة الدفع تُختار باسمها: نقدي أو آجل بأي لغة، أو اسم نمط الورقة المالية. المصدر: fnGetPayTypeCond.
    /// "لا يساوي" في الأصل يشمل كل الفواتير، لأن لكل طريقة اسمين، وهنا يستثني ما طابقه الإثبات.
    /// </summary>
    private async Task<Expression<Func<BillLine, bool>>> PaymentMethodTestAsync(SavedConditionItem item, CancellationToken ct)
    {
        var (isNegative, positive) = SplitNegation(item.Operator);
        var methods = new[] { PaymentMethod.Cash, PaymentMethod.Credit }.Where(m => InAllLanguages($"PaymentMethodNames_{m}")
            .SelectMany(names => names.Split('|')).Any(name => Matches(name, positive, item.Value))).ToList();
        var typeIds = (await chequeTypes.Query().AsNoTracking().Select(t => new { t.Id, t.Name, t.LatinName }).ToListAsync(ct))
            .Where(t => Matches(t.Name, positive, item.Value) || (t.LatinName.Length > 0 && Matches(t.LatinName, positive, item.Value)))
            .Select(t => t.Id).ToList();
        return isNegative
            ? l => !methods.Contains(l.Bill.PaymentMethod) && !typeIds.Contains(l.Bill.ChequeTypeId)
            : l => methods.Contains(l.Bill.PaymentMethod) || typeIds.Contains(l.Bill.ChequeTypeId);
    }

    // ── الأسماء التي تختلف حسب اللغة ─────────────────────────────────────────

    /// <summary>كل عملية نفي رقمها فردي ويسبقها إثباتها، حتى "لا يساوي".</summary>
    private static (bool IsNegative, ConditionOperator Positive) SplitNegation(ConditionOperator @operator)
    {
        var isNegative = @operator <= ConditionOperator.NotEqual && (int)@operator % 2 == 1;
        return (isNegative, isNegative ? @operator - 1 : @operator);
    }

    private static IEnumerable<string> InAllLanguages(string key) =>
        new[] { "ar", "en", "tr" }.Select(language => Messages.ResourceManager.GetString(key, CultureInfo.GetCultureInfo(language))!);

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

    // ── السندات ──────────────────────────────────────────────────────────────

    /// <summary>حقول السند الثابتة تُقرأ من قيده، والإضافية من السند نفسه.</summary>
    private async Task<Expression<Func<PaymentVoucher, bool>>> BuildVoucherTestAsync(SavedCondition condition, CancellationToken ct)
    {
        var ready = await BuildCustomFieldTestsAsync<PaymentVoucher>(condition, CustomFieldTarget.Voucher, ct);
        var allCurrencies = currencies.Query();
        return condition.Combine(item => ready.TryGetValue(item.Id, out var test) ? test : EntryTest(item), Predicates.And, Predicates.Or);

        Expression<Func<PaymentVoucher, bool>> EntryTest(SavedConditionItem item)
        {
            var matched = entries.Query().IgnoreAutoIncludes().Where(Test<JournalEntry>(condition, item, TextOf, _ => null)).Select(e => e.Id);
            var voucherIds = sources.Query()
                .Where(s => s.SourceType == JournalEntrySourceType.PaymentVoucher && matched.Contains(s.JournalEntryId)).Select(s => s.SourceId);
            return v => voucherIds.Contains(v.Id);
        }

        Expression<Func<JournalEntry, string>>? TextOf(int field) => (VoucherConditionField)field switch
        {
            VoucherConditionField.CurrencyCode => e => allCurrencies.Where(c => c.Id == e.CurrencyId).Select(c => c.Code).FirstOrDefault()!,
            VoucherConditionField.CurrencyName => e => allCurrencies.Where(c => c.Id == e.CurrencyId).Select(c => c.Name).FirstOrDefault()!,
            VoucherConditionField.Notes => e => e.Notes,
            _ => null
        };
    }

    // ── الحقول الإضافية ──────────────────────────────────────────────────────

    /// <summary>
    /// شروط البنود التي على حقول إضافية، بمعرّف البند. السجل الذي ليست له قيمة لا يحقق أي شرط على الحقل، كما في الأصل.
    /// </summary>
    private async Task<Dictionary<Guid, Expression<Func<T, bool>>>> BuildCustomFieldTestsAsync<T>(
        SavedCondition condition, CustomFieldTarget target, CancellationToken ct) where T : AggregateRoot
    {
        var tests = new Dictionary<Guid, Expression<Func<T, bool>>>();
        if (!condition.Items.Any(i => i.IsCustomField))
            return tests;

        var (table, fields) = await customFields.GetConditionFieldsAsync(target, ct);
        foreach (var item in condition.Items.Where(i => i.IsCustomField))
        {
            if (!fields.TryGetValue(item.FieldNumber, out var field))
                throw new DomainException("ConditionField", Messages.ConditionFieldNotSupported, condition, item.FieldNumber);
            var owners = customValues.FindOwners(table, field, item.Operator, field.ToConditionValue(item.Operator, item.Value));
            tests[item.Id] = card => owners.Contains(card.Id);
        }
        return tests;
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
