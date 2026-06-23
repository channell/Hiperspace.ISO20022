# camt.032.001.05-physical
```mermaid
classDiagram
    class ISO20022.Camt032001.CancelCaseAssignmentV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt032001.SupplementaryData1~
        # Case  : ISO20022.Camt032001.Case6
        # Assgnmt  : ISO20022.Camt032001.CaseAssignment6
    }
    ISO20022.Camt032001.CancelCaseAssignmentV05 *-- ISO20022.Camt032001.SupplementaryData1
    ISO20022.Camt032001.CancelCaseAssignmentV05 *-- ISO20022.Camt032001.Case6
    ISO20022.Camt032001.CancelCaseAssignmentV05 *-- ISO20022.Camt032001.CaseAssignment6
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt032001.CancelCaseAssignmentV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt032001.SupplementaryData1>||XmlElement()||
|#|Case|ISO20022.Camt032001.Case6||XmlElement()||
|#|Assgnmt|ISO20022.Camt032001.CaseAssignment6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Case),validElement(Assgnmt))|

