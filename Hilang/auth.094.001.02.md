# auth.094.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth094001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Auth094001.AnyMIC1Code {
        ANYM = 
    }
    class ISO20022.Auth094001.CollateralType6Code {
        STCF = 
        SECU = 
        PHYS = 
        OTHR = 
        LCRE = 
        INSU = 
        COMM = 
        CASH = 
        BOND = 
        GBBK = 
    }
    class ISO20022.Auth094001.CorporateSectorCriteria5 {
        + NotRptd  : String
        + NFISctr  : global::System.Collections.Generic.List~String~
        + FISctr  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Auth094001.DateOrBlankQuery2Choice {
        + NotRptd  : String
        + Rg  : ISO20022.Auth094001.DatePeriod1
    }
    ISO20022.Auth094001.DateOrBlankQuery2Choice *-- ISO20022.Auth094001.DatePeriod1
    class ISO20022.Auth094001.DatePeriod1 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Auth094001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Auth094001.ExposureType10Code {
        REPO = 
        SLEB = 
        MGLD = 
        SBSC = 
    }
    class ISO20022.Auth094001.FinancialPartySectorType2Code {
        UCIT = 
        REIN = 
        INVF = 
        ORPI = 
        INUN = 
        CDTI = 
        CCPS = 
        CSDS = 
        AIFD = 
    }
    class ISO20022.Auth094001.Frequency14Code {
        ADHO = 
        MNTH = 
        WEEK = 
        DAIL = 
    }
    class ISO20022.Auth094001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Auth094001.NameAndAddress5 {
        + Adr  : ISO20022.Auth094001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Auth094001.NameAndAddress5 *-- ISO20022.Auth094001.PostalAddress1
    class ISO20022.Auth094001.NotReported1Code {
        NORP = 
    }
    class ISO20022.Auth094001.Operation3Code {
        ORRR = 
        ANDD = 
    }
    class ISO20022.Auth094001.PartyIdentification121Choice {
        + PrtryId  : ISO20022.Auth094001.GenericIdentification1
        + NmAndAdr  : ISO20022.Auth094001.NameAndAddress5
        + LglNttyIdr  : String
        + AnyBIC  : String
    }
    ISO20022.Auth094001.PartyIdentification121Choice *-- ISO20022.Auth094001.GenericIdentification1
    ISO20022.Auth094001.PartyIdentification121Choice *-- ISO20022.Auth094001.NameAndAddress5
    class ISO20022.Auth094001.PartyNatureType1Code {
        CCPS = 
        FIIN = 
        NFIN = 
        OTHR = 
    }
    class ISO20022.Auth094001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth094001.SupplementaryData1~
        # TradQryData  : ISO20022.Auth094001.TradeReportQuery13Choice
        # RqstngAuthrty  : ISO20022.Auth094001.PartyIdentification121Choice
    }
    ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02 *-- ISO20022.Auth094001.SupplementaryData1
    ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02 *-- ISO20022.Auth094001.TradeReportQuery13Choice
    ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02 *-- ISO20022.Auth094001.PartyIdentification121Choice
    class ISO20022.Auth094001.SecuritiesTradeVenueCriteria1Choice {
        + AnyMIC  : String
        + MIC  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Auth094001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth094001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth094001.SupplementaryData1 *-- ISO20022.Auth094001.SupplementaryDataEnvelope1
    class ISO20022.Auth094001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth094001.TradeAdditionalQueryCriteria7 {
        + CorpSctr  : global::System.Collections.Generic.List~ISO20022.Auth094001.CorporateSectorCriteria5~
        + NtrOfCtrPty  : global::System.Collections.Generic.List~String~
        + ExctnVn  : ISO20022.Auth094001.SecuritiesTradeVenueCriteria1Choice
        + ActnTp  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Auth094001.TradeAdditionalQueryCriteria7 *-- ISO20022.Auth094001.CorporateSectorCriteria5
    ISO20022.Auth094001.TradeAdditionalQueryCriteria7 *-- ISO20022.Auth094001.SecuritiesTradeVenueCriteria1Choice
    class ISO20022.Auth094001.TradeDateTimeQueryCriteria2 {
        + TermntnDt  : ISO20022.Auth094001.DateOrBlankQuery2Choice
        + MtrtyDt  : ISO20022.Auth094001.DateOrBlankQuery2Choice
        + ExctnDtTm  : ISO20022.Auth094001.DateTimePeriod1
        + RptgDtTm  : ISO20022.Auth094001.DateTimePeriod1
    }
    ISO20022.Auth094001.TradeDateTimeQueryCriteria2 *-- ISO20022.Auth094001.DateOrBlankQuery2Choice
    ISO20022.Auth094001.TradeDateTimeQueryCriteria2 *-- ISO20022.Auth094001.DateOrBlankQuery2Choice
    ISO20022.Auth094001.TradeDateTimeQueryCriteria2 *-- ISO20022.Auth094001.DateTimePeriod1
    ISO20022.Auth094001.TradeDateTimeQueryCriteria2 *-- ISO20022.Auth094001.DateTimePeriod1
    class ISO20022.Auth094001.TradePartyIdentificationQuery8 {
        + NotRptd  : String
        + ClntId  : global::System.Collections.Generic.List~String~
        + AnyBIC  : global::System.Collections.Generic.List~String~
        + LEI  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Auth094001.TradePartyIdentificationQuery9 {
        + NotRptd  : String
        + ClntId  : global::System.Collections.Generic.List~String~
        + AnyBIC  : global::System.Collections.Generic.List~String~
        + CtryCd  : global::System.Collections.Generic.List~String~
        + LEI  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Auth094001.TradePartyQueryCriteria5 {
        + TrptyAgt  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + AgtLndr  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + CCP  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + Brkr  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + SubmitgAgt  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + Bnfcry  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + OthrCtrPtyBrnch  : ISO20022.Auth094001.TradePartyIdentificationQuery9
        + OthrCtrPty  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + RptgCtrPtyBrnch  : ISO20022.Auth094001.TradePartyIdentificationQuery9
        + RptgCtrPty  : ISO20022.Auth094001.TradePartyIdentificationQuery8
        + Oprtr  : String
    }
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery9
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery9
    ISO20022.Auth094001.TradePartyQueryCriteria5 *-- ISO20022.Auth094001.TradePartyIdentificationQuery8
    class ISO20022.Auth094001.TradeQueryCriteria10 {
        + OthrCrit  : ISO20022.Auth094001.TradeAdditionalQueryCriteria7
        + TmCrit  : ISO20022.Auth094001.TradeDateTimeQueryCriteria2
        + TradTpCrit  : ISO20022.Auth094001.TradeTypeQueryCriteria2
        + TradPtyCrit  : ISO20022.Auth094001.TradePartyQueryCriteria5
        + OutsdngTradInd  : String
        + TradLifeCyclHstry  : String
    }
    ISO20022.Auth094001.TradeQueryCriteria10 *-- ISO20022.Auth094001.TradeAdditionalQueryCriteria7
    ISO20022.Auth094001.TradeQueryCriteria10 *-- ISO20022.Auth094001.TradeDateTimeQueryCriteria2
    ISO20022.Auth094001.TradeQueryCriteria10 *-- ISO20022.Auth094001.TradeTypeQueryCriteria2
    ISO20022.Auth094001.TradeQueryCriteria10 *-- ISO20022.Auth094001.TradePartyQueryCriteria5
    class ISO20022.Auth094001.TradeQueryExecutionFrequency3 {
        + DayOfMnth  : global::System.Collections.Generic.List~Decimal~
        + DlvryDay  : global::System.Collections.Generic.List~String~
        + FrqcyTp  : String
    }
    class ISO20022.Auth094001.TradeRecurrentQuery5 {
        + VldUntil  : DateTime
        + Frqcy  : ISO20022.Auth094001.TradeQueryExecutionFrequency3
        + QryTp  : String
    }
    ISO20022.Auth094001.TradeRecurrentQuery5 *-- ISO20022.Auth094001.TradeQueryExecutionFrequency3
    class ISO20022.Auth094001.TradeReportQuery13Choice {
        + RcrntQry  : ISO20022.Auth094001.TradeRecurrentQuery5
        + AdHocQry  : ISO20022.Auth094001.TradeQueryCriteria10
    }
    ISO20022.Auth094001.TradeReportQuery13Choice *-- ISO20022.Auth094001.TradeRecurrentQuery5
    ISO20022.Auth094001.TradeReportQuery13Choice *-- ISO20022.Auth094001.TradeQueryCriteria10
    class ISO20022.Auth094001.TradeTypeQueryCriteria2 {
        + CollCmpntTp  : global::System.Collections.Generic.List~String~
        + SctiesFincgTxTp  : global::System.Collections.Generic.List~String~
        + Oprtr  : String
    }
    class ISO20022.Auth094001.TransactionOperationType6Code {
        EROR = 
        MARU = 
        MODI = 
        NEWT = 
        POSC = 
        VALU = 
        ETRM = 
        CORR = 
        COLU = 
        REUU = 
    }
    class ISO20022.Auth094001.WeekDay3Code {
        WEND = 
        WDAY = 
        WEDD = 
        TUED = 
        THUD = 
        SUND = 
        SATD = 
        MOND = 
        FRID = 
        IBHL = 
        XBHL = 
        ALLD = 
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

## Enum ISO20022.Auth094001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Enum ISO20022.Auth094001.AnyMIC1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANYM|Int32||XmlEnum("""ANYM""")||

---

## Enum ISO20022.Auth094001.CollateralType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STCF|Int32||XmlEnum("""STCF""")||
||SECU|Int32||XmlEnum("""SECU""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LCRE|Int32||XmlEnum("""LCRE""")||
||INSU|Int32||XmlEnum("""INSU""")||
||COMM|Int32||XmlEnum("""COMM""")||
||CASH|Int32||XmlEnum("""CASH""")||
||BOND|Int32||XmlEnum("""BOND""")||
||GBBK|Int32||XmlEnum("""GBBK""")||

---

## Value ISO20022.Auth094001.CorporateSectorCriteria5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotRptd|String||XmlElement()||
|+|NFISctr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|FISctr|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NFISctr""",NFISctr,"""[A-U]{1,1}"""))|

---

## Value ISO20022.Auth094001.DateOrBlankQuery2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotRptd|String||XmlElement()||
|+|Rg|ISO20022.Auth094001.DatePeriod1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rg),validChoice(NotRptd,Rg))|

---

## Value ISO20022.Auth094001.DatePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth094001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Auth094001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesFincgRptgTxQry|ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesFincgRptgTxQry))|

---

## Enum ISO20022.Auth094001.ExposureType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REPO|Int32||XmlEnum("""REPO""")||
||SLEB|Int32||XmlEnum("""SLEB""")||
||MGLD|Int32||XmlEnum("""MGLD""")||
||SBSC|Int32||XmlEnum("""SBSC""")||

---

## Enum ISO20022.Auth094001.FinancialPartySectorType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UCIT|Int32||XmlEnum("""UCIT""")||
||REIN|Int32||XmlEnum("""REIN""")||
||INVF|Int32||XmlEnum("""INVF""")||
||ORPI|Int32||XmlEnum("""ORPI""")||
||INUN|Int32||XmlEnum("""INUN""")||
||CDTI|Int32||XmlEnum("""CDTI""")||
||CCPS|Int32||XmlEnum("""CCPS""")||
||CSDS|Int32||XmlEnum("""CSDS""")||
||AIFD|Int32||XmlEnum("""AIFD""")||

---

## Enum ISO20022.Auth094001.Frequency14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADHO|Int32||XmlEnum("""ADHO""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||DAIL|Int32||XmlEnum("""DAIL""")||

---

## Value ISO20022.Auth094001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth094001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Auth094001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Auth094001.NotReported1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORP|Int32||XmlEnum("""NORP""")||

---

## Enum ISO20022.Auth094001.Operation3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ORRR|Int32||XmlEnum("""ORRR""")||
||ANDD|Int32||XmlEnum("""ANDD""")||

---

## Value ISO20022.Auth094001.PartyIdentification121Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Auth094001.GenericIdentification1||XmlElement()||
|+|NmAndAdr|ISO20022.Auth094001.NameAndAddress5||XmlElement()||
|+|LglNttyIdr|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validElement(NmAndAdr),validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,NmAndAdr,LglNttyIdr,AnyBIC))|

---

## Enum ISO20022.Auth094001.PartyNatureType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CCPS|Int32||XmlEnum("""CCPS""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||NFIN|Int32||XmlEnum("""NFIN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||

---

## Value ISO20022.Auth094001.PostalAddress1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Entity ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth094001.SupplementaryData1>||XmlElement()||
|#|TradQryData|ISO20022.Auth094001.TradeReportQuery13Choice||XmlElement()||
|#|RqstngAuthrty|ISO20022.Auth094001.PartyIdentification121Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TradQryData),validElement(RqstngAuthrty))|

---

## Value ISO20022.Auth094001.SecuritiesTradeVenueCriteria1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AnyMIC|String||XmlElement()||
|+|MIC|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""MIC""",MIC),validPattern("""MIC""",MIC,"""[A-Z0-9]{4,4)"""),validChoice(AnyMIC,MIC))|

---

## Value ISO20022.Auth094001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth094001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth094001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth094001.TradeAdditionalQueryCriteria7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpSctr|global::System.Collections.Generic.List<ISO20022.Auth094001.CorporateSectorCriteria5>||XmlElement()||
|+|NtrOfCtrPty|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ExctnVn|ISO20022.Auth094001.SecuritiesTradeVenueCriteria1Choice||XmlElement()||
|+|ActnTp|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CorpSctr""",CorpSctr),validElement(CorpSctr),validElement(ExctnVn))|

