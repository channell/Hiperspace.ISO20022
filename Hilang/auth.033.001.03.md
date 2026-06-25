# auth.033.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth033001.AssetClassSubProductType19Code {
        NDLV = 
        DLVR = 
    }
    class ISO20022.Auth033001.BenchmarkCurveName2Code {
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
    class ISO20022.Auth033001.BenchmarkCurveName5Choice {
        + Nm  : String
        + Indx  : String
    }
    class ISO20022.Auth033001.BondDerivative2 {
        + IssncDt  : DateTime
        + MtrtyDt  : DateTime
        + Issr  : String
    }
    class ISO20022.Auth033001.BondType1Code {
        OTHR = 
        CVDB = 
        CRPB = 
        CVTB = 
        OEPB = 
        EUSB = 
    }
    class ISO20022.Auth033001.CommodityDerivative2Choice {
        + Nrgy  : ISO20022.Auth033001.CommodityDerivative6
        + Frght  : ISO20022.Auth033001.CommodityDerivative5
    }
    ISO20022.Auth033001.CommodityDerivative2Choice *-- ISO20022.Auth033001.CommodityDerivative6
    ISO20022.Auth033001.CommodityDerivative2Choice *-- ISO20022.Auth033001.CommodityDerivative5
    class ISO20022.Auth033001.CommodityDerivative4 {
        + NtnlCcy  : String
        + ClssSpcfc  : ISO20022.Auth033001.CommodityDerivative2Choice
    }
    ISO20022.Auth033001.CommodityDerivative4 *-- ISO20022.Auth033001.CommodityDerivative2Choice
    class ISO20022.Auth033001.CommodityDerivative5 {
        + AvrgTmChrtr  : String
        + Sz  : String
    }
    class ISO20022.Auth033001.CommodityDerivative6 {
        + SttlmLctn  : String
    }
    class ISO20022.Auth033001.ContractForDifference2 {
        + NtnlCcy2  : String
        + NtnlCcy1  : String
        + UndrlygTp  : String
    }
    class ISO20022.Auth033001.CreditDefaultSwapDerivative5 {
        + UndrlygCdtDfltSwpIndx  : ISO20022.Auth033001.CreditDefaultSwapIndex3
        + UndrlygCdtDfltSwpId  : String
    }
    ISO20022.Auth033001.CreditDefaultSwapDerivative5 *-- ISO20022.Auth033001.CreditDefaultSwapIndex3
    class ISO20022.Auth033001.CreditDefaultSwapDerivative6 {
        + SnglNm  : ISO20022.Auth033001.CreditDefaultSwapSingleName2
        + OblgtnId  : String
        + UndrlygCdtDfltSwpId  : String
    }
    ISO20022.Auth033001.CreditDefaultSwapDerivative6 *-- ISO20022.Auth033001.CreditDefaultSwapSingleName2
    class ISO20022.Auth033001.CreditDefaultSwapIndex3 {
        + NtnlCcy  : String
        + NxtRollDt  : DateTime
        + RollMnth  : global::System.Collections.Generic.List~Decimal~
        + Vrsn  : Decimal
        + Srs  : Decimal
        + UndrlygIndxNm  : String
        + UndrlygIndxId  : String
    }
    class ISO20022.Auth033001.CreditDefaultSwapSingleName2 {
        + NtnlCcy  : String
        + RefPty  : ISO20022.Auth033001.DerivativePartyIdentification1Choice
        + SvrgnIssr  : String
    }
    ISO20022.Auth033001.CreditDefaultSwapSingleName2 *-- ISO20022.Auth033001.DerivativePartyIdentification1Choice
    class ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice {
        + CdtDfltSwpIndxDeriv  : ISO20022.Auth033001.CreditDefaultSwapDerivative5
        + SnglNmCdtDfltSwpDeriv  : ISO20022.Auth033001.CreditDefaultSwapDerivative6
        + CdtDfltSwpIndx  : ISO20022.Auth033001.CreditDefaultSwapIndex3
        + SnglNmCdtDfltSwp  : ISO20022.Auth033001.CreditDefaultSwapSingleName2
    }
    ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice *-- ISO20022.Auth033001.CreditDefaultSwapDerivative5
    ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice *-- ISO20022.Auth033001.CreditDefaultSwapDerivative6
    ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice *-- ISO20022.Auth033001.CreditDefaultSwapIndex3
    ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice *-- ISO20022.Auth033001.CreditDefaultSwapSingleName2
    class ISO20022.Auth033001.DebtInstrument5 {
        + IssncDt  : DateTime
        + Tp  : String
    }
    class ISO20022.Auth033001.Derivative3Choice {
        + EmssnAllwnc  : String
        + Cdt  : ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice
        + CtrctForDiff  : ISO20022.Auth033001.ContractForDifference2
        + Eqty  : ISO20022.Auth033001.EquityDerivative2
        + FX  : ISO20022.Auth033001.ForeignExchangeDerivative2
        + IntrstRate  : ISO20022.Auth033001.InterestRateDerivative5
        + Cmmdty  : ISO20022.Auth033001.CommodityDerivative4
    }
    ISO20022.Auth033001.Derivative3Choice *-- ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice
    ISO20022.Auth033001.Derivative3Choice *-- ISO20022.Auth033001.ContractForDifference2
    ISO20022.Auth033001.Derivative3Choice *-- ISO20022.Auth033001.EquityDerivative2
    ISO20022.Auth033001.Derivative3Choice *-- ISO20022.Auth033001.ForeignExchangeDerivative2
    ISO20022.Auth033001.Derivative3Choice *-- ISO20022.Auth033001.InterestRateDerivative5
    ISO20022.Auth033001.Derivative3Choice *-- ISO20022.Auth033001.CommodityDerivative4
    class ISO20022.Auth033001.DerivativePartyIdentification1Choice {
        + LEI  : String
        + CtrySubDvsn  : String
        + Ctry  : String
    }
    class ISO20022.Auth033001.EmissionAllowanceProductType1Code {
        OTHR = 
        CERE = 
        ERUE = 
        EUAE = 
        EUAA = 
    }
    class ISO20022.Auth033001.EquityDerivative2 {
        + Param  : String
        + UndrlygTp  : ISO20022.Auth033001.EquityDerivative3Choice
    }
    ISO20022.Auth033001.EquityDerivative2 *-- ISO20022.Auth033001.EquityDerivative3Choice
    class ISO20022.Auth033001.EquityDerivative3Choice {
        + Othr  : String
        + SnglNm  : String
        + Indx  : String
        + Bskt  : String
    }
    class ISO20022.Auth033001.EquityReturnParameter1Code {
        PRBP = 
        PRVO = 
        PRVA = 
        PRDV = 
    }
    class ISO20022.Auth033001.FinancialInstrumentContractType1Code {
        FWOS = 
        FFAS = 
        PSWP = 
        FONS = 
        SWPT = 
        SWAP = 
        SPDB = 
        OTHR = 
        OPTN = 
        FUTR = 
        FRAS = 
        FORW = 
        CFDS = 
    }
    class ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth033001.SupplementaryData1~
        # NonEqtyTrnsprncyData  : global::System.Collections.Generic.List~ISO20022.Auth033001.TransparencyDataReport21~
        # RptHdr  : ISO20022.Auth033001.SecuritiesMarketReportHeader1
    }
    ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03 *-- ISO20022.Auth033001.SupplementaryData1
    ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03 *-- ISO20022.Auth033001.TransparencyDataReport21
    ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03 *-- ISO20022.Auth033001.SecuritiesMarketReportHeader1
    class ISO20022.Auth033001.FloatingInterestRate8 {
        + Term  : ISO20022.Auth033001.InterestRateContractTerm2
        + RefRate  : ISO20022.Auth033001.BenchmarkCurveName5Choice
    }
    ISO20022.Auth033001.FloatingInterestRate8 *-- ISO20022.Auth033001.InterestRateContractTerm2
    ISO20022.Auth033001.FloatingInterestRate8 *-- ISO20022.Auth033001.BenchmarkCurveName5Choice
    class ISO20022.Auth033001.ForeignExchangeDerivative2 {
        + CtrctSubTp  : String
    }
    class ISO20022.Auth033001.InflationIndex1Choice {
        + Nm  : String
        + ISIN  : String
    }
    class ISO20022.Auth033001.InterestRateContractTerm2 {
        + Val  : Decimal
        + Unit  : String
    }
    class ISO20022.Auth033001.InterestRateDerivative2Choice {
        + Othr  : String
        + SwpRltd  : String
    }
    class ISO20022.Auth033001.InterestRateDerivative5 {
        + IntrstRateRef  : ISO20022.Auth033001.FloatingInterestRate8
        + InfltnIndx  : ISO20022.Auth033001.InflationIndex1Choice
        + UndrlygSwpMtrtyDt  : DateTime
        + SwptnNtnlCcy  : String
        + UndrlygBd  : ISO20022.Auth033001.BondDerivative2
        + UndrlygTp  : ISO20022.Auth033001.InterestRateDerivative2Choice
    }
    ISO20022.Auth033001.InterestRateDerivative5 *-- ISO20022.Auth033001.FloatingInterestRate8
    ISO20022.Auth033001.InterestRateDerivative5 *-- ISO20022.Auth033001.InflationIndex1Choice
    ISO20022.Auth033001.InterestRateDerivative5 *-- ISO20022.Auth033001.BondDerivative2
    ISO20022.Auth033001.InterestRateDerivative5 *-- ISO20022.Auth033001.InterestRateDerivative2Choice
    class ISO20022.Auth033001.NonEquityInstrumentReportingClassification1Code {
        ETNS = 
        ETCS = 
        BOND = 
        EMAL = 
        DERV = 
        SDRV = 
        SFPS = 
    }
    class ISO20022.Auth033001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth033001.Period4Choice {
        + FrDtToDt  : ISO20022.Auth033001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Auth033001.Period4Choice *-- ISO20022.Auth033001.Period2
    class ISO20022.Auth033001.RateBasis1Code {
        YEAR = 
        WEEK = 
        MNTH = 
        DAYS = 
    }
    class ISO20022.Auth033001.SecuritiesMarketReportHeader1 {
        + SubmissnDtTm  : DateTime
        + RptgPrd  : ISO20022.Auth033001.Period4Choice
        + RptgNtty  : ISO20022.Auth033001.TradingVenueIdentification1Choice
    }
    ISO20022.Auth033001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth033001.Period4Choice
    ISO20022.Auth033001.SecuritiesMarketReportHeader1 *-- ISO20022.Auth033001.TradingVenueIdentification1Choice
    class ISO20022.Auth033001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth033001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth033001.SupplementaryData1 *-- ISO20022.Auth033001.SupplementaryDataEnvelope1
    class ISO20022.Auth033001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth033001.SwapType1Code {
        OSMC = 
        IFSC = 
        FFMC = 
        FFSC = 
        IFMC = 
        XXMC = 
        XXSC = 
        XFMC = 
        XFSC = 
        OSSC = 
    }
    class ISO20022.Auth033001.TradingVenue2Code {
        CTPS = 
        APPA = 
    }
    class ISO20022.Auth033001.TradingVenueIdentification1Choice {
        + Othr  : ISO20022.Auth033001.TradingVenueIdentification2
        + NtlCmptntAuthrty  : String
        + MktIdCd  : String
    }
    ISO20022.Auth033001.TradingVenueIdentification1Choice *-- ISO20022.Auth033001.TradingVenueIdentification2
    class ISO20022.Auth033001.TradingVenueIdentification2 {
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Auth033001.TransparencyDataReport21 {
        + Deriv  : ISO20022.Auth033001.Derivative3Choice
        + EmssnAllwncTp  : String
        + Bd  : ISO20022.Auth033001.DebtInstrument5
        + DerivCtrctTp  : String
        + UndrlygInstrmAsstClss  : String
        + FinInstrmClssfctn  : String
        + MtrtyDt  : DateTime
        + RptgDt  : DateTime
        + TradgVn  : String
        + FullNm  : String
        + Id  : String
        + TechRcrdId  : String
    }
    ISO20022.Auth033001.TransparencyDataReport21 *-- ISO20022.Auth033001.Derivative3Choice
    ISO20022.Auth033001.TransparencyDataReport21 *-- ISO20022.Auth033001.DebtInstrument5
    class ISO20022.Auth033001.UnderlyingContractForDifferenceType3Code {
        OTHR = 
        OPEQ = 
        FTEQ = 
        EQUI = 
        EMAL = 
        CURR = 
        COMM = 
        BOND = 
    }
    class ISO20022.Auth033001.UnderlyingEquityType3Code {
        BSKT = 
    }
    class ISO20022.Auth033001.UnderlyingEquityType4Code {
        VOLI = 
        OTHR = 
        DIVI = 
        STIX = 
    }
    class ISO20022.Auth033001.UnderlyingEquityType5Code {
        DVSE = 
        SHRS = 
        ETFS = 
        OTHR = 
    }
    class ISO20022.Auth033001.UnderlyingEquityType6Code {
        VOLI = 
        STIX = 
        DVSE = 
        SHRS = 
        OTHR = 
        ETFS = 
        DIVI = 
        BSKT = 
    }
    class ISO20022.Auth033001.UnderlyingInterestRateType3Code {
        IFUT = 
        INTR = 
        BNDF = 
        BOND = 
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

## Enum ISO20022.Auth033001.AssetClassSubProductType19Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NDLV|Int32||XmlEnum("""NDLV""")||
||DLVR|Int32||XmlEnum("""DLVR""")||

---

## Enum ISO20022.Auth033001.BenchmarkCurveName2Code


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

## Value ISO20022.Auth033001.BenchmarkCurveName5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Indx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Nm,Indx))|

---

## Value ISO20022.Auth033001.BondDerivative2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IssncDt|DateTime||XmlElement()||
|+|MtrtyDt|DateTime||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""))|

---

## Enum ISO20022.Auth033001.BondType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CVDB|Int32||XmlEnum("""CVDB""")||
||CRPB|Int32||XmlEnum("""CRPB""")||
||CVTB|Int32||XmlEnum("""CVTB""")||
||OEPB|Int32||XmlEnum("""OEPB""")||
||EUSB|Int32||XmlEnum("""EUSB""")||

---

## Value ISO20022.Auth033001.CommodityDerivative2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nrgy|ISO20022.Auth033001.CommodityDerivative6||XmlElement()||
|+|Frght|ISO20022.Auth033001.CommodityDerivative5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Nrgy),validElement(Frght),validChoice(Nrgy,Frght))|

