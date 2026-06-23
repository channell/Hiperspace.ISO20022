# setr.012.001.05-physical
```mermaid
classDiagram
    class ISO20022.Setr012001.SubscriptionOrderConfirmationV05 {
        # MsgId  : ISO20022.Setr012001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr012001.Extension1~
        + CpyDtls  : ISO20022.Setr012001.CopyInformation5
        + MltplExctnDtls  : ISO20022.Setr012001.SubscriptionMultipleExecution6
        + RltdRef  : ISO20022.Setr012001.AdditionalReference10
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Setr012001.AdditionalReference10~
        + PoolRef  : ISO20022.Setr012001.AdditionalReference11
    }
    ISO20022.Setr012001.SubscriptionOrderConfirmationV05 *-- ISO20022.Setr012001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr012001.SubscriptionOrderConfirmationV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr012001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr012001.Extension1>||XmlElement()||
|+|CpyDtls|ISO20022.Setr012001.CopyInformation5||XmlElement()||
|+|MltplExctnDtls|ISO20022.Setr012001.SubscriptionMultipleExecution6||XmlElement()||
|+|RltdRef|ISO20022.Setr012001.AdditionalReference10||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Setr012001.AdditionalReference10>||XmlElement()||
|+|PoolRef|ISO20022.Setr012001.AdditionalReference11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(CpyDtls),validElement(MltplExctnDtls),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

