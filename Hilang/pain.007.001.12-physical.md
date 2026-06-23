# pain.007.001.12-physical
```mermaid
classDiagram
    class ISO20022.Pain007001.CustomerPaymentReversalV12 {
        # GrpHdr  : ISO20022.Pain007001.GroupHeader124
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain007001.SupplementaryData1~
        + OrgnlPmtInfAndRvsl  : global::System.Collections.Generic.List~ISO20022.Pain007001.OriginalPaymentInstruction50~
        + OrgnlGrpInf  : ISO20022.Pain007001.OriginalGroupHeader20
    }
    ISO20022.Pain007001.CustomerPaymentReversalV12 --> ISO20022.Pain007001.GroupHeader124
    ISO20022.Pain007001.CustomerPaymentReversalV12 --> ISO20022.Pain007001.OriginalGroupHeader20
    class ISO20022.Pain007001.GroupHeader124 {
        # MsgId  : String
        + CdtrAgt  : ISO20022.Pain007001.BranchAndFinancialInstitutionIdentification8
        + DbtrAgt  : ISO20022.Pain007001.BranchAndFinancialInstitutionIdentification8
        + FwdgAgt  : ISO20022.Pain007001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Pain007001.PartyIdentification272
        + GrpRvsl  : String
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pain007001.Authorisation1Choice~
        + CreDtTm  : DateTime
    }
    class ISO20022.Pain007001.OriginalGroupHeader20 {
        # OrgnlMsgId  : String
        + RvslRsnInf  : global::System.Collections.Generic.List~ISO20022.Pain007001.PaymentReversalReason10~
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

## EntityImpl ISO20022.Pain007001.CustomerPaymentReversalV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain007001.GroupHeader124||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain007001.SupplementaryData1>||XmlElement()||
|+|OrgnlPmtInfAndRvsl|global::System.Collections.Generic.List<ISO20022.Pain007001.OriginalPaymentInstruction50>||XmlElement()||
|+|OrgnlGrpInf|ISO20022.Pain007001.OriginalGroupHeader20||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""OrgnlPmtInfAndRvsl""",OrgnlPmtInfAndRvsl),validElement(OrgnlPmtInfAndRvsl),validElement(OrgnlGrpInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pain007001.GroupHeader124


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|CdtrAgt|ISO20022.Pain007001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|DbtrAgt|ISO20022.Pain007001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|FwdgAgt|ISO20022.Pain007001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Pain007001.PartyIdentification272||XmlElement()||
|+|GrpRvsl|String||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pain007001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAgt),validElement(DbtrAgt),validElement(FwdgAgt),validElement(InitgPty),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15}"""),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

---

## EntityImpl ISO20022.Pain007001.OriginalGroupHeader20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|OrgnlMsgId|String||XmlElement()||
|+|RvslRsnInf|global::System.Collections.Generic.List<ISO20022.Pain007001.PaymentReversalReason10>||XmlElement()||
|+|OrgnlCreDtTm|DateTime||XmlElement()||
|+|OrgnlMsgNmId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RvslRsnInf""",RvslRsnInf),validElement(RvslRsnInf))|

