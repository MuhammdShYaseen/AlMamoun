namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>
/// البرنامج الأصلي لا يقرأ خيار الفروع عند كل استعلام، بل يعيد كتابة الـ views عند تفعيله أو عند إضافة الفرع الثاني.
/// فإذا تغيّر ذلك هنا نشغّل إجراءه نفسه قبل النسخ، حتى يفتح النسخة والفروع تعمل فيها.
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
        END
        """;
}
