# camt.081.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt081001.IntraBalanceMovementModificationReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt081001.SupplementaryData1~
        # RptOrErr  : ISO20022.Camt081001.IntraBalanceOrOperationalError12Choice
        # RptGnlDtls  : ISO20022.Camt081001.IntraBalanceReport5
        # Pgntn  : ISO20022.Camt081001.Pagination1
        # Id  : ISO20022.Camt081001.DocumentIdentification51
    }
    ISO20022.Camt081001.IntraBalanceMovementModificationReportV02 *-- ISO20022.Camt081001.SupplementaryData1
    ISO20022.Camt081001.IntraBalanceMovementModificationReportV02 *-- ISO20022.Camt081001.IntraBalanceOrOperationalError12Choice
    ISO20022.Camt081001.IntraBalanceMovementModificationReportV02 *-- ISO20022.Camt081001.IntraBalanceReport5
    ISO20022.Camt081001.IntraBalanceMovementModificationReportV02 *-- ISO20022.Camt081001.Pagination1
    ISO20022.Camt081001.IntraBalanceMovementModificationReportV02 *-- ISO20022.Camt081001.DocumentIdentification51
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt081001.IntraBalanceMovementModificationReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt081001.SupplementaryData1>||XmlElement()||
|#|RptOrErr|ISO20022.Camt081001.IntraBalanceOrOperationalError12Choice||XmlElement()||
|#|RptGnlDtls|ISO20022.Camt081001.IntraBalanceReport5||XmlElement()||
|#|Pgntn|ISO20022.Camt081001.Pagination1||XmlElement()||
|#|Id|ISO20022.Camt081001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RptOrErr),validElement(RptGnlDtls),validElement(Pgntn),validElement(Id))|

