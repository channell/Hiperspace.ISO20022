# fxtr.008.001.08-physical
```mermaid
classDiagram
    class ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr008001.SupplementaryData1~
        # RgltryRptg  : ISO20022.Fxtr008001.RegulatoryReporting8
        # TradData  : ISO20022.Fxtr008001.TradeData15
    }
    ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08 *-- ISO20022.Fxtr008001.SupplementaryData1
    ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08 *-- ISO20022.Fxtr008001.RegulatoryReporting8
    ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08 *-- ISO20022.Fxtr008001.TradeData15
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr008001.SupplementaryData1>||XmlElement()||
|#|RgltryRptg|ISO20022.Fxtr008001.RegulatoryReporting8||XmlElement()||
|#|TradData|ISO20022.Fxtr008001.TradeData15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RgltryRptg),validElement(TradData))|

