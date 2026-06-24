# admi.024.001.01-physical
```mermaid
classDiagram
    class ISO20022.Admi024001.GroupHeader129 {
        # MsgId  : String
        + Rcvr  : ISO20022.Admi024001.Party50Choice
        + Sndr  : ISO20022.Admi024001.Party50Choice
        + CreDtTm  : DateTime
    }
    class ISO20022.Admi024001.NotificationOfCorrespondenceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Admi024001.SupplementaryData1~
        # NtfctnData  : global::System.Collections.Generic.List~ISO20022.Admi024001.CorrespondenceNotification1~
        # GrpHdr  : ISO20022.Admi024001.GroupHeader129
    }
    ISO20022.Admi024001.NotificationOfCorrespondenceV01 *-- ISO20022.Admi024001.SupplementaryData1
    ISO20022.Admi024001.NotificationOfCorrespondenceV01 *-- ISO20022.Admi024001.CorrespondenceNotification1
    ISO20022.Admi024001.NotificationOfCorrespondenceV01 --> ISO20022.Admi024001.GroupHeader129
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Admi024001.GroupHeader129


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|Rcvr|ISO20022.Admi024001.Party50Choice||XmlElement()||
|+|Sndr|ISO20022.Admi024001.Party50Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rcvr),validElement(Sndr))|

---

## EntityImpl ISO20022.Admi024001.NotificationOfCorrespondenceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Admi024001.SupplementaryData1>||XmlElement()||
|#|NtfctnData|global::System.Collections.Generic.List<ISO20022.Admi024001.CorrespondenceNotification1>||XmlElement()||
|#|GrpHdr|ISO20022.Admi024001.GroupHeader129||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NtfctnData""",NtfctnData),validList("""NtfctnData""",NtfctnData),validElement(NtfctnData),validElement(GrpHdr))|

