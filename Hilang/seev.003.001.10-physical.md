# seev.003.001.10-physical
```mermaid
classDiagram
    class ISO20022.Seev003001.MeetingEntitlementNotificationV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev003001.SupplementaryData1~
        # Prxy  : ISO20022.Seev003001.PartyIdentification232Choice
        # MtgAttndee  : ISO20022.Seev003001.PartyIdentification232Choice
        # Elgblty  : ISO20022.Seev003001.EligibilityDates1
        # Scty  : global::System.Collections.Generic.List~ISO20022.Seev003001.SecurityPosition21~
        # Issr  : ISO20022.Seev003001.PartyIdentification129Choice
        # MtgRef  : ISO20022.Seev003001.MeetingReference10
        # PrvsEntitlmntNtfctnId  : String
        # NtfctnTp  : String
    }
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.SupplementaryData1
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.PartyIdentification232Choice
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.PartyIdentification232Choice
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.EligibilityDates1
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.SecurityPosition21
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.PartyIdentification129Choice
    ISO20022.Seev003001.MeetingEntitlementNotificationV10 *-- ISO20022.Seev003001.MeetingReference10
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev003001.MeetingEntitlementNotificationV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev003001.SupplementaryData1>||XmlElement()||
|#|Prxy|ISO20022.Seev003001.PartyIdentification232Choice||XmlElement()||
|#|MtgAttndee|ISO20022.Seev003001.PartyIdentification232Choice||XmlElement()||
|#|Elgblty|ISO20022.Seev003001.EligibilityDates1||XmlElement()||
|#|Scty|global::System.Collections.Generic.List<ISO20022.Seev003001.SecurityPosition21>||XmlElement()||
|#|Issr|ISO20022.Seev003001.PartyIdentification129Choice||XmlElement()||
|#|MtgRef|ISO20022.Seev003001.MeetingReference10||XmlElement()||
|#|PrvsEntitlmntNtfctnId|String||XmlElement()||
|#|NtfctnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Prxy),validElement(MtgAttndee),validElement(Elgblty),validRequired("""Scty""",Scty),validList("""Scty""",Scty),validListMax("""Scty""",Scty,200),validElement(Scty),validElement(Issr),validElement(MtgRef))|

