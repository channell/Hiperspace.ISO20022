# sese.025.002.11
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese025002.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese025002.AdditionalParameters31 {
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + ClntCollInstrId  : String
        + ClntTrptyCollTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + PrvsPrtlConfId  : String
        + PrtlSttlm  : String
        + PreConf  : String
    }
    class ISO20022.Sese025002.AlternatePartyIdentification9 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Sese025002.IdentificationType44Choice
    }
    ISO20022.Sese025002.AlternatePartyIdentification9 *-- ISO20022.Sese025002.IdentificationType44Choice
    class ISO20022.Sese025002.AmountAndDirection44 {
        + FXDtls  : ISO20022.Sese025002.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese025002.AmountAndDirection44 *-- ISO20022.Sese025002.ForeignExchangeTerms23
    ISO20022.Sese025002.AmountAndDirection44 *-- ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese025002.AmountAndDirection44 *-- ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese025002.AmountAndDirection57 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount
    }
    ISO20022.Sese025002.AmountAndDirection57 *-- ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese025002.AmountAndDirection58 {
        + FXDtls  : ISO20022.Sese025002.ForeignExchangeTerms27
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese025002.AmountAndDirection58 *-- ISO20022.Sese025002.ForeignExchangeTerms27
    ISO20022.Sese025002.AmountAndDirection58 *-- ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese025002.AmountAndDirection58 *-- ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese025002.AmountAndDirection96 {
        + ValDt  : ISO20022.Sese025002.DateAndDateTime2Choice
        + FXDtls  : ISO20022.Sese025002.ForeignExchangeTerms27
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount
        + RsrchFeeInd  : String
        + BrkrgAmtInd  : String
        + StmpDtyInd  : String
        + AcrdIntrstInd  : String
    }
    ISO20022.Sese025002.AmountAndDirection96 *-- ISO20022.Sese025002.DateAndDateTime2Choice
    ISO20022.Sese025002.AmountAndDirection96 *-- ISO20022.Sese025002.ForeignExchangeTerms27
    ISO20022.Sese025002.AmountAndDirection96 *-- ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese025002.AmountAndDirection96 *-- ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese025002.AutoBorrowing1Code {
        YBOR = 
        NBOR = 
        LAMI = 
    }
    class ISO20022.Sese025002.AutomaticBorrowing8Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.AutomaticBorrowing8Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.BeneficialOwnership5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese025002.BeneficialOwnership5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Sese025002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese025002.BlockChainAddressWallet7 *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.BlockTrade1Code {
        BLCH = 
        BLPA = 
    }
    class ISO20022.Sese025002.BlockTrade5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.BlockTrade5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.CashAccountIdentification6Choice {
        + Prtry  : String
        + IBAN  : String
    }
    class ISO20022.Sese025002.CashParties38 {
        + Intrmy  : ISO20022.Sese025002.PartyIdentificationAndAccount178
        + CdtrAgt  : ISO20022.Sese025002.PartyIdentificationAndAccount178
        + Cdtr  : ISO20022.Sese025002.PartyIdentificationAndAccount177
        + DbtrAgt  : ISO20022.Sese025002.PartyIdentificationAndAccount178
        + Dbtr  : ISO20022.Sese025002.PartyIdentificationAndAccount177
    }
    ISO20022.Sese025002.CashParties38 *-- ISO20022.Sese025002.PartyIdentificationAndAccount178
    ISO20022.Sese025002.CashParties38 *-- ISO20022.Sese025002.PartyIdentificationAndAccount178
    ISO20022.Sese025002.CashParties38 *-- ISO20022.Sese025002.PartyIdentificationAndAccount177
    ISO20022.Sese025002.CashParties38 *-- ISO20022.Sese025002.PartyIdentificationAndAccount178
    ISO20022.Sese025002.CashParties38 *-- ISO20022.Sese025002.PartyIdentificationAndAccount177
    class ISO20022.Sese025002.CashSettlementSystem2Code {
        NETS = 
        GROS = 
    }
    class ISO20022.Sese025002.CashSettlementSystem5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.CashSettlementSystem5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.CentralCounterPartyEligibility5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese025002.CentralCounterPartyEligibility5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.ClassificationType33Choice {
        + AltrnClssfctn  : ISO20022.Sese025002.GenericIdentification86
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Sese025002.ClassificationType33Choice *-- ISO20022.Sese025002.GenericIdentification86
    class ISO20022.Sese025002.Counterparty16Choice {
        + Buyr  : ISO20022.Sese025002.PartyIdentificationAndAccount206
        + Sellr  : ISO20022.Sese025002.PartyIdentificationAndAccount206
    }
    ISO20022.Sese025002.Counterparty16Choice *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    ISO20022.Sese025002.Counterparty16Choice *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    class ISO20022.Sese025002.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Sese025002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Sese025002.DateType3Code {
        VARI = 
    }
    class ISO20022.Sese025002.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Sese025002.Eligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Sese025002.EventFrequency3Code {
        WEEK = 
        SEMI = 
        QUTR = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Sese025002.ExposureType12Code {
        TRCP = 
        UDMS = 
        TBAS = 
        SWPT = 
        SCIE = 
        SCIR = 
        SHSL = 
        SLEB = 
        SCRP = 
        SBSC = 
        SLOA = 
        RVPO = 
        REPO = 
        OTCD = 
        LIQU = 
        OPTN = 
        FUTR = 
        FORW = 
        FORX = 
        FIXI = 
        EXPT = 
        EQUS = 
        EXTD = 
        EQPT = 
        CRPR = 
        CCIR = 
        CRSP = 
        CRTL = 
        CRDS = 
        COMM = 
        CCPC = 
        PAYM = 
        BFWD = 
    }
    class ISO20022.Sese025002.ExposureType24Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.ExposureType24Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.FinancialInstrumentAttributes122 {
        + FinInstrmAttrAddtlDtls  : String
        + UndrlygFinInstrmId  : global::System.Collections.Generic.List~ISO20022.Sese025002.SecurityIdentification20~
        + CtrctSz  : ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
        + MinNmnlQty  : ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
        + StrkPric  : ISO20022.Sese025002.Price3
        + ConvsPric  : ISO20022.Sese025002.Price3
        + SbcptPric  : ISO20022.Sese025002.Price3
        + ExrcPric  : ISO20022.Sese025002.Price3
        + MktOrIndctvPric  : ISO20022.Sese025002.PriceType5Choice
        + PutblInd  : String
        + CllblInd  : String
        + VarblRateInd  : String
        + PoolNb  : ISO20022.Sese025002.GenericIdentification39
        + CpnAttchdNb  : ISO20022.Sese025002.Number23Choice
        + IndxRateBsis  : Decimal
        + NxtIntrstRate  : Decimal
        + YldToMtrtyRate  : Decimal
        + IntrstRate  : Decimal
        + NxtFctr  : Decimal
        + CurFctr  : Decimal
        + PrvsFctr  : Decimal
        + FrstPmtDt  : DateTime
        + DtdDt  : DateTime
        + PutblDt  : DateTime
        + NxtCllblDt  : DateTime
        + IsseDt  : DateTime
        + MtrtyDt  : DateTime
        + FltgRateFxgDt  : DateTime
        + XpryDt  : DateTime
        + CpnDt  : DateTime
        + DnmtnCcy  : String
        + OptnTp  : ISO20022.Sese025002.OptionType7Choice
        + OptnStyle  : ISO20022.Sese025002.OptionStyle9Choice
        + ClssfctnTp  : ISO20022.Sese025002.ClassificationType33Choice
        + VarblRateChngFrqcy  : ISO20022.Sese025002.Frequency27Choice
        + PmtSts  : ISO20022.Sese025002.SecuritiesPaymentStatus6Choice
        + PmtFrqcy  : ISO20022.Sese025002.Frequency27Choice
        + RegnForm  : ISO20022.Sese025002.FormOfSecurity7Choice
        + DayCntBsis  : ISO20022.Sese025002.InterestComputationMethodFormat5Choice
        + PlcOfListg  : ISO20022.Sese025002.MarketIdentification4Choice
    }
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.SecurityIdentification20
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Price3
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Price3
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Price3
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Price3
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.PriceType5Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.GenericIdentification39
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Number23Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.OptionType7Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.OptionStyle9Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.ClassificationType33Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Frequency27Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.SecuritiesPaymentStatus6Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.Frequency27Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.FormOfSecurity7Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.InterestComputationMethodFormat5Choice
    ISO20022.Sese025002.FinancialInstrumentAttributes122 *-- ISO20022.Sese025002.MarketIdentification4Choice
    class ISO20022.Sese025002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Sese025002.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Sese025002.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Sese025002.ForeignExchangeTerms23 *-- ISO20022.Sese025002.ActiveCurrencyAndAmount
    class ISO20022.Sese025002.ForeignExchangeTerms27 {
        + RsltgAmt  : ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Sese025002.ForeignExchangeTerms27 *-- ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese025002.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Sese025002.FormOfSecurity7Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.FormOfSecurity7Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.Frequency27Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.Frequency27Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.GenericIdentification18 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Sese025002.GenericIdentification39 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese025002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese025002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese025002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Sese025002.GenericIdentification47
    }
    ISO20022.Sese025002.GenericIdentification85 *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese025002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Sese025002.IdentificationType44Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.IdentificationType44Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.InterestComputationMethod2Code {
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
    class ISO20022.Sese025002.InterestComputationMethodFormat5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.InterestComputationMethodFormat5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.InvestorCapacity5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.InvestorCapacity5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.LetterOfGuarantee5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese025002.LetterOfGuarantee5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.Linkages50 {
        + SctiesSttlmTxId  : String
        + PrcgPos  : ISO20022.Sese025002.ProcessingPosition23Choice
    }
    ISO20022.Sese025002.Linkages50 *-- ISO20022.Sese025002.ProcessingPosition23Choice
    class ISO20022.Sese025002.MarketClientSide1Code {
        MAKT = 
        CLNT = 
    }
    class ISO20022.Sese025002.MarketClientSide7Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.MarketClientSide7Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.MarketIdentification2Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese025002.MarketIdentification4Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese025002.MarketIdentification90 {
        + Tp  : ISO20022.Sese025002.MarketType16Choice
        + Id  : ISO20022.Sese025002.MarketIdentification2Choice
    }
    ISO20022.Sese025002.MarketIdentification90 *-- ISO20022.Sese025002.MarketType16Choice
    ISO20022.Sese025002.MarketIdentification90 *-- ISO20022.Sese025002.MarketIdentification2Choice
    class ISO20022.Sese025002.MarketType16Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.MarketType16Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Sese025002.NameAndAddress12 {
        + Nm  : String
    }
    class ISO20022.Sese025002.NettingEligibility5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese025002.NettingEligibility5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.Number23Choice {
        + Lng  : ISO20022.Sese025002.GenericIdentification18
        + Shrt  : String
    }
    ISO20022.Sese025002.Number23Choice *-- ISO20022.Sese025002.GenericIdentification18
    class ISO20022.Sese025002.OpeningClosing1Code {
        OPEP = 
        CLOP = 
    }
    class ISO20022.Sese025002.OpeningClosing4Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.OpeningClosing4Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Sese025002.OptionStyle9Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.OptionStyle9Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Sese025002.OptionType7Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.OptionType7Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.OriginalAndCurrentQuantities4 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Sese025002.OriginatorRole2Code {
        TAGT = 
        INVE = 
        MKTM = 
        RMKT = 
        MLTF = 
        SINT = 
    }
    class ISO20022.Sese025002.OtherAmounts44 {
        + RsrchFee  : ISO20022.Sese025002.AmountAndDirection44
        + CollMntrAmt  : ISO20022.Sese025002.AmountAndDirection58
        + BookVal  : ISO20022.Sese025002.AmountAndDirection58
        + AcrdCptlstnAmt  : ISO20022.Sese025002.AmountAndDirection58
        + CsmptnTax  : ISO20022.Sese025002.AmountAndDirection58
        + NetGnLoss  : ISO20022.Sese025002.AmountAndDirection58
        + WhldgTax  : ISO20022.Sese025002.AmountAndDirection58
        + ValAddedTax  : ISO20022.Sese025002.AmountAndDirection58
        + TxTax  : ISO20022.Sese025002.AmountAndDirection58
        + TrfTax  : ISO20022.Sese025002.AmountAndDirection58
        + StockXchgTax  : ISO20022.Sese025002.AmountAndDirection58
        + StmpDty  : ISO20022.Sese025002.AmountAndDirection58
        + SpclCncssn  : ISO20022.Sese025002.AmountAndDirection58
        + ShppgAmt  : ISO20022.Sese025002.AmountAndDirection58
        + RgltryAmt  : ISO20022.Sese025002.AmountAndDirection58
        + Othr  : ISO20022.Sese025002.AmountAndDirection58
        + Mrgn  : ISO20022.Sese025002.AmountAndDirection58
        + LclBrkrComssn  : ISO20022.Sese025002.AmountAndDirection58
        + LclTaxCtrySpcfc  : ISO20022.Sese025002.AmountAndDirection58
        + LclTax  : ISO20022.Sese025002.AmountAndDirection58
        + PmtLevyTax  : ISO20022.Sese025002.AmountAndDirection58
        + IsseDscntAllwnc  : ISO20022.Sese025002.AmountAndDirection58
        + ExctgBrkrAmt  : ISO20022.Sese025002.AmountAndDirection58
        + TradAmt  : ISO20022.Sese025002.AmountAndDirection58
        + CtryNtlFdrlTax  : ISO20022.Sese025002.AmountAndDirection58
        + ChrgsFees  : ISO20022.Sese025002.AmountAndDirection58
        + AcrdIntrstAmt  : ISO20022.Sese025002.AmountAndDirection58
    }
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection44
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    ISO20022.Sese025002.OtherAmounts44 *-- ISO20022.Sese025002.AmountAndDirection58
    class ISO20022.Sese025002.OtherIdentification2 {
        + Tp  : ISO20022.Sese025002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Sese025002.OtherIdentification2 *-- ISO20022.Sese025002.IdentificationSource4Choice
    class ISO20022.Sese025002.OtherParties44 {
        + Brkr  : ISO20022.Sese025002.PartyIdentificationAndAccount209
        + TrptyAgt  : ISO20022.Sese025002.PartyIdentificationAndAccount209
        + TradRgltr  : ISO20022.Sese025002.PartyIdentificationAndAccount181
        + StockXchg  : ISO20022.Sese025002.PartyIdentificationAndAccount181
        + QlfdFrgnIntrmy  : ISO20022.Sese025002.PartyIdentificationAndAccount209
        + Invstr  : global::System.Collections.Generic.List~ISO20022.Sese025002.PartyIdentificationAndAccount208~
    }
    ISO20022.Sese025002.OtherParties44 *-- ISO20022.Sese025002.PartyIdentificationAndAccount209
    ISO20022.Sese025002.OtherParties44 *-- ISO20022.Sese025002.PartyIdentificationAndAccount209
    ISO20022.Sese025002.OtherParties44 *-- ISO20022.Sese025002.PartyIdentificationAndAccount181
    ISO20022.Sese025002.OtherParties44 *-- ISO20022.Sese025002.PartyIdentificationAndAccount181
    ISO20022.Sese025002.OtherParties44 *-- ISO20022.Sese025002.PartyIdentificationAndAccount209
    ISO20022.Sese025002.OtherParties44 *-- ISO20022.Sese025002.PartyIdentificationAndAccount208
    class ISO20022.Sese025002.OwnershipLegalRestrictions1Code {
        RSTR = 
        NRST = 
        A144 = 
    }
    class ISO20022.Sese025002.PartialSettlement2Code {
        PARC = 
        PAIN = 
    }
    class ISO20022.Sese025002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Sese025002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese025002.PartyIdentification136Choice *-- ISO20022.Sese025002.GenericIdentification84
    class ISO20022.Sese025002.PartyIdentification137Choice {
        + NmAndAdr  : ISO20022.Sese025002.NameAndAddress12
        + PrtryId  : ISO20022.Sese025002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese025002.PartyIdentification137Choice *-- ISO20022.Sese025002.NameAndAddress12
    ISO20022.Sese025002.PartyIdentification137Choice *-- ISO20022.Sese025002.GenericIdentification84
    class ISO20022.Sese025002.PartyIdentification145Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese025002.NameAndAddress12
        + AnyBIC  : String
    }
    ISO20022.Sese025002.PartyIdentification145Choice *-- ISO20022.Sese025002.NameAndAddress12
    class ISO20022.Sese025002.PartyIdentification147Choice {
        + PrtryId  : ISO20022.Sese025002.GenericIdentification84
        + NmAndAdr  : ISO20022.Sese025002.NameAndAddress12
        + BICFI  : String
    }
    ISO20022.Sese025002.PartyIdentification147Choice *-- ISO20022.Sese025002.GenericIdentification84
    ISO20022.Sese025002.PartyIdentification147Choice *-- ISO20022.Sese025002.NameAndAddress12
    class ISO20022.Sese025002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification136Choice
    }
    ISO20022.Sese025002.PartyIdentification156 *-- ISO20022.Sese025002.PartyIdentification136Choice
    class ISO20022.Sese025002.PartyIdentification157 {
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification137Choice
    }
    ISO20022.Sese025002.PartyIdentification157 *-- ISO20022.Sese025002.PartyIdentification137Choice
    class ISO20022.Sese025002.PartyIdentification162 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese025002.DateAndDateTime2Choice
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification145Choice
    }
    ISO20022.Sese025002.PartyIdentification162 *-- ISO20022.Sese025002.PartyTextInformation3
    ISO20022.Sese025002.PartyIdentification162 *-- ISO20022.Sese025002.DateAndDateTime2Choice
    ISO20022.Sese025002.PartyIdentification162 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentification162 *-- ISO20022.Sese025002.PartyIdentification145Choice
    class ISO20022.Sese025002.PartyIdentificationAndAccount177 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation4
        + TaxAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + ComssnAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + ChrgsAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + CshAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification137Choice
    }
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.PartyTextInformation4
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentificationAndAccount177 *-- ISO20022.Sese025002.PartyIdentification137Choice
    class ISO20022.Sese025002.PartyIdentificationAndAccount178 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation4
        + TaxAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + ComssnAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + ChrgsAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + CshAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification147Choice
    }
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.PartyTextInformation4
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentificationAndAccount178 *-- ISO20022.Sese025002.PartyIdentification147Choice
    class ISO20022.Sese025002.PartyIdentificationAndAccount181 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation3
        + PrcgId  : String
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification137Choice
    }
    ISO20022.Sese025002.PartyIdentificationAndAccount181 *-- ISO20022.Sese025002.PartyTextInformation3
    ISO20022.Sese025002.PartyIdentificationAndAccount181 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentificationAndAccount181 *-- ISO20022.Sese025002.PartyIdentification137Choice
    class ISO20022.Sese025002.PartyIdentificationAndAccount206 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese025002.DateAndDateTime2Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese025002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese025002.SecuritiesAccount30
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification137Choice
    }
    ISO20022.Sese025002.PartyIdentificationAndAccount206 *-- ISO20022.Sese025002.PartyTextInformation3
    ISO20022.Sese025002.PartyIdentificationAndAccount206 *-- ISO20022.Sese025002.DateAndDateTime2Choice
    ISO20022.Sese025002.PartyIdentificationAndAccount206 *-- ISO20022.Sese025002.BlockChainAddressWallet7
    ISO20022.Sese025002.PartyIdentificationAndAccount206 *-- ISO20022.Sese025002.SecuritiesAccount30
    ISO20022.Sese025002.PartyIdentificationAndAccount206 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentificationAndAccount206 *-- ISO20022.Sese025002.PartyIdentification137Choice
    class ISO20022.Sese025002.PartyIdentificationAndAccount208 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation3
        + PrcgId  : String
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + Ntlty  : String
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification137Choice
    }
    ISO20022.Sese025002.PartyIdentificationAndAccount208 *-- ISO20022.Sese025002.PartyTextInformation3
    ISO20022.Sese025002.PartyIdentificationAndAccount208 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentificationAndAccount208 *-- ISO20022.Sese025002.PartyIdentification137Choice
    class ISO20022.Sese025002.PartyIdentificationAndAccount209 {
        + AddtlInf  : ISO20022.Sese025002.PartyTextInformation3
        + PrcgId  : String
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + AltrnId  : ISO20022.Sese025002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese025002.PartyIdentification137Choice
    }
    ISO20022.Sese025002.PartyIdentificationAndAccount209 *-- ISO20022.Sese025002.PartyTextInformation3
    ISO20022.Sese025002.PartyIdentificationAndAccount209 *-- ISO20022.Sese025002.AlternatePartyIdentification9
    ISO20022.Sese025002.PartyIdentificationAndAccount209 *-- ISO20022.Sese025002.PartyIdentification137Choice
    class ISO20022.Sese025002.PartyTextInformation3 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese025002.PartyTextInformation4 {
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese025002.PlaceOfClearingIdentification2 {
        + LEI  : String
        + Id  : String
    }
    class ISO20022.Sese025002.PlaceOfTradeIdentification2 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Sese025002.MarketIdentification90
    }
    ISO20022.Sese025002.PlaceOfTradeIdentification2 *-- ISO20022.Sese025002.MarketIdentification90
    class ISO20022.Sese025002.PreConfirmation1Code {
        PRSE = 
        PRCA = 
    }
    class ISO20022.Sese025002.Price11 {
        + Val  : ISO20022.Sese025002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Sese025002.YieldedOrValueType2Choice
    }
    ISO20022.Sese025002.Price11 *-- ISO20022.Sese025002.PriceRateOrAmount1Choice
    ISO20022.Sese025002.Price11 *-- ISO20022.Sese025002.YieldedOrValueType2Choice
    class ISO20022.Sese025002.Price3 {
        + Val  : ISO20022.Sese025002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Sese025002.YieldedOrValueType1Choice
    }
    ISO20022.Sese025002.Price3 *-- ISO20022.Sese025002.PriceRateOrAmount1Choice
    ISO20022.Sese025002.Price3 *-- ISO20022.Sese025002.YieldedOrValueType1Choice
    class ISO20022.Sese025002.PriceRateOrAmount1Choice {
        + Amt  : ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Sese025002.PriceRateOrAmount1Choice *-- ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Sese025002.PriceType5Choice {
        + Indctv  : ISO20022.Sese025002.Price3
        + Mkt  : ISO20022.Sese025002.Price3
    }
    ISO20022.Sese025002.PriceType5Choice *-- ISO20022.Sese025002.Price3
    ISO20022.Sese025002.PriceType5Choice *-- ISO20022.Sese025002.Price3
    class ISO20022.Sese025002.PriceValueType12Code {
        NEGA = 
        PREM = 
        PARV = 
        DISC = 
    }
    class ISO20022.Sese025002.PriceValueType1Code {
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Sese025002.PriorityNumeric5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Nmrc  : String
    }
    ISO20022.Sese025002.PriorityNumeric5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.ProcessingPosition23Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.ProcessingPosition23Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.ProcessingPosition5Code {
        INFO = 
    }
    class ISO20022.Sese025002.Quantity54Choice {
        + OrgnlAndCurFace  : ISO20022.Sese025002.OriginalAndCurrentQuantities4
        + Qty  : ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Sese025002.Quantity54Choice *-- ISO20022.Sese025002.OriginalAndCurrentQuantities4
    ISO20022.Sese025002.Quantity54Choice *-- ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    class ISO20022.Sese025002.QuantityAndAccount108 {
        + SfkpgPlc  : ISO20022.Sese025002.SafeKeepingPlace4
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Sese025002.QuantityBreakdown75~
        + CshAcct  : ISO20022.Sese025002.CashAccountIdentification6Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese025002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese025002.SecuritiesAccount30
        + AcctOwnr  : ISO20022.Sese025002.PartyIdentification156
        + DnmtnChc  : String
        + RmngToBeSttldAmt  : ISO20022.Sese025002.AmountAndDirection57
        + PrevslySttldAmt  : ISO20022.Sese025002.AmountAndDirection57
        + RmngToBeSttldQty  : ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
        + PrevslySttldQty  : ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
        + SttldQty  : ISO20022.Sese025002.Quantity54Choice
    }
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.SafeKeepingPlace4
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.QuantityBreakdown75
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.CashAccountIdentification6Choice
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.BlockChainAddressWallet7
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.SecuritiesAccount30
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.PartyIdentification156
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.AmountAndDirection57
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.AmountAndDirection57
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese025002.QuantityAndAccount108 *-- ISO20022.Sese025002.Quantity54Choice
    class ISO20022.Sese025002.QuantityBreakdown75 {
        + TpOfPric  : ISO20022.Sese025002.TypeOfPrice32Choice
        + LotPric  : ISO20022.Sese025002.Price3
        + LotDtTm  : ISO20022.Sese025002.DateAndDateTime2Choice
        + SctiesSubBalTp  : ISO20022.Sese025002.GenericIdentification47
        + LotQty  : ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
        + LotNb  : ISO20022.Sese025002.GenericIdentification39
    }
    ISO20022.Sese025002.QuantityBreakdown75 *-- ISO20022.Sese025002.TypeOfPrice32Choice
    ISO20022.Sese025002.QuantityBreakdown75 *-- ISO20022.Sese025002.Price3
    ISO20022.Sese025002.QuantityBreakdown75 *-- ISO20022.Sese025002.DateAndDateTime2Choice
    ISO20022.Sese025002.QuantityBreakdown75 *-- ISO20022.Sese025002.GenericIdentification47
    ISO20022.Sese025002.QuantityBreakdown75 *-- ISO20022.Sese025002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese025002.QuantityBreakdown75 *-- ISO20022.Sese025002.GenericIdentification39
    class ISO20022.Sese025002.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Sese025002.Registration11Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.Registration11Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.Registration1Code {
        YREG = 
        NREG = 
    }
    class ISO20022.Sese025002.RegistrationParameters7 {
        + CertNb  : global::System.Collections.Generic.List~ISO20022.Sese025002.SecuritiesCertificate5~
        + RegarAcct  : String
        + CertfctnDtTm  : ISO20022.Sese025002.DateAndDateTime2Choice
        + CertfctnId  : String
    }
    ISO20022.Sese025002.RegistrationParameters7 *-- ISO20022.Sese025002.SecuritiesCertificate5
    ISO20022.Sese025002.RegistrationParameters7 *-- ISO20022.Sese025002.DateAndDateTime2Choice
    class ISO20022.Sese025002.Reporting2Code {
        DEFR = 
        REGU = 
        STEX = 
    }
    class ISO20022.Sese025002.Reporting9Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.Reporting9Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.RepurchaseType24Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.RepurchaseType24Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.RepurchaseType9Code {
        WTHD = 
        TOPU = 
        CADJ = 
        ROLP = 
        CALL = 
        RATE = 
        PADJ = 
        PAIR = 
    }
    class ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese025002.Restriction6Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.Restriction6Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SafeKeepingPlace4 {
        + LEI  : String
        + SfkpgPlcFrmt  : ISO20022.Sese025002.SafekeepingPlaceFormat39Choice
    }
    ISO20022.Sese025002.SafeKeepingPlace4 *-- ISO20022.Sese025002.SafekeepingPlaceFormat39Choice
    class ISO20022.Sese025002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Sese025002.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Sese025002.SafekeepingPlaceFormat39Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification85
        + TpAndId  : ISO20022.Sese025002.SafekeepingPlaceTypeAndIdentification1
        + Ctry  : String
        + Id  : ISO20022.Sese025002.SafekeepingPlaceTypeAndText15
    }
    ISO20022.Sese025002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese025002.GenericIdentification85
    ISO20022.Sese025002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese025002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Sese025002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese025002.SafekeepingPlaceTypeAndText15
    class ISO20022.Sese025002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese025002.SafekeepingPlaceTypeAndText15 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese025002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Sese025002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese025002.SecuritiesAccount30 *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SecuritiesCertificate5 {
        + SchmeNm  : String
        + Issr  : String
        + Nb  : String
    }
    class ISO20022.Sese025002.SecuritiesPaymentStatus1Code {
        PART = 
        NILL = 
        FULL = 
    }
    class ISO20022.Sese025002.SecuritiesPaymentStatus6Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SecuritiesPaymentStatus6Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SecuritiesRTGS5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese025002.SecuritiesRTGS5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese025002.SupplementaryData1~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese025002.RegistrationParameters7
        # OthrBizPties  : ISO20022.Sese025002.OtherParties44
        # OthrAmts  : ISO20022.Sese025002.OtherAmounts44
        # SttldAmt  : ISO20022.Sese025002.AmountAndDirection96
        # CshPties  : ISO20022.Sese025002.CashParties38
        # RcvgSttlmPties  : ISO20022.Sese025002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese025002.SettlementParties105
        # StgSttlmInstrDtls  : ISO20022.Sese025002.StandingSettlementInstruction19
        # SttlmParams  : ISO20022.Sese025002.SettlementDetails211
        # QtyAndAcctDtls  : ISO20022.Sese025002.QuantityAndAccount108
        # FinInstrmAttrbts  : ISO20022.Sese025002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese025002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese025002.SecuritiesTradeDetails128
        # AddtlParams  : ISO20022.Sese025002.AdditionalParameters31
        # Lnkgs  : ISO20022.Sese025002.Linkages50
        # TxIdDtls  : ISO20022.Sese025002.SettlementTypeAndIdentification28
    }
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SupplementaryData1
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.RegistrationParameters7
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.OtherParties44
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.OtherAmounts44
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.AmountAndDirection96
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.CashParties38
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SettlementParties105
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SettlementParties105
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.StandingSettlementInstruction19
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SettlementDetails211
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.QuantityAndAccount108
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.FinancialInstrumentAttributes122
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SecurityIdentification20
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SecuritiesTradeDetails128
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.AdditionalParameters31
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.Linkages50
    ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11 *-- ISO20022.Sese025002.SettlementTypeAndIdentification28
    class ISO20022.Sese025002.SecuritiesTradeDetails128 {
        + SttlmInstrPrcgAddtlDtls  : String
        + FxAddtlDtls  : String
        + TpOfPric  : ISO20022.Sese025002.TypeOfPrice32Choice
        + TradOrgtrRole  : ISO20022.Sese025002.TradeOriginator4Choice
        + InvstrCpcty  : ISO20022.Sese025002.InvestorCapacity5Choice
        + TradTxCond  : global::System.Collections.Generic.List~ISO20022.Sese025002.TradeTransactionCondition6Choice~
        + Rptg  : global::System.Collections.Generic.List~ISO20022.Sese025002.Reporting9Choice~
        + OpngClsg  : ISO20022.Sese025002.OpeningClosing4Choice
        + NbOfDaysAcrd  : Decimal
        + DealPric  : ISO20022.Sese025002.Price11
        + FctvSttlmDt  : ISO20022.Sese025002.SettlementDate22Choice
        + SttlmDt  : ISO20022.Sese025002.SettlementDate20Choice
        + TradDt  : ISO20022.Sese025002.TradeDate9Choice
        + PlcOfClr  : ISO20022.Sese025002.PlaceOfClearingIdentification2
        + PlcOfTrad  : ISO20022.Sese025002.PlaceOfTradeIdentification2
        + CollTxId  : global::System.Collections.Generic.List~String~
        + TradId  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.TypeOfPrice32Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.TradeOriginator4Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.InvestorCapacity5Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.TradeTransactionCondition6Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.Reporting9Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.OpeningClosing4Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.Price11
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.SettlementDate22Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.SettlementDate20Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.TradeDate9Choice
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.PlaceOfClearingIdentification2
    ISO20022.Sese025002.SecuritiesTradeDetails128 *-- ISO20022.Sese025002.PlaceOfTradeIdentification2
    class ISO20022.Sese025002.SecuritiesTransactionType25Code {
        REBL = 
        ETFT = 
        SWIT = 
        SWIF = 
        AUTO = 
        CORP = 
        CLAI = 
        TURN = 
        TRVO = 
        TRPO = 
        TRAD = 
        TBAC = 
        SYND = 
        SUBS = 
        SLRE = 
        SECL = 
        SECB = 
        SBRE = 
        SBBK = 
        RVPO = 
        RODE = 
        REPU = 
        RELE = 
        REDM = 
        REDI = 
        REAL = 
        PORT = 
        PLAC = 
        PAIR = 
        OWNI = 
        OWNE = 
        NSYN = 
        NETT = 
        MKUP = 
        MKDW = 
        ISSU = 
        INSP = 
        FCTA = 
        CONV = 
        COLO = 
        COLI = 
        CNCB = 
        BYIY = 
        BSBK = 
    }
    class ISO20022.Sese025002.SecuritiesTransactionType51Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SecuritiesTransactionType51Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Sese025002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Sese025002.SecurityIdentification20 *-- ISO20022.Sese025002.OtherIdentification2
    class ISO20022.Sese025002.SettlementDate20Choice {
        + DtCd  : ISO20022.Sese025002.SettlementDateCode9Choice
        + Dt  : ISO20022.Sese025002.DateAndDateTime2Choice
    }
    ISO20022.Sese025002.SettlementDate20Choice *-- ISO20022.Sese025002.SettlementDateCode9Choice
    ISO20022.Sese025002.SettlementDate20Choice *-- ISO20022.Sese025002.DateAndDateTime2Choice
    class ISO20022.Sese025002.SettlementDate22Choice {
        + DtCd  : ISO20022.Sese025002.GenericIdentification47
        + Dt  : ISO20022.Sese025002.DateAndDateTime2Choice
    }
    ISO20022.Sese025002.SettlementDate22Choice *-- ISO20022.Sese025002.GenericIdentification47
    ISO20022.Sese025002.SettlementDate22Choice *-- ISO20022.Sese025002.DateAndDateTime2Choice
    class ISO20022.Sese025002.SettlementDate4Code {
        WISS = 
    }
    class ISO20022.Sese025002.SettlementDateCode9Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SettlementDateCode9Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SettlementDetails211 {
        + CshSubBalTp  : ISO20022.Sese025002.GenericIdentification47
        + SctiesSubBalTp  : ISO20022.Sese025002.GenericIdentification47
        + ElgblForColl  : String
        + LttrOfGrnt  : ISO20022.Sese025002.LetterOfGuarantee5Choice
        + AutomtcBrrwg  : ISO20022.Sese025002.AutomaticBorrowing8Choice
        + StmpDtyTaxBsis  : ISO20022.Sese025002.GenericIdentification47
        + TaxCpcty  : ISO20022.Sese025002.TaxCapacityParty5Choice
        + SttlmSysMtd  : ISO20022.Sese025002.SettlementSystemMethod5Choice
        + SttlgCpcty  : ISO20022.Sese025002.SettlingCapacity8Choice
        + SctiesRTGS  : ISO20022.Sese025002.SecuritiesRTGS5Choice
        + LglRstrctns  : ISO20022.Sese025002.Restriction6Choice
        + RpTp  : ISO20022.Sese025002.RepurchaseType24Choice
        + Regn  : ISO20022.Sese025002.Registration11Choice
        + NetgElgblty  : ISO20022.Sese025002.NettingEligibility5Choice
        + MktClntSd  : ISO20022.Sese025002.MarketClientSide7Choice
        + XpsrTp  : ISO20022.Sese025002.ExposureType24Choice
        + CshClrSys  : ISO20022.Sese025002.CashSettlementSystem5Choice
        + CCPElgblty  : ISO20022.Sese025002.CentralCounterPartyEligibility5Choice
        + BlckTrad  : ISO20022.Sese025002.BlockTrade5Choice
        + BnfclOwnrsh  : ISO20022.Sese025002.BeneficialOwnership5Choice
        + PrtlSttlmInd  : String
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Sese025002.SettlementTransactionCondition37Choice~
        + SctiesTxTp  : ISO20022.Sese025002.SecuritiesTransactionType51Choice
        + Prty  : ISO20022.Sese025002.PriorityNumeric5Choice
    }
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.GenericIdentification47
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.GenericIdentification47
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.LetterOfGuarantee5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.AutomaticBorrowing8Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.GenericIdentification47
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.TaxCapacityParty5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.SettlementSystemMethod5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.SettlingCapacity8Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.SecuritiesRTGS5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.Restriction6Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.RepurchaseType24Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.Registration11Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.NettingEligibility5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.MarketClientSide7Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.ExposureType24Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.CashSettlementSystem5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.CentralCounterPartyEligibility5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.BlockTrade5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.BeneficialOwnership5Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.SettlementTransactionCondition37Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.SecuritiesTransactionType51Choice
    ISO20022.Sese025002.SettlementDetails211 *-- ISO20022.Sese025002.PriorityNumeric5Choice
    class ISO20022.Sese025002.SettlementParties105 {
        + Pty5  : ISO20022.Sese025002.PartyIdentificationAndAccount206
        + Pty4  : ISO20022.Sese025002.PartyIdentificationAndAccount206
        + Pty3  : ISO20022.Sese025002.PartyIdentificationAndAccount206
        + Pty2  : ISO20022.Sese025002.PartyIdentificationAndAccount206
        + Pty1  : ISO20022.Sese025002.PartyIdentificationAndAccount206
        + Dpstry  : ISO20022.Sese025002.PartyIdentification162
    }
    ISO20022.Sese025002.SettlementParties105 *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    ISO20022.Sese025002.SettlementParties105 *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    ISO20022.Sese025002.SettlementParties105 *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    ISO20022.Sese025002.SettlementParties105 *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    ISO20022.Sese025002.SettlementParties105 *-- ISO20022.Sese025002.PartyIdentificationAndAccount206
    ISO20022.Sese025002.SettlementParties105 *-- ISO20022.Sese025002.PartyIdentification162
    class ISO20022.Sese025002.SettlementStandingInstructionDatabase1Code {
        VEND = 
        BRKR = 
        INTE = 
    }
    class ISO20022.Sese025002.SettlementStandingInstructionDatabase5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SettlementStandingInstructionDatabase5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SettlementSystemMethod1Code {
        YSET = 
        NSET = 
    }
    class ISO20022.Sese025002.SettlementSystemMethod5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SettlementSystemMethod5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SettlementTransactionCondition12Code {
        BPSS = 
        INTS = 
        UNEX = 
        TRIP = 
        TRAN = 
        SPST = 
        SPDL = 
        SHOR = 
        RESI = 
        RPTO = 
        RHYP = 
        PHYS = 
        PENS = 
        NACT = 
        NOMC = 
        KNOC = 
        FRCL = 
        EXPI = 
        EXER = 
        DRAW = 
        DIRT = 
        DLWM = 
        CLEN = 
        BUTC = 
        ASGN = 
        ADEA = 
    }
    class ISO20022.Sese025002.SettlementTransactionCondition37Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SettlementTransactionCondition37Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese025002.SettlementTypeAndIdentification28 {
        + CorpActnEvtId  : String
        + PoolId  : String
        + CmonId  : String
        + Pmt  : String
        + SctiesMvmntTp  : String
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Sese025002.SettlingCapacity2Code {
        RISP = 
        SPRI = 
        CUST = 
        SAGE = 
    }
    class ISO20022.Sese025002.SettlingCapacity8Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.SettlingCapacity8Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.StandingSettlementInstruction19 {
        + OthrRcvgSttlmPties  : ISO20022.Sese025002.SettlementParties105
        + OthrDlvrgSttlmPties  : ISO20022.Sese025002.SettlementParties105
        + Vndr  : ISO20022.Sese025002.PartyIdentification157
        + CtrPty  : ISO20022.Sese025002.Counterparty16Choice
        + SttlmStgInstrDB  : ISO20022.Sese025002.SettlementStandingInstructionDatabase5Choice
    }
    ISO20022.Sese025002.StandingSettlementInstruction19 *-- ISO20022.Sese025002.SettlementParties105
    ISO20022.Sese025002.StandingSettlementInstruction19 *-- ISO20022.Sese025002.SettlementParties105
    ISO20022.Sese025002.StandingSettlementInstruction19 *-- ISO20022.Sese025002.PartyIdentification157
    ISO20022.Sese025002.StandingSettlementInstruction19 *-- ISO20022.Sese025002.Counterparty16Choice
    ISO20022.Sese025002.StandingSettlementInstruction19 *-- ISO20022.Sese025002.SettlementStandingInstructionDatabase5Choice
    class ISO20022.Sese025002.SupplementaryData1 {
        + Envlp  : ISO20022.Sese025002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese025002.SupplementaryData1 *-- ISO20022.Sese025002.SupplementaryDataEnvelope1
    class ISO20022.Sese025002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese025002.TaxCapacityParty5Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.TaxCapacityParty5Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.TaxLiability1Code {
        AGEN = 
        PRIN = 
    }
    class ISO20022.Sese025002.TradeDate9Choice {
        + DtCd  : ISO20022.Sese025002.TradeDateCode4Choice
        + Dt  : ISO20022.Sese025002.DateAndDateTime2Choice
    }
    ISO20022.Sese025002.TradeDate9Choice *-- ISO20022.Sese025002.TradeDateCode4Choice
    ISO20022.Sese025002.TradeDate9Choice *-- ISO20022.Sese025002.DateAndDateTime2Choice
    class ISO20022.Sese025002.TradeDateCode4Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.TradeDateCode4Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.TradeOriginator4Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.TradeOriginator4Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.TradeTransactionCondition4Code {
        BCPD = 
        NMPR = 
        NEGO = 
        MAPR = 
        BCBN = 
        BCBL = 
        BCFD = 
        BCRP = 
        BCRO = 
        GTDL = 
        SPEX = 
        SPCU = 
        XWAR = 
        CWAR = 
        XRTS = 
        CRTS = 
        XDIV = 
        CDIV = 
        XCPN = 
        CCPN = 
        XBNS = 
        CBNS = 
    }
    class ISO20022.Sese025002.TradeTransactionCondition6Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.TradeTransactionCondition6Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Sese025002.TypeOfPrice14Code {
        AVER = 
    }
    class ISO20022.Sese025002.TypeOfPrice32Choice {
        + Prtry  : ISO20022.Sese025002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese025002.TypeOfPrice32Choice *-- ISO20022.Sese025002.GenericIdentification47
    class ISO20022.Sese025002.YieldedOrValueType1Choice {
        + ValTp  : String
        + Yldd  : String
    }
    class ISO20022.Sese025002.YieldedOrValueType2Choice {
        + ValTp  : String
        + Yldd  : String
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

## Value ISO20022.Sese025002.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese025002.AdditionalParameters31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
|+|ClntTrptyCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|PrvsPrtlConfId|String||XmlElement()||
|+|PrtlSttlm|String||XmlElement()||
|+|PreConf|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TrptyAgtSvcPrvdrCollInstrId""",TrptyAgtSvcPrvdrCollInstrId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""ClntCollInstrId""",ClntCollInstrId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""ClntTrptyCollTxId""",ClntTrptyCollTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""TrptyAgtSvcPrvdrCollTxId""",TrptyAgtSvcPrvdrCollTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PrvsPrtlConfId""",PrvsPrtlConfId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese025002.AlternatePartyIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Sese025002.IdentificationType44Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AltrnId""",AltrnId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Sese025002.AmountAndDirection44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Sese025002.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese025002.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese025002.AmountAndDirection57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Sese025002.AmountAndDirection58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Sese025002.ForeignExchangeTerms27||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese025002.AmountAndDirection96


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValDt|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
|+|FXDtls|ISO20022.Sese025002.ForeignExchangeTerms27||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|RsrchFeeInd|String||XmlElement()||
|+|BrkrgAmtInd|String||XmlElement()||
|+|StmpDtyInd|String||XmlElement()||
|+|AcrdIntrstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValDt),validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Enum ISO20022.Sese025002.AutoBorrowing1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YBOR|Int32||XmlEnum("""YBOR""")||
||NBOR|Int32||XmlEnum("""NBOR""")||
||LAMI|Int32||XmlEnum("""LAMI""")||

---

## Value ISO20022.Sese025002.AutomaticBorrowing8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.BeneficialOwnership5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese025002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Enum ISO20022.Sese025002.BlockTrade1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BLCH|Int32||XmlEnum("""BLCH""")||
||BLPA|Int32||XmlEnum("""BLPA""")||

---

## Value ISO20022.Sese025002.BlockTrade5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.CashAccountIdentification6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,34}"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,IBAN))|

---

## Value ISO20022.Sese025002.CashParties38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Intrmy|ISO20022.Sese025002.PartyIdentificationAndAccount178||XmlElement()||
|+|CdtrAgt|ISO20022.Sese025002.PartyIdentificationAndAccount178||XmlElement()||
|+|Cdtr|ISO20022.Sese025002.PartyIdentificationAndAccount177||XmlElement()||
|+|DbtrAgt|ISO20022.Sese025002.PartyIdentificationAndAccount178||XmlElement()||
|+|Dbtr|ISO20022.Sese025002.PartyIdentificationAndAccount177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Intrmy),validElement(CdtrAgt),validElement(Cdtr),validElement(DbtrAgt),validElement(Dbtr))|

---

## Enum ISO20022.Sese025002.CashSettlementSystem2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETS|Int32||XmlEnum("""NETS""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Value ISO20022.Sese025002.CashSettlementSystem5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.CentralCounterPartyEligibility5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese025002.ClassificationType33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Sese025002.GenericIdentification86||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6}"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Value ISO20022.Sese025002.Counterparty16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Buyr|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
|+|Sellr|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Buyr),validElement(Sellr),validChoice(Buyr,Sellr))|

