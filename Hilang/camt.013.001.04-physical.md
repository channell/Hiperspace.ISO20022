# camt.013.001.04-physical
```mermaid
classDiagram
    class ISO20022.Camt013001.GetMemberV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt013001.SupplementaryData1~
        # MmbQryDef  : ISO20022.Camt013001.MemberQueryDefinition4
        # MsgHdr  : ISO20022.Camt013001.MessageHeader9
    }
    ISO20022.Camt013001.GetMemberV04 *-- ISO20022.Camt013001.SupplementaryData1
    ISO20022.Camt013001.GetMemberV04 *-- ISO20022.Camt013001.MemberQueryDefinition4
    ISO20022.Camt013001.GetMemberV04 *-- ISO20022.Camt013001.MessageHeader9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt013001.GetMemberV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt013001.SupplementaryData1>||XmlElement()||
|#|MmbQryDef|ISO20022.Camt013001.MemberQueryDefinition4||XmlElement()||
|#|MsgHdr|ISO20022.Camt013001.MessageHeader9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(MmbQryDef),validElement(MsgHdr))|

