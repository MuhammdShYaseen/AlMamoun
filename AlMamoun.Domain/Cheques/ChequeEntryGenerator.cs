using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Domain.Cheques;

/// <summary>
/// يولّد قيود الورقة المالية: قيد الإصدار (المصدر: prcNote_genEntry)، وقيد كل عملية عليها
/// (المصدر: جدول القيود في دليل المأمون 10، صفحة Commercial paper lifecycle).
/// لا يشمل فروقات أسعار الصرف: كل القيود بعملة الورقة وسعرها.
/// </summary>
public sealed class ChequeEntryGenerator(EntryDistribution distribution)
{
    /// <summary>قيد استلام الورقة أو إصدارها.</summary>
    /// <returns>null إذا كان النمط لا يولّد قيداً، أو كانت ورقة دفع لم تسلّم بعد: يولَّد قيدها مع عملية Deliver.</returns>
    public GeneratedEntry? Issue(Cheque cheque, ChequeType type, int entryNumber) =>
        type.NoEntry || cheque.State == ChequeState.Undelivered ? null : IssueEntry(cheque, type, cheque.Date, entryNumber);

    private GeneratedEntry IssueEntry(Cheque cheque, ChequeType type, DateTime date, int entryNumber)
    {
        var received = cheque.Direction == ChequeDirection.Received;
        // طرف الورقة نفسها: محفظة أوراق القبض أو الدفع
        var portfolio = Line(cheque, Portfolio(cheque, type), received ? cheque.Value : -cheque.Value, date) with
        {
            Notes = cheque.Notes2, CostCenterId = cheque.CostCenter2Id, ContraAccountId = Party(cheque, type)
        };
        var party = Line(cheque, Party(cheque, type), received ? -cheque.Value : cheque.Value, date) with
        {
            CostCenterId = cheque.CostCenter1Id, ContraAccountId = Portfolio(cheque, type)
        };

        EntryLineDraft[] lines = received ? [portfolio, party] : [party, portfolio];
        var final = lines.SelectMany(l =>
        {
            var isPortfolio = l == portfolio;
            return distribution.SplitAccount(l, cheque.Id, isPortfolio ? "Account2GUID" : "AccountGUID")
                .SelectMany(x => distribution.SplitCostCenter(x, cheque.Id, isPortfolio ? "Cost2GUID" : "Cost1GUID", useCardRates: true));
        });
        return Build(cheque, type, final, date, entryNumber, JournalEntrySourceType.Cheque);
    }