---

## Enum ISO20022.Sese025002.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Sese025002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Enum ISO20022.Sese025002.DateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Enum ISO20022.Sese025002.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Sese025002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmTxConf|ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesSttlmTxConf))|

---

## Enum ISO20022.Sese025002.Eligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Enum ISO20022.Sese025002.EventFrequency3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Enum ISO20022.Sese025002.ExposureType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRCP|Int32||XmlEnum("""TRCP""")||
||UDMS|Int32||XmlEnum("""UDMS""")||
||TBAS|Int32||XmlEnum("""TBAS""")||
||SWPT|Int32||XmlEnum("""SWPT""")||
||SCIE|Int32||XmlEnum("""SCIE""")||
||SCIR|Int32||XmlEnum("""SCIR""")||
||SHSL|Int32||XmlEnum("""SHSL""")||
||SLEB|Int32||XmlEnum("""SLEB""")||
||SCRP|Int32||XmlEnum("""SCRP""")||
||SBSC|Int32||XmlEnum("""SBSC""")||
||SLOA|Int32||XmlEnum("""SLOA""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||REPO|Int32||XmlEnum("""REPO""")||
||OTCD|Int32||XmlEnum("""OTCD""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||FORW|Int32||XmlEnum("""FORW""")||
||FORX|Int32||XmlEnum("""FORX""")||
||FIXI|Int32||XmlEnum("""FIXI""")||
||EXPT|Int32||XmlEnum("""EXPT""")||
||EQUS|Int32||XmlEnum("""EQUS""")||
||EXTD|Int32||XmlEnum("""EXTD""")||
||EQPT|Int32||XmlEnum("""EQPT""")||
||CRPR|Int32||XmlEnum("""CRPR""")||
||CCIR|Int32||XmlEnum("""CCIR""")||
||CRSP|Int32||XmlEnum("""CRSP""")||
||CRTL|Int32||XmlEnum("""CRTL""")||
||CRDS|Int32||XmlEnum("""CRDS""")||
||COMM|Int32||XmlEnum("""COMM""")||
||CCPC|Int32||XmlEnum("""CCPC""")||
||PAYM|Int32||XmlEnum("""PAYM""")||
||BFWD|Int32||XmlEnum("""BFWD""")||

---

## Value ISO20022.Sese025002.ExposureType24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.FinancialInstrumentAttributes122


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmAttrAddtlDtls|String||XmlElement()||
|+|UndrlygFinInstrmId|global::System.Collections.Generic.List<ISO20022.Sese025002.SecurityIdentification20>||XmlElement()||
|+|CtrctSz|ISO20022.Sese025002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Sese025002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|StrkPric|ISO20022.Sese025002.Price3||XmlElement()||
|+|ConvsPric|ISO20022.Sese025002.Price3||XmlElement()||
|+|SbcptPric|ISO20022.Sese025002.Price3||XmlElement()||
|+|ExrcPric|ISO20022.Sese025002.Price3||XmlElement()||
|+|MktOrIndctvPric|ISO20022.Sese025002.PriceType5Choice||XmlElement()||
|+|PutblInd|String||XmlElement()||
|+|CllblInd|String||XmlElement()||
|+|VarblRateInd|String||XmlElement()||
|+|PoolNb|ISO20022.Sese025002.GenericIdentification39||XmlElement()||
|+|CpnAttchdNb|ISO20022.Sese025002.Number23Choice||XmlElement()||
|+|IndxRateBsis|Decimal||XmlElement()||
|+|NxtIntrstRate|Decimal||XmlElement()||
|+|YldToMtrtyRate|Decimal||XmlElement()||
|+|IntrstRate|Decimal||XmlElement()||
|+|NxtFctr|Decimal||XmlElement()||
|+|CurFctr|Decimal||XmlElement()||
|+|PrvsFctr|Decimal||XmlElement()||
|+|FrstPmtDt|DateTime||XmlElement()||
|+|DtdDt|DateTime||XmlElement()||
|+|PutblDt|DateTime||XmlElement()||
|+|NxtCllblDt|DateTime||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|MtrtyDt|DateTime||XmlElement()||
|+|FltgRateFxgDt|DateTime||XmlElement()||
|+|XpryDt|DateTime||XmlElement()||
|+|CpnDt|DateTime||XmlElement()||
|+|DnmtnCcy|String||XmlElement()||
|+|OptnTp|ISO20022.Sese025002.OptionType7Choice||XmlElement()||
|+|OptnStyle|ISO20022.Sese025002.OptionStyle9Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Sese025002.ClassificationType33Choice||XmlElement()||
|+|VarblRateChngFrqcy|ISO20022.Sese025002.Frequency27Choice||XmlElement()||
|+|PmtSts|ISO20022.Sese025002.SecuritiesPaymentStatus6Choice||XmlElement()||
|+|PmtFrqcy|ISO20022.Sese025002.Frequency27Choice||XmlElement()||
|+|RegnForm|ISO20022.Sese025002.FormOfSecurity7Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Sese025002.InterestComputationMethodFormat5Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Sese025002.MarketIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FinInstrmAttrAddtlDtls""",FinInstrmAttrAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validList("""UndrlygFinInstrmId""",UndrlygFinInstrmId),validElement(UndrlygFinInstrmId),validElement(CtrctSz),validElement(MinNmnlQty),validElement(StrkPric),validElement(ConvsPric),validElement(SbcptPric),validElement(ExrcPric),validElement(MktOrIndctvPric),validElement(PoolNb),validElement(CpnAttchdNb),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3}"""),validElement(OptnTp),validElement(OptnStyle),validElement(ClssfctnTp),validElement(VarblRateChngFrqcy),validElement(PmtSts),validElement(PmtFrqcy),validElement(RegnForm),validElement(DayCntBsis),validElement(PlcOfListg))|

