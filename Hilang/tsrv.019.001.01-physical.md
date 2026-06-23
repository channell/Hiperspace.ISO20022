# tsrv.019.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsrv019001.UndertakingStatusReportV01 {
        # DgtlSgntr  : ISO20022.Tsrv019001.PartyAndSignature2
        # UdrtkgStsRptDtls  : ISO20022.Tsrv019001.UndertakingStatusAdvice1
    }
    ISO20022.Tsrv019001.UndertakingStatusReportV01 *-- ISO20022.Tsrv019001.PartyAndSignature2
    ISO20022.Tsrv019001.UndertakingStatusReportV01 *-- ISO20022.Tsrv019001.UndertakingStatusAdvice1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsrv019001.UndertakingStatusReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DgtlSgntr|ISO20022.Tsrv019001.PartyAndSignature2||XmlElement()||
|#|UdrtkgStsRptDtls|ISO20022.Tsrv019001.UndertakingStatusAdvice1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DgtlSgntr),validElement(UdrtkgStsRptDtls))|

