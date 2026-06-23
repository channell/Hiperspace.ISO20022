# pain.002.001.14-physical
```mermaid
classDiagram
    class ISO20022.Pain002001.CustomerPaymentStatusReportV14 {
        # GrpHdr  : ISO20022.Pain002001.GroupHeader128
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain002001.SupplementaryData1~
        + OrgnlPmtInfAndSts  : global::System.Collections.Generic.List~ISO20022.Pain002001.OriginalPaymentInstruction51~
        + OrgnlGrpInfAndSts  : ISO20022.Pain002001.OriginalGroupHeader22
    }
    ISO20022.Pain002001.CustomerPaymentStatusReportV14 --> ISO20022.Pain002001.GroupHeader128
    ISO20022.Pain002001.CustomerPaymentStatusReportV14 --> ISO20022.Pain002001.OriginalGroupHeader22
    class ISO20022.Pain002001.GroupHeader128 {
        # MsgId  : String
        + CdtrAgt  : ISO20022.Pain002001.BranchAndFinancialInstitutionIdentification8
        + DbtrAgt  : ISO20022.Pain002001.BranchAndFinancialInstitutionIdentification8
        + FwdgAgt  : ISO20022.Pain002001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Pain002001.PartyIdentification272
        + CreDtTm  : DateTime
    }
    class ISO20022.Pain002001.OriginalGroupHeader22 {
        # OrgnlMsgId  : String
        + NbOfTxsPerSts  : global::System.Collections.Generic.List~ISO20022.Pain002001.NumberOfTransactionsPerStatus5~
        + StsRsnInf  : global::System.Collections.Generic.List~ISO20022.Pain002001.StatusReasonInformation14~
        + GrpSts  : String
        + OrgnlCtrlSum  : Decimal
        + OrgnlNbOfTxs  : String
        + OrgnlCreDtTm  : DateTime
        + OrgnlMsgNmId  : String
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pain002001.CustomerPaymentStatusReportV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain002001.GroupHeader128||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain002001.SupplementaryData1>||XmlElement()||
|+|OrgnlPmtInfAndSts|global::System.Collections.Generic.List<ISO20022.Pain002001.OriginalPaymentInstruction51>||XmlElement()||
|+|OrgnlGrpInfAndSts|ISO20022.Pain002001.OriginalGroupHeader22||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""OrgnlPmtInfAndSts""",OrgnlPmtInfAndSts),validElement(OrgnlPmtInfAndSts),validElement(OrgnlGrpInfAndSts),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pain002001.GroupHeader128


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|CdtrAgt|ISO20022.Pain002001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DbtrAgt|ISO20022.Pain002001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|FwdgAgt|ISO20022.Pain002001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Pain002001.PartyIdentification272||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAgt),validElement(DbtrAgt),validElement(FwdgAgt),validElement(InitgPty))|

---

## EntityImpl ISO20022.Pain002001.OriginalGroupHeader22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|OrgnlMsgId|String||XmlElement()||
|+|NbOfTxsPerSts|global::System.Collections.Generic.List<ISO20022.Pain002001.NumberOfTransactionsPerStatus5>||XmlElement()||
|+|StsRsnInf|global::System.Collections.Generic.List<ISO20022.Pain002001.StatusReasonInformation14>||XmlElement()||
|+|GrpSts|String||XmlElement()||
|+|OrgnlCtrlSum|Decimal||XmlElement()||
|+|OrgnlNbOfTxs|String||XmlElement()||
|+|OrgnlCreDtTm|DateTime||XmlElement()||
|+|OrgnlMsgNmId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""NbOfTxsPerSts""",NbOfTxsPerSts),validElement(NbOfTxsPerSts),validList("""StsRsnInf""",StsRsnInf),validElement(StsRsnInf),validPattern("""OrgnlNbOfTxs""",OrgnlNbOfTxs,"""[0-9]{1,15}"""))|

