# fxtr.031.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Fxtr031001.AccountIdentification26 {
        + Prtry  : ISO20022.Fxtr031001.SimpleIdentificationInformation4
    }
    ISO20022.Fxtr031001.AccountIdentification26 *-- ISO20022.Fxtr031001.SimpleIdentificationInformation4
    class ISO20022.Fxtr031001.AccountIdentification30 {
        + Id  : ISO20022.Fxtr031001.AccountIdentification26
        + AcctTp  : String
    }
    ISO20022.Fxtr031001.AccountIdentification30 *-- ISO20022.Fxtr031001.AccountIdentification26
    class ISO20022.Fxtr031001.AccountInformationType1Code {
        SSCA = 
        SOCA = 
        SCIN = 
        SCIC = 
        SCAN = 
        MSAN = 
        MSBS = 
        NOCC = 
        OMSA = 
        SCAA = 
        SCAC = 
        NODC = 
        MCAD = 
        MSBN = 
        MSAA = 
        MCIN = 
        MCIC = 
        MCAN = 
        MCAA = 
        IBNC = 
        IBBD = 
        IBBC = 
        FCBN = 
        FCAN = 
        FCAA = 
        DEAC = 
        CUAC = 
        CBDC = 
        CBCC = 
        CBND = 
        CBNC = 
        CBBD = 
        CBBC = 
        CMSA = 
        BIDC = 
        BICC = 
        BIND = 
        BINC = 
        BIBD = 
        BIBC = 
        IBDC = 
        IBCC = 
        IBND = 
    }
    class ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr031001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr031001.AdditionalReferences2 {
        + RefIssr  : String
        + MsgNm  : String
        + Ref  : String
    }
    class ISO20022.Fxtr031001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Fxtr031001.AgreedRate3 {
        + QtdCcy  : String
        + UnitCcy  : String
        + XchgRate  : Decimal
    }
    class ISO20022.Fxtr031001.AlternateIdentification1 {
        + IdSrc  : ISO20022.Fxtr031001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Fxtr031001.AlternateIdentification1 *-- ISO20022.Fxtr031001.IdentificationSource1Choice
    class ISO20022.Fxtr031001.AmountAndCurrency2 {
        + Amt  : Decimal
        + Ccy  : String
    }
    class ISO20022.Fxtr031001.AmountsAndValueDate4 {
        + FnlSttlmDt  : DateTime
        + OptnSttlmCcy  : String
        + PutAmt  : ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount
        + CallAmt  : ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Fxtr031001.AmountsAndValueDate4 *-- ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Fxtr031001.AmountsAndValueDate4 *-- ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Fxtr031001.ClearingMethod1Code {
        NENE = 
        NEMA = 
        GRNE = 
    }
    class ISO20022.Fxtr031001.DataType1Code {
        TRDA = 
        EXDA = 
    }
    class ISO20022.Fxtr031001.DerivativeExerciseStatus1Code {
        VALI = 
        EXPI = 
        EXEC = 
    }
    class ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr031001.SupplementaryData1~
        # LastRptReqd  : String
        # TtlNbTrds  : Decimal
        # QryRjctRsn  : String
        # ReqRjctd  : String
        # ReqRspndr  : String
        # Ref  : ISO20022.Fxtr031001.AdditionalReferences2
        # TradDtl  : ISO20022.Fxtr031001.Trade7
        # CtrPtySdId  : ISO20022.Fxtr031001.TradePartyIdentification9
        # TradgSdId  : ISO20022.Fxtr031001.TradePartyIdentification9
        # RptId  : ISO20022.Fxtr031001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr031001.Header23
    }
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.SupplementaryData1
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.AdditionalReferences2
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.Trade7
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.TradePartyIdentification9
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.TradePartyIdentification9
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.MessageIdentification1
    ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02 *-- ISO20022.Fxtr031001.Header23
    class ISO20022.Fxtr031001.FundIdentification6 {
        + CtdnId  : ISO20022.Fxtr031001.PartyIdentification251Choice
        + AcctIdWthCtdn  : String
        + FndId  : String
    }
    ISO20022.Fxtr031001.FundIdentification6 *-- ISO20022.Fxtr031001.PartyIdentification251Choice
    class ISO20022.Fxtr031001.GenericIdentification32 {
        + ShrtNm  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Fxtr031001.Header23 {
        + CreDtTm  : DateTime
        + MsgSeqNb  : Decimal
        + RcptPty  : ISO20022.Fxtr031001.GenericIdentification32
        + InitgPty  : ISO20022.Fxtr031001.GenericIdentification32
        + XchgId  : String
        + FrmtVrsn  : String
    }
    ISO20022.Fxtr031001.Header23 *-- ISO20022.Fxtr031001.GenericIdentification32
    ISO20022.Fxtr031001.Header23 *-- ISO20022.Fxtr031001.GenericIdentification32
    class ISO20022.Fxtr031001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Fxtr031001.IdentificationType1Code {
        CFET = 
        BICO = 
        BASC = 
    }
    class ISO20022.Fxtr031001.IdentificationType2Code {
        USDE = 
        RICC = 
        CFET = 
        CDCO = 
    }
    class ISO20022.Fxtr031001.InstrumentLeg7 {
        + LegSctyId  : ISO20022.Fxtr031001.SecurityIdentification18
        + LegSymb  : String
        + LegCcy  : String
        + LegValDt  : DateTime
        + LegValtnRate  : ISO20022.Fxtr031001.AgreedRate3
        + LegRskAmt  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + LegClctdCtrPtyCcyLastQty  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + LegFwdPts  : Decimal
        + LegOrdrQty  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + LegSttlmCcy  : String
        + LegLastPric  : ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount
        + LegSttlmDt  : DateTime
        + LegSttlmTp  : String
        + LegSd  : String
    }
    ISO20022.Fxtr031001.InstrumentLeg7 *-- ISO20022.Fxtr031001.SecurityIdentification18
    ISO20022.Fxtr031001.InstrumentLeg7 *-- ISO20022.Fxtr031001.AgreedRate3
    ISO20022.Fxtr031001.InstrumentLeg7 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.InstrumentLeg7 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.InstrumentLeg7 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.InstrumentLeg7 *-- ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Fxtr031001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Fxtr031001.NameAndAddress8 {
        + AltrntvIdr  : global::System.Collections.Generic.List~String~
        + Adr  : ISO20022.Fxtr031001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Fxtr031001.NameAndAddress8 *-- ISO20022.Fxtr031001.PostalAddress1
    class ISO20022.Fxtr031001.Option16 {
        + AddtlOptnInf  : String
        + SttlmAmtTp  : String
        + Prm  : ISO20022.Fxtr031001.PremiumAmount3
        + OptnAmts  : ISO20022.Fxtr031001.AmountsAndValueDate4
        + SttlmTp  : String
        + XpryLctn  : String
        + XpryDtAndTm  : DateTime
        + RskAmt  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + VoltlyMrgn  : Decimal
        + StrkPric  : ISO20022.Fxtr031001.AgreedRate3
        + ValtnRate  : ISO20022.Fxtr031001.AgreedRate3
        + OptnPyoutTp  : String
        + DerivOptnId  : String
        + OptnTp  : String
        + ExrcStyle  : String
        + ExrcSts  : String
        + Data  : String
    }
    ISO20022.Fxtr031001.Option16 *-- ISO20022.Fxtr031001.PremiumAmount3
    ISO20022.Fxtr031001.Option16 *-- ISO20022.Fxtr031001.AmountsAndValueDate4
    ISO20022.Fxtr031001.Option16 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.Option16 *-- ISO20022.Fxtr031001.AgreedRate3
    ISO20022.Fxtr031001.Option16 *-- ISO20022.Fxtr031001.AgreedRate3
    class ISO20022.Fxtr031001.OptionParty1Code {
        BYER = 
        SLLR = 
    }
    class ISO20022.Fxtr031001.OptionParty3Code {
        TAKE = 
        MAKE = 
    }
    class ISO20022.Fxtr031001.OptionPayoutType1Code {
        VANI = 
        CAPP = 
        BINA = 
    }
    class ISO20022.Fxtr031001.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Fxtr031001.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Fxtr031001.OrderStatus8Code {
        CANP = 
        RECE = 
        STNP = 
        EXPI = 
        REJT = 
        STOP = 
        REPL = 
        NEWW = 
        CANC = 
    }
    class ISO20022.Fxtr031001.PartyIdentification251Choice {
        + AnyBIC  : ISO20022.Fxtr031001.PartyIdentification265
        + NmAndAdr  : ISO20022.Fxtr031001.NameAndAddress8
    }
    ISO20022.Fxtr031001.PartyIdentification251Choice *-- ISO20022.Fxtr031001.PartyIdentification265
    ISO20022.Fxtr031001.PartyIdentification251Choice *-- ISO20022.Fxtr031001.NameAndAddress8
    class ISO20022.Fxtr031001.PartyIdentification265 {
        + AltrntvIdr  : global::System.Collections.Generic.List~String~
        + AnyBIC  : String
    }
    class ISO20022.Fxtr031001.PartyIdentification78 {
        + TradPtyId  : String
        + PtySrc  : String
    }
    class ISO20022.Fxtr031001.PartyIdentification90 {
        + Id  : String
        + IdTp  : String
    }
    class ISO20022.Fxtr031001.PartyIdentificationAndAccount119 {
        + AcctId  : global::System.Collections.Generic.List~ISO20022.Fxtr031001.AccountIdentification30~
        + PtyId  : global::System.Collections.Generic.List~ISO20022.Fxtr031001.PartyIdentification90~
    }
    ISO20022.Fxtr031001.PartyIdentificationAndAccount119 *-- ISO20022.Fxtr031001.AccountIdentification30
    ISO20022.Fxtr031001.PartyIdentificationAndAccount119 *-- ISO20022.Fxtr031001.PartyIdentification90
    class ISO20022.Fxtr031001.PartyIdentificationType1Code {
        FLNF = 
        FLCN = 
        FIID = 
        FICO = 
        EXVE = 
        ELCO = 
        DEPA = 
        DECN = 
        CMIN = 
        CONU = 
        CMOT = 
        COIN = 
        CMID = 
        CLIN = 
        BRID = 
        AUIT = 
        USNA = 
        USIT = 
        TANA = 
        TRCO = 
        TACN = 
        SLNF = 
        SLCN = 
        RMID = 
        POAD = 
        PONU = 
        PASS = 
        OSCO = 
        NOMM = 
        METY = 
        MEOC = 
        MAMA = 
        IGBT = 
        IICS = 
        INGN = 
        FXSN = 
        FXID = 
    }
    class ISO20022.Fxtr031001.PartyType3Code {
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Fxtr031001.PartyType4Code {
        TAXH = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
    }
    class ISO20022.Fxtr031001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Fxtr031001.PremiumAmount3 {
        + RcvrPtyRef  : String
        + PyerPtyRef  : String
        + PrmSttlmDt  : DateTime
        + DcmlPlcs  : Decimal
        + Amt  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + PrmCcy  : String
        + PrmQt  : ISO20022.Fxtr031001.PremiumQuote1Choice
    }
    ISO20022.Fxtr031001.PremiumAmount3 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.PremiumAmount3 *-- ISO20022.Fxtr031001.PremiumQuote1Choice
    class ISO20022.Fxtr031001.PremiumQuote1Choice {
        + PtsOfPutAmt  : Decimal
        + PtsOfCallAmt  : Decimal
        + PctgOfPutAmt  : Decimal
        + PctgOfCallAmt  : Decimal
    }
    class ISO20022.Fxtr031001.SecurityIdentification18 {
        + SctyId  : String
        + SctyIdSrc  : String
    }
    class ISO20022.Fxtr031001.SecurityIdentification38Choice {
        + Cmon  : String
        + CTA  : String
        + Blmbrg  : String
        + TckrSymb  : String
        + RIC  : String
        + AltrnId  : ISO20022.Fxtr031001.AlternateIdentification1
        + ISIN  : String
    }
    ISO20022.Fxtr031001.SecurityIdentification38Choice *-- ISO20022.Fxtr031001.AlternateIdentification1
    class ISO20022.Fxtr031001.SettlementDate8Code {
        WHID = 
        WISS = 
        WDIS = 
        WHIF = 
        TTWO = 
        TTRE = 
        TONE = 
        TFOR = 
        TFIV = 
        TBAT = 
        SELL = 
        SAVE = 
        REGU = 
        PRVD = 
        FUTU = 
        MONT = 
        CLEA = 
        CASH = 
        ENDC = 
        ASAP = 
    }
    class ISO20022.Fxtr031001.SettlementType1Code {
        NETO = 
        PRIN = 
    }
    class ISO20022.Fxtr031001.Side1Code {
        UNDI = 
        OPPO = 
        DEFI = 
        CSHE = 
        CRSH = 
        CROS = 
        SSEX = 
        SESH = 
        SEPL = 
        BUMI = 
        TWOS = 
        SELL = 
        BUYI = 
    }
    class ISO20022.Fxtr031001.SimpleIdentificationInformation4 {
        + Id  : String
    }
    class ISO20022.Fxtr031001.SupplementaryData1 {
        + Envlp  : ISO20022.Fxtr031001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Fxtr031001.SupplementaryData1 *-- ISO20022.Fxtr031001.SupplementaryDataEnvelope1
    class ISO20022.Fxtr031001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Fxtr031001.Trade10 {
        + AssoctdTradRef  : global::System.Collections.Generic.List~String~
        + DltaInd  : String
        + OptnInd  : String
        + FxgDt  : DateTime
        + FxgCcy  : String
        + SctyId  : ISO20022.Fxtr031001.SecurityIdentification18
        + RskAmt  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + ValDt  : DateTime
        + ClctdCtrPtyCcyLastQty  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + FwdPts  : Decimal
        + ValtnRate  : ISO20022.Fxtr031001.AgreedRate3
        + SttlmDt  : DateTime
        + SttlmTp  : String
        + LastQty  : ISO20022.Fxtr031001.ActiveCurrencyAndAmount
        + ExctnPric  : ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Fxtr031001.Trade10 *-- ISO20022.Fxtr031001.SecurityIdentification18
    ISO20022.Fxtr031001.Trade10 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.Trade10 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.Trade10 *-- ISO20022.Fxtr031001.AgreedRate3
    ISO20022.Fxtr031001.Trade10 *-- ISO20022.Fxtr031001.ActiveCurrencyAndAmount
    ISO20022.Fxtr031001.Trade10 *-- ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Fxtr031001.Trade7 {
        + DtConfd  : DateTime
        + TrgtCcyOrAmt  : ISO20022.Fxtr031001.AmountAndCurrency2
        + BaseCcyOrAmt  : ISO20022.Fxtr031001.AmountAndCurrency2
        + CmbntnDealTcktId  : String
        + DealTcktId  : String
        + ContraCcy  : String
        + PdctId  : ISO20022.Fxtr031001.SecurityIdentification38Choice
        + Optn  : ISO20022.Fxtr031001.Option16
        + SwpLeg  : global::System.Collections.Generic.List~ISO20022.Fxtr031001.InstrumentLeg7~
        + FXDtls  : ISO20022.Fxtr031001.Trade10
        + TxTm  : DateTime
        + PlcOfConf  : String
        + Symb  : String
        + ExctnTp  : String
        + ClrMtd  : String
        + TradgMd  : String
        + TradgMtd  : String
        + SttlmCcy  : String
        + TradgCcy  : String
        + FXTradPdct  : String
        + DtAndTm  : DateTime
        + TradId  : String
    }
    ISO20022.Fxtr031001.Trade7 *-- ISO20022.Fxtr031001.AmountAndCurrency2
    ISO20022.Fxtr031001.Trade7 *-- ISO20022.Fxtr031001.AmountAndCurrency2
    ISO20022.Fxtr031001.Trade7 *-- ISO20022.Fxtr031001.SecurityIdentification38Choice
    ISO20022.Fxtr031001.Trade7 *-- ISO20022.Fxtr031001.Option16
    ISO20022.Fxtr031001.Trade7 *-- ISO20022.Fxtr031001.InstrumentLeg7
    ISO20022.Fxtr031001.Trade7 *-- ISO20022.Fxtr031001.Trade10
    class ISO20022.Fxtr031001.TradePartyIdentification9 {
        + SubmitgPty  : ISO20022.Fxtr031001.PartyIdentificationAndAccount119
        + TradPtyId  : ISO20022.Fxtr031001.PartyIdentification78
        + InitrInd  : String
        + BuyrOrSellrInd  : String
        + FndInf  : ISO20022.Fxtr031001.FundIdentification6
    }
    ISO20022.Fxtr031001.TradePartyIdentification9 *-- ISO20022.Fxtr031001.PartyIdentificationAndAccount119
    ISO20022.Fxtr031001.TradePartyIdentification9 *-- ISO20022.Fxtr031001.PartyIdentification78
    ISO20022.Fxtr031001.TradePartyIdentification9 *-- ISO20022.Fxtr031001.FundIdentification6
    class ISO20022.Fxtr031001.TradingMethodType1Code {
        ANCL = 
        TEAU = 
        QUAU = 
        ONCT = 
        NETR = 
        LIOR = 
        CUMA = 
        CERB = 
        BITR = 
    }
    class ISO20022.Fxtr031001.TradingModeType1Code {
        ANON = 
        BILA = 
        MARC = 
        AUCT = 
        NETR = 
        ORDR = 
        QUDR = 
    }
    class ISO20022.Fxtr031001.UnderlyingProductIdentifier1Code {
        SWAP = 
        SPOT = 
        NDFO = 
        FORW = 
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

## Value ISO20022.Fxtr031001.AccountIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Fxtr031001.SimpleIdentificationInformation4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry))|

---

## Value ISO20022.Fxtr031001.AccountIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|ISO20022.Fxtr031001.AccountIdentification26||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Enum ISO20022.Fxtr031001.AccountInformationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSCA|Int32||XmlEnum("""SSCA""")||
||SOCA|Int32||XmlEnum("""SOCA""")||
||SCIN|Int32||XmlEnum("""SCIN""")||
||SCIC|Int32||XmlEnum("""SCIC""")||
||SCAN|Int32||XmlEnum("""SCAN""")||
||MSAN|Int32||XmlEnum("""MSAN""")||
||MSBS|Int32||XmlEnum("""MSBS""")||
||NOCC|Int32||XmlEnum("""NOCC""")||
||OMSA|Int32||XmlEnum("""OMSA""")||
||SCAA|Int32||XmlEnum("""SCAA""")||
||SCAC|Int32||XmlEnum("""SCAC""")||
||NODC|Int32||XmlEnum("""NODC""")||
||MCAD|Int32||XmlEnum("""MCAD""")||
||MSBN|Int32||XmlEnum("""MSBN""")||
||MSAA|Int32||XmlEnum("""MSAA""")||
||MCIN|Int32||XmlEnum("""MCIN""")||
||MCIC|Int32||XmlEnum("""MCIC""")||
||MCAN|Int32||XmlEnum("""MCAN""")||
||MCAA|Int32||XmlEnum("""MCAA""")||
||IBNC|Int32||XmlEnum("""IBNC""")||
||IBBD|Int32||XmlEnum("""IBBD""")||
||IBBC|Int32||XmlEnum("""IBBC""")||
||FCBN|Int32||XmlEnum("""FCBN""")||
||FCAN|Int32||XmlEnum("""FCAN""")||
||FCAA|Int32||XmlEnum("""FCAA""")||
||DEAC|Int32||XmlEnum("""DEAC""")||
||CUAC|Int32||XmlEnum("""CUAC""")||
||CBDC|Int32||XmlEnum("""CBDC""")||
||CBCC|Int32||XmlEnum("""CBCC""")||
||CBND|Int32||XmlEnum("""CBND""")||
||CBNC|Int32||XmlEnum("""CBNC""")||
||CBBD|Int32||XmlEnum("""CBBD""")||
||CBBC|Int32||XmlEnum("""CBBC""")||
||CMSA|Int32||XmlEnum("""CMSA""")||
||BIDC|Int32||XmlEnum("""BIDC""")||
||BICC|Int32||XmlEnum("""BICC""")||
||BIND|Int32||XmlEnum("""BIND""")||
||BINC|Int32||XmlEnum("""BINC""")||
||BIBD|Int32||XmlEnum("""BIBD""")||
||BIBC|Int32||XmlEnum("""BIBC""")||
||IBDC|Int32||XmlEnum("""IBDC""")||
||IBCC|Int32||XmlEnum("""IBCC""")||
||IBND|Int32||XmlEnum("""IBND""")||

---

## Value ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr031001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr031001.AdditionalReferences2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RefIssr|String||XmlElement()||
|+|MsgNm|String||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Fxtr031001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Fxtr031001.AgreedRate3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr031001.AlternateIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Fxtr031001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Value ISO20022.Fxtr031001.AmountAndCurrency2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Fxtr031001.AmountsAndValueDate4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FnlSttlmDt|DateTime||XmlElement()||
|+|OptnSttlmCcy|String||XmlElement()||
|+|PutAmt|ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CallAmt|ISO20022.Fxtr031001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OptnSttlmCcy""",OptnSttlmCcy,"""[A-Z]{3,3}"""),validElement(PutAmt),validElement(CallAmt))|

---

## Enum ISO20022.Fxtr031001.ClearingMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NENE|Int32||XmlEnum("""NENE""")||
||NEMA|Int32||XmlEnum("""NEMA""")||
||GRNE|Int32||XmlEnum("""GRNE""")||

---

## Enum ISO20022.Fxtr031001.DataType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRDA|Int32||XmlEnum("""TRDA""")||
||EXDA|Int32||XmlEnum("""EXDA""")||

---

## Enum ISO20022.Fxtr031001.DerivativeExerciseStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VALI|Int32||XmlEnum("""VALI""")||
||EXPI|Int32||XmlEnum("""EXPI""")||
||EXEC|Int32||XmlEnum("""EXEC""")||

---

## Type ISO20022.Fxtr031001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXTradCaptrRpt|ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXTradCaptrRpt))|

---

## Entity ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr031001.SupplementaryData1>||XmlElement()||
|#|LastRptReqd|String||XmlElement()||
|#|TtlNbTrds|Decimal||XmlElement()||
|#|QryRjctRsn|String||XmlElement()||
|#|ReqRjctd|String||XmlElement()||
|#|ReqRspndr|String||XmlElement()||
|#|Ref|ISO20022.Fxtr031001.AdditionalReferences2||XmlElement()||
|#|TradDtl|ISO20022.Fxtr031001.Trade7||XmlElement()||
|#|CtrPtySdId|ISO20022.Fxtr031001.TradePartyIdentification9||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr031001.TradePartyIdentification9||XmlElement()||
|#|RptId|ISO20022.Fxtr031001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr031001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Ref),validElement(TradDtl),validElement(CtrPtySdId),validElement(TradgSdId),validElement(RptId),validElement(Hdr))|

---

## Value ISO20022.Fxtr031001.FundIdentification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtdnId|ISO20022.Fxtr031001.PartyIdentification251Choice||XmlElement()||
|+|AcctIdWthCtdn|String||XmlElement()||
|+|FndId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtdnId))|

---

## Value ISO20022.Fxtr031001.GenericIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.Header23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|MsgSeqNb|Decimal||XmlElement()||
|+|RcptPty|ISO20022.Fxtr031001.GenericIdentification32||XmlElement()||
|+|InitgPty|ISO20022.Fxtr031001.GenericIdentification32||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|FrmtVrsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RcptPty),validElement(InitgPty),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Fxtr031001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2)"""),validChoice(Prtry,Dmst))|

---

## Enum ISO20022.Fxtr031001.IdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CFET|Int32||XmlEnum("""CFET""")||
||BICO|Int32||XmlEnum("""BICO""")||
||BASC|Int32||XmlEnum("""BASC""")||

---

## Enum ISO20022.Fxtr031001.IdentificationType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USDE|Int32||XmlEnum("""USDE""")||
||RICC|Int32||XmlEnum("""RICC""")||
||CFET|Int32||XmlEnum("""CFET""")||
||CDCO|Int32||XmlEnum("""CDCO""")||

---

## Value ISO20022.Fxtr031001.InstrumentLeg7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LegSctyId|ISO20022.Fxtr031001.SecurityIdentification18||XmlElement()||
|+|LegSymb|String||XmlElement()||
|+|LegCcy|String||XmlElement()||
|+|LegValDt|DateTime||XmlElement()||
|+|LegValtnRate|ISO20022.Fxtr031001.AgreedRate3||XmlElement()||
|+|LegRskAmt|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|LegClctdCtrPtyCcyLastQty|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|LegFwdPts|Decimal||XmlElement()||
|+|LegOrdrQty|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|LegSttlmCcy|String||XmlElement()||
|+|LegLastPric|ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|LegSttlmDt|DateTime||XmlElement()||
|+|LegSttlmTp|String||XmlElement()||
|+|LegSd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LegSctyId),validPattern("""LegCcy""",LegCcy,"""[A-Z]{3,3)"""),validElement(LegValtnRate),validElement(LegRskAmt),validElement(LegClctdCtrPtyCcyLastQty),validElement(LegOrdrQty),validPattern("""LegSttlmCcy""",LegSttlmCcy,"""[A-Z]{3,3)"""),validElement(LegLastPric))|

---

## Value ISO20022.Fxtr031001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.NameAndAddress8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrntvIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Adr|ISO20022.Fxtr031001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AltrntvIdr""",AltrntvIdr,10),validElement(Adr))|

---

## Value ISO20022.Fxtr031001.Option16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlOptnInf|String||XmlElement()||
|+|SttlmAmtTp|String||XmlElement()||
|+|Prm|ISO20022.Fxtr031001.PremiumAmount3||XmlElement()||
|+|OptnAmts|ISO20022.Fxtr031001.AmountsAndValueDate4||XmlElement()||
|+|SttlmTp|String||XmlElement()||
|+|XpryLctn|String||XmlElement()||
|+|XpryDtAndTm|DateTime||XmlElement()||
|+|RskAmt|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|VoltlyMrgn|Decimal||XmlElement()||
|+|StrkPric|ISO20022.Fxtr031001.AgreedRate3||XmlElement()||
|+|ValtnRate|ISO20022.Fxtr031001.AgreedRate3||XmlElement()||
|+|OptnPyoutTp|String||XmlElement()||
|+|DerivOptnId|String||XmlElement()||
|+|OptnTp|String||XmlElement()||
|+|ExrcStyle|String||XmlElement()||
|+|ExrcSts|String||XmlElement()||
|+|Data|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prm),validElement(OptnAmts),validPattern("""XpryLctn""",XpryLctn,"""[a-zA-Z0-9]{1,4)"""),validElement(RskAmt),validElement(StrkPric),validElement(ValtnRate))|

---

## Enum ISO20022.Fxtr031001.OptionParty1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BYER|Int32||XmlEnum("""BYER""")||
||SLLR|Int32||XmlEnum("""SLLR""")||

---

## Enum ISO20022.Fxtr031001.OptionParty3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||MAKE|Int32||XmlEnum("""MAKE""")||

---

## Enum ISO20022.Fxtr031001.OptionPayoutType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VANI|Int32||XmlEnum("""VANI""")||
||CAPP|Int32||XmlEnum("""CAPP""")||
||BINA|Int32||XmlEnum("""BINA""")||

---

## Enum ISO20022.Fxtr031001.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Enum ISO20022.Fxtr031001.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Enum ISO20022.Fxtr031001.OrderStatus8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CANP|Int32||XmlEnum("""CANP""")||
||RECE|Int32||XmlEnum("""RECE""")||
||STNP|Int32||XmlEnum("""STNP""")||
||EXPI|Int32||XmlEnum("""EXPI""")||
||REJT|Int32||XmlEnum("""REJT""")||
||STOP|Int32||XmlEnum("""STOP""")||
||REPL|Int32||XmlEnum("""REPL""")||
||NEWW|Int32||XmlEnum("""NEWW""")||
||CANC|Int32||XmlEnum("""CANC""")||

---

## Value ISO20022.Fxtr031001.PartyIdentification251Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AnyBIC|ISO20022.Fxtr031001.PartyIdentification265||XmlElement()||
|+|NmAndAdr|ISO20022.Fxtr031001.NameAndAddress8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AnyBIC),validElement(NmAndAdr),validChoice(AnyBIC,NmAndAdr))|

