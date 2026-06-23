# casp.015.001.07-physical
```mermaid
classDiagram
    class ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07 {
        # SctyTrlr  : ISO20022.Casp015001.ContentInformationType38
        # StsRspn  : ISO20022.Casp015001.MessageStatusResponse9
        # Hdr  : ISO20022.Casp015001.Header41
    }
    ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07 *-- ISO20022.Casp015001.ContentInformationType38
    ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07 *-- ISO20022.Casp015001.MessageStatusResponse9
    ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07 *-- ISO20022.Casp015001.Header41
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Casp015001.ContentInformationType38||XmlElement()||
|#|StsRspn|ISO20022.Casp015001.MessageStatusResponse9||XmlElement()||
|#|Hdr|ISO20022.Casp015001.Header41||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(StsRspn),validElement(Hdr))|

