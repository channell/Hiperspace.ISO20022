# camt.041.001.04-physical
```mermaid
classDiagram
    class ISO20022.Camt041001.FundConfirmedCashForecastReportV04 {
        # MsgId  : ISO20022.Camt041001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Camt041001.Extension1~
        + CnsltdNetCshFcst  : ISO20022.Camt041001.NetCashForecast3
        + FndCshFcstDtls  : global::System.Collections.Generic.List~ISO20022.Camt041001.FundCashForecast7~
        + FndOrSubFndDtls  : global::System.Collections.Generic.List~ISO20022.Camt041001.Fund2~
        + MsgPgntn  : ISO20022.Camt041001.Pagination
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Camt041001.AdditionalReference3~
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Camt041001.AdditionalReference3~
        + PoolRef  : ISO20022.Camt041001.AdditionalReference3
    }
    ISO20022.Camt041001.FundConfirmedCashForecastReportV04 *-- ISO20022.Camt041001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt041001.FundConfirmedCashForecastReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Camt041001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Camt041001.Extension1>||XmlElement()||
|+|CnsltdNetCshFcst|ISO20022.Camt041001.NetCashForecast3||XmlElement()||
|+|FndCshFcstDtls|global::System.Collections.Generic.List<ISO20022.Camt041001.FundCashForecast7>||XmlElement()||
|+|FndOrSubFndDtls|global::System.Collections.Generic.List<ISO20022.Camt041001.Fund2>||XmlElement()||
|+|MsgPgntn|ISO20022.Camt041001.Pagination||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Camt041001.AdditionalReference3>||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Camt041001.AdditionalReference3>||XmlElement()||
|+|PoolRef|ISO20022.Camt041001.AdditionalReference3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(CnsltdNetCshFcst),validList("""FndCshFcstDtls""",FndCshFcstDtls),validElement(FndCshFcstDtls),validList("""FndOrSubFndDtls""",FndOrSubFndDtls),validElement(FndOrSubFndDtls),validElement(MsgPgntn),validList("""RltdRef""",RltdRef),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

