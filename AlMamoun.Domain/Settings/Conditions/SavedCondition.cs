namespace AlMamoun.Domain.Settings.Conditions;

/// <summary>شرط محفوظ على المواد أو الزبائن أو الفواتير أو السندات، يُستعمل في القوائم والتقارير والعروض. الجدول: Cond000</summary>
public class SavedCondition : AggregateRoot
{
    public SavedConditionKind Kind { get; private set; }  // Type
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;  // Desc
    public DateTime Date { get; private set; } = NoDate;
    public bool State { get; private set; }

    private readonly List<SavedConditionItem> _items = [];

    public IReadOnlyList<SavedConditionItem> Items => _items;

    private SavedCondition() { }

    public SavedCondition(SavedConditionKind kind, string name, DateTime date)
    {
        Ensure(Enum.IsDefined(kind), "Required", Messages.ValueRequired, nameof(kind));
        Kind = kind;
        Name = NotBlank(name, Name, 250);
        Date = date;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? description = null)
    {
        Name = NotBlank(name, Name, 250);
        Description = Limit(description, Description, 250);
    }

    /// <summary>يستبدل البنود كلها. البند الأخير والذي قبل إغلاق القوس لا يُحفظ لهما ربط، لأن البرنامج الأصلي لا يقبله هناك.</summary>
    public void SetItems(IReadOnlyList<SavedConditionItem> items)
    {
        Ensure(items.Count > 0, "ConditionInvalid", Messages.ConditionInvalid, this);
        foreach (var item in items)
        {
            EnsureValid(item);
            if (IsDate(item) && item.Operator >= ConditionOperator.Equal)
                item.NormalizeDate();
        }

        _items.Clear();
        for (var i = 0; i < items.Count; i++)
            items[i].AttachTo(Id, i + 1, items[i].IsOpenBracket ? ConditionLink.None : LinkAfter(items, i));
        _items.AddRange(items);
        Combine(_ => true, (_, _) => true, (_, _) => true);
    }

    /// <summary>
    /// يجمع نتائج البنود بترتيب SQL: الأقواس، ثم "و"، ثم "أو". يرمي خطأ إذا كانت الأقواس أو الروابط ناقصة.
    /// </summary>
    /// <param name="test">نتيجة البند الواحد.</param>
    public T Combine<T>(Func<SavedConditionItem, T> test, Func<T, T, T> and, Func<T, T, T> or)
    {
        var items = _items.OrderBy(i => i.Number).ToList();
        var position = 0;
        var result = ReadAny();
        Ensure(position == items.Count, "ConditionInvalid", Messages.ConditionInvalid, this);
        return result;

        T ReadAny()
        {
            var (value, link) = ReadAll();
            while (link == ConditionLink.Or)
            {
                (var next, link) = ReadAll();
                value = or(value, next);
            }
            return value;
        }

        (T Value, ConditionLink Link) ReadAll()
        {
            var (value, link) = ReadOne();
            while (link == ConditionLink.And)
            {
                (var next, link) = ReadOne();
                value = and(value, next);
            }
            return (value, link);
        }

        (T Value, ConditionLink Link) ReadOne()
        {
            Ensure(position < items.Count && !items[position].IsCloseBracket, "ConditionInvalid", Messages.ConditionInvalid, this);
            var item = items[position++];
            if (!item.IsOpenBracket)
                return (test(item), LinkAfter(items, position - 1));
            var inner = ReadAny();
            Ensure(position < items.Count && items[position].IsCloseBracket, "ConditionInvalid", Messages.ConditionInvalid, this);
            return (inner, LinkAfter(items, position++));
        }
    }

    /// <summary>هل يُقارن الحقل كرقم؟</summary>
    public bool IsNumeric(SavedConditionItem item) => Kind switch
    {
        SavedConditionKind.Material => (MaterialConditionField)item.FieldNumber is >= MaterialConditionField.Whole and <= MaterialConditionField.EndUser3,
        SavedConditionKind.Customer => (CustomerConditionField)item.FieldNumber is CustomerConditionField.DiscountRatio,
        SavedConditionKind.Bill => (BillConditionField)item.FieldNumber is >= BillConditionField.Width and <= BillConditionField.Height
            or >= BillConditionField.BonusDiscount and <= BillConditionField.VendorNumber
            or >= BillConditionField.UnitPrice and <= BillConditionField.Vat,
        SavedConditionKind.Order => (OrderConditionField)item.FieldNumber is >= OrderConditionField.Width and <= OrderConditionField.VendorNumber
            or OrderConditionField.Price or OrderConditionField.Number,
        _ => false
    };

    /// <summary>هل يُقارن الحقل كتاريخ؟</summary>
    public bool IsDate(SavedConditionItem item) => Kind switch
    {
        SavedConditionKind.Bill => (BillConditionField)item.FieldNumber is BillConditionField.ExpireDate or BillConditionField.ProductionDate,
        SavedConditionKind.Order => (OrderConditionField)item.FieldNumber is OrderConditionField.ExpireDate or OrderConditionField.ProductionDate
            or >= OrderConditionField.SuggestedShippingDate and <= OrderConditionField.ExpectedDeliveryDate,
        _ => false
    };

    private void EnsureValid(SavedConditionItem item)
    {
        var isKnown = item.IsCustomField || Kind switch
        {
            SavedConditionKind.Material => Enum.IsDefined((MaterialConditionField)item.FieldNumber),
            SavedConditionKind.Customer => Enum.IsDefined((CustomerConditionField)item.FieldNumber),
            SavedConditionKind.Bill => Enum.IsDefined((BillConditionField)item.FieldNumber),
            SavedConditionKind.Order => Enum.IsDefined((OrderConditionField)item.FieldNumber),
            _ => Enum.IsDefined((VoucherConditionField)item.FieldNumber)
        };
        Ensure(isKnown, "ConditionField", Messages.ConditionFieldNotSupported, this, item.FieldNumber);
        Ensure(Enum.IsDefined(item.Operator), "ConditionInvalid", Messages.ConditionInvalid, this);
        Ensure(!IsNumeric(item) || item.Operator < ConditionOperator.Equal || item.NumericValue is not null,
            "ConditionValue", Messages.ConditionValueNotNumber, item.Value);
    }

    private static ConditionLink LinkAfter(IReadOnlyList<SavedConditionItem> items, int index) =>
        index + 1 == items.Count || items[index + 1].IsCloseBracket ? ConditionLink.None : items[index].Link;
}