---

## Value ISO20022.Auth094001.TradeDateTimeQueryCriteria2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TermntnDt|ISO20022.Auth094001.DateOrBlankQuery2Choice||XmlElement()||
|+|MtrtyDt|ISO20022.Auth094001.DateOrBlankQuery2Choice||XmlElement()||
|+|ExctnDtTm|ISO20022.Auth094001.DateTimePeriod1||XmlElement()||
|+|RptgDtTm|ISO20022.Auth094001.DateTimePeriod1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TermntnDt),validElement(MtrtyDt),validElement(ExctnDtTm),validElement(RptgDtTm))|

---

## Value ISO20022.Auth094001.TradePartyIdentificationQuery8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotRptd|String||XmlElement()||
|+|ClntId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AnyBIC|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LEI|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""))|

---

## Value ISO20022.Auth094001.TradePartyIdentificationQuery9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotRptd|String||XmlElement()||
|+|ClntId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AnyBIC|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CtryCd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LEI|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validPattern("""CtryCd""",CtryCd,"""[A-Z]{2,2)"""),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""))|

---

## Value ISO20022.Auth094001.TradePartyQueryCriteria5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|AgtLndr|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|CCP|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|Brkr|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|SubmitgAgt|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|Bnfcry|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|OthrCtrPtyBrnch|ISO20022.Auth094001.TradePartyIdentificationQuery9||XmlElement()||
|+|OthrCtrPty|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|RptgCtrPtyBrnch|ISO20022.Auth094001.TradePartyIdentificationQuery9||XmlElement()||
|+|RptgCtrPty|ISO20022.Auth094001.TradePartyIdentificationQuery8||XmlElement()||
|+|Oprtr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyAgt),validElement(AgtLndr),validElement(CCP),validElement(Brkr),validElement(SubmitgAgt),validElement(Bnfcry),validElement(OthrCtrPtyBrnch),validElement(OthrCtrPty),validElement(RptgCtrPtyBrnch),validElement(RptgCtrPty))|

