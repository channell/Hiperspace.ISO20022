# auth.047.001.01
```mermaid
classDiagram
    class Edge {
        # From  : Node
        # To  : Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth047001.CountryCodeAndName3 {
        + Nm  : String
        + Cd  : String
    }
    class ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01 {
        # SplmtryData  : List~ISO20022.Auth047001.SupplementaryData1~
        # CtryData  : List~ISO20022.Auth047001.SecuritiesCountryIdentification2~
    }
    ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01 *-- ISO20022.Auth047001.SupplementaryData1
    ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01 *-- ISO20022.Auth047001.SecuritiesCountryIdentification2
    class ISO20022.Auth047001.Modification1Code {
        ADDD = 
        DELE = 
        MODI = 
        NOCH = 
    }
    class ISO20022.Auth047001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth047001.Period4Choice {
        + FrDtToDt  : ISO20022.Auth047001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Auth047001.Period4Choice *-- ISO20022.Auth047001.Period2
    class ISO20022.Auth047001.SecuritiesCountryIdentification2 {
        + LastUpdtd  : DateTime
        + VldtyPrd  : ISO20022.Auth047001.Period4Choice
        + Mod  : String
        + EEACtry  : String
        + Ctry  : ISO20022.Auth047001.CountryCodeAndName3
    }
    ISO20022.Auth047001.SecuritiesCountryIdentification2 *-- ISO20022.Auth047001.Period4Choice
    ISO20022.Auth047001.SecuritiesCountryIdentification2 *-- ISO20022.Auth047001.CountryCodeAndName3
    class ISO20022.Auth047001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth047001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth047001.SupplementaryData1 *-- ISO20022.Auth047001.SupplementaryDataEnvelope1
    class ISO20022.Auth047001.SupplementaryDataEnvelope1 {
    }
    class Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Edge
        + Tos (To = this) : Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Node||||
|#|To|Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Value ISO20022.Auth047001.CountryCodeAndName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Cd""",Cd,"""[A-Z]{2,2}"""))|

---

## Type ISO20022.Auth047001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmRptgCtryCdRpt|ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmRptgCtryCdRpt))|

---

## Entity ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|List<ISO20022.Auth047001.SupplementaryData1>||XmlElement()||
|#|CtryData|List<ISO20022.Auth047001.SecuritiesCountryIdentification2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CtryData""",CtryData),validList("""CtryData""",CtryData),validElement(CtryData))|

---

## Enum ISO20022.Auth047001.Modification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADDD|Int32||XmlEnum("""ADDD""")||
||DELE|Int32||XmlEnum("""DELE""")||
||MODI|Int32||XmlEnum("""MODI""")||
||NOCH|Int32||XmlEnum("""NOCH""")||

---

## Value ISO20022.Auth047001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth047001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Auth047001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Value ISO20022.Auth047001.SecuritiesCountryIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastUpdtd|DateTime||XmlElement()||
|+|VldtyPrd|ISO20022.Auth047001.Period4Choice||XmlElement()||
|+|Mod|String||XmlElement()||
|+|EEACtry|String||XmlElement()||
|+|Ctry|ISO20022.Auth047001.CountryCodeAndName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(VldtyPrd),validElement(Ctry))|

---

## Value ISO20022.Auth047001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth047001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth047001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## View Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Edge|||From = this|
||Tos|Edge|||To = this|

