# remt.002.001.03-physical
```mermaid
classDiagram
    class ISO20022.Remt002001.GroupHeader122 {
        # MsgId  : String
        + FwdgAgt  : ISO20022.Remt002001.BranchAndFinancialInstitutionIdentification8
        + MsgRcpt  : ISO20022.Remt002001.PartyIdentification272
        + InitgPty  : ISO20022.Remt002001.PartyIdentification272
        + CpyInd  : String
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Remt002001.Authorisation1Choice~
        + CreDtTm  : DateTime
    }
    class ISO20022.Remt002001.RemittanceLocationAdviceV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Remt002001.SupplementaryData1~
        # RmtLctn  : global::System.Collections.Generic.List~ISO20022.Remt002001.RemittanceLocation10~
        # GrpHdr  : ISO20022.Remt002001.GroupHeader122
    }
    ISO20022.Remt002001.RemittanceLocationAdviceV03 *-- ISO20022.Remt002001.SupplementaryData1
    ISO20022.Remt002001.RemittanceLocationAdviceV03 *-- ISO20022.Remt002001.RemittanceLocation10
    ISO20022.Remt002001.RemittanceLocationAdviceV03 --> ISO20022.Remt002001.GroupHeader122
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Remt002001.GroupHeader122


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|FwdgAgt|ISO20022.Remt002001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|MsgRcpt|ISO20022.Remt002001.PartyIdentification272||XmlElement()||
|+|InitgPty|ISO20022.Remt002001.PartyIdentification272||XmlElement()||
|+|CpyInd|String||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Remt002001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FwdgAgt),validElement(MsgRcpt),validElement(InitgPty),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

---

## EntityImpl ISO20022.Remt002001.RemittanceLocationAdviceV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Remt002001.SupplementaryData1>||XmlElement()||
|#|RmtLctn|global::System.Collections.Generic.List<ISO20022.Remt002001.RemittanceLocation10>||XmlElement()||
|#|GrpHdr|ISO20022.Remt002001.GroupHeader122||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""RmtLctn""",RmtLctn),validList("""RmtLctn""",RmtLctn),validElement(RmtLctn),validElement(GrpHdr))|

