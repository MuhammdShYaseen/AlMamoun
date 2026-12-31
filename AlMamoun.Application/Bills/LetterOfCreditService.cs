using AlMamoun.Application.Security;
using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.LettersOfCredit;

namespace AlMamoun.Application.Bills;

/// <summary>الاعتمادات المستندية. المصدر: trg_lbt000_CheckConstraints و fnGetLCFields، والتوزيع من repDailyTurnOver.</summary>
public sealed class LetterOfCreditService(
    IRepository<LetterOfCreditBillType> types,
    IRepository<LetterOfCreditBill> links,
    IRepository<LetterOfCreditValue> values,
    IRepository<BillType> billTypes,
    IRepository<Bill> bills,
    BillLetterCosts letterCosts,
    BillService billService,
    BillStock stock,
    DocumentAccess access,
    CurrencyService currencies,
    IUnitOfWork unitOfWork) : ILetterOfCreditService
{
    // ── الأنماط ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<LetterOfCreditTypeResponse>> GetTypesAsync(CancellationToken ct = default)
    {
        var all = await types.Query().AsNoTracking().OrderBy(t => t.SortNumber).ThenBy(t => t.Name).ToListAsync(ct);
        var names = await billTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToDictionaryAsync(t => t.Id, t => LocalName.Of(t.Name, t.LatinName), ct);
        var usedTypes = await links.Query().Select(l => l.LetterOfCreditBillTypeId).Distinct().ToListAsync(ct);
        var usedFields = await values.Query().Select(v => v.LetterOfCreditFieldId).Distinct().ToListAsync(ct);
        return all.ConvertAll(t => new LetterOfCreditTypeResponse(t.Id, t.Name, t.LatinName, t.SortNumber, t.BillTypeId, names.GetValueOrDefault(t.BillTypeId, ""),
            usedTypes.Contains(t.Id),
            [.. t.Fields.OrderBy(f => f.Number).Select(f => new LetterOfCreditFieldResponse(f.Id, f.Number, f.Name, f.LatinName, f.Method, usedFields.Contains(f.Id)))]));
    }

    public Task<Guid> CreateTypeAsync(LetterOfCreditTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var billTypeId = await FindBillTypeAsync(request.BillTypeId ?? Guid.Empty, ct);
            var type = new LetterOfCreditBillType(request.Name ?? "", billTypeId, await types.Query().NextNumberAsync(t => t.SortNumber, ct),
                await IsTakenAsync(billTypeId, Guid.Empty, ct));
            await ApplyAsync(type, request, ct);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateTypeAsync(Guid id, LetterOfCreditTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            if (request.BillTypeId is { } billTypeId && billTypeId != type.BillTypeId)
                type.ChangeBillType(await FindBillTypeAsync(billTypeId, ct), await IsUsedAsync(id, ct), await IsTakenAsync(billTypeId, id, ct));
            await ApplyAsync(type, request, ct);
            return true;
        }, ct);

    // المصدر: trg_lbt000_delete
    public Task DeleteTypeAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            type.EnsureCanDelete(await IsUsedAsync(id, ct));
            var used = await UsedFieldsAsync(type, ct);
            foreach (var field in type.Fields)
                field.EnsureCanDelete(used.Contains(field.Id));
            types.Remove(type);
            return true;
        }, ct);

    private async Task ApplyAsync(LetterOfCreditBillType type, LetterOfCreditTypeRequest r, CancellationToken ct)
    {
        type.Update(r.Name, r.LatinName, r.SortNumber);
        if (r.Fields is null)
            return;
        var used = await UsedFieldsAsync(type, ct);
        var fields = r.Fields.Select(line =>
        {
            var field = line.Id is { } id
                ? type.Fields.FirstOrDefault(f => f.Id == id) ?? throw RepositoryExtensions.NotFound<LetterOfCreditBillType>()
                : new LetterOfCreditField(line.Name);
            field.Update(line.Name, line.LatinName, line.Method, used.Contains(field.Id));
            return field;
        }).Distinct().ToList();
        foreach (var removed in type.Fields.Except(fields))
            removed.EnsureCanDelete(used.Contains(removed.Id));
        type.SetFields(fields);
    }

    private async Task<Guid> FindBillTypeAsync(Guid id, CancellationToken ct)
    {
        var type = await billTypes.GetRequiredAsync(id, ct);
        BillService.EnsureOrdinary(type);
        return type.Id;
    }

    private Task<bool> IsTakenAsync(Guid billTypeId, Guid exceptId, CancellationToken ct) =>
        types.Query().AnyAsync(t => t.BillTypeId == billTypeId && t.Id != exceptId, ct);

    private Task<bool> IsUsedAsync(Guid id, CancellationToken ct) => links.Query().AnyAsync(l => l.LetterOfCreditBillTypeId == id, ct);

    private Task<List<Guid>> UsedFieldsAsync(LetterOfCreditBillType type, CancellationToken ct)
    {
        var ids = type.Fields.Select(f => f.Id).ToList();
        return values.Query().Where(v => ids.Contains(v.LetterOfCreditFieldId)).Select(v => v.LetterOfCreditFieldId).Distinct().ToListAsync(ct);
    }

    // ── كلف الفاتورة ─────────────────────────────────────────────────────────

    public async Task<LetterOfCreditBillDetails> GetBillAsync(Guid billId, CancellationToken ct = default)
    {
        var bill = await bills.GetRequiredAsync(billId, ct);
        var billType = await billTypes.GetRequiredAsync(bill.BillTypeId, ct);
        await access.EnsureAsync(billType, DocumentAccess.BrowseOf(bill), bill.Security, ct);
        await access.EnsureAsync(billType, PermissionOperation.ReadPrice, bill.Security, ct);
        var type = await FindTypeAsync(await billTypes.GetRequiredAsync(bill.BillTypeId, ct), ct);
        var materials = await stock.LoadMaterialsAsync(bill, ct);
        var costs = await letterCosts.LoadAsync(billId, ct);
        var shares = costs.ConvertAll(c => (c.Field.Id, Of: c.Field.Apportion(c.Value.Value, bill, id => materials[id])));
        return new LetterOfCreditBillDetails(bill.Id, bill.Number, type.Id, LocalName.Of(type.Name, type.LatinName), await letterCosts.IsLinkedAsync(billId, ct),
            costs.Sum(c => c.Value.Value),
            costs.ConvertAll(c => new LetterOfCreditCostResponse(c.Field.Id, LocalName.Of(c.Field.Name, c.Field.LatinName), c.Field.Method, c.Value.Value,
                c.Value.CurrencyId, c.Value.CurrencyRate)),
            [.. bill.Items.OrderBy(i => i.Number).Select(i =>
            {
                var material = materials[i.MaterialId];
                var quantity = i.QuantityInUnit(material);
                var value = i.Price * quantity;
                var own = shares.ConvertAll(s => (s.Id, Amount: s.Of.GetValueOrDefault(i.Id)));
                var total = own.Sum(s => s.Amount);
                return new LetterOfCreditItemRow(i.Number, material.Id, material.Code, LocalName.Of(material.Name, material.LatinName), i.Unit, quantity, i.Price, value,
                    Bill.ExtraWithoutCosts(i, total), total, i.Price + (quantity == 0 ? 0 : i.Extra / quantity),
                    own.ConvertAll(s => new LetterOfCreditShare(s.Id, s.Amount, value == 0 ? 0 : s.Amount * 100 / value)));
            })]);
    }

    public Task<SaveResult> SetBillCostsAsync(Guid billId, IReadOnlyList<LetterOfCreditCostInput> costs, CancellationToken ct = default) =>
        ChangeAsync(billId, async (bill, billType) =>
        {
            var type = await FindTypeAsync(billType, ct);
            var result = new List<BillLetterCosts.Cost>();
            foreach (var line in costs)
            {
                var field = type.Fields.FirstOrDefault(f => f.Id == line.FieldId) ?? throw RepositoryExtensions.NotFound<LetterOfCreditBillType>();
                if (result.Exists(c => c.Field == field))
                    throw new DomainException("LetterOfCreditField", Messages.LetterOfCreditValueRepeated, field.Name);
                var (currencyId, rate) = await currencies.ResolveAsync(line.CurrencyId, line.CurrencyRate, bill.Date, ct);
                result.Add(new BillLetterCosts.Cost(field, new LetterOfCreditValue(bill.Id, field.Id, line.Value * rate, currencyId, rate)));
            }
            if (!await links.Query().AnyAsync(l => l.BillId == billId && l.LetterOfCreditBillTypeId == type.Id, ct))
                await links.AddAsync(new LetterOfCreditBill(billId, type.Id), ct);
            return result;
        }, ct);

    public Task<SaveResult> RemoveBillCostsAsync(Guid billId, CancellationToken ct = default) =>
        ChangeAsync(billId, async (_, _) =>
        {
            var linked = await links.Query().Where(l => l.BillId == billId).ToListAsync(ct);
            if (linked.Count == 0)
                throw RepositoryExtensions.NotFound<LetterOfCreditBill>();
            links.RemoveRange(linked);
            return [];
        }, ct);

    /// <summary>يستبدل كلف الفاتورة وحصص أقلامها، والقيم التي أدخلها المستخدم في الإضافات تبقى.</summary>
    private Task<SaveResult> ChangeAsync(Guid billId, Func<Bill, BillType, Task<List<BillLetterCosts.Cost>>> getCosts, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await billService.EnsureStandaloneAsync(billId, ct);
            var bill = await bills.GetRequiredAsync(billId, ct);
            var billType = await billTypes.GetRequiredAsync(bill.BillTypeId, ct);
            var before = await letterCosts.LoadAsync(billId, ct);
            var after = await getCosts(bill, billType);
            var warnings = await billService.ReworkAsync(bill, billType, async findMaterial =>
            {
                bill.ReplaceCosts(BillLetterCosts.SharesOf(before, bill, findMaterial, strict: false), BillLetterCosts.SharesOf(after, bill, findMaterial, strict: true));
                await letterCosts.RemoveAsync(billId, ct);
                await values.AddRangeAsync(after.Select(c => c.Value), ct);
            }, ct);
            return new SaveResult(bill.Id, bill.Number, warnings);
        }, ct);

    private async Task<LetterOfCreditBillType> FindTypeAsync(BillType billType, CancellationToken ct)
    {
        var id = billType.Id;
        return await types.Query().FirstOrDefaultAsync(t => t.BillTypeId == id, ct)
            ?? throw new DomainException("LetterOfCreditType", Messages.LetterOfCreditTypeMissing, LocalName.Of(billType.Name, billType.LatinName));
    }
}
