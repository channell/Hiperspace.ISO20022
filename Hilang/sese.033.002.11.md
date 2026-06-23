# sese.033.002.11
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese033002.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese033002.AffirmationStatus1Code {
        NAFI = 
        AFFI = 
    }
    class ISO20022.Sese033002.AffirmationStatus9Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.AffirmationStatus9Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.AlternatePartyIdentification9 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Sese033002.IdentificationType44Choice
    }
    ISO20022.Sese033002.AlternatePartyIdentification9 *-- ISO20022.Sese033002.IdentificationType44Choice
    class ISO20022.Sese033002.AmountAndDirection44 {
        + FXDtls  : ISO20022.Sese033002.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese033002.AmountAndDirection44 *-- ISO20022.Sese033002.ForeignExchangeTerms23
    ISO20022.Sese033002.AmountAndDirection44 *-- ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese033002.AmountAndDirection44 *-- ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese033002.AmountAndDirection58 {
        + FXDtls  : ISO20022.Sese033002.ForeignExchangeTerms27
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese033002.AmountAndDirection58 *-- ISO20022.Sese033002.ForeignExchangeTerms27
    ISO20022.Sese033002.AmountAndDirection58 *-- ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese033002.AmountAndDirection58 *-- ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese033002.AmountAndDirection59 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese033002.AmountAndDirection59 *-- ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese033002.AmountAndDirection96 {
        + ValDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + FXDtls  : ISO20022.Sese033002.ForeignExchangeTerms27
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount
        + RsrchFeeInd  : String
        + BrkrgAmtInd  : String
        + StmpDtyInd  : String
        + AcrdIntrstInd  : String
    }
    ISO20022.Sese033002.AmountAndDirection96 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.AmountAndDirection96 *-- ISO20022.Sese033002.ForeignExchangeTerms27
    ISO20022.Sese033002.AmountAndDirection96 *-- ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese033002.AmountAndDirection96 *-- ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese033002.AutoBorrowing1Code {
        YBOR = 
        NBOR = 
        LAMI = 
    }
    class ISO20022.Sese033002.AutomaticBorrowing8Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.AutomaticBorrowing8Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.BeneficialOwnership5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.BeneficialOwnership5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Sese033002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese033002.BlockChainAddressWallet7 *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.BlockTrade1Code {
        BLCH = 
        BLPA = 
    }
    class ISO20022.Sese033002.BlockTrade5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.BlockTrade5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.CashAccountIdentification6Choice {
        + Prtry  : String
        + IBAN  : String
    }
    class ISO20022.Sese033002.CashParties38 {
        + Intrmy  : ISO20022.Sese033002.PartyIdentificationAndAccount178
        + CdtrAgt  : ISO20022.Sese033002.PartyIdentificationAndAccount178
        + Cdtr  : ISO20022.Sese033002.PartyIdentificationAndAccount177
        + DbtrAgt  : ISO20022.Sese033002.PartyIdentificationAndAccount178
        + Dbtr  : ISO20022.Sese033002.PartyIdentificationAndAccount177
    }
    ISO20022.Sese033002.CashParties38 *-- ISO20022.Sese033002.PartyIdentificationAndAccount178
    ISO20022.Sese033002.CashParties38 *-- ISO20022.Sese033002.PartyIdentificationAndAccount178
    ISO20022.Sese033002.CashParties38 *-- ISO20022.Sese033002.PartyIdentificationAndAccount177
    ISO20022.Sese033002.CashParties38 *-- ISO20022.Sese033002.PartyIdentificationAndAccount178
    ISO20022.Sese033002.CashParties38 *-- ISO20022.Sese033002.PartyIdentificationAndAccount177
    class ISO20022.Sese033002.CashSettlementSystem2Code {
        NETS = 
        GROS = 
    }
    class ISO20022.Sese033002.CashSettlementSystem5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.CashSettlementSystem5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.CentralCounterPartyEligibility5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.CentralCounterPartyEligibility5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.ClassificationType33Choice {
        + AltrnClssfctn  : ISO20022.Sese033002.GenericIdentification86
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Sese033002.ClassificationType33Choice *-- ISO20022.Sese033002.GenericIdentification86
    class ISO20022.Sese033002.Counterparty16Choice {
        + Buyr  : ISO20022.Sese033002.PartyIdentificationAndAccount206
        + Sellr  : ISO20022.Sese033002.PartyIdentificationAndAccount206
    }
    ISO20022.Sese033002.Counterparty16Choice *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    ISO20022.Sese033002.Counterparty16Choice *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    class ISO20022.Sese033002.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Sese033002.CurrencyToBuyOrSell1Choice {
        + CcyToSell  : String
        + CcyToBuy  : String
    }
    class ISO20022.Sese033002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Sese033002.DateCode32Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.DateCode32Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.DateType3Code {
        VARI = 
    }
    class ISO20022.Sese033002.DateType5Code {
        OPEN = 
    }
    class ISO20022.Sese033002.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Sese033002.DocumentNumber6Choice {
        + PrtryNb  : ISO20022.Sese033002.GenericIdentification86
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Sese033002.DocumentNumber6Choice *-- ISO20022.Sese033002.GenericIdentification86
    class ISO20022.Sese033002.Eligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Sese033002.EventFrequency3Code {
        WEEK = 
        SEMI = 
        QUTR = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Sese033002.FXStandingInstruction5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.FXStandingInstruction5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.FinancialInstrumentAttributes122 {
        + FinInstrmAttrAddtlDtls  : String
        + UndrlygFinInstrmId  : global::System.Collections.Generic.List~ISO20022.Sese033002.SecurityIdentification20~
        + CtrctSz  : ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
        + MinNmnlQty  : ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
        + StrkPric  : ISO20022.Sese033002.Price3
        + ConvsPric  : ISO20022.Sese033002.Price3
        + SbcptPric  : ISO20022.Sese033002.Price3
        + ExrcPric  : ISO20022.Sese033002.Price3
        + MktOrIndctvPric  : ISO20022.Sese033002.PriceType5Choice
        + PutblInd  : String
        + CllblInd  : String
        + VarblRateInd  : String
        + PoolNb  : ISO20022.Sese033002.GenericIdentification39
        + CpnAttchdNb  : ISO20022.Sese033002.Number23Choice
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
        + OptnTp  : ISO20022.Sese033002.OptionType7Choice
        + OptnStyle  : ISO20022.Sese033002.OptionStyle9Choice
        + ClssfctnTp  : ISO20022.Sese033002.ClassificationType33Choice
        + VarblRateChngFrqcy  : ISO20022.Sese033002.Frequency27Choice
        + PmtSts  : ISO20022.Sese033002.SecuritiesPaymentStatus6Choice
        + PmtFrqcy  : ISO20022.Sese033002.Frequency27Choice
        + RegnForm  : ISO20022.Sese033002.FormOfSecurity7Choice
        + DayCntBsis  : ISO20022.Sese033002.InterestComputationMethodFormat5Choice
        + PlcOfListg  : ISO20022.Sese033002.MarketIdentification4Choice
    }
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.SecurityIdentification20
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Price3
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Price3
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Price3
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Price3
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.PriceType5Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.GenericIdentification39
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Number23Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.OptionType7Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.OptionStyle9Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.ClassificationType33Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Frequency27Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.SecuritiesPaymentStatus6Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.Frequency27Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.FormOfSecurity7Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.InterestComputationMethodFormat5Choice
    ISO20022.Sese033002.FinancialInstrumentAttributes122 *-- ISO20022.Sese033002.MarketIdentification4Choice
    class ISO20022.Sese033002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Sese033002.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Sese033002.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Sese033002.ForeignExchangeTerms23 *-- ISO20022.Sese033002.ActiveCurrencyAndAmount
    class ISO20022.Sese033002.ForeignExchangeTerms27 {
        + RsltgAmt  : ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Sese033002.ForeignExchangeTerms27 *-- ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese033002.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Sese033002.FormOfSecurity7Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.FormOfSecurity7Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.Frequency27Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.Frequency27Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.GenericIdentification18 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Sese033002.GenericIdentification39 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese033002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese033002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese033002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Sese033002.GenericIdentification47
    }
    ISO20022.Sese033002.GenericIdentification85 *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese033002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Sese033002.IdentificationType44Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.IdentificationType44Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.InterestComputationMethod2Code {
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
    class ISO20022.Sese033002.InterestComputationMethodFormat5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.InterestComputationMethodFormat5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.InvestorCapacity5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.InvestorCapacity5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.LegalFramework1Code {
        FRAN = 
    }
    class ISO20022.Sese033002.LegalFramework4Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.LegalFramework4Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.Linkages65 {
        + RefOwnr  : ISO20022.Sese033002.PartyIdentification136Choice
        + LkdQty  : ISO20022.Sese033002.PairedOrTurnedQuantity6Choice
        + Ref  : ISO20022.Sese033002.References50Choice
        + MsgNb  : ISO20022.Sese033002.DocumentNumber6Choice
        + PrcgPos  : ISO20022.Sese033002.ProcessingPosition10Choice
    }
    ISO20022.Sese033002.Linkages65 *-- ISO20022.Sese033002.PartyIdentification136Choice
    ISO20022.Sese033002.Linkages65 *-- ISO20022.Sese033002.PairedOrTurnedQuantity6Choice
    ISO20022.Sese033002.Linkages65 *-- ISO20022.Sese033002.References50Choice
    ISO20022.Sese033002.Linkages65 *-- ISO20022.Sese033002.DocumentNumber6Choice
    ISO20022.Sese033002.Linkages65 *-- ISO20022.Sese033002.ProcessingPosition10Choice
    class ISO20022.Sese033002.MarketClientSide1Code {
        MAKT = 
        CLNT = 
    }
    class ISO20022.Sese033002.MarketClientSide7Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.MarketClientSide7Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.MarketIdentification2Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese033002.MarketIdentification4Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese033002.MarketIdentification90 {
        + Tp  : ISO20022.Sese033002.MarketType16Choice
        + Id  : ISO20022.Sese033002.MarketIdentification2Choice
    }
    ISO20022.Sese033002.MarketIdentification90 *-- ISO20022.Sese033002.MarketType16Choice
    ISO20022.Sese033002.MarketIdentification90 *-- ISO20022.Sese033002.MarketIdentification2Choice
    class ISO20022.Sese033002.MarketType16Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.MarketType16Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Sese033002.MatchingStatus1Code {
        NMAT = 
        MACH = 
    }
    class ISO20022.Sese033002.MatchingStatus28Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.MatchingStatus28Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.NameAndAddress12 {
        + Nm  : String
    }
    class ISO20022.Sese033002.NettingEligibility5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.NettingEligibility5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.Number23Choice {
        + Lng  : ISO20022.Sese033002.GenericIdentification18
        + Shrt  : String
    }
    ISO20022.Sese033002.Number23Choice *-- ISO20022.Sese033002.GenericIdentification18
    class ISO20022.Sese033002.NumberCount2Choice {
        + TtlNb  : ISO20022.Sese033002.TotalNumber2
        + CurInstrNb  : String
    }
    ISO20022.Sese033002.NumberCount2Choice *-- ISO20022.Sese033002.TotalNumber2
    class ISO20022.Sese033002.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Sese033002.OptionStyle9Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.OptionStyle9Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Sese033002.OptionType7Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.OptionType7Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.OriginalAndCurrentQuantities4 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Sese033002.OriginatorRole2Code {
        TAGT = 
        INVE = 
        MKTM = 
        RMKT = 
        MLTF = 
        SINT = 
    }
    class ISO20022.Sese033002.OtherAmounts43 {
        + RsrchFee  : ISO20022.Sese033002.AmountAndDirection44
        + AcrdCptlstnAmt  : ISO20022.Sese033002.AmountAndDirection58
        + CsmptnTax  : ISO20022.Sese033002.AmountAndDirection58
        + NetGnLoss  : ISO20022.Sese033002.AmountAndDirection58
        + WhldgTax  : ISO20022.Sese033002.AmountAndDirection58
        + ValAddedTax  : ISO20022.Sese033002.AmountAndDirection58
        + TxTax  : ISO20022.Sese033002.AmountAndDirection58
        + TrfTax  : ISO20022.Sese033002.AmountAndDirection58
        + StockXchgTax  : ISO20022.Sese033002.AmountAndDirection58
        + StmpDty  : ISO20022.Sese033002.AmountAndDirection58
        + SpclCncssn  : ISO20022.Sese033002.AmountAndDirection58
        + ShppgAmt  : ISO20022.Sese033002.AmountAndDirection58
        + RgltryAmt  : ISO20022.Sese033002.AmountAndDirection58
        + Othr  : ISO20022.Sese033002.AmountAndDirection58
        + Mrgn  : ISO20022.Sese033002.AmountAndDirection58
        + LclBrkrComssn  : ISO20022.Sese033002.AmountAndDirection58
        + LclTaxCtrySpcfc  : ISO20022.Sese033002.AmountAndDirection58
        + LclTax  : ISO20022.Sese033002.AmountAndDirection58
        + PmtLevyTax  : ISO20022.Sese033002.AmountAndDirection58
        + IsseDscntAllwnc  : ISO20022.Sese033002.AmountAndDirection58
        + ExctgBrkrAmt  : ISO20022.Sese033002.AmountAndDirection58
        + TradAmt  : ISO20022.Sese033002.AmountAndDirection58
        + CtryNtlFdrlTax  : ISO20022.Sese033002.AmountAndDirection58
        + ChrgsFees  : ISO20022.Sese033002.AmountAndDirection58
        + AcrdIntrstAmt  : ISO20022.Sese033002.AmountAndDirection58
    }
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection44
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    ISO20022.Sese033002.OtherAmounts43 *-- ISO20022.Sese033002.AmountAndDirection58
    class ISO20022.Sese033002.OtherIdentification2 {
        + Tp  : ISO20022.Sese033002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Sese033002.OtherIdentification2 *-- ISO20022.Sese033002.IdentificationSource4Choice
    class ISO20022.Sese033002.OtherParties44 {
        + Brkr  : ISO20022.Sese033002.PartyIdentificationAndAccount209
        + TrptyAgt  : ISO20022.Sese033002.PartyIdentificationAndAccount209
        + TradRgltr  : ISO20022.Sese033002.PartyIdentificationAndAccount181
        + StockXchg  : ISO20022.Sese033002.PartyIdentificationAndAccount181
        + QlfdFrgnIntrmy  : ISO20022.Sese033002.PartyIdentificationAndAccount209
        + Invstr  : global::System.Collections.Generic.List~ISO20022.Sese033002.PartyIdentificationAndAccount208~
    }
    ISO20022.Sese033002.OtherParties44 *-- ISO20022.Sese033002.PartyIdentificationAndAccount209
    ISO20022.Sese033002.OtherParties44 *-- ISO20022.Sese033002.PartyIdentificationAndAccount209
    ISO20022.Sese033002.OtherParties44 *-- ISO20022.Sese033002.PartyIdentificationAndAccount181
    ISO20022.Sese033002.OtherParties44 *-- ISO20022.Sese033002.PartyIdentificationAndAccount181
    ISO20022.Sese033002.OtherParties44 *-- ISO20022.Sese033002.PartyIdentificationAndAccount209
    ISO20022.Sese033002.OtherParties44 *-- ISO20022.Sese033002.PartyIdentificationAndAccount208
    class ISO20022.Sese033002.OwnershipLegalRestrictions1Code {
        RSTR = 
        NRST = 
        A144 = 
    }
    class ISO20022.Sese033002.PairedOrTurnedQuantity6Choice {
        + TrndQty  : ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
        + PairdOffQty  : ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Sese033002.PairedOrTurnedQuantity6Choice *-- ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese033002.PairedOrTurnedQuantity6Choice *-- ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    class ISO20022.Sese033002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Sese033002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese033002.PartyIdentification136Choice *-- ISO20022.Sese033002.GenericIdentification84
    class ISO20022.Sese033002.PartyIdentification137Choice {
        + NmAndAdr  : ISO20022.Sese033002.NameAndAddress12
        + PrtryId  : ISO20022.Sese033002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese033002.PartyIdentification137Choice *-- ISO20022.Sese033002.NameAndAddress12
    ISO20022.Sese033002.PartyIdentification137Choice *-- ISO20022.Sese033002.GenericIdentification84
    class ISO20022.Sese033002.PartyIdentification145Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese033002.NameAndAddress12
        + AnyBIC  : String
    }
    ISO20022.Sese033002.PartyIdentification145Choice *-- ISO20022.Sese033002.NameAndAddress12
    class ISO20022.Sese033002.PartyIdentification147Choice {
        + PrtryId  : ISO20022.Sese033002.GenericIdentification84
        + NmAndAdr  : ISO20022.Sese033002.NameAndAddress12
        + BICFI  : String
    }
    ISO20022.Sese033002.PartyIdentification147Choice *-- ISO20022.Sese033002.GenericIdentification84
    ISO20022.Sese033002.PartyIdentification147Choice *-- ISO20022.Sese033002.NameAndAddress12
    class ISO20022.Sese033002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification136Choice
    }
    ISO20022.Sese033002.PartyIdentification156 *-- ISO20022.Sese033002.PartyIdentification136Choice
    class ISO20022.Sese033002.PartyIdentification157 {
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification137Choice
    }
    ISO20022.Sese033002.PartyIdentification157 *-- ISO20022.Sese033002.PartyIdentification137Choice
    class ISO20022.Sese033002.PartyIdentification162 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification145Choice
    }
    ISO20022.Sese033002.PartyIdentification162 *-- ISO20022.Sese033002.PartyTextInformation3
    ISO20022.Sese033002.PartyIdentification162 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.PartyIdentification162 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentification162 *-- ISO20022.Sese033002.PartyIdentification145Choice
    class ISO20022.Sese033002.PartyIdentificationAndAccount177 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation4
        + TaxAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + ComssnAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + ChrgsAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + CshAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification137Choice
    }
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.PartyTextInformation4
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentificationAndAccount177 *-- ISO20022.Sese033002.PartyIdentification137Choice
    class ISO20022.Sese033002.PartyIdentificationAndAccount178 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation4
        + TaxAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + ComssnAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + ChrgsAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + CshAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification147Choice
    }
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.PartyTextInformation4
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentificationAndAccount178 *-- ISO20022.Sese033002.PartyIdentification147Choice
    class ISO20022.Sese033002.PartyIdentificationAndAccount181 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation3
        + PrcgId  : String
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification137Choice
    }
    ISO20022.Sese033002.PartyIdentificationAndAccount181 *-- ISO20022.Sese033002.PartyTextInformation3
    ISO20022.Sese033002.PartyIdentificationAndAccount181 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentificationAndAccount181 *-- ISO20022.Sese033002.PartyIdentification137Choice
    class ISO20022.Sese033002.PartyIdentificationAndAccount206 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese033002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese033002.SecuritiesAccount30
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification137Choice
    }
    ISO20022.Sese033002.PartyIdentificationAndAccount206 *-- ISO20022.Sese033002.PartyTextInformation3
    ISO20022.Sese033002.PartyIdentificationAndAccount206 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.PartyIdentificationAndAccount206 *-- ISO20022.Sese033002.BlockChainAddressWallet7
    ISO20022.Sese033002.PartyIdentificationAndAccount206 *-- ISO20022.Sese033002.SecuritiesAccount30
    ISO20022.Sese033002.PartyIdentificationAndAccount206 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentificationAndAccount206 *-- ISO20022.Sese033002.PartyIdentification137Choice
    class ISO20022.Sese033002.PartyIdentificationAndAccount208 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation3
        + PrcgId  : String
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + Ntlty  : String
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification137Choice
    }
    ISO20022.Sese033002.PartyIdentificationAndAccount208 *-- ISO20022.Sese033002.PartyTextInformation3
    ISO20022.Sese033002.PartyIdentificationAndAccount208 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentificationAndAccount208 *-- ISO20022.Sese033002.PartyIdentification137Choice
    class ISO20022.Sese033002.PartyIdentificationAndAccount209 {
        + AddtlInf  : ISO20022.Sese033002.PartyTextInformation3
        + PrcgId  : String
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + AltrnId  : ISO20022.Sese033002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese033002.PartyIdentification137Choice
    }
    ISO20022.Sese033002.PartyIdentificationAndAccount209 *-- ISO20022.Sese033002.PartyTextInformation3
    ISO20022.Sese033002.PartyIdentificationAndAccount209 *-- ISO20022.Sese033002.AlternatePartyIdentification9
    ISO20022.Sese033002.PartyIdentificationAndAccount209 *-- ISO20022.Sese033002.PartyIdentification137Choice
    class ISO20022.Sese033002.PartyTextInformation3 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese033002.PartyTextInformation4 {
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese033002.PlaceOfClearingIdentification2 {
        + LEI  : String
        + Id  : String
    }
    class ISO20022.Sese033002.PlaceOfTradeIdentification2 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Sese033002.MarketIdentification90
    }
    ISO20022.Sese033002.PlaceOfTradeIdentification2 *-- ISO20022.Sese033002.MarketIdentification90
    class ISO20022.Sese033002.Price11 {
        + Val  : ISO20022.Sese033002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Sese033002.YieldedOrValueType2Choice
    }
    ISO20022.Sese033002.Price11 *-- ISO20022.Sese033002.PriceRateOrAmount1Choice
    ISO20022.Sese033002.Price11 *-- ISO20022.Sese033002.YieldedOrValueType2Choice
    class ISO20022.Sese033002.Price3 {
        + Val  : ISO20022.Sese033002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Sese033002.YieldedOrValueType1Choice
    }
    ISO20022.Sese033002.Price3 *-- ISO20022.Sese033002.PriceRateOrAmount1Choice
    ISO20022.Sese033002.Price3 *-- ISO20022.Sese033002.YieldedOrValueType1Choice
    class ISO20022.Sese033002.PriceRateOrAmount1Choice {
        + Amt  : ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Sese033002.PriceRateOrAmount1Choice *-- ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Sese033002.PriceType5Choice {
        + Indctv  : ISO20022.Sese033002.Price3
        + Mkt  : ISO20022.Sese033002.Price3
    }
    ISO20022.Sese033002.PriceType5Choice *-- ISO20022.Sese033002.Price3
    ISO20022.Sese033002.PriceType5Choice *-- ISO20022.Sese033002.Price3
    class ISO20022.Sese033002.PriceValueType12Code {
        NEGA = 
        PREM = 
        PARV = 
        DISC = 
    }
    class ISO20022.Sese033002.PriceValueType1Code {
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Sese033002.PriorityNumeric5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Nmrc  : String
    }
    ISO20022.Sese033002.PriorityNumeric5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.ProcessingPosition10Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.ProcessingPosition10Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.ProcessingPosition3Code {
        INFO = 
        BEFO = 
        WITH = 
        AFTE = 
    }
    class ISO20022.Sese033002.Quantity54Choice {
        + OrgnlAndCurFace  : ISO20022.Sese033002.OriginalAndCurrentQuantities4
        + Qty  : ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Sese033002.Quantity54Choice *-- ISO20022.Sese033002.OriginalAndCurrentQuantities4
    ISO20022.Sese033002.Quantity54Choice *-- ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    class ISO20022.Sese033002.QuantityAndAccount104 {
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Sese033002.QuantityBreakdown69~
        + SfkpgPlc  : ISO20022.Sese033002.SafeKeepingPlace4
        + CshAcct  : ISO20022.Sese033002.CashAccountIdentification6Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese033002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese033002.SecuritiesAccount30
        + AcctOwnr  : ISO20022.Sese033002.PartyIdentification156
        + DnmtnChc  : String
        + SttlmQty  : ISO20022.Sese033002.Quantity54Choice
    }
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.QuantityBreakdown69
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.SafeKeepingPlace4
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.CashAccountIdentification6Choice
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.BlockChainAddressWallet7
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.SecuritiesAccount30
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.PartyIdentification156
    ISO20022.Sese033002.QuantityAndAccount104 *-- ISO20022.Sese033002.Quantity54Choice
    class ISO20022.Sese033002.QuantityBreakdown69 {
        + TpOfPric  : ISO20022.Sese033002.TypeOfPrice32Choice
        + LotPric  : ISO20022.Sese033002.Price3
        + LotDtTm  : ISO20022.Sese033002.DateAndDateTime2Choice
        + LotQty  : ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
        + LotNb  : ISO20022.Sese033002.GenericIdentification39
    }
    ISO20022.Sese033002.QuantityBreakdown69 *-- ISO20022.Sese033002.TypeOfPrice32Choice
    ISO20022.Sese033002.QuantityBreakdown69 *-- ISO20022.Sese033002.Price3
    ISO20022.Sese033002.QuantityBreakdown69 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.QuantityBreakdown69 *-- ISO20022.Sese033002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese033002.QuantityBreakdown69 *-- ISO20022.Sese033002.GenericIdentification39
    class ISO20022.Sese033002.Rate2 {
        + Rate  : Decimal
        + Sgn  : String
    }
    class ISO20022.Sese033002.RateName2 {
        + RateNm  : String
        + Issr  : String
    }
    class ISO20022.Sese033002.RateOrName2Choice {
        + RateNm  : ISO20022.Sese033002.RateName2
        + Rate  : ISO20022.Sese033002.Rate2
    }
    ISO20022.Sese033002.RateOrName2Choice *-- ISO20022.Sese033002.RateName2
    ISO20022.Sese033002.RateOrName2Choice *-- ISO20022.Sese033002.Rate2
    class ISO20022.Sese033002.RateType1Code {
        VARI = 
        FORF = 
        FIXE = 
    }
    class ISO20022.Sese033002.RateType67Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.RateType67Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.References50Choice {
        + OthrTxId  : String
        + PoolId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + IntraBalMvmntId  : String
        + IntraPosMvmntId  : String
        + SctiesSttlmTxId  : String
    }
    class ISO20022.Sese033002.Reporting2Code {
        DEFR = 
        REGU = 
        STEX = 
    }
    class ISO20022.Sese033002.Reporting9Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.Reporting9Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese033002.Restriction6Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.Restriction6Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.RevaluationIndicator4Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.RevaluationIndicator4Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SafeKeepingPlace4 {
        + LEI  : String
        + SfkpgPlcFrmt  : ISO20022.Sese033002.SafekeepingPlaceFormat39Choice
    }
    ISO20022.Sese033002.SafeKeepingPlace4 *-- ISO20022.Sese033002.SafekeepingPlaceFormat39Choice
    class ISO20022.Sese033002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Sese033002.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Sese033002.SafekeepingPlaceFormat39Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification85
        + TpAndId  : ISO20022.Sese033002.SafekeepingPlaceTypeAndIdentification1
        + Ctry  : String
        + Id  : ISO20022.Sese033002.SafekeepingPlaceTypeAndText15
    }
    ISO20022.Sese033002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese033002.GenericIdentification85
    ISO20022.Sese033002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese033002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Sese033002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese033002.SafekeepingPlaceTypeAndText15
    class ISO20022.Sese033002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese033002.SafekeepingPlaceTypeAndText15 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese033002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Sese033002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese033002.SecuritiesAccount30 *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese033002.SupplementaryData1~
        # OthrBizPties  : ISO20022.Sese033002.OtherParties44
        # OthrAmts  : ISO20022.Sese033002.OtherAmounts43
        # OpngSttlmAmt  : ISO20022.Sese033002.AmountAndDirection96
        # CshPties  : ISO20022.Sese033002.CashParties38
        # RcvgSttlmPties  : ISO20022.Sese033002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese033002.SettlementParties105
        # StgSttlmInstrDtls  : ISO20022.Sese033002.StandingSettlementInstruction19
        # SttlmParams  : ISO20022.Sese033002.SettlementDetails152
        # SctiesFincgDtls  : ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46
        # QtyAndAcctDtls  : ISO20022.Sese033002.QuantityAndAccount104
        # FinInstrmAttrbts  : ISO20022.Sese033002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese033002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese033002.SecuritiesTradeDetails125
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese033002.Linkages65~
        # NbCounts  : ISO20022.Sese033002.NumberCount2Choice
        # TxTpAndAddtlParams  : ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18
        # TxId  : String
    }
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SupplementaryData1
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.OtherParties44
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.OtherAmounts43
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.AmountAndDirection96
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.CashParties38
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SettlementParties105
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SettlementParties105
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.StandingSettlementInstruction19
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SettlementDetails152
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.QuantityAndAccount104
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.FinancialInstrumentAttributes122
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SecurityIdentification20
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SecuritiesTradeDetails125
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.Linkages65
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.NumberCount2Choice
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18
    class ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 {
        + ScndLegNrrtv  : String
        + TermntnTxAmt  : ISO20022.Sese033002.AmountAndDirection59
        + TermntnAmtPerPcOfColl  : ISO20022.Sese033002.AmountAndDirection59
        + PrmAmt  : ISO20022.Sese033002.AmountAndDirection59
        + FrftAmt  : ISO20022.Sese033002.AmountAndDirection59
        + AcrdIntrstAmt  : ISO20022.Sese033002.AmountAndDirection59
        + DealAmt  : ISO20022.Sese033002.AmountAndDirection59
        + TtlNbOfCollInstrs  : String
        + TxCallDely  : String
        + Sprd  : ISO20022.Sese033002.Rate2
        + PricgRate  : ISO20022.Sese033002.RateOrName2Choice
        + ChrgsRate  : ISO20022.Sese033002.Rate2
        + SctiesHrcut  : ISO20022.Sese033002.Rate2
        + StockLnMrgn  : ISO20022.Sese033002.Rate2
        + RpRate  : ISO20022.Sese033002.Rate2
        + VarblRateSpprt  : ISO20022.Sese033002.RateName2
        + IntrstPmt  : String
        + MtrtyDtMod  : String
        + IntrstCmptnMtd  : ISO20022.Sese033002.InterestComputationMethodFormat5Choice
        + LglFrmwk  : ISO20022.Sese033002.LegalFramework4Choice
        + Rvaltn  : ISO20022.Sese033002.RevaluationIndicator4Choice
        + RateTp  : ISO20022.Sese033002.RateType67Choice
        + ComssnClctnDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + EarlstCallBckDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + RateChngDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + TermntnDt  : ISO20022.Sese033002.TerminationDate7Choice
        + ClsgLegId  : String
        + SctiesFincgTradId  : String
    }
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.AmountAndDirection59
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.AmountAndDirection59
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.AmountAndDirection59
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.AmountAndDirection59
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.AmountAndDirection59
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.AmountAndDirection59
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.Rate2
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.RateOrName2Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.Rate2
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.Rate2
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.Rate2
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.Rate2
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.RateName2
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.InterestComputationMethodFormat5Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.LegalFramework4Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.RevaluationIndicator4Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.RateType67Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46 *-- ISO20022.Sese033002.TerminationDate7Choice
    class ISO20022.Sese033002.SecuritiesFinancingTransactionType2Code {
        SBBK = 
        BSBK = 
        SECL = 
        SECB = 
        RVPO = 
        REPU = 
    }
    class ISO20022.Sese033002.SecuritiesPaymentStatus1Code {
        PART = 
        NILL = 
        FULL = 
    }
    class ISO20022.Sese033002.SecuritiesPaymentStatus6Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.SecuritiesPaymentStatus6Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SecuritiesRTGS5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.SecuritiesRTGS5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SecuritiesTradeDetails125 {
        + FxAddtlDtls  : String
        + SttlmInstrPrcgAddtlDtls  : String
        + MtchgSts  : ISO20022.Sese033002.MatchingStatus28Choice
        + AffirmSts  : ISO20022.Sese033002.AffirmationStatus9Choice
        + CcyToBuyOrSell  : ISO20022.Sese033002.CurrencyToBuyOrSell1Choice
        + TradOrgtrRole  : ISO20022.Sese033002.TradeOriginator4Choice
        + InvstrCpcty  : ISO20022.Sese033002.InvestorCapacity5Choice
        + TradTxCond  : global::System.Collections.Generic.List~ISO20022.Sese033002.TradeTransactionCondition6Choice~
        + Rptg  : global::System.Collections.Generic.List~ISO20022.Sese033002.Reporting9Choice~
        + NbOfDaysAcrd  : Decimal
        + DealPric  : ISO20022.Sese033002.Price11
        + OpngSttlmDt  : ISO20022.Sese033002.DateAndDateTime2Choice
        + TradDt  : ISO20022.Sese033002.TradeDate9Choice
        + PlcOfClr  : ISO20022.Sese033002.PlaceOfClearingIdentification2
        + PlcOfTrad  : ISO20022.Sese033002.PlaceOfTradeIdentification2
    }
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.MatchingStatus28Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.AffirmationStatus9Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.CurrencyToBuyOrSell1Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.TradeOriginator4Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.InvestorCapacity5Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.TradeTransactionCondition6Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.Reporting9Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.Price11
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.DateAndDateTime2Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.TradeDate9Choice
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.PlaceOfClearingIdentification2
    ISO20022.Sese033002.SecuritiesTradeDetails125 *-- ISO20022.Sese033002.PlaceOfTradeIdentification2
    class ISO20022.Sese033002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Sese033002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Sese033002.SecurityIdentification20 *-- ISO20022.Sese033002.OtherIdentification2
    class ISO20022.Sese033002.SettlementDetails152 {
        + ElgblForColl  : String
        + PrtlSttlmInd  : String
        + AutomtcBrrwg  : ISO20022.Sese033002.AutomaticBorrowing8Choice
        + Trckg  : ISO20022.Sese033002.Tracking5Choice
        + CCPElgblty  : ISO20022.Sese033002.CentralCounterPartyEligibility5Choice
        + NetgElgblty  : ISO20022.Sese033002.NettingEligibility5Choice
        + SttlmSysMtd  : ISO20022.Sese033002.SettlementSystemMethod5Choice
        + LglRstrctns  : ISO20022.Sese033002.Restriction6Choice
        + BlckTrad  : ISO20022.Sese033002.BlockTrade5Choice
        + FxStgInstr  : ISO20022.Sese033002.FXStandingInstruction5Choice
        + MktClntSd  : ISO20022.Sese033002.MarketClientSide7Choice
        + TaxCpcty  : ISO20022.Sese033002.TaxCapacityParty5Choice
        + CshClrSys  : ISO20022.Sese033002.CashSettlementSystem5Choice
        + BnfclOwnrsh  : ISO20022.Sese033002.BeneficialOwnership5Choice
        + SctiesRTGS  : ISO20022.Sese033002.SecuritiesRTGS5Choice
        + StmpDtyTaxBsis  : ISO20022.Sese033002.GenericIdentification47
        + SttlgCpcty  : ISO20022.Sese033002.SettlingCapacity8Choice
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Sese033002.SettlementTransactionCondition22Choice~
        + Prty  : ISO20022.Sese033002.PriorityNumeric5Choice
        + HldInd  : String
    }
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.AutomaticBorrowing8Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.Tracking5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.CentralCounterPartyEligibility5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.NettingEligibility5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.SettlementSystemMethod5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.Restriction6Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.BlockTrade5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.FXStandingInstruction5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.MarketClientSide7Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.TaxCapacityParty5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.CashSettlementSystem5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.BeneficialOwnership5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.SecuritiesRTGS5Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.GenericIdentification47
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.SettlingCapacity8Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.SettlementTransactionCondition22Choice
    ISO20022.Sese033002.SettlementDetails152 *-- ISO20022.Sese033002.PriorityNumeric5Choice
    class ISO20022.Sese033002.SettlementParties105 {
        + Pty5  : ISO20022.Sese033002.PartyIdentificationAndAccount206
        + Pty4  : ISO20022.Sese033002.PartyIdentificationAndAccount206
        + Pty3  : ISO20022.Sese033002.PartyIdentificationAndAccount206
        + Pty2  : ISO20022.Sese033002.PartyIdentificationAndAccount206
        + Pty1  : ISO20022.Sese033002.PartyIdentificationAndAccount206
        + Dpstry  : ISO20022.Sese033002.PartyIdentification162
    }
    ISO20022.Sese033002.SettlementParties105 *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    ISO20022.Sese033002.SettlementParties105 *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    ISO20022.Sese033002.SettlementParties105 *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    ISO20022.Sese033002.SettlementParties105 *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    ISO20022.Sese033002.SettlementParties105 *-- ISO20022.Sese033002.PartyIdentificationAndAccount206
    ISO20022.Sese033002.SettlementParties105 *-- ISO20022.Sese033002.PartyIdentification162
    class ISO20022.Sese033002.SettlementStandingInstructionDatabase1Code {
        VEND = 
        BRKR = 
        INTE = 
    }
    class ISO20022.Sese033002.SettlementStandingInstructionDatabase5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.SettlementStandingInstructionDatabase5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SettlementSystemMethod1Code {
        YSET = 
        NSET = 
    }
    class ISO20022.Sese033002.SettlementSystemMethod5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.SettlementSystemMethod5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SettlementTransactionCondition22Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.SettlementTransactionCondition22Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese033002.SettlementTransactionCondition6Code {
        ADEA = 
        RHYP = 
        TRAN = 
        NOMC = 
        TRIP = 
        UNEX = 
        PENS = 
        EXPI = 
        SPST = 
        SPDL = 
        SHOR = 
        RESI = 
        PHYS = 
        KNOC = 
        FRCL = 
        EXER = 
        DRAW = 
        DLWM = 
        DIRT = 
        CLEN = 
        BUTC = 
        ASGN = 
    }
    class ISO20022.Sese033002.SettlingCapacity2Code {
        RISP = 
        SPRI = 
        CUST = 
        SAGE = 
    }
    class ISO20022.Sese033002.SettlingCapacity8Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.SettlingCapacity8Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.StandingSettlementInstruction19 {
        + OthrRcvgSttlmPties  : ISO20022.Sese033002.SettlementParties105
        + OthrDlvrgSttlmPties  : ISO20022.Sese033002.SettlementParties105
        + Vndr  : ISO20022.Sese033002.PartyIdentification157
        + CtrPty  : ISO20022.Sese033002.Counterparty16Choice
        + SttlmStgInstrDB  : ISO20022.Sese033002.SettlementStandingInstructionDatabase5Choice
    }
    ISO20022.Sese033002.StandingSettlementInstruction19 *-- ISO20022.Sese033002.SettlementParties105
    ISO20022.Sese033002.StandingSettlementInstruction19 *-- ISO20022.Sese033002.SettlementParties105
    ISO20022.Sese033002.StandingSettlementInstruction19 *-- ISO20022.Sese033002.PartyIdentification157
    ISO20022.Sese033002.StandingSettlementInstruction19 *-- ISO20022.Sese033002.Counterparty16Choice
    ISO20022.Sese033002.StandingSettlementInstruction19 *-- ISO20022.Sese033002.SettlementStandingInstructionDatabase5Choice
    class ISO20022.Sese033002.SupplementaryData1 {
        + Envlp  : ISO20022.Sese033002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese033002.SupplementaryData1 *-- ISO20022.Sese033002.SupplementaryDataEnvelope1
    class ISO20022.Sese033002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese033002.TaxCapacityParty5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.TaxCapacityParty5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.TaxLiability1Code {
        AGEN = 
        PRIN = 
    }
    class ISO20022.Sese033002.TerminationDate7Choice {
        + Cd  : ISO20022.Sese033002.DateCode32Choice
        + Dt  : ISO20022.Sese033002.DateAndDateTime2Choice
    }
    ISO20022.Sese033002.TerminationDate7Choice *-- ISO20022.Sese033002.DateCode32Choice
    ISO20022.Sese033002.TerminationDate7Choice *-- ISO20022.Sese033002.DateAndDateTime2Choice
    class ISO20022.Sese033002.TotalNumber2 {
        + TtlOfLkdInstrs  : String
        + CurInstrNb  : String
    }
    class ISO20022.Sese033002.Tracking5Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese033002.Tracking5Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.TradeDate9Choice {
        + DtCd  : ISO20022.Sese033002.TradeDateCode4Choice
        + Dt  : ISO20022.Sese033002.DateAndDateTime2Choice
    }
    ISO20022.Sese033002.TradeDate9Choice *-- ISO20022.Sese033002.TradeDateCode4Choice
    ISO20022.Sese033002.TradeDate9Choice *-- ISO20022.Sese033002.DateAndDateTime2Choice
    class ISO20022.Sese033002.TradeDateCode4Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.TradeDateCode4Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.TradeOriginator4Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.TradeOriginator4Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.TradeTransactionCondition4Code {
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
    class ISO20022.Sese033002.TradeTransactionCondition6Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.TradeTransactionCondition6Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18 {
        + RcncltnInd  : String
        + CmonId  : String
        + Pmt  : String
        + SctiesFincgTxTp  : String
    }
    class ISO20022.Sese033002.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Sese033002.TypeOfPrice14Code {
        AVER = 
    }
    class ISO20022.Sese033002.TypeOfPrice32Choice {
        + Prtry  : ISO20022.Sese033002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese033002.TypeOfPrice32Choice *-- ISO20022.Sese033002.GenericIdentification47
    class ISO20022.Sese033002.YieldedOrValueType1Choice {
        + ValTp  : String
        + Yldd  : String
    }
    class ISO20022.Sese033002.YieldedOrValueType2Choice {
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

## Value ISO20022.Sese033002.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Sese033002.AffirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NAFI|Int32||XmlEnum("""NAFI""")||
||AFFI|Int32||XmlEnum("""AFFI""")||

---

## Value ISO20022.Sese033002.AffirmationStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.AlternatePartyIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Sese033002.IdentificationType44Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AltrnId""",AltrnId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Sese033002.AmountAndDirection44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Sese033002.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese033002.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese033002.AmountAndDirection58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Sese033002.ForeignExchangeTerms27||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese033002.AmountAndDirection59


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Sese033002.AmountAndDirection96


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|FXDtls|ISO20022.Sese033002.ForeignExchangeTerms27||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|RsrchFeeInd|String||XmlElement()||
|+|BrkrgAmtInd|String||XmlElement()||
|+|StmpDtyInd|String||XmlElement()||
|+|AcrdIntrstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValDt),validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Enum ISO20022.Sese033002.AutoBorrowing1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YBOR|Int32||XmlEnum("""YBOR""")||
||NBOR|Int32||XmlEnum("""NBOR""")||
||LAMI|Int32||XmlEnum("""LAMI""")||

---

## Value ISO20022.Sese033002.AutomaticBorrowing8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.BeneficialOwnership5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Enum ISO20022.Sese033002.BlockTrade1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BLCH|Int32||XmlEnum("""BLCH""")||
||BLPA|Int32||XmlEnum("""BLPA""")||

---

## Value ISO20022.Sese033002.BlockTrade5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.CashAccountIdentification6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,34}"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,IBAN))|

---

## Value ISO20022.Sese033002.CashParties38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Intrmy|ISO20022.Sese033002.PartyIdentificationAndAccount178||XmlElement()||
|+|CdtrAgt|ISO20022.Sese033002.PartyIdentificationAndAccount178||XmlElement()||
|+|Cdtr|ISO20022.Sese033002.PartyIdentificationAndAccount177||XmlElement()||
|+|DbtrAgt|ISO20022.Sese033002.PartyIdentificationAndAccount178||XmlElement()||
|+|Dbtr|ISO20022.Sese033002.PartyIdentificationAndAccount177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Intrmy),validElement(CdtrAgt),validElement(Cdtr),validElement(DbtrAgt),validElement(Dbtr))|

---

## Enum ISO20022.Sese033002.CashSettlementSystem2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETS|Int32||XmlEnum("""NETS""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Value ISO20022.Sese033002.CashSettlementSystem5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.CentralCounterPartyEligibility5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.ClassificationType33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Sese033002.GenericIdentification86||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6}"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Value ISO20022.Sese033002.Counterparty16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Buyr|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
|+|Sellr|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Buyr),validElement(Sellr),validChoice(Buyr,Sellr))|

