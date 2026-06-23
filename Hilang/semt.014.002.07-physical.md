# semt.014.002.07-physical
```mermaid
classDiagram
    class ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt014002.SupplementaryData1~
        # TxDtls  : ISO20022.Semt014002.IntraPositionDetails64
        # SttlmSts  : ISO20022.Semt014002.SettlementStatus20Choice
        # PrcgSts  : ISO20022.Semt014002.IntraPositionProcessingStatus10Choice
        # TxId  : ISO20022.Semt014002.TransactionIdentifications34
    }
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.SupplementaryData1
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.IntraPositionDetails64
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.SettlementStatus20Choice
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.IntraPositionProcessingStatus10Choice
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.TransactionIdentifications34
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt014002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Semt014002.IntraPositionDetails64||XmlElement()||
|#|SttlmSts|ISO20022.Semt014002.SettlementStatus20Choice||XmlElement()||
|#|PrcgSts|ISO20022.Semt014002.IntraPositionProcessingStatus10Choice||XmlElement()||
|#|TxId|ISO20022.Semt014002.TransactionIdentifications34||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(SttlmSts),validElement(PrcgSts),validElement(TxId))|

