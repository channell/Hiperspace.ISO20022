# fxtr.030.001.06
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Fxtr030001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr030001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Fxtr030001.AllocationIndicator1Code {
        UNAL = 
        PREA = 
        POST = 
    }
    class ISO20022.Fxtr030001.AmountOrRate4Choice {
        + Rate  : Decimal
        + Amt  : ISO20022.Fxtr030001.ActiveCurrencyAndAmount
    }
    ISO20022.Fxtr030001.AmountOrRate4Choice *-- ISO20022.Fxtr030001.ActiveCurrencyAndAmount
    class ISO20022.Fxtr030001.ClearingBrokerIdentification1 {
        + ClrBrkrId  : String
        + SdInd  : String
    }
    class ISO20022.Fxtr030001.ClearingSystemIdentification2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Fxtr030001.CollateralisationIndicator1Code {
        UNCO = 
        PART = 
        ONEW = 
        FULL = 
    }
    class ISO20022.Fxtr030001.CorporateSectorIdentifier1Code {
        U = 
        R = 
        O = 
        F = 
        I = 
        C = 
        A = 
        L = 
    }
    class ISO20022.Fxtr030001.CounterpartySideTransactionReporting3 {
        + CtrPtySdUnqTxIdr  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.UniqueTransactionIdentifier3~
        + RptgPty  : ISO20022.Fxtr030001.PartyIdentification242Choice
        + RptgJursdctn  : String
    }
    ISO20022.Fxtr030001.CounterpartySideTransactionReporting3 *-- ISO20022.Fxtr030001.UniqueTransactionIdentifier3
    ISO20022.Fxtr030001.CounterpartySideTransactionReporting3 *-- ISO20022.Fxtr030001.PartyIdentification242Choice
    class ISO20022.Fxtr030001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Fxtr030001.FXAmountType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Fxtr030001.FXAmountType1Code {
        RSCH = 
        PRWI = 
        REFD = 
        PRDF = 
        ACCA = 
        SHIP = 
        SETT = 
        SAMG = 
        RESU = 
        REMU = 
        REGF = 
        OTMG = 
        PRMA = 
        OCMT = 
        LEVY = 
        ISDI = 
        HDGE = 
        DSCA = 
        LADT = 
        CBCH = 
        CHAR = 
        BAKL = 
        ACRU = 
        DEAL = 
        TOTL = 
        SUBS = 
        SPCN = 
        CREB = 
        ANTO = 
        MACO = 
        MARG = 
        ENTF = 
        ERFE = 
        AKTI = 
        COAX = 
        EQUL = 
        EUTR = 
        EXEC = 
        LIDT = 
        LOTE = 
        LYDT = 
        LOCO = 
        LOCL = 
        COUN = 
        OTHR = 
        STAM = 
        STEX = 
        TRAX = 
        TRAN = 
        VATA = 
        WITH = 
        ZWIS = 
    }
    class ISO20022.Fxtr030001.FXCommissionOrFee1 {
        + Sgn  : String
        + AmtOrRate  : ISO20022.Fxtr030001.AmountOrRate4Choice
        + Tp  : ISO20022.Fxtr030001.FXAmountType1Choice
    }
    ISO20022.Fxtr030001.FXCommissionOrFee1 *-- ISO20022.Fxtr030001.AmountOrRate4Choice
    ISO20022.Fxtr030001.FXCommissionOrFee1 *-- ISO20022.Fxtr030001.FXAmountType1Choice
    class ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.SupplementaryData1~
        # MsgPgntn  : ISO20022.Fxtr030001.Pagination1
        # TradDataRpt  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.TradeDataReport2~
        # StsDtls  : ISO20022.Fxtr030001.TradeData45
    }
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.SupplementaryData1
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.Pagination1
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.TradeDataReport2
    ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06 *-- ISO20022.Fxtr030001.TradeData45
    class ISO20022.Fxtr030001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Fxtr030001.NameAndAddress8 {
        + AltrntvIdr  : global::System.Collections.Generic.List~String~
        + Adr  : ISO20022.Fxtr030001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Fxtr030001.NameAndAddress8 *-- ISO20022.Fxtr030001.PostalAddress1
    class ISO20022.Fxtr030001.OtherIdentification1 {
        + Tp  : ISO20022.Fxtr030001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Fxtr030001.OtherIdentification1 *-- ISO20022.Fxtr030001.IdentificationSource3Choice
    class ISO20022.Fxtr030001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Fxtr030001.PartyIdentification242Choice {
        + PtyId  : ISO20022.Fxtr030001.PartyIdentification266
        + AnyBIC  : ISO20022.Fxtr030001.PartyIdentification265
        + NmAndAdr  : ISO20022.Fxtr030001.NameAndAddress8
    }
    ISO20022.Fxtr030001.PartyIdentification242Choice *-- ISO20022.Fxtr030001.PartyIdentification266
    ISO20022.Fxtr030001.PartyIdentification242Choice *-- ISO20022.Fxtr030001.PartyIdentification265
    ISO20022.Fxtr030001.PartyIdentification242Choice *-- ISO20022.Fxtr030001.NameAndAddress8
    class ISO20022.Fxtr030001.PartyIdentification265 {
        + AltrntvIdr  : global::System.Collections.Generic.List~String~
        + AnyBIC  : String
    }
    class ISO20022.Fxtr030001.PartyIdentification266 {
        + LglNttyIdr  : String
        + ClrSysId  : ISO20022.Fxtr030001.ClearingSystemIdentification2Choice
        + Adr  : String
        + AcctNb  : String
        + AnyBIC  : ISO20022.Fxtr030001.PartyIdentification265
        + PtyNm  : String
    }
    ISO20022.Fxtr030001.PartyIdentification266 *-- ISO20022.Fxtr030001.ClearingSystemIdentification2Choice
    ISO20022.Fxtr030001.PartyIdentification266 *-- ISO20022.Fxtr030001.PartyIdentification265
    class ISO20022.Fxtr030001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Fxtr030001.ProductIdentifier3Choice {
        + UnqPdctIdr  : String
        + UndrlygPdctIdr  : String
    }
    class ISO20022.Fxtr030001.RegulatoryReporting8 {
        + AddtlRptgInf  : String
        + ComssnsAndFees  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.FXCommissionOrFee1~
        + ClrTmstmp  : DateTime
        + ConfDtAndTmstmp  : DateTime
        + FinInstrmId  : ISO20022.Fxtr030001.SecurityIdentification19
        + ComrclOrTrsrFincgInd  : String
        + NtrgrpTradInd  : String
        + TradWthNonEEACtrPtyInd  : String
        + CorpSctrInd  : String
        + PrtflCmprssnInd  : String
        + CollPrtflCd  : String
        + CollPrtflInd  : String
        + FinNtrOfTheCtrPtyInd  : String
        + LkSwpId  : String
        + NonStdFlg  : String
        + ExctnTmstmp  : ISO20022.Fxtr030001.DateAndDateTime2Choice
        + ExctnVn  : String
        + CollstnInd  : String
        + AllcnInd  : String
        + PdctIdr  : ISO20022.Fxtr030001.ProductIdentifier3Choice
        + ClrdPdctId  : String
        + ClrThrshldInd  : String
        + ClrBrkrId  : ISO20022.Fxtr030001.ClearingBrokerIdentification1
        + ClrXcptnPty  : ISO20022.Fxtr030001.PartyIdentification242Choice
        + ClrBrkr  : ISO20022.Fxtr030001.PartyIdentification242Choice
        + CntrlCtrPtyClrHs  : ISO20022.Fxtr030001.PartyIdentification242Choice
        + CtrPtySdTxRptg  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.CounterpartySideTransactionReporting3~
        + TradgSdTxRptg  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.TradingSideTransactionReporting3~
    }
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.FXCommissionOrFee1
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.SecurityIdentification19
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.DateAndDateTime2Choice
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.ProductIdentifier3Choice
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.ClearingBrokerIdentification1
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.PartyIdentification242Choice
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.PartyIdentification242Choice
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.PartyIdentification242Choice
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.CounterpartySideTransactionReporting3
    ISO20022.Fxtr030001.RegulatoryReporting8 *-- ISO20022.Fxtr030001.TradingSideTransactionReporting3
    class ISO20022.Fxtr030001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Fxtr030001.SecurityIdentification19 *-- ISO20022.Fxtr030001.OtherIdentification1
    class ISO20022.Fxtr030001.SideIndicator1Code {
        CLNT = 
        CCPL = 
    }
    class ISO20022.Fxtr030001.Status27Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Fxtr030001.Status28Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Fxtr030001.StatusAndSubStatus2 {
        + SubStsCd  : String
        + StsCd  : ISO20022.Fxtr030001.Status27Choice
    }
    ISO20022.Fxtr030001.StatusAndSubStatus2 *-- ISO20022.Fxtr030001.Status27Choice
    class ISO20022.Fxtr030001.StatusSubType2Code {
        SMDY = 
    }
    class ISO20022.Fxtr030001.SupplementaryData1 {
        + Envlp  : ISO20022.Fxtr030001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Fxtr030001.SupplementaryData1 *-- ISO20022.Fxtr030001.SupplementaryDataEnvelope1
    class ISO20022.Fxtr030001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Fxtr030001.TradeData44 {
        + RgltryRptg  : ISO20022.Fxtr030001.RegulatoryReporting8
        + SttlmSsnIdr  : String
        + PdctTp  : String
        + CurStsDtTm  : DateTime
        + NewSttlmDt  : DateTime
        + CurSttlmDt  : DateTime
        + MtchgSysMtchdSdRef  : String
        + MtchgSysMtchgRef  : String
        + MtchgSysUnqRef  : String
        + OrgtrRef  : String
    }
    ISO20022.Fxtr030001.TradeData44 *-- ISO20022.Fxtr030001.RegulatoryReporting8
    class ISO20022.Fxtr030001.TradeData45 {
        + SttlmSsnIdr  : String
        + PdctTp  : String
        + PrvsStsSubTp  : String
        + PrvsSts  : ISO20022.Fxtr030001.Status28Choice
        + CurStsDtTm  : DateTime
        + CurStsSubTp  : String
        + CurSts  : ISO20022.Fxtr030001.StatusAndSubStatus2
        + StsOrgtr  : String
        + MsgId  : String
    }
    ISO20022.Fxtr030001.TradeData45 *-- ISO20022.Fxtr030001.Status28Choice
    ISO20022.Fxtr030001.TradeData45 *-- ISO20022.Fxtr030001.StatusAndSubStatus2
    class ISO20022.Fxtr030001.TradeDataReport2 {
        + TradData  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.TradeData44~
        + LkdRptId  : String
    }
    ISO20022.Fxtr030001.TradeDataReport2 *-- ISO20022.Fxtr030001.TradeData44
    class ISO20022.Fxtr030001.TradeStatus6Code {
        OMTC = 
        PFIX = 
        NETT = 
        FUMT = 
        SMAT = 
        UMTC = 
        SPLI = 
        STLD = 
        RSCD = 
        RJCT = 
        SMAP = 
        FMTC = 
        INVA = 
    }
    class ISO20022.Fxtr030001.TradeStatus7Code {
        FUMT = 
        PFIX = 
        SMAP = 
        SUSP = 
        SMAT = 
        FMTC = 
        UMTC = 
        INVA = 
    }
    class ISO20022.Fxtr030001.TradingSideTransactionReporting3 {
        + TradgSdUnqTxIdr  : global::System.Collections.Generic.List~ISO20022.Fxtr030001.UniqueTransactionIdentifier3~
        + RptgPty  : ISO20022.Fxtr030001.PartyIdentification242Choice
        + RptgJursdctn  : String
    }
    ISO20022.Fxtr030001.TradingSideTransactionReporting3 *-- ISO20022.Fxtr030001.UniqueTransactionIdentifier3
    ISO20022.Fxtr030001.TradingSideTransactionReporting3 *-- ISO20022.Fxtr030001.PartyIdentification242Choice
    class ISO20022.Fxtr030001.UnderlyingProductIdentifier1Code {
        SWAP = 
        SPOT = 
        NDFO = 
        FORW = 
    }
    class ISO20022.Fxtr030001.UniqueTransactionIdentifier3 {
        + PrrUnqTxIdr  : global::System.Collections.Generic.List~String~
        + UnqTxIdr  : String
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

## Value ISO20022.Fxtr030001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Fxtr030001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Enum ISO20022.Fxtr030001.AllocationIndicator1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNAL|Int32||XmlEnum("""UNAL""")||
||PREA|Int32||XmlEnum("""PREA""")||
||POST|Int32||XmlEnum("""POST""")||

---

## Value ISO20022.Fxtr030001.AmountOrRate4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Amt|ISO20022.Fxtr030001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Rate,Amt))|

---

## Value ISO20022.Fxtr030001.ClearingBrokerIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClrBrkrId|String||XmlElement()||
|+|SdInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr030001.ClearingSystemIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Fxtr030001.CollateralisationIndicator1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNCO|Int32||XmlEnum("""UNCO""")||
||PART|Int32||XmlEnum("""PART""")||
||ONEW|Int32||XmlEnum("""ONEW""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Enum ISO20022.Fxtr030001.CorporateSectorIdentifier1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||U|Int32||XmlEnum("""U""")||
||R|Int32||XmlEnum("""R""")||
||O|Int32||XmlEnum("""O""")||
||F|Int32||XmlEnum("""F""")||
||I|Int32||XmlEnum("""I""")||
||C|Int32||XmlEnum("""C""")||
||A|Int32||XmlEnum("""A""")||
||L|Int32||XmlEnum("""L""")||

---

## Value ISO20022.Fxtr030001.CounterpartySideTransactionReporting3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtrPtySdUnqTxIdr|global::System.Collections.Generic.List<ISO20022.Fxtr030001.UniqueTransactionIdentifier3>||XmlElement()||
|+|RptgPty|ISO20022.Fxtr030001.PartyIdentification242Choice||XmlElement()||
|+|RptgJursdctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CtrPtySdUnqTxIdr""",CtrPtySdUnqTxIdr),validElement(CtrPtySdUnqTxIdr),validElement(RptgPty))|

---

## Value ISO20022.Fxtr030001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Fxtr030001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXTradBlkStsNtfctn|ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXTradBlkStsNtfctn))|

---

## Value ISO20022.Fxtr030001.FXAmountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Fxtr030001.FXAmountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSCH|Int32||XmlEnum("""RSCH""")||
||PRWI|Int32||XmlEnum("""PRWI""")||
||REFD|Int32||XmlEnum("""REFD""")||
||PRDF|Int32||XmlEnum("""PRDF""")||
||ACCA|Int32||XmlEnum("""ACCA""")||
||SHIP|Int32||XmlEnum("""SHIP""")||
||SETT|Int32||XmlEnum("""SETT""")||
||SAMG|Int32||XmlEnum("""SAMG""")||
||RESU|Int32||XmlEnum("""RESU""")||
||REMU|Int32||XmlEnum("""REMU""")||
||REGF|Int32||XmlEnum("""REGF""")||
||OTMG|Int32||XmlEnum("""OTMG""")||
||PRMA|Int32||XmlEnum("""PRMA""")||
||OCMT|Int32||XmlEnum("""OCMT""")||
||LEVY|Int32||XmlEnum("""LEVY""")||
||ISDI|Int32||XmlEnum("""ISDI""")||
||HDGE|Int32||XmlEnum("""HDGE""")||
||DSCA|Int32||XmlEnum("""DSCA""")||
||LADT|Int32||XmlEnum("""LADT""")||
||CBCH|Int32||XmlEnum("""CBCH""")||
||CHAR|Int32||XmlEnum("""CHAR""")||
||BAKL|Int32||XmlEnum("""BAKL""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||DEAL|Int32||XmlEnum("""DEAL""")||
||TOTL|Int32||XmlEnum("""TOTL""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||SPCN|Int32||XmlEnum("""SPCN""")||
||CREB|Int32||XmlEnum("""CREB""")||
||ANTO|Int32||XmlEnum("""ANTO""")||
||MACO|Int32||XmlEnum("""MACO""")||
||MARG|Int32||XmlEnum("""MARG""")||
||ENTF|Int32||XmlEnum("""ENTF""")||
||ERFE|Int32||XmlEnum("""ERFE""")||
||AKTI|Int32||XmlEnum("""AKTI""")||
||COAX|Int32||XmlEnum("""COAX""")||
||EQUL|Int32||XmlEnum("""EQUL""")||
||EUTR|Int32||XmlEnum("""EUTR""")||
||EXEC|Int32||XmlEnum("""EXEC""")||
||LIDT|Int32||XmlEnum("""LIDT""")||
||LOTE|Int32||XmlEnum("""LOTE""")||
||LYDT|Int32||XmlEnum("""LYDT""")||
||LOCO|Int32||XmlEnum("""LOCO""")||
||LOCL|Int32||XmlEnum("""LOCL""")||
||COUN|Int32||XmlEnum("""COUN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||STAM|Int32||XmlEnum("""STAM""")||
||STEX|Int32||XmlEnum("""STEX""")||
||TRAX|Int32||XmlEnum("""TRAX""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||VATA|Int32||XmlEnum("""VATA""")||
||WITH|Int32||XmlEnum("""WITH""")||
||ZWIS|Int32||XmlEnum("""ZWIS""")||

---

## Value ISO20022.Fxtr030001.FXCommissionOrFee1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|AmtOrRate|ISO20022.Fxtr030001.AmountOrRate4Choice||XmlElement()||
|+|Tp|ISO20022.Fxtr030001.FXAmountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtOrRate),validElement(Tp))|

---

## Entity ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr030001.SupplementaryData1>||XmlElement()||
|#|MsgPgntn|ISO20022.Fxtr030001.Pagination1||XmlElement()||
|#|TradDataRpt|global::System.Collections.Generic.List<ISO20022.Fxtr030001.TradeDataReport2>||XmlElement()||
|#|StsDtls|ISO20022.Fxtr030001.TradeData45||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(MsgPgntn),validRequired("""TradDataRpt""",TradDataRpt),validList("""TradDataRpt""",TradDataRpt),validElement(TradDataRpt),validElement(StsDtls))|

---

## Value ISO20022.Fxtr030001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Fxtr030001.NameAndAddress8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrntvIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Adr|ISO20022.Fxtr030001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AltrntvIdr""",AltrntvIdr,10),validElement(Adr))|

---

## Value ISO20022.Fxtr030001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Fxtr030001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Fxtr030001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Fxtr030001.PartyIdentification242Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyId|ISO20022.Fxtr030001.PartyIdentification266||XmlElement()||
|+|AnyBIC|ISO20022.Fxtr030001.PartyIdentification265||XmlElement()||
|+|NmAndAdr|ISO20022.Fxtr030001.NameAndAddress8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyId),validElement(AnyBIC),validElement(NmAndAdr),validChoice(PtyId,AnyBIC,NmAndAdr))|

---

## Value ISO20022.Fxtr030001.PartyIdentification265


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrntvIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AltrntvIdr""",AltrntvIdr,10),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Fxtr030001.PartyIdentification266


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LglNttyIdr|String||XmlElement()||
|+|ClrSysId|ISO20022.Fxtr030001.ClearingSystemIdentification2Choice||XmlElement()||
|+|Adr|String||XmlElement()||
|+|AcctNb|String||XmlElement()||
|+|AnyBIC|ISO20022.Fxtr030001.PartyIdentification265||XmlElement()||
|+|PtyNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LglNttyIdr""",LglNttyIdr,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(ClrSysId),validElement(AnyBIC))|

