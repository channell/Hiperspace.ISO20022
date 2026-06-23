# setr.009.001.04-physical
```mermaid
classDiagram
    class ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 {
        # MsgId  : ISO20022.Setr009001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr009001.Extension1~
        + CpyDtls  : ISO20022.Setr009001.CopyInformation4
        + BlkExctnDtls  : ISO20022.Setr009001.SubscriptionBulkExecution4
        + RltdRef  : ISO20022.Setr009001.AdditionalReference8
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Setr009001.AdditionalReference8~
        + PoolRef  : ISO20022.Setr009001.AdditionalReference9
    }
    ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04 *-- ISO20022.Setr009001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr009001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr009001.Extension1>||XmlElement()||
|+|CpyDtls|ISO20022.Setr009001.CopyInformation4||XmlElement()||
|+|BlkExctnDtls|ISO20022.Setr009001.SubscriptionBulkExecution4||XmlElement()||
|+|RltdRef|ISO20022.Setr009001.AdditionalReference8||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Setr009001.AdditionalReference8>||XmlElement()||
|+|PoolRef|ISO20022.Setr009001.AdditionalReference9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(CpyDtls),validElement(BlkExctnDtls),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