---

## Value ISO20022.Fxtr031001.PartyIdentification265


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrntvIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AltrntvIdr""",AltrntvIdr,10),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Fxtr031001.PartyIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradPtyId|String||XmlElement()||
|+|PtySrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.PartyIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|IdTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.PartyIdentificationAndAccount119


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|global::System.Collections.Generic.List<ISO20022.Fxtr031001.AccountIdentification30>||XmlElement()||
|+|PtyId|global::System.Collections.Generic.List<ISO20022.Fxtr031001.PartyIdentification90>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctId""",AcctId),validList("""AcctId""",AcctId),validElement(AcctId),validRequired("""PtyId""",PtyId),validList("""PtyId""",PtyId),validElement(PtyId))|

---

## Enum ISO20022.Fxtr031001.PartyIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLNF|Int32||XmlEnum("""FLNF""")||
||FLCN|Int32||XmlEnum("""FLCN""")||
||FIID|Int32||XmlEnum("""FIID""")||
||FICO|Int32||XmlEnum("""FICO""")||
||EXVE|Int32||XmlEnum("""EXVE""")||
||ELCO|Int32||XmlEnum("""ELCO""")||
||DEPA|Int32||XmlEnum("""DEPA""")||
||DECN|Int32||XmlEnum("""DECN""")||
||CMIN|Int32||XmlEnum("""CMIN""")||
||CONU|Int32||XmlEnum("""CONU""")||
||CMOT|Int32||XmlEnum("""CMOT""")||
||COIN|Int32||XmlEnum("""COIN""")||
||CMID|Int32||XmlEnum("""CMID""")||
||CLIN|Int32||XmlEnum("""CLIN""")||
||BRID|Int32||XmlEnum("""BRID""")||
||AUIT|Int32||XmlEnum("""AUIT""")||
||USNA|Int32||XmlEnum("""USNA""")||
||USIT|Int32||XmlEnum("""USIT""")||
||TANA|Int32||XmlEnum("""TANA""")||
||TRCO|Int32||XmlEnum("""TRCO""")||
||TACN|Int32||XmlEnum("""TACN""")||
||SLNF|Int32||XmlEnum("""SLNF""")||
||SLCN|Int32||XmlEnum("""SLCN""")||
||RMID|Int32||XmlEnum("""RMID""")||
||POAD|Int32||XmlEnum("""POAD""")||
||PONU|Int32||XmlEnum("""PONU""")||
||PASS|Int32||XmlEnum("""PASS""")||
||OSCO|Int32||XmlEnum("""OSCO""")||
||NOMM|Int32||XmlEnum("""NOMM""")||
||METY|Int32||XmlEnum("""METY""")||
||MEOC|Int32||XmlEnum("""MEOC""")||
||MAMA|Int32||XmlEnum("""MAMA""")||
||IGBT|Int32||XmlEnum("""IGBT""")||
||IICS|Int32||XmlEnum("""IICS""")||
||INGN|Int32||XmlEnum("""INGN""")||
||FXSN|Int32||XmlEnum("""FXSN""")||
||FXID|Int32||XmlEnum("""FXID""")||

