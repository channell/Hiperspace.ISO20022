# auth.045.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth045001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth045001.AssetClassAndSubClassIdentification2 {
        + FinInstrmClssfctn  : String
        + DerivSubClss  : ISO20022.Auth045001.NonEquitySubClass1
        + AsstClss  : String
    }
    ISO20022.Auth045001.AssetClassAndSubClassIdentification2 *-- ISO20022.Auth045001.NonEquitySubClass1
    class ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth045001.SupplementaryData1~
        # NonEqtyTrnsprncyData  : global::System.Collections.Generic.List~ISO20022.Auth045001.TransparencyDataReport20~
        # RptHdr  : ISO20022.Auth045001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03 *-- ISO20022.Auth045001.SupplementaryData1
    ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03 *-- ISO20022.Auth045001.TransparencyDataReport20
    ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03 *-- ISO20022.Auth045001.SecuritiesMarketReportHeader1
    class ISO20022.Auth045001.InstrumentAndSubClassIdentification2 {
        + FinInstrmClssfctn  : String
        + DerivSubClss  : ISO20022.Auth045001.NonEquitySubClass1
        + ISIN  : String
    }
    ISO20022.Auth045001.InstrumentAndSubClassIdentification2 *-- ISO20022.Auth045001.NonEquitySubClass1
    class ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice {
        + AsstClssAndSubClss  : ISO20022.Auth045001.AssetClassAndSubClassIdentification2
        + ISINAndSubClss  : ISO20022.Auth045001.InstrumentAndSubClassIdentification2
    }
    ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice *-- ISO20022.Auth045001.AssetClassAndSubClassIdentification2
    ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice *-- ISO20022.Auth045001.InstrumentAndSubClassIdentification2
    class ISO20022.Auth045001.NonEquityAssetClass1Code {
        SFPS = 
        ETNS = 
        ETCS = 
        BOND = 
        C10D = 
        COMD = 
        CFDS = 
        CRDV = 
        EMAL = 
        EADV = 
        EQDV = 
        FEXD = 
        IRDV = 
        SDRV = 
    }
    class ISO20022.Auth045001.NonEquityInstrumentReportingClassification1Code {
        ETNS = 
        ETCS = 
        BOND = 
        EMAL = 
        DERV = 
        SDRV = 
        SFPS = 
    }
    class ISO20022.Auth045001.NonEquitySubClass1 {
        + SgmttnCrit  : global::System.Collections.Generic.List~ISO20022.Auth045001.NonEquitySubClassSegmentationCriterion1~
        + Desc  : String
    }
    ISO20022.Auth045001.NonEquitySubClass1 *-- ISO20022.Auth045001.NonEquitySubClassSegmentationCriterion1
    class ISO20022.Auth045001.NonEquitySubClassSegmentationCriteria1Code {
        UTYP = 
        REOU = 
        UIRT = 
        UINS = 
        UIDX = 
        UISC = 
        TOUB = 
        IOUB = 
        TTMB = 
        NCSW = 
        TTMS = 
        SBPD = 
        SACL = 
        SRTC = 
        ISPT = 
        SSRF = 
        PRMT = 
        TTMO = 
        ISIN = 
        INC2 = 
        INC1 = 
        IRTC = 
        IIND = 
        FSPD = 
        FNC2 = 
        FNC1 = 
        EQUT = 
        DTYP = 
        DCSL = 
        NCCR = 
        CTYP = 
        NCCO = 
        CNC2 = 
        CNC1 = 
        BSPD = 
        ASCL = 
    }
    class ISO20022.Auth045001.NonEquitySubClassSegmentationCriterion1 {
        + CritVal  : String
        + CritNm  : String
    }
    class ISO20022.Auth045001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth045001.Period4Choice {
        + FrDtToDt  : ISO20022.Auth045001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Auth045001.Period4Choice *-- ISO20022.Auth045001.Period2
    class ISO20022.Auth045001.SecuritiesMarketReportHeader1 {
        + SubmissnDtTm  : DateTime
        + RptgPrd  : ISO20022.Auth045001.Period4Choice
        + RptgNtty  : ISO20022.Auth045001.TradingVenueIdentification1Choice
    }
    ISO20022.Auth045001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth045001.Period4Choice
    ISO20022.Auth045001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth045001.TradingVenueIdentification1Choice
    class ISO20022.Auth045001.StatisticsTransparency2 {
        + TtlVolOfTxsExctd  : Decimal
        + TtlNbOfTxsExctd  : Decimal
    }
    class ISO20022.Auth045001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth045001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth045001.SupplementaryData1 *-- ISO20022.Auth045001.SupplementaryDataEnvelope1
    class ISO20022.Auth045001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth045001.TonsOrCurrency2Choice {
        + Amt  : ISO20022.Auth045001.ActiveOrHistoricCurrencyAndAmount
        + Nb  : Decimal
    }
    ISO20022.Auth045001.TonsOrCurrency2Choice *-- ISO20022.Auth045001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Auth045001.TradingVenue2Code {
        CTPS = 
        APPA = 
    }
    class ISO20022.Auth045001.TradingVenueIdentification1Choice {
        + Othr  : ISO20022.Auth045001.TradingVenueIdentification2
        + NtlCmptntAuthrty  : String
        + MktIdCd  : String
    }
    ISO20022.Auth045001.TradingVenueIdentification1Choice *-- ISO20022.Auth045001.TradingVenueIdentification2
    class ISO20022.Auth045001.TradingVenueIdentification2 {
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Auth045001.TransparencyDataReport20 {
        + Sttstcs  : ISO20022.Auth045001.StatisticsTransparency2
        + PstTradInstrmSzSpcfcThrshld  : ISO20022.Auth045001.TonsOrCurrency2Choice
        + PreTradInstrmSzSpcfcThrshld  : ISO20022.Auth045001.TonsOrCurrency2Choice
        + PstTradLrgInScaleThrshld  : ISO20022.Auth045001.TonsOrCurrency2Choice
        + PreTradLrgInScaleThrshld  : ISO20022.Auth045001.TonsOrCurrency2Choice
        + Lqdty  : String
        + RptgPrd  : ISO20022.Auth045001.Period4Choice
        + TradgVn  : String
        + FullNm  : String
        + Id  : ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice
        + TechRcrdId  : String
    }
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.StatisticsTransparency2
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.TonsOrCurrency2Choice
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.TonsOrCurrency2Choice
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.TonsOrCurrency2Choice
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.TonsOrCurrency2Choice
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.Period4Choice
    ISO20022.Auth045001.TransparencyDataReport20 *-- ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice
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

## Value ISO20022.Auth045001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth045001.AssetClassAndSubClassIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmClssfctn|String||XmlElement()||
|+|DerivSubClss|ISO20022.Auth045001.NonEquitySubClass1||XmlElement()||
|+|AsstClss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DerivSubClss))|