---

## Enum ISO20022.Sese033002.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Sese033002.CurrencyToBuyOrSell1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyToSell|String||XmlElement()||
|+|CcyToBuy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CcyToSell""",CcyToSell,"""[A-Z]{3,3}"""),validPattern("""CcyToBuy""",CcyToBuy,"""[A-Z]{3,3}"""),validChoice(CcyToSell,CcyToBuy))|

---

## Value ISO20022.Sese033002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Sese033002.DateCode32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.DateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Enum ISO20022.Sese033002.DateType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Sese033002.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Sese033002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesFincgInstr|ISO20022.Sese033002.SecuritiesFinancingInstruction002V11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesFincgInstr))|

---

## Value ISO20022.Sese033002.DocumentNumber6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Sese033002.GenericIdentification86||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Enum ISO20022.Sese033002.Eligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Enum ISO20022.Sese033002.EventFrequency3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Sese033002.FXStandingInstruction5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.FinancialInstrumentAttributes122


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmAttrAddtlDtls|String||XmlElement()||
|+|UndrlygFinInstrmId|global::System.Collections.Generic.List<ISO20022.Sese033002.SecurityIdentification20>||XmlElement()||
|+|CtrctSz|ISO20022.Sese033002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Sese033002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|StrkPric|ISO20022.Sese033002.Price3||XmlElement()||
|+|ConvsPric|ISO20022.Sese033002.Price3||XmlElement()||
|+|SbcptPric|ISO20022.Sese033002.Price3||XmlElement()||
|+|ExrcPric|ISO20022.Sese033002.Price3||XmlElement()||
|+|MktOrIndctvPric|ISO20022.Sese033002.PriceType5Choice||XmlElement()||
|+|PutblInd|String||XmlElement()||
|+|CllblInd|String||XmlElement()||
|+|VarblRateInd|String||XmlElement()||
|+|PoolNb|ISO20022.Sese033002.GenericIdentification39||XmlElement()||
|+|CpnAttchdNb|ISO20022.Sese033002.Number23Choice||XmlElement()||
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
|+|OptnTp|ISO20022.Sese033002.OptionType7Choice||XmlElement()||
|+|OptnStyle|ISO20022.Sese033002.OptionStyle9Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Sese033002.ClassificationType33Choice||XmlElement()||
|+|VarblRateChngFrqcy|ISO20022.Sese033002.Frequency27Choice||XmlElement()||
|+|PmtSts|ISO20022.Sese033002.SecuritiesPaymentStatus6Choice||XmlElement()||
|+|PmtFrqcy|ISO20022.Sese033002.Frequency27Choice||XmlElement()||
|+|RegnForm|ISO20022.Sese033002.FormOfSecurity7Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Sese033002.InterestComputationMethodFormat5Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Sese033002.MarketIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FinInstrmAttrAddtlDtls""",FinInstrmAttrAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validList("""UndrlygFinInstrmId""",UndrlygFinInstrmId),validElement(UndrlygFinInstrmId),validElement(CtrctSz),validElement(MinNmnlQty),validElement(StrkPric),validElement(ConvsPric),validElement(SbcptPric),validElement(ExrcPric),validElement(MktOrIndctvPric),validElement(PoolNb),validElement(CpnAttchdNb),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3}"""),validElement(OptnTp),validElement(OptnStyle),validElement(ClssfctnTp),validElement(VarblRateChngFrqcy),validElement(PmtSts),validElement(PmtFrqcy),validElement(RegnForm),validElement(DayCntBsis),validElement(PlcOfListg))|

---

## Value ISO20022.Sese033002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Sese033002.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Sese033002.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese033002.ForeignExchangeTerms27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Sese033002.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Sese033002.FormOfSecurity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.Frequency27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.GenericIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese033002.GenericIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""([^/]+/)+([^/]+)\|([^/]*)"""),validPattern("""Id""",Id,"""([^/]+/)+([^/]+)\|([^/]*)"""))|

