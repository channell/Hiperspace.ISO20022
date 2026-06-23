# colr.004.001.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr004001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr004001.AggregatedIndependentAmount1 {
        + OthrAmt  : global::System.Collections.Generic.List~ISO20022.Colr004001.IndependentAmount2~
        + NetOpnPos  : ISO20022.Colr004001.IndependentAmount1
        + ValAtRsk  : ISO20022.Colr004001.IndependentAmount1
        + Trad  : ISO20022.Colr004001.IndependentAmount1
    }
    ISO20022.Colr004001.AggregatedIndependentAmount1 *-- ISO20022.Colr004001.IndependentAmount2
    ISO20022.Colr004001.AggregatedIndependentAmount1 *-- ISO20022.Colr004001.IndependentAmount1
    ISO20022.Colr004001.AggregatedIndependentAmount1 *-- ISO20022.Colr004001.IndependentAmount1
    ISO20022.Colr004001.AggregatedIndependentAmount1 *-- ISO20022.Colr004001.IndependentAmount1
    class ISO20022.Colr004001.AgreedAmount1 {
        + SgrtdIndpdntAmt  : ISO20022.Colr004001.Amount1
        + VartnMrgnAmt  : ISO20022.Colr004001.Amount1
    }
    ISO20022.Colr004001.AgreedAmount1 *-- ISO20022.Colr004001.Amount1
    ISO20022.Colr004001.AgreedAmount1 *-- ISO20022.Colr004001.Amount1
    class ISO20022.Colr004001.AgreedAmount1Choice {
        + SgrtdIndpdntAmt  : ISO20022.Colr004001.Amount1
        + AgrdAmtDtls  : ISO20022.Colr004001.AgreedAmount1
    }
    ISO20022.Colr004001.AgreedAmount1Choice *-- ISO20022.Colr004001.Amount1
    ISO20022.Colr004001.AgreedAmount1Choice *-- ISO20022.Colr004001.AgreedAmount1
    class ISO20022.Colr004001.Agreement4 {
        + AgrmtFrmwk  : ISO20022.Colr004001.AgreementFramework1Choice
        + BaseCcy  : String
        + AgrmtDt  : DateTime
        + AgrmtId  : String
        + AgrmtDtls  : String
    }
    ISO20022.Colr004001.Agreement4 *-- ISO20022.Colr004001.AgreementFramework1Choice
    class ISO20022.Colr004001.AgreementFramework1Choice {
        + PrtryId  : ISO20022.Colr004001.GenericIdentification30
        + AgrmtFrmwk  : String
    }
    ISO20022.Colr004001.AgreementFramework1Choice *-- ISO20022.Colr004001.GenericIdentification30
    class ISO20022.Colr004001.AgreementFramework1Code {
        NONR = 
        ISDA = 
        DERV = 
        BBAA = 
        FBAA = 
    }
    class ISO20022.Colr004001.Amount1 {
        + AddtlInf  : String
        + MrgnCallReqId  : String
        + AgrdAmt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.Amount1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.BlockChainAddressWallet5 {
        + Nm  : String
        + Tp  : ISO20022.Colr004001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr004001.BlockChainAddressWallet5 *-- ISO20022.Colr004001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr004001.Collateral1 {
        + SgrtdIndpdntAmt  : ISO20022.Colr004001.MarginCollateral1
        + VartnMrgn  : ISO20022.Colr004001.MarginCollateral1
    }
    ISO20022.Colr004001.Collateral1 *-- ISO20022.Colr004001.MarginCollateral1
    ISO20022.Colr004001.Collateral1 *-- ISO20022.Colr004001.MarginCollateral1
    class ISO20022.Colr004001.CollateralAccount3 {
        + Nm  : String
        + Tp  : ISO20022.Colr004001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr004001.CollateralAccount3 *-- ISO20022.Colr004001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr004001.CollateralAccountIdentificationType3Choice {
        + Prtry  : ISO20022.Colr004001.GenericIdentification36
        + Tp  : String
    }
    ISO20022.Colr004001.CollateralAccountIdentificationType3Choice *-- ISO20022.Colr004001.GenericIdentification36
    class ISO20022.Colr004001.CollateralAccountType1Code {
        DFLT = 
        MGIN = 
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Colr004001.CollateralBalance1Choice {
        + SgrtdIndpdntAmt  : ISO20022.Colr004001.MarginCollateral1
        + CollDtls  : ISO20022.Colr004001.Collateral1
        + TtlColl  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.CollateralBalance1Choice *-- ISO20022.Colr004001.MarginCollateral1
    ISO20022.Colr004001.CollateralBalance1Choice *-- ISO20022.Colr004001.Collateral1
    ISO20022.Colr004001.CollateralBalance1Choice *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr004001.ExposureConventionType1Code {
        NET1 = 
        GROS = 
    }
    class ISO20022.Colr004001.ExposureType11Code {
        SHSL = 
        REPO = 
        TRBD = 
        EQUI = 
        CCPC = 
        UDMS = 
        TRCP = 
        TBAS = 
        SWPT = 
        SCIE = 
        SCIR = 
        SLEB = 
        SCRP = 
        SBSC = 
        SLOA = 
        RVPO = 
        OTCD = 
        LIQU = 
        OPTN = 
        FUTR = 
        FORW = 
        FORX = 
        FIXI = 
        EXPT = 
        EXTD = 
        EQUS = 
        EQPT = 
        CRPR = 
        CCIR = 
        CRSP = 
        CRTL = 
        CRDS = 
        COMM = 
        CBCO = 
        PAYM = 
        BFWD = 
    }
    class ISO20022.Colr004001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr004001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr004001.IndependentAmount1 {
        + Cnvntn  : String
        + Amt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.IndependentAmount1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.IndependentAmount2 {
        + Cnvntn  : String
        + Amt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + Desc  : String
    }
    ISO20022.Colr004001.IndependentAmount2 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.IndependentAmountConventionType1Code {
        SEGR = 
        NATR = 
        NBTR = 
    }
    class ISO20022.Colr004001.Margin1 {
        + SgrtdIndpdntAmtMrgn  : ISO20022.Colr004001.SegregatedIndependentAmountMargin1
        + VartnMrgn  : ISO20022.Colr004001.VariationMargin1
    }
    ISO20022.Colr004001.Margin1 *-- ISO20022.Colr004001.SegregatedIndependentAmountMargin1
    ISO20022.Colr004001.Margin1 *-- ISO20022.Colr004001.VariationMargin1
    class ISO20022.Colr004001.MarginCall1 {
        + CollBal  : ISO20022.Colr004001.CollateralBalance1Choice
        + MrgnTerms  : ISO20022.Colr004001.MarginTerms1Choice
        + IndpdntAmtPtyB  : ISO20022.Colr004001.AggregatedIndependentAmount1
        + IndpdntAmtPtyA  : ISO20022.Colr004001.AggregatedIndependentAmount1
        + XpsrCnvntn  : String
        + XpsdAmtPtyB  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + XpsdAmtPtyA  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.MarginCall1 *-- ISO20022.Colr004001.CollateralBalance1Choice
    ISO20022.Colr004001.MarginCall1 *-- ISO20022.Colr004001.MarginTerms1Choice
    ISO20022.Colr004001.MarginCall1 *-- ISO20022.Colr004001.AggregatedIndependentAmount1
    ISO20022.Colr004001.MarginCall1 *-- ISO20022.Colr004001.AggregatedIndependentAmount1
    ISO20022.Colr004001.MarginCall1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.MarginCall1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.MarginCallResponse1Code {
        RANT = 
        NVDA = 
    }
    class ISO20022.Colr004001.MarginCallResponseV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr004001.SupplementaryData1~
        # RspnDtls  : ISO20022.Colr004001.Response1
        # AgrdAmtDueToB  : ISO20022.Colr004001.AgreedAmount1Choice
        # AgrdAmtDueToA  : ISO20022.Colr004001.AgreedAmount1Choice
        # MrgnDtlsDueToB  : ISO20022.Colr004001.MarginCall1
        # MrgnDtlsDueToA  : ISO20022.Colr004001.MarginCall1
        # Agrmt  : ISO20022.Colr004001.Agreement4
        # Oblgtn  : ISO20022.Colr004001.Obligation9
        # TxId  : String
    }
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.SupplementaryData1
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.Response1
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.AgreedAmount1Choice
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.AgreedAmount1Choice
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.MarginCall1
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.MarginCall1
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.Agreement4
    ISO20022.Colr004001.MarginCallResponseV05 *-- ISO20022.Colr004001.Obligation9
    class ISO20022.Colr004001.MarginCollateral1 {
        + InTrnstToPtyB  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + InTrnstToPtyA  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + PrrAgrdToPtyB  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + PrrAgrdToPtyA  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + HeldByPtyB  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + HeldByPtyA  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.MarginCollateral1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.MarginCollateral1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.MarginCollateral1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.MarginCollateral1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.MarginCollateral1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.MarginCollateral1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.MarginTerms1Choice {
        + SgrtdIndpdntAmtMrgn  : ISO20022.Colr004001.SegregatedIndependentAmountMargin1
        + MrgnDtls  : ISO20022.Colr004001.Margin1
    }
    ISO20022.Colr004001.MarginTerms1Choice *-- ISO20022.Colr004001.SegregatedIndependentAmountMargin1
    ISO20022.Colr004001.MarginTerms1Choice *-- ISO20022.Colr004001.Margin1
    class ISO20022.Colr004001.NameAndAddress6 {
        + Adr  : ISO20022.Colr004001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Colr004001.NameAndAddress6 *-- ISO20022.Colr004001.PostalAddress2
    class ISO20022.Colr004001.Obligation9 {
        + ValtnDt  : ISO20022.Colr004001.DateAndDateTime2Choice
        + XpsrTp  : String
        + BlckChainAdrOrWllt  : ISO20022.Colr004001.BlockChainAddressWallet5
        + CollAcctId  : ISO20022.Colr004001.CollateralAccount3
        + SvcgPtyB  : ISO20022.Colr004001.PartyIdentification178Choice
        + PtyB  : ISO20022.Colr004001.PartyIdentification178Choice
        + SvcgPtyA  : ISO20022.Colr004001.PartyIdentification178Choice
        + PtyA  : ISO20022.Colr004001.PartyIdentification178Choice
    }
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.DateAndDateTime2Choice
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.BlockChainAddressWallet5
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.CollateralAccount3
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.PartyIdentification178Choice
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.PartyIdentification178Choice
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.PartyIdentification178Choice
    ISO20022.Colr004001.Obligation9 *-- ISO20022.Colr004001.PartyIdentification178Choice
    class ISO20022.Colr004001.PartyIdentification178Choice {
        + NmAndAdr  : ISO20022.Colr004001.NameAndAddress6
        + PrtryId  : ISO20022.Colr004001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr004001.PartyIdentification178Choice *-- ISO20022.Colr004001.NameAndAddress6
    ISO20022.Colr004001.PartyIdentification178Choice *-- ISO20022.Colr004001.GenericIdentification36
    class ISO20022.Colr004001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Colr004001.Response1 {
        + Desc  : String
        + RspnTpDtls  : global::System.Collections.Generic.List~ISO20022.Colr004001.ResponseType1Choice~
    }
    ISO20022.Colr004001.Response1 *-- ISO20022.Colr004001.ResponseType1Choice
    class ISO20022.Colr004001.ResponseType1Choice {
        + Prtry  : ISO20022.Colr004001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr004001.ResponseType1Choice *-- ISO20022.Colr004001.GenericIdentification30
    class ISO20022.Colr004001.RoundingMethod1Code {
        CLSR = 
        NONE = 
        DRUP = 
        DRDW = 
    }
    class ISO20022.Colr004001.SegregatedIndependentAmountMargin1 {
        + RndgMtd  : String
        + RndgAmt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + MinTrfAmt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.SegregatedIndependentAmountMargin1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.SegregatedIndependentAmountMargin1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    class ISO20022.Colr004001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr004001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr004001.SupplementaryData1 *-- ISO20022.Colr004001.SupplementaryDataEnvelope1
    class ISO20022.Colr004001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Colr004001.ThresholdType1Code {
        UNSE = 
        SECU = 
    }
    class ISO20022.Colr004001.VariationMargin1 {
        + RndgMtd  : String
        + RndgAmt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + MinTrfAmt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
        + ThrshldTp  : String
        + ThrshldAmt  : ISO20022.Colr004001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr004001.VariationMargin1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.VariationMargin1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
    ISO20022.Colr004001.VariationMargin1 *-- ISO20022.Colr004001.ActiveCurrencyAndAmount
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

## Value ISO20022.Colr004001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr004001.AggregatedIndependentAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrAmt|global::System.Collections.Generic.List<ISO20022.Colr004001.IndependentAmount2>||XmlElement()||
|+|NetOpnPos|ISO20022.Colr004001.IndependentAmount1||XmlElement()||
|+|ValAtRsk|ISO20022.Colr004001.IndependentAmount1||XmlElement()||
|+|Trad|ISO20022.Colr004001.IndependentAmount1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrAmt""",OthrAmt),validElement(OthrAmt),validElement(NetOpnPos),validElement(ValAtRsk),validElement(Trad))|

---

## Value ISO20022.Colr004001.AgreedAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgrtdIndpdntAmt|ISO20022.Colr004001.Amount1||XmlElement()||
|+|VartnMrgnAmt|ISO20022.Colr004001.Amount1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgrtdIndpdntAmt),validElement(VartnMrgnAmt))|

---

## Value ISO20022.Colr004001.AgreedAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgrtdIndpdntAmt|ISO20022.Colr004001.Amount1||XmlElement()||
|+|AgrdAmtDtls|ISO20022.Colr004001.AgreedAmount1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgrtdIndpdntAmt),validElement(AgrdAmtDtls),validChoice(SgrtdIndpdntAmt,AgrdAmtDtls))|

---

## Value ISO20022.Colr004001.Agreement4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgrmtFrmwk|ISO20022.Colr004001.AgreementFramework1Choice||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|AgrmtDt|DateTime||XmlElement()||
|+|AgrmtId|String||XmlElement()||
|+|AgrmtDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgrmtFrmwk),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr004001.AgreementFramework1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Colr004001.GenericIdentification30||XmlElement()||
|+|AgrmtFrmwk|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validChoice(PrtryId,AgrmtFrmwk))|

---

## Enum ISO20022.Colr004001.AgreementFramework1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NONR|Int32||XmlEnum("""NONR""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||DERV|Int32||XmlEnum("""DERV""")||
||BBAA|Int32||XmlEnum("""BBAA""")||
||FBAA|Int32||XmlEnum("""FBAA""")||

---

## Value ISO20022.Colr004001.Amount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|MrgnCallReqId|String||XmlElement()||
|+|AgrdAmt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgrdAmt))|

---

## Value ISO20022.Colr004001.BlockChainAddressWallet5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr004001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr004001.Collateral1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgrtdIndpdntAmt|ISO20022.Colr004001.MarginCollateral1||XmlElement()||
|+|VartnMrgn|ISO20022.Colr004001.MarginCollateral1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgrtdIndpdntAmt),validElement(VartnMrgn))|

---

## Value ISO20022.Colr004001.CollateralAccount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr004001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr004001.CollateralAccountIdentificationType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr004001.GenericIdentification36||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Tp))|

---

## Enum ISO20022.Colr004001.CollateralAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFLT|Int32||XmlEnum("""DFLT""")||
||MGIN|Int32||XmlEnum("""MGIN""")||
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Value ISO20022.Colr004001.CollateralBalance1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgrtdIndpdntAmt|ISO20022.Colr004001.MarginCollateral1||XmlElement()||
|+|CollDtls|ISO20022.Colr004001.Collateral1||XmlElement()||
|+|TtlColl|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgrtdIndpdntAmt),validElement(CollDtls),validElement(TtlColl),validChoice(SgrtdIndpdntAmt,CollDtls,TtlColl))|

---

## Value ISO20022.Colr004001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Colr004001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MrgnCallRspn|ISO20022.Colr004001.MarginCallResponseV05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MrgnCallRspn))|

---

## Enum ISO20022.Colr004001.ExposureConventionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NET1|Int32||XmlEnum("""NET1""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Enum ISO20022.Colr004001.ExposureType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHSL|Int32||XmlEnum("""SHSL""")||
||REPO|Int32||XmlEnum("""REPO""")||
||TRBD|Int32||XmlEnum("""TRBD""")||
||EQUI|Int32||XmlEnum("""EQUI""")||
||CCPC|Int32||XmlEnum("""CCPC""")||
||UDMS|Int32||XmlEnum("""UDMS""")||
||TRCP|Int32||XmlEnum("""TRCP""")||
||TBAS|Int32||XmlEnum("""TBAS""")||
||SWPT|Int32||XmlEnum("""SWPT""")||
||SCIE|Int32||XmlEnum("""SCIE""")||
||SCIR|Int32||XmlEnum("""SCIR""")||
||SLEB|Int32||XmlEnum("""SLEB""")||
||SCRP|Int32||XmlEnum("""SCRP""")||
||SBSC|Int32||XmlEnum("""SBSC""")||
||SLOA|Int32||XmlEnum("""SLOA""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||OTCD|Int32||XmlEnum("""OTCD""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||FORW|Int32||XmlEnum("""FORW""")||
||FORX|Int32||XmlEnum("""FORX""")||
||FIXI|Int32||XmlEnum("""FIXI""")||
||EXPT|Int32||XmlEnum("""EXPT""")||
||EXTD|Int32||XmlEnum("""EXTD""")||
||EQUS|Int32||XmlEnum("""EQUS""")||
||EQPT|Int32||XmlEnum("""EQPT""")||
||CRPR|Int32||XmlEnum("""CRPR""")||
||CCIR|Int32||XmlEnum("""CCIR""")||
||CRSP|Int32||XmlEnum("""CRSP""")||
||CRTL|Int32||XmlEnum("""CRTL""")||
||CRDS|Int32||XmlEnum("""CRDS""")||
||COMM|Int32||XmlEnum("""COMM""")||
||CBCO|Int32||XmlEnum("""CBCO""")||
||PAYM|Int32||XmlEnum("""PAYM""")||
||BFWD|Int32||XmlEnum("""BFWD""")||

---

## Value ISO20022.Colr004001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Colr004001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr004001.IndependentAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cnvntn|String||XmlElement()||
|+|Amt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Colr004001.IndependentAmount2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cnvntn|String||XmlElement()||
|+|Amt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|Desc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Enum ISO20022.Colr004001.IndependentAmountConventionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SEGR|Int32||XmlEnum("""SEGR""")||
||NATR|Int32||XmlEnum("""NATR""")||
||NBTR|Int32||XmlEnum("""NBTR""")||

---

## Value ISO20022.Colr004001.Margin1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgrtdIndpdntAmtMrgn|ISO20022.Colr004001.SegregatedIndependentAmountMargin1||XmlElement()||
|+|VartnMrgn|ISO20022.Colr004001.VariationMargin1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgrtdIndpdntAmtMrgn),validElement(VartnMrgn))|

---

## Value ISO20022.Colr004001.MarginCall1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollBal|ISO20022.Colr004001.CollateralBalance1Choice||XmlElement()||
|+|MrgnTerms|ISO20022.Colr004001.MarginTerms1Choice||XmlElement()||
|+|IndpdntAmtPtyB|ISO20022.Colr004001.AggregatedIndependentAmount1||XmlElement()||
|+|IndpdntAmtPtyA|ISO20022.Colr004001.AggregatedIndependentAmount1||XmlElement()||
|+|XpsrCnvntn|String||XmlElement()||
|+|XpsdAmtPtyB|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|XpsdAmtPtyA|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollBal),validElement(MrgnTerms),validElement(IndpdntAmtPtyB),validElement(IndpdntAmtPtyA),validElement(XpsdAmtPtyB),validElement(XpsdAmtPtyA))|

---

## Enum ISO20022.Colr004001.MarginCallResponse1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RANT|Int32||XmlEnum("""RANT""")||
||NVDA|Int32||XmlEnum("""NVDA""")||

---

## Entity ISO20022.Colr004001.MarginCallResponseV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr004001.SupplementaryData1>||XmlElement()||
|#|RspnDtls|ISO20022.Colr004001.Response1||XmlElement()||
|#|AgrdAmtDueToB|ISO20022.Colr004001.AgreedAmount1Choice||XmlElement()||
|#|AgrdAmtDueToA|ISO20022.Colr004001.AgreedAmount1Choice||XmlElement()||
|#|MrgnDtlsDueToB|ISO20022.Colr004001.MarginCall1||XmlElement()||
|#|MrgnDtlsDueToA|ISO20022.Colr004001.MarginCall1||XmlElement()||
|#|Agrmt|ISO20022.Colr004001.Agreement4||XmlElement()||
|#|Oblgtn|ISO20022.Colr004001.Obligation9||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RspnDtls),validElement(AgrdAmtDueToB),validElement(AgrdAmtDueToA),validElement(MrgnDtlsDueToB),validElement(MrgnDtlsDueToA),validElement(Agrmt),validElement(Oblgtn))|

---

## Value ISO20022.Colr004001.MarginCollateral1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InTrnstToPtyB|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|InTrnstToPtyA|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|PrrAgrdToPtyB|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|PrrAgrdToPtyA|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|HeldByPtyB|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|HeldByPtyA|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InTrnstToPtyB),validElement(InTrnstToPtyA),validElement(PrrAgrdToPtyB),validElement(PrrAgrdToPtyA),validElement(HeldByPtyB),validElement(HeldByPtyA))|

---

## Value ISO20022.Colr004001.MarginTerms1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgrtdIndpdntAmtMrgn|ISO20022.Colr004001.SegregatedIndependentAmountMargin1||XmlElement()||
|+|MrgnDtls|ISO20022.Colr004001.Margin1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgrtdIndpdntAmtMrgn),validElement(MrgnDtls),validChoice(SgrtdIndpdntAmtMrgn,MrgnDtls))|

---

## Value ISO20022.Colr004001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr004001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Colr004001.Obligation9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValtnDt|ISO20022.Colr004001.DateAndDateTime2Choice||XmlElement()||
|+|XpsrTp|String||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr004001.BlockChainAddressWallet5||XmlElement()||
|+|CollAcctId|ISO20022.Colr004001.CollateralAccount3||XmlElement()||
|+|SvcgPtyB|ISO20022.Colr004001.PartyIdentification178Choice||XmlElement()||
|+|PtyB|ISO20022.Colr004001.PartyIdentification178Choice||XmlElement()||
|+|SvcgPtyA|ISO20022.Colr004001.PartyIdentification178Choice||XmlElement()||
|+|PtyA|ISO20022.Colr004001.PartyIdentification178Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValtnDt),validElement(BlckChainAdrOrWllt),validElement(CollAcctId),validElement(SvcgPtyB),validElement(PtyB),validElement(SvcgPtyA),validElement(PtyA))|

