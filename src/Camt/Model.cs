namespace Camt;

/// <summary>
/// The kind of ISO 20022 cash-management message that was parsed.
/// </summary>
public enum CamtMessageType
{
    /// <summary>Bank-to-customer statement (camt.053).</summary>
    BankToCustomerStatement,

    /// <summary>Bank-to-customer account report, typically intraday (camt.052).</summary>
    BankToCustomerAccountReport,

    /// <summary>Bank-to-customer debit/credit notification (camt.054).</summary>
    BankToCustomerDebitCreditNotification,
}

/// <summary>
/// The normalized category of a reported balance, derived from the ISO 20022 balance type code.
/// </summary>
public enum BalanceType
{
    /// <summary>Opening balance for the reported period (for example OPBD, OPAV, PRCD).</summary>
    Opening,

    /// <summary>Closing balance for the reported period (for example CLBD, CLAV).</summary>
    Closing,

    /// <summary>Interim balance struck within the period (for example ITBD, ITAV).</summary>
    Interim,

    /// <summary>Any other balance type that does not map to opening, closing or interim.</summary>
    Other,
}

/// <summary>
/// Indicates whether an amount increases (credit) or decreases (debit) the account balance.
/// </summary>
public enum CreditDebit
{
    /// <summary>A credit entry or balance (ISO 20022 code CRDT).</summary>
    Credit,

    /// <summary>A debit entry or balance (ISO 20022 code DBIT).</summary>
    Debit,
}

/// <summary>
/// A single reported balance on a statement, report or notification.
/// </summary>
/// <param name="Type">The normalized balance category.</param>
/// <param name="Amount">The balance amount as a positive <see cref="decimal"/>; the sign lives in <paramref name="CreditDebit"/>.</param>
/// <param name="Currency">The ISO 4217 currency code of the amount.</param>
/// <param name="CreditDebit">Whether the balance is a credit or debit balance.</param>
/// <param name="Date">The date the balance applies to, when present.</param>
public sealed record Balance(
    BalanceType Type,
    decimal Amount,
    string Currency,
    CreditDebit CreditDebit,
    DateOnly? Date)
{
    /// <summary>
    /// The amount signed by its credit/debit indicator: positive for a credit balance, negative for a debit balance.
    /// </summary>
    public decimal SignedAmount => CreditDebit == CreditDebit.Credit ? Amount : -Amount;
}

/// <summary>
/// A single booked or pending movement (entry) on a statement, report or notification.
/// </summary>
/// <param name="Amount">The entry amount as a positive <see cref="decimal"/>; the sign lives in <paramref name="CreditDebit"/>.</param>
/// <param name="Currency">The ISO 4217 currency code of the amount.</param>
/// <param name="CreditDebit">Whether the entry credits or debits the account.</param>
/// <param name="BookingDate">The booking date, when present.</param>
/// <param name="ValueDate">The value date, when present.</param>
/// <param name="Reference">The account servicer entry reference, when present.</param>
/// <param name="AdditionalInfo">Free-text additional entry information, when present.</param>
/// <param name="Status">The entry status code (for example BOOK or PDNG), when present.</param>
public sealed record Entry(
    decimal Amount,
    string Currency,
    CreditDebit CreditDebit,
    DateOnly? BookingDate,
    DateOnly? ValueDate,
    string? Reference,
    string? AdditionalInfo,
    string? Status)
{
    /// <summary>
    /// The amount signed by its credit/debit indicator: positive for a credit entry, negative for a debit entry.
    /// A running sum of these over a period reconstructs the movement between opening and closing balances.
    /// </summary>
    public decimal SignedAmount => CreditDebit == CreditDebit.Credit ? Amount : -Amount;
}

/// <summary>
/// One account statement, report or notification block within a document.
/// </summary>
/// <param name="Id">The statement, report or notification identifier, when present.</param>
/// <param name="AccountId">The account identifier: the IBAN when present, otherwise the proprietary other identifier.</param>
/// <param name="Currency">The account currency, when present.</param>
/// <param name="Balances">The balances reported in this block.</param>
/// <param name="Entries">The entries reported in this block.</param>
public sealed record Statement(
    string? Id,
    string? AccountId,
    string? Currency,
    IReadOnlyList<Balance> Balances,
    IReadOnlyList<Entry> Entries);

/// <summary>
/// A parsed ISO 20022 cash-management document: one message wrapping one or more statement blocks.
/// </summary>
/// <param name="MessageType">The kind of message that was parsed.</param>
/// <param name="Statements">The statement, report or notification blocks contained in the message.</param>
public sealed record CamtDocument(
    CamtMessageType MessageType,
    IReadOnlyList<Statement> Statements);
