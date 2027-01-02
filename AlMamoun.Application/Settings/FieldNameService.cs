using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Settings;

/// <summary>أسماء الحقول التي غيّرها المستخدم.</summary>
public sealed class FieldNameService(IRepository<GeneralRecord> records, IUnitOfWork unitOfWork) : IFieldNameService
{
    public async Task<IReadOnlyList<FieldNameResponse>> GetListAsync(CancellationToken ct = default) =>
        await records.Query().Where(r => r.Type == GeneralRecord.FieldNameType).OrderBy(r => r.Number)
            .Select(r => new FieldNameResponse(r.Number, r.Text1, r.Text2)).ToListAsync(ct);

    public Task SetAsync(int field, FieldNameRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            if (await Of(field).FirstOrDefaultAsync(ct) is { } record)
                record.Rename(request.Name, request.LatinName);
            else
                await records.AddAsync(GeneralRecord.ForFieldName(field, request.Name, request.LatinName), ct);
            return true;
        }, ct);

    public Task ResetAsync(int field, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            records.RemoveRange(await Of(field).ToListAsync(ct));
            return true;
        }, ct);

    private IQueryable<GeneralRecord> Of(int field) => records.Query().Where(r => r.Type == GeneralRecord.FieldNameType && r.Number == field);
}