---

## Value ISO20022.Sese025002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Sese025002.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Sese025002.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese025002.ForeignExchangeTerms27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Sese025002.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Sese025002.FormOfSecurity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.Frequency27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.GenericIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese025002.GenericIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""([^/]+/)+([^/]+)\|([^/]*)"""),validPattern("""Id""",Id,"""([^/]+/)+([^/]+)\|([^/]*)"""))|

---

## Value ISO20022.Sese025002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese025002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese025002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Sese025002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese025002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.IdentificationType44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.InterestComputationMethod2Code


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

## Value ISO20022.Sese025002.InterestComputationMethodFormat5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.InvestorCapacity5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.LetterOfGuarantee5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese025002.Linkages50


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmTxId|String||XmlElement()||
|+|PrcgPos|ISO20022.Sese025002.ProcessingPosition23Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SctiesSttlmTxId""",SctiesSttlmTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgPos))|

---

## Enum ISO20022.Sese025002.MarketClientSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MAKT|Int32||XmlEnum("""MAKT""")||
||CLNT|Int32||XmlEnum("""CLNT""")||

---

## Value ISO20022.Sese025002.MarketClientSide7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.MarketIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese025002.MarketIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese025002.MarketIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese025002.MarketType16Choice||XmlElement()||
|+|Id|ISO20022.Sese025002.MarketIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Sese025002.MarketType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Value ISO20022.Sese025002.NameAndAddress12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Sese025002.NettingEligibility5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese025002.Number23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|ISO20022.Sese025002.GenericIdentification18||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lng),validPattern("""Shrt""",Shrt,"""[0-9]{3}"""),validChoice(Lng,Shrt))|

---

## Enum ISO20022.Sese025002.OpeningClosing1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEP|Int32||XmlEnum("""OPEP""")||
||CLOP|Int32||XmlEnum("""CLOP""")||

---

## Value ISO20022.Sese025002.OpeningClosing4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Value ISO20022.Sese025002.OptionStyle9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Sese025002.OptionType7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.OriginalAndCurrentQuantities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Sese025002.OriginatorRole2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAGT|Int32||XmlEnum("""TAGT""")||
||INVE|Int32||XmlEnum("""INVE""")||
||MKTM|Int32||XmlEnum("""MKTM""")||
||RMKT|Int32||XmlEnum("""RMKT""")||
||MLTF|Int32||XmlEnum("""MLTF""")||
||SINT|Int32||XmlEnum("""SINT""")||

---

## Value ISO20022.Sese025002.OtherAmounts44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsrchFee|ISO20022.Sese025002.AmountAndDirection44||XmlElement()||
|+|CollMntrAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|BookVal|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|AcrdCptlstnAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|CsmptnTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|NetGnLoss|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|WhldgTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|ValAddedTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|TxTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|TrfTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|StockXchgTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|StmpDty|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|SpclCncssn|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|ShppgAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|RgltryAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|Othr|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|Mrgn|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|LclBrkrComssn|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|LclTaxCtrySpcfc|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|LclTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|PmtLevyTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|IsseDscntAllwnc|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|ExctgBrkrAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|TradAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|CtryNtlFdrlTax|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|ChrgsFees|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Sese025002.AmountAndDirection58||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsrchFee),validElement(CollMntrAmt),validElement(BookVal),validElement(AcrdCptlstnAmt),validElement(CsmptnTax),validElement(NetGnLoss),validElement(WhldgTax),validElement(ValAddedTax),validElement(TxTax),validElement(TrfTax),validElement(StockXchgTax),validElement(StmpDty),validElement(SpclCncssn),validElement(ShppgAmt),validElement(RgltryAmt),validElement(Othr),validElement(Mrgn),validElement(LclBrkrComssn),validElement(LclTaxCtrySpcfc),validElement(LclTax),validElement(PmtLevyTax),validElement(IsseDscntAllwnc),validElement(ExctgBrkrAmt),validElement(TradAmt),validElement(CtryNtlFdrlTax),validElement(ChrgsFees),validElement(AcrdIntrstAmt))|

---

## Value ISO20022.Sese025002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese025002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31}"""))|

