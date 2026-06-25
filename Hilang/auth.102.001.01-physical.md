# auth.102.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth102001.SupplementaryData1~
        # CxlData  : global::System.Collections.Generic.List~ISO20022.Auth102001.SecuritiesReferenceDataReport7~
        # RptHdr  : ISO20022.Auth102001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01 *-- ISO20022.Auth102001.SupplementaryData1
    ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01 *-- ISO20022.Auth102001.SecuritiesReferenceDataReport7
    ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01 *-- ISO20022.Auth102001.SecuritiesMarketReportHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth102001.SupplementaryData1>||XmlElement()||
|#|CxlData|global::System.Collections.Generic.List<ISO20022.Auth102001.SecuritiesReferenceDataReport7>||XmlElement()||
|#|RptHdr|ISO20022.Auth102001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CxlData""",CxlData),validList("""CxlData""",CxlData),validElement(CxlData),validElement(RptHdr))|

