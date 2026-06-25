# auth.055.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth055001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth055001.Amount3 {
        + RptgAmt  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + OrgnlAmt  : ISO20022.Auth055001.ActiveCurrencyAndAmount
    }
    ISO20022.Auth055001.Amount3 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.Amount3 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    class ISO20022.Auth055001.AmountAndDirection102 {
        + Sgn  : String
        + Amt  : ISO20022.Auth055001.ActiveCurrencyAndAmount
    }
    ISO20022.Auth055001.AmountAndDirection102 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    class ISO20022.Auth055001.CCPMemberRequirementsReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth055001.SupplementaryData1~
        # DfltFndRqrmnt  : global::System.Collections.Generic.List~ISO20022.Auth055001.DefaultFundRequirement1~
        # EndOfDayRqrmnt  : global::System.Collections.Generic.List~ISO20022.Auth055001.EndOfDayRequirement2~
        # IntraDayMrgnCall  : global::System.Collections.Generic.List~ISO20022.Auth055001.IntraDayMarginCall1~
        # IntraDayRqrmntAmt  : global::System.Collections.Generic.List~ISO20022.Auth055001.IntraDayRequirement1~
    }
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.SupplementaryData1
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.DefaultFundRequirement1
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.EndOfDayRequirement2
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.IntraDayMarginCall1
    ISO20022.Auth055001.CCPMemberRequirementsReportV01 *-- ISO20022.Auth055001.IntraDayRequirement1
    class ISO20022.Auth055001.DefaultFundRequirement1 {
        + Amt  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + SvcId  : String
        + ClrMmbId  : ISO20022.Auth055001.GenericIdentification165
    }
    ISO20022.Auth055001.DefaultFundRequirement1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.DefaultFundRequirement1 *-- ISO20022.Auth055001.GenericIdentification165
    class ISO20022.Auth055001.EndOfDayRequirement2 {
        + MrgnAcctId  : ISO20022.Auth055001.GenericIdentification165
        + VartnMrgnRqrmnts  : ISO20022.Auth055001.AmountAndDirection102
        + InitlMrgnRqrmnts  : ISO20022.Auth055001.InitialMarginRequirement1
    }
    ISO20022.Auth055001.EndOfDayRequirement2 *-- ISO20022.Auth055001.GenericIdentification165
    ISO20022.Auth055001.EndOfDayRequirement2 *-- ISO20022.Auth055001.AmountAndDirection102
    ISO20022.Auth055001.EndOfDayRequirement2 *-- ISO20022.Auth055001.InitialMarginRequirement1
    class ISO20022.Auth055001.GenericIdentification165 {
        + SchmeNm  : String
        + Issr  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Auth055001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Auth055001.InitialMarginExposure1 {
        + CoreInd  : String
        + Tp  : ISO20022.Auth055001.MarginType2Choice
        + Amt  : ISO20022.Auth055001.Amount3
    }
    ISO20022.Auth055001.InitialMarginExposure1 *-- ISO20022.Auth055001.MarginType2Choice
    ISO20022.Auth055001.InitialMarginExposure1 *-- ISO20022.Auth055001.Amount3
    class ISO20022.Auth055001.InitialMarginRequirement1 {
        + Cdt  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + InitlMrgnXpsr  : global::System.Collections.Generic.List~ISO20022.Auth055001.InitialMarginExposure1~
    }
    ISO20022.Auth055001.InitialMarginRequirement1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.InitialMarginRequirement1 *-- ISO20022.Auth055001.InitialMarginExposure1
    class ISO20022.Auth055001.IntraDayMarginCall1 {
        + TmStmp  : DateTime
        + IntraDayCall  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + MrgnAcctId  : ISO20022.Auth055001.GenericIdentification165
    }
    ISO20022.Auth055001.IntraDayMarginCall1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.IntraDayMarginCall1 *-- ISO20022.Auth055001.GenericIdentification165
    class ISO20022.Auth055001.IntraDayRequirement1 {
        + MrgnAcctId  : ISO20022.Auth055001.GenericIdentification165
        + AggtPeakLblty  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + PeakVartnMrgnLblty  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + PeakInitlMrgnLblty  : ISO20022.Auth055001.ActiveCurrencyAndAmount
        + IntraDayMrgnCall  : ISO20022.Auth055001.ActiveCurrencyAndAmount
    }
    ISO20022.Auth055001.IntraDayRequirement1 *-- ISO20022.Auth055001.GenericIdentification165
    ISO20022.Auth055001.IntraDayRequirement1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.IntraDayRequirement1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.IntraDayRequirement1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    ISO20022.Auth055001.IntraDayRequirement1 *-- ISO20022.Auth055001.ActiveCurrencyAndAmount
    class ISO20022.Auth055001.MarginType2Choice {
        + Prtry  : ISO20022.Auth055001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Auth055001.MarginType2Choice *-- ISO20022.Auth055001.GenericIdentification36
    class ISO20022.Auth055001.MarginType2Code {
        OTHR = 
        DRAO = 
        JTDR = 
        SPMA = 
        CVMA = 
        CRAM = 
        LIRM = 
        BARM = 
        WWRM = 
        SORM = 
        MARM = 
        UFMA = 
        SCMA = 
        SEMA = 
        CEMA = 
        COMA = 
        ADFM = 
    }
    class ISO20022.Auth055001.SchemeIdentificationType1Code {
        CLIM = 
        POSI = 
        COLL = 
        MARG = 
    }
    class ISO20022.Auth055001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth055001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth055001.SupplementaryData1 *-- ISO20022.Auth055001.SupplementaryDataEnvelope1
    class ISO20022.Auth055001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Auth055001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth055001.Amount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RptgAmt|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|OrgnlAmt|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgAmt),validElement(OrgnlAmt))|