---

## Value ISO20022.Auth094001.TradeQueryCriteria10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCrit|ISO20022.Auth094001.TradeAdditionalQueryCriteria7||XmlElement()||
|+|TmCrit|ISO20022.Auth094001.TradeDateTimeQueryCriteria2||XmlElement()||
|+|TradTpCrit|ISO20022.Auth094001.TradeTypeQueryCriteria2||XmlElement()||
|+|TradPtyCrit|ISO20022.Auth094001.TradePartyQueryCriteria5||XmlElement()||
|+|OutsdngTradInd|String||XmlElement()||
|+|TradLifeCyclHstry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrCrit),validElement(TmCrit),validElement(TradTpCrit),validElement(TradPtyCrit))|

---

## Value ISO20022.Auth094001.TradeQueryExecutionFrequency3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DayOfMnth|global::System.Collections.Generic.List<Decimal>||XmlElement()||
|+|DlvryDay|global::System.Collections.Generic.List<String>||XmlElement()||
|+|FrqcyTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth094001.TradeRecurrentQuery5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VldUntil|DateTime||XmlElement()||
|+|Frqcy|ISO20022.Auth094001.TradeQueryExecutionFrequency3||XmlElement()||
|+|QryTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Frqcy))|

---

## Value ISO20022.Auth094001.TradeReportQuery13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcrntQry|ISO20022.Auth094001.TradeRecurrentQuery5||XmlElement()||
|+|AdHocQry|ISO20022.Auth094001.TradeQueryCriteria10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcrntQry),validElement(AdHocQry),validChoice(RcrntQry,AdHocQry))|

