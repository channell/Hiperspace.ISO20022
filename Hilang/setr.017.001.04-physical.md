# setr.017.001.04-physical
```mermaid
classDiagram
    class ISO20022.Setr017001.OrderCancellationStatusReportV04 {
        # MsgId  : ISO20022.Setr017001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr017001.Extension1~
        + StsRpt  : ISO20022.Setr017001.Status26Choice
        + Ref  : ISO20022.Setr017001.References61Choice
    }
    ISO20022.Setr017001.OrderCancellationStatusReportV04 *-- ISO20022.Setr017001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr017001.OrderCancellationStatusReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr017001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr017001.Extension1>||XmlElement()||
|+|StsRpt|ISO20022.Setr017001.Status26Choice||XmlElement()||
|+|Ref|ISO20022.Setr017001.References61Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(StsRpt),validElement(Ref),validElement(MsgId))|