---

## Type ISO20022.Auth045001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmRptgNonEqtyTradgActvtyRslt|ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmRptgNonEqtyTradgActvtyRslt))|

---

## Entity ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth045001.SupplementaryData1>||XmlElement()||
|#|NonEqtyTrnsprncyData|global::System.Collections.Generic.List<ISO20022.Auth045001.TransparencyDataReport20>||XmlElement()||
|#|RptHdr|ISO20022.Auth045001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NonEqtyTrnsprncyData""",NonEqtyTrnsprncyData),validList("""NonEqtyTrnsprncyData""",NonEqtyTrnsprncyData),validElement(NonEqtyTrnsprncyData),validElement(RptHdr))|

---

## Value ISO20022.Auth045001.InstrumentAndSubClassIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmClssfctn|String||XmlElement()||
|+|DerivSubClss|ISO20022.Auth045001.NonEquitySubClass1||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DerivSubClss),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AsstClssAndSubClss|ISO20022.Auth045001.AssetClassAndSubClassIdentification2||XmlElement()||
|+|ISINAndSubClss|ISO20022.Auth045001.InstrumentAndSubClassIdentification2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AsstClssAndSubClss),validElement(ISINAndSubClss),validChoice(AsstClssAndSubClss,ISINAndSubClss))|

---

