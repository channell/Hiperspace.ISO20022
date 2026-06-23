# acmt.024.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt024001.IdentificationVerificationReportV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt024001.SupplementaryData1~
        # Rpt  : global::System.Collections.Generic.List~ISO20022.Acmt024001.VerificationReport5~
        # OrgnlAssgnmt  : ISO20022.Acmt024001.MessageIdentification8
        # Assgnmt  : ISO20022.Acmt024001.IdentificationAssignment4
    }
    ISO20022.Acmt024001.IdentificationVerificationReportV04 *-- ISO20022.Acmt024001.SupplementaryData1
    ISO20022.Acmt024001.IdentificationVerificationReportV04 *-- ISO20022.Acmt024001.VerificationReport5
    ISO20022.Acmt024001.IdentificationVerificationReportV04 *-- ISO20022.Acmt024001.MessageIdentification8
    ISO20022.Acmt024001.IdentificationVerificationReportV04 *-- ISO20022.Acmt024001.IdentificationAssignment4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt024001.IdentificationVerificationReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt024001.SupplementaryData1>||XmlElement()||
|#|Rpt|global::System.Collections.Generic.List<ISO20022.Acmt024001.VerificationReport5>||XmlElement()||
|#|OrgnlAssgnmt|ISO20022.Acmt024001.MessageIdentification8||XmlElement()||
|#|Assgnmt|ISO20022.Acmt024001.IdentificationAssignment4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Rpt""",Rpt),validList("""Rpt""",Rpt),validElement(Rpt),validElement(OrgnlAssgnmt),validElement(Assgnmt))|

