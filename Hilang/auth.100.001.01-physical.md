# auth.100.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth100001.SettlementFailsMonthlyReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth100001.SupplementaryData1~
        # DalyData  : global::System.Collections.Generic.List~ISO20022.Auth100001.SettlementFailsDailyData3~
        # MnthlyAggt  : ISO20022.Auth100001.SettlementFailsData3
        # RptHdr  : ISO20022.Auth100001.SettlementFailsReportHeader2
    }
    ISO20022.Auth100001.SettlementFailsMonthlyReportV01 *-- ISO20022.Auth100001.SupplementaryData1
    ISO20022.Auth100001.SettlementFailsMonthlyReportV01 *-- ISO20022.Auth100001.SettlementFailsDailyData3
    ISO20022.Auth100001.SettlementFailsMonthlyReportV01 *-- ISO20022.Auth100001.SettlementFailsData3
    ISO20022.Auth100001.SettlementFailsMonthlyReportV01 *-- ISO20022.Auth100001.SettlementFailsReportHeader2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth100001.SettlementFailsMonthlyReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth100001.SupplementaryData1>||XmlElement()||
|#|DalyData|global::System.Collections.Generic.List<ISO20022.Auth100001.SettlementFailsDailyData3>||XmlElement()||
|#|MnthlyAggt|ISO20022.Auth100001.SettlementFailsData3||XmlElement()||
|#|RptHdr|ISO20022.Auth100001.SettlementFailsReportHeader2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""DalyData""",DalyData),validList("""DalyData""",DalyData),validElement(DalyData),validElement(MnthlyAggt),validElement(RptHdr))|

