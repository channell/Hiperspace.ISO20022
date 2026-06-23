# camt.052.001.13-physical
```mermaid
classDiagram
    class ISO20022.Camt052001.BankToCustomerAccountReportV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt052001.SupplementaryData1~
        # Rpt  : global::System.Collections.Generic.List~ISO20022.Camt052001.AccountReport37~
        # GrpHdr  : ISO20022.Camt052001.GroupHeader116
    }
    ISO20022.Camt052001.BankToCustomerAccountReportV13 *-- ISO20022.Camt052001.SupplementaryData1
    ISO20022.Camt052001.BankToCustomerAccountReportV13 *-- ISO20022.Camt052001.AccountReport37
    ISO20022.Camt052001.BankToCustomerAccountReportV13 --> ISO20022.Camt052001.GroupHeader116
    class ISO20022.Camt052001.GroupHeader116 {
        # MsgId  : String
        + AddtlInf  : String
        + OrgnlBizQry  : ISO20022.Camt052001.OriginalBusinessQuery1
        + MsgPgntn  : ISO20022.Camt052001.Pagination1
        + MsgRcpt  : ISO20022.Camt052001.PartyIdentification272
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

## EntityImpl ISO20022.Camt052001.BankToCustomerAccountReportV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt052001.SupplementaryData1>||XmlElement()||
|#|Rpt|global::System.Collections.Generic.List<ISO20022.Camt052001.AccountReport37>||XmlElement()||
|#|GrpHdr|ISO20022.Camt052001.GroupHeader116||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Rpt""",Rpt),validList("""Rpt""",Rpt),validElement(Rpt),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Camt052001.GroupHeader116


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|OrgnlBizQry|ISO20022.Camt052001.OriginalBusinessQuery1||XmlElement()||
|+|MsgPgntn|ISO20022.Camt052001.Pagination1||XmlElement()||
|+|MsgRcpt|ISO20022.Camt052001.PartyIdentification272||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlBizQry),validElement(MsgPgntn),validElement(MsgRcpt))|

