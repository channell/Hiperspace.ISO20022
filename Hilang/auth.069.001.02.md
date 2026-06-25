# auth.069.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth069001.ActiveCurrencyAnd24Amount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth069001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth069001.CCPClearedProductReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth069001.SupplementaryData1~
        # ClrdPdct  : global::System.Collections.Generic.List~ISO20022.Auth069001.ClearedProduct2~
    }
    ISO20022.Auth069001.CCPClearedProductReportV02 *-- ISO20022.Auth069001.SupplementaryData1
    ISO20022.Auth069001.CCPClearedProductReportV02 *-- ISO20022.Auth069001.ClearedProduct2
    class ISO20022.Auth069001.ClearedProduct2 {
        + ClrdGrssNtnlAmt  : ISO20022.Auth069001.ActiveCurrencyAnd24Amount
        + TrdsClrd  : Decimal
        + OpnIntrst  : ISO20022.Auth069001.OpenInterest1
        + Pdct  : ISO20022.Auth069001.Product1Choice
        + UvrslPdctId  : ISO20022.Auth069001.GenericIdentification168
        + CCPPdctId  : ISO20022.Auth069001.GenericIdentification168
        + TradgVn  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Auth069001.ClearedProduct2 *-- ISO20022.Auth069001.ActiveCurrencyAnd24Amount
    ISO20022.Auth069001.ClearedProduct2 *-- ISO20022.Auth069001.OpenInterest1
    ISO20022.Auth069001.ClearedProduct2 *-- ISO20022.Auth069001.Product1Choice
    ISO20022.Auth069001.ClearedProduct2 *-- ISO20022.Auth069001.GenericIdentification168
    ISO20022.Auth069001.ClearedProduct2 *-- ISO20022.Auth069001.GenericIdentification168
    class ISO20022.Auth069001.ContractSize1 {
        + Unit  : ISO20022.Auth069001.UnitOfMeasure5Choice
        + LotSz  : Decimal
    }
    ISO20022.Auth069001.ContractSize1 *-- ISO20022.Auth069001.UnitOfMeasure5Choice
    class ISO20022.Auth069001.DefinedAttributes1Choice {
        + ValDfndAttrbts  : ISO20022.Auth069001.FinancialInstrumentAttributes90
        + QtyDfndAttrbts  : ISO20022.Auth069001.FinancialInstrumentAttributes89
    }
    ISO20022.Auth069001.DefinedAttributes1Choice *-- ISO20022.Auth069001.FinancialInstrumentAttributes90
    ISO20022.Auth069001.DefinedAttributes1Choice *-- ISO20022.Auth069001.FinancialInstrumentAttributes89
    class ISO20022.Auth069001.Derivative3 {
        + OptnAttrbts  : ISO20022.Auth069001.Option14
        + DerivUndrlygLeg  : global::System.Collections.Generic.List~ISO20022.Auth069001.DerivativeUnderlyingLeg1~
        + DerivClssfctn  : ISO20022.Auth069001.DerivativeClassification1
    }
    ISO20022.Auth069001.Derivative3 *-- ISO20022.Auth069001.Option14
    ISO20022.Auth069001.Derivative3 *-- ISO20022.Auth069001.DerivativeUnderlyingLeg1
    ISO20022.Auth069001.Derivative3 *-- ISO20022.Auth069001.DerivativeClassification1
    class ISO20022.Auth069001.DerivativeClassification1 {
        + TxTp  : String
        + SubCmmdty  : String
        + SubPdct  : String
        + BasePdct  : String
        + AsstClss  : String
    }
    class ISO20022.Auth069001.DerivativeUnderlyingLeg1 {
        + DfndAttrbts  : ISO20022.Auth069001.DefinedAttributes1Choice
        + CtrctAttrbts  : ISO20022.Auth069001.FinancialInstrumentAttributes88
    }
    ISO20022.Auth069001.DerivativeUnderlyingLeg1 *-- ISO20022.Auth069001.DefinedAttributes1Choice
    ISO20022.Auth069001.DerivativeUnderlyingLeg1 *-- ISO20022.Auth069001.FinancialInstrumentAttributes88
    class ISO20022.Auth069001.ExoticOptionStyle1Code {
        VANI = 
        NOTO = 
        DIGI = 
        BINA = 
    }
    class ISO20022.Auth069001.FinancialInstrument59 {
        + Sctr  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Auth069001.FinancialInstrumentAttributes88 {
        + PmtFrqcy  : String
        + Stdstn  : global::System.Collections.Generic.List~String~
        + CtrctTerm  : ISO20022.Auth069001.InterestRateContractTerm1
    }
    ISO20022.Auth069001.FinancialInstrumentAttributes88 *-- ISO20022.Auth069001.InterestRateContractTerm1
    class ISO20022.Auth069001.FinancialInstrumentAttributes89 {
        + PricCcy  : String
        + UndrlygId  : ISO20022.Auth069001.GenericIdentification165
        + DlvryTp  : String
        + CtrctSz  : ISO20022.Auth069001.ContractSize1
    }
    ISO20022.Auth069001.FinancialInstrumentAttributes89 *-- ISO20022.Auth069001.GenericIdentification165
    ISO20022.Auth069001.FinancialInstrumentAttributes89 *-- ISO20022.Auth069001.ContractSize1
    class ISO20022.Auth069001.FinancialInstrumentAttributes90 {
        + IntrstRateTerms  : String
        + IndxUnit  : String
        + IndxId  : ISO20022.Auth069001.GenericIdentification168
        + UnitVal  : ISO20022.Auth069001.ActiveCurrencyAndAmount
        + Ntnl  : ISO20022.Auth069001.ActiveCurrencyAndAmount
    }
    ISO20022.Auth069001.FinancialInstrumentAttributes90 *-- ISO20022.Auth069001.GenericIdentification168
    ISO20022.Auth069001.FinancialInstrumentAttributes90 *-- ISO20022.Auth069001.ActiveCurrencyAndAmount
    ISO20022.Auth069001.FinancialInstrumentAttributes90 *-- ISO20022.Auth069001.ActiveCurrencyAndAmount
    class ISO20022.Auth069001.Frequency11Code {
        CRED = 
        WEEK = 
        UPFR = 
        MIAN = 
        QURT = 
        OVNG = 
        EXPI = 
        MNTH = 
        DAIL = 
        YEAR = 
    }
    class ISO20022.Auth069001.GeneralCollateral2 {
        + ElgblFinInstrmId  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Auth069001.GenericIdentification165 {
        + SchmeNm  : String
        + Issr  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Auth069001.GenericIdentification168 {
        + SchmeNm  : String
        + Issr  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Auth069001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Auth069001.InterestComputationMethod2Code {
        NARR = 
        A014 = 
        A013 = 
        A012 = 
        A011 = 
        A010 = 
        A009 = 
        A008 = 
        A007 = 
        A006 = 
        A005 = 
        A004 = 
        A003 = 
        A002 = 
        A001 = 
    }
    class ISO20022.Auth069001.InterestRateContractTerm1 {
        + Val  : Decimal
        + Unit  : String
    }
    class ISO20022.Auth069001.OpenInterest1 {
        + NbOfLots  : Decimal
        + GrssNtnlAmt  : ISO20022.Auth069001.ActiveCurrencyAnd24Amount
    }
    ISO20022.Auth069001.OpenInterest1 *-- ISO20022.Auth069001.ActiveCurrencyAnd24Amount
    class ISO20022.Auth069001.Option14 {
        + EvtTp  : ISO20022.Auth069001.OptionEvent2
        + BrrrInd  : String
        + OptnTp  : String
        + OptnStyle  : String
        + XprtnStyle  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Auth069001.Option14 *-- ISO20022.Auth069001.OptionEvent2
    class ISO20022.Auth069001.OptionEvent2 {
        + Desc  : String
        + Tp  : ISO20022.Auth069001.OptionEventType1Choice
    }
    ISO20022.Auth069001.OptionEvent2 *-- ISO20022.Auth069001.OptionEventType1Choice
    class ISO20022.Auth069001.OptionEventType1Choice {
        + Prtry  : ISO20022.Auth069001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Auth069001.OptionEventType1Choice *-- ISO20022.Auth069001.GenericIdentification36
    class ISO20022.Auth069001.OptionEventType1Code {
        TRIG = 
        OTHR = 
        KNOC = 
        KNIN = 
        CONF = 
        CLST = 
    }
    class ISO20022.Auth069001.OptionStyle5Code {
        EURO = 
        BERM = 
        ASIA = 
        AMER = 
    }
    class ISO20022.Auth069001.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Auth069001.PhysicalTransferType4Code {
        CASH = 
        OPTL = 
        PHYS = 
    }
    class ISO20022.Auth069001.Product1Choice {
        + Scty  : ISO20022.Auth069001.FinancialInstrument59
        + SctiesFincgTx  : ISO20022.Auth069001.RepurchaseAgreement3
        + Deriv  : ISO20022.Auth069001.Derivative3
    }
    ISO20022.Auth069001.Product1Choice *-- ISO20022.Auth069001.FinancialInstrument59
    ISO20022.Auth069001.Product1Choice *-- ISO20022.Auth069001.RepurchaseAgreement3
    ISO20022.Auth069001.Product1Choice *-- ISO20022.Auth069001.Derivative3
    class ISO20022.Auth069001.ProductClassification1 {
        + TxTp  : String
        + SubCmmdty  : String
        + SubPdct  : String
        + BasePdct  : String
        + AsstClss  : String
    }
    class ISO20022.Auth069001.RateBasis1Code {
        YEAR = 
        WEEK = 
        MNTH = 
        DAYS = 
    }
    class ISO20022.Auth069001.RepurchaseAgreement3 {
        + TrptyAgt  : String
        + RpAgrmtTp  : ISO20022.Auth069001.RepurchaseAgreementType1Choice
        + PdctClssfctn  : ISO20022.Auth069001.ProductClassification1
    }
    ISO20022.Auth069001.RepurchaseAgreement3 *-- ISO20022.Auth069001.RepurchaseAgreementType1Choice
    ISO20022.Auth069001.RepurchaseAgreement3 *-- ISO20022.Auth069001.ProductClassification1
    class ISO20022.Auth069001.RepurchaseAgreementType1Choice {
        + GnlColl  : ISO20022.Auth069001.GeneralCollateral2
        + SpcfcColl  : ISO20022.Auth069001.SpecificCollateral2
    }
    ISO20022.Auth069001.RepurchaseAgreementType1Choice *-- ISO20022.Auth069001.GeneralCollateral2
    ISO20022.Auth069001.RepurchaseAgreementType1Choice *-- ISO20022.Auth069001.SpecificCollateral2
    class ISO20022.Auth069001.SchemeIdentificationType1Code {
        CLIM = 
        POSI = 
        COLL = 
        MARG = 
    }
    class ISO20022.Auth069001.SpecificCollateral2 {
        + FinInstrmId  : ISO20022.Auth069001.FinancialInstrument59
    }
    ISO20022.Auth069001.SpecificCollateral2 *-- ISO20022.Auth069001.FinancialInstrument59
    class ISO20022.Auth069001.Standardisation1Code {
        STAN = 
        NSTA = 
        FLEX = 
    }
    class ISO20022.Auth069001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth069001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth069001.SupplementaryData1 *-- ISO20022.Auth069001.SupplementaryDataEnvelope1
    class ISO20022.Auth069001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth069001.UnitOfMeasure5Choice {
        + Prtry  : ISO20022.Auth069001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Auth069001.UnitOfMeasure5Choice *-- ISO20022.Auth069001.GenericIdentification36
    class ISO20022.Auth069001.UnitOfMeasure8Code {
        USTN = 
        FUTU = 
        IPNT = 
        INCH = 
        HUWG = 
        HECT = 
        GRAM = 
        GBQA = 
        GBPI = 
        GBOU = 
        GBGA = 
        GGEU = 
        FOOT = 
        ENVO = 
        ENVC = 
        DMET = 
        DGEU = 
        DAYS = 
        CBME = 
        CLRT = 
        CEER = 
        CMET = 
        CELI = 
        BUSL = 
        BDFT = 
        BCUF = 
        BARL = 
        ARES = 
        ACCY = 
        ALOW = 
        ACRE = 
        YARD = 
        USQA = 
        USPI = 
        USOU = 
        UCWT = 
        USGA = 
        OZTR = 
        TOCD = 
        TONS = 
        THMS = 
        SQYA = 
        SMIL = 
        SQMI = 
        SMET = 
        SQKI = 
        SQIN = 
        SQFO = 
        SCMT = 
        SHAS = 
        PWRD = 
        PUND = 
        PIEC = 
        MBTU = 
        MIBA = 
        MMET = 
        MILI = 
        MILE = 
        TONE = 
        METR = 
        MWYC = 
        MMOC = 
        MWMC = 
        MWHC = 
        MWHO = 
        MWDC = 
        LITR = 
        KWYC = 
        KWMC = 
        KMOC = 
        KWHC = 
        KWHO = 
        KWDC = 
        KMET = 
        KILO = 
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

## Value ISO20022.Auth069001.ActiveCurrencyAnd24Amount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth069001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Entity ISO20022.Auth069001.CCPClearedProductReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth069001.SupplementaryData1>||XmlElement()||
|#|ClrdPdct|global::System.Collections.Generic.List<ISO20022.Auth069001.ClearedProduct2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""ClrdPdct""",ClrdPdct),validList("""ClrdPdct""",ClrdPdct),validElement(ClrdPdct))|

---

## Value ISO20022.Auth069001.ClearedProduct2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClrdGrssNtnlAmt|ISO20022.Auth069001.ActiveCurrencyAnd24Amount||XmlElement()||
|+|TrdsClrd|Decimal||XmlElement()||
|+|OpnIntrst|ISO20022.Auth069001.OpenInterest1||XmlElement()||
|+|Pdct|ISO20022.Auth069001.Product1Choice||XmlElement()||
|+|UvrslPdctId|ISO20022.Auth069001.GenericIdentification168||XmlElement()||
|+|CCPPdctId|ISO20022.Auth069001.GenericIdentification168||XmlElement()||
|+|TradgVn|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClrdGrssNtnlAmt),validElement(OpnIntrst),validElement(Pdct),validElement(UvrslPdctId),validElement(CCPPdctId),validRequired("""TradgVn""",TradgVn),validPattern("""TradgVn""",TradgVn,"""[A-Z0-9]{4,4)"""))|

---

## Value ISO20022.Auth069001.ContractSize1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Unit|ISO20022.Auth069001.UnitOfMeasure5Choice||XmlElement()||
|+|LotSz|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Unit))|

---

## Value ISO20022.Auth069001.DefinedAttributes1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValDfndAttrbts|ISO20022.Auth069001.FinancialInstrumentAttributes90||XmlElement()||
|+|QtyDfndAttrbts|ISO20022.Auth069001.FinancialInstrumentAttributes89||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValDfndAttrbts),validElement(QtyDfndAttrbts),validChoice(ValDfndAttrbts,QtyDfndAttrbts))|

---

## Value ISO20022.Auth069001.Derivative3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OptnAttrbts|ISO20022.Auth069001.Option14||XmlElement()||
|+|DerivUndrlygLeg|global::System.Collections.Generic.List<ISO20022.Auth069001.DerivativeUnderlyingLeg1>||XmlElement()||
|+|DerivClssfctn|ISO20022.Auth069001.DerivativeClassification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OptnAttrbts),validRequired("""DerivUndrlygLeg""",DerivUndrlygLeg),validList("""DerivUndrlygLeg""",DerivUndrlygLeg),validListMax("""DerivUndrlygLeg""",DerivUndrlygLeg,2),validElement(DerivUndrlygLeg),validElement(DerivClssfctn))|

---

## Value ISO20022.Auth069001.DerivativeClassification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxTp|String||XmlElement()||
|+|SubCmmdty|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
|+|AsstClss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth069001.DerivativeUnderlyingLeg1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DfndAttrbts|ISO20022.Auth069001.DefinedAttributes1Choice||XmlElement()||
|+|CtrctAttrbts|ISO20022.Auth069001.FinancialInstrumentAttributes88||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DfndAttrbts),validElement(CtrctAttrbts))|