---

## Value ISO20022.Sese033002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese033002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese033002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Sese033002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese033002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.IdentificationType44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.InterestComputationMethod2Code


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

## Value ISO20022.Sese033002.InterestComputationMethodFormat5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.InvestorCapacity5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.LegalFramework1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRAN|Int32||XmlEnum("""FRAN""")||

---

## Value ISO20022.Sese033002.LegalFramework4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.Linkages65


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RefOwnr|ISO20022.Sese033002.PartyIdentification136Choice||XmlElement()||
|+|LkdQty|ISO20022.Sese033002.PairedOrTurnedQuantity6Choice||XmlElement()||
|+|Ref|ISO20022.Sese033002.References50Choice||XmlElement()||
|+|MsgNb|ISO20022.Sese033002.DocumentNumber6Choice||XmlElement()||
|+|PrcgPos|ISO20022.Sese033002.ProcessingPosition10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefOwnr),validElement(LkdQty),validElement(Ref),validElement(MsgNb),validElement(PrcgPos))|

---

## Enum ISO20022.Sese033002.MarketClientSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MAKT|Int32||XmlEnum("""MAKT""")||
||CLNT|Int32||XmlEnum("""CLNT""")||

---

## Value ISO20022.Sese033002.MarketClientSide7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.MarketIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese033002.MarketIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese033002.MarketIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese033002.MarketType16Choice||XmlElement()||
|+|Id|ISO20022.Sese033002.MarketIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Sese033002.MarketType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Enum ISO20022.Sese033002.MatchingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NMAT|Int32||XmlEnum("""NMAT""")||
||MACH|Int32||XmlEnum("""MACH""")||