---

## Value ISO20022.Auth033001.CommodityDerivative4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtnlCcy|String||XmlElement()||
|+|ClssSpcfc|ISO20022.Auth033001.CommodityDerivative2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NtnlCcy""",NtnlCcy,"""[A-Z]{3,3}"""),validElement(ClssSpcfc))|

---

## Value ISO20022.Auth033001.CommodityDerivative5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvrgTmChrtr|String||XmlElement()||
|+|Sz|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.CommodityDerivative6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmLctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.ContractForDifference2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtnlCcy2|String||XmlElement()||
|+|NtnlCcy1|String||XmlElement()||
|+|UndrlygTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NtnlCcy2""",NtnlCcy2,"""[A-Z]{3,3}"""),validPattern("""NtnlCcy1""",NtnlCcy1,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth033001.CreditDefaultSwapDerivative5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygCdtDfltSwpIndx|ISO20022.Auth033001.CreditDefaultSwapIndex3||XmlElement()||
|+|UndrlygCdtDfltSwpId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygCdtDfltSwpIndx),validPattern("""UndrlygCdtDfltSwpId""",UndrlygCdtDfltSwpId,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Auth033001.CreditDefaultSwapDerivative6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SnglNm|ISO20022.Auth033001.CreditDefaultSwapSingleName2||XmlElement()||
|+|OblgtnId|String||XmlElement()||
|+|UndrlygCdtDfltSwpId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SnglNm),validPattern("""OblgtnId""",OblgtnId,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validPattern("""UndrlygCdtDfltSwpId""",UndrlygCdtDfltSwpId,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Auth033001.CreditDefaultSwapIndex3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtnlCcy|String||XmlElement()||
|+|NxtRollDt|DateTime||XmlElement()||
|+|RollMnth|global::System.Collections.Generic.List<Decimal>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
|+|Srs|Decimal||XmlElement()||
|+|UndrlygIndxNm|String||XmlElement()||
|+|UndrlygIndxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NtnlCcy""",NtnlCcy,"""[A-Z]{3,3}"""),validPattern("""RollMnth""",RollMnth,"""[0-9]{2,2}"""),validListMax("""RollMnth""",RollMnth,12),validPattern("""UndrlygIndxId""",UndrlygIndxId,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Auth033001.CreditDefaultSwapSingleName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtnlCcy|String||XmlElement()||
|+|RefPty|ISO20022.Auth033001.DerivativePartyIdentification1Choice||XmlElement()||
|+|SvrgnIssr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NtnlCcy""",NtnlCcy,"""[A-Z]{3,3}"""),validElement(RefPty))|