---

## Enum ISO20022.Fxtr031001.PartyType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OPOI|Int32||XmlEnum("""OPOI""")||

---

## Enum ISO20022.Fxtr031001.PartyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAXH|Int32||XmlEnum("""TAXH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Fxtr031001.PostalAddress1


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

## Value ISO20022.Fxtr031001.PremiumAmount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcvrPtyRef|String||XmlElement()||
|+|PyerPtyRef|String||XmlElement()||
|+|PrmSttlmDt|DateTime||XmlElement()||
|+|DcmlPlcs|Decimal||XmlElement()||
|+|Amt|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|PrmCcy|String||XmlElement()||
|+|PrmQt|ISO20022.Fxtr031001.PremiumQuote1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validPattern("""PrmCcy""",PrmCcy,"""[A-Z]{3,3)"""),validElement(PrmQt))|

---

## Value ISO20022.Fxtr031001.PremiumQuote1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtsOfPutAmt|Decimal||XmlElement()||
|+|PtsOfCallAmt|Decimal||XmlElement()||
|+|PctgOfPutAmt|Decimal||XmlElement()||
|+|PctgOfCallAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(PtsOfPutAmt,PtsOfCallAmt,PctgOfPutAmt,PctgOfCallAmt))|

---

## Value ISO20022.Fxtr031001.SecurityIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyId|String||XmlElement()||
|+|SctyIdSrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.SecurityIdentification38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmon|String||XmlElement()||
|+|CTA|String||XmlElement()||
|+|Blmbrg|String||XmlElement()||
|+|TckrSymb|String||XmlElement()||
|+|RIC|String||XmlElement()||
|+|AltrnId|ISO20022.Fxtr031001.AlternateIdentification1||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Blmbrg""",Blmbrg,"""(BBG)[BCDFGHJKLMNPQRSTVWXYZ\d]{8)\d"""),validElement(AltrnId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""),validChoice(Cmon,CTA,Blmbrg,TckrSymb,RIC,AltrnId,ISIN))|

---

## Enum ISO20022.Fxtr031001.SettlementDate8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WHID|Int32||XmlEnum("""WHID""")||
||WISS|Int32||XmlEnum("""WISS""")||
||WDIS|Int32||XmlEnum("""WDIS""")||
||WHIF|Int32||XmlEnum("""WHIF""")||
||TTWO|Int32||XmlEnum("""TTWO""")||
||TTRE|Int32||XmlEnum("""TTRE""")||
||TONE|Int32||XmlEnum("""TONE""")||
||TFOR|Int32||XmlEnum("""TFOR""")||
||TFIV|Int32||XmlEnum("""TFIV""")||
||TBAT|Int32||XmlEnum("""TBAT""")||
||SELL|Int32||XmlEnum("""SELL""")||
||SAVE|Int32||XmlEnum("""SAVE""")||
||REGU|Int32||XmlEnum("""REGU""")||
||PRVD|Int32||XmlEnum("""PRVD""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||MONT|Int32||XmlEnum("""MONT""")||
||CLEA|Int32||XmlEnum("""CLEA""")||
||CASH|Int32||XmlEnum("""CASH""")||
||ENDC|Int32||XmlEnum("""ENDC""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Enum ISO20022.Fxtr031001.SettlementType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETO|Int32||XmlEnum("""NETO""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Enum ISO20022.Fxtr031001.Side1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNDI|Int32||XmlEnum("""UNDI""")||
||OPPO|Int32||XmlEnum("""OPPO""")||
||DEFI|Int32||XmlEnum("""DEFI""")||
||CSHE|Int32||XmlEnum("""CSHE""")||
||CRSH|Int32||XmlEnum("""CRSH""")||
||CROS|Int32||XmlEnum("""CROS""")||
||SSEX|Int32||XmlEnum("""SSEX""")||
||SESH|Int32||XmlEnum("""SESH""")||
||SEPL|Int32||XmlEnum("""SEPL""")||
||BUMI|Int32||XmlEnum("""BUMI""")||
||TWOS|Int32||XmlEnum("""TWOS""")||
||SELL|Int32||XmlEnum("""SELL""")||
||BUYI|Int32||XmlEnum("""BUYI""")||

---

## Value ISO20022.Fxtr031001.SimpleIdentificationInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Fxtr031001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Fxtr031001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Fxtr031001.Trade10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AssoctdTradRef|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DltaInd|String||XmlElement()||
|+|OptnInd|String||XmlElement()||
|+|FxgDt|DateTime||XmlElement()||
|+|FxgCcy|String||XmlElement()||
|+|SctyId|ISO20022.Fxtr031001.SecurityIdentification18||XmlElement()||
|+|RskAmt|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|ValDt|DateTime||XmlElement()||
|+|ClctdCtrPtyCcyLastQty|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|FwdPts|Decimal||XmlElement()||
|+|ValtnRate|ISO20022.Fxtr031001.AgreedRate3||XmlElement()||
|+|SttlmDt|DateTime||XmlElement()||
|+|SttlmTp|String||XmlElement()||
|+|LastQty|ISO20022.Fxtr031001.ActiveCurrencyAndAmount||XmlElement()||
|+|ExctnPric|ISO20022.Fxtr031001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FxgCcy""",FxgCcy,"""[A-Z]{3,3)"""),validElement(SctyId),validElement(RskAmt),validElement(ClctdCtrPtyCcyLastQty),validElement(ValtnRate),validElement(LastQty),validElement(ExctnPric))|

---

## Value ISO20022.Fxtr031001.Trade7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtConfd|DateTime||XmlElement()||
|+|TrgtCcyOrAmt|ISO20022.Fxtr031001.AmountAndCurrency2||XmlElement()||
|+|BaseCcyOrAmt|ISO20022.Fxtr031001.AmountAndCurrency2||XmlElement()||
|+|CmbntnDealTcktId|String||XmlElement()||
|+|DealTcktId|String||XmlElement()||
|+|ContraCcy|String||XmlElement()||
|+|PdctId|ISO20022.Fxtr031001.SecurityIdentification38Choice||XmlElement()||
|+|Optn|ISO20022.Fxtr031001.Option16||XmlElement()||
|+|SwpLeg|global::System.Collections.Generic.List<ISO20022.Fxtr031001.InstrumentLeg7>||XmlElement()||
|+|FXDtls|ISO20022.Fxtr031001.Trade10||XmlElement()||
|+|TxTm|DateTime||XmlElement()||
|+|PlcOfConf|String||XmlElement()||
|+|Symb|String||XmlElement()||
|+|ExctnTp|String||XmlElement()||
|+|ClrMtd|String||XmlElement()||
|+|TradgMd|String||XmlElement()||
|+|TradgMtd|String||XmlElement()||
|+|SttlmCcy|String||XmlElement()||
|+|TradgCcy|String||XmlElement()||
|+|FXTradPdct|String||XmlElement()||
|+|DtAndTm|DateTime||XmlElement()||
|+|TradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrgtCcyOrAmt),validElement(BaseCcyOrAmt),validPattern("""ContraCcy""",ContraCcy,"""[A-Z]{3,3)"""),validElement(PdctId),validElement(Optn),validList("""SwpLeg""",SwpLeg),validElement(SwpLeg),validElement(FXDtls),validPattern("""SttlmCcy""",SttlmCcy,"""[A-Z]{3,3)"""),validPattern("""TradgCcy""",TradgCcy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Fxtr031001.TradePartyIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubmitgPty|ISO20022.Fxtr031001.PartyIdentificationAndAccount119||XmlElement()||
|+|TradPtyId|ISO20022.Fxtr031001.PartyIdentification78||XmlElement()||
|+|InitrInd|String||XmlElement()||
|+|BuyrOrSellrInd|String||XmlElement()||
|+|FndInf|ISO20022.Fxtr031001.FundIdentification6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubmitgPty),validElement(TradPtyId),validElement(FndInf))|

---

## Enum ISO20022.Fxtr031001.TradingMethodType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANCL|Int32||XmlEnum("""ANCL""")||
||TEAU|Int32||XmlEnum("""TEAU""")||
||QUAU|Int32||XmlEnum("""QUAU""")||
||ONCT|Int32||XmlEnum("""ONCT""")||
||NETR|Int32||XmlEnum("""NETR""")||
||LIOR|Int32||XmlEnum("""LIOR""")||
||CUMA|Int32||XmlEnum("""CUMA""")||
||CERB|Int32||XmlEnum("""CERB""")||
||BITR|Int32||XmlEnum("""BITR""")||

---

## Enum ISO20022.Fxtr031001.TradingModeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANON|Int32||XmlEnum("""ANON""")||
||BILA|Int32||XmlEnum("""BILA""")||
||MARC|Int32||XmlEnum("""MARC""")||
||AUCT|Int32||XmlEnum("""AUCT""")||
||NETR|Int32||XmlEnum("""NETR""")||
||ORDR|Int32||XmlEnum("""ORDR""")||
||QUDR|Int32||XmlEnum("""QUDR""")||

---

## Enum ISO20022.Fxtr031001.UnderlyingProductIdentifier1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SWAP|Int32||XmlEnum("""SWAP""")||
||SPOT|Int32||XmlEnum("""SPOT""")||
||NDFO|Int32||XmlEnum("""NDFO""")||
||FORW|Int32||XmlEnum("""FORW""")||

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

