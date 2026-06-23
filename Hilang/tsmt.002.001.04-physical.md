# tsmt.002.001.04-physical
```mermaid
classDiagram
    class ISO20022.Tsmt002001.ActivityReportV04 {
        # Rpt  : global::System.Collections.Generic.List~ISO20022.Tsmt002001.ActivityReportItems3~
        # RltdMsgRef  : ISO20022.Tsmt002001.MessageIdentification1
        # RptId  : ISO20022.Tsmt002001.MessageIdentification1
    }
    ISO20022.Tsmt002001.ActivityReportV04 *-- ISO20022.Tsmt002001.ActivityReportItems3
    ISO20022.Tsmt002001.ActivityReportV04 *-- ISO20022.Tsmt002001.MessageIdentification1
    ISO20022.Tsmt002001.ActivityReportV04 *-- ISO20022.Tsmt002001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt002001.ActivityReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Rpt|global::System.Collections.Generic.List<ISO20022.Tsmt002001.ActivityReportItems3>||XmlElement()||
|#|RltdMsgRef|ISO20022.Tsmt002001.MessageIdentification1||XmlElement()||
|#|RptId|ISO20022.Tsmt002001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rpt""",Rpt),validElement(Rpt),validElement(RltdMsgRef),validElement(RptId))|