---

## Value ISO20022.Sese033002.MatchingStatus28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.NameAndAddress12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Sese033002.NettingEligibility5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.Number23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|ISO20022.Sese033002.GenericIdentification18||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lng),validPattern("""Shrt""",Shrt,"""[0-9]{3}"""),validChoice(Lng,Shrt))|

---

## Value ISO20022.Sese033002.NumberCount2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlNb|ISO20022.Sese033002.TotalNumber2||XmlElement()||
|+|CurInstrNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlNb),validPattern("""CurInstrNb""",CurInstrNb,"""[0-9]{1,6}"""),validChoice(TtlNb,CurInstrNb))|

---

## Enum ISO20022.Sese033002.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Value ISO20022.Sese033002.OptionStyle9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Sese033002.OptionType7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.OriginalAndCurrentQuantities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Sese033002.OriginatorRole2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAGT|Int32||XmlEnum("""TAGT""")||
||INVE|Int32||XmlEnum("""INVE""")||
||MKTM|Int32||XmlEnum("""MKTM""")||
||RMKT|Int32||XmlEnum("""RMKT""")||
||MLTF|Int32||XmlEnum("""MLTF""")||
||SINT|Int32||XmlEnum("""SINT""")||

---

## Value ISO20022.Sese033002.OtherAmounts43


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsrchFee|ISO20022.Sese033002.AmountAndDirection44||XmlElement()||
|+|AcrdCptlstnAmt|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|CsmptnTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|NetGnLoss|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|WhldgTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|ValAddedTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|TxTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|TrfTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|StockXchgTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|StmpDty|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|SpclCncssn|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|ShppgAmt|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|RgltryAmt|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|Othr|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|Mrgn|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|LclBrkrComssn|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|LclTaxCtrySpcfc|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|LclTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|PmtLevyTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|IsseDscntAllwnc|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|ExctgBrkrAmt|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|TradAmt|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|CtryNtlFdrlTax|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|ChrgsFees|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Sese033002.AmountAndDirection58||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsrchFee),validElement(AcrdCptlstnAmt),validElement(CsmptnTax),validElement(NetGnLoss),validElement(WhldgTax),validElement(ValAddedTax),validElement(TxTax),validElement(TrfTax),validElement(StockXchgTax),validElement(StmpDty),validElement(SpclCncssn),validElement(ShppgAmt),validElement(RgltryAmt),validElement(Othr),validElement(Mrgn),validElement(LclBrkrComssn),validElement(LclTaxCtrySpcfc),validElement(LclTax),validElement(PmtLevyTax),validElement(IsseDscntAllwnc),validElement(ExctgBrkrAmt),validElement(TradAmt),validElement(CtryNtlFdrlTax),validElement(ChrgsFees),validElement(AcrdIntrstAmt))|

