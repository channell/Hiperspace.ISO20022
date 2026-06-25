# auth.016.001.03-physical
```mermaid
classDiagram
    class ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth016001.SupplementaryData1~
        # Tx  : global::System.Collections.Generic.List~ISO20022.Auth016001.ReportingTransactionType3Choice~
    }
    ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03 *-- ISO20022.Auth016001.SupplementaryData1
    ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03 *-- ISO20022.Auth016001.ReportingTransactionType3Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth016001.SupplementaryData1>||XmlElement()||
|#|Tx|global::System.Collections.Generic.List<ISO20022.Auth016001.ReportingTransactionType3Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Tx""",Tx),validList("""Tx""",Tx),validElement(Tx))|