---

## Value ISO20022.Colr004001.PartyIdentification178Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr004001.NameAndAddress6||XmlElement()||
|+|PrtryId|ISO20022.Colr004001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr004001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Colr004001.Response1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|RspnTpDtls|global::System.Collections.Generic.List<ISO20022.Colr004001.ResponseType1Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RspnTpDtls""",RspnTpDtls),validList("""RspnTpDtls""",RspnTpDtls),validElement(RspnTpDtls))|

---

## Value ISO20022.Colr004001.ResponseType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr004001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr004001.RoundingMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLSR|Int32||XmlEnum("""CLSR""")||
||NONE|Int32||XmlEnum("""NONE""")||
||DRUP|Int32||XmlEnum("""DRUP""")||
||DRDW|Int32||XmlEnum("""DRDW""")||

---

## Value ISO20022.Colr004001.SegregatedIndependentAmountMargin1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RndgMtd|String||XmlElement()||
|+|RndgAmt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|MinTrfAmt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RndgAmt),validElement(MinTrfAmt))|

---

## Value ISO20022.Colr004001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr004001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr004001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Colr004001.ThresholdType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNSE|Int32||XmlEnum("""UNSE""")||
||SECU|Int32||XmlEnum("""SECU""")||

---

## Value ISO20022.Colr004001.VariationMargin1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RndgMtd|String||XmlElement()||
|+|RndgAmt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|MinTrfAmt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
|+|ThrshldTp|String||XmlElement()||
|+|ThrshldAmt|ISO20022.Colr004001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RndgAmt),validElement(MinTrfAmt),validElement(ThrshldAmt))|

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

