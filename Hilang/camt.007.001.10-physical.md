# camt.007.001.10-physical
```mermaid
classDiagram
    class ISO20022.Camt007001.ModifyTransactionV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt007001.SupplementaryData1~
        # Mod  : global::System.Collections.Generic.List~ISO20022.Camt007001.TransactionModification7~
        # MsgHdr  : ISO20022.Camt007001.MessageHeader1
    }
    ISO20022.Camt007001.ModifyTransactionV10 *-- ISO20022.Camt007001.SupplementaryData1
    ISO20022.Camt007001.ModifyTransactionV10 *-- ISO20022.Camt007001.TransactionModification7
    ISO20022.Camt007001.ModifyTransactionV10 *-- ISO20022.Camt007001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt007001.ModifyTransactionV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt007001.SupplementaryData1>||XmlElement()||
|#|Mod|global::System.Collections.Generic.List<ISO20022.Camt007001.TransactionModification7>||XmlElement()||
|#|MsgHdr|ISO20022.Camt007001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Mod""",Mod),validList("""Mod""",Mod),validElement(Mod),validElement(MsgHdr))|

