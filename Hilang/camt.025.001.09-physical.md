# camt.025.001.09-physical
```mermaid
classDiagram
    class ISO20022.Camt025001.ReceiptV09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt025001.SupplementaryData1~
        # RctDtls  : global::System.Collections.Generic.List~ISO20022.Camt025001.Receipt7~
        # MsgHdr  : ISO20022.Camt025001.MessageHeader9
    }
    ISO20022.Camt025001.ReceiptV09 *-- ISO20022.Camt025001.SupplementaryData1
    ISO20022.Camt025001.ReceiptV09 *-- ISO20022.Camt025001.Receipt7
    ISO20022.Camt025001.ReceiptV09 *-- ISO20022.Camt025001.MessageHeader9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt025001.ReceiptV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt025001.SupplementaryData1>||XmlElement()||
|#|RctDtls|global::System.Collections.Generic.List<ISO20022.Camt025001.Receipt7>||XmlElement()||
|#|MsgHdr|ISO20022.Camt025001.MessageHeader9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""RctDtls""",RctDtls),validList("""RctDtls""",RctDtls),validElement(RctDtls),validElement(MsgHdr))|

