# auth.041.001.01
```mermaid
classDiagram
    class Edge {
        # From  : Node
        # To  : Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01 {
        # SplmtryData  : List~ISO20022.Auth041001.SupplementaryData1~
        # NonEqtyTrnsprncyData  : List~ISO20022.Auth041001.TransparencyDataReport15~
        # RptHdr  : ISO20022.Auth041001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01 *-- ISO20022.Auth041001.SupplementaryData1
    ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01 *-- ISO20022.Auth041001.TransparencyDataReport15
    ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01 *-- ISO20022.Auth041001.SecuritiesMarketReportHeader1
    class ISO20022.Auth041001.FromToQuantityRange2 {
        + ToQty  : Decimal
        + FrQty  : Decimal
    }
    class ISO20022.Auth041001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth041001.Period4Choice {
        + FrDtToDt  : ISO20022.Auth041001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Auth041001.Period4Choice *-- ISO20022.Auth041001.Period2
    class ISO20022.Auth041001.SecuritiesMarketReportHeader1 {
        + SubmissnDtTm  : DateTime
        + RptgPrd  : ISO20022.Auth041001.Period4Choice
        + RptgNtty  : ISO20022.Auth041001.TradingVenueIdentification1Choice
    }
    ISO20022.Auth041001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth041001.Period4Choice
    ISO20022.Auth041001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth041001.TradingVenueIdentification1Choice
    class ISO20022.Auth041001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth041001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth041001.SupplementaryData1 *-- ISO20022.Auth041001.SupplementaryDataEnvelope1
    class ISO20022.Auth041001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth041001.TradingVenue2Code {
        CTPS = 
        APPA = 
    }
    class ISO20022.Auth041001.TradingVenueIdentification1Choice {
        + Othr  : ISO20022.Auth041001.TradingVenueIdentification2
        + NtlCmptntAuthrty  : String
        + MktIdCd  : String
    }
    ISO20022.Auth041001.TradingVenueIdentification1Choice *-- ISO20022.Auth041001.TradingVenueIdentification2
    class ISO20022.Auth041001.TradingVenueIdentification2 {
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Auth041001.TransactionsBin2 {
        + Rg  : ISO20022.Auth041001.FromToQuantityRange2
        + TtlNtnlAmt  : Decimal
        + NbOfTxs  : Decimal
    }
    ISO20022.Auth041001.TransactionsBin2 *-- ISO20022.Auth041001.FromToQuantityRange2
    class ISO20022.Auth041001.TransparencyDataReport15 {
        + AggtdQttvData  : List~ISO20022.Auth041001.TransactionsBin2~
        + NbTxs  : Decimal
        + Sspnsn  : String
        + TradgVn  : String
        + RptgDt  : DateTime
        + Id  : String
        + TechRcrdId  : String
    }
    ISO20022.Auth041001.TransparencyDataReport15 *-- ISO20022.Auth041001.TransactionsBin2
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

## Type ISO20022.Auth041001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmRptgNonEqtyTradgActvtyRpt|ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmRptgNonEqtyTradgActvtyRpt))|

---

## Entity ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|List<ISO20022.Auth041001.SupplementaryData1>||XmlElement()||
|#|NonEqtyTrnsprncyData|List<ISO20022.Auth041001.TransparencyDataReport15>||XmlElement()||
|#|RptHdr|ISO20022.Auth041001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NonEqtyTrnsprncyData""",NonEqtyTrnsprncyData),validList("""NonEqtyTrnsprncyData""",NonEqtyTrnsprncyData),validElement(NonEqtyTrnsprncyData),validElement(RptHdr))|

---

## Value ISO20022.Auth041001.FromToQuantityRange2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToQty|Decimal||XmlElement()||
|+|FrQty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth041001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth041001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Auth041001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Value ISO20022.Auth041001.SecuritiesMarketReportHeader1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmissnDtTm|DateTime||XmlElement()||
|+|RptgPrd|ISO20022.Auth041001.Period4Choice||XmlElement()||
|+|RptgNtty|ISO20022.Auth041001.TradingVenueIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgPrd),validElement(RptgNtty))|

---

## Value ISO20022.Auth041001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth041001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth041001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth041001.TradingVenue2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTPS|Int32||XmlEnum("""CTPS""")||
||APPA|Int32||XmlEnum("""APPA""")||

---

## Value ISO20022.Auth041001.TradingVenueIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth041001.TradingVenueIdentification2||XmlElement()||
|+|NtlCmptntAuthrty|String||XmlElement()||
|+|MktIdCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""NtlCmptntAuthrty""",NtlCmptntAuthrty,"""[A-Z]{2,2)"""),validPattern("""MktIdCd""",MktIdCd,"""[A-Z0-9]{4,4)"""),validChoice(Othr,NtlCmptntAuthrty,MktIdCd))|

---

## Value ISO20022.Auth041001.TradingVenueIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth041001.TransactionsBin2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rg|ISO20022.Auth041001.FromToQuantityRange2||XmlElement()||
|+|TtlNtnlAmt|Decimal||XmlElement()||
|+|NbOfTxs|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rg))|

---

## Value ISO20022.Auth041001.TransparencyDataReport15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AggtdQttvData|List<ISO20022.Auth041001.TransactionsBin2>||XmlElement()||
|+|NbTxs|Decimal||XmlElement()||
|+|Sspnsn|String||XmlElement()||
|+|TradgVn|String||XmlElement()||
|+|RptgDt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AggtdQttvData""",AggtdQttvData),validElement(AggtdQttvData),validPattern("""TradgVn""",TradgVn,"""[A-Z0-9]{4,4)"""),validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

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

