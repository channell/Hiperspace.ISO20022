# colr.011.001.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr011001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr011001.Agreement4 {
        + AgrmtFrmwk  : ISO20022.Colr011001.AgreementFramework1Choice
        + BaseCcy  : String
        + AgrmtDt  : DateTime
        + AgrmtId  : String
        + AgrmtDtls  : String
    }
    ISO20022.Colr011001.Agreement4 *-- ISO20022.Colr011001.AgreementFramework1Choice
    class ISO20022.Colr011001.AgreementFramework1Choice {
        + PrtryId  : ISO20022.Colr011001.GenericIdentification30
        + AgrmtFrmwk  : String
    }
    ISO20022.Colr011001.AgreementFramework1Choice *-- ISO20022.Colr011001.GenericIdentification30
    class ISO20022.Colr011001.AgreementFramework1Code {
        NONR = 
        ISDA = 
        DERV = 
        BBAA = 
        FBAA = 
    }
    class ISO20022.Colr011001.BlockChainAddressWallet5 {
        + Nm  : String
        + Tp  : ISO20022.Colr011001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr011001.BlockChainAddressWallet5 *-- ISO20022.Colr011001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr011001.CollateralAccount3 {
        + Nm  : String
        + Tp  : ISO20022.Colr011001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr011001.CollateralAccount3 *-- ISO20022.Colr011001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr011001.CollateralAccountIdentificationType3Choice {
        + Prtry  : ISO20022.Colr011001.GenericIdentification36
        + Tp  : String
    }
    ISO20022.Colr011001.CollateralAccountIdentificationType3Choice *-- ISO20022.Colr011001.GenericIdentification36
    class ISO20022.Colr011001.CollateralAccountType1Code {
        DFLT = 
        MGIN = 
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Colr011001.CollateralSubstitutionResponse1 {
        + AccptdAmt  : ISO20022.Colr011001.ActiveCurrencyAndAmount
        + CollSbstitnReqId  : String
    }
    ISO20022.Colr011001.CollateralSubstitutionResponse1 *-- ISO20022.Colr011001.ActiveCurrencyAndAmount
    class ISO20022.Colr011001.CollateralSubstitutionResponse3 {
        + RjctnRsnInf  : String
        + RjctnRsn  : String
        + RjctdAmt  : ISO20022.Colr011001.ActiveCurrencyAndAmount
        + CollSbstitnReqId  : String
    }
    ISO20022.Colr011001.CollateralSubstitutionResponse3 *-- ISO20022.Colr011001.ActiveCurrencyAndAmount
    class ISO20022.Colr011001.CollateralSubstitutionResponseV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr011001.SupplementaryData1~
        # SbstitnRspn  : ISO20022.Colr011001.SubstitutionResponse2
        # Agrmt  : ISO20022.Colr011001.Agreement4
        # Oblgtn  : ISO20022.Colr011001.Obligation9
        # TxId  : String
    }
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.SupplementaryData1
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.SubstitutionResponse2
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.Agreement4
    ISO20022.Colr011001.CollateralSubstitutionResponseV05 *-- ISO20022.Colr011001.Obligation9
    class ISO20022.Colr011001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr011001.ExposureType11Code {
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
    class ISO20022.Colr011001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr011001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr011001.NameAndAddress6 {
        + Adr  : ISO20022.Colr011001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Colr011001.NameAndAddress6 *-- ISO20022.Colr011001.PostalAddress2
    class ISO20022.Colr011001.Obligation9 {
        + ValtnDt  : ISO20022.Colr011001.DateAndDateTime2Choice
        + XpsrTp  : String
        + BlckChainAdrOrWllt  : ISO20022.Colr011001.BlockChainAddressWallet5
        + CollAcctId  : ISO20022.Colr011001.CollateralAccount3
        + SvcgPtyB  : ISO20022.Colr011001.PartyIdentification178Choice
        + PtyB  : ISO20022.Colr011001.PartyIdentification178Choice
        + SvcgPtyA  : ISO20022.Colr011001.PartyIdentification178Choice
        + PtyA  : ISO20022.Colr011001.PartyIdentification178Choice
    }
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.DateAndDateTime2Choice
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.BlockChainAddressWallet5
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.CollateralAccount3
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.PartyIdentification178Choice
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.PartyIdentification178Choice
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.PartyIdentification178Choice
    ISO20022.Colr011001.Obligation9 *-- ISO20022.Colr011001.PartyIdentification178Choice
    class ISO20022.Colr011001.PartyIdentification178Choice {
        + NmAndAdr  : ISO20022.Colr011001.NameAndAddress6
        + PrtryId  : ISO20022.Colr011001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr011001.PartyIdentification178Choice *-- ISO20022.Colr011001.NameAndAddress6
    ISO20022.Colr011001.PartyIdentification178Choice *-- ISO20022.Colr011001.GenericIdentification36
    class ISO20022.Colr011001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Colr011001.RejectionReason68Code {
        OTHR = 
        INID = 
        ELIG = 
        CONL = 
        ICOL = 
        UKWN = 
        EVNM = 
        DSEC = 
    }
    class ISO20022.Colr011001.Status4Code {
        PACK = 
        REJT = 
    }
    class ISO20022.Colr011001.SubstitutionResponse2 {
        + CollSbstitnRjctnDtls  : ISO20022.Colr011001.CollateralSubstitutionResponse3
        + CollSbstitnAccptncDtls  : ISO20022.Colr011001.CollateralSubstitutionResponse1
        + RspnTp  : String
    }
    ISO20022.Colr011001.SubstitutionResponse2 *-- ISO20022.Colr011001.CollateralSubstitutionResponse3
    ISO20022.Colr011001.SubstitutionResponse2 *-- ISO20022.Colr011001.CollateralSubstitutionResponse1
    class ISO20022.Colr011001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr011001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr011001.SupplementaryData1 *-- ISO20022.Colr011001.SupplementaryDataEnvelope1
    class ISO20022.Colr011001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Colr011001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr011001.Agreement4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgrmtFrmwk|ISO20022.Colr011001.AgreementFramework1Choice||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|AgrmtDt|DateTime||XmlElement()||
|+|AgrmtId|String||XmlElement()||
|+|AgrmtDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgrmtFrmwk),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr011001.AgreementFramework1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Colr011001.GenericIdentification30||XmlElement()||
|+|AgrmtFrmwk|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validChoice(PrtryId,AgrmtFrmwk))|

---

## Enum ISO20022.Colr011001.AgreementFramework1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NONR|Int32||XmlEnum("""NONR""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||DERV|Int32||XmlEnum("""DERV""")||
||BBAA|Int32||XmlEnum("""BBAA""")||
||FBAA|Int32||XmlEnum("""FBAA""")||

---

## Value ISO20022.Colr011001.BlockChainAddressWallet5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr011001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr011001.CollateralAccount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr011001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr011001.CollateralAccountIdentificationType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr011001.GenericIdentification36||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Tp))|

---

## Enum ISO20022.Colr011001.CollateralAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFLT|Int32||XmlEnum("""DFLT""")||
||MGIN|Int32||XmlEnum("""MGIN""")||
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Value ISO20022.Colr011001.CollateralSubstitutionResponse1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AccptdAmt|ISO20022.Colr011001.ActiveCurrencyAndAmount||XmlElement()||
|+|CollSbstitnReqId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AccptdAmt))|

---

## Value ISO20022.Colr011001.CollateralSubstitutionResponse3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctnRsnInf|String||XmlElement()||
|+|RjctnRsn|String||XmlElement()||
|+|RjctdAmt|ISO20022.Colr011001.ActiveCurrencyAndAmount||XmlElement()||
|+|CollSbstitnReqId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdAmt))|

