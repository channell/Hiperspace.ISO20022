# colr.023.001.01-physical
```mermaid
classDiagram
    class ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr023001.SupplementaryData1~
        # CshMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr023001.CashMovement7~
        # SctiesMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr023001.SecuritiesMovement8~
        # DealTxDt  : ISO20022.Colr023001.CollateralDate2
        # DealTxDtls  : ISO20022.Colr023001.DealTransactionDetails7
        # CollPties  : ISO20022.Colr023001.CollateralParties8
        # GnlParams  : ISO20022.Colr023001.CollateralParameters13
        # CollSts  : ISO20022.Colr023001.CollateralStatus3Choice
        # SttlmSts  : ISO20022.Colr023001.SettlementStatus27Choice
        # AllcnSts  : ISO20022.Colr023001.AllocationStatus1Choice
        # Pgntn  : ISO20022.Colr023001.Pagination1
        # TxInstrId  : ISO20022.Colr023001.TransactionIdentifications46
    }
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.SupplementaryData1
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.CashMovement7
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.SecuritiesMovement8
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.CollateralDate2
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.DealTransactionDetails7
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.CollateralParties8
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.CollateralParameters13
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.CollateralStatus3Choice
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.SettlementStatus27Choice
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.AllocationStatus1Choice
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.Pagination1
    ISO20022.Colr023001.TripartyCollateralStatusAdviceV01 *-- ISO20022.Colr023001.TransactionIdentifications46
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr023001.TripartyCollateralStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr023001.SupplementaryData1>||XmlElement()||
|#|CshMvmnt|global::System.Collections.Generic.List<ISO20022.Colr023001.CashMovement7>||XmlElement()||
|#|SctiesMvmnt|global::System.Collections.Generic.List<ISO20022.Colr023001.SecuritiesMovement8>||XmlElement()||
|#|DealTxDt|ISO20022.Colr023001.CollateralDate2||XmlElement()||
|#|DealTxDtls|ISO20022.Colr023001.DealTransactionDetails7||XmlElement()||
|#|CollPties|ISO20022.Colr023001.CollateralParties8||XmlElement()||
|#|GnlParams|ISO20022.Colr023001.CollateralParameters13||XmlElement()||
|#|CollSts|ISO20022.Colr023001.CollateralStatus3Choice||XmlElement()||
|#|SttlmSts|ISO20022.Colr023001.SettlementStatus27Choice||XmlElement()||
|#|AllcnSts|ISO20022.Colr023001.AllocationStatus1Choice||XmlElement()||
|#|Pgntn|ISO20022.Colr023001.Pagination1||XmlElement()||
|#|TxInstrId|ISO20022.Colr023001.TransactionIdentifications46||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""CshMvmnt""",CshMvmnt),validElement(CshMvmnt),validList("""SctiesMvmnt""",SctiesMvmnt),validElement(SctiesMvmnt),validElement(DealTxDt),validElement(DealTxDtls),validElement(CollPties),validElement(GnlParams),validElement(CollSts),validElement(SttlmSts),validElement(AllcnSts),validElement(Pgntn),validElement(TxInstrId))|

