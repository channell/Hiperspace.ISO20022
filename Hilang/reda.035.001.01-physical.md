# reda.035.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda035001.SupplementaryData1~
        # SctiesAcctActvty  : ISO20022.Reda035001.SecuritiesAccountStatement2
        # Pgntn  : ISO20022.Reda035001.Pagination1
        # MsgHdr  : ISO20022.Reda035001.MessageHeader1
    }
    ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01 *-- ISO20022.Reda035001.SupplementaryData1
    ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01 *-- ISO20022.Reda035001.SecuritiesAccountStatement2
    ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01 *-- ISO20022.Reda035001.Pagination1
    ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01 *-- ISO20022.Reda035001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda035001.SupplementaryData1>||XmlElement()||
|#|SctiesAcctActvty|ISO20022.Reda035001.SecuritiesAccountStatement2||XmlElement()||
|#|Pgntn|ISO20022.Reda035001.Pagination1||XmlElement()||
|#|MsgHdr|ISO20022.Reda035001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(SctiesAcctActvty),validElement(Pgntn),validElement(MsgHdr))|

