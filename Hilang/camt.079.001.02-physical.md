# camt.079.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02 {
        # RptOrErr  : ISO20022.Camt079001.IntraBalanceOrOperationalError11Choice
        # RptGnlDtls  : ISO20022.Camt079001.MovementReport1
        # Pgntn  : ISO20022.Camt079001.Pagination1
        # Id  : ISO20022.Camt079001.DocumentIdentification51
    }
    ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02 *-- ISO20022.Camt079001.IntraBalanceOrOperationalError11Choice
    ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02 *-- ISO20022.Camt079001.MovementReport1
    ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02 *-- ISO20022.Camt079001.Pagination1
    ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02 *-- ISO20022.Camt079001.DocumentIdentification51
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RptOrErr|ISO20022.Camt079001.IntraBalanceOrOperationalError11Choice||XmlElement()||
|#|RptGnlDtls|ISO20022.Camt079001.MovementReport1||XmlElement()||
|#|Pgntn|ISO20022.Camt079001.Pagination1||XmlElement()||
|#|Id|ISO20022.Camt079001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptOrErr),validElement(RptGnlDtls),validElement(Pgntn),validElement(Id))|

