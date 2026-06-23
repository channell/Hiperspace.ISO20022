# camt.069.001.05-physical
```mermaid
classDiagram
    class ISO20022.Camt069001.GetStandingOrderV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt069001.SupplementaryData1~
        # StgOrdrQryDef  : ISO20022.Camt069001.StandingOrderQuery5
        # MsgHdr  : ISO20022.Camt069001.MessageHeader4
    }
    ISO20022.Camt069001.GetStandingOrderV05 *-- ISO20022.Camt069001.SupplementaryData1
    ISO20022.Camt069001.GetStandingOrderV05 *-- ISO20022.Camt069001.StandingOrderQuery5
    ISO20022.Camt069001.GetStandingOrderV05 *-- ISO20022.Camt069001.MessageHeader4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt069001.GetStandingOrderV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt069001.SupplementaryData1>||XmlElement()||
|#|StgOrdrQryDef|ISO20022.Camt069001.StandingOrderQuery5||XmlElement()||
|#|MsgHdr|ISO20022.Camt069001.MessageHeader4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(StgOrdrQryDef),validElement(MsgHdr))|

