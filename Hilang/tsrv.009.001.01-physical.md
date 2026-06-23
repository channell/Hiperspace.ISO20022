# tsrv.009.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01 {
        # DgtlSgntr  : ISO20022.Tsrv009001.PartyAndSignature2
        # AddtlInf  : String
        # UdrtkgAmdmntRspnNtfctnDtls  : ISO20022.Tsrv009001.Amendment9
    }
    ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01 *-- ISO20022.Tsrv009001.PartyAndSignature2
    ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01 *-- ISO20022.Tsrv009001.Amendment9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DgtlSgntr|ISO20022.Tsrv009001.PartyAndSignature2||XmlElement()||
|#|AddtlInf|String||XmlElement()||
|#|UdrtkgAmdmntRspnNtfctnDtls|ISO20022.Tsrv009001.Amendment9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DgtlSgntr),validElement(UdrtkgAmdmntRspnNtfctnDtls))|

