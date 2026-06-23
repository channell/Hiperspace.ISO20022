# caaa.026.001.02-physical
```mermaid
classDiagram
    class ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02 {
        # SctyTrlr  : ISO20022.Caaa026001.ContentInformationType38
        # BodyElmt  : global::System.Collections.Generic.List~ISO20022.Caaa026001.AcceptorToAcquirerFileBody2~
        # Hdr  : ISO20022.Caaa026001.Header56
    }
    ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02 *-- ISO20022.Caaa026001.ContentInformationType38
    ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02 *-- ISO20022.Caaa026001.AcceptorToAcquirerFileBody2
    ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02 *-- ISO20022.Caaa026001.Header56
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa026001.ContentInformationType38||XmlElement()||
|#|BodyElmt|global::System.Collections.Generic.List<ISO20022.Caaa026001.AcceptorToAcquirerFileBody2>||XmlElement()||
|#|Hdr|ISO20022.Caaa026001.Header56||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validRequired("""BodyElmt""",BodyElmt),validList("""BodyElmt""",BodyElmt),validElement(BodyElmt),validElement(Hdr))|

