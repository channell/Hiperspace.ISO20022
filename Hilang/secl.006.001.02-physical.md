# secl.006.001.02-physical
```mermaid
classDiagram
    class ISO20022.Secl006001.DefaultFundContributionReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl006001.SupplementaryData1~
        # RptDtls  : global::System.Collections.Generic.List~ISO20022.Secl006001.DefaultFundReport1~
        # ClrMmb  : ISO20022.Secl006001.PartyIdentification35Choice
        # RptParams  : ISO20022.Secl006001.ReportParameters2
    }
    ISO20022.Secl006001.DefaultFundContributionReportV02 *-- ISO20022.Secl006001.SupplementaryData1
    ISO20022.Secl006001.DefaultFundContributionReportV02 *-- ISO20022.Secl006001.DefaultFundReport1
    ISO20022.Secl006001.DefaultFundContributionReportV02 *-- ISO20022.Secl006001.PartyIdentification35Choice
    ISO20022.Secl006001.DefaultFundContributionReportV02 *-- ISO20022.Secl006001.ReportParameters2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Secl006001.DefaultFundContributionReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl006001.SupplementaryData1>||XmlElement()||
|#|RptDtls|global::System.Collections.Generic.List<ISO20022.Secl006001.DefaultFundReport1>||XmlElement()||
|#|ClrMmb|ISO20022.Secl006001.PartyIdentification35Choice||XmlElement()||
|#|RptParams|ISO20022.Secl006001.ReportParameters2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""RptDtls""",RptDtls),validList("""RptDtls""",RptDtls),validElement(RptDtls),validElement(ClrMmb),validElement(RptParams))|

