# caaa.017.001.12-physical
```mermaid
classDiagram
    class ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12 {
        # SctyTrlr  : ISO20022.Caaa017001.ContentInformationType37
        # CcyConvsRspn  : ISO20022.Caaa017001.AcceptorCurrencyConversionResponse12
        # Hdr  : ISO20022.Caaa017001.Header70
    }
    ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12 *-- ISO20022.Caaa017001.ContentInformationType37
    ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12 *-- ISO20022.Caaa017001.AcceptorCurrencyConversionResponse12
    ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12 *-- ISO20022.Caaa017001.Header70
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa017001.ContentInformationType37||XmlElement()||
|#|CcyConvsRspn|ISO20022.Caaa017001.AcceptorCurrencyConversionResponse12||XmlElement()||
|#|Hdr|ISO20022.Caaa017001.Header70||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(CcyConvsRspn),validElement(Hdr))|