---

## Value ISO20022.Sese033002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese033002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31}"""))|

---

## Value ISO20022.Sese033002.OtherParties44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brkr|ISO20022.Sese033002.PartyIdentificationAndAccount209||XmlElement()||
|+|TrptyAgt|ISO20022.Sese033002.PartyIdentificationAndAccount209||XmlElement()||
|+|TradRgltr|ISO20022.Sese033002.PartyIdentificationAndAccount181||XmlElement()||
|+|StockXchg|ISO20022.Sese033002.PartyIdentificationAndAccount181||XmlElement()||
|+|QlfdFrgnIntrmy|ISO20022.Sese033002.PartyIdentificationAndAccount209||XmlElement()||
|+|Invstr|global::System.Collections.Generic.List<ISO20022.Sese033002.PartyIdentificationAndAccount208>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Brkr),validElement(TrptyAgt),validElement(TradRgltr),validElement(StockXchg),validElement(QlfdFrgnIntrmy),validList("""Invstr""",Invstr),validElement(Invstr))|

---

## Enum ISO20022.Sese033002.OwnershipLegalRestrictions1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSTR|Int32||XmlEnum("""RSTR""")||
||NRST|Int32||XmlEnum("""NRST""")||
||A144|Int32||XmlEnum("""A144""")||

