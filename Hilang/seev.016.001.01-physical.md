# seev.016.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01 {
        # CorpActnDstrbtnDtls  : ISO20022.Seev016001.EntitlementAdvice1
        # CorpActnGnlInf  : ISO20022.Seev016001.CorporateActionInformation1
        # Id  : ISO20022.Seev016001.DocumentIdentification8
    }
    ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01 *-- ISO20022.Seev016001.EntitlementAdvice1
    ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01 *-- ISO20022.Seev016001.CorporateActionInformation1
    ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01 *-- ISO20022.Seev016001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CorpActnDstrbtnDtls|ISO20022.Seev016001.EntitlementAdvice1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev016001.CorporateActionInformation1||XmlElement()||
|#|Id|ISO20022.Seev016001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnDstrbtnDtls),validElement(CorpActnGnlInf),validElement(Id))|

