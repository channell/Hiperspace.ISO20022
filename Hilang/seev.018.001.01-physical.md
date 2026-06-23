# seev.018.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 {
        # IndvMvmntSts  : global::System.Collections.Generic.List~ISO20022.Seev018001.IndividualMovementStatus1~
        # GblMvmntSts  : ISO20022.Seev018001.GlobalDistributionStatus1
        # CorpActnGnlInf  : ISO20022.Seev018001.CorporateActionInformation1
        # AgtCAGblDstrbtnAuthstnReqId  : ISO20022.Seev018001.DocumentIdentification8
        # Id  : ISO20022.Seev018001.DocumentIdentification8
    }
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.IndividualMovementStatus1
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.GlobalDistributionStatus1
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.CorporateActionInformation1
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.DocumentIdentification8
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|IndvMvmntSts|global::System.Collections.Generic.List<ISO20022.Seev018001.IndividualMovementStatus1>||XmlElement()||
|#|GblMvmntSts|ISO20022.Seev018001.GlobalDistributionStatus1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev018001.CorporateActionInformation1||XmlElement()||
|#|AgtCAGblDstrbtnAuthstnReqId|ISO20022.Seev018001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev018001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""IndvMvmntSts""",IndvMvmntSts),validList("""IndvMvmntSts""",IndvMvmntSts),validElement(IndvMvmntSts),validElement(GblMvmntSts),validElement(CorpActnGnlInf),validElement(AgtCAGblDstrbtnAuthstnReqId),validElement(Id),validChoice(IndvMvmntSts,GblMvmntSts,CorpActnGnlInf,AgtCAGblDstrbtnAuthstnReqId,Id))|

