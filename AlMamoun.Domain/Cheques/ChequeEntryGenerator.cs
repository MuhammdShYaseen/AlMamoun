using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Domain.Cheques;

/// <summary>
/// يولّد قيود الورقة المالية: قيد الإصدار (المصدر: prcNote_genEntry)، وقيد كل عملية عليها
/// (المصدر: جدول القيود في دليل المأمون 10، صفحة Commercial paper lifecycle).
/// القيود بعملة الورقة وسعرها. وإذا قُبض النقد بسعر آخر سُجّل الفرق على حساب فروقات أسعار الصرف.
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
    /// <param name="accounts">حسابات العملية، أو null لحسابات النمط.</param>
    /// <param name="cashRate">سعر العملة يوم القبض، أو null لسعر الورقة. انظر AcceptsCashRate.</param>
    /// <param name="baseCurrencyId">العملة الأساسية، لسطر فرق السعر.</param>
    /// <returns>null إذا كان النمط لا يولّد قيداً لهذه العملية.</returns>
    public GeneratedEntry? ForOperation(
        Cheque cheque, ChequeType type, ChequeEvent operation, DateTime date, int entryNumber,
        decimal? amount = null, Guid endorseAccountId = default, decimal commission = 0, Guid commissionAccountId = default,
        ChequeAccounts? accounts = null, decimal? cashRate = null, Guid baseCurrencyId = default)
    {
        if (!GeneratesEntry(type, operation))
            return null;
        if (operation == ChequeEvent.Deliver)
            return IssueEntry(cheque, type, date, entryNumber);

        var used = accounts ?? ChequeAccounts.Of(type);
        var pairs = PairsOf(cheque, type, operation, endorseAccountId, used);
        var value = operation == ChequeEvent.SettlePartially ? amount ?? cheque.Remaining : cheque.Value;
        var rate = cashRate ?? cheque.CurrencyRate;
        var difference = ExchangeDifference(cheque, operation, value, cashRate);
        var lines = new List<EntryLineDraft>();
        foreach (var (debit, credit) in pairs)
            AddPair(debit, credit, value, cheque.CurrencyRate);
        if (difference != 0)
            AddDifference();
        if (commission > 0)
            AddPair(First(commissionAccountId, type.DefaultCommissionAccountId), used.Cash, commission, rate);

        return Build(cheque, type, lines.SelectMany(l => distribution.SplitAccount(l)), date, entryNumber, SourceOf(operation));

        void AddPair(Guid debit, Guid credit, decimal pairValue, decimal pairRate)
        {
            lines.Add(Line(cheque, debit, pairValue, date) with { Notes = Note(), ContraAccountId = credit, CurrencyRate = pairRate });
            lines.Add(Line(cheque, credit, -pairValue, date) with { Notes = Note(), ContraAccountId = debit, CurrencyRate = pairRate });
        }

        // سطر النقد يصير بسعر يوم القبض، والفرق يقابله على حساب الفروقات بالعملة الأساسية
        void AddDifference()
        {
            var index = lines.FindIndex(l => l.AccountId == used.Cash);
            var cash = lines[index];
            var gap = cash.Amount * (rate / cheque.CurrencyRate - 1);
            lines[index] = cash with { Amount = cash.Amount + gap, CurrencyRate = rate };
            lines.Add(Line(cheque, type.ExchangeRatesAccountId, -gap, date) with
            {
                Notes = Note(), ContraAccountId = used.Cash, CurrencyId = baseCurrencyId == Guid.Empty ? cheque.CurrencyId : baseCurrencyId, CurrencyRate = 1
            });
        }

        string Note() => $"{operation.ToText()} - {cheque.ChequeNumber}";
    }

    /// <summary>العمليات التي يدخل فيها نقد، فيمكن أن يختلف سعر العملة فيها عن سعر الورقة.</summary>
    public static bool AcceptsCashRate(ChequeEvent operation) =>
        operation is ChequeEvent.Settle or ChequeEvent.SettlePartially or ChequeEvent.Collect or ChequeEvent.ApproveDiscounting;

    /// <summary>فرق سعر الصرف بالعملة الأساسية: موجب للربح، وسالب للخسارة.</summary>
    /// <param name="value">قيمة العملية بالعملة الأساسية وبسعر الورقة.</param>
    public static decimal ExchangeDifference(Cheque cheque, ChequeEvent operation, decimal value, decimal? cashRate) =>
        cashRate is not { } rate || !AcceptsCashRate(operation) || cheque.CurrencyRate == 0
            ? 0
            : value * (rate / cheque.CurrencyRate - 1) * (cheque.Direction == ChequeDirection.Received ? 1 : -1);

    /// <summary>نوع القيد في جدول المصادر.</summary>
    public static JournalEntrySourceType EntryTypeOf(ChequeEvent operation) =>
        operation is ChequeEvent.Issue or ChequeEvent.Deliver ? JournalEntrySourceType.Cheque : SourceOf(operation);

    /// <summary>حسابات العملية ومركزا كلفتها، لتُسجّل في سجل الورقة ولو لم يولّد لها قيد.</summary>
    public static ChequeMovement MovementOf(Cheque cheque, ChequeType type, ChequeEvent operation, Guid endorseAccountId = default, ChequeAccounts? accounts = null)
    {
        if (operation is ChequeEvent.Issue or ChequeEvent.Deliver)
            return cheque.Direction == ChequeDirection.Received
                ? new(Portfolio(cheque, type), Party(cheque, type), cheque.CostCenter2Id, cheque.CostCenter1Id)
                : new(Party(cheque, type), Portfolio(cheque, type), cheque.CostCenter1Id, cheque.CostCenter2Id);
        var (debit, credit) = PairsOf(cheque, type, operation, endorseAccountId, accounts ?? ChequeAccounts.Of(type))[0];
        return new(debit, credit);
    }

    /// <summary>أزواج (مدين، دائن). الأول هو الذي يُسجّل في سجل الورقة.</summary>
    private static (Guid Debit, Guid Credit)[] PairsOf(Cheque cheque, ChequeType type, ChequeEvent operation, Guid endorseAccountId, ChequeAccounts accounts)
    {
        var received = cheque.Direction == ChequeDirection.Received;
        var portfolio = Portfolio(cheque, type);
        var party = Party(cheque, type);
        var (cash, collection, endorsement, underDiscount, discount) = accounts;
        var endorsee = First(endorseAccountId, cheque.EndorseAccountId);

        return operation switch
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
    }

    /// <summary>حسابات عملية سابقة كما سُجّلت معها. السجل القديم قد يخلو منها، فتبقى حسابات النمط.</summary>
    public static ChequeAccounts AccountsOf(ChequeHistoryEntry operation, ChequeAccounts accounts, ChequeDirection direction)
    {
        var (debit, credit) = (operation.DebitAccount, operation.CreditAccount);
        return accounts.Override(operation.EventNumber switch
        {
            ChequeEvent.Settle or ChequeEvent.SettlePartially => new(Cash: direction == ChequeDirection.Received ? debit : credit),
            ChequeEvent.SendToCollection => new(Collection: debit),
            ChequeEvent.Collect => new(Cash: debit, Collection: credit),
            ChequeEvent.Endorse => new(Endorsement: credit),
            ChequeEvent.SendToDiscounting => new(UnderDiscount: debit),
            ChequeEvent.ApproveDiscounting => new(Cash: debit, Discount: credit),
            _ => new()
        });
    }

    /// <summary>حساب أوراق القبض أو الدفع الذي فيه الورقة.</summary>
    public static Guid PortfolioOf(Cheque cheque, ChequeType type) => Portfolio(cheque, type);

    /// <summary>هل يولّد النمط قيداً لهذه العملية؟</summary>
    public static bool GeneratesEntry(ChequeType type, ChequeEvent operation) => !type.NoEntry && operation switch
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