---

## Type ISO20022.Auth069001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CCPClrdPdctRpt|ISO20022.Auth069001.CCPClearedProductReportV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CCPClrdPdctRpt))|

---

## Enum ISO20022.Auth069001.ExoticOptionStyle1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VANI|Int32||XmlEnum("""VANI""")||
||NOTO|Int32||XmlEnum("""NOTO""")||
||DIGI|Int32||XmlEnum("""DIGI""")||
||BINA|Int32||XmlEnum("""BINA""")||

---

## Value ISO20022.Auth069001.FinancialInstrument59


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sctr|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Auth069001.FinancialInstrumentAttributes88


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PmtFrqcy|String||XmlElement()||
|+|Stdstn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CtrctTerm|ISO20022.Auth069001.InterestRateContractTerm1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""Stdstn""",Stdstn,3),validElement(CtrctTerm))|

---

## Value ISO20022.Auth069001.FinancialInstrumentAttributes89


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricCcy|String||XmlElement()||
|+|UndrlygId|ISO20022.Auth069001.GenericIdentification165||XmlElement()||
|+|DlvryTp|String||XmlElement()||
|+|CtrctSz|ISO20022.Auth069001.ContractSize1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PricCcy""",PricCcy,"""[A-Z]{3,3)"""),validElement(UndrlygId),validElement(CtrctSz))|

