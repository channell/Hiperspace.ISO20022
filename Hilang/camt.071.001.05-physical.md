# camt.071.001.05-physical
```mermaid
classDiagram
    class ISO20022.Camt071001.DeleteStandingOrderV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt071001.SupplementaryData1~
        # StgOrdrDtls  : ISO20022.Camt071001.StandingOrderOrAll4Choice
        # MsgHdr  : ISO20022.Camt071001.MessageHeader1
    }
    ISO20022.Camt071001.DeleteStandingOrderV05 *-- ISO20022.Camt071001.SupplementaryData1
    ISO20022.Camt071001.DeleteStandingOrderV05 *-- ISO20022.Camt071001.StandingOrderOrAll4Choice
    ISO20022.Camt071001.DeleteStandingOrderV05 *-- ISO20022.Camt071001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt071001.DeleteStandingOrderV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt071001.SupplementaryData1>||XmlElement()||
|#|StgOrdrDtls|ISO20022.Camt071001.StandingOrderOrAll4Choice||XmlElement()||
|#|MsgHdr|ISO20022.Camt071001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(StgOrdrDtls),validElement(MsgHdr))|

