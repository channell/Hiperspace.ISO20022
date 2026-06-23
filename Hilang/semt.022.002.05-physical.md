# semt.022.002.05-physical
```mermaid
classDiagram
    class ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 {
        # StsTrl  : global::System.Collections.Generic.List~ISO20022.Semt022002.StatusTrail11~
        # AcctOwnr  : ISO20022.Semt022002.PartyIdentification156
        # BlckChainAdrOrWllt  : ISO20022.Semt022002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt022002.SecuritiesAccount37
        # TxId  : ISO20022.Semt022002.TransactionIdentifications34
        # QryRef  : String
        # Pgntn  : ISO20022.Semt022002.Pagination1
    }
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.StatusTrail11
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.PartyIdentification156
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.BlockChainAddressWallet7
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.SecuritiesAccount37
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.TransactionIdentifications34
    ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05 *-- ISO20022.Semt022002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StsTrl|global::System.Collections.Generic.List<ISO20022.Semt022002.StatusTrail11>||XmlElement()||
|#|AcctOwnr|ISO20022.Semt022002.PartyIdentification156||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt022002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt022002.SecuritiesAccount37||XmlElement()||
|#|TxId|ISO20022.Semt022002.TransactionIdentifications34||XmlElement()||
|#|QryRef|String||XmlElement()||
|#|Pgntn|ISO20022.Semt022002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""StsTrl""",StsTrl),validElement(StsTrl),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(TxId),validPattern("""QryRef""",QryRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Pgntn))|

