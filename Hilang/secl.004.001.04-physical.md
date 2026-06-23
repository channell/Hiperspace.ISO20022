# secl.004.001.04-physical
```mermaid
classDiagram
    class ISO20022.Secl004001.NetPositionV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl004001.SupplementaryData1~
        # NetPosRpt  : global::System.Collections.Generic.List~ISO20022.Secl004001.NetPosition4~
        # ClrSgmt  : ISO20022.Secl004001.PartyIdentification253Choice
        # ClrMmb  : ISO20022.Secl004001.PartyIdentification253Choice
        # Pgntn  : ISO20022.Secl004001.Pagination1
        # RptParams  : ISO20022.Secl004001.ReportParameters7
    }
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.SupplementaryData1
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.NetPosition4
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.PartyIdentification253Choice
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.PartyIdentification253Choice
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.Pagination1
    ISO20022.Secl004001.NetPositionV04 *-- ISO20022.Secl004001.ReportParameters7
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Secl004001.NetPositionV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl004001.SupplementaryData1>||XmlElement()||
|#|NetPosRpt|global::System.Collections.Generic.List<ISO20022.Secl004001.NetPosition4>||XmlElement()||
|#|ClrSgmt|ISO20022.Secl004001.PartyIdentification253Choice||XmlElement()||
|#|ClrMmb|ISO20022.Secl004001.PartyIdentification253Choice||XmlElement()||
|#|Pgntn|ISO20022.Secl004001.Pagination1||XmlElement()||
|#|RptParams|ISO20022.Secl004001.ReportParameters7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NetPosRpt""",NetPosRpt),validList("""NetPosRpt""",NetPosRpt),validElement(NetPosRpt),validElement(ClrSgmt),validElement(ClrMmb),validElement(Pgntn),validElement(RptParams))|

