# auth.072.001.01-physical
```mermaid
classDiagram
    class ISO20022.Auth072001.SettlementInternaliserReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth072001.SupplementaryData1~
        # IssrCSD  : global::System.Collections.Generic.List~ISO20022.Auth072001.IssuerCSDReport1~
        # SttlmIntlr  : ISO20022.Auth072001.SettlementInternaliser1
        # RptHdr  : ISO20022.Auth072001.SettlementInternaliserReportHeader1
    }
    ISO20022.Auth072001.SettlementInternaliserReportV01 *-- ISO20022.Auth072001.SupplementaryData1
    ISO20022.Auth072001.SettlementInternaliserReportV01 *-- ISO20022.Auth072001.IssuerCSDReport1
    ISO20022.Auth072001.SettlementInternaliserReportV01 *-- ISO20022.Auth072001.SettlementInternaliser1
    ISO20022.Auth072001.SettlementInternaliserReportV01 *-- ISO20022.Auth072001.SettlementInternaliserReportHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth072001.SettlementInternaliserReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth072001.SupplementaryData1>||XmlElement()||
|#|IssrCSD|global::System.Collections.Generic.List<ISO20022.Auth072001.IssuerCSDReport1>||XmlElement()||
|#|SttlmIntlr|ISO20022.Auth072001.SettlementInternaliser1||XmlElement()||
|#|RptHdr|ISO20022.Auth072001.SettlementInternaliserReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""IssrCSD""",IssrCSD),validList("""IssrCSD""",IssrCSD),validElement(IssrCSD),validElement(SttlmIntlr),validElement(RptHdr))|

