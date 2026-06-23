# fxtr.038.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Fxtr038001.AdditionalInformation5 {
        + Inf  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Fxtr038001.AffirmStatus1Code {
        UNRE = 
        RECE = 
        OUOS = 
        OUOR = 
        NOTP = 
        MISE = 
        MISM = 
        COMP = 
        ATSC = 
        ATCN = 
    }
    class ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr038001.SupplementaryData1~
        # AddtlInf  : ISO20022.Fxtr038001.AdditionalInformation5
        # MktId  : ISO20022.Fxtr038001.MarketIdentification88
        # ConfSts  : String
        # AffirmSts  : String
        # TradgMd  : String
        # TradId  : String
        # TradDt  : DateTime
        # ReqId  : ISO20022.Fxtr038001.MessageIdentification1
        # AdvcAckId  : ISO20022.Fxtr038001.MessageIdentification1
    }
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.SupplementaryData1
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.AdditionalInformation5
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.MarketIdentification88
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.MessageIdentification1
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.MessageIdentification1
    class ISO20022.Fxtr038001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Fxtr038001.MarketIdentification1Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Fxtr038001.MarketIdentification88 {
        + Tp  : ISO20022.Fxtr038001.MarketType13Choice
        + Id  : ISO20022.Fxtr038001.MarketIdentification1Choice
    }
    ISO20022.Fxtr038001.MarketIdentification88 *-- ISO20022.Fxtr038001.MarketType13Choice
    ISO20022.Fxtr038001.MarketIdentification88 *-- ISO20022.Fxtr038001.MarketIdentification1Choice
    class ISO20022.Fxtr038001.MarketType13Choice {
        + Prtry  : ISO20022.Fxtr038001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Fxtr038001.MarketType13Choice *-- ISO20022.Fxtr038001.GenericIdentification1
    class ISO20022.Fxtr038001.MarketType8Code {
        VARI = 
        EXCH = 
        SECM = 
        PRIM = 
        OTCO = 
        INBA = 
        COUN = 
    }
    class ISO20022.Fxtr038001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Fxtr038001.SupplementaryData1 {
        + Envlp  : ISO20022.Fxtr038001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Fxtr038001.SupplementaryData1 *-- ISO20022.Fxtr038001.SupplementaryDataEnvelope1
    class ISO20022.Fxtr038001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Fxtr038001.TradeConfirmationStatus1Code {
        UNCN = 
        SNCN = 
        SNCC = 
        SCCN = 
        MISM = 
        EMCN = 
        DISA = 
        CONF = 
        ALST = 
    }
    class ISO20022.Fxtr038001.TradingModeType1Code {
        ANON = 
        BILA = 
        MARC = 
        AUCT = 
        NETR = 
        ORDR = 
        QUDR = 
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

## Value ISO20022.Fxtr038001.AdditionalInformation5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Inf|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Inf""",Inf))|

---

## Enum ISO20022.Fxtr038001.AffirmStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNRE|Int32||XmlEnum("""UNRE""")||
||RECE|Int32||XmlEnum("""RECE""")||
||OUOS|Int32||XmlEnum("""OUOS""")||
||OUOR|Int32||XmlEnum("""OUOR""")||
||NOTP|Int32||XmlEnum("""NOTP""")||
||MISE|Int32||XmlEnum("""MISE""")||
||MISM|Int32||XmlEnum("""MISM""")||
||COMP|Int32||XmlEnum("""COMP""")||
||ATSC|Int32||XmlEnum("""ATSC""")||
||ATCN|Int32||XmlEnum("""ATCN""")||

---

## Type ISO20022.Fxtr038001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXTradConfStsAdvcAck|ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXTradConfStsAdvcAck))|

---

## Entity ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr038001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Fxtr038001.AdditionalInformation5||XmlElement()||
|#|MktId|ISO20022.Fxtr038001.MarketIdentification88||XmlElement()||
|#|ConfSts|String||XmlElement()||
|#|AffirmSts|String||XmlElement()||
|#|TradgMd|String||XmlElement()||
|#|TradId|String||XmlElement()||
|#|TradDt|DateTime||XmlElement()||
|#|ReqId|ISO20022.Fxtr038001.MessageIdentification1||XmlElement()||
|#|AdvcAckId|ISO20022.Fxtr038001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(MktId),validElement(ReqId),validElement(AdvcAckId))|

---

## Value ISO20022.Fxtr038001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr038001.MarketIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4)"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Fxtr038001.MarketIdentification88


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Fxtr038001.MarketType13Choice||XmlElement()||
|+|Id|ISO20022.Fxtr038001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Fxtr038001.MarketType13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Fxtr038001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Fxtr038001.MarketType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||
||EXCH|Int32||XmlEnum("""EXCH""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||INBA|Int32||XmlEnum("""INBA""")||
||COUN|Int32||XmlEnum("""COUN""")||

---

## Value ISO20022.Fxtr038001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr038001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Fxtr038001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Fxtr038001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Fxtr038001.TradeConfirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNCN|Int32||XmlEnum("""UNCN""")||
||SNCN|Int32||XmlEnum("""SNCN""")||
||SNCC|Int32||XmlEnum("""SNCC""")||
||SCCN|Int32||XmlEnum("""SCCN""")||
||MISM|Int32||XmlEnum("""MISM""")||
||EMCN|Int32||XmlEnum("""EMCN""")||
||DISA|Int32||XmlEnum("""DISA""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ALST|Int32||XmlEnum("""ALST""")||

---

## Enum ISO20022.Fxtr038001.TradingModeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANON|Int32||XmlEnum("""ANON""")||
||BILA|Int32||XmlEnum("""BILA""")||
||MARC|Int32||XmlEnum("""MARC""")||
||AUCT|Int32||XmlEnum("""AUCT""")||
||NETR|Int32||XmlEnum("""NETR""")||
||ORDR|Int32||XmlEnum("""ORDR""")||
||QUDR|Int32||XmlEnum("""QUDR""")||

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

