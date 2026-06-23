# camt.044.001.03-physical
```mermaid
classDiagram
    class ISO20022.Camt044001.FundConfirmedCashForecastReportCancellationV03 {
        # MsgId  : ISO20022.Camt044001.MessageIdentification1
        + CshFcstRptToBeCanc  : ISO20022.Camt044001.FundConfirmedCashForecastReport3
        + MsgPgntn  : ISO20022.Camt044001.Pagination
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Camt044001.AdditionalReference3~
        + PrvsRef  : ISO20022.Camt044001.AdditionalReference3
        + PoolRef  : ISO20022.Camt044001.AdditionalReference3
    }
    ISO20022.Camt044001.FundConfirmedCashForecastReportCancellationV03 *-- ISO20022.Camt044001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt044001.FundConfirmedCashForecastReportCancellationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Camt044001.MessageIdentification1||XmlElement()||
|+|CshFcstRptToBeCanc|ISO20022.Camt044001.FundConfirmedCashForecastReport3||XmlElement()||
|+|MsgPgntn|ISO20022.Camt044001.Pagination||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Camt044001.AdditionalReference3>||XmlElement()||
|+|PrvsRef|ISO20022.Camt044001.AdditionalReference3||XmlElement()||
|+|PoolRef|ISO20022.Camt044001.AdditionalReference3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshFcstRptToBeCanc),validElement(MsgPgntn),validList("""RltdRef""",RltdRef),validElement(RltdRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgId))|

