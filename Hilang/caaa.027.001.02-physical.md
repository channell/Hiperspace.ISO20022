# caaa.027.001.02-physical
```mermaid
classDiagram
    class ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02 {
        # SctyTrlr  : ISO20022.Caaa027001.ContentInformationType38
        # Rspn  : ISO20022.Caaa027001.ResponseType11
        # BodyElmt  : global::System.Collections.Generic.List~ISO20022.Caaa027001.AcquirerToAcceptorFileBody2~
        # Hdr  : ISO20022.Caaa027001.Header56
    }
    ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02 *-- ISO20022.Caaa027001.ContentInformationType38
    ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02 *-- ISO20022.Caaa027001.ResponseType11
    ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02 *-- ISO20022.Caaa027001.AcquirerToAcceptorFileBody2
    ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02 *-- ISO20022.Caaa027001.Header56
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa027001.ContentInformationType38||XmlElement()||
|#|Rspn|ISO20022.Caaa027001.ResponseType11||XmlElement()||
|#|BodyElmt|global::System.Collections.Generic.List<ISO20022.Caaa027001.AcquirerToAcceptorFileBody2>||XmlElement()||
|#|Hdr|ISO20022.Caaa027001.Header56||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(Rspn),validList("""BodyElmt""",BodyElmt),validElement(BodyElmt),validElement(Hdr))|

