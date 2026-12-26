using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings.Customization;

namespace AlMamoun.Application.Settings;

/// <summary>اختصارات لوحة المفاتيح.</summary>
public sealed class ShortcutService(IRepository<Shortcut> shortcuts, IUnitOfWork unitOfWork) : IShortcutService
{
    public async Task<IReadOnlyList<ShortcutResponse>> GetAllAsync(int? type = null, CancellationToken ct = default) =>
        await shortcuts.Query().Where(s => type == null || s.Type == type).OrderBy(s => s.Type).ThenBy(s => s.Number)
            .Select(s => new ShortcutResponse(s.Id, s.Number, s.Type, s.Key, s.Text, s.MenuCommand, s.CommandParameter, s.CommandId))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(ShortcutRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = request.Type ?? 0;
            var shortcut = new Shortcut(await shortcuts.Query().Where(s => s.Type == type).NextNumberAsync(s => s.Number, ct), type,
                request.Key ?? 0, request.MenuCommand ?? 0, request.CommandParameter ?? 0, request.CommandId ?? Guid.Empty);
            shortcut.Update(text: request.Text);
            await EnsureKeyIsFreeAsync(shortcut, ct);
            await shortcuts.AddAsync(shortcut, ct);
            return shortcut.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ShortcutRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var shortcut = await shortcuts.GetRequiredAsync(id, ct);
            shortcut.Update(request.Type, request.Key, request.Text, request.MenuCommand, request.CommandParameter, request.CommandId);
            await EnsureKeyIsFreeAsync(shortcut, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            shortcuts.Remove(await shortcuts.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private async Task EnsureKeyIsFreeAsync(Shortcut shortcut, CancellationToken ct)
    {
        var (id, type, key) = (shortcut.Id, shortcut.Type, shortcut.Key);
        if (await shortcuts.Query().AnyAsync(s => s.Type == type && s.Key == key && s.Id != id, ct))
            throw new DomainException("ShortcutKey", Messages.ShortcutKeyUsed);
    }
}