---

## Value ISO20022.Fxtr030001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Fxtr030001.ProductIdentifier3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnqPdctIdr|String||XmlElement()||
|+|UndrlygPdctIdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(UnqPdctIdr,UndrlygPdctIdr))|

---

## Value ISO20022.Fxtr030001.RegulatoryReporting8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRptgInf|String||XmlElement()||
|+|ComssnsAndFees|global::System.Collections.Generic.List<ISO20022.Fxtr030001.FXCommissionOrFee1>||XmlElement()||
|+|ClrTmstmp|DateTime||XmlElement()||
|+|ConfDtAndTmstmp|DateTime||XmlElement()||
|+|FinInstrmId|ISO20022.Fxtr030001.SecurityIdentification19||XmlElement()||
|+|ComrclOrTrsrFincgInd|String||XmlElement()||
|+|NtrgrpTradInd|String||XmlElement()||
|+|TradWthNonEEACtrPtyInd|String||XmlElement()||
|+|CorpSctrInd|String||XmlElement()||
|+|PrtflCmprssnInd|String||XmlElement()||
|+|CollPrtflCd|String||XmlElement()||
|+|CollPrtflInd|String||XmlElement()||
|+|FinNtrOfTheCtrPtyInd|String||XmlElement()||
|+|LkSwpId|String||XmlElement()||
|+|NonStdFlg|String||XmlElement()||
|+|ExctnTmstmp|ISO20022.Fxtr030001.DateAndDateTime2Choice||XmlElement()||
|+|ExctnVn|String||XmlElement()||
|+|CollstnInd|String||XmlElement()||
|+|AllcnInd|String||XmlElement()||
|+|PdctIdr|ISO20022.Fxtr030001.ProductIdentifier3Choice||XmlElement()||
|+|ClrdPdctId|String||XmlElement()||
|+|ClrThrshldInd|String||XmlElement()||
|+|ClrBrkrId|ISO20022.Fxtr030001.ClearingBrokerIdentification1||XmlElement()||
|+|ClrXcptnPty|ISO20022.Fxtr030001.PartyIdentification242Choice||XmlElement()||
|+|ClrBrkr|ISO20022.Fxtr030001.PartyIdentification242Choice||XmlElement()||
|+|CntrlCtrPtyClrHs|ISO20022.Fxtr030001.PartyIdentification242Choice||XmlElement()||
|+|CtrPtySdTxRptg|global::System.Collections.Generic.List<ISO20022.Fxtr030001.CounterpartySideTransactionReporting3>||XmlElement()||
|+|TradgSdTxRptg|global::System.Collections.Generic.List<ISO20022.Fxtr030001.TradingSideTransactionReporting3>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""ComssnsAndFees""",ComssnsAndFees),validElement(ComssnsAndFees),validElement(FinInstrmId),validElement(ExctnTmstmp),validElement(PdctIdr),validElement(ClrBrkrId),validElement(ClrXcptnPty),validElement(ClrBrkr),validElement(CntrlCtrPtyClrHs),validList("""CtrPtySdTxRptg""",CtrPtySdTxRptg),validElement(CtrPtySdTxRptg),validList("""TradgSdTxRptg""",TradgSdTxRptg),validElement(TradgSdTxRptg))|

---

## Value ISO20022.Fxtr030001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Fxtr030001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Fxtr030001.SideIndicator1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLNT|Int32||XmlEnum("""CLNT""")||
||CCPL|Int32||XmlEnum("""CCPL""")||

---

## Value ISO20022.Fxtr030001.Status27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Fxtr030001.Status28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Fxtr030001.StatusAndSubStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubStsCd|String||XmlElement()||
|+|StsCd|ISO20022.Fxtr030001.Status27Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SubStsCd""",SubStsCd,"""[a-zA-Z0-9]{4)"""),validElement(StsCd))|

