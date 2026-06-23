# caaa.009.001.13-physical
```mermaid
classDiagram
    class ISO20022.Caaa009001.AcceptorReconciliationRequestV13 {
        # SctyTrlr  : ISO20022.Caaa009001.ContentInformationType37
        # RcncltnReq  : ISO20022.Caaa009001.AcceptorReconciliationRequest13
        # Hdr  : ISO20022.Caaa009001.Header70
    }
    ISO20022.Caaa009001.AcceptorReconciliationRequestV13 *-- ISO20022.Caaa009001.ContentInformationType37
    ISO20022.Caaa009001.AcceptorReconciliationRequestV13 *-- ISO20022.Caaa009001.AcceptorReconciliationRequest13
    ISO20022.Caaa009001.AcceptorReconciliationRequestV13 *-- ISO20022.Caaa009001.Header70
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa009001.AcceptorReconciliationRequestV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa009001.ContentInformationType37||XmlElement()||
|#|RcncltnReq|ISO20022.Caaa009001.AcceptorReconciliationRequest13||XmlElement()||
|#|Hdr|ISO20022.Caaa009001.Header70||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(RcncltnReq),validElement(Hdr))|

