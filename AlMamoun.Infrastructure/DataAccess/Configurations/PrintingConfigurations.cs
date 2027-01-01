using AlMamoun.Domain.Printing;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Printing مع جداولها.

public class LabelPaperConfiguration : IEntityTypeConfiguration<LabelPaper>
{
    public void Configure(EntityTypeBuilder<LabelPaper> builder)
    {
        builder.ToTable("pp000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Size, "Size", "int", "(0)");
        builder.Column(x => x.PaperWidth, "PaperWidth", "int", "(0)");
        builder.Column(x => x.PaperHeight, "PaperHeight", "int", "(0)");
        builder.Column(x => x.TopMargin, "TopMargin", "int", "(0)");
        builder.Column(x => x.SideMargin, "SideMargin", "int", "(0)");
        builder.Column(x => x.VerticalStep, "VertStep", "int", "(0)");
        builder.Column(x => x.HorizontalStep, "HorzStep", "int", "(0)");
        builder.Column(x => x.LabelWidth, "LabelWidth", "int", "(0)");
        builder.Column(x => x.LabelHeight, "LabelHeight", "int", "(0)");
        builder.Column(x => x.Columns, "XLabelCnt", "int", "(0)");
        builder.Column(x => x.Rows, "YLabelCnt", "int", "(0)");
    }
}

public class LabelDesignConfiguration : IEntityTypeConfiguration<LabelDesign>
{
    public void Configure(EntityTypeBuilder<LabelDesign> builder)
    {
        builder.ToTable("ds000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Width, "Width", "int", "(0)");
        builder.Column(x => x.Height, "Height", "int", "(0)");

        builder.HasIndex(x => x.Number, "ds000_ndx_100");
        builder.HasIndex(x => x.Type, "ds000_ndx_101");
        builder.HasIndex(x => x.Name, "ds000_ndx_102");
        builder.HasIndex(x => x.LatinName, "ds000_ndx_103");
        builder.Children(x => x.Fields, x => x.DesignId);
    }
}

public class LabelFieldConfiguration : IEntityTypeConfiguration<LabelField>
{
    public void Configure(EntityTypeBuilder<LabelField> builder)
    {
        builder.ToTable("df000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DesignId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.X, "xPos", "int", "(0)");
        builder.Column(x => x.Y, "yPos", "int", "(0)");
        builder.Column(x => x.Width, "Width", "int", "(0)");
        builder.Column(x => x.Height, "Height", "int", "(0)");
        builder.Column(x => x.Text, "Text", "nvarchar(250)", "''");
        builder.Column(x => x.Select, "Select", "int", "(0)");
        builder.Column(x => x.FontId, "FontGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FontColor, "FontColor", "int", "(0)");
        builder.Column(x => x.Alignment, "Align", "int", "(0)");
        builder.Column(x => x.Direction, "Direct", "int", "(0)");
        builder.Column(x => x.RightToLeft, "RTL", "int", "(0)");
        builder.Column(x => x.WrapText, "WrapTxt", "int", "(0)");
        builder.Column(x => x.BackColor, "BackColor", "int", "(0)");
        builder.Column(x => x.BorderColor, "BorderColor", "int", "(0)");
        builder.Column(x => x.LeftBorder, "LeftBorder", "int", "(0)");
        builder.Column(x => x.RightBorder, "RightBorder", "int", "(0)");
        builder.Column(x => x.TopBorder, "TopBorder", "int", "(0)");
        builder.Column(x => x.BottomBorder, "ButtonBorder", "int", "(0)");
        builder.Column(x => x.AsBarcode, "AsBarcode", "int", "(0)");

        builder.HasIndex(x => x.DesignId, "df000_ndx_104");
        builder.HasIndex(x => x.Number, "df000_ndx_105");
        builder.HasIndex(x => x.Type, "df000_ndx_106");
        builder.Children(x => x.Attributes, x => x.FieldId);
    }
}

public class LabelFieldAttributeConfiguration : IEntityTypeConfiguration<LabelFieldAttribute>
{
    public void Configure(EntityTypeBuilder<LabelFieldAttribute> builder)
    {
        builder.ToTable("fa000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FieldId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Text, "Text", "nvarchar(250)", "''");

        builder.HasIndex(x => x.FieldId, "fa000_ndx_107");
        builder.HasIndex(x => x.Type, "fa000_ndx_108");
    }
}

public class PrintStyleConfiguration : IEntityTypeConfiguration<PrintStyle>
{
    public void Configure(EntityTypeBuilder<PrintStyle> builder)
    {
        builder.ToTable("prs000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.LineHeight, "CYLine", "int", "(0)");
        builder.Column(x => x.HeaderHeight, "CYHeader", "int", "(0)");
        builder.Column(x => x.BodyTop, "CYStart", "int", "(0)");
        builder.Column(x => x.BodyBottom, "CYEnd", "int", "(0)");
        builder.Column(x => x.FooterHeight, "CYFooter", "int", "(0)");
        builder.Column(x => x.BodyHeaderHeight, "CYBodyHeader", "int", "(0)");
        builder.Column(x => x.BodyFooterHeight, "CYBodyFooter", "int", "(0)");
        builder.Column(x => x.CurrentY, "CY", "int", "(0)");
        builder.Column(x => x.IsPrinter, "IsPrinter", "int", "(0)");
        builder.Column(x => x.PageNumber, "PageNumber", "int", "(0)");
        builder.Column(x => x.StartPage, "StartPage", "int", "(0)");
        builder.Column(x => x.EndPage, "EndPage", "int", "(0)");
        builder.Column(x => x.BodyFieldCount, "BodyFldCnt", "int", "(0)");
        builder.Column(x => x.LineCount, "LineCnt", "int", "(0)");
        builder.Column(x => x.LineSpace, "LineSpace", "int", "(0)");
        builder.Column(x => x.CurrentLine, "CurrentLine", "int", "(0)");
        builder.Column(x => x.Extra, "Extra", "int", "(0)");
        builder.Column(x => x.PageWidth, "CXPage", "int", "(0)");
        builder.Column(x => x.PageHeight, "CYPage", "int", "(0)");
        builder.Column(x => x.LeftMargin, "LeftMargin", "float", "(0)");
        builder.Column(x => x.TopMargin, "TopMargin", "float", "(0)");
        builder.Column(x => x.BottomMargin, "BottomMargin", "float", "(0)");
        builder.Column(x => x.RightMargin, "RightMargin", "float", "(0)");
        builder.Column(x => x.VerticalSpacing, "CYSpacing", "int", "(0)");
        builder.Column(x => x.HeaderSpacing, "HdrSpacing", "int", "(0)");
        builder.Column(x => x.FirstLineWidth, "WLine1", "int", "(0)");
        builder.Column(x => x.SecondLineWidth, "WLine2", "int", "(0)");
        builder.Column(x => x.PrinterName, "DevDeviceName", "nvarchar(250)", "''");
        builder.Column(x => x.PrinterFields, "DevFields", "int", "(0)");
        builder.Column(x => x.Orientation, "DevOrientation", "int", "(0)");
        builder.Column(x => x.PaperSize, "DevPaperSize", "int", "(0)");
        builder.Column(x => x.PaperLength, "DevPaperLength", "int", "(0)");
        builder.Column(x => x.PaperWidth, "DevPaperWidth", "int", "(0)");
        builder.Column(x => x.Scale, "DevScale", "int", "(0)");
        builder.Column(x => x.PaperSource, "DevDefaultSource", "int", "(0)");
        builder.Column(x => x.PrintQuality, "DevPrintQuality", "int", "(0)");
        builder.Column(x => x.ColorMode, "DevColor", "int", "(0)");
        builder.Column(x => x.VerticalResolution, "DevYResolution", "int", "(0)");
        builder.Column(x => x.TrueTypeOption, "DevTTOption", "int", "(0)");
        builder.Column(x => x.Copies, "DevCopies", "int", "(0)");

        builder.HasIndex(x => x.Name, "prs000_ndx_147");
        builder.HasIndex(x => x.UserId, "prs000_ndx_148");
        builder.Children(x => x.Sections, x => x.StyleId);
    }
}

public class PrintStyleSectionConfiguration : IEntityTypeConfiguration<PrintStyleSection>
{
    public void Configure(EntityTypeBuilder<PrintStyleSection> builder)
    {
        builder.ToTable("prh000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StyleId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Section, "SectionID", "int", "(0)");
        builder.Column(x => x.FontId, "FontGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Color, "Color", "int", "(0)");
        builder.Column(x => x.Alignment, "Just", "int", "(0)");
        builder.Column(x => x.Pattern, "Pat", "int", "(0)");
        builder.Column(x => x.LeftBorder, "LeftBorder", "int", "(0)");
        builder.Column(x => x.TopBorder, "TopBorder", "int", "(0)");
        builder.Column(x => x.RightBorder, "RightBorder", "int", "(0)");
        builder.Column(x => x.BottomBorder, "BottomBorder", "int", "(0)");
        builder.Column(x => x.Flags, "Flags", "int", "(0)");
        builder.Column(x => x.ExtendedFlags, "ExtFlags", "int", "(0)");
        builder.Column(x => x.BackColor, "BackColor", "int", "(0)");
        builder.Column(x => x.ForeColor, "FrontColor", "int", "(0)");
        builder.Column(x => x.ContentType, "ContentType", "int", "(0)");
        builder.Column(x => x.Height, "Height", "int", "(0)");
        builder.Column(x => x.Contents, "HdrContents", "ntext", "''");

        builder.HasIndex(x => x.StyleId, "prh000_ndx_149");
    }
}

public class BillLayoutConfiguration : IEntityTypeConfiguration<BillLayout>
{
    public void Configure(EntityTypeBuilder<BillLayout> builder)
    {
        builder.ToTable("BLMain000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.HorizontalLine, "HorizontalLine", "int", "(0)");
        builder.Column(x => x.VerticalLine, "VerticalLine", "int", "(0)");
        builder.Column(x => x.EndBillDistance, "EndBillDistance", "int", "(0)");
        builder.Column(x => x.PricePrecision, "PricePrec", "int", "(0)");
        builder.Column(x => x.ShowGridLines, "bShowGridLines", "bit", "(0)");
        builder.Column(x => x.DataOnly, "bDataOnly", "bit", "(0)");
        builder.Column(x => x.HideStockMaterials, "bHideStockProducts", "bit", "(0)");
        builder.Column(x => x.HideServices, "bHideServiceProducts", "bit", "(0)");
        builder.Column(x => x.ExcludeStockFromTotal, "bStockProductsDontAffectTotal", "bit", "(0)");
        builder.Column(x => x.ExcludeServicesFromTotal, "bServiceProductsDontAffectTotal", "bit", "(0)");
        builder.Column(x => x.HideStockPrices, "bHideStockProductsPrices", "bit", "(0)");
        builder.Column(x => x.HideServicePrices, "bHideServiceProductsPrices", "bit", "(0)");
        builder.Column(x => x.DiscardTopMarginAfterFirstPage, "bDiscardTopMarginAfterFirstPage", "bit", "(0)");
        builder.Column(x => x.GroupItems, "bGrouping", "bit", "(0)");
        builder.Column(x => x.GroupField, "GroupFldIndex", "int", "(0)");
        builder.Column(x => x.QuantityPrecision, "QuantityPrec", "int", "(0)");
        builder.Column(x => x.ShowDebtAgesForCreditBills, "bShowDebtAgesForCreditBills", "bit", "(0)");
        builder.Column(x => x.SortBy, "SortBy", "int", "(0)");
        builder.Column(x => x.ShowPosPaymentDetails, "bShowPOSBillPaymentsDetails", "bit", "(0)");
        builder.Column(x => x.DetailItemsByStore, "bDETAILINGBILLPENSBYWAREHOUSE", "bit", "(0)");

        builder.HasIndex(x => x.UserId, "BLMain000_ndx_153");
        builder.HasIndex(x => x.Name, "BLMain000_ndx_154");
        builder.Children(x => x.Fields, x => x.LayoutId);
        builder.Children(x => x.Columns, x => x.LayoutId);
    }
}

public class BillLayoutFieldConfiguration : IEntityTypeConfiguration<BillLayoutField>
{
    public void Configure(EntityTypeBuilder<BillLayoutField> builder)
    {
        builder.ToTable("BLHeader000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FieldId, "Id", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Kind, "Kind", "int", "(0)");
        builder.Column(x => x.Caption, "Caption", "nvarchar(250)", "''");
        builder.Column(x => x.LayoutId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Line, "LineNumber", "int", "(0)");
        builder.Column(x => x.Column, "ColumnNumber", "int", "(0)");
        builder.Column(x => x.Width, "Width", "int", "(0)");
        builder.Column(x => x.Alignment, "AlignmentMode", "int", "(0)");
        builder.Column(x => x.ShowInPrinter, "bShowInPrinter", "bit", "(0)");
        builder.Column(x => x.ShowInScreen, "bShowInScreen", "bit", "(0)");
    }
}

public class BillLayoutColumnConfiguration : IEntityTypeConfiguration<BillLayoutColumn>
{
    public void Configure(EntityTypeBuilder<BillLayoutColumn> builder)
    {
        builder.ToTable("BLItemsHeader000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Caption, "Caption", "nvarchar(250)", "''");
        builder.Column(x => x.Position, "X", "int", "(0)");
        builder.Column(x => x.LayoutId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Width, "Width", "int", "(0)");

        builder.HasIndex(x => x.Position, "BLItemsHeader000_ndx_155");
        builder.HasIndex(x => x.Caption, "BLItemsHeader000_ndx_156");
        builder.HasIndex(x => x.LayoutId, "BLItemsHeader000_ndx_157");
        builder.Children(x => x.Fields, x => x.ColumnId);
    }
}

public class BillLayoutColumnFieldConfiguration : IEntityTypeConfiguration<BillLayoutColumnField>
{
    public void Configure(EntityTypeBuilder<BillLayoutColumnField> builder)
    {
        builder.ToTable("BLItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Line, "Y", "int", "(0)");
        builder.Column(x => x.Field, "FldIndex", "int", "(0)");
        builder.Column(x => x.ColumnId, "ParentGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ColumnId, "BLItems000_ndx_158");
        builder.HasIndex(x => x.Line, "BLItems000_ndx_159");
    }
}

public class BillPrintOptionConfiguration : IEntityTypeConfiguration<BillPrintOption>
{
    public void Configure(EntityTypeBuilder<BillPrintOption> builder)
    {
        builder.ToTable("BPOptions000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillTypeId, "BillTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.LayoutId, "BillLayoutGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.UserId, "BPOptions000_ndx_160");
        builder.HasIndex(x => x.BillTypeId, "BPOptions000_ndx_161");
        builder.Children(x => x.Copies, x => x.OptionId);
    }
}

public class BillPrintOptionCopyConfiguration : IEntityTypeConfiguration<BillPrintOptionCopy>
{
    public void Configure(EntityTypeBuilder<BillPrintOptionCopy> builder)
    {
        builder.ToTable("BPOptionsDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OptionId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.LayoutId, "BillLayoutGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.OptionId, "BPOptionsDetails000_ndx_162");
        builder.HasIndex(x => x.LayoutId, "BPOptionsDetails000_ndx_163");
    }
}
