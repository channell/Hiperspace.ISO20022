# secl.010.001.04-physical
```mermaid
classDiagram
    class ISO20022.Secl010001.SettlementObligationReportV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl010001.SupplementaryData1~
        # SttlmPties  : ISO20022.Secl010001.SettlementParties37Choice
        # RptDtls  : global::System.Collections.Generic.List~ISO20022.Secl010001.Report7~
        # DlvryAcct  : ISO20022.Secl010001.SecuritiesAccount19
        # ClrSgmt  : ISO20022.Secl010001.PartyIdentification253Choice
        # ClrMmb  : ISO20022.Secl010001.PartyIdentification253Choice
        # Pgntn  : ISO20022.Secl010001.Pagination1
        # RptParams  : ISO20022.Secl010001.ReportParameters8
    }
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.SupplementaryData1
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.SettlementParties37Choice
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.Report7
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.SecuritiesAccount19
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.PartyIdentification253Choice
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.PartyIdentification253Choice
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.Pagination1
    ISO20022.Secl010001.SettlementObligationReportV04 *-- ISO20022.Secl010001.ReportParameters8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Secl010001.SettlementObligationReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl010001.SupplementaryData1>||XmlElement()||
|#|SttlmPties|ISO20022.Secl010001.SettlementParties37Choice||XmlElement()||
|#|RptDtls|global::System.Collections.Generic.List<ISO20022.Secl010001.Report7>||XmlElement()||
|#|DlvryAcct|ISO20022.Secl010001.SecuritiesAccount19||XmlElement()||
|#|ClrSgmt|ISO20022.Secl010001.PartyIdentification253Choice||XmlElement()||
|#|ClrMmb|ISO20022.Secl010001.PartyIdentification253Choice||XmlElement()||
|#|Pgntn|ISO20022.Secl010001.Pagination1||XmlElement()||
|#|RptParams|ISO20022.Secl010001.ReportParameters8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(SttlmPties),validRequired("""RptDtls""",RptDtls),validList("""RptDtls""",RptDtls),validElement(RptDtls),validElement(DlvryAcct),validElement(ClrSgmt),validElement(ClrMmb),validElement(Pgntn),validElement(RptParams))|

