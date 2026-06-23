# colr.005.001.06-physical
```mermaid
classDiagram
    class ISO20022.Colr005001.CollateralManagementCancellationRequestV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr005001.SupplementaryData1~
        # CxlRsn  : ISO20022.Colr005001.CollateralCancellationReason1
        # Oblgtn  : ISO20022.Colr005001.Obligation8
        # Ref  : ISO20022.Colr005001.Reference3Choice
    }
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.SupplementaryData1
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.CollateralCancellationReason1
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.Obligation8
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.Reference3Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr005001.CollateralManagementCancellationRequestV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr005001.SupplementaryData1>||XmlElement()||
|#|CxlRsn|ISO20022.Colr005001.CollateralCancellationReason1||XmlElement()||
|#|Oblgtn|ISO20022.Colr005001.Obligation8||XmlElement()||
|#|Ref|ISO20022.Colr005001.Reference3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CxlRsn),validElement(Oblgtn),validElement(Ref))|

