namespace Camt.Tests;

public class CamtTests
{
    private static CamtDocument ParseSample() => CamtStatement.Parse(Samples.Camt053);

    [Fact]
    public void Parses_message_type_as_statement()
    {
        Assert.Equal(CamtMessageType.BankToCustomerStatement, ParseSample().MessageType);
    }

    [Fact]
    public void Parses_single_statement()
    {
        Assert.Single(ParseSample().Statements);
    }

    [Fact]
    public void Parses_statement_identity_and_account()
    {
        Statement statement = ParseSample().Statements[0];

        Assert.Equal("STMT-2024-001", statement.Id);
        Assert.Equal("NG29GTBI0123456789", statement.AccountId);
        Assert.Equal("NGN", statement.Currency);
    }

    [Fact]
    public void Parses_opening_and_closing_balances()
    {
        Statement statement = ParseSample().Statements[0];

        Balance opening = statement.Balances.Single(b => b.Type == BalanceType.Opening);
        Balance closing = statement.Balances.Single(b => b.Type == BalanceType.Closing);

        Assert.Equal(1000.00m, opening.Amount);
        Assert.Equal(CreditDebit.Credit, opening.CreditDebit);
        Assert.Equal(new DateOnly(2024, 1, 1), opening.Date);

        Assert.Equal(1200.00m, closing.Amount);
        Assert.Equal(CreditDebit.Credit, closing.CreditDebit);
        Assert.Equal(new DateOnly(2024, 1, 31), closing.Date);
    }

    [Fact]
    public void Parses_all_entries()
    {
        Assert.Equal(3, ParseSample().Statements[0].Entries.Count);
    }

    [Fact]
    public void Parses_first_entry_details()
    {
        Entry first = ParseSample().Statements[0].Entries[0];

        Assert.Equal(500.00m, first.Amount);
        Assert.Equal("NGN", first.Currency);
        Assert.Equal(CreditDebit.Credit, first.CreditDebit);
        Assert.Equal(new DateOnly(2024, 1, 16), first.BookingDate);
        Assert.Equal(new DateOnly(2024, 1, 16), first.ValueDate);
        Assert.Equal("REF-001", first.Reference);
        Assert.Equal("Incoming transfer from client", first.AdditionalInfo);
        Assert.Equal("BOOK", first.Status);
    }

    [Fact]
    public void Balance_conservation_holds()
    {
        Statement statement = ParseSample().Statements[0];

        Balance opening = statement.Balances.Single(b => b.Type == BalanceType.Opening);
        Balance closing = statement.Balances.Single(b => b.Type == BalanceType.Closing);

        decimal movement = statement.Entries.Sum(e => e.SignedAmount);

        Assert.Equal(closing.SignedAmount, opening.SignedAmount + movement);
    }

    [Theory]
    [InlineData("camt.053.001.02")]
    [InlineData("camt.053.001.08")]
    public void Parses_across_namespace_versions(string version)
    {
        string xml = Samples.Camt053.Replace("camt.053.001.02", version, StringComparison.Ordinal);

        CamtDocument document = CamtStatement.Parse(xml);

        Assert.Equal(CamtMessageType.BankToCustomerStatement, document.MessageType);
        Assert.Equal("NG29GTBI0123456789", document.Statements[0].AccountId);
        Assert.Equal(3, document.Statements[0].Entries.Count);
    }

    [Theory]
    [InlineData("not xml at all")]
    [InlineData("<Document><Unknown/></Document>")]
    [InlineData("<Root><Child/></Root>")]
    public void TryParse_returns_false_on_garbage(string garbage)
    {
        bool ok = CamtStatement.TryParse(garbage, out CamtDocument? document);

        Assert.False(ok);
        Assert.Null(document);
    }

    [Theory]
    [InlineData("not xml at all")]
    [InlineData("<Document><Unknown/></Document>")]
    public void Parse_throws_on_garbage(string garbage)
    {
        Assert.Throws<CamtParseException>(() => CamtStatement.Parse(garbage));
    }

