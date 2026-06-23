# semt.024.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt024001.AccountIdentification5 {
        + Tp  : ISO20022.Semt024001.GenericIdentification30
        + Nm  : String
        + Id  : String
    }
    ISO20022.Semt024001.AccountIdentification5 *-- ISO20022.Semt024001.GenericIdentification30
    class ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt024001.AmountAndDirection30 {
        + Sgn  : String
        + Amt  : ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Semt024001.AmountAndDirection30 *-- ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Semt024001.AmountAndDirection31 {
        + ShrtLngInd  : String
        + Amt  : ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Semt024001.AmountAndDirection31 *-- ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Semt024001.AmountAndRate2 {
        + Rate  : Decimal
        + Amt  : ISO20022.Semt024001.AmountAndDirection30
    }
    ISO20022.Semt024001.AmountAndRate2 *-- ISO20022.Semt024001.AmountAndDirection30
    class ISO20022.Semt024001.BalanceDetails5 {
        + DtldBal  : global::System.Collections.Generic.List~ISO20022.Semt024001.BalanceDetails6~
        + Amt  : ISO20022.Semt024001.AmountAndDirection31
        + Urlsd  : String
        + Tp  : ISO20022.Semt024001.BalanceType6Choice
    }
    ISO20022.Semt024001.BalanceDetails5 *-- ISO20022.Semt024001.BalanceDetails6
    ISO20022.Semt024001.BalanceDetails5 *-- ISO20022.Semt024001.AmountAndDirection31
    ISO20022.Semt024001.BalanceDetails5 *-- ISO20022.Semt024001.BalanceType6Choice
    class ISO20022.Semt024001.BalanceDetails6 {
        + Amt  : ISO20022.Semt024001.AmountAndDirection31
        + Urlsd  : String
        + Tp  : ISO20022.Semt024001.BalanceType7Choice
        + Ctgy  : String
    }
    ISO20022.Semt024001.BalanceDetails6 *-- ISO20022.Semt024001.AmountAndDirection31
    ISO20022.Semt024001.BalanceDetails6 *-- ISO20022.Semt024001.BalanceType7Choice
    class ISO20022.Semt024001.BalanceType13Code {
        RECE = 
        PAYA = 
        OTHR = 
        IIOF = 
        EXPN = 
        REVE = 
        BORR = 
        CASE = 
        INVE = 
    }
    class ISO20022.Semt024001.BalanceType6Choice {
        + Prtry  : ISO20022.Semt024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt024001.BalanceType6Choice *-- ISO20022.Semt024001.GenericIdentification30
    class ISO20022.Semt024001.BalanceType7Choice {
        + Acct  : ISO20022.Semt024001.AccountIdentification5
        + Prtry  : ISO20022.Semt024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt024001.BalanceType7Choice *-- ISO20022.Semt024001.AccountIdentification5
    ISO20022.Semt024001.BalanceType7Choice *-- ISO20022.Semt024001.GenericIdentification30
    class ISO20022.Semt024001.DateAndDateTimeChoice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt024001.DatePeriodDetails {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Semt024001.EventFrequency1Code {
        ONDE = 
        OVNG = 
        INDA = 
        ADHO = 
        DAIL = 
        WEEK = 
        TOWK = 
        TWMN = 
        MNTH = 
        TOMN = 
        QUTR = 
        SEMI = 
        YEAR = 
    }
    class ISO20022.Semt024001.FinancialAssetBalanceType1Code {
        FXSP = 
        FXFD = 
        RXRP = 
        TREP = 
        XREP = 
        REPO = 
        FRAG = 
        FWBO = 
        ZOOO = 
        VRDN = 
        UNBO = 
        UNBW = 
        TIDE = 
        TSTP = 
        STIF = 
        SLMA = 
        MBON = 
        MPRP = 
        IETM = 
        TAAB = 
        GNMA = 
        FLNO = 
        FNMA = 
        FEHL = 
        FEHA = 
        FEAD = 
        DISC = 
        CPPE = 
        COPR = 
        CMOO = 
        CLOB = 
        CDEO = 
        CEOD = 
        CBOO = 
        SYBL = 
        BAAP = 
        PROP = 
        GOLD = 
        FOIV = 
        CUEX = 
        SWAP = 
        FUTR = 
        OPTN = 
        GBND = 
        CBND = 
        CONV = 
        BOND = 
        WARR = 
        RGHT = 
        XFUN = 
        MFUN = 
        PREF = 
        CSTK = 
        EQUI = 
        TIPS = 
        CASH = 
        FXTR = 
        SCAS = 
        OINT = 
        ACRU = 
    }
    class ISO20022.Semt024001.FinancialAssetTypeCategory1Code {
        OTHR = 
        MMKT = 
        DERV = 
        ENTL = 
        DEBT = 
        EQTY = 
    }
    class ISO20022.Semt024001.Frequency8Choice {
        + Prtry  : ISO20022.Semt024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt024001.Frequency8Choice *-- ISO20022.Semt024001.GenericIdentification30
    class ISO20022.Semt024001.GenericIdentification29 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt024001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt024001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt024001.InvestmentFund1 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt024001.SupplementaryData1~
        + Pric  : global::System.Collections.Generic.List~ISO20022.Semt024001.PriceInformation10~
        + TtlVal  : ISO20022.Semt024001.AmountAndDirection30
        + TxnlUnits  : Decimal
        + TtlUnitsOutsdng  : Decimal
        + ClssTp  : String
        + FinInstrmId  : ISO20022.Semt024001.SecurityIdentification14
    }
    ISO20022.Semt024001.InvestmentFund1 *-- ISO20022.Semt024001.SupplementaryData1
    ISO20022.Semt024001.InvestmentFund1 *-- ISO20022.Semt024001.PriceInformation10
    ISO20022.Semt024001.InvestmentFund1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.InvestmentFund1 *-- ISO20022.Semt024001.SecurityIdentification14
    class ISO20022.Semt024001.OtherIdentification1 {
        + Tp  : ISO20022.Semt024001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt024001.OtherIdentification1 *-- ISO20022.Semt024001.IdentificationSource3Choice
    class ISO20022.Semt024001.Pagination {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt024001.PortfolioBalance1 {
        + DtldBal  : global::System.Collections.Generic.List~ISO20022.Semt024001.BalanceDetails6~
        + SummryBal  : global::System.Collections.Generic.List~ISO20022.Semt024001.BalanceDetails5~
    }
    ISO20022.Semt024001.PortfolioBalance1 *-- ISO20022.Semt024001.BalanceDetails6
    ISO20022.Semt024001.PortfolioBalance1 *-- ISO20022.Semt024001.BalanceDetails5
    class ISO20022.Semt024001.PriceAndDirection1 {
        + Sgn  : String
        + Val  : ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    }
    ISO20022.Semt024001.PriceAndDirection1 *-- ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Semt024001.PriceInformation10 {
        + AmtOfChng  : ISO20022.Semt024001.PriceValueAndRate4
        + PrvsPric  : ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Tp  : ISO20022.Semt024001.TypeOfPrice27Choice
        + CurPric  : ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    }
    ISO20022.Semt024001.PriceInformation10 *-- ISO20022.Semt024001.PriceValueAndRate4
    ISO20022.Semt024001.PriceInformation10 *-- ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    ISO20022.Semt024001.PriceInformation10 *-- ISO20022.Semt024001.TypeOfPrice27Choice
    ISO20022.Semt024001.PriceInformation10 *-- ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Semt024001.PriceValueAndRate4 {
        + Rate  : Decimal
        + Val  : ISO20022.Semt024001.PriceAndDirection1
    }
    ISO20022.Semt024001.PriceValueAndRate4 *-- ISO20022.Semt024001.PriceAndDirection1
    class ISO20022.Semt024001.Report4 {
        + ActvtyInd  : String
        + AudtdInd  : String
        + RptSrc  : ISO20022.Semt024001.StatementSource1Choice
        + RptPrd  : ISO20022.Semt024001.DatePeriodDetails
        + RptBsis  : ISO20022.Semt024001.StatementBasis6Choice
        + UpdTp  : ISO20022.Semt024001.UpdateType4Choice
        + Frqcy  : ISO20022.Semt024001.Frequency8Choice
        + PrvsRptDtTm  : ISO20022.Semt024001.DateAndDateTimeChoice
        + CreDtTm  : ISO20022.Semt024001.DateAndDateTimeChoice
        + RptDtTm  : ISO20022.Semt024001.DateAndDateTimeChoice
        + RptId  : String
        + QryRef  : String
        + RptNb  : String
    }
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.StatementSource1Choice
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.DatePeriodDetails
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.StatementBasis6Choice
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.UpdateType4Choice
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.Frequency8Choice
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.DateAndDateTimeChoice
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.DateAndDateTimeChoice
    ISO20022.Semt024001.Report4 *-- ISO20022.Semt024001.DateAndDateTimeChoice
    class ISO20022.Semt024001.SecuritiesAccount21 {
        + FXRate  : Decimal
        + RptgCcy  : String
        + BaseCcy  : String
        + SubAcct  : ISO20022.Semt024001.AccountIdentification5
        + Acct  : ISO20022.Semt024001.AccountIdentification5
    }
    ISO20022.Semt024001.SecuritiesAccount21 *-- ISO20022.Semt024001.AccountIdentification5
    ISO20022.Semt024001.SecuritiesAccount21 *-- ISO20022.Semt024001.AccountIdentification5
    class ISO20022.Semt024001.SecurityIdentification14 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt024001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Semt024001.SecurityIdentification14 *-- ISO20022.Semt024001.OtherIdentification1
    class ISO20022.Semt024001.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Semt024001.StatementBasis1Code {
        TRAD = 
        SETT = 
        CONT = 
    }
    class ISO20022.Semt024001.StatementBasis6Choice {
        + Prtry  : ISO20022.Semt024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt024001.StatementBasis6Choice *-- ISO20022.Semt024001.GenericIdentification30
    class ISO20022.Semt024001.StatementSource1Choice {
        + Prtry  : ISO20022.Semt024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt024001.StatementSource1Choice *-- ISO20022.Semt024001.GenericIdentification30
    class ISO20022.Semt024001.StatementSource1Code {
        CUST = 
        ACCT = 
    }
    class ISO20022.Semt024001.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Semt024001.SupplementaryData1 {
        + Envlp  : ISO20022.Semt024001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt024001.SupplementaryData1 *-- ISO20022.Semt024001.SupplementaryDataEnvelope1
    class ISO20022.Semt024001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt024001.TotalPortfolioValuation1 {
        + InvstmtFndDtls  : global::System.Collections.Generic.List~ISO20022.Semt024001.InvestmentFund1~
        + AcrdIncm  : ISO20022.Semt024001.AmountAndDirection30
        + RealsdGnOrLoss  : ISO20022.Semt024001.AmountAndDirection31
        + UrlsdGnOrLoss  : ISO20022.Semt024001.AmountAndDirection31
        + ExpnssPd  : ISO20022.Semt024001.AmountAndDirection30
        + IncmRcvd  : ISO20022.Semt024001.AmountAndDirection30
        + TtlDsbrsmnts  : ISO20022.Semt024001.AmountAndDirection30
        + TtlRcts  : ISO20022.Semt024001.AmountAndDirection30
        + TtlBookValChng  : ISO20022.Semt024001.AmountAndRate2
        + PrvsTtlBookVal  : ISO20022.Semt024001.AmountAndDirection30
        + TtlBookVal  : ISO20022.Semt024001.AmountAndDirection30
        + TtlPrtflValChng  : ISO20022.Semt024001.AmountAndRate2
        + PrvsTtlPrtflVal  : ISO20022.Semt024001.AmountAndDirection30
        + TtlPrtflVal  : ISO20022.Semt024001.AmountAndDirection30
    }
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.InvestmentFund1
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection31
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection31
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndRate2
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndRate2
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    ISO20022.Semt024001.TotalPortfolioValuation1 *-- ISO20022.Semt024001.AmountAndDirection30
    class ISO20022.Semt024001.TotalPortfolioValuationReportV01 {
        # SplmtryData  : ISO20022.Semt024001.SupplementaryData1
        # Bal  : ISO20022.Semt024001.PortfolioBalance1
        # TtlPrtflValtn  : ISO20022.Semt024001.TotalPortfolioValuation1
        # AcctDtls  : ISO20022.Semt024001.SecuritiesAccount21
        # RptGnlDtls  : ISO20022.Semt024001.Report4
        # Pgntn  : ISO20022.Semt024001.Pagination
    }
    ISO20022.Semt024001.TotalPortfolioValuationReportV01 *-- ISO20022.Semt024001.SupplementaryData1
    ISO20022.Semt024001.TotalPortfolioValuationReportV01 *-- ISO20022.Semt024001.PortfolioBalance1
    ISO20022.Semt024001.TotalPortfolioValuationReportV01 *-- ISO20022.Semt024001.TotalPortfolioValuation1
    ISO20022.Semt024001.TotalPortfolioValuationReportV01 *-- ISO20022.Semt024001.SecuritiesAccount21
    ISO20022.Semt024001.TotalPortfolioValuationReportV01 *-- ISO20022.Semt024001.Report4
    ISO20022.Semt024001.TotalPortfolioValuationReportV01 *-- ISO20022.Semt024001.Pagination
    class ISO20022.Semt024001.TypeOfPrice27Choice {
        + Prtry  : ISO20022.Semt024001.GenericIdentification29
        + Cd  : String
    }
    ISO20022.Semt024001.TypeOfPrice27Choice *-- ISO20022.Semt024001.GenericIdentification29
    class ISO20022.Semt024001.TypeOfPrice30Code {
        SUBN = 
        REDN = 
        ENAV = 
        GUAR = 
        NAUP = 
        ACTU = 
        DDVR = 
        SWIC = 
        RINV = 
        MIDD = 
        SWNG = 
        INTE = 
        CANC = 
        CREA = 
        NAVL = 
        OFFR = 
        BIDE = 
    }
    class ISO20022.Semt024001.Unrealised1Code {
        LOSS = 
        GAIN = 
    }
    class ISO20022.Semt024001.UpdateType4Choice {
        + Prtry  : ISO20022.Semt024001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt024001.UpdateType4Choice *-- ISO20022.Semt024001.GenericIdentification30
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

## Value ISO20022.Semt024001.AccountIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt024001.AmountAndDirection30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Semt024001.AmountAndDirection31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtLngInd|String||XmlElement()||
|+|Amt|ISO20022.Semt024001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Semt024001.AmountAndRate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Amt|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Semt024001.BalanceDetails5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldBal|global::System.Collections.Generic.List<ISO20022.Semt024001.BalanceDetails6>||XmlElement()||
|+|Amt|ISO20022.Semt024001.AmountAndDirection31||XmlElement()||
|+|Urlsd|String||XmlElement()||
|+|Tp|ISO20022.Semt024001.BalanceType6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DtldBal""",DtldBal),validElement(DtldBal),validElement(Amt),validElement(Tp))|

---

## Value ISO20022.Semt024001.BalanceDetails6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Semt024001.AmountAndDirection31||XmlElement()||
|+|Urlsd|String||XmlElement()||
|+|Tp|ISO20022.Semt024001.BalanceType7Choice||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Tp))|

---

## Enum ISO20022.Semt024001.BalanceType13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||PAYA|Int32||XmlEnum("""PAYA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IIOF|Int32||XmlEnum("""IIOF""")||
||EXPN|Int32||XmlEnum("""EXPN""")||
||REVE|Int32||XmlEnum("""REVE""")||
||BORR|Int32||XmlEnum("""BORR""")||
||CASE|Int32||XmlEnum("""CASE""")||
||INVE|Int32||XmlEnum("""INVE""")||

---

## Value ISO20022.Semt024001.BalanceType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt024001.BalanceType7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Acct|ISO20022.Semt024001.AccountIdentification5||XmlElement()||
|+|Prtry|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Acct),validElement(Prtry),validChoice(Acct,Prtry,Cd))|

---

## Value ISO20022.Semt024001.DateAndDateTimeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Semt024001.DatePeriodDetails


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Semt024001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlPrtflValtnRpt|ISO20022.Semt024001.TotalPortfolioValuationReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlPrtflValtnRpt))|

---

## Enum ISO20022.Semt024001.EventFrequency1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONDE|Int32||XmlEnum("""ONDE""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||INDA|Int32||XmlEnum("""INDA""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||TOWK|Int32||XmlEnum("""TOWK""")||
||TWMN|Int32||XmlEnum("""TWMN""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||TOMN|Int32||XmlEnum("""TOMN""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Enum ISO20022.Semt024001.FinancialAssetBalanceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FXSP|Int32||XmlEnum("""FXSP""")||
||FXFD|Int32||XmlEnum("""FXFD""")||
||RXRP|Int32||XmlEnum("""RXRP""")||
||TREP|Int32||XmlEnum("""TREP""")||
||XREP|Int32||XmlEnum("""XREP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||FRAG|Int32||XmlEnum("""FRAG""")||
||FWBO|Int32||XmlEnum("""FWBO""")||
||ZOOO|Int32||XmlEnum("""ZOOO""")||
||VRDN|Int32||XmlEnum("""VRDN""")||
||UNBO|Int32||XmlEnum("""UNBO""")||
||UNBW|Int32||XmlEnum("""UNBW""")||
||TIDE|Int32||XmlEnum("""TIDE""")||
||TSTP|Int32||XmlEnum("""TSTP""")||
||STIF|Int32||XmlEnum("""STIF""")||
||SLMA|Int32||XmlEnum("""SLMA""")||
||MBON|Int32||XmlEnum("""MBON""")||
||MPRP|Int32||XmlEnum("""MPRP""")||
||IETM|Int32||XmlEnum("""IETM""")||
||TAAB|Int32||XmlEnum("""TAAB""")||
||GNMA|Int32||XmlEnum("""GNMA""")||
||FLNO|Int32||XmlEnum("""FLNO""")||
||FNMA|Int32||XmlEnum("""FNMA""")||
||FEHL|Int32||XmlEnum("""FEHL""")||
||FEHA|Int32||XmlEnum("""FEHA""")||
||FEAD|Int32||XmlEnum("""FEAD""")||
||DISC|Int32||XmlEnum("""DISC""")||
||CPPE|Int32||XmlEnum("""CPPE""")||
||COPR|Int32||XmlEnum("""COPR""")||
||CMOO|Int32||XmlEnum("""CMOO""")||
||CLOB|Int32||XmlEnum("""CLOB""")||
||CDEO|Int32||XmlEnum("""CDEO""")||
||CEOD|Int32||XmlEnum("""CEOD""")||
||CBOO|Int32||XmlEnum("""CBOO""")||
||SYBL|Int32||XmlEnum("""SYBL""")||
||BAAP|Int32||XmlEnum("""BAAP""")||
||PROP|Int32||XmlEnum("""PROP""")||
||GOLD|Int32||XmlEnum("""GOLD""")||
||FOIV|Int32||XmlEnum("""FOIV""")||
||CUEX|Int32||XmlEnum("""CUEX""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||GBND|Int32||XmlEnum("""GBND""")||
||CBND|Int32||XmlEnum("""CBND""")||
||CONV|Int32||XmlEnum("""CONV""")||
||BOND|Int32||XmlEnum("""BOND""")||
||WARR|Int32||XmlEnum("""WARR""")||
||RGHT|Int32||XmlEnum("""RGHT""")||
||XFUN|Int32||XmlEnum("""XFUN""")||
||MFUN|Int32||XmlEnum("""MFUN""")||
||PREF|Int32||XmlEnum("""PREF""")||
||CSTK|Int32||XmlEnum("""CSTK""")||
||EQUI|Int32||XmlEnum("""EQUI""")||
||TIPS|Int32||XmlEnum("""TIPS""")||
||CASH|Int32||XmlEnum("""CASH""")||
||FXTR|Int32||XmlEnum("""FXTR""")||
||SCAS|Int32||XmlEnum("""SCAS""")||
||OINT|Int32||XmlEnum("""OINT""")||
||ACRU|Int32||XmlEnum("""ACRU""")||

---

## Enum ISO20022.Semt024001.FinancialAssetTypeCategory1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MMKT|Int32||XmlEnum("""MMKT""")||
||DERV|Int32||XmlEnum("""DERV""")||
||ENTL|Int32||XmlEnum("""ENTL""")||
||DEBT|Int32||XmlEnum("""DEBT""")||
||EQTY|Int32||XmlEnum("""EQTY""")||

---

## Value ISO20022.Semt024001.Frequency8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt024001.GenericIdentification29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt024001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt024001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt024001.InvestmentFund1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt024001.SupplementaryData1>||XmlElement()||
|+|Pric|global::System.Collections.Generic.List<ISO20022.Semt024001.PriceInformation10>||XmlElement()||
|+|TtlVal|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TxnlUnits|Decimal||XmlElement()||
|+|TtlUnitsOutsdng|Decimal||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|FinInstrmId|ISO20022.Semt024001.SecurityIdentification14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""Pric""",Pric),validElement(Pric),validElement(TtlVal),validElement(FinInstrmId))|

---

## Value ISO20022.Semt024001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt024001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt024001.Pagination


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt024001.PortfolioBalance1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldBal|global::System.Collections.Generic.List<ISO20022.Semt024001.BalanceDetails6>||XmlElement()||
|+|SummryBal|global::System.Collections.Generic.List<ISO20022.Semt024001.BalanceDetails5>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""DtldBal""",DtldBal),validList("""DtldBal""",DtldBal),validElement(DtldBal),validRequired("""SummryBal""",SummryBal),validList("""SummryBal""",SummryBal),validElement(SummryBal),validChoice(DtldBal,SummryBal))|

---

## Value ISO20022.Semt024001.PriceAndDirection1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Val|ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val))|

---

## Value ISO20022.Semt024001.PriceInformation10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtOfChng|ISO20022.Semt024001.PriceValueAndRate4||XmlElement()||
|+|PrvsPric|ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Tp|ISO20022.Semt024001.TypeOfPrice27Choice||XmlElement()||
|+|CurPric|ISO20022.Semt024001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtOfChng),validElement(PrvsPric),validElement(Tp),validElement(CurPric))|

---

## Value ISO20022.Semt024001.PriceValueAndRate4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Val|ISO20022.Semt024001.PriceAndDirection1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val))|

---

## Value ISO20022.Semt024001.Report4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtyInd|String||XmlElement()||
|+|AudtdInd|String||XmlElement()||
|+|RptSrc|ISO20022.Semt024001.StatementSource1Choice||XmlElement()||
|+|RptPrd|ISO20022.Semt024001.DatePeriodDetails||XmlElement()||
|+|RptBsis|ISO20022.Semt024001.StatementBasis6Choice||XmlElement()||
|+|UpdTp|ISO20022.Semt024001.UpdateType4Choice||XmlElement()||
|+|Frqcy|ISO20022.Semt024001.Frequency8Choice||XmlElement()||
|+|PrvsRptDtTm|ISO20022.Semt024001.DateAndDateTimeChoice||XmlElement()||
|+|CreDtTm|ISO20022.Semt024001.DateAndDateTimeChoice||XmlElement()||
|+|RptDtTm|ISO20022.Semt024001.DateAndDateTimeChoice||XmlElement()||
|+|RptId|String||XmlElement()||
|+|QryRef|String||XmlElement()||
|+|RptNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RptSrc),validElement(RptPrd),validElement(RptBsis),validElement(UpdTp),validElement(Frqcy),validElement(PrvsRptDtTm),validElement(CreDtTm),validElement(RptDtTm),validPattern("""RptNb""",RptNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt024001.SecuritiesAccount21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXRate|Decimal||XmlElement()||
|+|RptgCcy|String||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|SubAcct|ISO20022.Semt024001.AccountIdentification5||XmlElement()||
|+|Acct|ISO20022.Semt024001.AccountIdentification5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RptgCcy""",RptgCcy,"""[A-Z]{3,3}"""),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3}"""),validElement(SubAcct),validElement(Acct))|

---

## Value ISO20022.Semt024001.SecurityIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt024001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12}"""))|

---

## Enum ISO20022.Semt024001.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Enum ISO20022.Semt024001.StatementBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAD|Int32||XmlEnum("""TRAD""")||
||SETT|Int32||XmlEnum("""SETT""")||
||CONT|Int32||XmlEnum("""CONT""")||

---

## Value ISO20022.Semt024001.StatementBasis6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt024001.StatementSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt024001.StatementSource1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CUST|Int32||XmlEnum("""CUST""")||
||ACCT|Int32||XmlEnum("""ACCT""")||

---

## Enum ISO20022.Semt024001.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt024001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt024001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt024001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt024001.TotalPortfolioValuation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InvstmtFndDtls|global::System.Collections.Generic.List<ISO20022.Semt024001.InvestmentFund1>||XmlElement()||
|+|AcrdIncm|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|RealsdGnOrLoss|ISO20022.Semt024001.AmountAndDirection31||XmlElement()||
|+|UrlsdGnOrLoss|ISO20022.Semt024001.AmountAndDirection31||XmlElement()||
|+|ExpnssPd|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|IncmRcvd|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TtlDsbrsmnts|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TtlRcts|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TtlBookValChng|ISO20022.Semt024001.AmountAndRate2||XmlElement()||
|+|PrvsTtlBookVal|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TtlBookVal|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TtlPrtflValChng|ISO20022.Semt024001.AmountAndRate2||XmlElement()||
|+|PrvsTtlPrtflVal|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
|+|TtlPrtflVal|ISO20022.Semt024001.AmountAndDirection30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""InvstmtFndDtls""",InvstmtFndDtls),validElement(InvstmtFndDtls),validElement(AcrdIncm),validElement(RealsdGnOrLoss),validElement(UrlsdGnOrLoss),validElement(ExpnssPd),validElement(IncmRcvd),validElement(TtlDsbrsmnts),validElement(TtlRcts),validElement(TtlBookValChng),validElement(PrvsTtlBookVal),validElement(TtlBookVal),validElement(TtlPrtflValChng),validElement(PrvsTtlPrtflVal),validElement(TtlPrtflVal))|

---

## Entity ISO20022.Semt024001.TotalPortfolioValuationReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|ISO20022.Semt024001.SupplementaryData1||XmlElement()||
|#|Bal|ISO20022.Semt024001.PortfolioBalance1||XmlElement()||
|#|TtlPrtflValtn|ISO20022.Semt024001.TotalPortfolioValuation1||XmlElement()||
|#|AcctDtls|ISO20022.Semt024001.SecuritiesAccount21||XmlElement()||
|#|RptGnlDtls|ISO20022.Semt024001.Report4||XmlElement()||
|#|Pgntn|ISO20022.Semt024001.Pagination||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SplmtryData),validElement(Bal),validElement(TtlPrtflValtn),validElement(AcctDtls),validElement(RptGnlDtls),validElement(Pgntn))|

---

## Value ISO20022.Semt024001.TypeOfPrice27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt024001.GenericIdentification29||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt024001.TypeOfPrice30Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUBN|Int32||XmlEnum("""SUBN""")||
||REDN|Int32||XmlEnum("""REDN""")||
||ENAV|Int32||XmlEnum("""ENAV""")||
||GUAR|Int32||XmlEnum("""GUAR""")||
||NAUP|Int32||XmlEnum("""NAUP""")||
||ACTU|Int32||XmlEnum("""ACTU""")||
||DDVR|Int32||XmlEnum("""DDVR""")||
||SWIC|Int32||XmlEnum("""SWIC""")||
||RINV|Int32||XmlEnum("""RINV""")||
||MIDD|Int32||XmlEnum("""MIDD""")||
||SWNG|Int32||XmlEnum("""SWNG""")||
||INTE|Int32||XmlEnum("""INTE""")||
||CANC|Int32||XmlEnum("""CANC""")||
||CREA|Int32||XmlEnum("""CREA""")||
||NAVL|Int32||XmlEnum("""NAVL""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||BIDE|Int32||XmlEnum("""BIDE""")||

---

## Enum ISO20022.Semt024001.Unrealised1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LOSS|Int32||XmlEnum("""LOSS""")||
||GAIN|Int32||XmlEnum("""GAIN""")||

---

## Value ISO20022.Semt024001.UpdateType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt024001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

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