---

## Value ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDfltSwpIndxDeriv|ISO20022.Auth033001.CreditDefaultSwapDerivative5||XmlElement()||
|+|SnglNmCdtDfltSwpDeriv|ISO20022.Auth033001.CreditDefaultSwapDerivative6||XmlElement()||
|+|CdtDfltSwpIndx|ISO20022.Auth033001.CreditDefaultSwapIndex3||XmlElement()||
|+|SnglNmCdtDfltSwp|ISO20022.Auth033001.CreditDefaultSwapSingleName2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtDfltSwpIndxDeriv),validElement(SnglNmCdtDfltSwpDeriv),validElement(CdtDfltSwpIndx),validElement(SnglNmCdtDfltSwp),validChoice(CdtDfltSwpIndxDeriv,SnglNmCdtDfltSwpDeriv,CdtDfltSwpIndx,SnglNmCdtDfltSwp))|

---

## Value ISO20022.Auth033001.DebtInstrument5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IssncDt|DateTime||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.Derivative3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EmssnAllwnc|String||XmlElement()||
|+|Cdt|ISO20022.Auth033001.CreditDefaultSwapsDerivative4Choice||XmlElement()||
|+|CtrctForDiff|ISO20022.Auth033001.ContractForDifference2||XmlElement()||
|+|Eqty|ISO20022.Auth033001.EquityDerivative2||XmlElement()||
|+|FX|ISO20022.Auth033001.ForeignExchangeDerivative2||XmlElement()||
|+|IntrstRate|ISO20022.Auth033001.InterestRateDerivative5||XmlElement()||
|+|Cmmdty|ISO20022.Auth033001.CommodityDerivative4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cdt),validElement(CtrctForDiff),validElement(Eqty),validElement(FX),validElement(IntrstRate),validElement(Cmmdty),validChoice(EmssnAllwnc,Cdt,CtrctForDiff,Eqty,FX,IntrstRate,Cmmdty))|

