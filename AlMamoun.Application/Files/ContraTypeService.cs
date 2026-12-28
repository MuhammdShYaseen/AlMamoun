using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Files;

/// <summary>بطاقات الأنماط المقابلة. النمط في الملف الآخر لا يُفحص، لأن البطاقة لا تعرف ملفه.</summary>
public sealed class ContraTypeService(
    IRepository<ContraTypeCard> cards,
    IRepository<ContraTypeItem> items,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IRepository<Customer> customers,
    IRepository<Store> stores,
    IUnitOfWork unitOfWork) : IContraTypeService
{
    public async Task<IReadOnlyList<ContraTypeCardResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var rows = (await items.Query().AsNoTracking().ToListAsync(ct)).ToLookup(i => i.ParentId);
        return (await cards.Query().AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct)).ConvertAll(c => ToResponse(c, rows[c.Id]));
    }

    public async Task<ContraTypeCardResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        ToResponse(await cards.GetRequiredAsync(id, ct), await items.Query().AsNoTracking().Where(i => i.ParentId == id).ToListAsync(ct));

    public Task<Guid> CreateAsync(ContraTypeCardRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var card = new ContraTypeCard(request.Name ?? "");
            await cards.AddAsync(card, ct);
            await ApplyAsync(card, request, ct);
            return card.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ContraTypeCardRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await cards.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var card = await cards.GetRequiredAsync(id, ct);
            items.RemoveRange(await items.Query().Where(i => i.ParentId == id).ToListAsync(ct));
            cards.Remove(card);
            return true;
        }, ct);

    private async Task ApplyAsync(ContraTypeCard card, ContraTypeCardRequest r, CancellationToken ct)
    {
        card.Update(r.Name);
        if (r.Items is null)
            return;
        if (r.Items.Select(i => i.TypeId).Distinct().Count() < r.Items.Count || r.Items.Any(i => i.TypeId == Guid.Empty))
            throw new DomainException("ContraType", Messages.ContraTypeInvalid);
        await customers.LoadRequiredAsync(r.Items.Select(i => i.ContraCustomerId).Where(id => id != Guid.Empty), ct);
        await stores.LoadRequiredAsync(r.Items.Select(i => i.ContraStoreId).Where(id => id != Guid.Empty), ct);

        items.RemoveRange(await items.Query().Where(i => i.ParentId == card.Id).ToListAsync(ct));
        foreach (var i in r.Items)
        {
            var item = new ContraTypeItem(card.Id);
            item.Update(i.TypeId, i.ContraTypeId, i.ContraCustomerId, i.ContraStoreId, await KindOfAsync(i.ContraTypeId, ct));
            await items.AddAsync(item, ct);
        }
    }

    private async Task<LinkedTypeKind> KindOfAsync(Guid typeId, CancellationToken ct) =>
        await billTypes.Query().AnyAsync(t => t.Id == typeId, ct) ? LinkedTypeKind.Bill
        : await voucherTypes.Query().AnyAsync(t => t.Id == typeId, ct) ? LinkedTypeKind.Voucher
        : await chequeTypes.Query().AnyAsync(t => t.Id == typeId, ct) ? LinkedTypeKind.Cheque
        : throw new DomainException("ContraType", Messages.ContraTypeInvalid);

    private static ContraTypeCardResponse ToResponse(ContraTypeCard card, IEnumerable<ContraTypeItem> rows) => new(card.Id, card.Name,
        [.. rows.Select(i => new ContraTypeItemDto { TypeId = i.TypeId, ContraTypeId = i.ContraTypeId, ContraCustomerId = i.ContraCustomerId, ContraStoreId = i.ContraStoreId })]);
}
