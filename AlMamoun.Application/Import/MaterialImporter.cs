using AlMamoun.Application.Currencies;
using AlMamoun.Application.Materials;
using AlMamoun.Contracts.DTOs.Import;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Import;

/// <summary>استيراد المواد ومجموعاتها. المطابقة بالرمز، والمجموعة الناقصة تُنشأ. المصدر: repImpMatState والوثائق الرسمية.</summary>
public sealed class MaterialImporter(
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<MaterialBarcode> barcodes,
    IRepository<Currency> currencies,
    IRepository<Option> options,
    CurrencyService currencyService,
    MaterialService materialService,
    MaterialGroupService groupService,
    ImportRunner runner)
{
    private const string GroupMark = "<Grp>";
    private static readonly MaterialPriceType[] PriceTypes =
        [MaterialPriceType.Whole, MaterialPriceType.Half, MaterialPriceType.Export, MaterialPriceType.Vendor, MaterialPriceType.Retail, MaterialPriceType.EndUser];

    internal async Task<ImportReport> ImportAsync(Stream file, MaterialImportRequest r, CancellationToken ct)
    {
        var table = await ImportTable.ReadAsync(file, r, ImportKind.Materials, GroupMark, ct);
        if ((table.Has(ImportColumn.ForceSerialOnInput) || table.Has(ImportColumn.ForceSerialOnOutput)) && !table.Has(ImportColumn.HasSerialNumbers))
            throw new DomainException("ImportColumn", Messages.ImportSerialRequired);
        return await runner.RunAsync(failed => StudyAsync(table, r, failed, ct), r.Preview, r.SkipFailed, ct);
    }

    private async Task<List<ImportStep>> StudyAsync(ImportTable table, MaterialImportRequest r, IReadOnlyDictionary<int, string> failed, CancellationToken ct)
    {
        var old = await materials.Query().AsNoTracking().Select(m => new { m.Id, m.Code, m.Name, m.Unit2, m.Unit3, m.Unit2Factor, m.Unit3Factor }).ToListAsync(ct);
        var byCode = old.DistinctBy(m => m.Code, StringComparer.OrdinalIgnoreCase).ToDictionary(m => m.Code, StringComparer.OrdinalIgnoreCase);
        var nameOwner = old.DistinctBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(m => m.Name, m => m.Code, StringComparer.OrdinalIgnoreCase);
        var namesRepeat = await options.IsOnAsync(OptionNames.MaterialNameCanRepeat, ct);
        var barcodeOwner = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (await options.IsOnAsync(OptionNames.MaterialBarcodeIsUnique, ct))
        {
            var codeOf = old.ToDictionary(m => m.Id, m => m.Code);
            foreach (var b in await barcodes.Query().AsNoTracking().Select(b => new { b.Barcode, b.MaterialId }).ToListAsync(ct))
                if (codeOf.TryGetValue(b.MaterialId, out var owner))
                    barcodeOwner.TryAdd(b.Barcode, owner);
        }
        else
            barcodeOwner = null;
        var currencyOf = (await currencies.Query().AsNoTracking().ToListAsync(ct)).DistinctBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(c => c.Code, c => c.Id, StringComparer.OrdinalIgnoreCase);
        var rateOf = new Dictionary<Guid, decimal>();

        var allGroups = await groups.Query().AsNoTracking().OrderBy(g => g.Number).Select(g => new { g.Id, g.Code, g.Name }).ToListAsync(ct);
        var groupByCode = allGroups.DistinctBy(g => g.Code, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Code, g => g.Id, StringComparer.OrdinalIgnoreCase);
        var groupByName = allGroups.DistinctBy(g => g.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Name, g => g.Id, StringComparer.OrdinalIgnoreCase);
        var steps = new List<ImportStep>();
        var created = new Dictionary<Guid, Guid>();
        foreach (var head in table.Heads)
            if (head.Length >= 1 && head[0].Length > 0 && !groupByCode.ContainsKey(head[0]))
                AddGroup(0, head[0], head.ElementAtOrDefault(1) is { Length: > 0 } name ? name : head[0], null,
                    groupByCode.TryGetValue(head.ElementAtOrDefault(2) ?? "", out var parentId) ? parentId : null);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in table.Lines)
        {
            var (code, name) = (table.Text(line, ImportColumn.Code)!, table.Text(line, ImportColumn.Name)!);
            if (failed.TryGetValue(line.Number, out var failure))
            {
                steps.Add(ImportStep.Fail(line.Number, code, name, failure));
                continue;
            }
            try
            {
                steps.Add(await StudyLineAsync(line, code, name));
            }
            catch (DomainException e)
            {
                steps.Add(ImportStep.Fail(line.Number, code, name, e.Message));
            }
        }
        return steps;

        async Task<ImportStep> StudyLineAsync(ImportLine line, string code, string name)
        {
            ImportStep Ignore(string note) => ImportStep.Ignore(line.Number, code, name, note);
            if (code.Length == 0)
                return Ignore(Messages.ImportCodeEmpty);
            if (name.Length == 0)
                return Ignore(Messages.ImportNameEmpty);
            if (!seen.Add(code))
                return Ignore(Messages.ImportCodeRepeated);
            var existing = byCode.GetValueOrDefault(code);
            if (existing is not null && !r.UpdateExisting)
                return Ignore(Messages.ImportCodeExists);
            if (existing is null && r is { UpdateExisting: true, OnlyExisting: true })
                return Ignore(Messages.ImportOnlyExisting);
            var keepsName = existing is not null && r.KeepNames;
            if (!namesRepeat && !keepsName && nameOwner.TryGetValue(name, out var owner) && !owner.Equals(code, StringComparison.OrdinalIgnoreCase))
                return Ignore(Messages.ImportNameRepeated);
            string[] sent = [.. new[] { ImportColumn.Barcode, ImportColumn.Barcode2, ImportColumn.Barcode3 }.Select(c => table.Text(line, c)).OfType<string>().Where(b => b.Length > 0)];
            if (barcodeOwner is not null && sent.Any(b => barcodeOwner.TryGetValue(b, out var holder) && !holder.Equals(code, StringComparison.OrdinalIgnoreCase)))
                return Ignore(Messages.ImportBarcodeRepeated);

            var request = await RequestAsync(line, existing is null, existing?.Unit2 ?? "", existing?.Unit3 ?? "", existing?.Unit2Factor ?? 0, existing?.Unit3Factor ?? 0);
            var (groupCode, groupName) = (table.Text(line, ImportColumn.GroupCode), table.Text(line, ImportColumn.GroupName));
            var hasGroup = (groupCode ?? groupName)!.Length > 0;
            if (!hasGroup && existing is null)
                return Ignore(Messages.ImportGroupEmpty);
            Guid? group = existing is not null && r.KeepGroups ? null : hasGroup ? GroupOf(line, groupCode, groupName) : Guid.Empty;

            nameOwner.TryAdd(name, code);
            foreach (var barcode in sent)
                barcodeOwner?.TryAdd(barcode, code);
            var full = request with { Code = existing is null ? code : null, Name = keepsName ? null : name, CustomFields = ImportFields.Of(line, r.CustomFields) };
            MaterialRequest WithGroup() => full with { GroupId = group is { } key ? created.GetValueOrDefault(key, key) : null };
            return existing is null
                ? new ImportStep(line.Number, code, name, ImportAction.Add, "", () => materialService.AddAsync(WithGroup(), ct))
                : new ImportStep(line.Number, code, name, ImportAction.Modify, "", async () =>
                {
                    await materialService.ModifyAsync(existing.Id, WithGroup(), ct);
                    return existing.Id;
                });
        }

        // بالرمز إذا كان في الملف، وإلا فبالاسم. والناقص منهما يأخذ الآخر
        Guid GroupOf(ImportLine line, string? code, string? name)
        {
            if (code is not null ? groupByCode.TryGetValue(code, out var id) : groupByName.TryGetValue(name!, out id))
                return id;
            return AddGroup(line.Number, code is { Length: > 0 } ? code : name!, name is { Length: > 0 } ? name : code!, table.Text(line, ImportColumn.GroupLatinName), null);
        }

        Guid AddGroup(int line, string code, string name, string? latinName, Guid? parentId)
        {
            var key = Guid.NewGuid();
            groupByCode[code] = key;
            groupByName.TryAdd(name, key);
            steps.Add(new ImportStep(line, code, name, ImportAction.Add, "", async () => created[key] = await groupService.AddAsync(
                new MaterialGroupRequest { Code = code, Name = name, LatinName = latinName, ParentId = parentId is { } p ? created.GetValueOrDefault(p, p) : null }, ct), IsListed: false));
            return key;
        }

        async Task<MaterialRequest> RequestAsync(ImportLine line, bool isNew, string oldUnit2, string oldUnit3, decimal oldFactor2, decimal oldFactor3)
        {
            string? Of(ImportColumn column) => table.Text(line, column);
            decimal? Num(ImportColumn column) => table.Number(line, column);
            Guid? currencyId = currencyOf.TryGetValue(Of(ImportColumn.CurrencyCode) ?? "", out var known) ? known : null;
            // الأسعار في الملف بعملة المادة، وتُخزّن بالأساسية
            var rate = Num(ImportColumn.CurrencyRate) is { } given and > 0 ? given : 1;
            if (rate == 1 && currencyId is { } id && !rateOf.TryGetValue(id, out rate))
                rateOf[id] = rate = (await currencyService.ResolveAsync(id, null, DateTime.Today, ct)).Rate;

            var (unit2, unit3) = (Of(ImportColumn.Unit2), Of(ImportColumn.Unit3));
            var (factor2, variable2) = FactorOf(ImportColumn.Unit2Factor, ImportColumn.Unit2FactorIsVariable);
            var (factor3, variable3) = FactorOf(ImportColumn.Unit3Factor, ImportColumn.Unit3FactorIsVariable);
            var has2 = (unit2 ?? oldUnit2).Length > 0 && (factor2 ?? oldFactor2) > 0;
            var has3 = (unit3 ?? oldUnit3).Length > 0 && (factor3 ?? oldFactor3) > 0;
            MaterialUnit? unit = Of(ImportColumn.DefaultUnit) is { } text ? ImportTable.Choice<MaterialUnit>(text) ?? MaterialUnit.First : null;
            if ((unit == MaterialUnit.Second && !has2) || (unit == MaterialUnit.Third && !has3))
                unit = MaterialUnit.First;

            var (low, high, order) = (Num(ImportColumn.LowLimit), Num(ImportColumn.HighLimit), Num(ImportColumn.OrderLimit));
            if (low is { } l && high is { } h && h != 0 && h < l)
                high = low;
            if (order is { } o && o != 0 && low is { } min && high is { } max and > 0)
                order = Math.Clamp(o, min, max);
            return new MaterialRequest
            {
                LatinName = Of(ImportColumn.LatinName), Specification = Of(ImportColumn.Specification), Type = TypeOf(Of(ImportColumn.MaterialType)),
                Barcode = NotEmpty(ImportColumn.Barcode), Barcode2 = has2 ? NotEmpty(ImportColumn.Barcode2) : null, Barcode3 = has3 ? NotEmpty(ImportColumn.Barcode3) : null,
                Unit1 = Of(ImportColumn.Unit1), Unit2 = unit2, Unit3 = unit3, Unit2Factor = factor2, Unit3Factor = factor3,
                IsUnit2FactorVariable = variable2, IsUnit3FactorVariable = variable3, DefaultUnit = unit,
                PriceBasis = Of(ImportColumn.PriceBasis) is { } basis ? ImportTable.Choice<MaterialPriceBasis>(basis) ?? MaterialPriceBasis.Fixed : isNew ? MaterialPriceBasis.Fixed : null,
                Prices = PricesOf(""), Unit2Prices = has2 ? PricesOf("2") : null, Unit3Prices = has3 ? PricesOf("3") : null, LastPrice = Price(ImportColumn.LastPrice),
                CurrencyId = currencyId, CurrencyRate = currencyId is null ? null : rate, VatRatio = Num(ImportColumn.VatRatio),
                Bonus = Num(ImportColumn.Bonus), BonusOne = Num(ImportColumn.BonusOne), IsHidden = table.Flag(line, ImportColumn.IsHidden),
                Dimensions = Of(ImportColumn.Dimensions), Position = Of(ImportColumn.Position), Company = Of(ImportColumn.Company), Origin = Of(ImportColumn.Origin),
                Model = Of(ImportColumn.Model), Quality = Of(ImportColumn.Quality), Provenance = Of(ImportColumn.Provenance), Color = Of(ImportColumn.Color),
                LowLimit = low, HighLimit = high, OrderLimit = order, HasExpireDate = table.Flag(line, ImportColumn.HasExpireDate),
                HasProductionDate = table.Flag(line, ImportColumn.HasProductionDate), HasSerialNumbers = table.Flag(line, ImportColumn.HasSerialNumbers),
                ForceSerialOnInput = table.Flag(line, ImportColumn.ForceSerialOnInput), ForceSerialOnOutput = table.Flag(line, ImportColumn.ForceSerialOnOutput),
                Security = Of(ImportColumn.Security) is { } security ? security.Trim() is "2" or "3" ? security.Trim()[0] - '0' : 1 : null
            };

            string? NotEmpty(ImportColumn column) => Of(column) is { Length: > 0 } value ? value : null;

            // السالب يُتجاهل
            decimal? Price(ImportColumn column) => Num(column) is { } value and >= 0 ? value * rate : null;

            MaterialPricesRequest? PricesOf(string suffix)
            {
                var prices = PriceTypes.ToDictionary(t => t, t => Price(Enum.Parse<ImportColumn>($"{t}Price{suffix}")));
                return prices.Values.All(p => p is null) ? null : new MaterialPricesRequest
                {
                    Whole = prices[MaterialPriceType.Whole], Half = prices[MaterialPriceType.Half], Export = prices[MaterialPriceType.Export],
                    Vendor = prices[MaterialPriceType.Vendor], Retail = prices[MaterialPriceType.Retail], EndUser = prices[MaterialPriceType.EndUser]
                };
            }

            // المعامل رقم، أو كلمة تعني أنه متغير
            (decimal? Factor, bool? IsVariable) FactorOf(ImportColumn factor, ImportColumn isVariable)
            {
                var flag = table.Flag(line, isVariable);
                return Of(factor) is { } value && string.Equals(value, Messages.ImportVariable, StringComparison.OrdinalIgnoreCase) ? (null, true) : (Num(factor), flag);
            }
        }
    }

    private static MaterialType? TypeOf(string? text) => text?.ToLowerInvariant() switch
    {
        null => null,
        "خ" or "sr" => MaterialType.Service,
        "أ" or "as" => MaterialType.Asset,
        _ => ImportTable.Choice<MaterialType>(text) ?? MaterialType.Stock
    };
}