---

## Value ISO20022.Sese033002.PairedOrTurnedQuantity6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrndQty|ISO20022.Sese033002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|PairdOffQty|ISO20022.Sese033002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrndQty),validElement(PairdOffQty),validChoice(TrndQty,PairdOffQty))|

---

## Value ISO20022.Sese033002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese033002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese033002.PartyIdentification137Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Sese033002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Sese033002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese033002.PartyIdentification145Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese033002.NameAndAddress12||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,AnyBIC))|

---

## Value ISO20022.Sese033002.PartyIdentification147Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese033002.GenericIdentification84||XmlElement()||
|+|NmAndAdr|ISO20022.Sese033002.NameAndAddress12||XmlElement()||
|+|BICFI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validElement(NmAndAdr),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,NmAndAdr,BICFI))|

---

## Value ISO20022.Sese033002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentification157


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentification162


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification145Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentificationAndAccount177


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation4||XmlElement()||
|+|TaxAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|ComssnAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|ChrgsAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|CshAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(TaxAcct),validElement(ComssnAcct),validElement(ChrgsAcct),validElement(CshAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentificationAndAccount178


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation4||XmlElement()||
|+|TaxAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|ComssnAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|ChrgsAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|CshAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification147Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(TaxAcct),validElement(ComssnAcct),validElement(ChrgsAcct),validElement(CshAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentificationAndAccount181


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentificationAndAccount206


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese033002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese033002.SecuritiesAccount30||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentificationAndAccount208


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,2}"""),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyIdentificationAndAccount209


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese033002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AltrnId|ISO20022.Sese033002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese033002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese033002.PartyTextInformation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RegnDtls""",RegnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese033002.PartyTextInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese033002.PlaceOfClearingIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese033002.PlaceOfTradeIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Sese033002.MarketIdentification90||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Value ISO20022.Sese033002.Price11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Sese033002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Sese033002.YieldedOrValueType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Sese033002.Price3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Sese033002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Sese033002.YieldedOrValueType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Sese033002.PriceRateOrAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Value ISO20022.Sese033002.PriceType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indctv|ISO20022.Sese033002.Price3||XmlElement()||
|+|Mkt|ISO20022.Sese033002.Price3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indctv),validElement(Mkt),validChoice(Indctv,Mkt))|

