# pain.018.001.04-physical
```mermaid
classDiagram
    class ISO20022.Pain018001.GroupHeader110 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pain018001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pain018001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Pain018001.PartyIdentification272
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pain018001.Authorisation1Choice~
        + CreDtTm  : DateTime
    }
    class ISO20022.Pain018001.MandateSuspensionRequestV04 {
        # GrpHdr  : ISO20022.Pain018001.GroupHeader110
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain018001.SupplementaryData1~
        + UndrlygSspnsnDtls  : global::System.Collections.Generic.List~ISO20022.Pain018001.MandateSuspension4~
    }
    ISO20022.Pain018001.MandateSuspensionRequestV04 --> ISO20022.Pain018001.GroupHeader110
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pain018001.GroupHeader110


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pain018001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pain018001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Pain018001.PartyIdentification272||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pain018001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validElement(InitgPty),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

---

## EntityImpl ISO20022.Pain018001.MandateSuspensionRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain018001.GroupHeader110||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain018001.SupplementaryData1>||XmlElement()||
|+|UndrlygSspnsnDtls|global::System.Collections.Generic.List<ISO20022.Pain018001.MandateSuspension4>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""UndrlygSspnsnDtls""",UndrlygSspnsnDtls),validList("""UndrlygSspnsnDtls""",UndrlygSspnsnDtls),validElement(UndrlygSspnsnDtls),validElement(GrpHdr))|

