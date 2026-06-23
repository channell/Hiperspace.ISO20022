# seev.042.001.13-physical
```mermaid
classDiagram
    class ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev042001.SupplementaryData1~
        # AcctAndStmtDtls  : global::System.Collections.Generic.List~ISO20022.Seev042001.AccountIdentification68~
        # StmtGnlDtls  : ISO20022.Seev042001.Statement72
        # Pgntn  : ISO20022.Seev042001.Pagination1
    }
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.SupplementaryData1
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.AccountIdentification68
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.Statement72
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev042001.CorporateActionInstructionStatementReportV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev042001.SupplementaryData1>||XmlElement()||
|#|AcctAndStmtDtls|global::System.Collections.Generic.List<ISO20022.Seev042001.AccountIdentification68>||XmlElement()||
|#|StmtGnlDtls|ISO20022.Seev042001.Statement72||XmlElement()||
|#|Pgntn|ISO20022.Seev042001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""AcctAndStmtDtls""",AcctAndStmtDtls),validList("""AcctAndStmtDtls""",AcctAndStmtDtls),validElement(AcctAndStmtDtls),validElement(StmtGnlDtls),validElement(Pgntn))|