---

## Value ISO20022.Auth033001.DerivativePartyIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|Ctry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""CtrySubDvsn""",CtrySubDvsn,"""[A-Z]{2,2}\-[0-9A-Z]{1,3}"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validChoice(LEI,CtrySubDvsn,Ctry))|

---

## Type ISO20022.Auth033001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmRptgNonEqtyTrnsprncyDataRpt|ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmRptgNonEqtyTrnsprncyDataRpt))|

---

## Enum ISO20022.Auth033001.EmissionAllowanceProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CERE|Int32||XmlEnum("""CERE""")||
||ERUE|Int32||XmlEnum("""ERUE""")||
||EUAE|Int32||XmlEnum("""EUAE""")||
||EUAA|Int32||XmlEnum("""EUAA""")||

---

## Value ISO20022.Auth033001.EquityDerivative2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|UndrlygTp|ISO20022.Auth033001.EquityDerivative3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygTp))|

---

## Value ISO20022.Auth033001.EquityDerivative3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|String||XmlElement()||
|+|SnglNm|String||XmlElement()||
|+|Indx|String||XmlElement()||
|+|Bskt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Othr,SnglNm,Indx,Bskt))|

---

## Enum ISO20022.Auth033001.EquityReturnParameter1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRBP|Int32||XmlEnum("""PRBP""")||
||PRVO|Int32||XmlEnum("""PRVO""")||
||PRVA|Int32||XmlEnum("""PRVA""")||
||PRDV|Int32||XmlEnum("""PRDV""")||

