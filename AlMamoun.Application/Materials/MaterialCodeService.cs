using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>رموز قيم خصائص المواد.</summary>
public sealed class MaterialCodeService(IRepository<MaterialCodingRule> codes, IUnitOfWork unitOfWork) : IMaterialCodeService
{
    public async Task<IReadOnlyList<MaterialCodeResponse>> GetListAsync(MaterialCodingField? field = null, CancellationToken ct = default) =>
        await codes.Query().AsNoTracking().Where(c => field == null || c.Type == field).OrderBy(c => c.Type).ThenBy(c => c.Number)
            .Select(c => new MaterialCodeResponse(c.Id, c.Type, c.Number, c.Code, c.Name, c.LatinName, c.Notes)).ToListAsync(ct);

    public Task<Guid> CreateAsync(MaterialCodeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = request.Field ?? MaterialCodingField.Name;
            var code = new MaterialCodingRule(type, request.Name ?? "");
            code.Update(number: await codes.Query().Where(c => c.Type == type).NextNumberAsync(c => c.Number, ct));
            await ApplyAsync(code, request, ct);
            await codes.AddAsync(code, ct);
            return code.Id;
        }, ct);

    public Task UpdateAsync(Guid id, MaterialCodeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await codes.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            codes.Remove(await codes.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    /// <summary>القيمة الواحدة لها رمز واحد، وإلا لا يُعرف أي رمز يدخل في التوليد.</summary>
    private async Task ApplyAsync(MaterialCodingRule code, MaterialCodeRequest request, CancellationToken ct)
    {
        code.Update(type: request.Field, code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes);
        if (await codes.Query().AnyAsync(c => c.Id != code.Id && c.Type == code.Type && c.Name == code.Name, ct))
            throw new DomainException("NameUsed", Messages.MaterialCodeValueUsed, code.Name);
    }
}