---

## Enum ISO20022.Fxtr030001.StatusSubType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SMDY|Int32||XmlEnum("""SMDY""")||

---

## Value ISO20022.Fxtr030001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Fxtr030001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Fxtr030001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr030001.TradeData44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RgltryRptg|ISO20022.Fxtr030001.RegulatoryReporting8||XmlElement()||
|+|SttlmSsnIdr|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
|+|CurStsDtTm|DateTime||XmlElement()||
|+|NewSttlmDt|DateTime||XmlElement()||
|+|CurSttlmDt|DateTime||XmlElement()||
|+|MtchgSysMtchdSdRef|String||XmlElement()||
|+|MtchgSysMtchgRef|String||XmlElement()||
|+|MtchgSysUnqRef|String||XmlElement()||
|+|OrgtrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RgltryRptg),validPattern("""SttlmSsnIdr""",SttlmSsnIdr,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Fxtr030001.TradeData45


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmSsnIdr|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
|+|PrvsStsSubTp|String||XmlElement()||
|+|PrvsSts|ISO20022.Fxtr030001.Status28Choice||XmlElement()||
|+|CurStsDtTm|DateTime||XmlElement()||
|+|CurStsSubTp|String||XmlElement()||
|+|CurSts|ISO20022.Fxtr030001.StatusAndSubStatus2||XmlElement()||
|+|StsOrgtr|String||XmlElement()||
|+|MsgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SttlmSsnIdr""",SttlmSsnIdr,"""[a-zA-Z0-9]{4)"""),validElement(PrvsSts),validElement(CurSts))|

---

## Value ISO20022.Fxtr030001.TradeDataReport2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradData|global::System.Collections.Generic.List<ISO20022.Fxtr030001.TradeData44>||XmlElement()||
|+|LkdRptId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""TradData""",TradData),validList("""TradData""",TradData),validElement(TradData))|

