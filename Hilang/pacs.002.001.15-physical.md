# pacs.002.001.15-physical
```mermaid
classDiagram
    class ISO20022.Pacs002001.FIToFIPaymentStatusReportV15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs002001.SupplementaryData1~
        # TxInfAndSts  : global::System.Collections.Generic.List~ISO20022.Pacs002001.PaymentTransaction164~
        # OrgnlGrpInfAndSts  : global::System.Collections.Generic.List~ISO20022.Pacs002001.OriginalGroupHeader22~
        # GrpHdr  : ISO20022.Pacs002001.GroupHeader120
    }
    ISO20022.Pacs002001.FIToFIPaymentStatusReportV15 *-- ISO20022.Pacs002001.SupplementaryData1
    ISO20022.Pacs002001.FIToFIPaymentStatusReportV15 *-- ISO20022.Pacs002001.PaymentTransaction164
    ISO20022.Pacs002001.FIToFIPaymentStatusReportV15 *-- ISO20022.Pacs002001.OriginalGroupHeader22
    ISO20022.Pacs002001.FIToFIPaymentStatusReportV15 --> ISO20022.Pacs002001.GroupHeader120
    class ISO20022.Pacs002001.GroupHeader120 {
        # MsgId  : String
        + OrgnlBizQry  : ISO20022.Pacs002001.OriginalBusinessQuery1
        + InstdAgt  : ISO20022.Pacs002001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs002001.BranchAndFinancialInstitutionIdentification8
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

## EntityImpl ISO20022.Pacs002001.FIToFIPaymentStatusReportV15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs002001.SupplementaryData1>||XmlElement()||
|#|TxInfAndSts|global::System.Collections.Generic.List<ISO20022.Pacs002001.PaymentTransaction164>||XmlElement()||
|#|OrgnlGrpInfAndSts|global::System.Collections.Generic.List<ISO20022.Pacs002001.OriginalGroupHeader22>||XmlElement()||
|#|GrpHdr|ISO20022.Pacs002001.GroupHeader120||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""TxInfAndSts""",TxInfAndSts),validElement(TxInfAndSts),validList("""OrgnlGrpInfAndSts""",OrgnlGrpInfAndSts),validElement(OrgnlGrpInfAndSts),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pacs002001.GroupHeader120


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|OrgnlBizQry|ISO20022.Pacs002001.OriginalBusinessQuery1||XmlElement()||
|+|InstdAgt|ISO20022.Pacs002001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs002001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlBizQry),validElement(InstdAgt),validElement(InstgAgt))|

