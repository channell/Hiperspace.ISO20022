# auth.064.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth064001.SupplementaryData1~
        # OthrPrfnddRsrcs  : ISO20022.Auth064001.ReportingAssetBreakdown2
        # AvlblFinRsrcsAmt  : ISO20022.Auth064001.AvailableFinancialResourcesAmount2
    }
    ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02 *-- ISO20022.Auth064001.SupplementaryData1
    ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02 *-- ISO20022.Auth064001.ReportingAssetBreakdown2
    ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02 *-- ISO20022.Auth064001.AvailableFinancialResourcesAmount2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth064001.SupplementaryData1>||XmlElement()||
|#|OthrPrfnddRsrcs|ISO20022.Auth064001.ReportingAssetBreakdown2||XmlElement()||
|#|AvlblFinRsrcsAmt|ISO20022.Auth064001.AvailableFinancialResourcesAmount2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrPrfnddRsrcs),validElement(AvlblFinRsrcsAmt))|

