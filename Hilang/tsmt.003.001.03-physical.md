# tsmt.003.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt003001.ActivityReportRequestV03 {
        # RptPrd  : ISO20022.Tsmt003001.DateTimePeriodDetails1
        # NttiesToBeRptd  : global::System.Collections.Generic.List~ISO20022.Tsmt003001.BICIdentification1~
        # ReqId  : ISO20022.Tsmt003001.MessageIdentification1
    }
    ISO20022.Tsmt003001.ActivityReportRequestV03 *-- ISO20022.Tsmt003001.DateTimePeriodDetails1
    ISO20022.Tsmt003001.ActivityReportRequestV03 *-- ISO20022.Tsmt003001.BICIdentification1
    ISO20022.Tsmt003001.ActivityReportRequestV03 *-- ISO20022.Tsmt003001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt003001.ActivityReportRequestV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RptPrd|ISO20022.Tsmt003001.DateTimePeriodDetails1||XmlElement()||
|#|NttiesToBeRptd|global::System.Collections.Generic.List<ISO20022.Tsmt003001.BICIdentification1>||XmlElement()||
|#|ReqId|ISO20022.Tsmt003001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptPrd),validList("""NttiesToBeRptd""",NttiesToBeRptd),validElement(NttiesToBeRptd),validElement(ReqId))|