---

## Enum ISO20022.Sese033002.PriceValueType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NEGA|Int32||XmlEnum("""NEGA""")||
||PREM|Int32||XmlEnum("""PREM""")||
||PARV|Int32||XmlEnum("""PARV""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Sese033002.PriceValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Sese033002.PriorityNumeric5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""Nmrc""",Nmrc,"""[0-9]{4}"""),validChoice(Prtry,Nmrc))|

---

## Value ISO20022.Sese033002.ProcessingPosition10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.ProcessingPosition3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFO|Int32||XmlEnum("""INFO""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||WITH|Int32||XmlEnum("""WITH""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Sese033002.Quantity54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Sese033002.OriginalAndCurrentQuantities4||XmlElement()||
|+|Qty|ISO20022.Sese033002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Sese033002.QuantityAndAccount104


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Sese033002.QuantityBreakdown69>||XmlElement()||
|+|SfkpgPlc|ISO20022.Sese033002.SafeKeepingPlace4||XmlElement()||
|+|CshAcct|ISO20022.Sese033002.CashAccountIdentification6Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese033002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese033002.SecuritiesAccount30||XmlElement()||
|+|AcctOwnr|ISO20022.Sese033002.PartyIdentification156||XmlElement()||
|+|DnmtnChc|String||XmlElement()||
|+|SttlmQty|ISO20022.Sese033002.Quantity54Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(SfkpgPlc),validElement(CshAcct),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""DnmtnChc""",DnmtnChc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(SttlmQty))|

---

## Value ISO20022.Sese033002.QuantityBreakdown69


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TpOfPric|ISO20022.Sese033002.TypeOfPrice32Choice||XmlElement()||
|+|LotPric|ISO20022.Sese033002.Price3||XmlElement()||
|+|LotDtTm|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|LotQty|ISO20022.Sese033002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|LotNb|ISO20022.Sese033002.GenericIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TpOfPric),validElement(LotPric),validElement(LotDtTm),validElement(LotQty),validElement(LotNb))|

---

## Value ISO20022.Sese033002.Rate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Sgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese033002.RateName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RateNm""",RateNm,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Issr""",Issr,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,8}"""))|

---

## Value ISO20022.Sese033002.RateOrName2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|ISO20022.Sese033002.RateName2||XmlElement()||
|+|Rate|ISO20022.Sese033002.Rate2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateNm),validElement(Rate),validChoice(RateNm,Rate))|

---

## Enum ISO20022.Sese033002.RateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FIXE|Int32||XmlEnum("""FIXE""")||

---

## Value ISO20022.Sese033002.RateType67Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.References50Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrTxId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|IntraBalMvmntId|String||XmlElement()||
|+|IntraPosMvmntId|String||XmlElement()||
|+|SctiesSttlmTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OthrTxId""",OthrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""IntraBalMvmntId""",IntraBalMvmntId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""IntraPosMvmntId""",IntraPosMvmntId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""SctiesSttlmTxId""",SctiesSttlmTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validChoice(OthrTxId,PoolId,MktInfrstrctrTxId,AcctSvcrTxId,IntraBalMvmntId,IntraPosMvmntId,SctiesSttlmTxId))|

---

## Enum ISO20022.Sese033002.Reporting2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DEFR|Int32||XmlEnum("""DEFR""")||
||REGU|Int32||XmlEnum("""REGU""")||
||STEX|Int32||XmlEnum("""STEX""")||

---

## Value ISO20022.Sese033002.Reporting9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.RestrictedFINActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese033002.RestrictedFINActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese033002.Restriction6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.RevaluationIndicator4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.SafeKeepingPlace4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|SfkpgPlcFrmt|ISO20022.Sese033002.SafekeepingPlaceFormat39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(SfkpgPlcFrmt))|

---

## Enum ISO20022.Sese033002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Sese033002.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Sese033002.SafekeepingPlaceFormat39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Sese033002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Sese033002.SafekeepingPlaceTypeAndText15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Sese033002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese033002.SafekeepingPlaceTypeAndText15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese033002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Entity ISO20022.Sese033002.SecuritiesFinancingInstruction002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese033002.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Sese033002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese033002.OtherAmounts43||XmlElement()||
|#|OpngSttlmAmt|ISO20022.Sese033002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese033002.CashParties38||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese033002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese033002.SettlementParties105||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese033002.StandingSettlementInstruction19||XmlElement()||
|#|SttlmParams|ISO20022.Sese033002.SettlementDetails152||XmlElement()||
|#|SctiesFincgDtls|ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese033002.QuantityAndAccount104||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese033002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese033002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese033002.SecuritiesTradeDetails125||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese033002.Linkages65>||XmlElement()||
|#|NbCounts|ISO20022.Sese033002.NumberCount2Choice||XmlElement()||
|#|TxTpAndAddtlParams|ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validElement(OthrAmts),validElement(OpngSttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(SctiesFincgDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validElement(TxTpAndAddtlParams),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ScndLegNrrtv|String||XmlElement()||
|+|TermntnTxAmt|ISO20022.Sese033002.AmountAndDirection59||XmlElement()||
|+|TermntnAmtPerPcOfColl|ISO20022.Sese033002.AmountAndDirection59||XmlElement()||
|+|PrmAmt|ISO20022.Sese033002.AmountAndDirection59||XmlElement()||
|+|FrftAmt|ISO20022.Sese033002.AmountAndDirection59||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Sese033002.AmountAndDirection59||XmlElement()||
|+|DealAmt|ISO20022.Sese033002.AmountAndDirection59||XmlElement()||
|+|TtlNbOfCollInstrs|String||XmlElement()||
|+|TxCallDely|String||XmlElement()||
|+|Sprd|ISO20022.Sese033002.Rate2||XmlElement()||
|+|PricgRate|ISO20022.Sese033002.RateOrName2Choice||XmlElement()||
|+|ChrgsRate|ISO20022.Sese033002.Rate2||XmlElement()||
|+|SctiesHrcut|ISO20022.Sese033002.Rate2||XmlElement()||
|+|StockLnMrgn|ISO20022.Sese033002.Rate2||XmlElement()||
|+|RpRate|ISO20022.Sese033002.Rate2||XmlElement()||
|+|VarblRateSpprt|ISO20022.Sese033002.RateName2||XmlElement()||
|+|IntrstPmt|String||XmlElement()||
|+|MtrtyDtMod|String||XmlElement()||
|+|IntrstCmptnMtd|ISO20022.Sese033002.InterestComputationMethodFormat5Choice||XmlElement()||
|+|LglFrmwk|ISO20022.Sese033002.LegalFramework4Choice||XmlElement()||
|+|Rvaltn|ISO20022.Sese033002.RevaluationIndicator4Choice||XmlElement()||
|+|RateTp|ISO20022.Sese033002.RateType67Choice||XmlElement()||
|+|ComssnClctnDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|EarlstCallBckDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|RateChngDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|TermntnDt|ISO20022.Sese033002.TerminationDate7Choice||XmlElement()||
|+|ClsgLegId|String||XmlElement()||
|+|SctiesFincgTradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ScndLegNrrtv""",ScndLegNrrtv,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validElement(TermntnTxAmt),validElement(TermntnAmtPerPcOfColl),validElement(PrmAmt),validElement(FrftAmt),validElement(AcrdIntrstAmt),validElement(DealAmt),validPattern("""TtlNbOfCollInstrs""",TtlNbOfCollInstrs,"""[0-9]{3)"""),validPattern("""TxCallDely""",TxCallDely,"""[0-9]{3)"""),validElement(Sprd),validElement(PricgRate),validElement(ChrgsRate),validElement(SctiesHrcut),validElement(StockLnMrgn),validElement(RpRate),validElement(VarblRateSpprt),validElement(IntrstCmptnMtd),validElement(LglFrmwk),validElement(Rvaltn),validElement(RateTp),validElement(ComssnClctnDt),validElement(EarlstCallBckDt),validElement(RateChngDt),validElement(TermntnDt),validPattern("""ClsgLegId""",ClsgLegId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""SctiesFincgTradId""",SctiesFincgTradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52)"""))|

---

## Enum ISO20022.Sese033002.SecuritiesFinancingTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SBBK|Int32||XmlEnum("""SBBK""")||
||BSBK|Int32||XmlEnum("""BSBK""")||
||SECL|Int32||XmlEnum("""SECL""")||
||SECB|Int32||XmlEnum("""SECB""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||REPU|Int32||XmlEnum("""REPU""")||

---

