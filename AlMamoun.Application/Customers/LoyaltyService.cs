using AlMamoun.Contracts.DTOs.Customers;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Customers;

/// <summary>برنامج نقاط الزبائن. المصدر: prcSccustomerReport و prcSCChargedCardsReport و smartCardhistory.</summary>
/// <remarks>الأصل يحسب النقاط خارج القاعدة، فتأتي هنا من المستخدم، والرصيد مجموع نقاط المشتريات وحركات النقاط.</remarks>
public sealed class LoyaltyService(
    IRepository<LoyaltyCustomer> members,
    IRepository<LoyaltyPurchase> purchases,
    IRepository<LoyaltyPointTransaction> points,
    IRepository<Customer> customers,
    IRepository<DiscountCard> cards,
    IRepository<DiscountCardType> cardTypes,
    IRepository<DiscountCardStatus> statuses,
    IRepository<Branch> branchCards,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<BillSource> origins,
    BillLoyalty billLoyalty,
    BranchAccess branches,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : ILoyaltyService
{
    // ── الزبائن ──────────────────────────────────────────────────────────────

    // المصدر: prcSccustomerReport و vwSCCustomerinfo
    public async Task<PagedResult<LoyaltyCustomerSummary>> GetListAsync(
        string? search = null, Guid? customerId = null, Guid? offeredBranchId = null, Guid? cardTypeId = null, Guid? statusId = null,
        bool withoutCard = false, int? birthMonth = null, int? birthDay = null, LoyaltyDateField dateField = LoyaltyDateField.Any, DateTime? from = null,
        DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var owned = cards.Query();
        // أول يوم يقبله عمود datetime
        var first = from?.Date ?? new DateTime(1753, 1, 1);
        var next = to?.Date.AddDays(1) ?? DateTime.MaxValue;
        var (byReceipt, bySubmit) = (dateField != LoyaltyDateField.FormSubmit, dateField != LoyaltyDateField.FormReceipt);
        var query = members.Query()
            .Where(m => (customerId == null || m.CustomerId == customerId) && (offeredBranchId == null || m.OfferedBranchId == offeredBranchId))
            .Where(m => (birthMonth == null && birthDay == null) || m.BirthDate != Entity.NoDate)
            .Where(m => (birthMonth == null || m.BirthDate.Month == birthMonth) && (birthDay == null || m.BirthDate.Day == birthDay));
        if (from is not null || to is not null)
            query = query.Where(m => (byReceipt && m.FormReceiptDate >= first && m.FormReceiptDate < next)
                || (bySubmit && m.FormSubmitDate >= first && m.FormSubmitDate < next));
        if (cardTypeId is not null || statusId is not null)
            query = query.Where(m => owned.Any(c => (c.CustomerId == m.CustomerId || c.CustomerId == m.Id)
                && (cardTypeId == null || c.CardTypeId == cardTypeId) && (statusId == null || c.StatusId == statusId)));
        if (withoutCard)
            query = query.Where(m => !owned.Any(c => c.CustomerId == m.CustomerId || c.CustomerId == m.Id));

        var rows = await (
            from m in query
            join u in customers.Query() on m.CustomerId equals u.Id into owners
            from customer in owners.DefaultIfEmpty()
            join o in branchCards.Query() on m.OfferedBranchId equals o.Id into offeredIn
            from offered in offeredIn.DefaultIfEmpty()
            join d in branchCards.Query() on m.DealtWithBranchId equals d.Id into dealtIn
            from dealt in dealtIn.DefaultIfEmpty()
            where search == null || m.SubscriptionCode == search || m.Code == search || m.FirstName.Contains(search) || m.LastName.Contains(search)
                || m.LatinFirstName.Contains(search) || m.LatinLastName.Contains(search) || m.Phone1.Contains(search) || m.Phone2.Contains(search)
                || (customer != null && (customer.CustomerName.Contains(search) || customer.Phone1.Contains(search) || customer.Phone2.Contains(search)))
            orderby m.Number, m.Id
            select new
            {
                Member = m, CustomerName = customer == null ? "" : customer.CustomerName, Phone1 = customer == null ? "" : customer.Phone1,
                Phone2 = customer == null ? "" : customer.Phone2, Offered = offered == null ? "" : offered.Name,
                OfferedLatin = offered == null ? "" : offered.LatinName, Dealt = dealt == null ? "" : dealt.Name,
                DealtLatin = dealt == null ? "" : dealt.LatinName
            }).ToPagedAsync(page, pageSize, ct);

        var ids = rows.Items.Select(r => r.Member.Id).ToList();
        var latest = (await CardRows(members.Query().Where(m => ids.Contains(m.Id))).ToListAsync(ct))
            .GroupBy(c => c.Member.Id).ToDictionary(g => g.Key, g => ToResponse(g.First()));
        return new PagedResult<LoyaltyCustomerSummary>([.. rows.Items.Select(r => new LoyaltyCustomerSummary(r.Member.Id, r.Member.Number, r.Member.Code,
            r.Member.SubscriptionCode, NameOf(r.Member), r.Member.CustomerId, r.CustomerName, r.Phone1, r.Phone2, r.Member.City, r.Member.Email,
            DateOrNull(r.Member.BirthDate), DateOrNull(r.Member.FormReceiptDate), DateOrNull(r.Member.FormSubmitDate), r.Member.OfferedBranchId,
            LocalName.Of(r.Offered, r.OfferedLatin), r.Member.DealtWithBranchId, LocalName.Of(r.Dealt, r.DealtLatin),
            latest.GetValueOrDefault(r.Member.Id)))], rows.TotalCount, rows.Page, rows.PageSize);
    }

    public async Task<LoyaltyCustomerDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var m = await members.GetRequiredAsync(id, ct);
        var customer = await customers.GetByIdAsync(m.CustomerId, ct);
        var owned = await CardRows(members.Query().Where(x => x.Id == id)).ToListAsync(ct);
        var info = new LoyaltyCustomerRequest
        {
            CustomerId = m.CustomerId, SubscriptionCode = m.SubscriptionCode, Code = m.Code, FirstName = m.FirstName, MidName = m.MidName,
            LastName = m.LastName, LatinFirstName = m.LatinFirstName, LatinMidName = m.LatinMidName, LatinLastName = m.LatinLastName,
            NationalIdentityNumber = m.NationalIdentityNumber, BirthDate = DateOrNull(m.BirthDate), Profession = m.Profession, Hobbies = m.Hobbies,
            Interests = m.Interests, Note = m.Note, Phone1 = m.Phone1, Phone2 = m.Phone2, Email = m.Email, Residence = m.Residence, Address = m.Address,
            City = m.City, State = m.State, PostalAddress = m.PostalAddress, BestTime = DateOrNull(m.BestTime),
            FormReceiptDate = DateOrNull(m.FormReceiptDate), FormSubmitDate = DateOrNull(m.FormSubmitDate), OfferedBranchId = m.OfferedBranchId,
            DealtWithBranchId = m.DealtWithBranchId
        };
        return new LoyaltyCustomerDetails(m.Id, m.Number, NameOf(m), customer?.CustomerName ?? "", info, await GetBalanceAsync(m, ct),
            owned.ConvertAll(ToResponse));
    }

    public Task<Guid> CreateAsync(LoyaltyCustomerRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var customer = await customers.GetRequiredAsync(request.CustomerId ?? Guid.Empty, ct);
            var member = new LoyaltyCustomer(request.FirstName ?? customer.CustomerName, customer.Id, await members.Query().NextNumberAsync(m => m.Number, ct),
                request.SubscriptionCode ?? (await NextSubscriptionAsync(ct)).ToString());
            await ApplyAsync(member, request, ct);
            await members.AddAsync(member, ct);
            return member.Id;
        }, ct);

    public Task UpdateAsync(Guid id, LoyaltyCustomerRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var member = await members.GetRequiredAsync(id, ct);
            if (request.SubscriptionCode is { } code)
                member.ChangeSubscription(code, await HasMovementsAsync(member, ct));
            await ApplyAsync(member, request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var member = await members.GetRequiredAsync(id, ct);
            if (await HasMovementsAsync(member, ct) || await usage.IsUsedAsync<LoyaltyCustomer>(id, ct))
                throw new DomainException("InUse", Messages.CardInUse, member);
            members.Remove(member);
            return true;
        }, ct);

    private async Task ApplyAsync(LoyaltyCustomer member, LoyaltyCustomerRequest r, CancellationToken ct)
    {
        if (r.CustomerId is { } customerId)
        {
            await customers.GetRequiredAsync(customerId, ct);
            if (await members.Query().FirstOrDefaultAsync(m => m.CustomerId == customerId && m.Id != member.Id, ct) is { } other)
                throw new DomainException("LoyaltyCustomerRepeated", Messages.LoyaltyCustomerRepeated, other);
        }
        // بعد التحقق من الرقم وتوحيد كتابته في الدومين
        var subscription = member.SubscriptionCode;
        if (r.SubscriptionCode is not null && await members.Query().AnyAsync(m => m.SubscriptionCode == subscription && m.Id != member.Id, ct))
            throw new DomainException("CodeUsed", Messages.CodeAlreadyUsed, subscription);
        await branches.EnsureUsableAsync(r.OfferedBranchId, ct);
        await branches.EnsureUsableAsync(r.DealtWithBranchId, ct);
        member.Update(r.Code, r.FirstName, r.MidName, r.LastName, r.LatinFirstName, r.LatinMidName, r.LatinLastName, r.NationalIdentityNumber,
            r.CustomerId, r.BirthDate, r.Profession, r.Hobbies, r.Interests, r.Note);
        member.SetContact(r.Phone1, r.Phone2, r.Email, r.Residence, r.Address, r.City, r.State, r.PostalAddress, r.BestTime);
        member.SetForm(r.FormReceiptDate, r.FormSubmitDate, r.OfferedBranchId, r.DealtWithBranchId);
    }

    /// <summary>أكبر رقم اشتراك + 1. تُقرأ الحركات أيضاً، حتى لا يرث المشترك الجديد حركات اشتراك محذوف.</summary>
    private async Task<int> NextSubscriptionAsync(CancellationToken ct)
    {
        var last = Math.Max(await purchases.Query().NextNumberAsync(p => p.SubscriptionNumber, ct),
            await points.Query().NextNumberAsync(p => p.SubscriptionNumber, ct)) - 1;
        // النص لا يُرتّب كرقم في القاعدة
        var codes = await members.Query().Select(m => m.SubscriptionCode).ToListAsync(ct);
        return codes.Select(LoyaltyCustomer.NumberOf).Append(last).Max() + 1;
    }

    private async Task<bool> HasMovementsAsync(LoyaltyCustomer member, CancellationToken ct)
    {
        var number = member.SubscriptionNumber;
        return number != 0 && (await purchases.Query().AnyAsync(p => p.SubscriptionNumber == number, ct)
            || await points.Query().AnyAsync(p => p.SubscriptionNumber == number, ct));
    }

    // ── البطاقات ─────────────────────────────────────────────────────────────

    // المصدر: prcSCChargedCardsReport
    public async Task<PagedResult<LoyaltyCardResponse>> GetCardsAsync(Guid? id = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var rows = await CardRows(members.Query().Where(m => id == null || m.Id == id)).ToPagedAsync(page, pageSize, ct);
        return new PagedResult<LoyaltyCardResponse>([.. rows.Items.Select(ToResponse)], rows.TotalCount, rows.Page, rows.PageSize);
    }

    private sealed class CardRow
    {
        public required DiscountCard Card { get; init; }
        public required LoyaltyCustomer Member { get; init; }
        public required string TypeName { get; init; }
        public required string StatusName { get; init; }
    }

    /// <summary>الأصل يربط البطاقة مرة بالزبون ومرة بالمشترك نفسه، فيُقبل الاثنان. الأحدث أولاً.</summary>
    private IQueryable<CardRow> CardRows(IQueryable<LoyaltyCustomer> of) =>
        from m in of
        from c in cards.Query().Where(c => c.CustomerId == m.CustomerId || c.CustomerId == m.Id)
        join t in cardTypes.Query() on c.CardTypeId equals t.Id into ofType
        from type in ofType.DefaultIfEmpty()
        join s in statuses.Query() on c.StatusId equals s.Id into ofStatus
        from status in ofStatus.DefaultIfEmpty()
        orderby c.CardNumber descending, c.Code
        select new CardRow { Card = c, Member = m, TypeName = type == null ? "" : type.Name, StatusName = status == null ? "" : status.Name };

    private static LoyaltyCardResponse ToResponse(CardRow r) => new(r.Card.Id, r.Card.Code, r.Card.CardNumber, r.Member.Id, NameOf(r.Member),
        r.Member.SubscriptionCode, r.Card.CardTypeId, r.TypeName, r.Card.StatusId, r.StatusName, DateOrNull(r.Card.StartDate), DateOrNull(r.Card.EndDate),
        r.Card.IsLocked, r.Card.TotalBuy, r.Card.TotalPoints);

    /// <summary>رقم البطاقة المطلوبة بعد فحصها، أو أحدث بطاقة صالحة في التاريخ، أو 0.</summary>
    private async Task<int> ChooseCardAsync(LoyaltyCustomer member, Guid? cardId, DateTime date, CancellationToken ct)
    {
        var (customerId, memberId) = (member.CustomerId, member.Id);
        if (cardId is null)
            return (await cards.Query().Where(c => c.CustomerId == customerId || c.CustomerId == memberId).OrderByDescending(c => c.CardNumber)
                .ToListAsync(ct)).Find(c => c.FindObstacle(date) is null)?.CardNumber ?? 0;
        var card = await cards.GetRequiredAsync(cardId.Value, ct);
        if (card.CustomerId != customerId && card.CustomerId != memberId)
            throw new DomainException("LoyaltyCardOfOther", Messages.LoyaltyCardOfOther, card, member);
        return card.FindObstacle(date) is { } obstacle ? throw new DomainException(obstacle.Code, "{0}", obstacle.Message) : card.CardNumber;
    }

    // ── المشتريات ────────────────────────────────────────────────────────────

    // المصدر: smartCardhistory
    public async Task<PagedResult<LoyaltyPurchaseResponse>> GetPurchasesAsync(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var number = (await members.GetRequiredAsync(id, ct)).SubscriptionNumber;
        var links = origins.Query();
        var rows = await (
            from p in purchases.Query()
            where number != 0 && p.SubscriptionNumber == number
            join b in branchCards.Query() on p.BranchId equals b.Id into found
            from branch in found.DefaultIfEmpty()
            orderby p.Date descending, p.BillNumber descending, p.Id
            select new
            {
                Purchase = p, Branch = branch == null ? "" : branch.Name, BranchLatin = branch == null ? "" : branch.LatinName,
                BillId = links.Where(l => l.ParentId == p.Id).Select(l => (Guid?)l.BillId).FirstOrDefault()
            }).ToPagedAsync(page, pageSize, ct);
        return new PagedResult<LoyaltyPurchaseResponse>([.. rows.Items.Select(r => new LoyaltyPurchaseResponse(r.Purchase.Id, r.Purchase.Date,
            r.Purchase.TotalBuy, r.Purchase.Points, r.Purchase.CardNumber, r.Purchase.BranchId, LocalName.Of(r.Branch, r.BranchLatin), r.Purchase.BillNumber,
            r.BillId, r.Purchase.OrderId, r.Purchase.Type))], rows.TotalCount, rows.Page, rows.PageSize);
    }

    public Task<Guid> AddPurchaseAsync(Guid id, LoyaltyPurchaseRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var member = await GetSubscriberAsync(id, ct);
            var bill = await bills.GetRequiredAsync(request.BillId, ct);
            BillLoyalty.EnsureOwner(bill, member);
            if (await billLoyalty.FindAsync(bill.Id, ct) is not null)
                throw new DomainException("LoyaltyBillRepeated", Messages.LoyaltyBillRepeated, bill.Number);
            var purchase = new LoyaltyPurchase(member.SubscriptionNumber, await ChooseCardAsync(member, request.CardId, bill.Date, ct), request.Points, bill,
                await billTypes.GetRequiredAsync(bill.BillTypeId, ct));
            await billLoyalty.AddAsync(purchase, bill.Id, ct);
            return purchase.Id;
        }, ct);

    public Task DeletePurchaseAsync(Guid id, Guid purchaseId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var member = await members.GetRequiredAsync(id, ct);
            var purchase = await purchases.GetRequiredAsync(purchaseId, ct);
            if (purchase.SubscriptionNumber != member.SubscriptionNumber)
                throw RepositoryExtensions.NotFound<LoyaltyPurchase>();
            await billLoyalty.RemoveAsync(purchase, ct);
            return true;
        }, ct);

    // ── النقاط ───────────────────────────────────────────────────────────────

    public async Task<PagedResult<LoyaltyPointsResponse>> GetPointsAsync(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var number = (await members.GetRequiredAsync(id, ct)).SubscriptionNumber;
        var rows = await (
            from p in points.Query()
            where number != 0 && p.SubscriptionNumber == number
            join b in branchCards.Query() on p.BranchId equals b.Id into found
            from branch in found.DefaultIfEmpty()
            orderby p.Date descending, p.Number descending, p.Id
            select new { Row = p, Branch = branch == null ? "" : branch.Name, BranchLatin = branch == null ? "" : branch.LatinName }).ToPagedAsync(page, pageSize, ct);
        return new PagedResult<LoyaltyPointsResponse>([.. rows.Items.Select(r => new LoyaltyPointsResponse(r.Row.Id, r.Row.Number, r.Row.Date, r.Row.Added,
            r.Row.Spent, r.Row.CardNumber, r.Row.BranchId, LocalName.Of(r.Branch, r.BranchLatin), r.Row.BillNumber, r.Row.Note))],
            rows.TotalCount, rows.Page, rows.PageSize);
    }

    public Task<Guid> AddPointsAsync(Guid id, LoyaltyPointsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var member = await GetSubscriberAsync(id, ct);
            var date = request.Date ?? DateTime.Today;
            var transaction = new LoyaltyPointTransaction(await points.Query().NextNumberAsync(p => p.Number, ct), member.SubscriptionNumber,
                await ChooseCardAsync(member, request.CardId, date, ct), date, await branches.ResolveAsync(request.BranchId, Guid.Empty, ct), request.Added,
                request.Spent, request.BillNumber, request.Note);
            if (transaction.Spent > 0 && await GetBalanceAsync(member, ct) is var balance && balance.Points < transaction.Spent)
                throw new DomainException("LoyaltyPoints", Messages.LoyaltyPointsNotEnough, balance.Points, transaction.Spent);
            await points.AddAsync(transaction, ct);
            await billLoyalty.ChangeCardAsync(transaction.CardNumber, 0, transaction.Net, ct);
            return transaction.Id;
        }, ct);

    public Task DeletePointsAsync(Guid id, Guid transactionId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var member = await members.GetRequiredAsync(id, ct);
            var transaction = await points.GetRequiredAsync(transactionId, ct);
            if (transaction.SubscriptionNumber != member.SubscriptionNumber)
                throw RepositoryExtensions.NotFound<LoyaltyPointTransaction>();
            await billLoyalty.ChangeCardAsync(transaction.CardNumber, 0, -transaction.Net, ct);
            points.Remove(transaction);
            return true;
        }, ct);

    private async Task<LoyaltyBalance> GetBalanceAsync(LoyaltyCustomer member, CancellationToken ct)
    {
        var number = member.SubscriptionNumber;
        if (number == 0)
            return new LoyaltyBalance(0, 0, 0, 0);
        var bought = purchases.Query().Where(p => p.SubscriptionNumber == number);
        var moved = points.Query().Where(p => p.SubscriptionNumber == number);
        return new LoyaltyBalance(await bought.SumAsync(p => p.TotalBuy, ct), await bought.SumAsync(p => p.Points, ct),
            await moved.SumAsync(p => p.Added, ct), await moved.SumAsync(p => p.Spent, ct));
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>المشترك الذي تُسجّل له حركة: يلزمه رقم اشتراك صالح، وقد لا يكون للبطاقة المنقولة رقم.</summary>
    private async Task<LoyaltyCustomer> GetSubscriberAsync(Guid id, CancellationToken ct)
    {
        var member = await members.GetRequiredAsync(id, ct);
        return member.SubscriptionNumber > 0 ? member : throw new DomainException("LoyaltyCode", Messages.LoyaltyCodeInvalid, member.SubscriptionCode);
    }

    private static string NameOf(LoyaltyCustomer member) => LocalName.Of(member.FullName, member.LatinFullName);

    private static DateTime? DateOrNull(DateTime date) => date == Entity.NoDate ? null : date;
}
