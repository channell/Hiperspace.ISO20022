# seev.013.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 {
        # CtctDtls  : ISO20022.Seev013001.ContactPerson1
        # AmddElctnDtls  : ISO20022.Seev013001.CorporateActionElection2
        # OrgnlElctnDtls  : ISO20022.Seev013001.CorporateActionElection1
        # AcctDtls  : ISO20022.Seev013001.SecuritiesAccount7
        # CorpActnGnlInf  : ISO20022.Seev013001.CorporateActionInformation1
        # AgtCAElctnAdvcId  : ISO20022.Seev013001.DocumentIdentification8
        # Id  : ISO20022.Seev013001.DocumentIdentification8
    }
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.ContactPerson1
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.CorporateActionElection2
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.CorporateActionElection1
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.SecuritiesAccount7
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.CorporateActionInformation1
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.DocumentIdentification8
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CtctDtls|ISO20022.Seev013001.ContactPerson1||XmlElement()||
|#|AmddElctnDtls|ISO20022.Seev013001.CorporateActionElection2||XmlElement()||
|#|OrgnlElctnDtls|ISO20022.Seev013001.CorporateActionElection1||XmlElement()||
|#|AcctDtls|ISO20022.Seev013001.SecuritiesAccount7||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev013001.CorporateActionInformation1||XmlElement()||
|#|AgtCAElctnAdvcId|ISO20022.Seev013001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev013001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validElement(AmddElctnDtls),validElement(OrgnlElctnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(AgtCAElctnAdvcId),validElement(Id))|

