# casr-physical
```mermaid
classDiagram
    class ISO20022.Casr.Document {
        # SttlmRptgInitn  : ISO20022.Casr001001.SettlementReportingInitiationV03
        # SttlmRptgRspn  : ISO20022.Casr002001.SettlementReportingResponseV03
    }
    ISO20022.Casr.Document --> ISO20022.Casr001001.SettlementReportingInitiationV03
    ISO20022.Casr.Document --> ISO20022.Casr002001.SettlementReportingResponseV03
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Casr.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SttlmRptgInitn|ISO20022.Casr001001.SettlementReportingInitiationV03||XmlElement()||
|#|SttlmRptgRspn|ISO20022.Casr002001.SettlementReportingResponseV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmRptgInitn),validElement(SttlmRptgRspn))|

