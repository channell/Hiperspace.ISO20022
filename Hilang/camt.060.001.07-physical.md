# camt.060.001.07-physical
```mermaid
classDiagram
    class ISO20022.Camt060001.AccountReportingRequestV07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt060001.SupplementaryData1~
        # RptgReq  : global::System.Collections.Generic.List~ISO20022.Camt060001.ReportingRequest7~
        # GrpHdr  : ISO20022.Camt060001.GroupHeader117
    }
    ISO20022.Camt060001.AccountReportingRequestV07 *-- ISO20022.Camt060001.SupplementaryData1
    ISO20022.Camt060001.AccountReportingRequestV07 *-- ISO20022.Camt060001.ReportingRequest7
    ISO20022.Camt060001.AccountReportingRequestV07 --> ISO20022.Camt060001.GroupHeader117
    class ISO20022.Camt060001.GroupHeader117 {
        # MsgId  : String
        + MsgSndr  : ISO20022.Camt060001.Party50Choice
        + CreDtTm  : DateTime
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt060001.AccountReportingRequestV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt060001.SupplementaryData1>||XmlElement()||
|#|RptgReq|global::System.Collections.Generic.List<ISO20022.Camt060001.ReportingRequest7>||XmlElement()||
|#|GrpHdr|ISO20022.Camt060001.GroupHeader117||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""RptgReq""",RptgReq),validList("""RptgReq""",RptgReq),validElement(RptgReq),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Camt060001.GroupHeader117


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|MsgSndr|ISO20022.Camt060001.Party50Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgSndr))|

