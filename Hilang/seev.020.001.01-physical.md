# seev.020.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 {
        # MvmntDtls  : ISO20022.Seev020001.MovementInstruction1
        # CorpActnGnlInf  : ISO20022.Seev020001.CorporateActionInformation1
        # AgtCAMvmntInstrId  : ISO20022.Seev020001.DocumentIdentification8
        # Id  : ISO20022.Seev020001.DocumentIdentification8
    }
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.MovementInstruction1
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.CorporateActionInformation1
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.DocumentIdentification8
    ISO20022.Seev020001.AgentCAMovementCancellationRequestV01 *-- ISO20022.Seev020001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev020001.AgentCAMovementCancellationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MvmntDtls|ISO20022.Seev020001.MovementInstruction1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev020001.CorporateActionInformation1||XmlElement()||
|#|AgtCAMvmntInstrId|ISO20022.Seev020001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev020001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MvmntDtls),validElement(CorpActnGnlInf),validElement(AgtCAMvmntInstrId),validElement(Id))|

