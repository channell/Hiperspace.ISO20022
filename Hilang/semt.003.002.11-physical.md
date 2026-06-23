# semt.003.002.11-physical
```mermaid
classDiagram
    class ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 {
        # AltrnRptgCcyTtlAmts  : ISO20022.Semt003002.TotalValueInPageAndStatement4
        # AcctBaseCcyTtlAmts  : ISO20022.Semt003002.TotalValueInPageAndStatement4
        # SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt003002.SubAccountIdentification68~
        # BalForAcct  : global::System.Collections.Generic.List~ISO20022.Semt003002.AggregateBalanceInformation43~
        # IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Semt003002.Intermediary45~
        # BlckChainAdrOrWllt  : ISO20022.Semt003002.BlockChainAddressWallet10
        # SfkpgAcct  : ISO20022.Semt003002.SecuritiesAccount42
        # AcctSvcr  : ISO20022.Semt003002.PartyIdentification157
        # AcctOwnr  : ISO20022.Semt003002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Semt003002.Statement76
        # Pgntn  : ISO20022.Semt003002.Pagination1
    }
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.TotalValueInPageAndStatement4
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.TotalValueInPageAndStatement4
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.SubAccountIdentification68
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.AggregateBalanceInformation43
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.Intermediary45
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.BlockChainAddressWallet10
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.SecuritiesAccount42
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.PartyIdentification157
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.PartyIdentification156
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.Statement76
    ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11 *-- ISO20022.Semt003002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AltrnRptgCcyTtlAmts|ISO20022.Semt003002.TotalValueInPageAndStatement4||XmlElement()||
|#|AcctBaseCcyTtlAmts|ISO20022.Semt003002.TotalValueInPageAndStatement4||XmlElement()||
|#|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt003002.SubAccountIdentification68>||XmlElement()||
|#|BalForAcct|global::System.Collections.Generic.List<ISO20022.Semt003002.AggregateBalanceInformation43>||XmlElement()||
|#|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Semt003002.Intermediary45>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt003002.BlockChainAddressWallet10||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt003002.SecuritiesAccount42||XmlElement()||
|#|AcctSvcr|ISO20022.Semt003002.PartyIdentification157||XmlElement()||
|#|AcctOwnr|ISO20022.Semt003002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt003002.Statement76||XmlElement()||
|#|Pgntn|ISO20022.Semt003002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnRptgCcyTtlAmts),validElement(AcctBaseCcyTtlAmts),validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""BalForAcct""",BalForAcct),validElement(BalForAcct),validList("""IntrmyInf""",IntrmyInf),validListMax("""IntrmyInf""",IntrmyInf,10),validElement(IntrmyInf),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctSvcr),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

