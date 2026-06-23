# colr.011.001.05-physical
```mermaid
classDiagram
    class ISO20022.Colr011001.CollateralSubstitutionResponseV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr011001.SupplementaryData1~
        # SbstitnRspn  : ISO20022.Colr011001.SubstitutionResponse2
        # Agrmt  : ISO20022.Colr011001.Agreement4
        # Oblgtn  : ISO20022.Colr011001.Obligation9
        # TxId  : String
    }
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.SupplementaryData1
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.SubstitutionResponse2
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.Agreement4
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.Obligation9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr011001.CollateralSubstitutionResponseV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr011001.SupplementaryData1>||XmlElement()||
|#|SbstitnRspn|ISO20022.Colr011001.SubstitutionResponse2||XmlElement()||
|#|Agrmt|ISO20022.Colr011001.Agreement4||XmlElement()||
|#|Oblgtn|ISO20022.Colr011001.Obligation9||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(SbstitnRspn),validElement(Agrmt),validElement(Oblgtn))|

