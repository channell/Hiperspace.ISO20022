# semt.002.002.11-physical
```mermaid
classDiagram
    class ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 {
        # AcctBaseCcyTtlAmts  : ISO20022.Semt002002.TotalValueInPageAndStatement3
        # SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt002002.SubAccountIdentification69~
        # BalForAcct  : global::System.Collections.Generic.List~ISO20022.Semt002002.AggregateBalanceInformation44~
        # IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Semt002002.Intermediary45~
        # BlckChainAdrOrWllt  : ISO20022.Semt002002.BlockChainAddressWallet10
        # SfkpgAcct  : ISO20022.Semt002002.SecuritiesAccount42
        # AcctSvcr  : ISO20022.Semt002002.PartyIdentification157
        # AcctOwnr  : ISO20022.Semt002002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Semt002002.Statement77
        # Pgntn  : ISO20022.Semt002002.Pagination1
    }
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.TotalValueInPageAndStatement3
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.SubAccountIdentification69
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.AggregateBalanceInformation44
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.Intermediary45
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.BlockChainAddressWallet10
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.SecuritiesAccount42
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.PartyIdentification157
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.PartyIdentification156
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.Statement77
    ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11 *-- ISO20022.Semt002002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AcctBaseCcyTtlAmts|ISO20022.Semt002002.TotalValueInPageAndStatement3||XmlElement()||
|#|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt002002.SubAccountIdentification69>||XmlElement()||
|#|BalForAcct|global::System.Collections.Generic.List<ISO20022.Semt002002.AggregateBalanceInformation44>||XmlElement()||
|#|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Semt002002.Intermediary45>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt002002.BlockChainAddressWallet10||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt002002.SecuritiesAccount42||XmlElement()||
|#|AcctSvcr|ISO20022.Semt002002.PartyIdentification157||XmlElement()||
|#|AcctOwnr|ISO20022.Semt002002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt002002.Statement77||XmlElement()||
|#|Pgntn|ISO20022.Semt002002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctBaseCcyTtlAmts),validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""BalForAcct""",BalForAcct),validElement(BalForAcct),validList("""IntrmyInf""",IntrmyInf),validListMax("""IntrmyInf""",IntrmyInf,10),validElement(IntrmyInf),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctSvcr),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

