# reda.061.001.02-physical
```mermaid
classDiagram
    class ISO20022.Reda061001.NettingCutOffReferenceDataReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda061001.SupplementaryData1~
        # PtcptNetgCutOffData  : global::System.Collections.Generic.List~ISO20022.Reda061001.CutOffData2~
        # RptData  : ISO20022.Reda061001.NettingCutOffReportData2
    }
    ISO20022.Reda061001.NettingCutOffReferenceDataReportV02 *-- ISO20022.Reda061001.SupplementaryData1
    ISO20022.Reda061001.NettingCutOffReferenceDataReportV02 *-- ISO20022.Reda061001.CutOffData2
    ISO20022.Reda061001.NettingCutOffReferenceDataReportV02 *-- ISO20022.Reda061001.NettingCutOffReportData2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda061001.NettingCutOffReferenceDataReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda061001.SupplementaryData1>||XmlElement()||
|#|PtcptNetgCutOffData|global::System.Collections.Generic.List<ISO20022.Reda061001.CutOffData2>||XmlElement()||
|#|RptData|ISO20022.Reda061001.NettingCutOffReportData2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""PtcptNetgCutOffData""",PtcptNetgCutOffData),validList("""PtcptNetgCutOffData""",PtcptNetgCutOffData),validElement(PtcptNetgCutOffData),validElement(RptData))|

