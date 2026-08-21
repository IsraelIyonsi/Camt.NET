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

    internal const string Camt052 = """
        <?xml version="1.0" encoding="UTF-8"?>
        <Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.052.001.02">
          <BkToCstmrAcctRpt>
            <GrpHdr>
              <MsgId>RPT-2024-001</MsgId>
              <CreDtTm>2024-01-15T11:00:00</CreDtTm>
            </GrpHdr>
            <Rpt>
              <Id>RPT-2024-001</Id>
              <CreDtTm>2024-01-15T11:00:00</CreDtTm>
              <Acct>
                <Id>
                  <IBAN>NG29GTBI0123456789</IBAN>
                </Id>
                <Ccy>NGN</Ccy>
              </Acct>
              <Bal>
                <Tp><CdOrPrtry><Cd>ITBD</Cd></CdOrPrtry></Tp>
                <Amt Ccy="NGN">1500.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Dt><Dt>2024-01-15</Dt></Dt>
              </Bal>
              <Ntry>
                <Amt Ccy="NGN">300.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Sts><Cd>PDNG</Cd></Sts>
                <BookgDt><Dt>2024-01-15</Dt></BookgDt>
                <BkTxCd>
                  <Domn>
                    <Cd>PMNT</Cd>
                    <Fmly>
                      <Cd>RCDT</Cd>
                      <SubFmlyCd>ESCT</SubFmlyCd>
                    </Fmly>
                  </Domn>
                </BkTxCd>
                <NtryRef>RPT-REF-001</NtryRef>
              </Ntry>
            </Rpt>
          </BkToCstmrAcctRpt>
        </Document>
        """;

    internal const string Camt054 = """
        <?xml version="1.0" encoding="UTF-8"?>
        <Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.054.001.02">
          <BkToCstmrDbtCdtNtfctn>
            <GrpHdr>
              <MsgId>NTF-2024-001</MsgId>
              <CreDtTm>2024-01-16T08:00:00</CreDtTm>
            </GrpHdr>
            <Ntfctn>
              <Id>NTF-2024-001</Id>
              <CreDtTm>2024-01-16T08:00:00</CreDtTm>
              <Acct>
                <Id>
                  <IBAN>NG29GTBI0123456789</IBAN>
                </Id>
                <Ccy>NGN</Ccy>
              </Acct>
              <Ntry>
                <Amt Ccy="NGN">750.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Sts><Prtry>SETTLED</Prtry></Sts>
                <BookgDt><Dt>2024-01-16</Dt></BookgDt>
                <ValDt><Dt>2024-01-16</Dt></ValDt>
                <BkTxCd>
                  <Prtry>
                    <Cd>NTRF+00100</Cd>
                    <Issr>GTBank</Issr>
                  </Prtry>
                </BkTxCd>
                <NtryRef>NTF-REF-001</NtryRef>
                <AddtlNtryInf>Instant transfer credit</AddtlNtryInf>
              </Ntry>
            </Ntfctn>
          </BkToCstmrDbtCdtNtfctn>
        </Document>
        """;

    internal const string Camt053WithProprietaryBalance = """
        <?xml version="1.0" encoding="UTF-8"?>
        <Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.053.001.02">
          <BkToCstmrStmt>
            <GrpHdr>
              <MsgId>MSG-2024-002</MsgId>
              <CreDtTm>2024-02-28T09:30:00</CreDtTm>
            </GrpHdr>
            <Stmt>
              <Id>STMT-2024-002</Id>
              <Acct>
                <Id>
                  <IBAN>NG29GTBI0123456789</IBAN>
                </Id>
                <Ccy>NGN</Ccy>
              </Acct>
              <Bal>
                <Tp><CdOrPrtry><Prtry>LEDGER</Prtry></CdOrPrtry></Tp>
                <Amt Ccy="NGN">2500.00</Amt>
                <CdtDbtInd>CRDT</CdtDbtInd>
                <Dt><Dt>2024-02-28</Dt></Dt>
              </Bal>
            </Stmt>
          </BkToCstmrStmt>
        </Document>
        """;
}