---

## Value ISO20022.Auth055001.AmountAndDirection102


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Entity ISO20022.Auth055001.CCPMemberRequirementsReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth055001.SupplementaryData1>||XmlElement()||
|#|DfltFndRqrmnt|global::System.Collections.Generic.List<ISO20022.Auth055001.DefaultFundRequirement1>||XmlElement()||
|#|EndOfDayRqrmnt|global::System.Collections.Generic.List<ISO20022.Auth055001.EndOfDayRequirement2>||XmlElement()||
|#|IntraDayMrgnCall|global::System.Collections.Generic.List<ISO20022.Auth055001.IntraDayMarginCall1>||XmlElement()||
|#|IntraDayRqrmntAmt|global::System.Collections.Generic.List<ISO20022.Auth055001.IntraDayRequirement1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""DfltFndRqrmnt""",DfltFndRqrmnt),validList("""DfltFndRqrmnt""",DfltFndRqrmnt),validElement(DfltFndRqrmnt),validRequired("""EndOfDayRqrmnt""",EndOfDayRqrmnt),validList("""EndOfDayRqrmnt""",EndOfDayRqrmnt),validElement(EndOfDayRqrmnt),validList("""IntraDayMrgnCall""",IntraDayMrgnCall),validElement(IntraDayMrgnCall),validRequired("""IntraDayRqrmntAmt""",IntraDayRqrmntAmt),validList("""IntraDayRqrmntAmt""",IntraDayRqrmntAmt),validElement(IntraDayRqrmntAmt))|

---

## Value ISO20022.Auth055001.DefaultFundRequirement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|SvcId|String||XmlElement()||
|+|ClrMmbId|ISO20022.Auth055001.GenericIdentification165||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(ClrMmbId))|

---

## Type ISO20022.Auth055001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CCPMmbRqrmntsRpt|ISO20022.Auth055001.CCPMemberRequirementsReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CCPMmbRqrmntsRpt))|

---

## Value ISO20022.Auth055001.EndOfDayRequirement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MrgnAcctId|ISO20022.Auth055001.GenericIdentification165||XmlElement()||
|+|VartnMrgnRqrmnts|ISO20022.Auth055001.AmountAndDirection102||XmlElement()||
|+|InitlMrgnRqrmnts|ISO20022.Auth055001.InitialMarginRequirement1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MrgnAcctId),validElement(VartnMrgnRqrmnts),validElement(InitlMrgnRqrmnts))|

---

## Value ISO20022.Auth055001.GenericIdentification165


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth055001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth055001.InitialMarginExposure1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CoreInd|String||XmlElement()||
|+|Tp|ISO20022.Auth055001.MarginType2Choice||XmlElement()||
|+|Amt|ISO20022.Auth055001.Amount3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Amt))|

---

## Value ISO20022.Auth055001.InitialMarginRequirement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cdt|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|InitlMrgnXpsr|global::System.Collections.Generic.List<ISO20022.Auth055001.InitialMarginExposure1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cdt),validRequired("""InitlMrgnXpsr""",InitlMrgnXpsr),validList("""InitlMrgnXpsr""",InitlMrgnXpsr),validElement(InitlMrgnXpsr))|

---

## Value ISO20022.Auth055001.IntraDayMarginCall1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TmStmp|DateTime||XmlElement()||
|+|IntraDayCall|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|MrgnAcctId|ISO20022.Auth055001.GenericIdentification165||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntraDayCall),validElement(MrgnAcctId))|

---

## Value ISO20022.Auth055001.IntraDayRequirement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MrgnAcctId|ISO20022.Auth055001.GenericIdentification165||XmlElement()||
|+|AggtPeakLblty|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|PeakVartnMrgnLblty|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|PeakInitlMrgnLblty|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
|+|IntraDayMrgnCall|ISO20022.Auth055001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MrgnAcctId),validElement(AggtPeakLblty),validElement(PeakVartnMrgnLblty),validElement(PeakInitlMrgnLblty),validElement(IntraDayMrgnCall))|

---

## Value ISO20022.Auth055001.MarginType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Auth055001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Auth055001.MarginType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||DRAO|Int32||XmlEnum("""DRAO""")||
||JTDR|Int32||XmlEnum("""JTDR""")||
||SPMA|Int32||XmlEnum("""SPMA""")||
||CVMA|Int32||XmlEnum("""CVMA""")||
||CRAM|Int32||XmlEnum("""CRAM""")||
||LIRM|Int32||XmlEnum("""LIRM""")||
||BARM|Int32||XmlEnum("""BARM""")||
||WWRM|Int32||XmlEnum("""WWRM""")||
||SORM|Int32||XmlEnum("""SORM""")||
||MARM|Int32||XmlEnum("""MARM""")||
||UFMA|Int32||XmlEnum("""UFMA""")||
||SCMA|Int32||XmlEnum("""SCMA""")||
||SEMA|Int32||XmlEnum("""SEMA""")||
||CEMA|Int32||XmlEnum("""CEMA""")||
||COMA|Int32||XmlEnum("""COMA""")||
||ADFM|Int32||XmlEnum("""ADFM""")||

---

## Enum ISO20022.Auth055001.SchemeIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLIM|Int32||XmlEnum("""CLIM""")||
||POSI|Int32||XmlEnum("""POSI""")||
||COLL|Int32||XmlEnum("""COLL""")||
||MARG|Int32||XmlEnum("""MARG""")||

---

## Value ISO20022.Auth055001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth055001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth055001.SupplementaryDataEnvelope1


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

