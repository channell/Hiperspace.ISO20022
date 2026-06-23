# caaa.006.001.13-physical
```mermaid
classDiagram
    class ISO20022.Caaa006001.AcceptorCancellationResponseV13 {
        # SctyTrlr  : ISO20022.Caaa006001.ContentInformationType37
        # CxlRspn  : ISO20022.Caaa006001.AcceptorCancellationResponse13
        # Hdr  : ISO20022.Caaa006001.Header70
    }
    ISO20022.Caaa006001.AcceptorCancellationResponseV13 *-- ISO20022.Caaa006001.ContentInformationType37
    ISO20022.Caaa006001.AcceptorCancellationResponseV13 *-- ISO20022.Caaa006001.AcceptorCancellationResponse13
    ISO20022.Caaa006001.AcceptorCancellationResponseV13 *-- ISO20022.Caaa006001.Header70
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa006001.AcceptorCancellationResponseV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa006001.ContentInformationType37||XmlElement()||
|#|CxlRspn|ISO20022.Caaa006001.AcceptorCancellationResponse13||XmlElement()||
|#|Hdr|ISO20022.Caaa006001.Header70||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(CxlRspn),validElement(Hdr))|