---

## Value ISO20022.Sese025002.OtherParties44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brkr|ISO20022.Sese025002.PartyIdentificationAndAccount209||XmlElement()||
|+|TrptyAgt|ISO20022.Sese025002.PartyIdentificationAndAccount209||XmlElement()||
|+|TradRgltr|ISO20022.Sese025002.PartyIdentificationAndAccount181||XmlElement()||
|+|StockXchg|ISO20022.Sese025002.PartyIdentificationAndAccount181||XmlElement()||
|+|QlfdFrgnIntrmy|ISO20022.Sese025002.PartyIdentificationAndAccount209||XmlElement()||
|+|Invstr|global::System.Collections.Generic.List<ISO20022.Sese025002.PartyIdentificationAndAccount208>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Brkr),validElement(TrptyAgt),validElement(TradRgltr),validElement(StockXchg),validElement(QlfdFrgnIntrmy),validList("""Invstr""",Invstr),validElement(Invstr))|

---

## Enum ISO20022.Sese025002.OwnershipLegalRestrictions1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSTR|Int32||XmlEnum("""RSTR""")||
||NRST|Int32||XmlEnum("""NRST""")||
||A144|Int32||XmlEnum("""A144""")||

---

## Enum ISO20022.Sese025002.PartialSettlement2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARC|Int32||XmlEnum("""PARC""")||
||PAIN|Int32||XmlEnum("""PAIN""")||