## Enum ISO20022.Auth045001.NonEquityAssetClass1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SFPS|Int32||XmlEnum("""SFPS""")||
||ETNS|Int32||XmlEnum("""ETNS""")||
||ETCS|Int32||XmlEnum("""ETCS""")||
||BOND|Int32||XmlEnum("""BOND""")||
||C10D|Int32||XmlEnum("""C10D""")||
||COMD|Int32||XmlEnum("""COMD""")||
||CFDS|Int32||XmlEnum("""CFDS""")||
||CRDV|Int32||XmlEnum("""CRDV""")||
||EMAL|Int32||XmlEnum("""EMAL""")||
||EADV|Int32||XmlEnum("""EADV""")||
||EQDV|Int32||XmlEnum("""EQDV""")||
||FEXD|Int32||XmlEnum("""FEXD""")||
||IRDV|Int32||XmlEnum("""IRDV""")||
||SDRV|Int32||XmlEnum("""SDRV""")||

---

## Enum ISO20022.Auth045001.NonEquityInstrumentReportingClassification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ETNS|Int32||XmlEnum("""ETNS""")||
||ETCS|Int32||XmlEnum("""ETCS""")||
||BOND|Int32||XmlEnum("""BOND""")||
||EMAL|Int32||XmlEnum("""EMAL""")||
||DERV|Int32||XmlEnum("""DERV""")||
||SDRV|Int32||XmlEnum("""SDRV""")||
||SFPS|Int32||XmlEnum("""SFPS""")||

---

