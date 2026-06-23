# semt.022.001.06-physical
```mermaid
classDiagram
    class ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 {
        # StsTrl  : global::System.Collections.Generic.List~ISO20022.Semt022001.StatusTrail12~
        # AcctOwnr  : ISO20022.Semt022001.PartyIdentification144
        # BlckChainAdrOrWllt  : ISO20022.Semt022001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt022001.SecuritiesAccount22
        # TxId  : ISO20022.Semt022001.TransactionIdentifications54
        # QryRef  : String
        # Pgntn  : ISO20022.Semt022001.Pagination1
    }
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.StatusTrail12
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.PartyIdentification144
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.BlockChainAddressWallet3
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.SecuritiesAccount22
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.TransactionIdentifications54
    ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06 *-- ISO20022.Semt022001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt022001.SecuritiesSettlementTransactionAuditTrailReportV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StsTrl|global::System.Collections.Generic.List<ISO20022.Semt022001.StatusTrail12>||XmlElement()||
|#|AcctOwnr|ISO20022.Semt022001.PartyIdentification144||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt022001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt022001.SecuritiesAccount22||XmlElement()||
|#|TxId|ISO20022.Semt022001.TransactionIdentifications54||XmlElement()||
|#|QryRef|String||XmlElement()||
|#|Pgntn|ISO20022.Semt022001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""StsTrl""",StsTrl),validElement(StsTrl),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(TxId),validElement(Pgntn))|

