# catp.015.001.02-physical
```mermaid
classDiagram
    class ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02 {
        # SctyTrlr  : ISO20022.Catp015001.ContentInformationType15
        # ATMDpstCmpltnAck  : ISO20022.Catp015001.ATMDepositCompletionAcknowledgement2
        # PrtctdATMDpstCmpltnAck  : ISO20022.Catp015001.ContentInformationType10
        # Hdr  : ISO20022.Catp015001.Header32
    }
    ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02 *-- ISO20022.Catp015001.ContentInformationType15
    ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02 *-- ISO20022.Catp015001.ATMDepositCompletionAcknowledgement2
    ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02 *-- ISO20022.Catp015001.ContentInformationType10
    ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02 *-- ISO20022.Catp015001.Header32
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catp015001.ContentInformationType15||XmlElement()||
|#|ATMDpstCmpltnAck|ISO20022.Catp015001.ATMDepositCompletionAcknowledgement2||XmlElement()||
|#|PrtctdATMDpstCmpltnAck|ISO20022.Catp015001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Catp015001.Header32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMDpstCmpltnAck),validElement(PrtctdATMDpstCmpltnAck),validElement(Hdr))|

