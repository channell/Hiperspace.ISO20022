# auth.067.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth067001.ActiveCurrencyAnd24Amount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth067001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Auth067001.AssetClassDetailedSubProductType16Code {
        ZINC = 
        WTIO = 
        WHSG = 
        URAL = 
        TTFG = 
        TINN = 
        TAPI = 
        TNKR = 
        STEL = 
        SOYB = 
        SLVR = 
        ROBU = 
        RICE = 
        BRWN = 
        RPSD = 
        POTA = 
        PTNM = 
        PKLD = 
        PLDM = 
        OTHR = 
        FITR = 
        FWHT = 
        EUAA = 
        EUAE = 
        ETHA = 
        ESPO = 
        ERUE = 
        DUBA = 
        DBCR = 
        DSEL = 
        COPR = 
        CSHP = 
        COND = 
        CCOA = 
        CBLT = 
        CERE = 
        CNDA = 
        BRNX = 
        BRNT = 
        BDSL = 
        BSLD = 
        BAKK = 
        ALUA = 
        ALUM = 
        OFFP = 
        NICK = 
        NGLO = 
        NCGG = 
        NASC = 
        NBPG = 
        NAPH = 
        MOLY = 
        MWHT = 
        MARS = 
        CORN = 
        LNGG = 
        LLSO = 
        LEAD = 
        LAMP = 
        KERO = 
        JTFL = 
        IRON = 
        HEAT = 
        GASP = 
        GSLN = 
        GOIL = 
        FOIL = 
        FUEL = 
        FXMJ = 
        FXEM = 
        FXCR = 
    }
    class ISO20022.Auth067001.AssetClassDetailedSubProductType1Choice {
        + Prtry  : ISO20022.Auth067001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Auth067001.AssetClassDetailedSubProductType1Choice *-- ISO20022.Auth067001.GenericIdentification36
    class ISO20022.Auth067001.AssetHolding1 {
        + CollRqrmnt  : String
        + AsstTp  : ISO20022.Auth067001.AssetHolding1Choice
        + PstHrcutVal  : ISO20022.Auth067001.ActiveCurrencyAnd24Amount
    }
    ISO20022.Auth067001.AssetHolding1 *-- ISO20022.Auth067001.AssetHolding1Choice
    ISO20022.Auth067001.AssetHolding1 *-- ISO20022.Auth067001.ActiveCurrencyAnd24Amount
    class ISO20022.Auth067001.AssetHolding1Choice {
        + Cmmdty  : ISO20022.Auth067001.Commodity2
        + Grnt  : ISO20022.Auth067001.Guarantee1
        + Scty  : ISO20022.Auth067001.SecurityIdentificationAndAmount1
        + Csh  : ISO20022.Auth067001.ActiveCurrencyAndAmount
        + Trpty  : ISO20022.Auth067001.ActiveCurrencyAndAmount
        + Gold  : ISO20022.Auth067001.ActiveCurrencyAndAmount
    }
    ISO20022.Auth067001.AssetHolding1Choice *-- ISO20022.Auth067001.Commodity2
    ISO20022.Auth067001.AssetHolding1Choice *-- ISO20022.Auth067001.Guarantee1
    ISO20022.Auth067001.AssetHolding1Choice *-- ISO20022.Auth067001.SecurityIdentificationAndAmount1
    ISO20022.Auth067001.AssetHolding1Choice *-- ISO20022.Auth067001.ActiveCurrencyAndAmount
    ISO20022.Auth067001.AssetHolding1Choice *-- ISO20022.Auth067001.ActiveCurrencyAndAmount
    ISO20022.Auth067001.AssetHolding1Choice *-- ISO20022.Auth067001.ActiveCurrencyAndAmount
    class ISO20022.Auth067001.CCPCollateralReportV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth067001.SupplementaryData1~
        # CollAcctOwnr  : global::System.Collections.Generic.List~ISO20022.Auth067001.CollateralAccount4~
    }
    ISO20022.Auth067001.CCPCollateralReportV01 *-- ISO20022.Auth067001.SupplementaryData1
    ISO20022.Auth067001.CCPCollateralReportV01 *-- ISO20022.Auth067001.CollateralAccount4
    class ISO20022.Auth067001.CollateralAccount4 {
        + AsstHldg  : global::System.Collections.Generic.List~ISO20022.Auth067001.AssetHolding1~
        + Id  : ISO20022.Auth067001.GenericIdentification165
    }
    ISO20022.Auth067001.CollateralAccount4 *-- ISO20022.Auth067001.AssetHolding1
    ISO20022.Auth067001.CollateralAccount4 *-- ISO20022.Auth067001.GenericIdentification165
    class ISO20022.Auth067001.CollateralAccountType3Code {
        DFLT = 
        MGIN = 
    }
    class ISO20022.Auth067001.Commodity2 {
        + CmmdtyTp  : ISO20022.Auth067001.AssetClassDetailedSubProductType1Choice
        + MktVal  : ISO20022.Auth067001.ActiveCurrencyAnd24Amount
    }
    ISO20022.Auth067001.Commodity2 *-- ISO20022.Auth067001.AssetClassDetailedSubProductType1Choice
    ISO20022.Auth067001.Commodity2 *-- ISO20022.Auth067001.ActiveCurrencyAnd24Amount
    class ISO20022.Auth067001.GenericIdentification165 {
        + SchmeNm  : String
        + Issr  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Auth067001.GenericIdentification168 {
        + SchmeNm  : String
        + Issr  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Auth067001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Auth067001.Guarantee1 {
        + Amt  : ISO20022.Auth067001.ActiveCurrencyAndAmount
        + Prvdr  : ISO20022.Auth067001.PartyIdentification118Choice
    }
    ISO20022.Auth067001.Guarantee1 *-- ISO20022.Auth067001.ActiveCurrencyAndAmount
    ISO20022.Auth067001.Guarantee1 *-- ISO20022.Auth067001.PartyIdentification118Choice
    class ISO20022.Auth067001.PartyIdentification118Choice {
        + Prtry  : ISO20022.Auth067001.GenericIdentification168
        + LEI  : String
    }
    ISO20022.Auth067001.PartyIdentification118Choice *-- ISO20022.Auth067001.GenericIdentification168
    class ISO20022.Auth067001.ProductType7Code {
        OTHR = 
        EQUI = 
        SVGN = 
    }
    class ISO20022.Auth067001.SchemeIdentificationType1Code {
        CLIM = 
        POSI = 
        COLL = 
        MARG = 
    }
    class ISO20022.Auth067001.SecurityIdentificationAndAmount1 {
        + FinInstrmTp  : String
        + MktVal  : ISO20022.Auth067001.ActiveCurrencyAnd24Amount
        + Id  : String
    }
    ISO20022.Auth067001.SecurityIdentificationAndAmount1 *-- ISO20022.Auth067001.ActiveCurrencyAnd24Amount
    class ISO20022.Auth067001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth067001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth067001.SupplementaryData1 *-- ISO20022.Auth067001.SupplementaryDataEnvelope1
    class ISO20022.Auth067001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Auth067001.ActiveCurrencyAnd24Amount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Auth067001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Auth067001.AssetClassDetailedSubProductType16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ZINC|Int32||XmlEnum("""ZINC""")||
||WTIO|Int32||XmlEnum("""WTIO""")||
||WHSG|Int32||XmlEnum("""WHSG""")||
||URAL|Int32||XmlEnum("""URAL""")||
||TTFG|Int32||XmlEnum("""TTFG""")||
||TINN|Int32||XmlEnum("""TINN""")||
||TAPI|Int32||XmlEnum("""TAPI""")||
||TNKR|Int32||XmlEnum("""TNKR""")||
||STEL|Int32||XmlEnum("""STEL""")||
||SOYB|Int32||XmlEnum("""SOYB""")||
||SLVR|Int32||XmlEnum("""SLVR""")||
||ROBU|Int32||XmlEnum("""ROBU""")||
||RICE|Int32||XmlEnum("""RICE""")||
||BRWN|Int32||XmlEnum("""BRWN""")||
||RPSD|Int32||XmlEnum("""RPSD""")||
||POTA|Int32||XmlEnum("""POTA""")||
||PTNM|Int32||XmlEnum("""PTNM""")||
||PKLD|Int32||XmlEnum("""PKLD""")||
||PLDM|Int32||XmlEnum("""PLDM""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||FITR|Int32||XmlEnum("""FITR""")||
||FWHT|Int32||XmlEnum("""FWHT""")||
||EUAA|Int32||XmlEnum("""EUAA""")||
||EUAE|Int32||XmlEnum("""EUAE""")||
||ETHA|Int32||XmlEnum("""ETHA""")||
||ESPO|Int32||XmlEnum("""ESPO""")||
||ERUE|Int32||XmlEnum("""ERUE""")||
||DUBA|Int32||XmlEnum("""DUBA""")||
||DBCR|Int32||XmlEnum("""DBCR""")||
||DSEL|Int32||XmlEnum("""DSEL""")||
||COPR|Int32||XmlEnum("""COPR""")||
||CSHP|Int32||XmlEnum("""CSHP""")||
||COND|Int32||XmlEnum("""COND""")||
||CCOA|Int32||XmlEnum("""CCOA""")||
||CBLT|Int32||XmlEnum("""CBLT""")||
||CERE|Int32||XmlEnum("""CERE""")||
||CNDA|Int32||XmlEnum("""CNDA""")||
||BRNX|Int32||XmlEnum("""BRNX""")||
||BRNT|Int32||XmlEnum("""BRNT""")||
||BDSL|Int32||XmlEnum("""BDSL""")||
||BSLD|Int32||XmlEnum("""BSLD""")||
||BAKK|Int32||XmlEnum("""BAKK""")||
||ALUA|Int32||XmlEnum("""ALUA""")||
||ALUM|Int32||XmlEnum("""ALUM""")||
||OFFP|Int32||XmlEnum("""OFFP""")||
||NICK|Int32||XmlEnum("""NICK""")||
||NGLO|Int32||XmlEnum("""NGLO""")||
||NCGG|Int32||XmlEnum("""NCGG""")||
||NASC|Int32||XmlEnum("""NASC""")||
||NBPG|Int32||XmlEnum("""NBPG""")||
||NAPH|Int32||XmlEnum("""NAPH""")||
||MOLY|Int32||XmlEnum("""MOLY""")||
||MWHT|Int32||XmlEnum("""MWHT""")||
||MARS|Int32||XmlEnum("""MARS""")||
||CORN|Int32||XmlEnum("""CORN""")||
||LNGG|Int32||XmlEnum("""LNGG""")||
||LLSO|Int32||XmlEnum("""LLSO""")||
||LEAD|Int32||XmlEnum("""LEAD""")||
||LAMP|Int32||XmlEnum("""LAMP""")||
||KERO|Int32||XmlEnum("""KERO""")||
||JTFL|Int32||XmlEnum("""JTFL""")||
||IRON|Int32||XmlEnum("""IRON""")||
||HEAT|Int32||XmlEnum("""HEAT""")||
||GASP|Int32||XmlEnum("""GASP""")||
||GSLN|Int32||XmlEnum("""GSLN""")||
||GOIL|Int32||XmlEnum("""GOIL""")||
||FOIL|Int32||XmlEnum("""FOIL""")||
||FUEL|Int32||XmlEnum("""FUEL""")||
||FXMJ|Int32||XmlEnum("""FXMJ""")||
||FXEM|Int32||XmlEnum("""FXEM""")||
||FXCR|Int32||XmlEnum("""FXCR""")||

---

## Value ISO20022.Auth067001.AssetClassDetailedSubProductType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Auth067001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Auth067001.AssetHolding1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollRqrmnt|String||XmlElement()||
|+|AsstTp|ISO20022.Auth067001.AssetHolding1Choice||XmlElement()||
|+|PstHrcutVal|ISO20022.Auth067001.ActiveCurrencyAnd24Amount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AsstTp),validElement(PstHrcutVal))|

---

## Value ISO20022.Auth067001.AssetHolding1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmmdty|ISO20022.Auth067001.Commodity2||XmlElement()||
|+|Grnt|ISO20022.Auth067001.Guarantee1||XmlElement()||
|+|Scty|ISO20022.Auth067001.SecurityIdentificationAndAmount1||XmlElement()||
|+|Csh|ISO20022.Auth067001.ActiveCurrencyAndAmount||XmlElement()||
|+|Trpty|ISO20022.Auth067001.ActiveCurrencyAndAmount||XmlElement()||
|+|Gold|ISO20022.Auth067001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cmmdty),validElement(Grnt),validElement(Scty),validElement(Csh),validElement(Trpty),validElement(Gold),validChoice(Cmmdty,Grnt,Scty,Csh,Trpty,Gold))|

---

## Entity ISO20022.Auth067001.CCPCollateralReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth067001.SupplementaryData1>||XmlElement()||
|#|CollAcctOwnr|global::System.Collections.Generic.List<ISO20022.Auth067001.CollateralAccount4>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CollAcctOwnr""",CollAcctOwnr),validList("""CollAcctOwnr""",CollAcctOwnr),validElement(CollAcctOwnr))|

---

## Value ISO20022.Auth067001.CollateralAccount4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AsstHldg|global::System.Collections.Generic.List<ISO20022.Auth067001.AssetHolding1>||XmlElement()||
|+|Id|ISO20022.Auth067001.GenericIdentification165||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AsstHldg""",AsstHldg),validList("""AsstHldg""",AsstHldg),validElement(AsstHldg),validElement(Id))|

---

## Enum ISO20022.Auth067001.CollateralAccountType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFLT|Int32||XmlEnum("""DFLT""")||
||MGIN|Int32||XmlEnum("""MGIN""")||

---

## Value ISO20022.Auth067001.Commodity2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmmdtyTp|ISO20022.Auth067001.AssetClassDetailedSubProductType1Choice||XmlElement()||
|+|MktVal|ISO20022.Auth067001.ActiveCurrencyAnd24Amount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmmdtyTp),validElement(MktVal))|

---

## Type ISO20022.Auth067001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CCPCollRpt|ISO20022.Auth067001.CCPCollateralReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CCPCollRpt))|

---

## Value ISO20022.Auth067001.GenericIdentification165


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth067001.GenericIdentification168


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth067001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth067001.Guarantee1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Auth067001.ActiveCurrencyAndAmount||XmlElement()||
|+|Prvdr|ISO20022.Auth067001.PartyIdentification118Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Prvdr))|

---

## Value ISO20022.Auth067001.PartyIdentification118Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Auth067001.GenericIdentification168||XmlElement()||
|+|LEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validChoice(Prtry,LEI))|

---

## Enum ISO20022.Auth067001.ProductType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||EQUI|Int32||XmlEnum("""EQUI""")||
||SVGN|Int32||XmlEnum("""SVGN""")||

---

## Enum ISO20022.Auth067001.SchemeIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLIM|Int32||XmlEnum("""CLIM""")||
||POSI|Int32||XmlEnum("""POSI""")||
||COLL|Int32||XmlEnum("""COLL""")||
||MARG|Int32||XmlEnum("""MARG""")||

---

## Value ISO20022.Auth067001.SecurityIdentificationAndAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmTp|String||XmlElement()||
|+|MktVal|ISO20022.Auth067001.ActiveCurrencyAnd24Amount||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MktVal),validPattern("""Id""",Id,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Auth067001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth067001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth067001.SupplementaryDataEnvelope1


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

