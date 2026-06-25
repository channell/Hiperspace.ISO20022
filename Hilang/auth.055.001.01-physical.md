# auth.055.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth055001.CCPMemberRequirementsReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth055001.SupplementaryData1~
        # DfltFndRqrmnt  : global::System.Collections.Generic.List~ISO20022.Auth055001.DefaultFundRequirement1~
        # EndOfDayRqrmnt  : global::System.Collections.Generic.List~ISO20022.Auth055001.EndOfDayRequirement2~
        # IntraDayMrgnCall  : global::System.Collections.Generic.List~ISO20022.Auth055001.IntraDayMarginCall1~
        # IntraDayRqrmntAmt  : global::System.Collections.Generic.List~ISO20022.Auth055001.IntraDayRequirement1~
    }
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.SupplementaryData1
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.DefaultFundRequirement1
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.EndOfDayRequirement2
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.IntraDayMarginCall1
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.IntraDayRequirement1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth055001.CCPMemberRequirementsReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth055001.SupplementaryData1>||XmlElement()||
|#|DfltFndRqrmnt|global::System.Collections.Generic.List<ISO20022.Auth055001.DefaultFundRequirement1>||XmlElement()||
|#|EndOfDayRqrmnt|global::System.Collections.Generic.List<ISO20022.Auth055001.EndOfDayRequirement2>||XmlElement()||
|#|IntraDayMrgnCall|global::System.Collections.Generic.List<ISO20022.Auth055001.IntraDayMarginCall1>||XmlElement()||
|#|IntraDayRqrmntAmt|global::System.Collections.Generic.List<ISO20022.Auth055001.IntraDayRequirement1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""DfltFndRqrmnt""",DfltFndRqrmnt),validList("""DfltFndRqrmnt""",DfltFndRqrmnt),validElement(DfltFndRqrmnt),validRequired("""EndOfDayRqrmnt""",EndOfDayRqrmnt),validList("""EndOfDayRqrmnt""",EndOfDayRqrmnt),validElement(EndOfDayRqrmnt),validList("""IntraDayMrgnCall""",IntraDayMrgnCall),validElement(IntraDayMrgnCall),validRequired("""IntraDayRqrmntAmt""",IntraDayRqrmntAmt),validList("""IntraDayRqrmntAmt""",IntraDayRqrmntAmt),validElement(IntraDayRqrmntAmt))|

