# seev.023.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev023001.AgentCAInformationAdviceV01 {
        # CtctDtls  : ISO20022.Seev023001.ContactPerson1
        # CorpActnAddtlInf  : ISO20022.Seev023001.CorporateActionAdditionalInformation1
        # AcctDtls  : ISO20022.Seev023001.SecuritiesAccount7
        # CorpActnGnlInf  : ISO20022.Seev023001.CorporateActionInformation1
        # AgtCAElctnAdvcId  : ISO20022.Seev023001.DocumentIdentification8
        # Id  : ISO20022.Seev023001.DocumentIdentification8
    }
    ISO20022.Seev023001.AgentCAInformationAdviceV01 *-- ISO20022.Seev023001.ContactPerson1
    ISO20022.Seev023001.AgentCAInformationAdviceV01 *-- ISO20022.Seev023001.CorporateActionAdditionalInformation1
    ISO20022.Seev023001.AgentCAInformationAdviceV01 *-- ISO20022.Seev023001.SecuritiesAccount7
    ISO20022.Seev023001.AgentCAInformationAdviceV01 *-- ISO20022.Seev023001.CorporateActionInformation1
    ISO20022.Seev023001.AgentCAInformationAdviceV01 *-- ISO20022.Seev023001.DocumentIdentification8
    ISO20022.Seev023001.AgentCAInformationAdviceV01 *-- ISO20022.Seev023001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev023001.AgentCAInformationAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CtctDtls|ISO20022.Seev023001.ContactPerson1||XmlElement()||
|#|CorpActnAddtlInf|ISO20022.Seev023001.CorporateActionAdditionalInformation1||XmlElement()||
|#|AcctDtls|ISO20022.Seev023001.SecuritiesAccount7||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev023001.CorporateActionInformation1||XmlElement()||
|#|AgtCAElctnAdvcId|ISO20022.Seev023001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev023001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validElement(CorpActnAddtlInf),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(AgtCAElctnAdvcId),validElement(Id))|

