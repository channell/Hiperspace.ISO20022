# colr.015.001.05-physical
```mermaid
classDiagram
    class ISO20022.Colr015001.InterestPaymentStatementV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr015001.SupplementaryData1~
        # IntrstStmt  : ISO20022.Colr015001.InterestStatement5
        # Pgntn  : ISO20022.Colr015001.Pagination1
        # StmtParams  : ISO20022.Colr015001.Statement85
        # Oblgtn  : ISO20022.Colr015001.Obligation9
        # Agrmt  : ISO20022.Colr015001.Agreement4
        # TxId  : String
    }
    ISO20022.Colr015001.InterestPaymentStatementV05 *-- ISO20022.Colr015001.SupplementaryData1
    ISO20022.Colr015001.InterestPaymentStatementV05 *-- ISO20022.Colr015001.InterestStatement5
    ISO20022.Colr015001.InterestPaymentStatementV05 *-- ISO20022.Colr015001.Pagination1
    ISO20022.Colr015001.InterestPaymentStatementV05 *-- ISO20022.Colr015001.Statement85
    ISO20022.Colr015001.InterestPaymentStatementV05 *-- ISO20022.Colr015001.Obligation9
    ISO20022.Colr015001.InterestPaymentStatementV05 *-- ISO20022.Colr015001.Agreement4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr015001.InterestPaymentStatementV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr015001.SupplementaryData1>||XmlElement()||
|#|IntrstStmt|ISO20022.Colr015001.InterestStatement5||XmlElement()||
|#|Pgntn|ISO20022.Colr015001.Pagination1||XmlElement()||
|#|StmtParams|ISO20022.Colr015001.Statement85||XmlElement()||
|#|Oblgtn|ISO20022.Colr015001.Obligation9||XmlElement()||
|#|Agrmt|ISO20022.Colr015001.Agreement4||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(IntrstStmt),validElement(Pgntn),validElement(StmtParams),validElement(Oblgtn),validElement(Agrmt))|

