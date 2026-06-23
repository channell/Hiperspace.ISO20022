# semt.018.002.13-physical
```mermaid
classDiagram
    class ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 {
        # Txs  : global::System.Collections.Generic.List~ISO20022.Semt018002.Transaction125~
        # Sts  : global::System.Collections.Generic.List~ISO20022.Semt018002.StatusAndReason45~
        # BlckChainAdrOrWllt  : ISO20022.Semt018002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt018002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt018002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Semt018002.Statement70
        # Pgntn  : ISO20022.Semt018002.Pagination1
    }
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.Transaction125
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.StatusAndReason45
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.BlockChainAddressWallet7
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.SecuritiesAccount30
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.PartyIdentification156
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.Statement70
    ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13 *-- ISO20022.Semt018002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Txs|global::System.Collections.Generic.List<ISO20022.Semt018002.Transaction125>||XmlElement()||
|#|Sts|global::System.Collections.Generic.List<ISO20022.Semt018002.StatusAndReason45>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt018002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt018002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt018002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt018002.Statement70||XmlElement()||
|#|Pgntn|ISO20022.Semt018002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Txs""",Txs),validElement(Txs),validList("""Sts""",Sts),validElement(Sts),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

