# camt.108.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt108001.ChequeCancellationOrStopRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt108001.SupplementaryData1~
        # Chq  : global::System.Collections.Generic.List~ISO20022.Camt108001.Cheque20~
        # GrpHdr  : ISO20022.Camt108001.GroupHeader103
    }
    ISO20022.Camt108001.ChequeCancellationOrStopRequestV02 *-- ISO20022.Camt108001.SupplementaryData1
    ISO20022.Camt108001.ChequeCancellationOrStopRequestV02 *-- ISO20022.Camt108001.Cheque20
    ISO20022.Camt108001.ChequeCancellationOrStopRequestV02 --> ISO20022.Camt108001.GroupHeader103
    class ISO20022.Camt108001.GroupHeader103 {
        # MsgId  : String
        + CtrlSum  : Decimal
        + NbOfChqs  : String
        + CreDtTm  : DateTime
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt108001.ChequeCancellationOrStopRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt108001.SupplementaryData1>||XmlElement()||
|#|Chq|global::System.Collections.Generic.List<ISO20022.Camt108001.Cheque20>||XmlElement()||
|#|GrpHdr|ISO20022.Camt108001.GroupHeader103||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Chq""",Chq),validList("""Chq""",Chq),validElement(Chq),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Camt108001.GroupHeader103


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfChqs|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NbOfChqs""",NbOfChqs,"""[0-9]{1,15)"""))|

