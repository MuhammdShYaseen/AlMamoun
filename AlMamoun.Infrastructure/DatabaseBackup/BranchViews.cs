namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>
/// البرنامج الأصلي لا يقرأ خياري الفروع وحجب البطاقات عند كل استعلام، بل يعيد كتابة الـ views عند تفعيلهما أو عند إضافة الفرع الثاني.
/// فإذا تغيّر ذلك هنا نشغّل إجراءه نفسه قبل النسخ، حتى يفتح النسخة والفروع والحجب يعملان فيها.
/// </summary>
internal static class BranchViews
{
    /// <summary>لا يفعل شيئاً إذا كانت الـ views صحيحة، أو كانت القاعدة دون برمجة البرنامج الأصلي.</summary>
    public const string Synchronize = """
        IF OBJECT_ID(N'dbo.prcBranch_Optimize') IS NOT NULL
        BEGIN
            DECLARE @isFiltered bit, @isWanted bit;
            SET @isFiltered = CASE WHEN OBJECT_DEFINITION(OBJECT_ID(N'dbo.vbac')) LIKE N'%getBranchMask%' THEN 1 ELSE 0 END;
            SET @isWanted = CASE WHEN dbo.fnOption_Get('EnableBranches', N'0') = N'1' AND (SELECT COUNT(*) FROM dbo.br000) > 1 THEN 1 ELSE 0 END;
            IF @isFiltered <> @isWanted
            BEGIN
                EXEC dbo.prcBranch_Optimize;
                EXEC dbo.prcBranch_Optimize_LeftTables;
            END
        END;
        IF OBJECT_ID(N'dbo.prcItemSecurityExtended_Optimize') IS NOT NULL
        BEGIN
            DECLARE @isGuarded bit, @isGuardWanted bit;
            SET @isGuarded = CASE WHEN OBJECT_DEFINITION(OBJECT_ID(N'dbo.vtac')) LIKE N'%vtisx%' THEN 1 ELSE 0 END;
            SET @isGuardWanted = CASE WHEN dbo.fnOption_Get('EnableItemSecurity', N'0') = N'1' THEN 1 ELSE 0 END;
            IF @isGuarded <> @isGuardWanted
                EXEC dbo.prcItemSecurityExtended_Optimize;
        END
        """;
}
