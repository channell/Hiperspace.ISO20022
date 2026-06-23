# semt.019.001.11-physical
```mermaid
classDiagram
    class ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 {
        # AllgmtDtls  : global::System.Collections.Generic.List~ISO20022.Semt019001.SecuritiesTradeDetails141~
        # BlckChainAdrOrWllt  : ISO20022.Semt019001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt019001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt019001.PartyIdentification144
        # StmtGnlDtls  : ISO20022.Semt019001.Statement63
        # Pgntn  : ISO20022.Semt019001.Pagination1
    }
    ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 *-- ISO20022.Semt019001.SecuritiesTradeDetails141
    ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 *-- ISO20022.Semt019001.BlockChainAddressWallet3
    ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 *-- ISO20022.Semt019001.SecuritiesAccount19
    ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 *-- ISO20022.Semt019001.PartyIdentification144
    ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 *-- ISO20022.Semt019001.Statement63
    ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11 *-- ISO20022.Semt019001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt019001.SecuritiesSettlementTransactionAllegementReportV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AllgmtDtls|global::System.Collections.Generic.List<ISO20022.Semt019001.SecuritiesTradeDetails141>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt019001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt019001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt019001.PartyIdentification144||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt019001.Statement63||XmlElement()||
|#|Pgntn|ISO20022.Semt019001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AllgmtDtls""",AllgmtDtls),validElement(AllgmtDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

