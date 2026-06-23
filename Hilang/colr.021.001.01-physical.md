# colr.021.001.01-physical
```mermaid
classDiagram
    class ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr021001.SupplementaryData1~
        # CshMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr021001.CashMovement5~
        # SctiesMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr021001.SecuritiesMovement7~
        # DealTxDt  : ISO20022.Colr021001.CollateralDate2
        # DealTxDtls  : ISO20022.Colr021001.DealTransactionDetails6
        # CollPties  : ISO20022.Colr021001.CollateralParties8
        # GnlParams  : ISO20022.Colr021001.CollateralParameters11
        # Pgntn  : ISO20022.Colr021001.Pagination1
        # TxInstrId  : ISO20022.Colr021001.TransactionIdentifications44
    }
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.SupplementaryData1
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.CashMovement5
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.SecuritiesMovement7
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.CollateralDate2
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.DealTransactionDetails6
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.CollateralParties8
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.CollateralParameters11
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.Pagination1
    ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01 *-- ISO20022.Colr021001.TransactionIdentifications44
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr021001.SupplementaryData1>||XmlElement()||
|#|CshMvmnt|global::System.Collections.Generic.List<ISO20022.Colr021001.CashMovement5>||XmlElement()||
|#|SctiesMvmnt|global::System.Collections.Generic.List<ISO20022.Colr021001.SecuritiesMovement7>||XmlElement()||
|#|DealTxDt|ISO20022.Colr021001.CollateralDate2||XmlElement()||
|#|DealTxDtls|ISO20022.Colr021001.DealTransactionDetails6||XmlElement()||
|#|CollPties|ISO20022.Colr021001.CollateralParties8||XmlElement()||
|#|GnlParams|ISO20022.Colr021001.CollateralParameters11||XmlElement()||
|#|Pgntn|ISO20022.Colr021001.Pagination1||XmlElement()||
|#|TxInstrId|ISO20022.Colr021001.TransactionIdentifications44||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""CshMvmnt""",CshMvmnt),validElement(CshMvmnt),validList("""SctiesMvmnt""",SctiesMvmnt),validElement(SctiesMvmnt),validElement(DealTxDt),validElement(DealTxDtls),validElement(CollPties),validElement(GnlParams),validElement(Pgntn),validElement(TxInstrId))|

