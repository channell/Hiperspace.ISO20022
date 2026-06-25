# auth.050.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth050001.SupplementaryData1~
        # InstrmClssfctn  : global::System.Collections.Generic.List~ISO20022.Auth050001.SecuritiesInstrumentClassification2~
    }
    ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01 *-- ISO20022.Auth050001.SupplementaryData1
    ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01 *-- ISO20022.Auth050001.SecuritiesInstrumentClassification2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth050001.SupplementaryData1>||XmlElement()||
|#|InstrmClssfctn|global::System.Collections.Generic.List<ISO20022.Auth050001.SecuritiesInstrumentClassification2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""InstrmClssfctn""",InstrmClssfctn),validList("""InstrmClssfctn""",InstrmClssfctn),validElement(InstrmClssfctn))|

