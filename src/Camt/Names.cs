namespace Camt;

/// <summary>
/// Local element and attribute names used across the supported ISO 20022 camt schemas.
/// These are matched by local name only, so any schema-version namespace parses the same way.
/// </summary>
internal static class Names
{
    internal const string Document = "Document";

    internal const string StatementWrapper = "BkToCstmrStmt";
    internal const string ReportWrapper = "BkToCstmrAcctRpt";
    internal const string NotificationWrapper = "BkToCstmrDbtCdtNtfctn";

    internal const string StatementBlock = "Stmt";
    internal const string ReportBlock = "Rpt";
    internal const string NotificationBlock = "Ntfctn";

    internal const string Id = "Id";
    internal const string Account = "Acct";
    internal const string Iban = "IBAN";
    internal const string Other = "Othr";
    internal const string Currency = "Ccy";
    internal const string CurrencyAttribute = "Ccy";

    internal const string Balance = "Bal";
    internal const string Type = "Tp";
    internal const string CodeOrProprietary = "CdOrPrtry";
    internal const string Code = "Cd";
    internal const string Proprietary = "Prtry";
    internal const string Amount = "Amt";
    internal const string CreditDebitIndicator = "CdtDbtInd";
    internal const string Date = "Dt";
    internal const string DateTime = "DtTm";

    internal const string Entry = "Ntry";
    internal const string BookingDate = "BookgDt";
    internal const string ValueDate = "ValDt";
    internal const string EntryReference = "NtryRef";
    internal const string AdditionalEntryInfo = "AddtlNtryInf";
    internal const string Status = "Sts";

    internal const string BankTransactionCode = "BkTxCd";
    internal const string Domain = "Domn";
    internal const string Family = "Fmly";
    internal const string SubFamilyCode = "SubFmlyCd";
}

/// <summary>
/// ISO 20022 code values used to classify balances and movements.
/// </summary>
internal static class Codes
{
    internal const string Credit = "CRDT";
    internal const string Debit = "DBIT";

    internal const string OpeningBooked = "OPBD";
    internal const string OpeningAvailable = "OPAV";
    internal const string PreviouslyClosedBooked = "PRCD";
    internal const string ClosingBooked = "CLBD";
    internal const string ClosingAvailable = "CLAV";
    internal const string InterimBooked = "ITBD";
    internal const string InterimAvailable = "ITAV";
}
