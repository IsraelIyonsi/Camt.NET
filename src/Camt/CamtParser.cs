using System.Globalization;
using System.Xml.Linq;

namespace Camt;

/// <summary>
/// Namespace-agnostic reader that maps a camt XDocument onto the typed model.
/// All element access matches on local name, so any schema-version namespace is handled uniformly.
/// </summary>
internal static class CamtParser
{
    private const string BankTransactionCodeSeparator = "/";

    private static readonly (string Wrapper, string Block, CamtMessageType Type)[] MessageShapes =
    {
        (Names.StatementWrapper, Names.StatementBlock, CamtMessageType.BankToCustomerStatement),
        (Names.ReportWrapper, Names.ReportBlock, CamtMessageType.BankToCustomerAccountReport),
        (Names.NotificationWrapper, Names.NotificationBlock, CamtMessageType.BankToCustomerDebitCreditNotification),
    };

    internal static CamtDocument Parse(XDocument doc)
    {
        XElement root = doc.Root
            ?? throw new CamtParseException("The document had no root element.");

        if (!IsLocal(root, Names.Document))
        {
            throw new CamtParseException(
                $"Expected a '{Names.Document}' root element but found '{root.Name.LocalName}'.");
        }

        foreach ((string wrapper, string block, CamtMessageType type) in MessageShapes)
        {
            XElement? wrapperElement = Child(root, wrapper);
            if (wrapperElement is null)
            {
                continue;
            }

            List<Statement> statements = Children(wrapperElement, block)
                .Select(ReadStatement)
                .ToList();

            return new CamtDocument(type, statements);
        }

        throw new CamtParseException(
            "The document did not contain a recognized camt message (expected one of " +
            $"'{Names.StatementWrapper}', '{Names.ReportWrapper}' or '{Names.NotificationWrapper}').");
    }

    private static Statement ReadStatement(XElement block)
    {
        string? id = Child(block, Names.Id)?.Value.Trim();
        XElement? account = Child(block, Names.Account);

        string? accountId = ReadAccountId(account);
        string? currency = Child(account, Names.Currency)?.Value.Trim();

        List<Balance> balances = Children(block, Names.Balance)
            .Select(ReadBalance)
            .ToList();

        List<Entry> entries = Children(block, Names.Entry)
            .Select(ReadEntry)
            .ToList();

        return new Statement(NullIfEmpty(id), accountId, NullIfEmpty(currency), balances, entries);
    }

    private static string? ReadAccountId(XElement? account)
    {
        if (account is null)
        {
            return null;
        }

        XElement? id = Child(account, Names.Id);
        if (id is null)
        {
            return null;
        }

        string? iban = Child(id, Names.Iban)?.Value.Trim();
        if (!string.IsNullOrEmpty(iban))
        {
            return iban;
        }

        string? other = Child(Child(id, Names.Other), Names.Id)?.Value.Trim();
        return NullIfEmpty(other);
    }

    private static Balance ReadBalance(XElement balance)
    {
        XElement amount = Child(balance, Names.Amount)
            ?? throw new CamtParseException("A balance was missing its amount element.");

        (decimal value, string currency) = ReadAmount(amount);
        CreditDebit creditDebit = ReadCreditDebit(Child(balance, Names.CreditDebitIndicator)?.Value);
        BalanceType type = MapBalanceType(ReadBalanceCode(balance));
        DateOnly? date = ReadDate(Child(balance, Names.Date));
        string? proprietaryCode = ReadProprietary(Child(balance, Names.Type));

        return new Balance(type, value, currency, creditDebit, date, proprietaryCode);
    }

    private static Entry ReadEntry(XElement entry)
    {
        XElement amount = Child(entry, Names.Amount)
            ?? throw new CamtParseException("An entry was missing its amount element.");

        (decimal value, string currency) = ReadAmount(amount);
        CreditDebit creditDebit = ReadCreditDebit(Child(entry, Names.CreditDebitIndicator)?.Value);
        DateOnly? bookingDate = ReadDate(Child(entry, Names.BookingDate));
        DateOnly? valueDate = ReadDate(Child(entry, Names.ValueDate));
        string? reference = NullIfEmpty(Child(entry, Names.EntryReference)?.Value.Trim());
        string? additionalInfo = NullIfEmpty(Child(entry, Names.AdditionalEntryInfo)?.Value.Trim());
        string? status = ReadStatus(entry);
        string? proprietaryCode = ReadProprietary(Child(entry, Names.Status));
        string? bankTransactionCode = ReadBankTransactionCode(entry);

        return new Entry(
            value,
            currency,
            creditDebit,
            bookingDate,
            valueDate,
            reference,
            additionalInfo,
            status,
            proprietaryCode,
            bankTransactionCode);
    }

    private static string? ReadBalanceCode(XElement balance)
    {
        XElement? type = Child(balance, Names.Type);
        XElement? codeOrProprietary = Child(type, Names.CodeOrProprietary);
        return Child(codeOrProprietary, Names.Code)?.Value.Trim();
    }

