# caaa.016.001.12-physical
```mermaid
classDiagram
    class ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12 {
        # SctyTrlr  : ISO20022.Caaa016001.ContentInformationType37
        # CcyConvsReq  : ISO20022.Caaa016001.AcceptorCurrencyConversionRequest12
        # Hdr  : ISO20022.Caaa016001.Header70
    }
    ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12 *-- ISO20022.Caaa016001.ContentInformationType37
    ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12 *-- ISO20022.Caaa016001.AcceptorCurrencyConversionRequest12
    ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12 *-- ISO20022.Caaa016001.Header70
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa016001.ContentInformationType37||XmlElement()||
|#|CcyConvsReq|ISO20022.Caaa016001.AcceptorCurrencyConversionRequest12||XmlElement()||
|#|Hdr|ISO20022.Caaa016001.Header70||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(CcyConvsReq),validElement(Hdr))|

