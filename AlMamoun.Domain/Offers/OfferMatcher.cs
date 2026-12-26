using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Offers;

/// <summary>قلم فاتورة يُبحث له عن عرض.</summary>
/// <param name="Index">ترتيبه في الفاتورة.</param>
/// <param name="Quantity">بالوحدة الأولى.</param>
/// <param name="Unit">وحدة القلم.</param>
/// <param name="UnitFactor">كم وحدة أولى في وحدة القلم.</param>
/// <param name="Price">سعر وحدة القلم بالعملة الأساسية.</param>
public sealed record OfferBillLine(int Index, Material Material, decimal Quantity, MaterialUnit Unit, decimal UnitFactor, decimal Price);

/// <summary>ما يتغير في قلم موجود.</summary>
/// <param name="LineId">بند العرض.</param>
/// <param name="Group">رقم المجموعة التي تحقق بها العرض متعدد المواد.</param>
/// <param name="Quantity">ما يدخل في العرض من القلم، بالوحدة الأولى. إذا كان أقل من كمية القلم يُقسم القلم.</param>
/// <param name="Price">السعر الجديد لوحدة القلم، أو null إذا لم يتغير.</param>
/// <param name="Bonus">هدايا من المادة نفسها، بالوحدة الأولى.</param>
/// <param name="Discount">حسم الجزء الداخل في العرض كله.</param>
/// <param name="IsBonus">الكمية تُنقل إلى كمية الهدايا.</param>
public sealed record OfferChange(
    int Index, Guid LineId, int Group, decimal Quantity, decimal? Price, decimal Bonus, decimal Discount, bool IsGift = false, bool IsBonus = false);

/// <summary>قلم هدايا يُضاف إلى الفاتورة. الكمية والسعر بوحدته.</summary>
/// <param name="ForIndex">القلم الذي أعطى الهدية.</param>
public sealed record OfferNewLine(
    int ForIndex, Guid LineId, Material Material, MaterialUnit Unit, decimal Quantity, decimal? Price, decimal Discount, bool IsBonus);

/// <param name="Count">كم مرة تحقق العرض.</param>
public sealed record OfferMatch(int Count, IReadOnlyList<OfferChange> Changes, IReadOnlyList<OfferNewLine> NewLines);

