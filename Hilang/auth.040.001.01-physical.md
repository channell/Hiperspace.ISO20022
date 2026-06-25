# auth.040.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth040001.SupplementaryData1~
        # EqtyTrnsprncyData  : global::System.Collections.Generic.List~ISO20022.Auth040001.TransparencyDataReport13~
        # RptHdr  : ISO20022.Auth040001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01 *-- ISO20022.Auth040001.SupplementaryData1
    ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01 *-- ISO20022.Auth040001.TransparencyDataReport13
    ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01 *-- ISO20022.Auth040001.SecuritiesMarketReportHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth040001.SupplementaryData1>||XmlElement()||
|#|EqtyTrnsprncyData|global::System.Collections.Generic.List<ISO20022.Auth040001.TransparencyDataReport13>||XmlElement()||
|#|RptHdr|ISO20022.Auth040001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""EqtyTrnsprncyData""",EqtyTrnsprncyData),validList("""EqtyTrnsprncyData""",EqtyTrnsprncyData),validElement(EqtyTrnsprncyData),validElement(RptHdr))|

