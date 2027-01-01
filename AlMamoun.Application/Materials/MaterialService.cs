using System.Linq.Expressions;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Materials;

/// <summary>بطاقات المواد. الكمية والسعر الوسطي يغيّرهما ترحيل الفواتير فقط.</summary>
public sealed class MaterialService(
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<MaterialBarcode> barcodes,
    IRepository<MaterialCodingRule> codes,
    IRepository<CustomerMaterialPrice> customerPrices,
    IRepository<Option> options,
    IRepository<Picture> pictures,
    MaterialSelector selector,
    CardAccess access,
    MaterialParts parts,
    MaterialAccountsEditor accounts,
    CustomFieldEditor customFields,
    CurrencyService currencies,
    MainCards mainCards,
    IUsageChecker usage,
    OperationLog log,
    IUnitOfWork unitOfWork) : IMaterialService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<MaterialDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var m = await materials.GetRequiredAsync(id, ct);
        await access.EnsureMaterialAsync(m, PermissionOperation.Browse, ct);
        var sees = await SecretsAsync(ct);
        var components = await parts.GetComponentsAsync(id, ct);
        return new MaterialDetails
        {
            Id = m.Id, Number = m.Number, Code = m.Code, Name = m.Name, LatinName = m.LatinName, GroupId = m.GroupId, Type = m.Type,
            Specification = m.Specification, CodedCode = m.CodedCode, Origin = m.Origin, Company = m.Company, Position = m.Position,
            Dimensions = m.Dimensions, Color = m.Color, Provenance = m.Provenance, Quality = m.Quality, Model = m.Model,
            PictureId = m.PictureId, IsHidden = m.Hide, Security = m.Security, CreateDate = m.CreateDate,
            Unit1 = m.Unit1, Unit2 = m.Unit2, Unit2Factor = m.Unit2Factor, IsUnit2FactorVariable = m.IsUnit2FactorVariable,
            Unit3 = m.Unit3, Unit3Factor = m.Unit3Factor, IsUnit3FactorVariable = m.IsUnit3FactorVariable, DefaultUnit = m.MainUnit,
            IsIntegerQuantity = m.IsIntegerQuantity,
            Barcode = m.Barcode, Barcode2 = m.Barcode2, Barcode3 = m.Barcode3, ExtraBarcodes = await parts.GetExtraBarcodesAsync(id, ct),
            PriceBasis = m.PriceBasis, Prices = Stored(MaterialUnit.First), Unit2Prices = Stored(MaterialUnit.Second),
            Unit3Prices = Stored(MaterialUnit.Third), SellingPrices = Selling(MaterialUnit.First),
            Unit2SellingPrices = Selling(MaterialUnit.Second), Unit3SellingPrices = Selling(MaterialUnit.Third),
            AveragePrice = m.Security <= sees.Average ? m.AveragePrice : 0, MaxPrice = m.Security <= sees.LastPrice ? m.MaxPrice : 0,
            LastPrice = m.Security <= sees.LastPrice ? m.LastPrice : 0, LastPriceDate = m.LastPriceDate,
            IsLastPriceFromBill = m.DisableLastPrice, CalculatePriceFromComponents = m.CalculatePriceFromComponents,
            CurrencyId = m.CurrencyId, CurrencyRate = m.CurrencyRate, VatRatio = m.Vat, Bonus = m.Bonus, BonusOne = m.BonusOne,
            Quantity = m.Security <= sees.Quantity ? m.Quantity : 0, LowLimit = m.LowLimit, HighLimit = m.HighLimit, OrderLimit = m.OrderLimit,
            HasSerialNumbers = m.HasSerialNumbers, ForceSerialOnInput = m.ForceSerialOnInput, ForceSerialOnOutput = m.ForceSerialOnOutput,
            HasExpireDate = m.HasExpireDate, ForceExpireOnInput = m.ForceExpireOnInput, ForceExpireOnOutput = m.ForceExpireOnOutput,
            HasProductionDate = m.HasProductionDate,
            Components = [.. components.Select(c => new MaterialComponentResponse(c.Material.Id, c.Material.Code,
                LocalName.Of(c.Material.Name, c.Material.LatinName), c.Row.Quantity, c.Row.Unit, c.Material.UnitName(c.Row.Unit),
                c.Row.IsFlexible, c.Row.IsRequired, c.Row.PrintInBill, c.Row.PrintPriceInBill, c.Row.SharedField, c.Row.BonusValue))],
            Accounts = await accounts.GetAsync(id, ct),
            CustomFields = await customFields.GetAsync(CustomFieldTarget.Material, id, ct)
        };

        MaterialPrices Stored(MaterialUnit unit) => SalePrices.Read(t => m.GetPrice(t, unit));

        MaterialPrices Selling(MaterialUnit unit) =>
            SalePrices.Read(t => m.HasUnit(unit) ? MaterialParts.SellingPrice(m, components, t, unit) : 0);
    }

    public async Task<PagedResult<MaterialResponse>> GetListAsync(
        MaterialFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        await (await access.MaterialsAsync(await selector.SelectAsync(filter, ct), PermissionOperation.Browse, ct)).AsNoTracking().OrderBy(m => m.Code)
            .Select(ToResponse(await SecretsAsync(ct))).ToPagedAsync(page, pageSize, ct);

    // المصدر: prcGetMatIDByRef
    public async Task<IReadOnlyList<MaterialMatch>> FindAsync(string value, CancellationToken ct = default)
    {
        var extra = await barcodes.Query().AsNoTracking().Where(b => b.Barcode == value).ToListAsync(ct);
        var extraIds = extra.Select(b => b.MaterialId).ToList();
        var found = await (await access.MaterialsAsync(materials.Query(), PermissionOperation.Browse, ct)).AsNoTracking()
            .Where(m => m.Barcode == value || m.Barcode2 == value || m.Barcode3 == value || extraIds.Contains(m.Id)
                || m.Code == value || m.Name == value || m.LatinName == value)
            .OrderBy(m => m.Code).ToListAsync(ct);
        return [.. found.Select(m => new MaterialMatch(m.Id, m.Code, LocalName.Of(m.Name, m.LatinName),
            extra.Find(b => b.MaterialId == m.Id)?.MaterialUnit ?? m.UnitOfBarcode(value)))];
    }

    // ── الإضافة والتعديل ─────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(MaterialRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task<Guid> AddAsync(MaterialRequest request, CancellationToken ct, Guid? id = null)
    {
        await access.EnsureAsync(PermissionSubject.Material, PermissionOperation.Enter, request.Security ?? 1, ct);
        await materials.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, request.CurrencyRate, DateTime.Today, ct);

        var material = new Material(request.Code ?? "", request.Name ?? "");
        material.KeepImportedId(id);
        await EnsureNameIsFreeAsync(material.Name, material.Id, ct);
        material.Update(number: await materials.Query().NextNumberAsync(m => m.Number, ct), security: 1, createDate: DateTime.Today);
        material.SetPricing(priceBasis: MaterialPriceBasis.Fixed, currencyId: currencyId, currencyRate: rate);
        await ApplyAsync(material, request, ct);
        await access.PlaceAsync(material, ct);
        await materials.AddAsync(material, ct);
        await log.RecordAsync(UserLogOperation.Material, material, UserLogEvent.Add, ct);
        await ApplyPartsAsync(material, request, ct);
        await customFields.SaveAsync(CustomFieldTarget.Material, material.Id, request.CustomFields, isNew: true, ct);
        return material.Id;
    }

    public Task UpdateAsync(Guid id, MaterialRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ModifyAsync(id, request, ct);
            return true;
        }, ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task ModifyAsync(Guid id, MaterialRequest request, CancellationToken ct)
    {
        var material = await materials.GetRequiredAsync(id, ct);
        await access.EnsureMaterialAsync(material, PermissionOperation.Modify, ct);
        await access.EnsureAsync(PermissionSubject.Material, PermissionOperation.Modify, request.Security ?? 0, ct);
        await materials.EnsureCodeIsFreeAsync(request.Code, id, ct);
        if (request.Name is { } name && name != material.Name)
            await EnsureNameIsFreeAsync(name, id, ct);
        await ChangeAsync(material, request, ct);
    }

    // المصدر: prcModifyMats و prcModifyBonus و prcReGenerateMatCodeAndName
    public Task<MaterialBulkResult> UpdateManyAsync(MaterialBulkRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var changes = request.Changes ?? new MaterialRequest();
            if (changes is not { Code: null, Name: null, LatinName: null, Barcode: null, Barcode2: null, Barcode3: null, ExtraBarcodes: null })
                throw new DomainException("MaterialBulk", Messages.FieldNotForManyMaterials);

            await access.EnsureAsync(PermissionSubject.Material, PermissionOperation.Modify, changes.Security ?? 0, ct);
            // ما لا يحق له تعديله يُتجاوز. المصدر: prcModifyBonus
            var selected = await (await access.MaterialsAsync(await selector.SelectAsync(request.Filter, ct), PermissionOperation.Modify, ct)).OrderBy(m => m.Number).ToListAsync(ct);
            // الاسم الأساسي يُستخرج قبل تغيير الخصائص، لأن الاسم الحالي يحتوي قيمها القديمة
            var baseNames = selected.ToDictionary(m => m.Id, MaterialNaming.BaseName);
            foreach (var material in selected)
                await ChangeAsync(material, changes, ct);
            return new MaterialBulkResult(selected.Count,
                request.Naming is { } naming ? await RenameAsync(selected, baseNames, naming, ct) : []);
        }, ct);

    public Task CopyAccountsAsync(Guid id, Guid sourceId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureMaterialAsync((await materials.LoadRequiredAsync([id, sourceId], ct))[id], PermissionOperation.Modify, ct);
            if (id != sourceId)
                await accounts.CopyAsync(sourceId, MaterialAccountsOwner.Material, [id], ct);
            return true;
        }, ct);

    public Task<int> ReplaceAccountAsync(Guid accountId, Guid newAccountId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            // يشمل كل المواد، فتلزم أعلى درجة
            await access.EnsureAsync(PermissionSubject.Material, PermissionOperation.Modify, UserPermission.MaxLevel, ct);
            return await accounts.ReplaceAccountAsync(accountId, newAccountId, ct);
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var material = await materials.GetRequiredAsync(id, ct);
            await access.EnsureMaterialAsync(material, PermissionOperation.Delete, ct);
            material.EnsureCanDelete(await usage.IsUsedAsync<Material>(id, ct, MaterialParts.OwnedTypes));
            await accounts.DeleteAsync([id], ct);
            await parts.DeleteAsync(material, ct);
            await customFields.DeleteAsync(CustomFieldTarget.Material, id, ct);
            await log.RecordAsync(UserLogOperation.Material, material, UserLogEvent.Delete, ct);
            materials.Remove(material);
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>تعديل مادة موجودة.</summary>
    private async Task ChangeAsync(Material material, MaterialRequest request, CancellationToken ct)
    {
        await log.RecordAsync(UserLogOperation.Material, material, UserLogEvent.Modify, ct);
        foreach (var (unit, factor) in new[] { (MaterialUnit.Second, request.Unit2Factor), (MaterialUnit.Third, request.Unit3Factor) })
            if (factor is not null && factor != material.UnitFactor(unit))
                material.EnsureCanChangeFactor(unit, factor, await parts.IsUnitUsedAsync(material.Id, unit, ct));

        if (request.CurrencyId is not null || request.CurrencyRate is not null)
        {
            var (currencyId, rate) = await currencies.ResolveAsync(
                request.CurrencyId ?? material.CurrencyId, request.CurrencyRate, DateTime.Today, ct);
            if (currencyId != material.CurrencyId)
                await ChangeCustomerPricesCurrencyAsync(material.Id, currencyId, ct);
            material.SetPricing(currencyId: currencyId, currencyRate: rate);
        }
        await ApplyAsync(material, request, ct);
        await ApplyPartsAsync(material, request, ct);
        await customFields.SaveAsync(CustomFieldTarget.Material, material.Id, request.CustomFields, isNew: false, ct);
    }

    private async Task ApplyAsync(Material material, MaterialRequest request, CancellationToken ct)
    {
        if (request.GroupId is { } groupId && groupId != Guid.Empty && groupId != material.GroupId)
        {
            (await groups.GetRequiredAsync(groupId, ct)).EnsureHoldsCards();
            await mainCards.EnsureGroupAllowedAsync(groupId, ct);
        }

        if (request.PictureId is { } pictureId && pictureId != Guid.Empty)
            await pictures.GetRequiredAsync(pictureId, ct);

        material.Update(code: request.Code, name: request.Name, latinName: request.LatinName, security: request.Security,
            codedCode: request.CodedCode, specification: request.Specification, origin: request.Origin, company: request.Company,
            type: request.Type, position: request.Position, dimensions: request.Dimensions, vat: request.VatRatio, color: request.Color,
            provenance: request.Provenance, quality: request.Quality, model: request.Model, groupId: request.GroupId,
            pictureId: request.PictureId, hide: request.IsHidden, isIntegerQuantity: request.IsIntegerQuantity);

        var (factor2, factor3, basis) = (material.Unit2Factor, material.Unit3Factor, material.PriceBasis);
        material.SetUnits(barcode: request.Barcode, unit1: request.Unit1, unit2: request.Unit2, unit2Factor: request.Unit2Factor,
            unit3: request.Unit3, unit3Factor: request.Unit3Factor, isUnit2FactorVariable: request.IsUnit2FactorVariable,
            isUnit3FactorVariable: request.IsUnit3FactorVariable, barcode2: request.Barcode2, barcode3: request.Barcode3,
            defaultUnit: request.DefaultUnit);
        material.SetTracking(highLimit: request.HighLimit, lowLimit: request.LowLimit, orderLimit: request.OrderLimit,
            hasSerialNumbers: request.HasSerialNumbers, forceSerialOnInput: request.ForceSerialOnInput,
            forceSerialOnOutput: request.ForceSerialOnOutput, hasExpireDate: request.HasExpireDate,
            forceExpireOnInput: request.ForceExpireOnInput, forceExpireOnOutput: request.ForceExpireOnOutput,
            hasProductionDate: request.HasProductionDate);

        material.SetPricing(priceBasis: request.PriceBasis, bonus: request.Bonus, bonusOne: request.BonusOne,
            calculatePriceFromComponents: request.CalculatePriceFromComponents);
        SetPrices(MaterialUnit.First, request.Prices, recalculate: false);
        SetPrices(MaterialUnit.Second, request.Unit2Prices, material.Unit2Factor != factor2 || material.PriceBasis != basis);
        SetPrices(MaterialUnit.Third, request.Unit3Prices, material.Unit3Factor != factor3 || material.PriceBasis != basis);
        // من لا يرى آخر سعر تعيده شاشته صفراً، فلا يُكتب
        if (request.LastPrice is { } lastPrice && material.Security <= await access.LimitAsync(PermissionSubject.MaterialLastPrice, PermissionOperation.Enter, ct))
            material.SetPrice(MaterialPriceType.LastPrice, MaterialUnit.First, lastPrice);

        // السعر المرسل يبقى، وما لم يُرسل يُحسب من الوحدة الأولى إذا تغيّر سعرها أو المعامل
        void SetPrices(MaterialUnit unit, MaterialPricesRequest? sent, bool recalculate)
        {
            foreach (var type in SalePrices.Types)
                if (sent.Of(type) is { } value)
                    material.SetPrice(type, unit, value);
                else if (unit != MaterialUnit.First && (recalculate || request.Prices.Of(type) is not null))
                    material.SetPrice(type, unit, material.PriceFromFirstUnit(type, unit));
        }
    }

    private async Task ApplyPartsAsync(Material material, MaterialRequest request, CancellationToken ct)
    {
        if (request.Barcode is not null || request.Barcode2 is not null || request.Barcode3 is not null || request.ExtraBarcodes is not null)
            await parts.SetBarcodesAsync(material, request.ExtraBarcodes, ct);
        await parts.SetComponentsAsync(material, request.Components, ct);
        await accounts.SetAsync(MaterialAccountsOwner.Material, material.Id, request.Accounts, ct);
        if (request.Type is not null)
            await parts.SyncAssetAsync(material, ct);
    }

    private async Task EnsureNameIsFreeAsync(string name, Guid id, CancellationToken ct)
    {
        if (await materials.Query().AnyAsync(m => m.Name == name && m.Id != id, ct)
            && !await options.IsOnAsync(OptionNames.MaterialNameCanRepeat, ct))
            throw new DomainException("NameUsed", Messages.MaterialNameUsed, name);
    }

    /// <summary>
    /// أسعار الزبائن تُعرض بعملة المادة، فتتبعها. السعر المسجّل نفسه لا يتغير. المصدر: trg_mt000_UpdatePrices.
    /// </summary>
    private async Task ChangeCustomerPricesCurrencyAsync(Guid materialId, Guid currencyId, CancellationToken ct)
    {
        foreach (var price in await customerPrices.Query().Where(p => p.MaterialId == materialId).ToListAsync(ct))
            price.Update(currencyId: currencyId, currencyRate: (await currencies.ResolveAsync(currencyId, null, price.Date, ct)).Rate);
    }

    private async Task<IReadOnlyList<MaterialMatch>> RenameAsync(
        List<Material> selected, Dictionary<Guid, string> baseNames, MaterialNamingRequest naming, CancellationToken ct)
    {
        if (naming.CodeParts.Contains(MaterialCodingField.Name))
            throw new DomainException("CodingField", Messages.CodingFieldNotAllowed, MaterialCodingField.Name);

        var groupNames = await groups.Query().ToDictionaryAsync(g => g.Id, g => g.Name, ct);
        var codeOf = (await codes.Query().AsNoTracking().OrderBy(c => c.Number).ToListAsync(ct))
            .ToLookup(c => (c.Type, c.Name.ToUpperInvariant()), c => c.Code);
        var canRepeatName = await options.IsOnAsync(OptionNames.MaterialNameCanRepeat, ct);

        var skipped = new List<MaterialMatch>();
        foreach (var m in selected)
        {
            var code = naming.CodeParts.Count == 0
                ? m.Code
                : Join(naming.CodeSeparator, naming.CodeParts.Select(f => codeOf[(f, Value(m, f).ToUpperInvariant())].FirstOrDefault() ?? ""));
            var name = naming.NameParts.Count == 0 ? m.Name : Join(naming.NameSeparator, naming.NameParts.Select(f => Value(m, f)));
            if (code == m.Code && name == m.Name)
                continue;
            if (code.Length == 0 || name.Length == 0
                || await materials.Query().AnyAsync(o => o.Id != m.Id && (o.Code == code || (!canRepeatName && o.Name == name)), ct))
            {
                skipped.Add(new MaterialMatch(m.Id, m.Code, LocalName.Of(m.Name, m.LatinName), null));
                continue;
            }
            m.Update(code: code, name: name);
            // الفحص التالي يقرأ من القاعدة، فيجب أن يرى الرمز الجديد
            await unitOfWork.SaveChangesAsync(ct);
        }
        return skipped;

        string Value(Material m, MaterialCodingField field) => field switch
        {
            MaterialCodingField.Name => baseNames[m.Id],
            MaterialCodingField.Group => groupNames.GetValueOrDefault(m.GroupId, ""),
            _ => MaterialNaming.ValueOf(m, field)
        };

        static string Join(string separator, IEnumerable<string> values) => string.Join(separator, values.Where(v => v.Length > 0));
    }

    /// <summary>سرية المواد التي يرى كمياتها وآخر أسعارها ووسطيها. لغيرها تظهر صفراً. المصدر: fnGetUserMaterialSec_Balance و fnGetReadMatLastPrice و prcGetAvgPrice.</summary>
    private sealed record Secrets(int Quantity, int LastPrice, int Average);

    private async Task<Secrets> SecretsAsync(CancellationToken ct) => new(
        await access.LimitAsync(PermissionSubject.MaterialBalance, PermissionOperation.Enter, ct),
        await access.LimitAsync(PermissionSubject.MaterialLastPrice, PermissionOperation.Enter, ct),
        await access.LimitAsync(PermissionSubject.AveragePrice, PermissionOperation.Enter, ct));

    private static Expression<Func<Material, MaterialResponse>> ToResponse(Secrets sees)
    {
        var (quantity, lastPrice, average) = (sees.Quantity, sees.LastPrice, sees.Average);
        return m => new MaterialResponse(
        m.Id, m.Code, m.Name, m.LatinName, m.GroupId, m.Type, m.Hide, m.Assemble, m.Barcode, m.Unit1, m.Unit2, m.Unit2Factor, m.Unit3,
        m.Unit3Factor, m.DefaultUnit, m.PriceBasis, new MaterialPrices(m.Whole, m.Half, m.Export, m.Vendor, m.Retail, m.EndUser),
        m.Vat, m.Security <= quantity ? m.Quantity : 0, m.Security <= average ? m.AveragePrice : 0, m.Security <= lastPrice ? m.LastPrice : 0);
    }
}
