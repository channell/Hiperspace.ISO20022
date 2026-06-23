# camt.063.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt063001.PayInEventAcknowledgementV02 {
        # MsgId  : String
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt063001.SupplementaryData1~
        + AckDtls  : ISO20022.Camt063001.AcknowledgementDetails1Choice
        + SttlmSsnIdr  : String
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt063001.PayInEventAcknowledgementV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt063001.SupplementaryData1>||XmlElement()||
|+|AckDtls|ISO20022.Camt063001.AcknowledgementDetails1Choice||XmlElement()||
|+|SttlmSsnIdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AckDtls),validPattern("""SttlmSsnIdr""",SttlmSsnIdr,"""[a-zA-Z0-9]{4}"""))|