## Value ISO20022.Auth045001.NonEquitySubClass1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgmttnCrit|global::System.Collections.Generic.List<ISO20022.Auth045001.NonEquitySubClassSegmentationCriterion1>||XmlElement()||
|+|Desc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""SgmttnCrit""",SgmttnCrit),validList("""SgmttnCrit""",SgmttnCrit),validElement(SgmttnCrit))|

---

## Enum ISO20022.Auth045001.NonEquitySubClassSegmentationCriteria1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UTYP|Int32||XmlEnum("""UTYP""")||
||REOU|Int32||XmlEnum("""REOU""")||
||UIRT|Int32||XmlEnum("""UIRT""")||
||UINS|Int32||XmlEnum("""UINS""")||
||UIDX|Int32||XmlEnum("""UIDX""")||
||UISC|Int32||XmlEnum("""UISC""")||
||TOUB|Int32||XmlEnum("""TOUB""")||
||IOUB|Int32||XmlEnum("""IOUB""")||
||TTMB|Int32||XmlEnum("""TTMB""")||
||NCSW|Int32||XmlEnum("""NCSW""")||
||TTMS|Int32||XmlEnum("""TTMS""")||
||SBPD|Int32||XmlEnum("""SBPD""")||
||SACL|Int32||XmlEnum("""SACL""")||
||SRTC|Int32||XmlEnum("""SRTC""")||
||ISPT|Int32||XmlEnum("""ISPT""")||
||SSRF|Int32||XmlEnum("""SSRF""")||
||PRMT|Int32||XmlEnum("""PRMT""")||
||TTMO|Int32||XmlEnum("""TTMO""")||
||ISIN|Int32||XmlEnum("""ISIN""")||
||INC2|Int32||XmlEnum("""INC2""")||
||INC1|Int32||XmlEnum("""INC1""")||
||IRTC|Int32||XmlEnum("""IRTC""")||
||IIND|Int32||XmlEnum("""IIND""")||
||FSPD|Int32||XmlEnum("""FSPD""")||
||FNC2|Int32||XmlEnum("""FNC2""")||
||FNC1|Int32||XmlEnum("""FNC1""")||
||EQUT|Int32||XmlEnum("""EQUT""")||
||DTYP|Int32||XmlEnum("""DTYP""")||
||DCSL|Int32||XmlEnum("""DCSL""")||
||NCCR|Int32||XmlEnum("""NCCR""")||
||CTYP|Int32||XmlEnum("""CTYP""")||
||NCCO|Int32||XmlEnum("""NCCO""")||
||CNC2|Int32||XmlEnum("""CNC2""")||
||CNC1|Int32||XmlEnum("""CNC1""")||
||BSPD|Int32||XmlEnum("""BSPD""")||
||ASCL|Int32||XmlEnum("""ASCL""")||

---

## Value ISO20022.Auth045001.NonEquitySubClassSegmentationCriterion1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CritVal|String||XmlElement()||
|+|CritNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth045001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth045001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Auth045001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Value ISO20022.Auth045001.SecuritiesMarketReportHeader1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmissnDtTm|DateTime||XmlElement()||
|+|RptgPrd|ISO20022.Auth045001.Period4Choice||XmlElement()||
|+|RptgNtty|ISO20022.Auth045001.TradingVenueIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgPrd),validElement(RptgNtty))|

---

## Value ISO20022.Auth045001.StatisticsTransparency2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlVolOfTxsExctd|Decimal||XmlElement()||
|+|TtlNbOfTxsExctd|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth045001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth045001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth045001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth045001.TonsOrCurrency2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Auth045001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|Nb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Nb))|

---

## Enum ISO20022.Auth045001.TradingVenue2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTPS|Int32||XmlEnum("""CTPS""")||
||APPA|Int32||XmlEnum("""APPA""")||

---

## Value ISO20022.Auth045001.TradingVenueIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth045001.TradingVenueIdentification2||XmlElement()||
|+|NtlCmptntAuthrty|String||XmlElement()||
|+|MktIdCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""NtlCmptntAuthrty""",NtlCmptntAuthrty,"""[A-Z]{2,2)"""),validPattern("""MktIdCd""",MktIdCd,"""[A-Z0-9]{4,4)"""),validChoice(Othr,NtlCmptntAuthrty,MktIdCd))|

---

## Value ISO20022.Auth045001.TradingVenueIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth045001.TransparencyDataReport20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sttstcs|ISO20022.Auth045001.StatisticsTransparency2||XmlElement()||
|+|PstTradInstrmSzSpcfcThrshld|ISO20022.Auth045001.TonsOrCurrency2Choice||XmlElement()||
|+|PreTradInstrmSzSpcfcThrshld|ISO20022.Auth045001.TonsOrCurrency2Choice||XmlElement()||
|+|PstTradLrgInScaleThrshld|ISO20022.Auth045001.TonsOrCurrency2Choice||XmlElement()||
|+|PreTradLrgInScaleThrshld|ISO20022.Auth045001.TonsOrCurrency2Choice||XmlElement()||
|+|Lqdty|String||XmlElement()||
|+|RptgPrd|ISO20022.Auth045001.Period4Choice||XmlElement()||
|+|TradgVn|String||XmlElement()||
|+|FullNm|String||XmlElement()||
|+|Id|ISO20022.Auth045001.InstrumentOrSubClassIdentification2Choice||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sttstcs),validElement(PstTradInstrmSzSpcfcThrshld),validElement(PreTradInstrmSzSpcfcThrshld),validElement(PstTradLrgInScaleThrshld),validElement(PreTradLrgInScaleThrshld),validElement(RptgPrd),validPattern("""TradgVn""",TradgVn,"""[A-Z0-9]{4,4)"""),validElement(Id))|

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

