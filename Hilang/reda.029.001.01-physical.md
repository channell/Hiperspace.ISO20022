# reda.029.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda029001.SupplementaryData1~
        # PrcgSts  : ISO20022.Reda029001.ProcessingStatus72Choice
        # FinInstrmId  : ISO20022.Reda029001.SecurityIdentification39
        # MsgHdr  : ISO20022.Reda029001.MessageHeader12
    }
    ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01 *-- ISO20022.Reda029001.SupplementaryData1
    ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01 *-- ISO20022.Reda029001.ProcessingStatus72Choice
    ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01 *-- ISO20022.Reda029001.SecurityIdentification39
    ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01 *-- ISO20022.Reda029001.MessageHeader12
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda029001.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Reda029001.ProcessingStatus72Choice||XmlElement()||
|#|FinInstrmId|ISO20022.Reda029001.SecurityIdentification39||XmlElement()||
|#|MsgHdr|ISO20022.Reda029001.MessageHeader12||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(FinInstrmId),validElement(MsgHdr))|

