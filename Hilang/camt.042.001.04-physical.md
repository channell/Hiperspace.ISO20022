# camt.042.001.04-physical
```mermaid
classDiagram
    class ISO20022.Camt042001.FundDetailedEstimatedCashForecastReportV04 {
        # MsgId  : ISO20022.Camt042001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Camt042001.Extension1~
        + CnsltdNetCshFcst  : ISO20022.Camt042001.NetCashForecast3
        + EstmtdFndCshFcstDtls  : global::System.Collections.Generic.List~ISO20022.Camt042001.EstimatedFundCashForecast5~
        + FndOrSubFndDtls  : ISO20022.Camt042001.Fund3
        + MsgPgntn  : ISO20022.Camt042001.Pagination
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Camt042001.AdditionalReference3~
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Camt042001.AdditionalReference3~
        + PoolRef  : ISO20022.Camt042001.AdditionalReference3
    }
    ISO20022.Camt042001.FundDetailedEstimatedCashForecastReportV04 *-- ISO20022.Camt042001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt042001.FundDetailedEstimatedCashForecastReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Camt042001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Camt042001.Extension1>||XmlElement()||
|+|CnsltdNetCshFcst|ISO20022.Camt042001.NetCashForecast3||XmlElement()||
|+|EstmtdFndCshFcstDtls|global::System.Collections.Generic.List<ISO20022.Camt042001.EstimatedFundCashForecast5>||XmlElement()||
|+|FndOrSubFndDtls|ISO20022.Camt042001.Fund3||XmlElement()||
|+|MsgPgntn|ISO20022.Camt042001.Pagination||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Camt042001.AdditionalReference3>||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Camt042001.AdditionalReference3>||XmlElement()||
|+|PoolRef|ISO20022.Camt042001.AdditionalReference3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(CnsltdNetCshFcst),validRequired("""EstmtdFndCshFcstDtls""",EstmtdFndCshFcstDtls),validList("""EstmtdFndCshFcstDtls""",EstmtdFndCshFcstDtls),validElement(EstmtdFndCshFcstDtls),validElement(FndOrSubFndDtls),validElement(MsgPgntn),validList("""RltdRef""",RltdRef),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

