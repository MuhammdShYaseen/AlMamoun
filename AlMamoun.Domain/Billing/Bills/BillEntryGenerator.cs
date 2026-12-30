using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Billing.Bills;

/// <summary>حسابات العرض لقلم دخل في عرض أو عقد. الحساب الفارغ يعني حساب القلم المعتاد.</summary>
/// <param name="ContractDiscount">حصة العقد من حسم القلم، وتُسجّل على حساب العقد وحدها.</param>
public sealed record BillItemOffer(Guid MaterialAccountId, Guid DiscountAccountId, Guid ContractDiscountAccountId, decimal ContractDiscount);

/// <summary>
/// يولّد قيد الفاتورة. المصدر: prcBill_genEntry.
/// لا يشمل عروض نقاط البيع.
/// إذا كان النمط بجرد مستمر فيجب ترحيل الفاتورة إلى المستودعات قبل التوليد، لأن قيد الكلفة يحتاج إلى السعر الوسطي.
/// </summary>
/// <param name="findMaterial">يعيد المادة.</param>
/// <param name="findAccounts">الحسابات الخاصة بهذا النمط (ma000): (النمط، المادة أو المجموعة أو المستخدم). يعيد null إذا لم توجد.</param>
/// <param name="distribution">توزيع الحسابات ومراكز الكلفة التوزيعية.</param>
/// <param name="findAssetAccount">حساب الأصل الثابت المرتبط بالمادة، أو Guid.Empty.</param>
/// <param name="findOffer">حسابات العرض أو العقد الذي دخل فيه القلم، أو null.</param>
public sealed class BillEntryGenerator(
    Func<Guid, Material> findMaterial,
    Func<Guid, Guid, MaterialAccounts?> findAccounts,
    EntryDistribution distribution,
    Func<Guid, Guid>? findAssetAccount = null,
    Func<BillItem, BillItemOffer?>? findOffer = null)
{
    /// <summary>ترتيب الأسطر داخل القيد، بقيم الأصل نفسها.</summary>
    private enum Section
    {
        Material = 1, FirstPaymentOnCustomer = 3, ItemsDiscount = 4, Customer = 6, CustomerItemsDiscount = 8,
        FirstPayment = 9, CustomerDiscount = 10, Extra = 11, CustomerExtra = 13, Discount = 14, Vat = 15,
        Cost = 16, Stock = 17, CustomerVat = 18, Bonus = 19, BonusContra = 20, Tax = 21, TaxContra = 22
    }

    /// <summary>قلم الفاتورة مع كمياته بوحدته وحساباته النهائية.</summary>
    /// <param name="Quantity">تشمل الهدايا إذا كان النمط يعدّها من المبيعات.</param>
    private sealed record Row(
        BillItem Item, Material Material, decimal Quantity, decimal Bonus, Guid CostCenterId,
        Guid MaterialAccount, Guid DiscountAccount, Guid ExtraAccount, Guid VatAccount, Guid StockAccount,
        Guid CostAccount, Guid BonusAccount, Guid BonusContraAccount, Guid CashAccount,
        Guid ContractDiscountAccount, decimal ContractDiscount)
    {
        public decimal Value => Item.Price * Quantity;
        public string Name => LocalName.Of(Material.Name, Material.LatinName);
    }

    /// <param name="customer">زبون الفاتورة، أو null.</param>
    /// <param name="taxes">ضرائب المبيعات المعرّفة على النمط.</param>
    /// <returns>null إذا كان النمط لا يولّد قيداً أو كانت الفاتورة بلا قيم.</returns>
    public GeneratedEntry? Generate(
        Bill bill, BillType type, Customer? customer, IReadOnlyList<BillTypeSalesTax> taxes, int entryNumber)
    {
        if (type.NoEntry)
            return null;

        var work = new Work(bill, type, customer, distribution);
        var rows = bill.Items.Select(i => ToRow(i, bill, type, customer, work.CustomerAccount)).ToList();

        AddItems(work, rows);
        AddVat(work, rows);
        AddFirstPayment(work);
        AddAdjustments(work, rows);
        if (type.ContinuousInventory && bill.IsPosted)
            AddCost(work, rows);
        if (type.DefaultBonusPrice > EntryPriceSource.None || type.ConsideredGiftsOfSales)
            AddBonus(work, rows);
        if (type.UseSalesTax)
            AddSalesTaxes(work, rows, taxes);

        return work.Build(entryNumber);
    }

    /// <summary>الحسابات التي يُسجّل عليها قلم، لمطابقة القيد. المصدر: repBillEntriesMoveByPrice.</summary>
    public Guid AccountOf(CheckedAccount account, BillItem item, Bill bill, BillType type)
    {
        var row = ToRow(item, bill, type, null, Guid.Empty);
        return account switch
        {
            CheckedAccount.Cost => row.CostAccount,
            CheckedAccount.Bonus => row.BonusAccount,
            _ => row.MaterialAccount
        };
    }

    // ── الأقلام ──────────────────────────────────────────────────────────────

    private static void AddItems(Work w, List<Row> rows)
    {
        var single = w.SingleAccounts(rows);
        foreach (var r in rows.Where(r => r.Value > 0))
        {
            var name = w.Note(r.Item.Notes.Length == 0 ? r.Name : $"{r.Name}-{r.Item.Notes}");
            var customerNote = w.Type is { ShortEntry: false, GenerateContraAccount: true } ? name : w.BillNote;

            w.AddItemLine(Section.Material, r, w.Direction * r.Value, r.MaterialAccount, r.CashAccount, name, itemCurrency: true);
            w.AddCustomerLine(Section.Customer, r, -w.Direction * r.Value, single.Material, customerNote, itemCurrency: true);

            var discount = r.Item.Discount + r.Item.BonusDiscount - r.ContractDiscount;
            var discountNote = w.Note(string.Format(Messages.NoteItemDiscount, r.Name));
            w.AddItemLine(Section.ItemsDiscount, r, -w.Direction * discount, r.DiscountAccount, r.CashAccount, discountNote);
            w.AddCustomerLine(Section.CustomerItemsDiscount, r, w.Direction * discount,
                w.Type.ShortEntry ? single.Material : single.Discount, w.BillNote);
            w.AddItemLine(Section.ItemsDiscount, r, -w.Direction * r.ContractDiscount, r.ContractDiscountAccount, r.CashAccount, discountNote);
            w.AddCustomerLine(Section.CustomerItemsDiscount, r, w.Direction * r.ContractDiscount,
                w.Type.ShortEntry ? single.Material : r.ContractDiscountAccount, w.BillNote);

            w.AddItemLine(Section.ItemsDiscount, r, w.Direction * r.Item.Extra, r.ExtraAccount, r.CashAccount,
                w.Note(string.Format(Messages.NoteItemExtra, r.Name)));
            w.AddCustomerLine(Section.CustomerItemsDiscount, r, -w.Direction * r.Item.Extra,
                w.Type.ShortEntry ? single.Material : single.Extra, w.BillNote);
        }
    }

    private void AddVat(Work w, List<Row> rows)
    {
        if (w.Type.VatSystem == VatSystem.None)
            return;

        foreach (var r in rows.Where(r => r.Item.Vat > 0))
        {
            var note = w.Note(string.Format(Messages.NoteItemVat, r.Name, w.TypeName, w.Bill.Number));
            w.AddItemLine(Section.Vat, r, w.Direction * r.Item.Vat, r.VatAccount, r.CashAccount, note);
            w.AddCustomerLine(Section.CustomerVat, r, -w.Direction * r.Item.Vat,
                w.Type.ShortEntry ? r.MaterialAccount : r.VatAccount, note, index: r.Item.Number);

            if (!w.Type.IsApplyTaxOnGifts || r.Bonus == 0)
                continue;
            var giftVat = w.Direction * BonusPrice(w, rows, r) * r.Bonus * r.Material.Vat / 100;
            var giftNote = w.Note(string.Format(Messages.NoteBonus, note));
            w.AddItemLine(Section.Vat, r, giftVat, r.VatAccount, r.BonusAccount, giftNote, linkItem: false);
            w.AddItemLine(Section.Vat, r, -giftVat, r.BonusAccount, r.VatAccount, giftNote, linkItem: false);
        }
    }

    // ── الدفعة الأولى وحسميات الفاتورة وإضافاتها ─────────────────────────────

    private static void AddFirstPayment(Work w)
    {
        var bill = w.Bill;
        if (bill.FirstPayment <= 0)
            return;

        var isFull = bill.FirstPayment == bill.NetTotal;
        w.AddBillLine(Section.FirstPaymentOnCustomer, w.Direction * bill.FirstPayment, w.CustomerAccount, w.FirstPaymentAccount,
            string.Format(isFull ? Messages.NoteFullPayment : Messages.NoteFirstPayment, w.TypeName, bill.Number));
        w.AddBillLine(Section.FirstPayment, -w.Direction * bill.FirstPayment, w.FirstPaymentAccount, w.CustomerAccount,
            string.Format(Messages.NoteFirstPayment, w.TypeName, bill.Number));
    }

    private static void AddAdjustments(Work w, List<Row> rows)
    {
        var single = w.SingleAccounts(rows);
        foreach (var a in w.Bill.Adjustments)
        {
            var hasContra = a.ContraAccountId != Guid.Empty;
            var payer = hasContra ? a.ContraAccountId : w.CustomerAccount;
            var note = hasContra ? a.Notes : w.Note(a.Notes);
            var contra = w.Type.ShortEntry ? single.Material : a.AccountId;

            w.AddAdjustmentLine(Section.CustomerDiscount, a, w.Direction * a.Discount, payer, contra, note, forCustomer: true);
            w.AddAdjustmentLine(Section.CustomerExtra, a, -w.Direction * a.Extra, payer, a.AccountId, a.Notes, forCustomer: true);

            // الحسم يوزع على الأقلام حسب صافي قيمتها، حتى يعرف أثره على كل مادة
            Spread(Section.Discount, -w.Direction * a.Discount, r => w.NetValue(r) - r.Item.Discount);
            Spread(Section.Extra, w.Direction * a.Extra, r => w.NetValue(r) + r.Item.Extra);

            void Spread(Section section, decimal amount, Func<Row, decimal> weight)
            {
                var total = w.Type.ShortEntry ? 0 : rows.Sum(weight);
                if (total == 0)
                {
                    w.AddAdjustmentLine(section, a, amount, a.AccountId, payer, note, forCustomer: false);
                    return;
                }
                foreach (var r in rows)
                    w.AddAdjustmentLine(section, a, amount * weight(r) / total, a.AccountId,
                        hasContra ? payer : r.CashAccount,
                        a.Notes.Length == 0 ? r.Name : $"{a.Notes} _ {r.Name}", forCustomer: false, r.Item.Id);
            }
        }
    }

    // ── الجرد المستمر والهدايا وضريبة المبيعات ───────────────────────────────

    private static void AddCost(Work w, List<Row> rows)
    {
        foreach (var r in rows)
        {
            var price = AveragePrice(rows, r, x => PriceOf(w, x, w.Type.DefaultCostPrice));
            var note = r.Item.Notes.Length == 0 ? r.Name : $"{r.Name}-{r.Item.Notes}";
            if (w.Type.ConsideredGiftsOfSales)
            {
                Add(price * (r.Quantity - r.Bonus), note);
                Add(price * r.Bonus, string.Format(Messages.NoteBonus, note));
            }
            else
                Add(price * r.Quantity, note);

            void Add(decimal amount, string text)
            {
                w.AddItemLine(Section.Cost, r, -w.Direction * amount, r.CostAccount, r.StockAccount, w.Note(text));
                w.AddItemLine(Section.Stock, r, w.Direction * amount, r.StockAccount, r.CostAccount, w.Note(text), costToCustomer: true);
            }
        }
    }

    private static void AddBonus(Work w, List<Row> rows)
    {
        var (bonus, contra) = w.Direction == 1
            ? (Section.Bonus, Section.BonusContra)
            : (Section.BonusContra, Section.Bonus);

        foreach (var r in rows.Where(r => r.Bonus != 0))
        {
            var amount = BonusPrice(w, rows, r) * r.Bonus;
            var contraAccount = w.Type.ConsideredGiftsOfSales ? r.CashAccount : r.BonusContraAccount;
            var note = w.Note(string.Format(Messages.NoteBonus, r.Item.Notes.Length == 0 ? r.Name : $"{r.Name}-{r.Item.Notes}"));

            w.AddItemLine(bonus, r, -w.Direction * amount, r.BonusAccount, contraAccount, note);
            w.AddItemLine(contra, r, w.Direction * amount, contraAccount, r.BonusAccount, note, costToCustomer: true);
        }
    }

    private static void AddSalesTaxes(Work w, List<Row> rows, IReadOnlyList<BillTypeSalesTax> taxes)
    {
        var section = w.Direction == 1 ? Section.TaxContra : Section.Tax;
        foreach (var t in taxes.Where(t => t.BillTypeId == w.Type.Id))
        foreach (var r in rows)
        {
            var sign = t.IsWithheld ? -w.Direction : w.Direction;
            var amount = sign * TaxAmount(w, r, t);
            var note = string.Format(Messages.NoteSalesTax, t.Name, r.Name);
            w.AddTaxLine(section, t, amount, t.AccountId, r.CashAccount, note);
            w.AddTaxLine(section, t, -amount, r.CashAccount, t.AccountId, Messages.NoteSalesTaxTotal);

            if (!t.IsPercent || !w.Type.IsApplyTaxOnGifts || r.Bonus == 0)
                continue;
            var giftTax = sign * BonusPrice(w, rows, r) * r.Bonus * t.Value / 100;
            var giftNote = w.Note(string.Format(Messages.NoteBonus, note));
            w.AddItemLine(Section.Vat, r, giftTax, t.AccountId, r.BonusAccount, giftNote, linkItem: false);
            w.AddItemLine(Section.Vat, r, -giftTax, r.BonusAccount, t.AccountId, giftNote, linkItem: false);
        }
    }

    /// <summary>المبلغ الثابت على الفاتورة يوزع على الأقلام، والنسبة من قيمة كل قلم.</summary>
    private static decimal TaxAmount(Work w, Row r, BillTypeSalesTax tax)
    {
        var value = r.Item.Price * w.SoldQuantity(r);
        if (!tax.IsPercent)
            return w.Bill.Total == 0 ? 0 : tax.Value * value / w.Bill.Total;

        if (!w.Type.TaxBeforeDiscount)
            value -= r.Item.Discount + r.Item.TotalDiscountPercent;
        if (!w.Type.TaxBeforeExtra)
            value += r.Item.Extra + r.Item.TotalExtraPercent;
        return value * tax.Value / 100;
    }

    // ── الأسعار ──────────────────────────────────────────────────────────────

    private static decimal BonusPrice(Work w, List<Row> rows, Row row) => w.Type.ConsideredGiftsOfSales
        ? row.Item.Price
        : AveragePrice(rows, row, r =>
        {
            var price = PriceOf(w, r, w.Type.DefaultBonusPrice);
            return w.Type.VatSystem == VatSystem.Included ? price / (1 + r.Material.Vat / 100) : price;
        });

    /// <summary>إذا تكررت المادة بالوحدة نفسها في الفاتورة يؤخذ متوسط أسعارها.</summary>
    private static decimal AveragePrice(List<Row> rows, Row row, Func<Row, decimal> price) =>
        rows.Where(r => r.Item.MaterialId == row.Item.MaterialId && r.Item.Unit == row.Item.Unit).Average(price);

    private static decimal PriceOf(Work w, Row r, EntryPriceSource source)
    {
        var unit = r.Item.Unit;
        switch (source)
        {
            case EntryPriceSource.Cost:
                var quantity = w.SoldQuantity(r) + r.Bonus;
                if (quantity == 0)
                    return 0;
                var discount = w.Type.DiscountAffectsProfit ? r.Item.Quantity * r.Item.UnitDiscount(w.Bill, r.Material) : 0;
                var extra = w.Type.ExtraAffectsProfit ? r.Item.Quantity * r.Item.UnitExtra(w.Bill, r.Material) : 0;
                return (r.Item.Price * w.SoldQuantity(r) - r.Item.Profits - discount + extra) / quantity;
            case EntryPriceSource.BillPrice or EntryPriceSource.BillUnitPrice:
                return r.Item.Price;
            case EntryPriceSource.LastPrice:
                return unit switch
                {
                    MaterialUnit.Second => r.Material.LastPrice2,
                    MaterialUnit.Third => r.Material.LastPrice3,
                    _ => r.Material.LastPrice
                };
            case EntryPriceSource.CustomerPrice:
                return w.Customer?.PriceType is { } customerPrice ? r.Material.GetPrice(customerPrice, unit) : 0;
            case >= EntryPriceSource.Whole and <= EntryPriceSource.EndUser when Enum.IsDefined(source):
                return r.Material.GetPrice((MaterialPriceType)source, unit);
            default:
                return 0;
        }
    }

    // ── الحسابات ─────────────────────────────────────────────────────────────

    /// <summary>
    /// حساب القلم هو أول حساب محدد بهذا الترتيب: الفاتورة، ثم المستخدم، ثم المادة، ثم مجموعتها، ثم النمط.
    /// حساب الضريبة في بطاقة الزبون وحساب الأصل الثابت يسبقان الجميع، وحسابات العرض تسبقها كلها.
    /// </summary>
    private Row ToRow(BillItem item, Bill bill, BillType type, Customer? customer, Guid customerAccount)
    {
        var material = findMaterial(item.MaterialId);
        var user = Find(bill.UserId);
        var own = Find(material.Id);
        var group = Find(material.GroupId);
        var offer = findOffer?.Invoke(item);
        var discountAccount = First(bill.ItemsDiscountAccountId,
            user?.DiscountAccountId, own?.DiscountAccountId, group?.DiscountAccountId, type.DefaultDiscountAccountId);

        var bonus = item.BonusInUnit(material);
        var quantity = item.QuantityInUnit(material) + (type.ConsideredGiftsOfSales ? bonus : 0);

        return new Row(item, material, quantity, bonus, bill.CostCenterOf(item),
            MaterialAccount: First(offer?.MaterialAccountId, findAssetAccount?.Invoke(material.Id), bill.MaterialAccountId,
                user?.MaterialAccountId, own?.MaterialAccountId, group?.MaterialAccountId, type.DefaultBillAccountId),
            DiscountAccount: First(offer?.DiscountAccountId, discountAccount),
            ExtraAccount: First(bill.ItemsExtraAccountId,
                user?.ExtraAccountId, own?.ExtraAccountId, group?.ExtraAccountId, type.DefaultExtraAccountId),
            VatAccount: First(customer?.AddedValueAccountId, bill.VatAccountId,
                user?.VatAccountId, own?.VatAccountId, group?.VatAccountId, type.DefaultVatAccountId),
            StockAccount: First(bill.StockAccountId, user?.StoreAccountId, own?.StoreAccountId, type.DefaultStockAccountId),
            CostAccount: First(bill.CostAccountId, user?.CostAccountId, own?.CostAccountId, type.DefaultCostAccountId),
            BonusAccount: First(bill.BonusAccountId,
                user?.BonusAccountId, own?.BonusAccountId, group?.BonusAccountId, type.DefaultBonusAccountId),
            BonusContraAccount: First(bill.BonusContraAccountId,
                user?.BonusContraAccountId, own?.BonusContraAccountId, type.DefaultBonusContraAccountId),
            CashAccount: bill.PaymentMethod != PaymentMethod.Cash
                ? customerAccount
                : First(user?.CashAccountId, own?.CashAccountId, group?.CashAccountId, customerAccount),
            ContractDiscountAccount: First(offer?.ContractDiscountAccountId, discountAccount),
            // قد يُقسم القلم بعد حفظه عند تكملة تواريخ الصلاحية، فينقص حسمه عن حسم العقد
            ContractDiscount: Math.Min(offer?.ContractDiscount ?? 0, item.Discount));

        MaterialAccounts? Find(Guid id) => id == Guid.Empty ? null : findAccounts(type.Id, id);
    }

    private static Guid First(params Guid?[] accounts) => accounts.FirstOrDefault(a => a is { } id && id != Guid.Empty) ?? Guid.Empty;

    // ── تجميع القيد ──────────────────────────────────────────────────────────

    private sealed class Work(Bill bill, BillType type, Customer? customer, EntryDistribution distribution)
    {
        private readonly List<EntryLineDraft> _lines = [];

        /// <summary>أول قسم بقي حسابه فارغاً، لتوضيح سبب عدم التوازن.</summary>
        private Section? _missing;

        public Bill Bill => bill;
        public BillType Type => type;
        public Customer? Customer => customer;
        public int Direction => type.Direction;
        public string TypeName { get; } = LocalName.Of(type.Name, type.LatinName);
        public Guid CustomerAccount { get; } = First(bill.CustomerAccountId, type.DefaultCashAccountId);
        public Guid FirstPaymentAccount { get; } = First(bill.FirstPaymentAccountId, type.DefaultCashAccountId);
        public string BillNote { get; } = bill.Notes.Length > 0 || !type.ShortEntry ? bill.Notes : DefaultNote(bill, type, customer);

        /// <summary>القيد المختصر يحمل بيان الفاتورة في كل أسطره.</summary>
        public string Note(string detailed) => type.ShortEntry ? BillNote : detailed;

        public decimal SoldQuantity(Row r) => type.ConsideredGiftsOfSales ? r.Quantity - r.Bonus : r.Quantity;

        /// <summary>أساس توزيع حسم الفاتورة على القلم.</summary>
        public decimal NetValue(Row r)
        {
            var value = r.Item.Price * SoldQuantity(r);
            return type.IncludeTaxDifferenceOnSales ? (value + r.Item.Vat) / (1 + r.Material.Vat / 100) : value;
        }

        /// <summary>الحساب المقابل لسطر الزبون: يذكر فقط إذا كانت كل الأقلام على حساب واحد.</summary>
        public (Guid Material, Guid Discount, Guid Extra) SingleAccounts(List<Row> rows)
        {
            return (Single(r => r.MaterialAccount), Single(r => r.DiscountAccount), Single(r => r.ExtraAccount));

            Guid Single(Func<Row, Guid> account) =>
                rows.Select(account).Distinct().Take(2).ToList() is [var only] ? only : Guid.Empty;
        }

        public void AddItemLine(Section section, Row r, decimal amount, Guid account, Guid contra, string notes,
            bool itemCurrency = false, bool linkItem = true, bool costToCustomer = false) =>
            Add(section, r.Item.Number, amount, account, contra, notes, r.Item.ClassName,
                itemCurrency ? r.Item.CurrencyId : bill.CurrencyId, itemCurrency ? r.Item.CurrencyRate : bill.CurrencyRate,
                (costToCustomer ? type.CostToCustomer : type.CostToItems) ? r.CostCenterId : Guid.Empty,
                linkItem && !type.ShortEntry ? r.Item.Id : Guid.Empty);

        public void AddCustomerLine(Section section, Row r, decimal amount, Guid contra, string notes,
            bool itemCurrency = false, int index = 0) =>
            Add(section, index, amount, r.CashAccount, contra, notes, r.Item.ClassName,
                itemCurrency ? r.Item.CurrencyId : bill.CurrencyId, itemCurrency ? r.Item.CurrencyRate : bill.CurrencyRate,
                type.CostToCustomer ? r.CostCenterId : Guid.Empty);

        public void AddBillLine(Section section, decimal amount, Guid account, Guid contra, string notes) =>
            Add(section, 0, amount, account, contra, notes, string.Empty, bill.CurrencyId, bill.CurrencyRate,
                type.CostToCustomer ? bill.CostCenterId : Guid.Empty);

        public void AddAdjustmentLine(Section section, BillAdjustment a, decimal amount, Guid account, Guid contra,
            string notes, bool forCustomer, Guid itemId = default) =>
            Add(section, a.Number, amount, account, contra, notes, a.ClassName, a.CurrencyId, a.CurrencyRate,
                (forCustomer ? type.CostToCustomer : type.CostToItems) ? a.CostCenterId : Guid.Empty, itemId);

        public void AddTaxLine(Section section, BillTypeSalesTax tax, decimal amount, Guid account, Guid contra, string notes) =>
            Add(section, tax.Number, amount, account, contra, notes, string.Empty, bill.CurrencyId, bill.CurrencyRate, Guid.Empty);

        private void Add(Section section, int index, decimal amount, Guid account, Guid contra, string notes,
            string className, Guid currencyId, decimal currencyRate, Guid costCenterId, Guid itemId = default)
        {
            if (amount == 0)
                return;
            // كالأصل: السطر بلا حساب لا يكتب. إذا كان مقابله مكتوباً فلن يتوازن القيد، ويظهر السبب عندها
            if (distribution.FindAccount(account) is null)
            {
                _missing ??= section;
                return;
            }
            _lines.Add(new EntryLineDraft(account, amount)
            {
                Group = (int)section, Index = index, Date = bill.Date, Notes = notes, Class = className,
                CurrencyId = currencyId, CurrencyRate = currencyRate, CostCenterId = costCenterId,
                ContraAccountId = contra, BillItemId = itemId,
                VendorNumber = (int)bill.VendorNumber, SalesmanNumber = (int)bill.SalesmanNumber
            });
        }

        public GeneratedEntry? Build(int entryNumber)
        {
            var lines = Sort(Merge(_lines, l => l with { Amount = 0 }, bySide: true));
            lines = SetOnlyContraAccount(lines);
            if (type.ShortEntry && lines.Select(l => l.AccountId).Distinct().Count() > 1)
                lines = Merge(lines, l => l with { Amount = 0, Group = 0, Index = 0, Class = "", ContraAccountId = default, BillItemId = default });

            var final = lines.SelectMany(SplitAccount)
                .SelectMany(l => distribution.SplitCostCenter(l, bill.Id, "DefCostGUID", useCardRates: false))
                .ToList();
            if (final.Count == 0 && _missing is null)
                return null;

            var entry = new JournalEntry(bill.Date);
            entry.Update(type: 1, number: entryNumber, notes: BillNote, currencyRate: bill.CurrencyRate,
                security: bill.Security, branchId: bill.BranchId, currencyId: bill.CurrencyId, journalEntryTypeId: type.Id);
            foreach (var line in final)
                entry.AddLine(line.ToLine());

            if (!entry.IsBalanced || final.Count == 0)
                throw new DomainException("MamE0042", Messages.BillEntryNotBalanced, bill.Number, entry.Debit, entry.Credit,
                    _missing is { } section ? AccountTitle(section) : "-");

            var source = new JournalEntrySource(entry.Id, bill.Id, JournalEntrySourceType.Bill);
            source.Update(bill.Number);
            return new GeneratedEntry(entry, source, SettleFirstPayment(entry));
        }

        private static List<EntryLineDraft> Merge(
            List<EntryLineDraft> lines, Func<EntryLineDraft, EntryLineDraft> key, bool bySide = false) =>
            [.. lines.GroupBy(l => (Key: key(l), Side: bySide && l.Amount < 0))
                .Select(g => g.First() with
                {
                    Amount = g.Sum(l => l.Amount),
                    Class = g.Key.Key.Class,
                    ContraAccountId = g.Key.Key.ContraAccountId,
                    BillItemId = g.Key.Key.BillItemId
                })
                .Where(l => l.Amount != 0)];

        /// <summary>المدين أولاً ثم الدائن، وكل منهما حسب القسم ورقم القلم ورمز الحساب.</summary>
        private List<EntryLineDraft> Sort(List<EntryLineDraft> lines)
        {
            string Code(EntryLineDraft l) => distribution.FindAccount(l.AccountId)?.Code ?? string.Empty;
            return
            [
                .. lines.Where(l => l.Amount > 0).OrderBy(l => l.Group).ThenBy(l => l.Index).ThenByDescending(Code),
                .. lines.Where(l => l.Amount < 0).OrderBy(l => l.Group).ThenBy(l => l.Index).ThenBy(Code)
            ];
        }

        private List<EntryLineDraft> SetOnlyContraAccount(List<EntryLineDraft> lines)
        {
            var others = lines.Where(l => l.AccountId != CustomerAccount).Select(l => l.AccountId).Distinct().ToList();
            return others.Count != 1
                ? lines
                : [.. lines.Select(l => l.AccountId == CustomerAccount ? l with { ContraAccountId = others[0] } : l)];
        }

        /// <summary>نسب التوزيع يمكن أن تحدد في الفاتورة أو النمط لحساب المواد، وفي سطر الحسميات لحسابه.</summary>
        private IEnumerable<EntryLineDraft> SplitAccount(EntryLineDraft line) => (Section)line.Group switch
        {
            Section.Material when line.AccountId == bill.MaterialAccountId => distribution.SplitAccount(line, bill.Id, "MatAccGUID"),
            Section.Material => distribution.SplitAccount(line, type.Id, "DefBillAccGUID"),
            Section.Discount or Section.Extra => distribution.SplitAccount(line, bill.Id, line.Index.ToString()),
            _ => distribution.SplitAccount(line)
        };

        /// <summary>يربط الدفعة الأولى بدين الزبون في القيد نفسه، من الدين الأكبر إلى الأصغر.</summary>
        private List<DebtSettlement> SettleFirstPayment(JournalEntry entry)
        {
            var settlements = new List<DebtSettlement>();
            if (bill.FirstPayment <= 0
                || entry.Lines.FirstOrDefault(l => l.AccountId == CustomerAccount && l.ContraAccountId == FirstPaymentAccount) is not { } payment)
                return settlements;

            var paidByCredit = payment.Credit > 0;
            var remaining = payment.Debit + payment.Credit;
            foreach (var debt in entry.Lines
                         .Where(l => l.AccountId == CustomerAccount && (paidByCredit ? l.Debit : l.Credit) > 0)
                         .OrderByDescending(l => l.Debit + l.Credit))
            {
                if (remaining <= 0)
                    break;
                var value = Math.Min(debt.Debit + debt.Credit, remaining);
                settlements.Add(new DebtSettlement(debt.Id, payment.Id, value, debt.CurrencyId, debt.CurrencyRate));
                remaining -= value;
            }
            return settlements;
        }

        private static string DefaultNote(Bill bill, BillType type, Customer? customer)
        {
            var name = LocalName.Of(type.Name, type.LatinName);
            var customerName = customer is null ? bill.CustomerName : LocalName.Of(customer.CustomerName, customer.LatinName);
            return customerName.Length == 0
                ? string.Format(Messages.NoteBill, name, bill.Number)
                : string.Format(Messages.NoteBillForCustomer, name, bill.Number, customerName);
        }

        private static string AccountTitle(Section section) => section switch
        {
            Section.Material => Messages.AccountOfMaterials,
            Section.ItemsDiscount or Section.Discount => Messages.AccountOfDiscounts,
            Section.Extra => Messages.AccountOfExtras,
            Section.Vat => Messages.AccountOfVat,
            Section.Cost => Messages.AccountOfCost,
            Section.Stock => Messages.AccountOfStock,
            Section.Bonus or Section.BonusContra => Messages.AccountOfBonus,
            Section.Tax or Section.TaxContra => Messages.AccountOfSalesTax,
            Section.FirstPayment => Messages.AccountOfFirstPayment,
            _ => Messages.AccountOfCustomer
        };
    }
}
