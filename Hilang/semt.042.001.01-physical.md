# semt.042.001.01-physical
```mermaid
classDiagram
    class ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 {
        # MsgId  : ISO20022.Semt042001.MessageIdentification1
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt042001.SupplementaryData1~
        + NbOfItmsPerSts  : global::System.Collections.Generic.List~ISO20022.Semt042001.NumberOfItemsPerStatus1~
        + Sts  : ISO20022.Semt042001.ReportItemStatus1Choice
        + RltdStmt  : ISO20022.Semt042001.StatementReference1
        + RcvrId  : ISO20022.Semt042001.PartyIdentification100
        + SndrId  : ISO20022.Semt042001.PartyIdentification100
    }
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Semt042001.MessageIdentification1||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt042001.SupplementaryData1>||XmlElement()||
|+|NbOfItmsPerSts|global::System.Collections.Generic.List<ISO20022.Semt042001.NumberOfItemsPerStatus1>||XmlElement()||
|+|Sts|ISO20022.Semt042001.ReportItemStatus1Choice||XmlElement()||
|+|RltdStmt|ISO20022.Semt042001.StatementReference1||XmlElement()||
|+|RcvrId|ISO20022.Semt042001.PartyIdentification100||XmlElement()||
|+|SndrId|ISO20022.Semt042001.PartyIdentification100||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""NbOfItmsPerSts""",NbOfItmsPerSts),validListMax("""NbOfItmsPerSts""",NbOfItmsPerSts,2),validElement(NbOfItmsPerSts),validElement(Sts),validElement(RltdStmt),validElement(RcvrId),validElement(SndrId),validElement(MsgId))|

