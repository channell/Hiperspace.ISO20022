# auth.059.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth059001.SupplementaryData1~
        # HpthtclCptlMeasr  : global::System.Collections.Generic.List~ISO20022.Auth059001.HypotheticalCapitalMeasure1~
        # LqdFinRsrcs  : ISO20022.Auth059001.ActiveCurrencyAndAmount
        # TtlCptl  : ISO20022.Auth059001.ActiveCurrencyAndAmount
        # CptlRqrmnts  : ISO20022.Auth059001.CapitalRequirement1
        # IncmStmt  : ISO20022.Auth059001.IncomeStatement2
    }
    ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 *-- ISO20022.Auth059001.SupplementaryData1
    ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 *-- ISO20022.Auth059001.HypotheticalCapitalMeasure1
    ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 *-- ISO20022.Auth059001.ActiveCurrencyAndAmount
    ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 *-- ISO20022.Auth059001.ActiveCurrencyAndAmount
    ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 *-- ISO20022.Auth059001.CapitalRequirement1
    ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02 *-- ISO20022.Auth059001.IncomeStatement2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth059001.SupplementaryData1>||XmlElement()||
|#|HpthtclCptlMeasr|global::System.Collections.Generic.List<ISO20022.Auth059001.HypotheticalCapitalMeasure1>||XmlElement()||
|#|LqdFinRsrcs|ISO20022.Auth059001.ActiveCurrencyAndAmount||XmlElement()||
|#|TtlCptl|ISO20022.Auth059001.ActiveCurrencyAndAmount||XmlElement()||
|#|CptlRqrmnts|ISO20022.Auth059001.CapitalRequirement1||XmlElement()||
|#|IncmStmt|ISO20022.Auth059001.IncomeStatement2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""HpthtclCptlMeasr""",HpthtclCptlMeasr),validList("""HpthtclCptlMeasr""",HpthtclCptlMeasr),validElement(HpthtclCptlMeasr),validElement(LqdFinRsrcs),validElement(TtlCptl),validElement(CptlRqrmnts),validElement(IncmStmt))|

