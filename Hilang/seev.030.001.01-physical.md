# seev.030.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 {
        # DeactvtnCxlReqSts  : ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice
        # DeactvtnInstrSts  : global::System.Collections.Generic.List~ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1~
        # CorpActnGnlInf  : ISO20022.Seev030001.CorporateActionInformation1
        # AgtCADeactvtnCxlReqId  : ISO20022.Seev030001.DocumentIdentification8
        # AgtCADeactvtnInstrId  : ISO20022.Seev030001.DocumentIdentification8
        # Id  : ISO20022.Seev030001.DocumentIdentification8
    }
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.CorporateActionInformation1
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.DocumentIdentification8
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.DocumentIdentification8
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DeactvtnCxlReqSts|ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice||XmlElement()||
|#|DeactvtnInstrSts|global::System.Collections.Generic.List<ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev030001.CorporateActionInformation1||XmlElement()||
|#|AgtCADeactvtnCxlReqId|ISO20022.Seev030001.DocumentIdentification8||XmlElement()||
|#|AgtCADeactvtnInstrId|ISO20022.Seev030001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev030001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DeactvtnCxlReqSts),validRequired("""DeactvtnInstrSts""",DeactvtnInstrSts),validList("""DeactvtnInstrSts""",DeactvtnInstrSts),validElement(DeactvtnInstrSts),validElement(CorpActnGnlInf),validElement(AgtCADeactvtnCxlReqId),validElement(AgtCADeactvtnInstrId),validElement(Id),validChoice(DeactvtnCxlReqSts,DeactvtnInstrSts,CorpActnGnlInf,AgtCADeactvtnCxlReqId,AgtCADeactvtnInstrId,Id))|

