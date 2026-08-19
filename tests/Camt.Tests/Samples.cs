namespace Camt.Tests;

/// <summary>
/// Realistic ISO 20022 sample payloads used by the correctness vectors.
/// </summary>
internal static class Samples
{
    internal const string Camt053 = """
        <?xml version="1.0" encoding="UTF-8"?>
        <Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.053.001.02">
          <BkToCstmrStmt>
            <GrpHdr>
              <MsgId>MSG-2024-001</MsgId>
              <CreDtTm>2024-01-31T09:30:00</CreDtTm>
            </GrpHdr>
            <Stmt>
              <Id>STMT-2024-001</Id>
              <CreDtTm>2024-01-31T09:30:00</CreDtTm>
              <Acct>
                <Id>
                  <IBAN>NG29GTBI0123456789</IBAN>
                </Id>
                <Ccy>NGN</Ccy>
              </Acct>
              <Bal>
                <Tp><CdOrPrtry><Cd>OPBD</Cd></CdOrPrtry></Tp>
                <Amt Ccy="NGN">1000.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Dt><Dt>2024-01-01</Dt></Dt>
              </Bal>
              <Bal>
                <Tp><CdOrPrtry><Cd>CLBD</Cd></CdOrPrtry></Tp>
                <Amt Ccy="NGN">1200.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Dt><Dt>2024-01-31</Dt></Dt>
              </Bal>
              <Ntry>
                <Amt Ccy="NGN">500.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Sts>BOOK</Sts>
                <BookgDt><Dt>2024-01-16</Dt></BookgDt>
                <ValDt><Dt>2024-01-16</Dt></ValDt>
                <NtryRef>REF-001</NtryRef>
                <AddtlNtryInf>Incoming transfer from client</AddtlNtryInf>
              </Ntry>
              <Ntry>
                <Amt Ccy="NGN">200.00</Amt>
                <CdtDbtInd>DBIT</CdtDbtInd>
                <Sts>BOOK</Sts>
                <BookgDt><Dt>2024-01-20</Dt></BookgDt>
                <ValDt><Dt>2024-01-20</Dt></ValDt>
                <NtryRef>REF-002</NtryRef>
                <AddtlNtryInf>Card payment</AddtlNtryInf>
              </Ntry>
              <Ntry>
                <Amt Ccy="NGN">100.00</Amt>
                <CdtDbtInd>DBIT</CdtDbtInd>
                <Sts>BOOK</Sts>
                <BookgDt><Dt>2024-01-25</Dt></BookgDt>
              </Ntry>
            </Stmt>
          </BkToCstmrStmt>
        </Document>
        """;
}