    [Fact]
    public void Entry_with_missing_optional_fields_parses_with_nulls()
    {
        Entry last = ParseSample().Statements[0].Entries[2];

        Assert.Equal(100.00m, last.Amount);
        Assert.Equal(CreditDebit.Debit, last.CreditDebit);
        Assert.Equal(new DateOnly(2024, 1, 25), last.BookingDate);
        Assert.Null(last.ValueDate);
        Assert.Null(last.Reference);
        Assert.Null(last.AdditionalInfo);
    }

    [Fact]
    public void Parses_report_and_notification_wrappers()
    {
        string report = Samples.Camt053
            .Replace("camt.053.001.02", "camt.052.001.02", StringComparison.Ordinal)
            .Replace("BkToCstmrStmt", "BkToCstmrAcctRpt", StringComparison.Ordinal)
            .Replace("<Stmt>", "<Rpt>", StringComparison.Ordinal)
            .Replace("</Stmt>", "</Rpt>", StringComparison.Ordinal);

        string notification = Samples.Camt053
            .Replace("camt.053.001.02", "camt.054.001.02", StringComparison.Ordinal)
            .Replace("BkToCstmrStmt", "BkToCstmrDbtCdtNtfctn", StringComparison.Ordinal)
            .Replace("<Stmt>", "<Ntfctn>", StringComparison.Ordinal)
            .Replace("</Stmt>", "</Ntfctn>", StringComparison.Ordinal);

        Assert.Equal(CamtMessageType.BankToCustomerAccountReport, CamtStatement.Parse(report).MessageType);
        Assert.Equal(CamtMessageType.BankToCustomerDebitCreditNotification, CamtStatement.Parse(notification).MessageType);
    }

    [Fact]
    public void Parses_account_from_proprietary_other_id()
    {
        string xml = Samples.Camt053.Replace(
            "<IBAN>NG29GTBI0123456789</IBAN>",
            "<Othr><Id>0123456789</Id></Othr>",
            StringComparison.Ordinal);

        Assert.Equal("0123456789", CamtStatement.Parse(xml).Statements[0].AccountId);
    }

    [Fact]
    public void Standard_iso_balance_has_no_proprietary_code()
    {
        Statement statement = ParseSample().Statements[0];

        Assert.All(statement.Balances, balance => Assert.Null(balance.ProprietaryCode));
    }

    [Fact]
    public void Proprietary_balance_code_is_surfaced_and_type_is_other()
    {
        Balance balance = CamtStatement.Parse(Samples.Camt053WithProprietaryBalance).Statements[0].Balances.Single();

        Assert.Equal(BalanceType.Other, balance.Type);
        Assert.Equal("LEDGER", balance.ProprietaryCode);
        Assert.Equal(2500.00m, balance.Amount);
    }

    [Fact]
    public void Parses_camt052_report_with_message_type_and_entries()
    {
        CamtDocument document = CamtStatement.Parse(Samples.Camt052);

        Assert.Equal(CamtMessageType.BankToCustomerAccountReport, document.MessageType);

        Statement statement = Assert.Single(document.Statements);
        Assert.Equal("RPT-2024-001", statement.Id);

        Entry entry = Assert.Single(statement.Entries);
        Assert.Equal(300.00m, entry.Amount);
        Assert.Equal(CreditDebit.Credit, entry.CreditDebit);
        Assert.Equal("PDNG", entry.Status);
        Assert.Equal("PMNT/RCDT/ESCT", entry.BankTransactionCode);
    }

    [Fact]
    public void Parses_camt054_notification_with_message_type_and_entries()
    {
        CamtDocument document = CamtStatement.Parse(Samples.Camt054);

        Assert.Equal(CamtMessageType.BankToCustomerDebitCreditNotification, document.MessageType);

        Statement statement = Assert.Single(document.Statements);
        Assert.Equal("NTF-2024-001", statement.Id);

        Entry entry = Assert.Single(statement.Entries);
        Assert.Equal(750.00m, entry.Amount);
        Assert.Equal(CreditDebit.Credit, entry.CreditDebit);
        Assert.Equal("SETTLED", entry.ProprietaryCode);
        Assert.Equal("NTRF+00100", entry.BankTransactionCode);
    }

    [Fact]
    public void Entry_without_bank_transaction_code_leaves_it_null()
    {
        Entry first = ParseSample().Statements[0].Entries[0];

        Assert.Null(first.BankTransactionCode);
        Assert.Null(first.ProprietaryCode);
    }
}
