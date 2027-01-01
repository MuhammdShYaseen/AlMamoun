namespace AlMamoun.Domain.Cheques;

/// <summary>ورقة مالية (شيك). الجدول: ch000</summary>
public class Cheque : AggregateRoot, IBranchDocument
{
    /// <summary>طول البيان كما في قاعدة البيانات.</summary>
    public const int NotesLength = 250;

    public int Number { get; private set; }
    public ChequeDirection Direction { get; private set; } = ChequeDirection.Received;  // Dir
    public DateTime Date { get; private set; } = NoDate;
    public DateTime DueDate { get; private set; } = NoDate;
    public DateTime CollectionDate { get; private set; } = NoDate;  // ColDate
    public string ChequeNumber { get; private set; } = string.Empty;  // Num
    public string Notes { get; private set; } = string.Empty;
    public decimal Value { get; private set; }  // Val
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public ChequeState State { get; private set; }
    public int Security { get; private set; }
    public decimal PreviousNumber { get; private set; }  // PrevNum
    public string InternalNumber { get; private set; } = string.Empty;  // IntNumber
    public string InternalFile { get; private set; } = string.Empty;  // FileInt
    public string ExternalFile { get; private set; } = string.Empty;  // FileExt
    public DateTime FileDate { get; private set; } = NoDate;
    public string IssuerName { get; private set; } = string.Empty;  // OrgName
    public Guid ChequeTypeId { get; private set; }  // TypeGUID
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid CostCenter1Id { get; private set; }  // Cost1GUID
    public Guid CostCenter2Id { get; private set; }  // Cost2GUID
    public Guid Account2Id { get; private set; }  // Account2GUID
    public Guid BranchId { get; private set; }  // BranchGUID
    public string Notes2 { get; private set; } = string.Empty;
    public decimal CollectedValue { get; private set; }  // CollectedVal
    public bool IsTransferred { get; private set; }  // TransferCheck
    public bool IsPrinted { get; private set; }
    public decimal TransferState { get; private set; }
    public Guid BankId { get; private set; }  // BankGUID
    public Guid EndorseAccountId { get; private set; }  // EndorseAccGUID

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, DateTime? dueDate = null, DateTime? collectionDate = null,
        string? chequeNumber = null, string? notes = null, int? security = null, decimal? previousNumber = null,
        string? internalNumber = null, string? internalFile = null, string? externalFile = null,
        DateTime? fileDate = null, string? issuerName = null, Guid? parentId = null, Guid? accountId = null,
        Guid? currencyId = null, Guid? costCenter1Id = null, Guid? costCenter2Id = null, Guid? account2Id = null,
        Guid? branchId = null, string? notes2 = null, bool? isTransferred = null, bool? isPrinted = null,
        decimal? transferState = null, Guid? bankId = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        DueDate = dueDate ?? DueDate;
        CollectionDate = collectionDate ?? CollectionDate;
        ChequeNumber = Limit(chequeNumber, ChequeNumber, 250);
        Notes = Limit(notes, Notes, NotesLength);
        Security = security ?? Security;
        PreviousNumber = previousNumber ?? PreviousNumber;
        InternalNumber = Limit(internalNumber, InternalNumber, 100);
        InternalFile = Limit(internalFile, InternalFile, 100);
        ExternalFile = Limit(externalFile, ExternalFile, 100);
        FileDate = fileDate ?? FileDate;
        IssuerName = Limit(issuerName, IssuerName, 250);
        ParentId = parentId ?? ParentId;
        AccountId = accountId ?? AccountId;
        CurrencyId = currencyId ?? CurrencyId;
        CostCenter1Id = costCenter1Id ?? CostCenter1Id;
        CostCenter2Id = costCenter2Id ?? CostCenter2Id;
        Account2Id = account2Id ?? Account2Id;
        BranchId = branchId ?? BranchId;
        Notes2 = Limit(notes2, Notes2, NotesLength);
        IsTransferred = isTransferred ?? IsTransferred;
        IsPrinted = isPrinted ?? IsPrinted;
        TransferState = transferState ?? TransferState;
        BankId = bankId ?? BankId;
    }

    public void MarkPrinted() => IsPrinted = true;

    private readonly List<ChequeCollection> _collections = [];
    private readonly List<ChequeHistoryEntry> _history = [];

    private Cheque() { }

    /// <summary>
    /// ورقة جديدة. النمط الذي أوراقه منتهية عند إدخالها يبدأ بحالة "مقبوضة أو مدفوعة" (المصدر: prcPOSGenerateChecks)،
    /// وورقة الدفع التي يولَّد قيدها عند التسليم تبدأ بحالة "لم تسلّم".
    /// </summary>
    public Cheque(ChequeType type, ChequeDirection direction, decimal value, DateTime date, decimal currencyRate = 1)
    {
        Ensure(direction == ChequeDirection.Paid ? type.IsPayable : type.IsReceivable,
            "ChequeDirection", Messages.ChequeTypeDirectionNotAllowed, type.Name);
        ChequeTypeId = type.Id;
        Direction = direction;
        Date = date;
        SetValue(value, currencyRate);
        if (type.CanFinish)
            State = ChequeState.Settled;
        else if (direction == ChequeDirection.Paid && type.GenerateEntryOnDelivery)
            State = ChequeState.Undelivered;
        Record(ChequeEvent.Issue, date, Guid.Empty, value);
    }

    /// <summary>الدفعات الجزئية.</summary>
    public IReadOnlyList<ChequeCollection> Collections => _collections;

    /// <summary>سجل العمليات بالترتيب.</summary>
    public IReadOnlyList<ChequeHistoryEntry> History => _history;

    /// <summary>ما لم يُقبض أو يُدفع بعد. صفر إذا انتهت الورقة أو أُعيدت. المصدر: تقرير حركة الأوراق المالية.</summary>
    public decimal Remaining => State is ChequeState.Pending or ChequeState.PartiallySettled or ChequeState.Undelivered
        or ChequeState.Endorsed or ChequeState.UnderCollection or ChequeState.UnderDiscounting or ChequeState.Discounted
        ? Value - CollectedValue : 0;

    /// <summary>ما قُبض أو دُفع: كامل القيمة إذا انتهت الورقة. المصدر: repChequeOperations.</summary>
    public decimal Realized => State is ChequeState.Settled or ChequeState.Collected or ChequeState.SettledByEndorsement or ChequeState.SettledByDiscounting
        ? Value : CollectedValue;

    /// <summary>ما أُعيد إلى صاحب الورقة.</summary>
    public decimal ReturnedValue => State is ChequeState.Returned or ChequeState.ReturnedFromCollection or ChequeState.ReturnedFromEndorsement
        or ChequeState.ReturnedFromDiscounting ? Value - CollectedValue : 0;

    /// <summary>حالات الورقة التي لم تنته، في تقارير الزبائن. المصدر: repCPS و repSummaryDueCusts.</summary>
    /// <param name="endorsedAreReceived">المظهّرة تُعد مقبوضة، ولو لم يقبضها من ظُهّرت إليه بعد.</param>
    /// <param name="discountedAreReceived">المخصومة تُعد مقبوضة.</param>
    public static List<ChequeState> PendingStates(bool endorsedAreReceived, bool discountedAreReceived, bool withUndelivered)
    {
        List<ChequeState> states = [ChequeState.Pending, ChequeState.PartiallySettled, ChequeState.UnderCollection, ChequeState.UnderDiscounting];
        if (!endorsedAreReceived)
            states.Add(ChequeState.Endorsed);
        if (!discountedAreReceived)
            states.Add(ChequeState.Discounted);
        if (withUndelivered)
            states.Add(ChequeState.Undelivered);
        return states;
    }

    /// <summary>الدفعات التي غطت كامل القيمة تُبقي الحالة PartiallySettled. المصدر: fnGetChequesByState.</summary>
    public bool IsClosed => State is ChequeState.Settled or ChequeState.Collected
        or ChequeState.SettledByEndorsement or ChequeState.SettledByDiscounting
        || (State == ChequeState.PartiallySettled && Remaining <= Tolerance.Price);

    /// <summary>هل جرت على الورقة عملية بعد إصدارها؟ المصدر: fnCheque_HasEvents.</summary>
    public bool HasOperations => _history.Any(h => h.EventNumber is not (ChequeEvent.Issue or ChequeEvent.Edit));

    /// <summary>
    /// ينقل ورقة لم تنته إلى ملف سنة جديدة: المقبوضة جزئياً تصير ورقة جديدة بما بقي منها. قيدها وقيود عملياتها السابقة في الملف القديم،
    /// وأثرها هنا في القيد الافتتاحي. المصدر: CopyPartproCh و prcReTrance.
    /// </summary>
    public void CarryOver()
    {
        TransferState = State == ChequeState.PartiallySettled ? 0 : (int)State;
        IsTransferred = true;
        if (State != ChequeState.PartiallySettled)
            return;
        Value -= CollectedValue;
        CollectedValue = 0;
        State = ChequeState.Pending;
        _collections.Clear();
        _history.RemoveAll(h => h.EventNumber == ChequeEvent.SettlePartially);
    }

    /// <summary>ما جرى في الملف السابق لا يُلغى هنا ولا يُعاد توليد قيده، لأن أثره في القيد الافتتاحي.</summary>
    public void EnsureNotCarriedOver() =>
        Ensure(!IsTransferred, "ChequeCarriedOver", Messages.ChequeCarriedOver, Number);

    /// <summary>القيمة وسعر العملة يثبتان بعد أول عملية.</summary>
    public void ChangeValue(decimal value, decimal currencyRate)
    {
        EnsureNoOperations(Messages.ChequeValueLocked);
        SetValue(value, currencyRate);
    }

    /// <summary>ما يدخل في قيد الورقة يثبت بعد أول عملية عليها.</summary>
    public void EnsureNoOperations(string message)
    {
        EnsureNotCarriedOver();
        Ensure(!HasOperations, "ChequeLocked", message);
    }

    /// <summary>يسجّل التعديل، ويجعل حدث الإصدار تابعاً للورقة ما دامت بلا عمليات.</summary>
    public void RecordEdit(DateTime date)
    {
        if (!HasOperations)
            foreach (var issue in _history.Where(h => h.EventNumber == ChequeEvent.Issue))
                issue.Follow(this);
        Record(ChequeEvent.Edit, date, Guid.Empty, Value);
    }

    // ── سجل العمليات وقيودها ─────────────────────────────────────────────────

    /// <summary>يكمل آخر عملية بحساباتها وقيدها.</summary>
    public void SetMovement(ChequeMovement movement) => _history.MaxBy(h => h.Number)!.SetMovement(movement);

    /// <summary>الحدث الذي يُطلب توليد قيده أو حذفه وحده. قيد الإصدار ليس منها.</summary>
    public ChequeHistoryEntry FindOperation(int number) =>
        _history.Find(h => h.Number == number && h.EventNumber is not (ChequeEvent.Issue or ChequeEvent.Edit))
            ?? throw new DomainException("NotFound", Messages.ChequeEventNotFound, number);

    /// <summary>يربط الحدث بقيد وُلّد بعده، أو يفك الربط إذا كان المعرّف فارغاً.</summary>
    public void LinkEntry(ChequeHistoryEntry operation, Guid entryId, int entryNumber, JournalEntrySourceType? entryType, decimal exchangeDifference)
    {
        operation.SetEntry(entryId, entryNumber, entryType, exchangeDifference);
        _collections.Find(c => c.Id == operation.ChequeCollectionId)?.SetEntry(entryId);
    }

    /// <summary>أرقام القيود في السجل بعد إعادة ترقيمها.</summary>
    /// <param name="numbers">الرقم الجديد لكل قيد تغيّر رقمه.</param>
    public void ChangeEntryNumbers(IReadOnlyDictionary<Guid, int> numbers)
    {
        foreach (var entry in _history)
            if (numbers.TryGetValue(entry.EntryId, out var number))
                entry.ChangeEntryNumber(number);
    }

    /// <summary>قيد الإصدار في السجل. المصدر: prcNote_genEntry، الذي يكتب الرقم على كل الأحداث.</summary>
    public void SetIssueMovement(ChequeMovement movement) => _history.Find(h => h.EventNumber == ChequeEvent.Issue)?.SetMovement(movement);

    /// <summary>
    /// الحسابات التي وضعت فيها العمليات السابقة قيمة الورقة، فتُقفل العملية اللاحقة الحساب نفسه ولو تغيّر النمط بعدها. المصدر: prcCheque_ReadEntryAccounts.
    /// </summary>
    /// <param name="before">رقم العملية المطلوبة، أو null للعملية التي ستُنفَّذ الآن.</param>
    public ChequeAccounts UsedAccounts(ChequeEvent operation, int? before = null)
    {
        var collection = Last(ChequeEvent.SendToCollection)?.DebitAccount ?? Guid.Empty;
        var endorsement = Last(ChequeEvent.Endorse)?.CreditAccount ?? Guid.Empty;
        var underDiscount = Last(ChequeEvent.SendToDiscounting)?.DebitAccount ?? Guid.Empty;
        var approval = Last(ChequeEvent.ApproveDiscounting);
        return operation switch
        {
            ChequeEvent.Collect or ChequeEvent.ReturnFromCollection or ChequeEvent.ReturnToOriginFromCollection => new(Collection: collection),
            ChequeEvent.RetrieveFromEndorsement or ChequeEvent.SettleEndorsed or ChequeEvent.ReturnEndorsed => new(Endorsement: endorsement),
            ChequeEvent.ReturnFromDiscounting or ChequeEvent.ApproveDiscounting => new(UnderDiscount: underDiscount),
            ChequeEvent.SettleDiscounted => new(UnderDiscount: underDiscount, Discount: approval?.CreditAccount ?? Guid.Empty),
            ChequeEvent.ReturnDiscounted => new(approval?.DebitAccount ?? Guid.Empty, UnderDiscount: underDiscount, Discount: approval?.CreditAccount ?? Guid.Empty),
            _ => new()
        };

        ChequeHistoryEntry? Last(ChequeEvent wanted) => _history.Where(h => h.EventNumber == wanted && (before is null || h.Number < before)).MaxBy(h => h.Number);
    }

    /// <summary>المظهّر له في آخر تظهير حتى هذه العملية.</summary>
    public Guid EndorseeAt(int number) =>
        _history.Where(h => h.EventNumber == ChequeEvent.Endorse && h.Number <= number).MaxBy(h => h.Number)?.DebitAccount is { } id && id != Guid.Empty
            ? id : EndorseAccountId;

    /// <summary>ينقل الورقة وسجل عملياتها إلى حساب آخر، فتُقفل العمليات اللاحقة الحساب الجديد. المصدر: repTransAcc.</summary>
    public void ReplaceAccount(Guid from, Guid to)
    {
        Guid New(Guid id) => id == from ? to : id;
        (AccountId, Account2Id, EndorseAccountId) = (New(AccountId), New(Account2Id), New(EndorseAccountId));
        foreach (var entry in _history)
            entry.ReplaceAccount(from, to);
    }

    /// <summary>ما يلزم النمط بإدخاله في كل ورقة.</summary>
    public void EnsureComplete(ChequeType type)
    {
        Ensure(!type.ForceDestinationBank || BankId != Guid.Empty, "ChequeBank", Messages.ChequeBankRequired, type.Name);
        Ensure(!type.ForceCostCenter || CostCenter1Id != Guid.Empty || CostCenter2Id != Guid.Empty,
            "ChequeCostCenter", Messages.ChequeCostCenterRequired, type.Name);
    }

    /// <summary>ورقة الدفع التي يولَّد قيدها عند التسليم: قيدها تابع لعملية التسليم، ولا يولَّد أو يُحذف وحده.</summary>
    public void EnsureIssueEntryEditable()
    {
        EnsureNotCarriedOver();
        Ensure(State != ChequeState.Undelivered && _history.All(h => h.EventNumber != ChequeEvent.Deliver),
            "ChequeEntry", Messages.ChequeEntryFollowsDelivery);
    }

    /// <summary>العمليات المتاحة الآن، لعرضها في القائمة.</summary>
    public IEnumerable<ChequeOperation> AvailableOperations(ChequeType type) =>
        ChequeOperation.All.Where(o => o.From == State && (o.Direction ?? Direction) == Direction && o.AllowedBy(type));

    /// <summary>ينفذ عملية تنقل الورقة إلى حالة جديدة. للتظهير استخدم Endorse، وللدفعات SettlePartially.</summary>
    /// <param name="entryId">القيد الذي ولّدته العملية، إن وجد.</param>
    public void Execute(ChequeEvent operation, ChequeType type, DateTime date, Guid entryId = default)
    {
        Ensure(operation != ChequeEvent.Endorse, "ChequeOperation", Messages.ChequeEndorseAccountRequired);
        Run(operation, type, date, entryId);
    }

    public void Endorse(ChequeType type, Guid endorseAccountId, DateTime date, Guid entryId = default)
    {
        NotEmpty(endorseAccountId);
        Run(ChequeEvent.Endorse, type, date, entryId);
        EndorseAccountId = endorseAccountId;
    }

    /// <summary>قبض أو دفع جزء من القيمة.</summary>
    public void SettlePartially(ChequeType type, ChequeCollection collection)
    {
        Ensure(type.CanReceiveOrPay, "ChequeOperation", Messages.ChequeTypeSettleNotAllowed, type.Name);
        Ensure(State is ChequeState.Pending or ChequeState.PartiallySettled,
            "ChequeState", Messages.ChequePartialNotAllowed, State.ToText());
        Ensure(collection.Value > 0 && collection.Value <= Remaining + Tolerance.Price,
            "ChequeAmount", Messages.ChequePartialAmountInvalid, collection.Value, Remaining);
        EnsureDate(collection.Date);

        collection.AttachTo(Id, _collections.Count == 0 ? 1 : _collections.Max(c => c.Number) + 1);
        _collections.Add(collection);
        CollectedValue += collection.Value;
        State = ChequeState.PartiallySettled;
        Record(ChequeEvent.SettlePartially, collection.Date, collection.EntryId, collection.Value, collection.Id);
    }

    /// <summary>يلغي دفعة جزئية. إذا لم تبق دفعات تعود الورقة إلى "لم تقبض".</summary>
    /// <returns>قيد الدفعة الملغاة، ليُحذف معها.</returns>
    public Guid CancelPartial(Guid collectionId)
    {
        var collection = _collections.Find(c => c.Id == collectionId)
            ?? throw new DomainException("NotFound", Messages.ChequePartialNotFound);
        _collections.Remove(collection);
        _history.RemoveAll(h => h.ChequeCollectionId == collectionId);
        CollectedValue = _collections.Sum(c => c.Value);
        if (_collections.Count == 0)
            State = ChequeState.Pending;
        return collection.EntryId;
    }

    /// <summary>يلغي آخر عملية ويعيد الورقة إلى الحالة السابقة.</summary>
    /// <returns>قيد العملية الملغاة، ليُحذف معها.</returns>
    public Guid CancelLastOperation()
    {
        // الورقة ما زالت كما وصلت من الملف السابق
        Ensure(!IsTransferred || (int)State != TransferState, "ChequeCarriedOver", Messages.ChequeCarriedOver, Number);
        var last = _history.Where(h => h.EventNumber != ChequeEvent.Edit).MaxBy(h => h.Number);
        var operation = ChequeOperation.All.FirstOrDefault(o => o.CanCancel && o.Event == last?.EventNumber && o.To == State)
            ?? throw new DomainException("ChequeState", Messages.ChequeNothingToCancel, State.ToText());

        _history.Remove(last!);
        State = operation.From;
        if (operation.Event == ChequeEvent.Endorse)
            EndorseAccountId = Guid.Empty;
        return last!.EntryId;
    }

    private void Run(ChequeEvent operation, ChequeType type, DateTime date, Guid entryId)
    {
        var rule = ChequeOperation.All.FirstOrDefault(o => o.Event == operation)
            ?? throw new DomainException("ChequeOperation", Messages.ChequeOperationNotSupported, operation.ToText());
        Ensure(rule.Direction is null || rule.Direction == Direction,
            "ChequeDirection", Messages.ChequeOperationWrongDirection, rule.Title);
        Ensure(rule.AllowedBy(type), "ChequeOperation", Messages.ChequeOperationNotAllowedByType, type.Name, rule.Title);
        Ensure(State == rule.From, "ChequeState", Messages.ChequeOperationWrongState, rule.Title, State.ToText());
        EnsureDate(date);

        State = rule.To;
        if (operation == ChequeEvent.RetrieveFromEndorsement)
            EndorseAccountId = Guid.Empty;
        Record(operation, date, entryId, Value);
    }

    private void Record(ChequeEvent operation, DateTime date, Guid entryId, decimal value, Guid collectionId = default)
    {
        var entry = new ChequeHistoryEntry(operation, State, date, eventValue: value, entryId: entryId,
            currencyId: CurrencyId, currencyRate: CurrencyRate, chequeCollectionId: collectionId);
        entry.AttachTo(Id, _history.Count == 0 ? 1 : _history.Max(h => h.Number) + 1);
        _history.Add(entry);
    }

    private void SetValue(decimal value, decimal currencyRate)
    {
        Ensure(value > 0, "ChequeAmount", Messages.ChequeValueNotPositive);
        Value = value;
        CurrencyRate = currencyRate;
    }

    private void EnsureDate(DateTime date) =>
        Ensure(date.Date >= Date.Date && _history.All(h => h.EventNumber == ChequeEvent.Edit || h.Date.Date <= date.Date),
            "ChequeDate", Messages.ChequeDateTooEarly);
}
