using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>الوثائق التي قد تُطلب مع الطلبيات.</summary>
public sealed class OrderDocumentService(
    IRepository<OrderDocument> documents,
    IRepository<OrderTypeDocument> links,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IOrderDocumentService
{
    public async Task<IReadOnlyList<OrderDocumentResponse>> GetAllAsync(CancellationToken ct = default) =>
        await documents.Query().OrderBy(d => d.Number).Select(d => new OrderDocumentResponse(d.Id, d.Number, d.Name, d.LatinName)).ToListAsync(ct);

    public Task<Guid> CreateAsync(OrderDocumentRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var document = new OrderDocument(request.Name ?? "");
            document.Update(number: await documents.Query().NextNumberAsync(d => d.Number, ct), latinName: request.LatinName);
            await documents.AddAsync(document, ct);
            return document.Id;
        }, ct);

    public Task UpdateAsync(Guid id, OrderDocumentRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            (await documents.GetRequiredAsync(id, ct)).Update(name: request.Name, latinName: request.LatinName);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var document = await documents.GetRequiredAsync(id, ct);
            var documentLinks = await links.Query().Where(l => l.DocumentId == id).ToListAsync(ct);
            if (documentLinks.Any(l => l.Selected != 0) || await usage.IsUsedAsync<OrderDocument>(id, ct, typeof(OrderTypeDocument)))
                throw new DomainException("InUse", Messages.CardInUse, document.Name);
            links.RemoveRange(documentLinks);
            documents.Remove(document);
            return true;
        }, ct);
}
