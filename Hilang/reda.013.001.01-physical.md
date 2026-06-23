# reda.013.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda013001.SecurityDeletionRequestV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda013001.SupplementaryData1~
        # FinInstrmId  : ISO20022.Reda013001.SecurityIdentification39
        # MsgHdr  : ISO20022.Reda013001.MessageHeader1
    }
    ISO20022.Reda013001.SecurityDeletionRequestV01 *-- ISO20022.Reda013001.SupplementaryData1
    ISO20022.Reda013001.SecurityDeletionRequestV01 *-- ISO20022.Reda013001.SecurityIdentification39
    ISO20022.Reda013001.SecurityDeletionRequestV01 *-- ISO20022.Reda013001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda013001.SecurityDeletionRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda013001.SupplementaryData1>||XmlElement()||
|#|FinInstrmId|ISO20022.Reda013001.SecurityIdentification39||XmlElement()||
|#|MsgHdr|ISO20022.Reda013001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(FinInstrmId),validElement(MsgHdr))|

