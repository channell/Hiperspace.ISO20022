# sese.007.001.09-physical
```mermaid
classDiagram
    class ISO20022.Sese007001.TransferInConfirmationV09 {
        # MsgId  : ISO20022.Sese007001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Sese007001.Extension1~
        + CpyDtls  : ISO20022.Sese007001.CopyInformation5
        + MktPrctcVrsn  : ISO20022.Sese007001.MarketPracticeVersion1
        + SttlmDtls  : ISO20022.Sese007001.DeliverInformation20
        + AcctDtls  : ISO20022.Sese007001.InvestmentAccount71
        + TrfDtls  : global::System.Collections.Generic.List~ISO20022.Sese007001.Transfer37~
        + MstrRef  : String
        + Fctn  : String
        + RltdRef  : ISO20022.Sese007001.AdditionalReference10
        + PrvsRef  : ISO20022.Sese007001.AdditionalReference10
        + PoolRef  : ISO20022.Sese007001.AdditionalReference11
    }
    ISO20022.Sese007001.TransferInConfirmationV09 *-- ISO20022.Sese007001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese007001.TransferInConfirmationV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Sese007001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Sese007001.Extension1>||XmlElement()||
|+|CpyDtls|ISO20022.Sese007001.CopyInformation5||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Sese007001.MarketPracticeVersion1||XmlElement()||
|+|SttlmDtls|ISO20022.Sese007001.DeliverInformation20||XmlElement()||
|+|AcctDtls|ISO20022.Sese007001.InvestmentAccount71||XmlElement()||
|+|TrfDtls|global::System.Collections.Generic.List<ISO20022.Sese007001.Transfer37>||XmlElement()||
|+|MstrRef|String||XmlElement()||
|+|Fctn|String||XmlElement()||
|+|RltdRef|ISO20022.Sese007001.AdditionalReference10||XmlElement()||
|+|PrvsRef|ISO20022.Sese007001.AdditionalReference10||XmlElement()||
|+|PoolRef|ISO20022.Sese007001.AdditionalReference11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(CpyDtls),validElement(MktPrctcVrsn),validElement(SttlmDtls),validElement(AcctDtls),validRequired("""TrfDtls""",TrfDtls),validList("""TrfDtls""",TrfDtls),validElement(TrfDtls),validElement(RltdRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

