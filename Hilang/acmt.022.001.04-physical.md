# acmt.022.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt022001.IdentificationModificationAdviceV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt022001.SupplementaryData1~
        # Mod  : global::System.Collections.Generic.List~ISO20022.Acmt022001.IdentificationModification5~
        # OrgnlTxRef  : ISO20022.Acmt022001.OriginalTransactionReference43
        # Assgnmt  : ISO20022.Acmt022001.IdentificationAssignment4
    }
    ISO20022.Acmt022001.IdentificationModificationAdviceV04 *-- ISO20022.Acmt022001.SupplementaryData1
    ISO20022.Acmt022001.IdentificationModificationAdviceV04 *-- ISO20022.Acmt022001.IdentificationModification5
    ISO20022.Acmt022001.IdentificationModificationAdviceV04 *-- ISO20022.Acmt022001.OriginalTransactionReference43
    ISO20022.Acmt022001.IdentificationModificationAdviceV04 *-- ISO20022.Acmt022001.IdentificationAssignment4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt022001.IdentificationModificationAdviceV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt022001.SupplementaryData1>||XmlElement()||
|#|Mod|global::System.Collections.Generic.List<ISO20022.Acmt022001.IdentificationModification5>||XmlElement()||
|#|OrgnlTxRef|ISO20022.Acmt022001.OriginalTransactionReference43||XmlElement()||
|#|Assgnmt|ISO20022.Acmt022001.IdentificationAssignment4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Mod""",Mod),validList("""Mod""",Mod),validElement(Mod),validElement(OrgnlTxRef),validElement(Assgnmt))|

