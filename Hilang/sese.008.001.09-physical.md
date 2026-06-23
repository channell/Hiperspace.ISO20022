# sese.008.001.09-physical
```mermaid
classDiagram
    class ISO20022.Sese008001.ReversalOfTransferInConfirmationV09 {
        # MsgId  : ISO20022.Sese008001.MessageIdentification1
        + CpyDtls  : ISO20022.Sese008001.CopyInformation5
        + MktPrctcVrsn  : ISO20022.Sese008001.MarketPracticeVersion1
        + RvslRefs  : global::System.Collections.Generic.List~ISO20022.Sese008001.TransferReference16~
        + Fctn  : String
        + MstrRef  : String
        + RltdRef  : ISO20022.Sese008001.AdditionalReference10
        + PrvsRef  : ISO20022.Sese008001.AdditionalReference10
        + PoolRef  : ISO20022.Sese008001.AdditionalReference11
    }
    ISO20022.Sese008001.ReversalOfTransferInConfirmationV09 *-- ISO20022.Sese008001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese008001.ReversalOfTransferInConfirmationV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Sese008001.MessageIdentification1||XmlElement()||
|+|CpyDtls|ISO20022.Sese008001.CopyInformation5||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Sese008001.MarketPracticeVersion1||XmlElement()||
|+|RvslRefs|global::System.Collections.Generic.List<ISO20022.Sese008001.TransferReference16>||XmlElement()||
|+|Fctn|String||XmlElement()||
|+|MstrRef|String||XmlElement()||
|+|RltdRef|ISO20022.Sese008001.AdditionalReference10||XmlElement()||
|+|PrvsRef|ISO20022.Sese008001.AdditionalReference10||XmlElement()||
|+|PoolRef|ISO20022.Sese008001.AdditionalReference11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CpyDtls),validElement(MktPrctcVrsn),validRequired("""RvslRefs""",RvslRefs),validList("""RvslRefs""",RvslRefs),validElement(RvslRefs),validElement(RltdRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

