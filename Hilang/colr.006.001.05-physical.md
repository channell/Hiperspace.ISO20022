# colr.006.001.05-physical
```mermaid
classDiagram
    class ISO20022.Colr006001.CollateralManagementCancellationStatusV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr006001.SupplementaryData1~
        # CxlSts  : ISO20022.Colr006001.CollateralCancellationStatus2
        # Oblgtn  : ISO20022.Colr006001.Obligation9
        # Ref  : ISO20022.Colr006001.Reference16
        # TxId  : String
    }
    ISO20022.Colr006001.CollateralManagementCancellationStatusV05 *-- ISO20022.Colr006001.SupplementaryData1
    ISO20022.Colr006001.CollateralManagementCancellationStatusV05 *-- ISO20022.Colr006001.CollateralCancellationStatus2
    ISO20022.Colr006001.CollateralManagementCancellationStatusV05 *-- ISO20022.Colr006001.Obligation9
    ISO20022.Colr006001.CollateralManagementCancellationStatusV05 *-- ISO20022.Colr006001.Reference16
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr006001.CollateralManagementCancellationStatusV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr006001.SupplementaryData1>||XmlElement()||
|#|CxlSts|ISO20022.Colr006001.CollateralCancellationStatus2||XmlElement()||
|#|Oblgtn|ISO20022.Colr006001.Obligation9||XmlElement()||
|#|Ref|ISO20022.Colr006001.Reference16||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CxlSts),validElement(Oblgtn),validElement(Ref))|

