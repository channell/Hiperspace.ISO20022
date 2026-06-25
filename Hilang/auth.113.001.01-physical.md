# auth.113.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth113001.OrderBookReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth113001.SupplementaryData1~
        # OrdrRpt  : global::System.Collections.Generic.List~ISO20022.Auth113001.OrderReport2Choice~
        # RptHdr  : ISO20022.Auth113001.SecuritiesMarketReportHeader3
    }
    ISO20022.Auth113001.OrderBookReportV01 *-- ISO20022.Auth113001.SupplementaryData1
    ISO20022.Auth113001.OrderBookReportV01 *-- ISO20022.Auth113001.OrderReport2Choice
    ISO20022.Auth113001.OrderBookReportV01 *-- ISO20022.Auth113001.SecuritiesMarketReportHeader3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth113001.OrderBookReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth113001.SupplementaryData1>||XmlElement()||
|#|OrdrRpt|global::System.Collections.Generic.List<ISO20022.Auth113001.OrderReport2Choice>||XmlElement()||
|#|RptHdr|ISO20022.Auth113001.SecuritiesMarketReportHeader3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""OrdrRpt""",OrdrRpt),validList("""OrdrRpt""",OrdrRpt),validElement(OrdrRpt),validElement(RptHdr))|