    /// <summary>
    /// قيد عملية على الورقة. يُولَّد أولاً، ثم يمرر معرّفه إلى cheque.Execute ليُحفظ في سجل الورقة.
    /// </summary>
    /// <param name="amount">قيمة الدفعة الجزئية. باقي العمليات تكون بكامل قيمة الورقة.</param>
    /// <param name="endorseAccountId">حساب المظهّر له، لعملية التظهير فقط.</param>
    /// <param name="commission">عمولة البنك، تضاف أسطرها إلى القيد نفسه.</param>
    /// <param name="commissionAccountId">إذا لم يحدد يؤخذ حساب العمولات من النمط.</param>
    /// <returns>null إذا كان النمط لا يولّد قيداً لهذه العملية.</returns>
    public GeneratedEntry? ForOperation(
        Cheque cheque, ChequeType type, ChequeEvent operation, DateTime date, int entryNumber,
        decimal? amount = null, Guid endorseAccountId = default, decimal commission = 0, Guid commissionAccountId = default)
    {
        if (!GeneratesEntry(type, operation))
            return null;
        if (operation == ChequeEvent.Deliver)
            return IssueEntry(cheque, type, date, entryNumber);

        var received = cheque.Direction == ChequeDirection.Received;
        var portfolio = Portfolio(cheque, type);
        var party = Party(cheque, type);
        var cash = type.DefaultReceiveOrPayAccountId;
        var collection = type.DefaultCollectionAccountId;
        var endorsement = type.DefaultEndorseAccountId;
        var underDiscount = type.DefaultUnderDiscountAccountId;
        var discount = type.DefaultDiscountAccountId;
        var endorsee = endorseAccountId == Guid.Empty ? cheque.EndorseAccountId : endorseAccountId;

        // (مدين، دائن)
        (Guid Debit, Guid Credit)[] pairs = operation switch
        {
            ChequeEvent.Settle or ChequeEvent.SettlePartially => [received ? (cash, portfolio) : (portfolio, cash)],
            ChequeEvent.ReturnToOrigin => [received ? (party, portfolio) : (portfolio, party)],

            ChequeEvent.SendToCollection => [(collection, portfolio)],
            ChequeEvent.Collect => [(cash, collection)],
            ChequeEvent.ReturnFromCollection => [(portfolio, collection)],
            ChequeEvent.ReturnToOriginFromCollection => [(party, collection)],

            ChequeEvent.Endorse => [(endorsee, endorsement)],
            ChequeEvent.RetrieveFromEndorsement => [(endorsement, endorsee)],
            ChequeEvent.SettleEndorsed => [(endorsement, portfolio)],
            ChequeEvent.ReturnEndorsed => [(party, portfolio), (endorsement, endorsee)],

            ChequeEvent.SendToDiscounting => [(underDiscount, portfolio)],
            ChequeEvent.ReturnFromDiscounting => [(portfolio, underDiscount)],
            ChequeEvent.ApproveDiscounting => [(cash, discount)],
            ChequeEvent.SettleDiscounted => [(discount, underDiscount)],
            ChequeEvent.ReturnDiscounted => [(party, underDiscount), (discount, cash)],

            _ => throw new DomainException("ChequeOperation", Messages.ChequeOperationNotSupported, operation.ToText())
        };

        var value = operation == ChequeEvent.SettlePartially ? amount ?? cheque.Remaining : cheque.Value;
        var lines = new List<EntryLineDraft>();
        foreach (var (debit, credit) in pairs)
            AddPair(debit, credit, value);
        if (commission > 0)
            AddPair(First(commissionAccountId, type.DefaultCommissionAccountId), cash, commission);

        return Build(cheque, type, lines.SelectMany(l => distribution.SplitAccount(l)), date, entryNumber, SourceOf(operation));

        void AddPair(Guid debit, Guid credit, decimal pairValue)
        {
            var notes = $"{operation.ToText()} - {cheque.ChequeNumber}";
            lines.Add(Line(cheque, debit, pairValue, date) with { Notes = notes, ContraAccountId = credit });
            lines.Add(Line(cheque, credit, -pairValue, date) with { Notes = notes, ContraAccountId = debit });
        }
    }

    private static bool GeneratesEntry(ChequeType type, ChequeEvent operation) => !type.NoEntry && operation switch
    {
        ChequeEvent.Settle or ChequeEvent.SettlePartially => type.CanGenerateReceiveOrPayEntry,
        ChequeEvent.SendToCollection or ChequeEvent.Collect or ChequeEvent.ReturnFromCollection
            or ChequeEvent.ReturnToOriginFromCollection => type.CanGenerateCollectionEntry,
        ChequeEvent.Endorse or ChequeEvent.RetrieveFromEndorsement or ChequeEvent.SettleEndorsed
            or ChequeEvent.ReturnEndorsed => type.CanGenerateEndorsementEntry,
        ChequeEvent.SendToDiscounting or ChequeEvent.ReturnFromDiscounting
            or ChequeEvent.ApproveDiscounting or ChequeEvent.SettleDiscounted
            or ChequeEvent.ReturnDiscounted => type.CanGenerateDiscountEntry,
        ChequeEvent.ReturnToOrigin => type.CanGenerateReturnEntry,
        _ => true
    };

