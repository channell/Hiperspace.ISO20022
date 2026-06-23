# seev.026.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01 {
        # StgInstrDtls  : ISO20022.Seev026001.CorporateActionStandingInstruction1
        # StgInstrGnlInf  : ISO20022.Seev026001.CorporateActionStandingInstructionGeneralInformation1
        # AgtCAStgInstrReqId  : ISO20022.Seev026001.DocumentIdentification8
        # Id  : ISO20022.Seev026001.DocumentIdentification8
    }
    ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01 *-- ISO20022.Seev026001.CorporateActionStandingInstruction1
    ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01 *-- ISO20022.Seev026001.CorporateActionStandingInstructionGeneralInformation1
    ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01 *-- ISO20022.Seev026001.DocumentIdentification8
    ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01 *-- ISO20022.Seev026001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StgInstrDtls|ISO20022.Seev026001.CorporateActionStandingInstruction1||XmlElement()||
|#|StgInstrGnlInf|ISO20022.Seev026001.CorporateActionStandingInstructionGeneralInformation1||XmlElement()||
|#|AgtCAStgInstrReqId|ISO20022.Seev026001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev026001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StgInstrDtls),validElement(StgInstrGnlInf),validElement(AgtCAStgInstrReqId),validElement(Id))|

