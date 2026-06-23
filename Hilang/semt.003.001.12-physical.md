# semt.003.001.12-physical
```mermaid
classDiagram
    class ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 {
        # AltrnRptgCcyTtlAmts  : ISO20022.Semt003001.TotalValueInPageAndStatement2
        # AcctBaseCcyTtlAmts  : ISO20022.Semt003001.TotalValueInPageAndStatement2
        # SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt003001.SubAccountIdentification72~
        # BalForAcct  : global::System.Collections.Generic.List~ISO20022.Semt003001.AggregateBalanceInformation45~
        # IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Semt003001.Intermediary44~
        # BlckChainAdrOrWllt  : ISO20022.Semt003001.BlockChainAddressWallet1
        # SfkpgAcct  : ISO20022.Semt003001.SecuritiesAccount26
        # AcctSvcr  : ISO20022.Semt003001.PartyIdentification136
        # AcctOwnr  : ISO20022.Semt003001.PartyIdentification144
        # StmtGnlDtls  : ISO20022.Semt003001.Statement74
        # Pgntn  : ISO20022.Semt003001.Pagination1
    }
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.TotalValueInPageAndStatement2
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.TotalValueInPageAndStatement2
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.SubAccountIdentification72
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.AggregateBalanceInformation45
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.Intermediary44
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.BlockChainAddressWallet1
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.SecuritiesAccount26
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.PartyIdentification136
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.PartyIdentification144
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.Statement74
    ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12 *-- ISO20022.Semt003001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt003001.SecuritiesBalanceAccountingReportV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AltrnRptgCcyTtlAmts|ISO20022.Semt003001.TotalValueInPageAndStatement2||XmlElement()||
|#|AcctBaseCcyTtlAmts|ISO20022.Semt003001.TotalValueInPageAndStatement2||XmlElement()||
|#|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt003001.SubAccountIdentification72>||XmlElement()||
|#|BalForAcct|global::System.Collections.Generic.List<ISO20022.Semt003001.AggregateBalanceInformation45>||XmlElement()||
|#|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Semt003001.Intermediary44>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt003001.BlockChainAddressWallet1||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt003001.SecuritiesAccount26||XmlElement()||
|#|AcctSvcr|ISO20022.Semt003001.PartyIdentification136||XmlElement()||
|#|AcctOwnr|ISO20022.Semt003001.PartyIdentification144||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt003001.Statement74||XmlElement()||
|#|Pgntn|ISO20022.Semt003001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnRptgCcyTtlAmts),validElement(AcctBaseCcyTtlAmts),validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""BalForAcct""",BalForAcct),validElement(BalForAcct),validList("""IntrmyInf""",IntrmyInf),validListMax("""IntrmyInf""",IntrmyInf,10),validElement(IntrmyInf),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctSvcr),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