---

## Value ISO20022.Auth094001.TradeTypeQueryCriteria2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollCmpntTp|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SctiesFincgTxTp|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Oprtr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Auth094001.TransactionOperationType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EROR|Int32||XmlEnum("""EROR""")||
||MARU|Int32||XmlEnum("""MARU""")||
||MODI|Int32||XmlEnum("""MODI""")||
||NEWT|Int32||XmlEnum("""NEWT""")||
||POSC|Int32||XmlEnum("""POSC""")||
||VALU|Int32||XmlEnum("""VALU""")||
||ETRM|Int32||XmlEnum("""ETRM""")||
||CORR|Int32||XmlEnum("""CORR""")||
||COLU|Int32||XmlEnum("""COLU""")||
||REUU|Int32||XmlEnum("""REUU""")||

---

## Enum ISO20022.Auth094001.WeekDay3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEND|Int32||XmlEnum("""WEND""")||
||WDAY|Int32||XmlEnum("""WDAY""")||
||WEDD|Int32||XmlEnum("""WEDD""")||
||TUED|Int32||XmlEnum("""TUED""")||
||THUD|Int32||XmlEnum("""THUD""")||
||SUND|Int32||XmlEnum("""SUND""")||
||SATD|Int32||XmlEnum("""SATD""")||
||MOND|Int32||XmlEnum("""MOND""")||
||FRID|Int32||XmlEnum("""FRID""")||
||IBHL|Int32||XmlEnum("""IBHL""")||
||XBHL|Int32||XmlEnum("""XBHL""")||
||ALLD|Int32||XmlEnum("""ALLD""")||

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

