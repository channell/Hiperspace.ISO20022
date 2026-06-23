# semt.018.001.14-physical
```mermaid
classDiagram
    class ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 {
        # Txs  : global::System.Collections.Generic.List~ISO20022.Semt018001.Transaction163~
        # Sts  : global::System.Collections.Generic.List~ISO20022.Semt018001.StatusAndReason47~
        # BlckChainAdrOrWllt  : ISO20022.Semt018001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt018001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt018001.PartyIdentification144
        # StmtGnlDtls  : ISO20022.Semt018001.Statement64
        # Pgntn  : ISO20022.Semt018001.Pagination1
    }
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.Transaction163
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.StatusAndReason47
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.BlockChainAddressWallet3
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.SecuritiesAccount19
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.PartyIdentification144
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.Statement64
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt018001.SecuritiesTransactionPendingReportV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Txs|global::System.Collections.Generic.List<ISO20022.Semt018001.Transaction163>||XmlElement()||
|#|Sts|global::System.Collections.Generic.List<ISO20022.Semt018001.StatusAndReason47>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt018001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt018001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt018001.PartyIdentification144||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt018001.Statement64||XmlElement()||
|#|Pgntn|ISO20022.Semt018001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Txs""",Txs),validElement(Txs),validList("""Sts""",Sts),validElement(Sts),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

