# secl.007.001.03-physical
```mermaid
classDiagram
    class ISO20022.Secl007001.BuyInNotificationV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl007001.SupplementaryData1~
        # OrgnlSttlmOblgtn  : ISO20022.Secl007001.SettlementObligation7
        # NtfctnDtls  : ISO20022.Secl007001.BuyIn4
        # ClrMmb  : ISO20022.Secl007001.PartyIdentification35Choice
        # TxId  : String
    }
    ISO20022.Secl007001.BuyInNotificationV03 *-- ISO20022.Secl007001.SupplementaryData1
    ISO20022.Secl007001.BuyInNotificationV03 *-- ISO20022.Secl007001.SettlementObligation7
    ISO20022.Secl007001.BuyInNotificationV03 *-- ISO20022.Secl007001.BuyIn4
    ISO20022.Secl007001.BuyInNotificationV03 *-- ISO20022.Secl007001.PartyIdentification35Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Secl007001.BuyInNotificationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl007001.SupplementaryData1>||XmlElement()||
|#|OrgnlSttlmOblgtn|ISO20022.Secl007001.SettlementObligation7||XmlElement()||
|#|NtfctnDtls|ISO20022.Secl007001.BuyIn4||XmlElement()||
|#|ClrMmb|ISO20022.Secl007001.PartyIdentification35Choice||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OrgnlSttlmOblgtn),validElement(NtfctnDtls),validElement(ClrMmb))|

