namespace AlMamoun.Kernel.Enums;

/// <summary>قيمة واحدة يقرؤها Excel. الأسماء هي أسماء الدوال في الصيغ الأصلية، فلا تتغير ولو كان فيها خطأ إملائي.</summary>
public enum DataFunction
{
    AcnGetCode,
    AccGetName,
    AcnBal,
    AcnDebit,
    AcnCredit,
    AcnGetSons,
    AcnGetFinalName,
    AcnGetFinalCode,
    CustDebt,
    CustAccName,
    CustAccCode,
    CustPhone1,
    CustPhone2,
    CustTelex,
    CustFax,
    CustNotes,
    MatQnt,
    MatQntRepSrcs,
    MatAvgPrice,
    MatLastPrice,
    MatMaxPrice,
    MatPolicy,
    MatSpec,
    MatUnity,
    MatGroup,
    MatNWhole,
    MatNHalf,
    MatNRetail,
    MatNEndUser,
    MatNExport,
    MatNVendor,
    MatOutBouns,
    GrpNGrpCnt,
    GrpNMatCnt,
    AcnBalCont,
    AcnDebitCont,
    AcnCreditCont,
    AcnBalContCost,
    AcnDebitContCost,
    AcnCreditContCost,
    AcnBalCost,
    AcnDebitCost,
    AcnCreditCost,
    CostBal,
    MatQtyCost,
    CurGL,
    MatValue,
    MatQntBill,
    MatQntBillBonus,
    MatUnitName,
    BillCount,
    GroupValue,
    GroupQntBill,
    BillCountMt,
    BillCountGr,
    AccoutAllCount,
    CustCountBillDtrRng,
    CustCountBillDtrRngProduct,
    CustCountBillDtrRngGroup,
    GetCurLoginName
}

/// <summary>ما تحتاجه الدالة.</summary>
public enum DataField
{
    Account,
    ContraAccount,
    CostCenter,
    Currency,
    From,
    To,
    Customer,
    Material,
    Store,
    Group,
    BillTypes,
    Unit,
    CustomerAccount,
    ShowUnposted
}

public enum DataCategory
{
    None,
    Accounts,
    Materials,
    Groups,
    Customers
}
