# tsin.003.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01 {
        # CxlReqInf  : ISO20022.Tsin003001.CancellationRequestInformation1
        # CxlReqId  : ISO20022.Tsin003001.MessageIdentification1
    }
    ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01 *-- ISO20022.Tsin003001.CancellationRequestInformation1
    ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01 *-- ISO20022.Tsin003001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CxlReqInf|ISO20022.Tsin003001.CancellationRequestInformation1||XmlElement()||
|#|CxlReqId|ISO20022.Tsin003001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlReqInf),validElement(CxlReqId))|

