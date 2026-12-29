namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>مجموعة أو مادة في شجرة المواد، بترتيب العرض.</summary>
/// <param name="Quantity">كمية المادة، أو عدد مواد المجموعة وما تحتها.</param>
public sealed record MaterialTreeRow(Guid Id, Guid ParentId, bool IsGroup, string Code, string Name, int Level, string Unit, decimal Quantity);

public sealed record NewMaterialRow(Guid MaterialId, string Code, string Name, Guid GroupId, string GroupName, DateTime CreateDate, string Unit, decimal Quantity);

/// <param name="Quantity">ما يلزم منه لوحدة أولى واحدة من المادة المجمّعة.</param>
/// <param name="Available">الموجود منه بالوحدة نفسها.</param>
public sealed record AssembledPartRow(Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Available, bool IsFlexible, bool IsRequired);

/// <param name="CanAssemble">كم وحدة أولى يكفي لها الموجود من كل المكوّنات.</param>
public sealed record AssembledMaterialRow(
    Guid MaterialId, string Code, string Name, string Unit, decimal Available, decimal CanAssemble, IReadOnlyList<AssembledPartRow> Parts);

/// <param name="Quantity">الكمية التي تكافئ كميات بقية مواد البطاقة.</param>
/// <param name="LastPrice">آخر سعر شراء للوحدة.</param>
/// <param name="Value">كلفة الكمية المكافئة بآخر سعر شراء، وبها تُقارن البدائل.</param>
/// <param name="Available">الموجود بالوحدة نفسها.</param>
public sealed record AlternativeMaterialRow(
    Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Price, decimal LastPrice, decimal Value, decimal Available);

public sealed record AlternativeMaterialsRow(Guid CardId, string Code, string Name, IReadOnlyList<AlternativeMaterialRow> Materials);