---

## Value ISO20022.Auth069001.FinancialInstrumentAttributes90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntrstRateTerms|String||XmlElement()||
|+|IndxUnit|String||XmlElement()||
|+|IndxId|ISO20022.Auth069001.GenericIdentification168||XmlElement()||
|+|UnitVal|ISO20022.Auth069001.ActiveCurrencyAndAmount||XmlElement()||
|+|Ntnl|ISO20022.Auth069001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IndxId),validElement(UnitVal),validElement(Ntnl))|

---

## Enum ISO20022.Auth069001.Frequency11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRED|Int32||XmlEnum("""CRED""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||UPFR|Int32||XmlEnum("""UPFR""")||
||MIAN|Int32||XmlEnum("""MIAN""")||
||QURT|Int32||XmlEnum("""QURT""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||EXPI|Int32||XmlEnum("""EXPI""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Auth069001.GeneralCollateral2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElgblFinInstrmId|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""ElgblFinInstrmId""",ElgblFinInstrmId))|

---

## Value ISO20022.Auth069001.GenericIdentification165


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth069001.GenericIdentification168


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth069001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth069001.InterestComputationMethod2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NARR|Int32||XmlEnum("""NARR""")||
||A014|Int32||XmlEnum("""A014""")||
||A013|Int32||XmlEnum("""A013""")||
||A012|Int32||XmlEnum("""A012""")||
||A011|Int32||XmlEnum("""A011""")||
||A010|Int32||XmlEnum("""A010""")||
||A009|Int32||XmlEnum("""A009""")||
||A008|Int32||XmlEnum("""A008""")||
||A007|Int32||XmlEnum("""A007""")||
||A006|Int32||XmlEnum("""A006""")||
||A005|Int32||XmlEnum("""A005""")||
||A004|Int32||XmlEnum("""A004""")||
||A003|Int32||XmlEnum("""A003""")||
||A002|Int32||XmlEnum("""A002""")||
||A001|Int32||XmlEnum("""A001""")||

---

## Value ISO20022.Auth069001.InterestRateContractTerm1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|Decimal||XmlElement()||
|+|Unit|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth069001.OpenInterest1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NbOfLots|Decimal||XmlElement()||
|+|GrssNtnlAmt|ISO20022.Auth069001.ActiveCurrencyAnd24Amount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GrssNtnlAmt))|

---

## Value ISO20022.Auth069001.Option14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTp|ISO20022.Auth069001.OptionEvent2||XmlElement()||
|+|BrrrInd|String||XmlElement()||
|+|OptnTp|String||XmlElement()||
|+|OptnStyle|String||XmlElement()||
|+|XprtnStyle|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp),validRequired("""XprtnStyle""",XprtnStyle),validListMax("""XprtnStyle""",XprtnStyle,4))|

---

## Value ISO20022.Auth069001.OptionEvent2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Tp|ISO20022.Auth069001.OptionEventType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Auth069001.OptionEventType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Auth069001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Auth069001.OptionEventType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRIG|Int32||XmlEnum("""TRIG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||KNOC|Int32||XmlEnum("""KNOC""")||
||KNIN|Int32||XmlEnum("""KNIN""")||
||CONF|Int32||XmlEnum("""CONF""")||
||CLST|Int32||XmlEnum("""CLST""")||

---

## Enum ISO20022.Auth069001.OptionStyle5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||BERM|Int32||XmlEnum("""BERM""")||
||ASIA|Int32||XmlEnum("""ASIA""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Enum ISO20022.Auth069001.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Enum ISO20022.Auth069001.PhysicalTransferType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CASH|Int32||XmlEnum("""CASH""")||
||OPTL|Int32||XmlEnum("""OPTL""")||
||PHYS|Int32||XmlEnum("""PHYS""")||

---

## Value ISO20022.Auth069001.Product1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Scty|ISO20022.Auth069001.FinancialInstrument59||XmlElement()||
|+|SctiesFincgTx|ISO20022.Auth069001.RepurchaseAgreement3||XmlElement()||
|+|Deriv|ISO20022.Auth069001.Derivative3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Scty),validElement(SctiesFincgTx),validElement(Deriv),validChoice(Scty,SctiesFincgTx,Deriv))|

---

## Value ISO20022.Auth069001.ProductClassification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxTp|String||XmlElement()||
|+|SubCmmdty|String||XmlElement()||
|+|SubPdct|String||XmlElement()||
|+|BasePdct|String||XmlElement()||
|+|AsstClss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth069001.RateBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||DAYS|Int32||XmlEnum("""DAYS""")||

---

## Value ISO20022.Auth069001.RepurchaseAgreement3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|String||XmlElement()||
|+|RpAgrmtTp|ISO20022.Auth069001.RepurchaseAgreementType1Choice||XmlElement()||
|+|PdctClssfctn|ISO20022.Auth069001.ProductClassification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TrptyAgt""",TrptyAgt,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(RpAgrmtTp),validElement(PdctClssfctn))|

---

## Value ISO20022.Auth069001.RepurchaseAgreementType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GnlColl|ISO20022.Auth069001.GeneralCollateral2||XmlElement()||
|+|SpcfcColl|ISO20022.Auth069001.SpecificCollateral2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GnlColl),validElement(SpcfcColl),validChoice(GnlColl,SpcfcColl))|

