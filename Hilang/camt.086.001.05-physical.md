# camt.086.001.05-physical
```mermaid
classDiagram
    class ISO20022.Camt086001.BankServicesBillingStatementV05 {
        # BllgStmtGrp  : global::System.Collections.Generic.List~ISO20022.Camt086001.StatementGroup5~
        # RptHdr  : ISO20022.Camt086001.ReportHeader6
    }
    ISO20022.Camt086001.BankServicesBillingStatementV05 *-- ISO20022.Camt086001.StatementGroup5
    ISO20022.Camt086001.BankServicesBillingStatementV05 *-- ISO20022.Camt086001.ReportHeader6
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt086001.BankServicesBillingStatementV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BllgStmtGrp|global::System.Collections.Generic.List<ISO20022.Camt086001.StatementGroup5>||XmlElement()||
|#|RptHdr|ISO20022.Camt086001.ReportHeader6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""BllgStmtGrp""",BllgStmtGrp),validList("""BllgStmtGrp""",BllgStmtGrp),validElement(BllgStmtGrp),validElement(RptHdr))|

