# colr.020.001.01-physical
```mermaid
classDiagram
    class ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr020001.SupplementaryData1~
        # CshMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr020001.CashMovement7~
        # SctiesMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr020001.SecuritiesMovement8~
        # DealTxDt  : ISO20022.Colr020001.CollateralDate2
        # DealTxDtls  : ISO20022.Colr020001.DealTransactionDetails7
        # CollPties  : ISO20022.Colr020001.CollateralParties8
        # GnlParams  : ISO20022.Colr020001.CollateralParameters12
        # CxlPrcgSts  : ISO20022.Colr020001.CancellationStatus30Choice
        # MtchgSts  : ISO20022.Colr020001.MatchingStatus33Choice
        # InstrPrcgSts  : ISO20022.Colr020001.ProcessingStatus82Choice
        # Pgntn  : ISO20022.Colr020001.Pagination1
        # CxlReqRef  : String
        # TxInstrId  : ISO20022.Colr020001.TransactionIdentifications46
    }
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.SupplementaryData1
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CashMovement7
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.SecuritiesMovement8
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CollateralDate2
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.DealTransactionDetails7
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CollateralParties8
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CollateralParameters12
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.CancellationStatus30Choice
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.MatchingStatus33Choice
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.ProcessingStatus82Choice
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.Pagination1
    ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01 *-- ISO20022.Colr020001.TransactionIdentifications46
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr020001.SupplementaryData1>||XmlElement()||
|#|CshMvmnt|global::System.Collections.Generic.List<ISO20022.Colr020001.CashMovement7>||XmlElement()||
|#|SctiesMvmnt|global::System.Collections.Generic.List<ISO20022.Colr020001.SecuritiesMovement8>||XmlElement()||
|#|DealTxDt|ISO20022.Colr020001.CollateralDate2||XmlElement()||
|#|DealTxDtls|ISO20022.Colr020001.DealTransactionDetails7||XmlElement()||
|#|CollPties|ISO20022.Colr020001.CollateralParties8||XmlElement()||
|#|GnlParams|ISO20022.Colr020001.CollateralParameters12||XmlElement()||
|#|CxlPrcgSts|ISO20022.Colr020001.CancellationStatus30Choice||XmlElement()||
|#|MtchgSts|ISO20022.Colr020001.MatchingStatus33Choice||XmlElement()||
|#|InstrPrcgSts|ISO20022.Colr020001.ProcessingStatus82Choice||XmlElement()||
|#|Pgntn|ISO20022.Colr020001.Pagination1||XmlElement()||
|#|CxlReqRef|String||XmlElement()||
|#|TxInstrId|ISO20022.Colr020001.TransactionIdentifications46||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""CshMvmnt""",CshMvmnt),validElement(CshMvmnt),validList("""SctiesMvmnt""",SctiesMvmnt),validElement(SctiesMvmnt),validElement(DealTxDt),validElement(DealTxDtls),validElement(CollPties),validElement(GnlParams),validElement(CxlPrcgSts),validElement(MtchgSts),validElement(InstrPrcgSts),validElement(Pgntn),validElement(TxInstrId))|

