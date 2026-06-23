# tsrv.015.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsrv015001.ExtendOrPayResponseV01 {
        # DgtlSgntr  : ISO20022.Tsrv015001.PartyAndSignature2
        # XtndOrPayRspnDtls  : ISO20022.Tsrv015001.ExtendOrPayQuery2
    }
    ISO20022.Tsrv015001.ExtendOrPayResponseV01 *-- ISO20022.Tsrv015001.PartyAndSignature2
    ISO20022.Tsrv015001.ExtendOrPayResponseV01 *-- ISO20022.Tsrv015001.ExtendOrPayQuery2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsrv015001.ExtendOrPayResponseV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DgtlSgntr|ISO20022.Tsrv015001.PartyAndSignature2||XmlElement()||
|#|XtndOrPayRspnDtls|ISO20022.Tsrv015001.ExtendOrPayQuery2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DgtlSgntr),validElement(XtndOrPayRspnDtls))|