---

## Enum ISO20022.Auth033001.FinancialInstrumentContractType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FWOS|Int32||XmlEnum("""FWOS""")||
||FFAS|Int32||XmlEnum("""FFAS""")||
||PSWP|Int32||XmlEnum("""PSWP""")||
||FONS|Int32||XmlEnum("""FONS""")||
||SWPT|Int32||XmlEnum("""SWPT""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||SPDB|Int32||XmlEnum("""SPDB""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||FRAS|Int32||XmlEnum("""FRAS""")||
||FORW|Int32||XmlEnum("""FORW""")||
||CFDS|Int32||XmlEnum("""CFDS""")||

---

## Entity ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth033001.SupplementaryData1>||XmlElement()||
|#|NonEqtyTrnsprncyData|global::System.Collections.Generic.List<ISO20022.Auth033001.TransparencyDataReport21>||XmlElement()||
|#|RptHdr|ISO20022.Auth033001.SecuritiesMarketReportHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""NonEqtyTrnsprncyData""",NonEqtyTrnsprncyData),validList("""NonEqtyTrnsprncyData""",NonEqtyTrnsprncyData),validElement(NonEqtyTrnsprncyData),validElement(RptHdr))|

---

## Value ISO20022.Auth033001.FloatingInterestRate8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Term|ISO20022.Auth033001.InterestRateContractTerm2||XmlElement()||
|+|RefRate|ISO20022.Auth033001.BenchmarkCurveName5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Term),validElement(RefRate))|