    /// <summary>أنواع المصدر المؤكدة من كود القاعدة، والبقية بأرقام خاصة بالمأمون.</summary>
    private static JournalEntrySourceType SourceOf(ChequeEvent operation) => operation switch
    {
        ChequeEvent.Settle => JournalEntrySourceType.ChequeSettlement,
        ChequeEvent.SettlePartially => JournalEntrySourceType.ChequePartialSettlement,
        ChequeEvent.Endorse => JournalEntrySourceType.ChequeEndorsement,
        ChequeEvent.SendToCollection => JournalEntrySourceType.ChequeUnderCollection,
        ChequeEvent.Collect => JournalEntrySourceType.ChequeCollected,
        ChequeEvent.SendToDiscounting => JournalEntrySourceType.ChequeUnderDiscounting,
        ChequeEvent.ApproveDiscounting => JournalEntrySourceType.ChequeDiscounted,
        ChequeEvent.ReturnToOrigin => JournalEntrySourceType.ChequeReturnedToOrigin,
        ChequeEvent.ReturnFromCollection => JournalEntrySourceType.ChequeReturnedFromCollection,
        ChequeEvent.ReturnToOriginFromCollection => JournalEntrySourceType.ChequeReturnedToOriginFromCollection,
        ChequeEvent.RetrieveFromEndorsement => JournalEntrySourceType.ChequeRetrievedFromEndorsement,
        ChequeEvent.SettleEndorsed => JournalEntrySourceType.ChequeEndorsedSettled,
        ChequeEvent.ReturnEndorsed => JournalEntrySourceType.ChequeEndorsedReturned,
        ChequeEvent.ReturnFromDiscounting => JournalEntrySourceType.ChequeReturnedFromDiscounting,
        ChequeEvent.SettleDiscounted => JournalEntrySourceType.ChequeDiscountedSettled,
        ChequeEvent.ReturnDiscounted => JournalEntrySourceType.ChequeDiscountedReturned,
        _ => throw new DomainException("ChequeOperation", Messages.ChequeOperationNotSupported, operation.ToText())
    };

    private static Guid Portfolio(Cheque cheque, ChequeType type) => First(cheque.Account2Id,
        cheque.Direction == ChequeDirection.Received ? type.DefaultReceiveAccountId : type.DefaultPayAccountId);

    /// <summary>صاحب الورقة: الزبون أو المورد.</summary>
    private static Guid Party(Cheque cheque, ChequeType type) => First(cheque.AccountId,
        cheque.Direction == ChequeDirection.Received ? type.DefaultPayAccountId : type.DefaultReceiveAccountId);

    private static Guid First(Guid first, Guid second) => first == Guid.Empty ? second : first;

    private static EntryLineDraft Line(Cheque cheque, Guid accountId, decimal amount, DateTime date) => new(accountId, amount)
    {
        Date = date, Notes = cheque.Notes, Class = cheque.ChequeNumber,
        CurrencyId = cheque.CurrencyId, CurrencyRate = cheque.CurrencyRate
    };

    private GeneratedEntry Build(Cheque cheque, ChequeType type, IEnumerable<EntryLineDraft> lines, DateTime date,
        int entryNumber, JournalEntrySourceType sourceType)
    {
        var entry = new JournalEntry(date);
        entry.Update(type: 1, number: entryNumber, notes: cheque.Notes, currencyRate: cheque.CurrencyRate,
            security: cheque.Security, branchId: cheque.BranchId, currencyId: cheque.CurrencyId, journalEntryTypeId: type.Id);
        foreach (var line in lines)
        {
            if (distribution.FindAccount(line.AccountId) is null)
                throw new DomainException("AccountMissing", Messages.ChequeEntryAccountMissing, type.Name, sourceType.ToText());
            entry.AddLine(line.ToLine());
        }

        var source = new JournalEntrySource(entry.Id, cheque.Id, sourceType);
        source.Update(cheque.Number);
        return new GeneratedEntry(entry, source, []);
    }
}
