# pain.014.001.11-physical
```mermaid
classDiagram
    class ISO20022.Pain014001.CreditorPaymentActivationRequestStatusReportV11 {
        # GrpHdr  : ISO20022.Pain014001.GroupHeader111
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain014001.SupplementaryData1~
        + OrgnlPmtInfAndSts  : global::System.Collections.Generic.List~ISO20022.Pain014001.OriginalPaymentInstruction47~
        + OrgnlGrpInfAndSts  : ISO20022.Pain014001.OriginalGroupInformation32
    }
    ISO20022.Pain014001.CreditorPaymentActivationRequestStatusReportV11 --> ISO20022.Pain014001.GroupHeader111
    class ISO20022.Pain014001.GroupHeader111 {
        # MsgId  : String
        + CdtrAgt  : ISO20022.Pain014001.BranchAndFinancialInstitutionIdentification8
        + DbtrAgt  : ISO20022.Pain014001.BranchAndFinancialInstitutionIdentification8
        + FwdgAgt  : ISO20022.Pain014001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Pain014001.PartyIdentification272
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

## EntityImpl ISO20022.Pain014001.CreditorPaymentActivationRequestStatusReportV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain014001.GroupHeader111||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain014001.SupplementaryData1>||XmlElement()||
|+|OrgnlPmtInfAndSts|global::System.Collections.Generic.List<ISO20022.Pain014001.OriginalPaymentInstruction47>||XmlElement()||
|+|OrgnlGrpInfAndSts|ISO20022.Pain014001.OriginalGroupInformation32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""OrgnlPmtInfAndSts""",OrgnlPmtInfAndSts),validElement(OrgnlPmtInfAndSts),validElement(OrgnlGrpInfAndSts),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pain014001.GroupHeader111


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|CdtrAgt|ISO20022.Pain014001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DbtrAgt|ISO20022.Pain014001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|FwdgAgt|ISO20022.Pain014001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Pain014001.PartyIdentification272||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAgt),validElement(DbtrAgt),validElement(FwdgAgt),validElement(InitgPty))|