---

## Value ISO20022.Auth033001.ForeignExchangeDerivative2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtrctSubTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.InflationIndex1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""),validChoice(Nm,ISIN))|

---

## Value ISO20022.Auth033001.InterestRateContractTerm2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|Decimal||XmlElement()||
|+|Unit|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.InterestRateDerivative2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|String||XmlElement()||
|+|SwpRltd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Othr,SwpRltd))|

---

## Value ISO20022.Auth033001.InterestRateDerivative5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntrstRateRef|ISO20022.Auth033001.FloatingInterestRate8||XmlElement()||
|+|InfltnIndx|ISO20022.Auth033001.InflationIndex1Choice||XmlElement()||
|+|UndrlygSwpMtrtyDt|DateTime||XmlElement()||
|+|SwptnNtnlCcy|String||XmlElement()||
|+|UndrlygBd|ISO20022.Auth033001.BondDerivative2||XmlElement()||
|+|UndrlygTp|ISO20022.Auth033001.InterestRateDerivative2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntrstRateRef),validElement(InfltnIndx),validPattern("""SwptnNtnlCcy""",SwptnNtnlCcy,"""[A-Z]{3,3)"""),validElement(UndrlygBd),validElement(UndrlygTp))|

---

## Enum ISO20022.Auth033001.NonEquityInstrumentReportingClassification1Code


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

## Value ISO20022.Auth033001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Auth033001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Enum ISO20022.Auth033001.RateBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||DAYS|Int32||XmlEnum("""DAYS""")||

---

## Value ISO20022.Auth033001.SecuritiesMarketReportHeader1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmissnDtTm|DateTime||XmlElement()||
|+|RptgPrd|ISO20022.Auth033001.Period4Choice||XmlElement()||
|+|RptgNtty|ISO20022.Auth033001.TradingVenueIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptgPrd),validElement(RptgNtty))|

---