## Enum ISO20022.Sese033002.SecuritiesPaymentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||NILL|Int32||XmlEnum("""NILL""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Sese033002.SecuritiesPaymentStatus6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.SecuritiesRTGS5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.SecuritiesTradeDetails125


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FxAddtlDtls|String||XmlElement()||
|+|SttlmInstrPrcgAddtlDtls|String||XmlElement()||
|+|MtchgSts|ISO20022.Sese033002.MatchingStatus28Choice||XmlElement()||
|+|AffirmSts|ISO20022.Sese033002.AffirmationStatus9Choice||XmlElement()||
|+|CcyToBuyOrSell|ISO20022.Sese033002.CurrencyToBuyOrSell1Choice||XmlElement()||
|+|TradOrgtrRole|ISO20022.Sese033002.TradeOriginator4Choice||XmlElement()||
|+|InvstrCpcty|ISO20022.Sese033002.InvestorCapacity5Choice||XmlElement()||
|+|TradTxCond|global::System.Collections.Generic.List<ISO20022.Sese033002.TradeTransactionCondition6Choice>||XmlElement()||
|+|Rptg|global::System.Collections.Generic.List<ISO20022.Sese033002.Reporting9Choice>||XmlElement()||
|+|NbOfDaysAcrd|Decimal||XmlElement()||
|+|DealPric|ISO20022.Sese033002.Price11||XmlElement()||
|+|OpngSttlmDt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
|+|TradDt|ISO20022.Sese033002.TradeDate9Choice||XmlElement()||
|+|PlcOfClr|ISO20022.Sese033002.PlaceOfClearingIdentification2||XmlElement()||
|+|PlcOfTrad|ISO20022.Sese033002.PlaceOfTradeIdentification2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FxAddtlDtls""",FxAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validPattern("""SttlmInstrPrcgAddtlDtls""",SttlmInstrPrcgAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validElement(MtchgSts),validElement(AffirmSts),validElement(CcyToBuyOrSell),validElement(TradOrgtrRole),validElement(InvstrCpcty),validList("""TradTxCond""",TradTxCond),validElement(TradTxCond),validList("""Rptg""",Rptg),validElement(Rptg),validElement(DealPric),validElement(OpngSttlmDt),validElement(TradDt),validElement(PlcOfClr),validElement(PlcOfTrad))|

---

## Value ISO20022.Sese033002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Sese033002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Sese033002.SettlementDetails152


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElgblForColl|String||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|AutomtcBrrwg|ISO20022.Sese033002.AutomaticBorrowing8Choice||XmlElement()||
|+|Trckg|ISO20022.Sese033002.Tracking5Choice||XmlElement()||
|+|CCPElgblty|ISO20022.Sese033002.CentralCounterPartyEligibility5Choice||XmlElement()||
|+|NetgElgblty|ISO20022.Sese033002.NettingEligibility5Choice||XmlElement()||
|+|SttlmSysMtd|ISO20022.Sese033002.SettlementSystemMethod5Choice||XmlElement()||
|+|LglRstrctns|ISO20022.Sese033002.Restriction6Choice||XmlElement()||
|+|BlckTrad|ISO20022.Sese033002.BlockTrade5Choice||XmlElement()||
|+|FxStgInstr|ISO20022.Sese033002.FXStandingInstruction5Choice||XmlElement()||
|+|MktClntSd|ISO20022.Sese033002.MarketClientSide7Choice||XmlElement()||
|+|TaxCpcty|ISO20022.Sese033002.TaxCapacityParty5Choice||XmlElement()||
|+|CshClrSys|ISO20022.Sese033002.CashSettlementSystem5Choice||XmlElement()||
|+|BnfclOwnrsh|ISO20022.Sese033002.BeneficialOwnership5Choice||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese033002.SecuritiesRTGS5Choice||XmlElement()||
|+|StmpDtyTaxBsis|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|SttlgCpcty|ISO20022.Sese033002.SettlingCapacity8Choice||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Sese033002.SettlementTransactionCondition22Choice>||XmlElement()||
|+|Prty|ISO20022.Sese033002.PriorityNumeric5Choice||XmlElement()||
|+|HldInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AutomtcBrrwg),validElement(Trckg),validElement(CCPElgblty),validElement(NetgElgblty),validElement(SttlmSysMtd),validElement(LglRstrctns),validElement(BlckTrad),validElement(FxStgInstr),validElement(MktClntSd),validElement(TaxCpcty),validElement(CshClrSys),validElement(BnfclOwnrsh),validElement(SctiesRTGS),validElement(StmpDtyTaxBsis),validElement(SttlgCpcty),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond),validElement(Prty))|

---

## Value ISO20022.Sese033002.SettlementParties105


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty4|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty3|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty2|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty1|ISO20022.Sese033002.PartyIdentificationAndAccount206||XmlElement()||
|+|Dpstry|ISO20022.Sese033002.PartyIdentification162||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Enum ISO20022.Sese033002.SettlementStandingInstructionDatabase1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VEND|Int32||XmlEnum("""VEND""")||
||BRKR|Int32||XmlEnum("""BRKR""")||
||INTE|Int32||XmlEnum("""INTE""")||

---

## Value ISO20022.Sese033002.SettlementStandingInstructionDatabase5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.SettlementSystemMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YSET|Int32||XmlEnum("""YSET""")||
||NSET|Int32||XmlEnum("""NSET""")||

---

## Value ISO20022.Sese033002.SettlementSystemMethod5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.SettlementTransactionCondition22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Enum ISO20022.Sese033002.SettlementTransactionCondition6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADEA|Int32||XmlEnum("""ADEA""")||
||RHYP|Int32||XmlEnum("""RHYP""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||NOMC|Int32||XmlEnum("""NOMC""")||
||TRIP|Int32||XmlEnum("""TRIP""")||
||UNEX|Int32||XmlEnum("""UNEX""")||
||PENS|Int32||XmlEnum("""PENS""")||
||EXPI|Int32||XmlEnum("""EXPI""")||
||SPST|Int32||XmlEnum("""SPST""")||
||SPDL|Int32||XmlEnum("""SPDL""")||
||SHOR|Int32||XmlEnum("""SHOR""")||
||RESI|Int32||XmlEnum("""RESI""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||KNOC|Int32||XmlEnum("""KNOC""")||
||FRCL|Int32||XmlEnum("""FRCL""")||
||EXER|Int32||XmlEnum("""EXER""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DLWM|Int32||XmlEnum("""DLWM""")||
||DIRT|Int32||XmlEnum("""DIRT""")||
||CLEN|Int32||XmlEnum("""CLEN""")||
||BUTC|Int32||XmlEnum("""BUTC""")||
||ASGN|Int32||XmlEnum("""ASGN""")||

---

## Enum ISO20022.Sese033002.SettlingCapacity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RISP|Int32||XmlEnum("""RISP""")||
||SPRI|Int32||XmlEnum("""SPRI""")||
||CUST|Int32||XmlEnum("""CUST""")||
||SAGE|Int32||XmlEnum("""SAGE""")||

---

## Value ISO20022.Sese033002.SettlingCapacity8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.StandingSettlementInstruction19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrRcvgSttlmPties|ISO20022.Sese033002.SettlementParties105||XmlElement()||
|+|OthrDlvrgSttlmPties|ISO20022.Sese033002.SettlementParties105||XmlElement()||
|+|Vndr|ISO20022.Sese033002.PartyIdentification157||XmlElement()||
|+|CtrPty|ISO20022.Sese033002.Counterparty16Choice||XmlElement()||
|+|SttlmStgInstrDB|ISO20022.Sese033002.SettlementStandingInstructionDatabase5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrRcvgSttlmPties),validElement(OthrDlvrgSttlmPties),validElement(Vndr),validElement(CtrPty),validElement(SttlmStgInstrDB))|

---

## Value ISO20022.Sese033002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese033002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese033002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese033002.TaxCapacityParty5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.TaxLiability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGEN|Int32||XmlEnum("""AGEN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Value ISO20022.Sese033002.TerminationDate7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Sese033002.DateCode32Choice||XmlElement()||
|+|Dt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Sese033002.TotalNumber2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlOfLkdInstrs|String||XmlElement()||
|+|CurInstrNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TtlOfLkdInstrs""",TtlOfLkdInstrs,"""[0-9]{1,6)"""),validPattern("""CurInstrNb""",CurInstrNb,"""[0-9]{1,6)"""))|

---

## Value ISO20022.Sese033002.Tracking5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese033002.TradeDate9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese033002.TradeDateCode4Choice||XmlElement()||
|+|Dt|ISO20022.Sese033002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese033002.TradeDateCode4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.TradeOriginator4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese033002.TradeTransactionCondition4Code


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

## Value ISO20022.Sese033002.TradeTransactionCondition6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcncltnInd|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|SctiesFincgTxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CmonId""",CmonId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese033002.TypeOfIdentification1Code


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

## Enum ISO20022.Sese033002.TypeOfPrice14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AVER|Int32||XmlEnum("""AVER""")||

---

## Value ISO20022.Sese033002.TypeOfPrice32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese033002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese033002.YieldedOrValueType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValTp|String||XmlElement()||
|+|Yldd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(ValTp,Yldd))|

---

## Value ISO20022.Sese033002.YieldedOrValueType2Choice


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

