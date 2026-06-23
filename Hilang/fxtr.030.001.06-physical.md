# fxtr.030.001.06-physical
```mermaid
classDiagram
    class ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.SupplementaryData1~
        # MsgPgntn  : ISO20022.Fxtr030001.Pagination1
        # TradDataRpt  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.TradeDataReport2~
        # StsDtls  : ISO20022.Fxtr030001.TradeData45
    }
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.SupplementaryData1
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.Pagination1
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.TradeDataReport2
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.TradeData45
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr030001.SupplementaryData1>||XmlElement()||
|#|MsgPgntn|ISO20022.Fxtr030001.Pagination1||XmlElement()||
|#|TradDataRpt|global::System.Collections.Generic.List<ISO20022.Fxtr030001.TradeDataReport2>||XmlElement()||
|#|StsDtls|ISO20022.Fxtr030001.TradeData45||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(MsgPgntn),validRequired("""TradDataRpt""",TradDataRpt),validList("""TradDataRpt""",TradDataRpt),validElement(TradDataRpt),validElement(StsDtls))|

