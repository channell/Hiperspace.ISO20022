# sese.010.001.07-physical
```mermaid
classDiagram
    class ISO20022.Sese010001.TransferCancellationStatusReportV07 {
        # MsgId  : ISO20022.Sese010001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Sese010001.Extension1~
        + MktPrctcVrsn  : ISO20022.Sese010001.MarketPracticeVersion1
        + StsRpt  : ISO20022.Sese010001.CancellationStatusAndReason5
        + Ref  : ISO20022.Sese010001.References64Choice
        + CtrPtyRef  : ISO20022.Sese010001.AdditionalReference10
    }
    ISO20022.Sese010001.TransferCancellationStatusReportV07 *-- ISO20022.Sese010001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese010001.TransferCancellationStatusReportV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Sese010001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Sese010001.Extension1>||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Sese010001.MarketPracticeVersion1||XmlElement()||
|+|StsRpt|ISO20022.Sese010001.CancellationStatusAndReason5||XmlElement()||
|+|Ref|ISO20022.Sese010001.References64Choice||XmlElement()||
|+|CtrPtyRef|ISO20022.Sese010001.AdditionalReference10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validElement(StsRpt),validElement(Ref),validElement(CtrPtyRef),validElement(MsgId))|

