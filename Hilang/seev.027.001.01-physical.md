# seev.027.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 {
        # StgInstrCxlReqSts  : ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice
        # StgInstrReqSts  : ISO20022.Seev027001.StandingInstructionStatus1Choice
        # StgInstrGnlInf  : ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1
        # AgtCAStgInstrCxlReqId  : ISO20022.Seev027001.DocumentIdentification8
        # AgtCAStgInstrReqId  : ISO20022.Seev027001.DocumentIdentification8
        # Id  : ISO20022.Seev027001.DocumentIdentification8
    }
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.StandingInstructionStatus1Choice
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.DocumentIdentification8
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.DocumentIdentification8
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StgInstrCxlReqSts|ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice||XmlElement()||
|#|StgInstrReqSts|ISO20022.Seev027001.StandingInstructionStatus1Choice||XmlElement()||
|#|StgInstrGnlInf|ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1||XmlElement()||
|#|AgtCAStgInstrCxlReqId|ISO20022.Seev027001.DocumentIdentification8||XmlElement()||
|#|AgtCAStgInstrReqId|ISO20022.Seev027001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev027001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StgInstrCxlReqSts),validElement(StgInstrReqSts),validElement(StgInstrGnlInf),validElement(AgtCAStgInstrCxlReqId),validElement(AgtCAStgInstrReqId),validElement(Id),validChoice(StgInstrCxlReqSts,StgInstrReqSts,StgInstrGnlInf,AgtCAStgInstrCxlReqId,AgtCAStgInstrReqId,Id))|

