# catp.009.001.03-physical
```mermaid
classDiagram
    class ISO20022.Catp009001.ATMCompletionAcknowledgementV03 {
        # SctyTrlr  : ISO20022.Catp009001.ContentInformationType15
        # ATMCmpltnAck  : ISO20022.Catp009001.ATMCompletionAcknowledgement3
        # PrtctdATMCmpltnAck  : ISO20022.Catp009001.ContentInformationType10
        # Hdr  : ISO20022.Catp009001.Header32
    }
    ISO20022.Catp009001.ATMCompletionAcknowledgementV03 *-- ISO20022.Catp009001.ContentInformationType15
    ISO20022.Catp009001.ATMCompletionAcknowledgementV03 *-- ISO20022.Catp009001.ATMCompletionAcknowledgement3
    ISO20022.Catp009001.ATMCompletionAcknowledgementV03 *-- ISO20022.Catp009001.ContentInformationType10
    ISO20022.Catp009001.ATMCompletionAcknowledgementV03 *-- ISO20022.Catp009001.Header32
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catp009001.ATMCompletionAcknowledgementV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catp009001.ContentInformationType15||XmlElement()||
|#|ATMCmpltnAck|ISO20022.Catp009001.ATMCompletionAcknowledgement3||XmlElement()||
|#|PrtctdATMCmpltnAck|ISO20022.Catp009001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Catp009001.Header32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMCmpltnAck),validElement(PrtctdATMCmpltnAck),validElement(Hdr))|

