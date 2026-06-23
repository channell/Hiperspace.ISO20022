# tsmt.041.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt041001.TransactionReportV03 {
        # RptdItms  : global::System.Collections.Generic.List~ISO20022.Tsmt041001.TransactionReportItems3~
        # RltdMsgRef  : ISO20022.Tsmt041001.MessageIdentification1
        # RptId  : ISO20022.Tsmt041001.MessageIdentification1
    }
    ISO20022.Tsmt041001.TransactionReportV03 *-- ISO20022.Tsmt041001.TransactionReportItems3
    ISO20022.Tsmt041001.TransactionReportV03 *-- ISO20022.Tsmt041001.MessageIdentification1
    ISO20022.Tsmt041001.TransactionReportV03 *-- ISO20022.Tsmt041001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt041001.TransactionReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RptdItms|global::System.Collections.Generic.List<ISO20022.Tsmt041001.TransactionReportItems3>||XmlElement()||
|#|RltdMsgRef|ISO20022.Tsmt041001.MessageIdentification1||XmlElement()||
|#|RptId|ISO20022.Tsmt041001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RptdItms""",RptdItms),validElement(RptdItms),validElement(RltdMsgRef),validElement(RptId))|

