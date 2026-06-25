# auth.054.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth054001.CCPClearingMemberReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth054001.SupplementaryData1~
        # ClrMmb  : global::System.Collections.Generic.List~ISO20022.Auth054001.ClearingMember1~
    }
    ISO20022.Auth054001.CCPClearingMemberReportV01 *-- ISO20022.Auth054001.SupplementaryData1
    ISO20022.Auth054001.CCPClearingMemberReportV01 *-- ISO20022.Auth054001.ClearingMember1
    class ISO20022.Auth054001.ClearingAccount1 {
        + CollAcctOwnr  : global::System.Collections.Generic.List~ISO20022.Auth054001.CollateralAccount5~
        + AcctTp  : String
    }
    ISO20022.Auth054001.ClearingAccount1 *-- ISO20022.Auth054001.CollateralAccount5
    class ISO20022.Auth054001.ClearingAccountType3Code {
        GOSA = 
        HOUS = 
        ISEG = 
        NOSA = 
    }
    class ISO20022.Auth054001.ClearingMember1 {
        + ClrAcctOwnr  : global::System.Collections.Generic.List~ISO20022.Auth054001.ClearingAccount1~
        + SpnsrgClrMmbId  : ISO20022.Auth054001.PartyIdentification118Choice
        + MmbshVldTo  : DateTime
        + MmbshVldFr  : DateTime
        + FutrsComssnMrchntInd  : String
        + UltmtPrntId  : ISO20022.Auth054001.PartyIdentification118Choice
        + CdtQlty  : String
        + Id  : ISO20022.Auth054001.PartyIdentification118Choice
    }
    ISO20022.Auth054001.ClearingMember1 *-- ISO20022.Auth054001.ClearingAccount1
    ISO20022.Auth054001.ClearingMember1 *-- ISO20022.Auth054001.PartyIdentification118Choice
    ISO20022.Auth054001.ClearingMember1 *-- ISO20022.Auth054001.PartyIdentification118Choice
    ISO20022.Auth054001.ClearingMember1 *-- ISO20022.Auth054001.PartyIdentification118Choice
    class ISO20022.Auth054001.CollateralAccount5 {
        + CollSgrtnByVal  : String
        + TitlTrfCollArrgmnt  : String
        + RltdMrgnAcct  : global::System.Collections.Generic.List~ISO20022.Auth054001.MarginAccount1~
        + Id  : ISO20022.Auth054001.PartyIdentification118Choice
    }
    ISO20022.Auth054001.CollateralAccount5 *-- ISO20022.Auth054001.MarginAccount1
    ISO20022.Auth054001.CollateralAccount5 *-- ISO20022.Auth054001.PartyIdentification118Choice
    class ISO20022.Auth054001.CreditQuality1Code {
        UMGR = 
        SURI = 
        PRIM = 
        NIGS = 
        LMGR = 
        INDF = 
        HISP = 
        HIGR = 
        EXSP = 
        DFIM = 
    }
    class ISO20022.Auth054001.GenericIdentification168 {
        + SchmeNm  : String
        + Issr  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Auth054001.MarginAccount1 {
        + PosAcct  : global::System.Collections.Generic.List~ISO20022.Auth054001.PositionAccount1~
        + Id  : ISO20022.Auth054001.PartyIdentification118Choice
    }
    ISO20022.Auth054001.MarginAccount1 *-- ISO20022.Auth054001.PositionAccount1
    ISO20022.Auth054001.MarginAccount1 *-- ISO20022.Auth054001.PartyIdentification118Choice
    class ISO20022.Auth054001.PartyIdentification118Choice {
        + Prtry  : ISO20022.Auth054001.GenericIdentification168
        + LEI  : String
    }
    ISO20022.Auth054001.PartyIdentification118Choice *-- ISO20022.Auth054001.GenericIdentification168
    class ISO20022.Auth054001.PositionAccount1 {
        + Id  : ISO20022.Auth054001.PartyIdentification118Choice
    }
    ISO20022.Auth054001.PositionAccount1 *-- ISO20022.Auth054001.PartyIdentification118Choice
    class ISO20022.Auth054001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth054001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth054001.SupplementaryData1 *-- ISO20022.Auth054001.SupplementaryDataEnvelope1
    class ISO20022.Auth054001.SupplementaryDataEnvelope1 {
    }
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Hiperspace.Edge
        + Tos (To = this) : Hiperspace.Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Hiperspace.Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Entity ISO20022.Auth054001.CCPClearingMemberReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth054001.SupplementaryData1>||XmlElement()||
|#|ClrMmb|global::System.Collections.Generic.List<ISO20022.Auth054001.ClearingMember1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""ClrMmb""",ClrMmb),validList("""ClrMmb""",ClrMmb),validElement(ClrMmb))|

---

## Value ISO20022.Auth054001.ClearingAccount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollAcctOwnr|global::System.Collections.Generic.List<ISO20022.Auth054001.CollateralAccount5>||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""CollAcctOwnr""",CollAcctOwnr),validList("""CollAcctOwnr""",CollAcctOwnr),validElement(CollAcctOwnr))|

---

## Enum ISO20022.Auth054001.ClearingAccountType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GOSA|Int32||XmlEnum("""GOSA""")||
||HOUS|Int32||XmlEnum("""HOUS""")||
||ISEG|Int32||XmlEnum("""ISEG""")||
||NOSA|Int32||XmlEnum("""NOSA""")||

---

## Value ISO20022.Auth054001.ClearingMember1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClrAcctOwnr|global::System.Collections.Generic.List<ISO20022.Auth054001.ClearingAccount1>||XmlElement()||
|+|SpnsrgClrMmbId|ISO20022.Auth054001.PartyIdentification118Choice||XmlElement()||
|+|MmbshVldTo|DateTime||XmlElement()||
|+|MmbshVldFr|DateTime||XmlElement()||
|+|FutrsComssnMrchntInd|String||XmlElement()||
|+|UltmtPrntId|ISO20022.Auth054001.PartyIdentification118Choice||XmlElement()||
|+|CdtQlty|String||XmlElement()||
|+|Id|ISO20022.Auth054001.PartyIdentification118Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""ClrAcctOwnr""",ClrAcctOwnr),validList("""ClrAcctOwnr""",ClrAcctOwnr),validElement(ClrAcctOwnr),validElement(SpnsrgClrMmbId),validElement(UltmtPrntId),validElement(Id))|

---

## Value ISO20022.Auth054001.CollateralAccount5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollSgrtnByVal|String||XmlElement()||
|+|TitlTrfCollArrgmnt|String||XmlElement()||
|+|RltdMrgnAcct|global::System.Collections.Generic.List<ISO20022.Auth054001.MarginAccount1>||XmlElement()||
|+|Id|ISO20022.Auth054001.PartyIdentification118Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltdMrgnAcct""",RltdMrgnAcct),validList("""RltdMrgnAcct""",RltdMrgnAcct),validElement(RltdMrgnAcct),validElement(Id))|