---

## Value ISO20022.Sese025002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese025002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese025002.PartyIdentification137Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Sese025002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Sese025002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese025002.PartyIdentification145Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese025002.NameAndAddress12||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,AnyBIC))|

---

## Value ISO20022.Sese025002.PartyIdentification147Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese025002.GenericIdentification84||XmlElement()||
|+|NmAndAdr|ISO20022.Sese025002.NameAndAddress12||XmlElement()||
|+|BICFI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validElement(NmAndAdr),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,NmAndAdr,BICFI))|

---

## Value ISO20022.Sese025002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentification157


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentification162


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification145Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentificationAndAccount177


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation4||XmlElement()||
|+|TaxAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|ComssnAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|ChrgsAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|CshAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(TaxAcct),validElement(ComssnAcct),validElement(ChrgsAcct),validElement(CshAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentificationAndAccount178


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation4||XmlElement()||
|+|TaxAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|ComssnAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|ChrgsAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|CshAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification147Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(TaxAcct),validElement(ComssnAcct),validElement(ChrgsAcct),validElement(CshAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentificationAndAccount181


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentificationAndAccount206


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese025002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese025002.SecuritiesAccount30||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentificationAndAccount208


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2}"""),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyIdentificationAndAccount209


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese025002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AltrnId|ISO20022.Sese025002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese025002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese025002.PartyTextInformation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RegnDtls""",RegnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese025002.PartyTextInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese025002.PlaceOfClearingIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese025002.PlaceOfTradeIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Sese025002.MarketIdentification90||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Enum ISO20022.Sese025002.PreConfirmation1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRSE|Int32||XmlEnum("""PRSE""")||
||PRCA|Int32||XmlEnum("""PRCA""")||

---

## Value ISO20022.Sese025002.Price11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Sese025002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Sese025002.YieldedOrValueType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Sese025002.Price3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Sese025002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Sese025002.YieldedOrValueType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Sese025002.PriceRateOrAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Value ISO20022.Sese025002.PriceType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indctv|ISO20022.Sese025002.Price3||XmlElement()||
|+|Mkt|ISO20022.Sese025002.Price3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indctv),validElement(Mkt),validChoice(Indctv,Mkt))|

