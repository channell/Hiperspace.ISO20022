# camt.011.001.08-physical
```mermaid
classDiagram
    class ISO20022.Camt011001.ModifyLimitV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt011001.SupplementaryData1~
        # LmtDtls  : global::System.Collections.Generic.List~ISO20022.Camt011001.LimitStructure5~
        # MsgHdr  : ISO20022.Camt011001.MessageHeader1
    }
    ISO20022.Camt011001.ModifyLimitV08 *-- ISO20022.Camt011001.SupplementaryData1
    ISO20022.Camt011001.ModifyLimitV08 *-- ISO20022.Camt011001.LimitStructure5
    ISO20022.Camt011001.ModifyLimitV08 *-- ISO20022.Camt011001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt011001.ModifyLimitV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt011001.SupplementaryData1>||XmlElement()||
|#|LmtDtls|global::System.Collections.Generic.List<ISO20022.Camt011001.LimitStructure5>||XmlElement()||
|#|MsgHdr|ISO20022.Camt011001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""LmtDtls""",LmtDtls),validElement(LmtDtls),validElement(MsgHdr))|

