# setr.058.001.02-physical
```mermaid
classDiagram
    class ISO20022.Setr058001.RequestForOrderConfirmationStatusReportV02 {
        # MsgId  : ISO20022.Setr058001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr058001.Extension1~
        + ReqDtls  : global::System.Collections.Generic.List~ISO20022.Setr058001.MessageAndBusinessReference10~
    }
    ISO20022.Setr058001.RequestForOrderConfirmationStatusReportV02 *-- ISO20022.Setr058001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr058001.RequestForOrderConfirmationStatusReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr058001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr058001.Extension1>||XmlElement()||
|+|ReqDtls|global::System.Collections.Generic.List<ISO20022.Setr058001.MessageAndBusinessReference10>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validRequired("""ReqDtls""",ReqDtls),validList("""ReqDtls""",ReqDtls),validElement(ReqDtls),validElement(MsgId))|

