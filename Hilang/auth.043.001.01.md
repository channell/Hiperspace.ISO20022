# auth.043.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth043001.BenchmarkCurveName2Code {
        BBSW = 
        BUBO = 
        CDOR = 
        CIBO = 
        EONA = 
        EONS = 
        EURI = 
        EUUS = 
        EUCH = 
        FUSW = 
        GCFR = 
        ISDA = 
        JIBA = 
        LIBI = 
        LIBO = 
        MOSP = 
        MAAA = 
        NIBO = 
        PFAN = 
        PRBO = 
        STBO = 
        SWAP = 
        TLBO = 
        TIBO = 
        TREA = 
        WIBO = 
    }
    class ISO20022.Auth043001.FinancialInstrument46Choice {
        + Indx  : String
        + ISIN  : String
    }
    class ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth043001.SupplementaryData1~
        # IndxData  : global::System.Collections.Generic.List~ISO20022.Auth043001.SecuritiesIndexReport1~
        # RptHdr  : ISO20022.Auth043001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01 *-- ISO20022.Auth043001.SupplementaryData1
    ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01 *-- ISO20022.Auth043001.SecuritiesIndexReport1
    ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01 *-- ISO20022.Auth043001.SecuritiesMarketReportHeader1
    class ISO20022.Auth043001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth043001.Period4Choice {
        + FrDtToDt  : ISO20022.Auth043001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Auth043001.Period4Choice *-- ISO20022.Auth043001.Period2
    class ISO20022.Auth043001.SecuritiesIndexReport1 {
        + VldtyPrd  : ISO20022.Auth043001.Period4Choice
        + Indx  : ISO20022.Auth043001.FinancialInstrument46Choice
        + RqstngNtty  : String
        + TechRcrdId  : String
    }
    ISO20022.Auth043001.SecuritiesIndexReport1 *-- ISO20022.Auth043001.Period4Choice
    ISO20022.Auth043001.SecuritiesIndexReport1 *-- ISO20022.Auth043001.FinancialInstrument46Choice
    class ISO20022.Auth043001.SecuritiesMarketReportHeader1 {
        + SubmissnDtTm  : DateTime
        + RptgPrd  : ISO20022.Auth043001.Period4Choice
        + RptgNtty  : ISO20022.Auth043001.TradingVenueIdentification1Choice
    }
    ISO20022.Auth043001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth043001.Period4Choice
    ISO20022.Auth043001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth043001.TradingVenueIdentification1Choice
    class ISO20022.Auth043001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth043001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth043001.SupplementaryData1 *-- ISO20022.Auth043001.SupplementaryDataEnvelope1
    class ISO20022.Auth043001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth043001.TradingVenue2Code {
        CTPS = 
        APPA = 
    }
    class ISO20022.Auth043001.TradingVenueIdentification1Choice {
        + Othr  : ISO20022.Auth043001.TradingVenueIdentification2
        + NtlCmptntAuthrty  : String
        + MktIdCd  : String
    }
    ISO20022.Auth043001.TradingVenueIdentification1Choice *-- ISO20022.Auth043001.TradingVenueIdentification2
    class ISO20022.Auth043001.TradingVenueIdentification2 {
        + Tp  : String
        + Id  : String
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

## Enum ISO20022.Auth043001.BenchmarkCurveName2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BBSW|Int32||XmlEnum("""BBSW""")||
||BUBO|Int32||XmlEnum("""BUBO""")||
||CDOR|Int32||XmlEnum("""CDOR""")||
||CIBO|Int32||XmlEnum("""CIBO""")||
||EONA|Int32||XmlEnum("""EONA""")||
||EONS|Int32||XmlEnum("""EONS""")||
||EURI|Int32||XmlEnum("""EURI""")||
||EUUS|Int32||XmlEnum("""EUUS""")||
||EUCH|Int32||XmlEnum("""EUCH""")||
||FUSW|Int32||XmlEnum("""FUSW""")||
||GCFR|Int32||XmlEnum("""GCFR""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||JIBA|Int32||XmlEnum("""JIBA""")||
||LIBI|Int32||XmlEnum("""LIBI""")||
||LIBO|Int32||XmlEnum("""LIBO""")||
||MOSP|Int32||XmlEnum("""MOSP""")||
||MAAA|Int32||XmlEnum("""MAAA""")||
||NIBO|Int32||XmlEnum("""NIBO""")||
||PFAN|Int32||XmlEnum("""PFAN""")||
||PRBO|Int32||XmlEnum("""PRBO""")||
||STBO|Int32||XmlEnum("""STBO""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||TLBO|Int32||XmlEnum("""TLBO""")||
||TIBO|Int32||XmlEnum("""TIBO""")||
||TREA|Int32||XmlEnum("""TREA""")||
||WIBO|Int32||XmlEnum("""WIBO""")||

---

## Type ISO20022.Auth043001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmRptgRefDataIndxRpt|ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmRptgRefDataIndxRpt))|

---

## Value ISO20022.Auth043001.FinancialInstrument46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indx|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validChoice(Indx,ISIN))|

---

## Entity ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth043001.SupplementaryData1>||XmlElement()||
|#|IndxData|global::System.Collections.Generic.List<ISO20022.Auth043001.SecuritiesIndexReport1>||XmlElement()||
|#|RptHdr|ISO20022.Auth043001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""IndxData""",IndxData),validList("""IndxData""",IndxData),validElement(IndxData),validElement(RptHdr))|

---

## Value ISO20022.Auth043001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth043001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Auth043001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Value ISO20022.Auth043001.SecuritiesIndexReport1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VldtyPrd|ISO20022.Auth043001.Period4Choice||XmlElement()||
|+|Indx|ISO20022.Auth043001.FinancialInstrument46Choice||XmlElement()||
|+|RqstngNtty|String||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(VldtyPrd),validElement(Indx),validPattern("""RqstngNtty""",RqstngNtty,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Auth043001.SecuritiesMarketReportHeader1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmissnDtTm|DateTime||XmlElement()||
|+|RptgPrd|ISO20022.Auth043001.Period4Choice||XmlElement()||
|+|RptgNtty|ISO20022.Auth043001.TradingVenueIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgPrd),validElement(RptgNtty))|

---

## Value ISO20022.Auth043001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth043001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth043001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth043001.TradingVenue2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTPS|Int32||XmlEnum("""CTPS""")||
||APPA|Int32||XmlEnum("""APPA""")||

---

## Value ISO20022.Auth043001.TradingVenueIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth043001.TradingVenueIdentification2||XmlElement()||
|+|NtlCmptntAuthrty|String||XmlElement()||
|+|MktIdCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""NtlCmptntAuthrty""",NtlCmptntAuthrty,"""[A-Z]{2,2)"""),validPattern("""MktIdCd""",MktIdCd,"""[A-Z0-9]{4,4)"""),validChoice(Othr,NtlCmptntAuthrty,MktIdCd))|

---

## Value ISO20022.Auth043001.TradingVenueIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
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

