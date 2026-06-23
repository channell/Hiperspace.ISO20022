# setr.049.001.02-physical
```mermaid
classDiagram
    class ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 {
        # MsgId  : ISO20022.Setr049001.MessageIdentification1
        + CpyDtls  : ISO20022.Setr049001.CopyInformation4
        + OrdrRefs  : global::System.Collections.Generic.List~ISO20022.Setr049001.InvestmentFundOrder11~
        + MstrRef  : String
        + AmdmntInd  : String
        + RltdRef  : ISO20022.Setr049001.AdditionalReference8
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Setr049001.AdditionalReference8~
        + PoolRef  : ISO20022.Setr049001.AdditionalReference9
    }
    ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02 *-- ISO20022.Setr049001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr049001.MessageIdentification1||XmlElement()||
|+|CpyDtls|ISO20022.Setr049001.CopyInformation4||XmlElement()||
|+|OrdrRefs|global::System.Collections.Generic.List<ISO20022.Setr049001.InvestmentFundOrder11>||XmlElement()||
|+|MstrRef|String||XmlElement()||
|+|AmdmntInd|String||XmlElement()||
|+|RltdRef|ISO20022.Setr049001.AdditionalReference8||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Setr049001.AdditionalReference8>||XmlElement()||
|+|PoolRef|ISO20022.Setr049001.AdditionalReference9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CpyDtls),validRequired("""OrdrRefs""",OrdrRefs),validList("""OrdrRefs""",OrdrRefs),validElement(OrdrRefs),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