## Value ISO20022.Auth033001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth033001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth033001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth033001.SwapType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OSMC|Int32||XmlEnum("""OSMC""")||
||IFSC|Int32||XmlEnum("""IFSC""")||
||FFMC|Int32||XmlEnum("""FFMC""")||
||FFSC|Int32||XmlEnum("""FFSC""")||
||IFMC|Int32||XmlEnum("""IFMC""")||
||XXMC|Int32||XmlEnum("""XXMC""")||
||XXSC|Int32||XmlEnum("""XXSC""")||
||XFMC|Int32||XmlEnum("""XFMC""")||
||XFSC|Int32||XmlEnum("""XFSC""")||
||OSSC|Int32||XmlEnum("""OSSC""")||

---

## Enum ISO20022.Auth033001.TradingVenue2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTPS|Int32||XmlEnum("""CTPS""")||
||APPA|Int32||XmlEnum("""APPA""")||

---

## Value ISO20022.Auth033001.TradingVenueIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Auth033001.TradingVenueIdentification2||XmlElement()||
|+|NtlCmptntAuthrty|String||XmlElement()||
|+|MktIdCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""NtlCmptntAuthrty""",NtlCmptntAuthrty,"""[A-Z]{2,2)"""),validPattern("""MktIdCd""",MktIdCd,"""[A-Z0-9]{4,4)"""),validChoice(Othr,NtlCmptntAuthrty,MktIdCd))|

---

## Value ISO20022.Auth033001.TradingVenueIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth033001.TransparencyDataReport21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Deriv|ISO20022.Auth033001.Derivative3Choice||XmlElement()||
|+|EmssnAllwncTp|String||XmlElement()||
|+|Bd|ISO20022.Auth033001.DebtInstrument5||XmlElement()||
|+|DerivCtrctTp|String||XmlElement()||
|+|UndrlygInstrmAsstClss|String||XmlElement()||
|+|FinInstrmClssfctn|String||XmlElement()||
|+|MtrtyDt|DateTime||XmlElement()||
|+|RptgDt|DateTime||XmlElement()||
|+|TradgVn|String||XmlElement()||
|+|FullNm|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|TechRcrdId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Deriv),validElement(Bd),validPattern("""TradgVn""",TradgVn,"""[A-Z0-9]{4,4)"""),validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Auth033001.UnderlyingContractForDifferenceType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||OPEQ|Int32||XmlEnum("""OPEQ""")||
||FTEQ|Int32||XmlEnum("""FTEQ""")||
||EQUI|Int32||XmlEnum("""EQUI""")||
||EMAL|Int32||XmlEnum("""EMAL""")||
||CURR|Int32||XmlEnum("""CURR""")||
||COMM|Int32||XmlEnum("""COMM""")||
||BOND|Int32||XmlEnum("""BOND""")||

---

## Enum ISO20022.Auth033001.UnderlyingEquityType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BSKT|Int32||XmlEnum("""BSKT""")||

---

## Enum ISO20022.Auth033001.UnderlyingEquityType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLI|Int32||XmlEnum("""VOLI""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||DIVI|Int32||XmlEnum("""DIVI""")||
||STIX|Int32||XmlEnum("""STIX""")||

---

## Enum ISO20022.Auth033001.UnderlyingEquityType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DVSE|Int32||XmlEnum("""DVSE""")||
||SHRS|Int32||XmlEnum("""SHRS""")||
||ETFS|Int32||XmlEnum("""ETFS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||

---

## Enum ISO20022.Auth033001.UnderlyingEquityType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLI|Int32||XmlEnum("""VOLI""")||
||STIX|Int32||XmlEnum("""STIX""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||SHRS|Int32||XmlEnum("""SHRS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ETFS|Int32||XmlEnum("""ETFS""")||
||DIVI|Int32||XmlEnum("""DIVI""")||
||BSKT|Int32||XmlEnum("""BSKT""")||

---

## Enum ISO20022.Auth033001.UnderlyingInterestRateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFUT|Int32||XmlEnum("""IFUT""")||
||INTR|Int32||XmlEnum("""INTR""")||
||BNDF|Int32||XmlEnum("""BNDF""")||
||BOND|Int32||XmlEnum("""BOND""")||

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