/// <summary>
/// يحسب ما يعطيه عرض لأقلام فاتورة، دون أن يغيّرها.
/// المصدر: prcSO_CheckBillBonusSales و prcSO_CheckBillContracts و prcSO_GetBillMultiItems و prcSO_CheckBillMultiItems.
/// </summary>
/// <param name="accepts">هل يشمل البند المادة؟</param>
/// <param name="priceOf">سعر المادة بوحدة منها. None يعني السعر الافتراضي في نمط الفاتورة.</param>
public sealed class OfferMatcher(
    Func<IOfferLine, Material, bool> accepts, Func<Material, EntryPriceSource, MaterialUnit, decimal?> priceOf, Func<Guid, Material> findMaterial)
{
    /// <returns>null إذا لم يتحقق العرض.</returns>
    public OfferMatch? Match(SpecialOffer offer, IReadOnlyList<OfferBillLine> lines)
    {
        var match = offer.Kind switch
        {
            SpecialOfferKind.MultiItem => MatchTogether(offer, lines),
            SpecialOfferKind.PeriodBudget => null,
            _ => MatchEachLine(offer, lines)
        };
        return match is { Count: > 0 } ? match : null;
    }

    // ── العروض التي يتحقق فيها كل قلم وحده ───────────────────────────────────

    private OfferMatch MatchEachLine(SpecialOffer offer, IReadOnlyList<OfferBillLine> lines)
    {
        var changes = new List<OfferChange>();
        var newLines = new List<OfferNewLine>();
        var count = 0;
        foreach (var line in lines)
        {
            if (FindItem(offer, line) is not { } item)
                continue;
            var required = item.RequiredOf(line.Material);
            var times = required == 0 ? 1 : Times(line.Quantity, required);
            var price = offer.Kind == SpecialOfferKind.Gift
                ? null
                : PriceOf(item.EffectivePriceKind, item.PriceType, item.Price, item.Unit, line.Material, line.Unit, line.UnitFactor);
            var value = (price ?? line.Price) * line.Quantity / line.UnitFactor;
            var discount = offer.Kind switch
            {
                SpecialOfferKind.SalesDiscount => item.DiscountKind == OfferDiscountKind.Amount ? item.Discount * times : value * item.Discount / 100,
                // إذا كان بند العقد بلا كمية فالمبلغ لكل وحدة أولى
                SpecialOfferKind.Contract => value * item.DiscountRatio / 100 + item.Discount * (required == 0 ? line.Quantity : times),
                _ => 0
            };
            var bonus = offer.Kind == SpecialOfferKind.Contract ? item.BonusQuantity * times * item.Unit.FactorOf(line.Material) : 0;
            changes.Add(new OfferChange(line.Index, item.Id, 0, line.Quantity, price, bonus, Math.Min(discount, value)));
            count += times;
            if (offer.Kind == SpecialOfferKind.Gift)
                newLines.AddRange(offer.Gifts.Where(g => g.ItemType == OfferItemType.Material).OrderBy(g => g.Number).Select(g => ToNewLine(g, line, times)));
        }
        return new OfferMatch(count, changes, newLines);
    }

    /// <summary>أول بند مطابق في العقد. وفي غيره البند صاحب أكبر كمية بلغها القلم.</summary>
    private SpecialOfferItem? FindItem(SpecialOffer offer, OfferBillLine line)
    {
        var found = offer.Items.Where(i => accepts(i, line.Material) && line.Quantity >= i.RequiredOf(line.Material) - Tolerance.Quantity)
            .OrderBy(i => i.Number);
        return offer.Kind == SpecialOfferKind.Contract ? found.FirstOrDefault() : found.MaxBy(i => i.RequiredOf(line.Material));
    }

    private OfferNewLine ToNewLine(SpecialOfferGift gift, OfferBillLine line, int times)
    {
        var material = gift.ItemId == Guid.Empty ? line.Material : findMaterial(gift.ItemId);
        var unit = gift.Unit.Of(material);
        var quantity = gift.Quantity * times;
        var price = PriceOf(gift.PriceKind, gift.PriceType, gift.BasePrice, gift.Unit, material, unit, material.UnitFactor(unit))
            ?? priceOf(material, EntryPriceSource.None, unit);
        var value = gift.IsBonus ? 0 : (price ?? 0) * quantity;
        return new OfferNewLine(line.Index, gift.Id, material, unit, quantity, price, OwnDiscount(gift.DiscountKind, gift.Discount, value, times), gift.IsBonus);
    }

    // ── العرض متعدد المواد ───────────────────────────────────────────────────

    /// <summary>ما أُخذ من قلم لبند، وقيمته بعد سعر العرض.</summary>
    private sealed record Part(OfferBillLine Line, SpecialOfferItem? Item, SpecialOfferGift? Gift, decimal Quantity, decimal? NewPrice)
    {
        public decimal Value => (NewPrice ?? Line.Price) * Quantity / Line.UnitFactor;
    }

    /// <summary>
    /// الهدايا هنا أقلام موجودة في الفاتورة. قلم الهدية يحدد كم مرة يتحقق العرض، ثم تُحجز له المواد المطلوبة من بقية الأقلام.
    /// </summary>
    private OfferMatch MatchTogether(SpecialOffer offer, IReadOnlyList<OfferBillLine> lines)
    {
        var changes = new List<OfferChange>();
        var left = lines.ToDictionary(l => l.Index, l => l.Quantity);
        var gifts = offer.Gifts.OrderBy(g => g.Number).ToList();
        var (count, group) = (0, 0);
        foreach (var gift in offer.GiftsCondition == OfferGiftsCondition.Any ? gifts : gifts.Take(1))
        foreach (var line in lines.Where(l => accepts(gift, l.Material)).OrderByDescending(l => l.Quantity / gift.Unit.FactorOf(l.Material)))
        {
            var required = gift.Quantity * gift.Unit.FactorOf(line.Material);
            var times = required == 0 ? 0 : Times(line.Quantity, required);
            if (times == 0 || left[line.Index] < line.Quantity || !IsExactly(line, required * times))
                continue;

            var trial = new Dictionary<int, decimal>(left);
            if (Reserve(offer, gifts, gift, line, times, lines, trial) is not { } parts)
                continue;
            left = trial;
            changes.AddRange(ToChanges(parts, times, group++));
            count += times;
        }
        return new OfferMatch(count, changes, []);
    }

    /// <summary>يحجز الهدايا والمواد لتطبيق واحد. null إذا نقص شيء منها.</summary>
    private List<Part>? Reserve(
        SpecialOffer offer, List<SpecialOfferGift> gifts, SpecialOfferGift first, OfferBillLine firstLine, int times,
        IReadOnlyList<OfferBillLine> lines, Dictionary<int, decimal> left)
    {
        var parts = new List<Part>();
        AddGift(first, firstLine);
        if (offer.GiftsCondition == OfferGiftsCondition.All)
            foreach (var gift in gifts.Where(g => g != first))
            {
                if (lines.FirstOrDefault(l => left[l.Index] == l.Quantity && accepts(gift, l.Material)
                        && IsExactly(l, gift.Quantity * times * gift.Unit.FactorOf(l.Material))) is not { } line)
                    return null;
                AddGift(gift, line);
            }

        // المواد المحددة تُحجز قبل المجموعات والشروط، حتى لا تأخذ المجموعة قلماً تحتاجه مادة بعينها
        var items = offer.Items.OrderBy(i => i.ItemType).ThenBy(i => i.Number).ToList();
        if (offer.ItemsCondition == OfferItemsCondition.Total)
            return Take(m => items.Find(i => accepts(i, m)), offer.Unit, offer.Quantity * times, inOneLine: false) ? parts : null;
        return items.TrueForAll(i => Take(m => accepts(i, m) ? i : null, i.Unit, i.Quantity * times, i.IsSpecified)) ? parts : null;

        void AddGift(SpecialOfferGift gift, OfferBillLine line)
        {
            parts.Add(new Part(line, null, gift, line.Quantity,
                PriceOf(gift.PriceKind, gift.PriceType, gift.BasePrice, gift.Unit, line.Material, line.Unit, line.UnitFactor)));
            left[line.Index] = 0;
        }

        // من قلم واحد يكفي إن وجد، وإلا فمن عدة أقلام بدءاً بالأكبر
        bool Take(Func<Material, SpecialOfferItem?> itemFor, OfferUnit unit, decimal needed, bool inOneLine)
        {
            var available = lines.Where(l => left[l.Index] > Tolerance.Quantity)
                .Select(l => (Line: l, Item: itemFor(l.Material), Factor: unit.FactorOf(l.Material)))
                .Where(x => x.Item is not null).Select(x => (x.Line, x.Item, x.Factor, Quantity: left[x.Line.Index] / x.Factor)).ToList();
            var enough = available.Where(x => x.Quantity >= needed - Tolerance.Quantity).OrderBy(x => x.Quantity).Take(1).ToList();
            if (enough.Count == 0 && inOneLine)
                return false;
            foreach (var x in enough.Count > 0 ? enough : [.. available.OrderByDescending(x => x.Quantity)])
            {
                if (needed <= Tolerance.Quantity)
                    break;
                var taken = Math.Min(x.Quantity, needed);
                parts.Add(new Part(x.Line, x.Item, null, taken * x.Factor, null));
                left[x.Line.Index] -= taken * x.Factor;
                needed -= taken;
            }
            return needed <= Tolerance.Quantity;
        }
    }

    private static IEnumerable<OfferChange> ToChanges(List<Part> parts, int times, int group)
    {
        var giftValues = parts.Where(p => p.Gift is not null).ToDictionary(p => p.Gift!.Id, p => p.Value);
        foreach (var sameLine in parts.GroupBy(p => p.Item?.Id ?? p.Gift!.Id))
        {
            var total = sameLine.Sum(p => p.Value);
            var (item, gift) = (sameLine.First().Item, sameLine.First().Gift);
            var discount = item is null
                ? gift!.IsBonus ? 0 : OwnDiscount(gift.DiscountKind, gift.Discount, total, times)
                : Math.Min(total, item.DiscountKind switch
                {
                    OfferDiscountKind.PercentOfGift => giftValues.GetValueOrDefault(item.GiftId) * item.Discount / 100,
                    OfferDiscountKind.PercentOfAllGifts => giftValues.Values.Sum() * item.Discount / 100,
                    _ => OwnDiscount(item.DiscountKind, item.Discount, total, times)
                });
            foreach (var p in sameLine)
                yield return new OfferChange(p.Line.Index, sameLine.Key, group, p.Quantity, p.NewPrice, 0,
                    total == 0 ? 0 : discount * p.Value / total, gift is not null, gift?.IsBonus ?? false);
        }
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private static decimal OwnDiscount(OfferDiscountKind kind, decimal discount, decimal value, int times) =>
        kind == OfferDiscountKind.Amount ? Math.Min(discount * times, value) : value * discount / 100;

    private static int Times(decimal quantity, decimal required) => (int)decimal.Floor((quantity + Tolerance.Quantity) / required);

    private static bool IsExactly(OfferBillLine line, decimal quantity) => Math.Abs(line.Quantity - quantity) <= Tolerance.Quantity;

    /// <param name="price">سعر العرض لوحدة البند، بالعملة الأساسية.</param>
    private decimal? PriceOf(
        OfferPriceKind kind, EntryPriceSource type, decimal price, OfferUnit offerUnit, Material material, MaterialUnit unit, decimal unitFactor) =>
        kind switch
        {
            OfferPriceKind.Zero => 0,
            OfferPriceKind.Specified => price * unitFactor / offerUnit.FactorOf(material),
            OfferPriceKind.PriceType => priceOf(material, type, unit),
            _ => null
        };
}
