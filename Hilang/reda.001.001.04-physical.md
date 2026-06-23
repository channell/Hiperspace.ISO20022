# reda.001.001.04-physical
```mermaid
classDiagram
    class ISO20022.Reda001001.PriceReportV04 {
        # MsgId  : ISO20022.Reda001001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Reda001001.Extension1~
        + PricValtnDtls  : global::System.Collections.Generic.List~ISO20022.Reda001001.PriceValuation4~
        + CxlId  : String
        + Fctn  : String
        + PricRptId  : String
        + MsgPgntn  : ISO20022.Reda001001.Pagination
        + RltdRef  : ISO20022.Reda001001.AdditionalReference3
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Reda001001.AdditionalReference3~
        + PoolRef  : ISO20022.Reda001001.AdditionalReference3
    }
    ISO20022.Reda001001.PriceReportV04 *-- ISO20022.Reda001001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda001001.PriceReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Reda001001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Reda001001.Extension1>||XmlElement()||
|+|PricValtnDtls|global::System.Collections.Generic.List<ISO20022.Reda001001.PriceValuation4>||XmlElement()||
|+|CxlId|String||XmlElement()||
|+|Fctn|String||XmlElement()||
|+|PricRptId|String||XmlElement()||
|+|MsgPgntn|ISO20022.Reda001001.Pagination||XmlElement()||
|+|RltdRef|ISO20022.Reda001001.AdditionalReference3||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Reda001001.AdditionalReference3>||XmlElement()||
|+|PoolRef|ISO20022.Reda001001.AdditionalReference3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validRequired("""PricValtnDtls""",PricValtnDtls),validList("""PricValtnDtls""",PricValtnDtls),validElement(PricValtnDtls),validElement(MsgPgntn),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

