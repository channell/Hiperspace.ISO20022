# camt.059.001.08-physical
```mermaid
classDiagram
    class ISO20022.Camt059001.GroupHeader121 {
        # MsgId  : String
        + MsgRcpt  : ISO20022.Camt059001.Party50Choice
        + CreDtTm  : DateTime
    }
    class ISO20022.Camt059001.NotificationToReceiveStatusReportV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt059001.SupplementaryData1~
        # OrgnlNtfctnAndSts  : ISO20022.Camt059001.OriginalNotification15
        # GrpHdr  : ISO20022.Camt059001.GroupHeader121
    }
    ISO20022.Camt059001.NotificationToReceiveStatusReportV08 *-- ISO20022.Camt059001.SupplementaryData1
    ISO20022.Camt059001.NotificationToReceiveStatusReportV08 *-- ISO20022.Camt059001.OriginalNotification15
    ISO20022.Camt059001.NotificationToReceiveStatusReportV08 --> ISO20022.Camt059001.GroupHeader121
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt059001.GroupHeader121


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|MsgRcpt|ISO20022.Camt059001.Party50Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgRcpt))|

---

## EntityImpl ISO20022.Camt059001.NotificationToReceiveStatusReportV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt059001.SupplementaryData1>||XmlElement()||
|#|OrgnlNtfctnAndSts|ISO20022.Camt059001.OriginalNotification15||XmlElement()||
|#|GrpHdr|ISO20022.Camt059001.GroupHeader121||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OrgnlNtfctnAndSts),validElement(GrpHdr))|