---

## Enum ISO20022.Fxtr030001.TradeStatus6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OMTC|Int32||XmlEnum("""OMTC""")||
||PFIX|Int32||XmlEnum("""PFIX""")||
||NETT|Int32||XmlEnum("""NETT""")||
||FUMT|Int32||XmlEnum("""FUMT""")||
||SMAT|Int32||XmlEnum("""SMAT""")||
||UMTC|Int32||XmlEnum("""UMTC""")||
||SPLI|Int32||XmlEnum("""SPLI""")||
||STLD|Int32||XmlEnum("""STLD""")||
||RSCD|Int32||XmlEnum("""RSCD""")||
||RJCT|Int32||XmlEnum("""RJCT""")||
||SMAP|Int32||XmlEnum("""SMAP""")||
||FMTC|Int32||XmlEnum("""FMTC""")||
||INVA|Int32||XmlEnum("""INVA""")||

---

## Enum ISO20022.Fxtr030001.TradeStatus7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FUMT|Int32||XmlEnum("""FUMT""")||
||PFIX|Int32||XmlEnum("""PFIX""")||
||SMAP|Int32||XmlEnum("""SMAP""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||SMAT|Int32||XmlEnum("""SMAT""")||
||FMTC|Int32||XmlEnum("""FMTC""")||
||UMTC|Int32||XmlEnum("""UMTC""")||
||INVA|Int32||XmlEnum("""INVA""")||

---

## Value ISO20022.Fxtr030001.TradingSideTransactionReporting3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradgSdUnqTxIdr|global::System.Collections.Generic.List<ISO20022.Fxtr030001.UniqueTransactionIdentifier3>||XmlElement()||
|+|RptgPty|ISO20022.Fxtr030001.PartyIdentification242Choice||XmlElement()||
|+|RptgJursdctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TradgSdUnqTxIdr""",TradgSdUnqTxIdr),validElement(TradgSdUnqTxIdr),validElement(RptgPty))|

---

## Enum ISO20022.Fxtr030001.UnderlyingProductIdentifier1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SWAP|Int32||XmlEnum("""SWAP""")||
||SPOT|Int32||XmlEnum("""SPOT""")||
||NDFO|Int32||XmlEnum("""NDFO""")||
||FORW|Int32||XmlEnum("""FORW""")||

---

## Value ISO20022.Fxtr030001.UniqueTransactionIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrrUnqTxIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|UnqTxIdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrrUnqTxIdr""",PrrUnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""),validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""))|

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