---

## Enum ISO20022.Auth054001.CreditQuality1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UMGR|Int32||XmlEnum("""UMGR""")||
||SURI|Int32||XmlEnum("""SURI""")||
||PRIM|Int32||XmlEnum("""PRIM""")||
||NIGS|Int32||XmlEnum("""NIGS""")||
||LMGR|Int32||XmlEnum("""LMGR""")||
||INDF|Int32||XmlEnum("""INDF""")||
||HISP|Int32||XmlEnum("""HISP""")||
||HIGR|Int32||XmlEnum("""HIGR""")||
||EXSP|Int32||XmlEnum("""EXSP""")||
||DFIM|Int32||XmlEnum("""DFIM""")||

---

## Type ISO20022.Auth054001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CCPClrMmbRpt|ISO20022.Auth054001.CCPClearingMemberReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CCPClrMmbRpt))|

---

## Value ISO20022.Auth054001.GenericIdentification168


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth054001.MarginAccount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PosAcct|global::System.Collections.Generic.List<ISO20022.Auth054001.PositionAccount1>||XmlElement()||
|+|Id|ISO20022.Auth054001.PartyIdentification118Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""PosAcct""",PosAcct),validList("""PosAcct""",PosAcct),validElement(PosAcct),validElement(Id))|

---

## Value ISO20022.Auth054001.PartyIdentification118Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Auth054001.GenericIdentification168||XmlElement()||
|+|LEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validChoice(Prtry,LEI))|

---

## Value ISO20022.Auth054001.PositionAccount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Auth054001.PartyIdentification118Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Auth054001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth054001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth054001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = this|
||Tos|Hiperspace.Edge|||To = this|

