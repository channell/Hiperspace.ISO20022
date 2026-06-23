# secl.002.001.04-physical
```mermaid
classDiagram
    class ISO20022.Secl002001.TradeLegNotificationCancellationV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl002001.SupplementaryData1~
        # SttlmDtls  : ISO20022.Secl002001.Settlement2
        # TradLegDtls  : ISO20022.Secl002001.TradeLeg11
        # ClrDtls  : ISO20022.Secl002001.Clearing7
        # NonClrMmb  : ISO20022.Secl002001.PartyIdentificationAndAccount227
        # DlvryAcct  : ISO20022.Secl002001.SecuritiesAccount19
        # ClrAcct  : ISO20022.Secl002001.SecuritiesAccount18
        # ClrMmb  : ISO20022.Secl002001.PartyIdentification253Choice
    }
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.SupplementaryData1
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.Settlement2
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.TradeLeg11
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.Clearing7
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.PartyIdentificationAndAccount227
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.SecuritiesAccount19
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.SecuritiesAccount18
    ISO20022.Secl002001.TradeLegNotificationCancellationV04 *-- ISO20022.Secl002001.PartyIdentification253Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Secl002001.TradeLegNotificationCancellationV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl002001.SupplementaryData1>||XmlElement()||
|#|SttlmDtls|ISO20022.Secl002001.Settlement2||XmlElement()||
|#|TradLegDtls|ISO20022.Secl002001.TradeLeg11||XmlElement()||
|#|ClrDtls|ISO20022.Secl002001.Clearing7||XmlElement()||
|#|NonClrMmb|ISO20022.Secl002001.PartyIdentificationAndAccount227||XmlElement()||
|#|DlvryAcct|ISO20022.Secl002001.SecuritiesAccount19||XmlElement()||
|#|ClrAcct|ISO20022.Secl002001.SecuritiesAccount18||XmlElement()||
|#|ClrMmb|ISO20022.Secl002001.PartyIdentification253Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(SttlmDtls),validElement(TradLegDtls),validElement(ClrDtls),validElement(NonClrMmb),validElement(DlvryAcct),validElement(ClrAcct),validElement(ClrMmb))|

