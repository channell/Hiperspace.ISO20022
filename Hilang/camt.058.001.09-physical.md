# camt.058.001.09-physical
```mermaid
classDiagram
    class ISO20022.Camt058001.GroupHeader117 {
        # MsgId  : String
        + MsgSndr  : ISO20022.Camt058001.Party50Choice
        + CreDtTm  : DateTime
    }
    class ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt058001.SupplementaryData1~
        # CxlRsn  : ISO20022.Camt058001.NotificationCancellationReason2
        # OrgnlNtfctn  : ISO20022.Camt058001.OriginalNotification16
        # GrpHdr  : ISO20022.Camt058001.GroupHeader117
    }
    ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09 *-- ISO20022.Camt058001.SupplementaryData1
    ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09 *-- ISO20022.Camt058001.NotificationCancellationReason2
    ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09 *-- ISO20022.Camt058001.OriginalNotification16
    ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09 --> ISO20022.Camt058001.GroupHeader117
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt058001.GroupHeader117


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|MsgSndr|ISO20022.Camt058001.Party50Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgSndr))|

---

## EntityImpl ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt058001.SupplementaryData1>||XmlElement()||
|#|CxlRsn|ISO20022.Camt058001.NotificationCancellationReason2||XmlElement()||
|#|OrgnlNtfctn|ISO20022.Camt058001.OriginalNotification16||XmlElement()||
|#|GrpHdr|ISO20022.Camt058001.GroupHeader117||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CxlRsn),validElement(OrgnlNtfctn),validElement(GrpHdr))|