---

## Entity ISO20022.Colr011001.CollateralSubstitutionResponseV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr011001.SupplementaryData1>||XmlElement()||
|#|SbstitnRspn|ISO20022.Colr011001.SubstitutionResponse2||XmlElement()||
|#|Agrmt|ISO20022.Colr011001.Agreement4||XmlElement()||
|#|Oblgtn|ISO20022.Colr011001.Obligation9||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(SbstitnRspn),validElement(Agrmt),validElement(Oblgtn))|

---

## Value ISO20022.Colr011001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Colr011001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollSbstitnRspn|ISO20022.Colr011001.CollateralSubstitutionResponseV05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollSbstitnRspn))|

---

## Enum ISO20022.Colr011001.ExposureType11Code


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

## Value ISO20022.Colr011001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Colr011001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr011001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr011001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Colr011001.Obligation9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValtnDt|ISO20022.Colr011001.DateAndDateTime2Choice||XmlElement()||
|+|XpsrTp|String||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr011001.BlockChainAddressWallet5||XmlElement()||
|+|CollAcctId|ISO20022.Colr011001.CollateralAccount3||XmlElement()||
|+|SvcgPtyB|ISO20022.Colr011001.PartyIdentification178Choice||XmlElement()||
|+|PtyB|ISO20022.Colr011001.PartyIdentification178Choice||XmlElement()||
|+|SvcgPtyA|ISO20022.Colr011001.PartyIdentification178Choice||XmlElement()||
|+|PtyA|ISO20022.Colr011001.PartyIdentification178Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValtnDt),validElement(BlckChainAdrOrWllt),validElement(CollAcctId),validElement(SvcgPtyB),validElement(PtyB),validElement(SvcgPtyA),validElement(PtyA))|

---

## Value ISO20022.Colr011001.PartyIdentification178Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr011001.NameAndAddress6||XmlElement()||
|+|PrtryId|ISO20022.Colr011001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr011001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Enum ISO20022.Colr011001.RejectionReason68Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||INID|Int32||XmlEnum("""INID""")||
||ELIG|Int32||XmlEnum("""ELIG""")||
||CONL|Int32||XmlEnum("""CONL""")||
||ICOL|Int32||XmlEnum("""ICOL""")||
||UKWN|Int32||XmlEnum("""UKWN""")||
||EVNM|Int32||XmlEnum("""EVNM""")||
||DSEC|Int32||XmlEnum("""DSEC""")||

---

## Enum ISO20022.Colr011001.Status4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PACK|Int32||XmlEnum("""PACK""")||
||REJT|Int32||XmlEnum("""REJT""")||

---

## Value ISO20022.Colr011001.SubstitutionResponse2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollSbstitnRjctnDtls|ISO20022.Colr011001.CollateralSubstitutionResponse3||XmlElement()||
|+|CollSbstitnAccptncDtls|ISO20022.Colr011001.CollateralSubstitutionResponse1||XmlElement()||
|+|RspnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollSbstitnRjctnDtls),validElement(CollSbstitnAccptncDtls))|

---

## Value ISO20022.Colr011001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr011001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr011001.SupplementaryDataEnvelope1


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

