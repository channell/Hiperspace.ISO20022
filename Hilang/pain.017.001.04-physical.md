# pain.017.001.04-physical
```mermaid
classDiagram
    class ISO20022.Pain017001.GroupHeader110 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pain017001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pain017001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Pain017001.PartyIdentification272
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pain017001.Authorisation1Choice~
        + CreDtTm  : DateTime
    }
    class ISO20022.Pain017001.MandateCopyRequestV04 {
        # GrpHdr  : ISO20022.Pain017001.GroupHeader110
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain017001.SupplementaryData1~
        + UndrlygCpyReqDtls  : global::System.Collections.Generic.List~ISO20022.Pain017001.MandateCopy4~
    }
    ISO20022.Pain017001.MandateCopyRequestV04 --> ISO20022.Pain017001.GroupHeader110
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pain017001.GroupHeader110


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pain017001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pain017001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Pain017001.PartyIdentification272||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pain017001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validElement(InitgPty),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

---

## EntityImpl ISO20022.Pain017001.MandateCopyRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain017001.GroupHeader110||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain017001.SupplementaryData1>||XmlElement()||
|+|UndrlygCpyReqDtls|global::System.Collections.Generic.List<ISO20022.Pain017001.MandateCopy4>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""UndrlygCpyReqDtls""",UndrlygCpyReqDtls),validList("""UndrlygCpyReqDtls""",UndrlygCpyReqDtls),validElement(UndrlygCpyReqDtls),validElement(GrpHdr))|

