# seev.017.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01 {
        # GblDstrbtnDtls  : ISO20022.Seev017001.GlobalDistributionRequest1
        # CorpActnGnlInf  : ISO20022.Seev017001.CorporateActionInformation1
        # Id  : ISO20022.Seev017001.DocumentIdentification8
    }
    ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01 *-- ISO20022.Seev017001.GlobalDistributionRequest1
    ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01 *-- ISO20022.Seev017001.CorporateActionInformation1
    ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01 *-- ISO20022.Seev017001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GblDstrbtnDtls|ISO20022.Seev017001.GlobalDistributionRequest1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev017001.CorporateActionInformation1||XmlElement()||
|#|Id|ISO20022.Seev017001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GblDstrbtnDtls),validElement(CorpActnGnlInf),validElement(Id))|

