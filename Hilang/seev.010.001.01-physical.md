# seev.010.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev010001.AgentCANotificationCancellationRequestV01 {
        # CorpActnNtfctnDtls  : ISO20022.Seev010001.CorporateActionNotificationAdvice1
        # CorpActnGnlInf  : ISO20022.Seev010001.CorporateActionInformation2
        # NtfctnCxlTpAndLkg  : ISO20022.Seev010001.NotificationCancellation1
        # Id  : ISO20022.Seev010001.DocumentIdentification8
    }
    ISO20022.Seev010001.AgentCANotificationCancellationRequestV01 *-- ISO20022.Seev010001.CorporateActionNotificationAdvice1
    ISO20022.Seev010001.AgentCANotificationCancellationRequestV01 *-- ISO20022.Seev010001.CorporateActionInformation2
    ISO20022.Seev010001.AgentCANotificationCancellationRequestV01 *-- ISO20022.Seev010001.NotificationCancellation1
    ISO20022.Seev010001.AgentCANotificationCancellationRequestV01 *-- ISO20022.Seev010001.DocumentIdentification8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev010001.AgentCANotificationCancellationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CorpActnNtfctnDtls|ISO20022.Seev010001.CorporateActionNotificationAdvice1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev010001.CorporateActionInformation2||XmlElement()||
|#|NtfctnCxlTpAndLkg|ISO20022.Seev010001.NotificationCancellation1||XmlElement()||
|#|Id|ISO20022.Seev010001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnNtfctnDtls),validElement(CorpActnGnlInf),validElement(NtfctnCxlTpAndLkg),validElement(Id))|