    private static string? ReadStatus(XElement entry)
    {
        XElement? status = Child(entry, Names.Status);
        if (status is null)
        {
            return null;
        }

        XElement? code = Child(status, Names.Code);
        string value = (code ?? status).Value.Trim();
        return NullIfEmpty(value);
    }

    private static string? ReadProprietary(XElement? container)
    {
        if (container is null)
        {
            return null;
        }

        XElement? proprietary = Child(container, Names.Proprietary)
            ?? Child(Child(container, Names.CodeOrProprietary), Names.Proprietary);
        if (proprietary is null)
        {
            return null;
        }

        XElement? code = Child(proprietary, Names.Code);
        return NullIfEmpty((code ?? proprietary).Value.Trim());
    }

    private static string? ReadBankTransactionCode(XElement entry)
    {
        XElement? bankTransactionCode = Child(entry, Names.BankTransactionCode);
        if (bankTransactionCode is null)
        {
            return null;
        }

        XElement? domain = Child(bankTransactionCode, Names.Domain);
        if (domain is not null)
        {
            XElement? family = Child(domain, Names.Family);
            string[] parts =
            {
                Child(domain, Names.Code)?.Value.Trim() ?? string.Empty,
                Child(family, Names.Code)?.Value.Trim() ?? string.Empty,
                Child(family, Names.SubFamilyCode)?.Value.Trim() ?? string.Empty,
            };

            string joined = string.Join(
                BankTransactionCodeSeparator,
                parts.Where(part => !string.IsNullOrEmpty(part)));

            if (!string.IsNullOrEmpty(joined))
            {
                return joined;
            }
        }

        return ReadProprietary(bankTransactionCode);
    }

    private static BalanceType MapBalanceType(string? code) => code switch
    {
        Codes.OpeningBooked or Codes.OpeningAvailable or Codes.PreviouslyClosedBooked => BalanceType.Opening,
        Codes.ClosingBooked or Codes.ClosingAvailable => BalanceType.Closing,
        Codes.InterimBooked or Codes.InterimAvailable => BalanceType.Interim,
        _ => BalanceType.Other,
    };

    private static (decimal Amount, string Currency) ReadAmount(XElement amount)
    {
        string currency = amount.Attribute(Names.CurrencyAttribute)?.Value?.Trim() ?? string.Empty;
        string raw = amount.Value.Trim();

        if (!decimal.TryParse(
                raw,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal value))
        {
            throw new CamtParseException($"Could not parse the amount '{raw}' as a decimal.");
        }

        if (value < 0)
        {
            throw new CamtParseException(
                $"Amount '{raw}' is negative. ISO 20022 amounts are non-negative; the sign is carried by the credit/debit indicator.");
        }

        return (value, currency);
    }

    private static CreditDebit ReadCreditDebit(string? code)
    {
        string trimmed = code?.Trim() ?? string.Empty;
        if (string.Equals(trimmed, Codes.Credit, StringComparison.Ordinal))
        {
            return CreditDebit.Credit;
        }

        if (string.Equals(trimmed, Codes.Debit, StringComparison.Ordinal))
        {
            return CreditDebit.Debit;
        }

        throw new CamtParseException(
            $"Expected a credit/debit indicator of '{Codes.Credit}' or '{Codes.Debit}' but found '{trimmed}'.");
    }

    private static DateOnly? ReadDate(XElement? container)
    {
        if (container is null)
        {
            return null;
        }

        XElement? date = Child(container, Names.Date);
        if (date is not null)
        {
            return TryReadDate(date.Value, out DateOnly parsed)
                ? parsed
                : throw new CamtParseException($"Could not parse the date '{date.Value.Trim()}'.");
        }

        XElement? dateTime = Child(container, Names.DateTime);
        if (dateTime is not null)
        {
            return TryReadDate(dateTime.Value, out DateOnly parsedDateTime)
                ? parsedDateTime
                : throw new CamtParseException($"Could not parse the date-time '{dateTime.Value.Trim()}'.");
        }

        return null;
    }

    private static bool TryReadDate(string raw, out DateOnly date)
    {
        string trimmed = raw.Trim();
        if (trimmed.Length >= 10 &&
            DateOnly.TryParseExact(
                trimmed.Substring(0, 10),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
        {
            return true;
        }

        date = default;
        return false;
    }

    private static XElement? Child(XElement? parent, string localName) =>
        parent?.Elements().FirstOrDefault(e => IsLocal(e, localName));

    private static IEnumerable<XElement> Children(XElement parent, string localName) =>
        parent.Elements().Where(e => IsLocal(e, localName));

    private static bool IsLocal(XElement element, string localName) =>
        string.Equals(element.Name.LocalName, localName, StringComparison.Ordinal);

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrEmpty(value) ? null : value;
}
