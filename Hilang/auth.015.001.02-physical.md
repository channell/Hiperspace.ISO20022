# auth.015.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth015001.SupplementaryData1~
        # OvrnghtIndxSwpsRpt  : ISO20022.Auth015001.OvernightIndexSwap4Choice
        # RptHdr  : ISO20022.Auth015001.MoneyMarketReportHeader1
    }
    ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02 *-- ISO20022.Auth015001.SupplementaryData1
    ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02 *-- ISO20022.Auth015001.OvernightIndexSwap4Choice
    ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02 *-- ISO20022.Auth015001.MoneyMarketReportHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth015001.SupplementaryData1>||XmlElement()||
|#|OvrnghtIndxSwpsRpt|ISO20022.Auth015001.OvernightIndexSwap4Choice||XmlElement()||
|#|RptHdr|ISO20022.Auth015001.MoneyMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OvrnghtIndxSwpsRpt),validElement(RptHdr))|

