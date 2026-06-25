# auth.077.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth077001.FinancialBenchmarkReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth077001.SupplementaryData1~
        # BchmkData  : global::System.Collections.Generic.List~ISO20022.Auth077001.BenchmarkReport1Choice~
    }
    ISO20022.Auth077001.FinancialBenchmarkReportV01 *-- ISO20022.Auth077001.SupplementaryData1
    ISO20022.Auth077001.FinancialBenchmarkReportV01 *-- ISO20022.Auth077001.BenchmarkReport1Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth077001.FinancialBenchmarkReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth077001.SupplementaryData1>||XmlElement()||
|#|BchmkData|global::System.Collections.Generic.List<ISO20022.Auth077001.BenchmarkReport1Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""BchmkData""",BchmkData),validList("""BchmkData""",BchmkData),validElement(BchmkData))|

