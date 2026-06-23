# tsin.001.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsin001001.InvoiceFinancingRequestV01 {
        # InvcReqInf  : global::System.Collections.Generic.List~ISO20022.Tsin001001.InvoiceRequestInformation1~
        # ReqGrpInf  : ISO20022.Tsin001001.RequestGroupInformation1
    }
    ISO20022.Tsin001001.InvoiceFinancingRequestV01 *-- ISO20022.Tsin001001.InvoiceRequestInformation1
    ISO20022.Tsin001001.InvoiceFinancingRequestV01 *-- ISO20022.Tsin001001.RequestGroupInformation1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsin001001.InvoiceFinancingRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|InvcReqInf|global::System.Collections.Generic.List<ISO20022.Tsin001001.InvoiceRequestInformation1>||XmlElement()||
|#|ReqGrpInf|ISO20022.Tsin001001.RequestGroupInformation1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""InvcReqInf""",InvcReqInf),validList("""InvcReqInf""",InvcReqInf),validElement(InvcReqInf),validElement(ReqGrpInf))|

