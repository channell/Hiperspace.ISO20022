# colr.013.001.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr013001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr013001.Agreement4 {
        + AgrmtFrmwk  : ISO20022.Colr013001.AgreementFramework1Choice
        + BaseCcy  : String
        + AgrmtDt  : DateTime
        + AgrmtId  : String
        + AgrmtDtls  : String
    }
    ISO20022.Colr013001.Agreement4 *-- ISO20022.Colr013001.AgreementFramework1Choice
    class ISO20022.Colr013001.AgreementFramework1Choice {
        + PrtryId  : ISO20022.Colr013001.GenericIdentification30
        + AgrmtFrmwk  : String
    }
    ISO20022.Colr013001.AgreementFramework1Choice *-- ISO20022.Colr013001.GenericIdentification30
    class ISO20022.Colr013001.AgreementFramework1Code {
        NONR = 
        ISDA = 
        DERV = 
        BBAA = 
        FBAA = 
    }
    class ISO20022.Colr013001.BlockChainAddressWallet5 {
        + Nm  : String
        + Tp  : ISO20022.Colr013001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr013001.BlockChainAddressWallet5 *-- ISO20022.Colr013001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr013001.CalculationMethod1Code {
        COMP = 
        SIMP = 
    }
    class ISO20022.Colr013001.CollateralAccount3 {
        + Nm  : String
        + Tp  : ISO20022.Colr013001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr013001.CollateralAccount3 *-- ISO20022.Colr013001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr013001.CollateralAccountIdentificationType3Choice {
        + Prtry  : ISO20022.Colr013001.GenericIdentification36
        + Tp  : String
    }
    ISO20022.Colr013001.CollateralAccountIdentificationType3Choice *-- ISO20022.Colr013001.GenericIdentification36
    class ISO20022.Colr013001.CollateralAccountType1Code {
        DFLT = 
        MGIN = 
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Colr013001.CollateralBalance1 {
        + HeldByPtyB  : ISO20022.Colr013001.ActiveCurrencyAndAmount
        + HeldByPtyA  : ISO20022.Colr013001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr013001.CollateralBalance1 *-- ISO20022.Colr013001.ActiveCurrencyAndAmount
    ISO20022.Colr013001.CollateralBalance1 *-- ISO20022.Colr013001.ActiveCurrencyAndAmount
    class ISO20022.Colr013001.CollateralPurpose1Choice {
        + Prtry  : ISO20022.Colr013001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr013001.CollateralPurpose1Choice *-- ISO20022.Colr013001.GenericIdentification30
    class ISO20022.Colr013001.CollateralPurpose1Code {
        SINA = 
        VAMA = 
    }
    class ISO20022.Colr013001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr013001.DatePeriod2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Colr013001.ExposureType11Code {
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
    class ISO20022.Colr013001.Frequency1Code {
        INDA = 
        ADHO = 
        DAIL = 
        WEEK = 
        MIAN = 
        QURT = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Colr013001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr013001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr013001.InterestAmount4 {
        + RefDtls  : ISO20022.Colr013001.Reference20
        + AddtlInf  : String
        + StdSttlmInstrs  : String
        + ClsgCollBal  : ISO20022.Colr013001.CollateralBalance1
        + OpngCollBal  : ISO20022.Colr013001.CollateralBalance1
        + CollPurp  : ISO20022.Colr013001.CollateralPurpose1Choice
        + ClctnFrqcy  : String
        + ClctnMtd  : String
        + ApldWhldgTax  : String
        + DayCntBsis  : String
        + IntrstRate  : ISO20022.Colr013001.InterestRate1Choice
        + IntrstMtd  : String
        + ValDt  : DateTime
        + AcrdIntrstAmt  : ISO20022.Colr013001.ActiveCurrencyAndAmount
        + IntrstPrd  : ISO20022.Colr013001.DatePeriod2
        + IntrstReqSeq  : String
    }
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.Reference20
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.CollateralBalance1
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.CollateralBalance1
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.CollateralPurpose1Choice
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.InterestRate1Choice
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.ActiveCurrencyAndAmount
    ISO20022.Colr013001.InterestAmount4 *-- ISO20022.Colr013001.DatePeriod2
    class ISO20022.Colr013001.InterestComputationMethod2Code {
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
    class ISO20022.Colr013001.InterestMethod1Code {
        ROLL = 
        PHYS = 
    }
    class ISO20022.Colr013001.InterestPaymentRequestV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr013001.SupplementaryData1~
        # NetAmtDtls  : ISO20022.Colr013001.InterestResult1
        # IntrstDueToB  : ISO20022.Colr013001.InterestAmount4
        # IntrstDueToA  : ISO20022.Colr013001.InterestAmount4
        # Agrmt  : ISO20022.Colr013001.Agreement4
        # Oblgtn  : ISO20022.Colr013001.Obligation9
        # TxId  : String
    }
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.SupplementaryData1
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.InterestResult1
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.InterestAmount4
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.InterestAmount4
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.Agreement4
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.Obligation9
    class ISO20022.Colr013001.InterestRate1Choice {
        + VarblIntrstRate  : ISO20022.Colr013001.VariableInterest1Rate
        + FxdIntrstRate  : Decimal
    }
    ISO20022.Colr013001.InterestRate1Choice *-- ISO20022.Colr013001.VariableInterest1Rate
    class ISO20022.Colr013001.InterestRequestSequence1Code {
        UPDA = 
        INIT = 
    }
    class ISO20022.Colr013001.InterestResult1 {
        + ClsgCollBal  : ISO20022.Colr013001.CollateralBalance1
        + OpngCollBal  : ISO20022.Colr013001.CollateralBalance1
        + IntrstMtd  : String
        + ValDt  : DateTime
        + IntrstDueToB  : ISO20022.Colr013001.ActiveCurrencyAndAmount
        + IntrstDueToA  : ISO20022.Colr013001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr013001.InterestResult1 *-- ISO20022.Colr013001.CollateralBalance1
    ISO20022.Colr013001.InterestResult1 *-- ISO20022.Colr013001.CollateralBalance1
    ISO20022.Colr013001.InterestResult1 *-- ISO20022.Colr013001.ActiveCurrencyAndAmount
    ISO20022.Colr013001.InterestResult1 *-- ISO20022.Colr013001.ActiveCurrencyAndAmount
    class ISO20022.Colr013001.NameAndAddress6 {
        + Adr  : ISO20022.Colr013001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Colr013001.NameAndAddress6 *-- ISO20022.Colr013001.PostalAddress2
    class ISO20022.Colr013001.Obligation9 {
        + ValtnDt  : ISO20022.Colr013001.DateAndDateTime2Choice
        + XpsrTp  : String
        + BlckChainAdrOrWllt  : ISO20022.Colr013001.BlockChainAddressWallet5
        + CollAcctId  : ISO20022.Colr013001.CollateralAccount3
        + SvcgPtyB  : ISO20022.Colr013001.PartyIdentification178Choice
        + PtyB  : ISO20022.Colr013001.PartyIdentification178Choice
        + SvcgPtyA  : ISO20022.Colr013001.PartyIdentification178Choice
        + PtyA  : ISO20022.Colr013001.PartyIdentification178Choice
    }
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.DateAndDateTime2Choice
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.BlockChainAddressWallet5
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.CollateralAccount3
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.PartyIdentification178Choice
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.PartyIdentification178Choice
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.PartyIdentification178Choice
    ISO20022.Colr013001.Obligation9 *-- ISO20022.Colr013001.PartyIdentification178Choice
    class ISO20022.Colr013001.PartyIdentification178Choice {
        + NmAndAdr  : ISO20022.Colr013001.NameAndAddress6
        + PrtryId  : ISO20022.Colr013001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr013001.PartyIdentification178Choice *-- ISO20022.Colr013001.NameAndAddress6
    ISO20022.Colr013001.PartyIdentification178Choice *-- ISO20022.Colr013001.GenericIdentification36
    class ISO20022.Colr013001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Colr013001.Reference20 {
        + IntrstPmtRspnId  : String
        + IntrstPmtReqId  : String
    }
    class ISO20022.Colr013001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr013001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr013001.SupplementaryData1 *-- ISO20022.Colr013001.SupplementaryDataEnvelope1
    class ISO20022.Colr013001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Colr013001.VariableInterest1Rate {
        + BsisPtSprd  : Decimal
        + Indx  : String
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

## Value ISO20022.Colr013001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr013001.Agreement4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgrmtFrmwk|ISO20022.Colr013001.AgreementFramework1Choice||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|AgrmtDt|DateTime||XmlElement()||
|+|AgrmtId|String||XmlElement()||
|+|AgrmtDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgrmtFrmwk),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr013001.AgreementFramework1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Colr013001.GenericIdentification30||XmlElement()||
|+|AgrmtFrmwk|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validChoice(PrtryId,AgrmtFrmwk))|

---

## Enum ISO20022.Colr013001.AgreementFramework1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NONR|Int32||XmlEnum("""NONR""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||DERV|Int32||XmlEnum("""DERV""")||
||BBAA|Int32||XmlEnum("""BBAA""")||
||FBAA|Int32||XmlEnum("""FBAA""")||

---

## Value ISO20022.Colr013001.BlockChainAddressWallet5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr013001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Colr013001.CalculationMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMP|Int32||XmlEnum("""COMP""")||
||SIMP|Int32||XmlEnum("""SIMP""")||

---

## Value ISO20022.Colr013001.CollateralAccount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr013001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr013001.CollateralAccountIdentificationType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr013001.GenericIdentification36||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Tp))|

---

## Enum ISO20022.Colr013001.CollateralAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFLT|Int32||XmlEnum("""DFLT""")||
||MGIN|Int32||XmlEnum("""MGIN""")||
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Value ISO20022.Colr013001.CollateralBalance1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HeldByPtyB|ISO20022.Colr013001.ActiveCurrencyAndAmount||XmlElement()||
|+|HeldByPtyA|ISO20022.Colr013001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(HeldByPtyB),validElement(HeldByPtyA))|

---

## Value ISO20022.Colr013001.CollateralPurpose1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr013001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr013001.CollateralPurpose1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SINA|Int32||XmlEnum("""SINA""")||
||VAMA|Int32||XmlEnum("""VAMA""")||

---

## Value ISO20022.Colr013001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Colr013001.DatePeriod2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Colr013001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntrstPmtReq|ISO20022.Colr013001.InterestPaymentRequestV05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntrstPmtReq))|

---

## Enum ISO20022.Colr013001.ExposureType11Code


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

## Enum ISO20022.Colr013001.Frequency1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INDA|Int32||XmlEnum("""INDA""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MIAN|Int32||XmlEnum("""MIAN""")||
||QURT|Int32||XmlEnum("""QURT""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Colr013001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Colr013001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr013001.InterestAmount4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RefDtls|ISO20022.Colr013001.Reference20||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|StdSttlmInstrs|String||XmlElement()||
|+|ClsgCollBal|ISO20022.Colr013001.CollateralBalance1||XmlElement()||
|+|OpngCollBal|ISO20022.Colr013001.CollateralBalance1||XmlElement()||
|+|CollPurp|ISO20022.Colr013001.CollateralPurpose1Choice||XmlElement()||
|+|ClctnFrqcy|String||XmlElement()||
|+|ClctnMtd|String||XmlElement()||
|+|ApldWhldgTax|String||XmlElement()||
|+|DayCntBsis|String||XmlElement()||
|+|IntrstRate|ISO20022.Colr013001.InterestRate1Choice||XmlElement()||
|+|IntrstMtd|String||XmlElement()||
|+|ValDt|DateTime||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Colr013001.ActiveCurrencyAndAmount||XmlElement()||
|+|IntrstPrd|ISO20022.Colr013001.DatePeriod2||XmlElement()||
|+|IntrstReqSeq|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefDtls),validElement(ClsgCollBal),validElement(OpngCollBal),validElement(CollPurp),validElement(IntrstRate),validElement(AcrdIntrstAmt),validElement(IntrstPrd))|

---

## Enum ISO20022.Colr013001.InterestComputationMethod2Code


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

## Enum ISO20022.Colr013001.InterestMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ROLL|Int32||XmlEnum("""ROLL""")||
||PHYS|Int32||XmlEnum("""PHYS""")||

---

## Entity ISO20022.Colr013001.InterestPaymentRequestV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr013001.SupplementaryData1>||XmlElement()||
|#|NetAmtDtls|ISO20022.Colr013001.InterestResult1||XmlElement()||
|#|IntrstDueToB|ISO20022.Colr013001.InterestAmount4||XmlElement()||
|#|IntrstDueToA|ISO20022.Colr013001.InterestAmount4||XmlElement()||
|#|Agrmt|ISO20022.Colr013001.Agreement4||XmlElement()||
|#|Oblgtn|ISO20022.Colr013001.Obligation9||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(NetAmtDtls),validElement(IntrstDueToB),validElement(IntrstDueToA),validElement(Agrmt),validElement(Oblgtn))|

---

## Value ISO20022.Colr013001.InterestRate1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VarblIntrstRate|ISO20022.Colr013001.VariableInterest1Rate||XmlElement()||
|+|FxdIntrstRate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(VarblIntrstRate),validChoice(VarblIntrstRate,FxdIntrstRate))|

---

## Enum ISO20022.Colr013001.InterestRequestSequence1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPDA|Int32||XmlEnum("""UPDA""")||
||INIT|Int32||XmlEnum("""INIT""")||

---

## Value ISO20022.Colr013001.InterestResult1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClsgCollBal|ISO20022.Colr013001.CollateralBalance1||XmlElement()||
|+|OpngCollBal|ISO20022.Colr013001.CollateralBalance1||XmlElement()||
|+|IntrstMtd|String||XmlElement()||
|+|ValDt|DateTime||XmlElement()||
|+|IntrstDueToB|ISO20022.Colr013001.ActiveCurrencyAndAmount||XmlElement()||
|+|IntrstDueToA|ISO20022.Colr013001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ClsgCollBal),validElement(OpngCollBal),validElement(IntrstDueToB),validElement(IntrstDueToA))|

---

## Value ISO20022.Colr013001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr013001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Colr013001.Obligation9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValtnDt|ISO20022.Colr013001.DateAndDateTime2Choice||XmlElement()||
|+|XpsrTp|String||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr013001.BlockChainAddressWallet5||XmlElement()||
|+|CollAcctId|ISO20022.Colr013001.CollateralAccount3||XmlElement()||
|+|SvcgPtyB|ISO20022.Colr013001.PartyIdentification178Choice||XmlElement()||
|+|PtyB|ISO20022.Colr013001.PartyIdentification178Choice||XmlElement()||
|+|SvcgPtyA|ISO20022.Colr013001.PartyIdentification178Choice||XmlElement()||
|+|PtyA|ISO20022.Colr013001.PartyIdentification178Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValtnDt),validElement(BlckChainAdrOrWllt),validElement(CollAcctId),validElement(SvcgPtyB),validElement(PtyB),validElement(SvcgPtyA),validElement(PtyA))|

---

## Value ISO20022.Colr013001.PartyIdentification178Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr013001.NameAndAddress6||XmlElement()||
|+|PrtryId|ISO20022.Colr013001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr013001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Colr013001.Reference20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntrstPmtRspnId|String||XmlElement()||
|+|IntrstPmtReqId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr013001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr013001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr013001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr013001.VariableInterest1Rate


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BsisPtSprd|Decimal||XmlElement()||
|+|Indx|String||XmlElement()||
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

