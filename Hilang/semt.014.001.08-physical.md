# semt.014.001.08-physical
```mermaid
classDiagram
    class ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt014001.SupplementaryData1~
        # TxDtls  : ISO20022.Semt014001.IntraPositionDetails60
        # SttlmSts  : ISO20022.Semt014001.SettlementStatus16Choice
        # PrcgSts  : ISO20022.Semt014001.IntraPositionProcessingStatus9Choice
        # Lkg  : ISO20022.Semt014001.Linkages75
        # TxId  : ISO20022.Semt014001.TransactionIdentifications29
    }
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.SupplementaryData1
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.IntraPositionDetails60
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.SettlementStatus16Choice
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.IntraPositionProcessingStatus9Choice
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.Linkages75
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.TransactionIdentifications29
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt014001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Semt014001.IntraPositionDetails60||XmlElement()||
|#|SttlmSts|ISO20022.Semt014001.SettlementStatus16Choice||XmlElement()||
|#|PrcgSts|ISO20022.Semt014001.IntraPositionProcessingStatus9Choice||XmlElement()||
|#|Lkg|ISO20022.Semt014001.Linkages75||XmlElement()||
|#|TxId|ISO20022.Semt014001.TransactionIdentifications29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(SttlmSts),validElement(PrcgSts),validElement(Lkg),validElement(TxId))|