---

## Enum ISO20022.Auth069001.SchemeIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLIM|Int32||XmlEnum("""CLIM""")||
||POSI|Int32||XmlEnum("""POSI""")||
||COLL|Int32||XmlEnum("""COLL""")||
||MARG|Int32||XmlEnum("""MARG""")||

---

## Value ISO20022.Auth069001.SpecificCollateral2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmId|ISO20022.Auth069001.FinancialInstrument59||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmId))|

---

## Enum ISO20022.Auth069001.Standardisation1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STAN|Int32||XmlEnum("""STAN""")||
||NSTA|Int32||XmlEnum("""NSTA""")||
||FLEX|Int32||XmlEnum("""FLEX""")||

---

## Value ISO20022.Auth069001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth069001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth069001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth069001.UnitOfMeasure5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Auth069001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Auth069001.UnitOfMeasure8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USTN|Int32||XmlEnum("""USTN""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||IPNT|Int32||XmlEnum("""IPNT""")||
||INCH|Int32||XmlEnum("""INCH""")||
||HUWG|Int32||XmlEnum("""HUWG""")||
||HECT|Int32||XmlEnum("""HECT""")||
||GRAM|Int32||XmlEnum("""GRAM""")||
||GBQA|Int32||XmlEnum("""GBQA""")||
||GBPI|Int32||XmlEnum("""GBPI""")||
||GBOU|Int32||XmlEnum("""GBOU""")||
||GBGA|Int32||XmlEnum("""GBGA""")||
||GGEU|Int32||XmlEnum("""GGEU""")||
||FOOT|Int32||XmlEnum("""FOOT""")||
||ENVO|Int32||XmlEnum("""ENVO""")||
||ENVC|Int32||XmlEnum("""ENVC""")||
||DMET|Int32||XmlEnum("""DMET""")||
||DGEU|Int32||XmlEnum("""DGEU""")||
||DAYS|Int32||XmlEnum("""DAYS""")||
||CBME|Int32||XmlEnum("""CBME""")||
||CLRT|Int32||XmlEnum("""CLRT""")||
||CEER|Int32||XmlEnum("""CEER""")||
||CMET|Int32||XmlEnum("""CMET""")||
||CELI|Int32||XmlEnum("""CELI""")||
||BUSL|Int32||XmlEnum("""BUSL""")||
||BDFT|Int32||XmlEnum("""BDFT""")||
||BCUF|Int32||XmlEnum("""BCUF""")||
||BARL|Int32||XmlEnum("""BARL""")||
||ARES|Int32||XmlEnum("""ARES""")||
||ACCY|Int32||XmlEnum("""ACCY""")||
||ALOW|Int32||XmlEnum("""ALOW""")||
||ACRE|Int32||XmlEnum("""ACRE""")||
||YARD|Int32||XmlEnum("""YARD""")||
||USQA|Int32||XmlEnum("""USQA""")||
||USPI|Int32||XmlEnum("""USPI""")||
||USOU|Int32||XmlEnum("""USOU""")||
||UCWT|Int32||XmlEnum("""UCWT""")||
||USGA|Int32||XmlEnum("""USGA""")||
||OZTR|Int32||XmlEnum("""OZTR""")||
||TOCD|Int32||XmlEnum("""TOCD""")||
||TONS|Int32||XmlEnum("""TONS""")||
||THMS|Int32||XmlEnum("""THMS""")||
||SQYA|Int32||XmlEnum("""SQYA""")||
||SMIL|Int32||XmlEnum("""SMIL""")||
||SQMI|Int32||XmlEnum("""SQMI""")||
||SMET|Int32||XmlEnum("""SMET""")||
||SQKI|Int32||XmlEnum("""SQKI""")||
||SQIN|Int32||XmlEnum("""SQIN""")||
||SQFO|Int32||XmlEnum("""SQFO""")||
||SCMT|Int32||XmlEnum("""SCMT""")||
||SHAS|Int32||XmlEnum("""SHAS""")||
||PWRD|Int32||XmlEnum("""PWRD""")||
||PUND|Int32||XmlEnum("""PUND""")||
||PIEC|Int32||XmlEnum("""PIEC""")||
||MBTU|Int32||XmlEnum("""MBTU""")||
||MIBA|Int32||XmlEnum("""MIBA""")||
||MMET|Int32||XmlEnum("""MMET""")||
||MILI|Int32||XmlEnum("""MILI""")||
||MILE|Int32||XmlEnum("""MILE""")||
||TONE|Int32||XmlEnum("""TONE""")||
||METR|Int32||XmlEnum("""METR""")||
||MWYC|Int32||XmlEnum("""MWYC""")||
||MMOC|Int32||XmlEnum("""MMOC""")||
||MWMC|Int32||XmlEnum("""MWMC""")||
||MWHC|Int32||XmlEnum("""MWHC""")||
||MWHO|Int32||XmlEnum("""MWHO""")||
||MWDC|Int32||XmlEnum("""MWDC""")||
||LITR|Int32||XmlEnum("""LITR""")||
||KWYC|Int32||XmlEnum("""KWYC""")||
||KWMC|Int32||XmlEnum("""KWMC""")||
||KMOC|Int32||XmlEnum("""KMOC""")||
||KWHC|Int32||XmlEnum("""KWHC""")||
||KWHO|Int32||XmlEnum("""KWHO""")||
||KWDC|Int32||XmlEnum("""KWDC""")||
||KMET|Int32||XmlEnum("""KMET""")||
||KILO|Int32||XmlEnum("""KILO""")||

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