---

## Enum ISO20022.Sese025002.PriceValueType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NEGA|Int32||XmlEnum("""NEGA""")||
||PREM|Int32||XmlEnum("""PREM""")||
||PARV|Int32||XmlEnum("""PARV""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Sese025002.PriceValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Sese025002.PriorityNumeric5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""Nmrc""",Nmrc,"""[0-9]{4}"""),validChoice(Prtry,Nmrc))|

---

## Value ISO20022.Sese025002.ProcessingPosition23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.ProcessingPosition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFO|Int32||XmlEnum("""INFO""")||

---

## Value ISO20022.Sese025002.Quantity54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Sese025002.OriginalAndCurrentQuantities4||XmlElement()||
|+|Qty|ISO20022.Sese025002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Sese025002.QuantityAndAccount108


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Sese025002.SafeKeepingPlace4||XmlElement()||
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Sese025002.QuantityBreakdown75>||XmlElement()||
|+|CshAcct|ISO20022.Sese025002.CashAccountIdentification6Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese025002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese025002.SecuritiesAccount30||XmlElement()||
|+|AcctOwnr|ISO20022.Sese025002.PartyIdentification156||XmlElement()||
|+|DnmtnChc|String||XmlElement()||
|+|RmngToBeSttldAmt|ISO20022.Sese025002.AmountAndDirection57||XmlElement()||
|+|PrevslySttldAmt|ISO20022.Sese025002.AmountAndDirection57||XmlElement()||
|+|RmngToBeSttldQty|ISO20022.Sese025002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|PrevslySttldQty|ISO20022.Sese025002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|SttldQty|ISO20022.Sese025002.Quantity54Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(CshAcct),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""DnmtnChc""",DnmtnChc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(RmngToBeSttldAmt),validElement(PrevslySttldAmt),validElement(RmngToBeSttldQty),validElement(PrevslySttldQty),validElement(SttldQty))|

---

## Value ISO20022.Sese025002.QuantityBreakdown75


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TpOfPric|ISO20022.Sese025002.TypeOfPrice32Choice||XmlElement()||
|+|LotPric|ISO20022.Sese025002.Price3||XmlElement()||
|+|LotDtTm|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
|+|SctiesSubBalTp|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|LotQty|ISO20022.Sese025002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|LotNb|ISO20022.Sese025002.GenericIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TpOfPric),validElement(LotPric),validElement(LotDtTm),validElement(SctiesSubBalTp),validElement(LotQty),validElement(LotNb))|

---

## Enum ISO20022.Sese025002.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Sese025002.Registration11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.Registration1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YREG|Int32||XmlEnum("""YREG""")||
||NREG|Int32||XmlEnum("""NREG""")||

---

## Value ISO20022.Sese025002.RegistrationParameters7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertNb|global::System.Collections.Generic.List<ISO20022.Sese025002.SecuritiesCertificate5>||XmlElement()||
|+|RegarAcct|String||XmlElement()||
|+|CertfctnDtTm|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
|+|CertfctnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CertNb""",CertNb),validElement(CertNb),validPattern("""RegarAcct""",RegarAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validElement(CertfctnDtTm),validPattern("""CertfctnId""",CertfctnId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese025002.Reporting2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DEFR|Int32||XmlEnum("""DEFR""")||
||REGU|Int32||XmlEnum("""REGU""")||
||STEX|Int32||XmlEnum("""STEX""")||

---

## Value ISO20022.Sese025002.Reporting9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.RepurchaseType24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.RepurchaseType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WTHD|Int32||XmlEnum("""WTHD""")||
||TOPU|Int32||XmlEnum("""TOPU""")||
||CADJ|Int32||XmlEnum("""CADJ""")||
||ROLP|Int32||XmlEnum("""ROLP""")||
||CALL|Int32||XmlEnum("""CALL""")||
||RATE|Int32||XmlEnum("""RATE""")||
||PADJ|Int32||XmlEnum("""PADJ""")||
||PAIR|Int32||XmlEnum("""PAIR""")||

---

## Value ISO20022.Sese025002.RestrictedFINActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese025002.RestrictedFINActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese025002.Restriction6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.SafeKeepingPlace4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|SfkpgPlcFrmt|ISO20022.Sese025002.SafekeepingPlaceFormat39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(SfkpgPlcFrmt))|

---

## Enum ISO20022.Sese025002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Sese025002.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Sese025002.SafekeepingPlaceFormat39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Sese025002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Sese025002.SafekeepingPlaceTypeAndText15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Sese025002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese025002.SafekeepingPlaceTypeAndText15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese025002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Sese025002.SecuritiesCertificate5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Nb""",Nb,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese025002.SecuritiesPaymentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||NILL|Int32||XmlEnum("""NILL""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Sese025002.SecuritiesPaymentStatus6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.SecuritiesRTGS5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Entity ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese025002.SupplementaryData1>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese025002.RegistrationParameters7||XmlElement()||
|#|OthrBizPties|ISO20022.Sese025002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese025002.OtherAmounts44||XmlElement()||
|#|SttldAmt|ISO20022.Sese025002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese025002.CashParties38||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese025002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese025002.SettlementParties105||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese025002.StandingSettlementInstruction19||XmlElement()||
|#|SttlmParams|ISO20022.Sese025002.SettlementDetails211||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese025002.QuantityAndAccount108||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese025002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese025002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese025002.SecuritiesTradeDetails128||XmlElement()||
|#|AddtlParams|ISO20022.Sese025002.AdditionalParameters31||XmlElement()||
|#|Lnkgs|ISO20022.Sese025002.Linkages50||XmlElement()||
|#|TxIdDtls|ISO20022.Sese025002.SettlementTypeAndIdentification28||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttldAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validElement(AddtlParams),validElement(Lnkgs),validElement(TxIdDtls))|

---

## Value ISO20022.Sese025002.SecuritiesTradeDetails128


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmInstrPrcgAddtlDtls|String||XmlElement()||
|+|FxAddtlDtls|String||XmlElement()||
|+|TpOfPric|ISO20022.Sese025002.TypeOfPrice32Choice||XmlElement()||
|+|TradOrgtrRole|ISO20022.Sese025002.TradeOriginator4Choice||XmlElement()||
|+|InvstrCpcty|ISO20022.Sese025002.InvestorCapacity5Choice||XmlElement()||
|+|TradTxCond|global::System.Collections.Generic.List<ISO20022.Sese025002.TradeTransactionCondition6Choice>||XmlElement()||
|+|Rptg|global::System.Collections.Generic.List<ISO20022.Sese025002.Reporting9Choice>||XmlElement()||
|+|OpngClsg|ISO20022.Sese025002.OpeningClosing4Choice||XmlElement()||
|+|NbOfDaysAcrd|Decimal||XmlElement()||
|+|DealPric|ISO20022.Sese025002.Price11||XmlElement()||
|+|FctvSttlmDt|ISO20022.Sese025002.SettlementDate22Choice||XmlElement()||
|+|SttlmDt|ISO20022.Sese025002.SettlementDate20Choice||XmlElement()||
|+|TradDt|ISO20022.Sese025002.TradeDate9Choice||XmlElement()||
|+|PlcOfClr|ISO20022.Sese025002.PlaceOfClearingIdentification2||XmlElement()||
|+|PlcOfTrad|ISO20022.Sese025002.PlaceOfTradeIdentification2||XmlElement()||
|+|CollTxId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TradId|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SttlmInstrPrcgAddtlDtls""",SttlmInstrPrcgAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validPattern("""FxAddtlDtls""",FxAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validElement(TpOfPric),validElement(TradOrgtrRole),validElement(InvstrCpcty),validList("""TradTxCond""",TradTxCond),validElement(TradTxCond),validList("""Rptg""",Rptg),validElement(Rptg),validElement(OpngClsg),validElement(DealPric),validElement(FctvSttlmDt),validElement(SttlmDt),validElement(TradDt),validElement(PlcOfClr),validElement(PlcOfTrad),validPattern("""CollTxId""",CollTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""TradId""",TradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52)"""))|

---

## Enum ISO20022.Sese025002.SecuritiesTransactionType25Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REBL|Int32||XmlEnum("""REBL""")||
||ETFT|Int32||XmlEnum("""ETFT""")||
||SWIT|Int32||XmlEnum("""SWIT""")||
||SWIF|Int32||XmlEnum("""SWIF""")||
||AUTO|Int32||XmlEnum("""AUTO""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CLAI|Int32||XmlEnum("""CLAI""")||
||TURN|Int32||XmlEnum("""TURN""")||
||TRVO|Int32||XmlEnum("""TRVO""")||
||TRPO|Int32||XmlEnum("""TRPO""")||
||TRAD|Int32||XmlEnum("""TRAD""")||
||TBAC|Int32||XmlEnum("""TBAC""")||
||SYND|Int32||XmlEnum("""SYND""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||SLRE|Int32||XmlEnum("""SLRE""")||
||SECL|Int32||XmlEnum("""SECL""")||
||SECB|Int32||XmlEnum("""SECB""")||
||SBRE|Int32||XmlEnum("""SBRE""")||
||SBBK|Int32||XmlEnum("""SBBK""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||RODE|Int32||XmlEnum("""RODE""")||
||REPU|Int32||XmlEnum("""REPU""")||
||RELE|Int32||XmlEnum("""RELE""")||
||REDM|Int32||XmlEnum("""REDM""")||
||REDI|Int32||XmlEnum("""REDI""")||
||REAL|Int32||XmlEnum("""REAL""")||
||PORT|Int32||XmlEnum("""PORT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PAIR|Int32||XmlEnum("""PAIR""")||
||OWNI|Int32||XmlEnum("""OWNI""")||
||OWNE|Int32||XmlEnum("""OWNE""")||
||NSYN|Int32||XmlEnum("""NSYN""")||
||NETT|Int32||XmlEnum("""NETT""")||
||MKUP|Int32||XmlEnum("""MKUP""")||
||MKDW|Int32||XmlEnum("""MKDW""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||INSP|Int32||XmlEnum("""INSP""")||
||FCTA|Int32||XmlEnum("""FCTA""")||
||CONV|Int32||XmlEnum("""CONV""")||
||COLO|Int32||XmlEnum("""COLO""")||
||COLI|Int32||XmlEnum("""COLI""")||
||CNCB|Int32||XmlEnum("""CNCB""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||BSBK|Int32||XmlEnum("""BSBK""")||

---

## Value ISO20022.Sese025002.SecuritiesTransactionType51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Sese025002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Sese025002.SettlementDate20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese025002.SettlementDateCode9Choice||XmlElement()||
|+|Dt|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese025002.SettlementDate22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Dt|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Enum ISO20022.Sese025002.SettlementDate4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WISS|Int32||XmlEnum("""WISS""")||

---

## Value ISO20022.Sese025002.SettlementDateCode9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.SettlementDetails211


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CshSubBalTp|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|SctiesSubBalTp|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|ElgblForColl|String||XmlElement()||
|+|LttrOfGrnt|ISO20022.Sese025002.LetterOfGuarantee5Choice||XmlElement()||
|+|AutomtcBrrwg|ISO20022.Sese025002.AutomaticBorrowing8Choice||XmlElement()||
|+|StmpDtyTaxBsis|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|TaxCpcty|ISO20022.Sese025002.TaxCapacityParty5Choice||XmlElement()||
|+|SttlmSysMtd|ISO20022.Sese025002.SettlementSystemMethod5Choice||XmlElement()||
|+|SttlgCpcty|ISO20022.Sese025002.SettlingCapacity8Choice||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese025002.SecuritiesRTGS5Choice||XmlElement()||
|+|LglRstrctns|ISO20022.Sese025002.Restriction6Choice||XmlElement()||
|+|RpTp|ISO20022.Sese025002.RepurchaseType24Choice||XmlElement()||
|+|Regn|ISO20022.Sese025002.Registration11Choice||XmlElement()||
|+|NetgElgblty|ISO20022.Sese025002.NettingEligibility5Choice||XmlElement()||
|+|MktClntSd|ISO20022.Sese025002.MarketClientSide7Choice||XmlElement()||
|+|XpsrTp|ISO20022.Sese025002.ExposureType24Choice||XmlElement()||
|+|CshClrSys|ISO20022.Sese025002.CashSettlementSystem5Choice||XmlElement()||
|+|CCPElgblty|ISO20022.Sese025002.CentralCounterPartyEligibility5Choice||XmlElement()||
|+|BlckTrad|ISO20022.Sese025002.BlockTrade5Choice||XmlElement()||
|+|BnfclOwnrsh|ISO20022.Sese025002.BeneficialOwnership5Choice||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Sese025002.SettlementTransactionCondition37Choice>||XmlElement()||
|+|SctiesTxTp|ISO20022.Sese025002.SecuritiesTransactionType51Choice||XmlElement()||
|+|Prty|ISO20022.Sese025002.PriorityNumeric5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshSubBalTp),validElement(SctiesSubBalTp),validElement(LttrOfGrnt),validElement(AutomtcBrrwg),validElement(StmpDtyTaxBsis),validElement(TaxCpcty),validElement(SttlmSysMtd),validElement(SttlgCpcty),validElement(SctiesRTGS),validElement(LglRstrctns),validElement(RpTp),validElement(Regn),validElement(NetgElgblty),validElement(MktClntSd),validElement(XpsrTp),validElement(CshClrSys),validElement(CCPElgblty),validElement(BlckTrad),validElement(BnfclOwnrsh),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond),validElement(SctiesTxTp),validElement(Prty))|

---

## Value ISO20022.Sese025002.SettlementParties105


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty4|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty3|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty2|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty1|ISO20022.Sese025002.PartyIdentificationAndAccount206||XmlElement()||
|+|Dpstry|ISO20022.Sese025002.PartyIdentification162||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Enum ISO20022.Sese025002.SettlementStandingInstructionDatabase1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VEND|Int32||XmlEnum("""VEND""")||
||BRKR|Int32||XmlEnum("""BRKR""")||
||INTE|Int32||XmlEnum("""INTE""")||

---

## Value ISO20022.Sese025002.SettlementStandingInstructionDatabase5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.SettlementSystemMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YSET|Int32||XmlEnum("""YSET""")||
||NSET|Int32||XmlEnum("""NSET""")||

---

## Value ISO20022.Sese025002.SettlementSystemMethod5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.SettlementTransactionCondition12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BPSS|Int32||XmlEnum("""BPSS""")||
||INTS|Int32||XmlEnum("""INTS""")||
||UNEX|Int32||XmlEnum("""UNEX""")||
||TRIP|Int32||XmlEnum("""TRIP""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||SPST|Int32||XmlEnum("""SPST""")||
||SPDL|Int32||XmlEnum("""SPDL""")||
||SHOR|Int32||XmlEnum("""SHOR""")||
||RESI|Int32||XmlEnum("""RESI""")||
||RPTO|Int32||XmlEnum("""RPTO""")||
||RHYP|Int32||XmlEnum("""RHYP""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||PENS|Int32||XmlEnum("""PENS""")||
||NACT|Int32||XmlEnum("""NACT""")||
||NOMC|Int32||XmlEnum("""NOMC""")||
||KNOC|Int32||XmlEnum("""KNOC""")||
||FRCL|Int32||XmlEnum("""FRCL""")||
||EXPI|Int32||XmlEnum("""EXPI""")||
||EXER|Int32||XmlEnum("""EXER""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DIRT|Int32||XmlEnum("""DIRT""")||
||DLWM|Int32||XmlEnum("""DLWM""")||
||CLEN|Int32||XmlEnum("""CLEN""")||
||BUTC|Int32||XmlEnum("""BUTC""")||
||ASGN|Int32||XmlEnum("""ASGN""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese025002.SettlementTransactionCondition37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Value ISO20022.Sese025002.SettlementTypeAndIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnEvtId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CmonId""",CmonId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CtrPtyMktInfrstrctrTxId""",CtrPtyMktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese025002.SettlingCapacity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RISP|Int32||XmlEnum("""RISP""")||
||SPRI|Int32||XmlEnum("""SPRI""")||
||CUST|Int32||XmlEnum("""CUST""")||
||SAGE|Int32||XmlEnum("""SAGE""")||

---

## Value ISO20022.Sese025002.SettlingCapacity8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.StandingSettlementInstruction19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrRcvgSttlmPties|ISO20022.Sese025002.SettlementParties105||XmlElement()||
|+|OthrDlvrgSttlmPties|ISO20022.Sese025002.SettlementParties105||XmlElement()||
|+|Vndr|ISO20022.Sese025002.PartyIdentification157||XmlElement()||
|+|CtrPty|ISO20022.Sese025002.Counterparty16Choice||XmlElement()||
|+|SttlmStgInstrDB|ISO20022.Sese025002.SettlementStandingInstructionDatabase5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrRcvgSttlmPties),validElement(OthrDlvrgSttlmPties),validElement(Vndr),validElement(CtrPty),validElement(SttlmStgInstrDB))|

---

## Value ISO20022.Sese025002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese025002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese025002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese025002.TaxCapacityParty5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.TaxLiability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGEN|Int32||XmlEnum("""AGEN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Value ISO20022.Sese025002.TradeDate9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese025002.TradeDateCode4Choice||XmlElement()||
|+|Dt|ISO20022.Sese025002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese025002.TradeDateCode4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.TradeOriginator4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.TradeTransactionCondition4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BCPD|Int32||XmlEnum("""BCPD""")||
||NMPR|Int32||XmlEnum("""NMPR""")||
||NEGO|Int32||XmlEnum("""NEGO""")||
||MAPR|Int32||XmlEnum("""MAPR""")||
||BCBN|Int32||XmlEnum("""BCBN""")||
||BCBL|Int32||XmlEnum("""BCBL""")||
||BCFD|Int32||XmlEnum("""BCFD""")||
||BCRP|Int32||XmlEnum("""BCRP""")||
||BCRO|Int32||XmlEnum("""BCRO""")||
||GTDL|Int32||XmlEnum("""GTDL""")||
||SPEX|Int32||XmlEnum("""SPEX""")||
||SPCU|Int32||XmlEnum("""SPCU""")||
||XWAR|Int32||XmlEnum("""XWAR""")||
||CWAR|Int32||XmlEnum("""CWAR""")||
||XRTS|Int32||XmlEnum("""XRTS""")||
||CRTS|Int32||XmlEnum("""CRTS""")||
||XDIV|Int32||XmlEnum("""XDIV""")||
||CDIV|Int32||XmlEnum("""CDIV""")||
||XCPN|Int32||XmlEnum("""XCPN""")||
||CCPN|Int32||XmlEnum("""CCPN""")||
||XBNS|Int32||XmlEnum("""XBNS""")||
||CBNS|Int32||XmlEnum("""CBNS""")||

---

## Value ISO20022.Sese025002.TradeTransactionCondition6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese025002.TypeOfIdentification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||DRLC|Int32||XmlEnum("""DRLC""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CHTY|Int32||XmlEnum("""CHTY""")||
||CCPT|Int32||XmlEnum("""CCPT""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## Enum ISO20022.Sese025002.TypeOfPrice14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AVER|Int32||XmlEnum("""AVER""")||

---

## Value ISO20022.Sese025002.TypeOfPrice32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese025002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese025002.YieldedOrValueType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValTp|String||XmlElement()||
|+|Yldd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(ValTp,Yldd))|

---

## Value ISO20022.Sese025002.YieldedOrValueType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValTp|String||XmlElement()||
|+|Yldd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(ValTp,Yldd))|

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

