# cafr-physical
```mermaid
classDiagram
    class ISO20022.Cafr.Document {
        # FrdRptgInitn  : ISO20022.Cafr001001.FraudReportingInitiationV03
        # FrdRptgRspn  : ISO20022.Cafr002001.FraudReportingResponseV03
        # FrdDspstnInitn  : ISO20022.Cafr003001.FraudDispositionInitiationV03
        # FrdDspstnRspn  : ISO20022.Cafr004001.FraudDispositionResponseV03
    }
    ISO20022.Cafr.Document --> ISO20022.Cafr001001.FraudReportingInitiationV03
    ISO20022.Cafr.Document --> ISO20022.Cafr002001.FraudReportingResponseV03
    ISO20022.Cafr.Document --> ISO20022.Cafr003001.FraudDispositionInitiationV03
    ISO20022.Cafr.Document --> ISO20022.Cafr004001.FraudDispositionResponseV03
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cafr.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FrdRptgInitn|ISO20022.Cafr001001.FraudReportingInitiationV03||XmlElement()||
|#|FrdRptgRspn|ISO20022.Cafr002001.FraudReportingResponseV03||XmlElement()||
|#|FrdDspstnInitn|ISO20022.Cafr003001.FraudDispositionInitiationV03||XmlElement()||
|#|FrdDspstnRspn|ISO20022.Cafr004001.FraudDispositionResponseV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrdRptgInitn),validElement(FrdRptgRspn),validElement(FrdDspstnInitn),validElement(FrdDspstnRspn))|

