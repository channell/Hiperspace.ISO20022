# semt.023.001.02-physical
```mermaid
classDiagram
    class ISO20022.Semt023001.SecuritiesEndOfProcessReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt023001.SupplementaryData1~
        # Invstr  : global::System.Collections.Generic.List~ISO20022.Semt023001.PartyIdentificationAndAccount220~
        # ConfPties  : global::System.Collections.Generic.List~ISO20022.Semt023001.ConfirmationParties7~
        # RptGnlDtls  : ISO20022.Semt023001.Report6
        # Pgntn  : global::System.Collections.Generic.List~ISO20022.Semt023001.Pagination1~
    }
    ISO20022.Semt023001.SecuritiesEndOfProcessReportV02 *-- ISO20022.Semt023001.SupplementaryData1
    ISO20022.Semt023001.SecuritiesEndOfProcessReportV02 *-- ISO20022.Semt023001.PartyIdentificationAndAccount220
    ISO20022.Semt023001.SecuritiesEndOfProcessReportV02 *-- ISO20022.Semt023001.ConfirmationParties7
    ISO20022.Semt023001.SecuritiesEndOfProcessReportV02 *-- ISO20022.Semt023001.Report6
    ISO20022.Semt023001.SecuritiesEndOfProcessReportV02 *-- ISO20022.Semt023001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt023001.SecuritiesEndOfProcessReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt023001.SupplementaryData1>||XmlElement()||
|#|Invstr|global::System.Collections.Generic.List<ISO20022.Semt023001.PartyIdentificationAndAccount220>||XmlElement()||
|#|ConfPties|global::System.Collections.Generic.List<ISO20022.Semt023001.ConfirmationParties7>||XmlElement()||
|#|RptGnlDtls|ISO20022.Semt023001.Report6||XmlElement()||
|#|Pgntn|global::System.Collections.Generic.List<ISO20022.Semt023001.Pagination1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""Invstr""",Invstr),validElement(Invstr),validList("""ConfPties""",ConfPties),validElement(ConfPties),validElement(RptGnlDtls),validList("""Pgntn""",Pgntn),validElement(Pgntn))|

