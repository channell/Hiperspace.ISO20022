# sese.028.002.10
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese028002.AlternatePartyIdentification9 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Sese028002.IdentificationType44Choice
    }
    ISO20022.Sese028002.AlternatePartyIdentification9 *-- ISO20022.Sese028002.IdentificationType44Choice
    class ISO20022.Sese028002.AmountAndDirection59 {
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese028002.AmountAndDirection59 *-- ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese028002.AmountAndDirection72 {
        + FXDtls  : ISO20022.Sese028002.ForeignExchangeTerms27
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Sese028002.AmountAndDirection72 *-- ISO20022.Sese028002.ForeignExchangeTerms27
    ISO20022.Sese028002.AmountAndDirection72 *-- ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Sese028002.AmountAndDirection92 {
        + ValDt  : ISO20022.Sese028002.DateAndDateTime2Choice
        + FXDtls  : ISO20022.Sese028002.ForeignExchangeTerms27
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount
    }
    ISO20022.Sese028002.AmountAndDirection92 *-- ISO20022.Sese028002.DateAndDateTime2Choice
    ISO20022.Sese028002.AmountAndDirection92 *-- ISO20022.Sese028002.ForeignExchangeTerms27
    ISO20022.Sese028002.AmountAndDirection92 *-- ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Sese028002.AmountAndDirection92 *-- ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese028002.BeneficialOwnership5Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese028002.BeneficialOwnership5Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Sese028002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese028002.BlockChainAddressWallet7 *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.CashAccountIdentification6Choice {
        + Prtry  : String
        + IBAN  : String
    }
    class ISO20022.Sese028002.CashParties40 {
        + CdtrAgt  : ISO20022.Sese028002.PartyIdentificationAndAccount178
        + Cdtr  : ISO20022.Sese028002.PartyIdentificationAndAccount177
        + DbtrAgt  : ISO20022.Sese028002.PartyIdentificationAndAccount178
        + Dbtr  : ISO20022.Sese028002.PartyIdentificationAndAccount177
    }
    ISO20022.Sese028002.CashParties40 *-- ISO20022.Sese028002.PartyIdentificationAndAccount178
    ISO20022.Sese028002.CashParties40 *-- ISO20022.Sese028002.PartyIdentificationAndAccount177
    ISO20022.Sese028002.CashParties40 *-- ISO20022.Sese028002.PartyIdentificationAndAccount178
    ISO20022.Sese028002.CashParties40 *-- ISO20022.Sese028002.PartyIdentificationAndAccount177
    class ISO20022.Sese028002.CashSettlementSystem2Code {
        NETS = 
        GROS = 
    }
    class ISO20022.Sese028002.CashSettlementSystem5Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.CashSettlementSystem5Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.ClassificationType33Choice {
        + AltrnClssfctn  : ISO20022.Sese028002.GenericIdentification86
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Sese028002.ClassificationType33Choice *-- ISO20022.Sese028002.GenericIdentification86
    class ISO20022.Sese028002.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Sese028002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Sese028002.DateCode32Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.DateCode32Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.DateType3Code {
        VARI = 
    }
    class ISO20022.Sese028002.DateType5Code {
        OPEN = 
    }
    class ISO20022.Sese028002.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Sese028002.EventFrequency3Code {
        WEEK = 
        SEMI = 
        QUTR = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Sese028002.FinancialInstrumentAttributes122 {
        + FinInstrmAttrAddtlDtls  : String
        + UndrlygFinInstrmId  : global::System.Collections.Generic.List~ISO20022.Sese028002.SecurityIdentification20~
        + CtrctSz  : ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
        + MinNmnlQty  : ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
        + StrkPric  : ISO20022.Sese028002.Price3
        + ConvsPric  : ISO20022.Sese028002.Price3
        + SbcptPric  : ISO20022.Sese028002.Price3
        + ExrcPric  : ISO20022.Sese028002.Price3
        + MktOrIndctvPric  : ISO20022.Sese028002.PriceType5Choice
        + PutblInd  : String
        + CllblInd  : String
        + VarblRateInd  : String
        + PoolNb  : ISO20022.Sese028002.GenericIdentification39
        + CpnAttchdNb  : ISO20022.Sese028002.Number23Choice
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
        + OptnTp  : ISO20022.Sese028002.OptionType7Choice
        + OptnStyle  : ISO20022.Sese028002.OptionStyle9Choice
        + ClssfctnTp  : ISO20022.Sese028002.ClassificationType33Choice
        + VarblRateChngFrqcy  : ISO20022.Sese028002.Frequency27Choice
        + PmtSts  : ISO20022.Sese028002.SecuritiesPaymentStatus6Choice
        + PmtFrqcy  : ISO20022.Sese028002.Frequency27Choice
        + RegnForm  : ISO20022.Sese028002.FormOfSecurity7Choice
        + DayCntBsis  : ISO20022.Sese028002.InterestComputationMethodFormat5Choice
        + PlcOfListg  : ISO20022.Sese028002.MarketIdentification4Choice
    }
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.SecurityIdentification20
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Price3
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Price3
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Price3
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Price3
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.PriceType5Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.GenericIdentification39
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Number23Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.OptionType7Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.OptionStyle9Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.ClassificationType33Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Frequency27Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.SecuritiesPaymentStatus6Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.Frequency27Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.FormOfSecurity7Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.InterestComputationMethodFormat5Choice
    ISO20022.Sese028002.FinancialInstrumentAttributes122 *-- ISO20022.Sese028002.MarketIdentification4Choice
    class ISO20022.Sese028002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Sese028002.ForeignExchangeTerms27 {
        + RsltgAmt  : ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Sese028002.ForeignExchangeTerms27 *-- ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount
    class ISO20022.Sese028002.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Sese028002.FormOfSecurity7Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.FormOfSecurity7Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.Frequency27Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.Frequency27Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.GenericIdentification18 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Sese028002.GenericIdentification39 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese028002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese028002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese028002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Sese028002.GenericIdentification47
    }
    ISO20022.Sese028002.GenericIdentification85 *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese028002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Sese028002.IdentificationType44Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.IdentificationType44Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.InterestComputationMethod2Code {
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
    class ISO20022.Sese028002.InterestComputationMethodFormat5Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.InterestComputationMethodFormat5Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.LegalFramework1Code {
        FRAN = 
    }
    class ISO20022.Sese028002.LegalFramework4Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.LegalFramework4Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.MarketClientSide1Code {
        MAKT = 
        CLNT = 
    }
    class ISO20022.Sese028002.MarketClientSide7Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.MarketClientSide7Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.MarketIdentification2Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese028002.MarketIdentification4Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Sese028002.MarketIdentification90 {
        + Tp  : ISO20022.Sese028002.MarketType16Choice
        + Id  : ISO20022.Sese028002.MarketIdentification2Choice
    }
    ISO20022.Sese028002.MarketIdentification90 *-- ISO20022.Sese028002.MarketType16Choice
    ISO20022.Sese028002.MarketIdentification90 *-- ISO20022.Sese028002.MarketIdentification2Choice
    class ISO20022.Sese028002.MarketType16Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.MarketType16Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Sese028002.NameAndAddress12 {
        + Nm  : String
    }
    class ISO20022.Sese028002.Number23Choice {
        + Lng  : ISO20022.Sese028002.GenericIdentification18
        + Shrt  : String
    }
    ISO20022.Sese028002.Number23Choice *-- ISO20022.Sese028002.GenericIdentification18
    class ISO20022.Sese028002.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Sese028002.OptionStyle9Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.OptionStyle9Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Sese028002.OptionType7Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.OptionType7Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.OtherAmounts36 {
        + CsmptnTax  : ISO20022.Sese028002.AmountAndDirection72
        + WhldgTax  : ISO20022.Sese028002.AmountAndDirection72
        + TxTax  : ISO20022.Sese028002.AmountAndDirection72
        + StmpDty  : ISO20022.Sese028002.AmountAndDirection72
        + Othr  : ISO20022.Sese028002.AmountAndDirection72
        + LclBrkrComssn  : ISO20022.Sese028002.AmountAndDirection72
        + LclTax  : ISO20022.Sese028002.AmountAndDirection72
        + ExctgBrkrAmt  : ISO20022.Sese028002.AmountAndDirection72
        + TradAmt  : ISO20022.Sese028002.AmountAndDirection72
        + ChrgsFees  : ISO20022.Sese028002.AmountAndDirection72
        + AcrdIntrstAmt  : ISO20022.Sese028002.AmountAndDirection72
    }
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    ISO20022.Sese028002.OtherAmounts36 *-- ISO20022.Sese028002.AmountAndDirection72
    class ISO20022.Sese028002.OtherIdentification2 {
        + Tp  : ISO20022.Sese028002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Sese028002.OtherIdentification2 *-- ISO20022.Sese028002.IdentificationSource4Choice
    class ISO20022.Sese028002.OtherParties37 {
        + TrptyAgt  : ISO20022.Sese028002.PartyIdentification157
        + TradRgltr  : ISO20022.Sese028002.PartyIdentification157
        + StockXchg  : ISO20022.Sese028002.PartyIdentification157
        + QlfdFrgnIntrmy  : ISO20022.Sese028002.PartyIdentification157
        + Invstr  : ISO20022.Sese028002.PartyIdentification170
    }
    ISO20022.Sese028002.OtherParties37 *-- ISO20022.Sese028002.PartyIdentification157
    ISO20022.Sese028002.OtherParties37 *-- ISO20022.Sese028002.PartyIdentification157
    ISO20022.Sese028002.OtherParties37 *-- ISO20022.Sese028002.PartyIdentification157
    ISO20022.Sese028002.OtherParties37 *-- ISO20022.Sese028002.PartyIdentification157
    ISO20022.Sese028002.OtherParties37 *-- ISO20022.Sese028002.PartyIdentification170
    class ISO20022.Sese028002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Sese028002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese028002.PartyIdentification136Choice *-- ISO20022.Sese028002.GenericIdentification84
    class ISO20022.Sese028002.PartyIdentification137Choice {
        + NmAndAdr  : ISO20022.Sese028002.NameAndAddress12
        + PrtryId  : ISO20022.Sese028002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese028002.PartyIdentification137Choice *-- ISO20022.Sese028002.NameAndAddress12
    ISO20022.Sese028002.PartyIdentification137Choice *-- ISO20022.Sese028002.GenericIdentification84
    class ISO20022.Sese028002.PartyIdentification145Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese028002.NameAndAddress12
        + AnyBIC  : String
    }
    ISO20022.Sese028002.PartyIdentification145Choice *-- ISO20022.Sese028002.NameAndAddress12
    class ISO20022.Sese028002.PartyIdentification147Choice {
        + PrtryId  : ISO20022.Sese028002.GenericIdentification84
        + NmAndAdr  : ISO20022.Sese028002.NameAndAddress12
        + BICFI  : String
    }
    ISO20022.Sese028002.PartyIdentification147Choice *-- ISO20022.Sese028002.GenericIdentification84
    ISO20022.Sese028002.PartyIdentification147Choice *-- ISO20022.Sese028002.NameAndAddress12
    class ISO20022.Sese028002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification136Choice
    }
    ISO20022.Sese028002.PartyIdentification156 *-- ISO20022.Sese028002.PartyIdentification136Choice
    class ISO20022.Sese028002.PartyIdentification157 {
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification137Choice
    }
    ISO20022.Sese028002.PartyIdentification157 *-- ISO20022.Sese028002.PartyIdentification137Choice
    class ISO20022.Sese028002.PartyIdentification162 {
        + AddtlInf  : ISO20022.Sese028002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese028002.DateAndDateTime2Choice
        + AltrnId  : ISO20022.Sese028002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification145Choice
    }
    ISO20022.Sese028002.PartyIdentification162 *-- ISO20022.Sese028002.PartyTextInformation3
    ISO20022.Sese028002.PartyIdentification162 *-- ISO20022.Sese028002.DateAndDateTime2Choice
    ISO20022.Sese028002.PartyIdentification162 *-- ISO20022.Sese028002.AlternatePartyIdentification9
    ISO20022.Sese028002.PartyIdentification162 *-- ISO20022.Sese028002.PartyIdentification145Choice
    class ISO20022.Sese028002.PartyIdentification170 {
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification176Choice
    }
    ISO20022.Sese028002.PartyIdentification170 *-- ISO20022.Sese028002.PartyIdentification176Choice
    class ISO20022.Sese028002.PartyIdentification176Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Sese028002.NameAndAddress12
        + PrtryId  : ISO20022.Sese028002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese028002.PartyIdentification176Choice *-- ISO20022.Sese028002.NameAndAddress12
    ISO20022.Sese028002.PartyIdentification176Choice *-- ISO20022.Sese028002.GenericIdentification84
    class ISO20022.Sese028002.PartyIdentificationAndAccount177 {
        + AddtlInf  : ISO20022.Sese028002.PartyTextInformation4
        + TaxAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + ComssnAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + ChrgsAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + CshAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + AltrnId  : ISO20022.Sese028002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification137Choice
    }
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.PartyTextInformation4
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.AlternatePartyIdentification9
    ISO20022.Sese028002.PartyIdentificationAndAccount177 *-- ISO20022.Sese028002.PartyIdentification137Choice
    class ISO20022.Sese028002.PartyIdentificationAndAccount178 {
        + AddtlInf  : ISO20022.Sese028002.PartyTextInformation4
        + TaxAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + ComssnAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + ChrgsAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + CshAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + AltrnId  : ISO20022.Sese028002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification147Choice
    }
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.PartyTextInformation4
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.AlternatePartyIdentification9
    ISO20022.Sese028002.PartyIdentificationAndAccount178 *-- ISO20022.Sese028002.PartyIdentification147Choice
    class ISO20022.Sese028002.PartyIdentificationAndAccount206 {
        + AddtlInf  : ISO20022.Sese028002.PartyTextInformation3
        + PrcgId  : String
        + PrcgDt  : ISO20022.Sese028002.DateAndDateTime2Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese028002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese028002.SecuritiesAccount30
        + AltrnId  : ISO20022.Sese028002.AlternatePartyIdentification9
        + LEI  : String
        + Id  : ISO20022.Sese028002.PartyIdentification137Choice
    }
    ISO20022.Sese028002.PartyIdentificationAndAccount206 *-- ISO20022.Sese028002.PartyTextInformation3
    ISO20022.Sese028002.PartyIdentificationAndAccount206 *-- ISO20022.Sese028002.DateAndDateTime2Choice
    ISO20022.Sese028002.PartyIdentificationAndAccount206 *-- ISO20022.Sese028002.BlockChainAddressWallet7
    ISO20022.Sese028002.PartyIdentificationAndAccount206 *-- ISO20022.Sese028002.SecuritiesAccount30
    ISO20022.Sese028002.PartyIdentificationAndAccount206 *-- ISO20022.Sese028002.AlternatePartyIdentification9
    ISO20022.Sese028002.PartyIdentificationAndAccount206 *-- ISO20022.Sese028002.PartyIdentification137Choice
    class ISO20022.Sese028002.PartyTextInformation3 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese028002.PartyTextInformation4 {
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Sese028002.PlaceOfClearingIdentification2 {
        + LEI  : String
        + Id  : String
    }
    class ISO20022.Sese028002.PlaceOfTradeIdentification2 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Sese028002.MarketIdentification90
    }
    ISO20022.Sese028002.PlaceOfTradeIdentification2 *-- ISO20022.Sese028002.MarketIdentification90
    class ISO20022.Sese028002.Price11 {
        + Val  : ISO20022.Sese028002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Sese028002.YieldedOrValueType2Choice
    }
    ISO20022.Sese028002.Price11 *-- ISO20022.Sese028002.PriceRateOrAmount1Choice
    ISO20022.Sese028002.Price11 *-- ISO20022.Sese028002.YieldedOrValueType2Choice
    class ISO20022.Sese028002.Price3 {
        + Val  : ISO20022.Sese028002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Sese028002.YieldedOrValueType1Choice
    }
    ISO20022.Sese028002.Price3 *-- ISO20022.Sese028002.PriceRateOrAmount1Choice
    ISO20022.Sese028002.Price3 *-- ISO20022.Sese028002.YieldedOrValueType1Choice
    class ISO20022.Sese028002.PriceRateOrAmount1Choice {
        + Amt  : ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Sese028002.PriceRateOrAmount1Choice *-- ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Sese028002.PriceType5Choice {
        + Indctv  : ISO20022.Sese028002.Price3
        + Mkt  : ISO20022.Sese028002.Price3
    }
    ISO20022.Sese028002.PriceType5Choice *-- ISO20022.Sese028002.Price3
    ISO20022.Sese028002.PriceType5Choice *-- ISO20022.Sese028002.Price3
    class ISO20022.Sese028002.PriceValueType12Code {
        NEGA = 
        PREM = 
        PARV = 
        DISC = 
    }
    class ISO20022.Sese028002.PriceValueType1Code {
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Sese028002.QuantityAndAccount106 {
        + SfkpgPlc  : ISO20022.Sese028002.SafeKeepingPlace4
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Sese028002.QuantityBreakdown69~
        + CshAcct  : ISO20022.Sese028002.CashAccountIdentification6Choice
        + BlckChainAdrOrWllt  : ISO20022.Sese028002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Sese028002.SecuritiesAccount30
        + AcctOwnr  : ISO20022.Sese028002.PartyIdentification156
        + DnmtnChc  : String
        + SttlmQty  : ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.SafeKeepingPlace4
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.QuantityBreakdown69
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.CashAccountIdentification6Choice
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.BlockChainAddressWallet7
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.SecuritiesAccount30
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.PartyIdentification156
    ISO20022.Sese028002.QuantityAndAccount106 *-- ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
    class ISO20022.Sese028002.QuantityBreakdown69 {
        + TpOfPric  : ISO20022.Sese028002.TypeOfPrice32Choice
        + LotPric  : ISO20022.Sese028002.Price3
        + LotDtTm  : ISO20022.Sese028002.DateAndDateTime2Choice
        + LotQty  : ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
        + LotNb  : ISO20022.Sese028002.GenericIdentification39
    }
    ISO20022.Sese028002.QuantityBreakdown69 *-- ISO20022.Sese028002.TypeOfPrice32Choice
    ISO20022.Sese028002.QuantityBreakdown69 *-- ISO20022.Sese028002.Price3
    ISO20022.Sese028002.QuantityBreakdown69 *-- ISO20022.Sese028002.DateAndDateTime2Choice
    ISO20022.Sese028002.QuantityBreakdown69 *-- ISO20022.Sese028002.FinancialInstrumentQuantity36Choice
    ISO20022.Sese028002.QuantityBreakdown69 *-- ISO20022.Sese028002.GenericIdentification39
    class ISO20022.Sese028002.Rate2 {
        + Rate  : Decimal
        + Sgn  : String
    }
    class ISO20022.Sese028002.RateName2 {
        + RateNm  : String
        + Issr  : String
    }
    class ISO20022.Sese028002.RateType1Code {
        VARI = 
        FORF = 
        FIXE = 
    }
    class ISO20022.Sese028002.RateType67Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.RateType67Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Sese028002.Registration11Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.Registration11Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.Registration1Code {
        YREG = 
        NREG = 
    }
    class ISO20022.Sese028002.RepurchaseType17Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.RepurchaseType17Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.RepurchaseType6Code {
        WTHD = 
        TOPU = 
        CADJ = 
    }
    class ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Sese028002.SafeKeepingPlace4 {
        + LEI  : String
        + SfkpgPlcFrmt  : ISO20022.Sese028002.SafekeepingPlaceFormat39Choice
    }
    ISO20022.Sese028002.SafeKeepingPlace4 *-- ISO20022.Sese028002.SafekeepingPlaceFormat39Choice
    class ISO20022.Sese028002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Sese028002.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Sese028002.SafekeepingPlaceFormat39Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification85
        + TpAndId  : ISO20022.Sese028002.SafekeepingPlaceTypeAndIdentification1
        + Ctry  : String
        + Id  : ISO20022.Sese028002.SafekeepingPlaceTypeAndText15
    }
    ISO20022.Sese028002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese028002.GenericIdentification85
    ISO20022.Sese028002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese028002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Sese028002.SafekeepingPlaceFormat39Choice *-- ISO20022.Sese028002.SafekeepingPlaceTypeAndText15
    class ISO20022.Sese028002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese028002.SafekeepingPlaceTypeAndText15 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Sese028002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Sese028002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese028002.SecuritiesAccount30 *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 {
        + ScndLegNrrtv  : String
        + TermntnTxAmt  : ISO20022.Sese028002.AmountAndDirection59
        + AcrdIntrstAmt  : ISO20022.Sese028002.AmountAndDirection59
        + TxCallDely  : String
        + RpRate  : ISO20022.Sese028002.Rate2
        + VarblRateSpprt  : ISO20022.Sese028002.RateName2
        + IntrstPmt  : String
        + MtrtyDtMod  : String
        + LglFrmwk  : ISO20022.Sese028002.LegalFramework4Choice
        + RateTp  : ISO20022.Sese028002.RateType67Choice
        + TermntnDt  : ISO20022.Sese028002.TerminationDate7Choice
        + ClsgLegId  : String
        + SctiesFincgTradId  : String
    }
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.AmountAndDirection59
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.AmountAndDirection59
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.Rate2
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.RateName2
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.LegalFramework4Choice
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.RateType67Choice
    ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50 *-- ISO20022.Sese028002.TerminationDate7Choice
    class ISO20022.Sese028002.SecuritiesPaymentStatus1Code {
        PART = 
        NILL = 
        FULL = 
    }
    class ISO20022.Sese028002.SecuritiesPaymentStatus6Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.SecuritiesPaymentStatus6Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.SecuritiesRTGS5Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese028002.SecuritiesRTGS5Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese028002.SupplementaryData1~
        # OthrBizPties  : ISO20022.Sese028002.OtherParties37
        # OthrAmts  : ISO20022.Sese028002.OtherAmounts36
        # SttlmAmt  : ISO20022.Sese028002.AmountAndDirection92
        # CshPties  : ISO20022.Sese028002.CashParties40
        # RcvgSttlmPties  : ISO20022.Sese028002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese028002.SettlementParties105
        # SttlmParams  : ISO20022.Sese028002.SettlementDetails191
        # SctiesFincgDtls  : ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50
        # QtyAndAcctDtls  : ISO20022.Sese028002.QuantityAndAccount106
        # FinInstrmAttrbts  : ISO20022.Sese028002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese028002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese028002.SecuritiesTradeDetails126
        # CtrPtyMktInfrstrctrTxId  : String
        # MktInfrstrctrTxId  : String
        # SttlmTpAndAddtlParams  : ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15
        # TxId  : String
    }
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SupplementaryData1
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.OtherParties37
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.OtherAmounts36
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.AmountAndDirection92
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.CashParties40
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementParties105
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementParties105
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementDetails191
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.QuantityAndAccount106
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.FinancialInstrumentAttributes122
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SecurityIdentification20
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SecuritiesTradeDetails126
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15
    class ISO20022.Sese028002.SecuritiesTradeDetails126 {
        + TpOfPric  : ISO20022.Sese028002.TypeOfPrice32Choice
        + TradTxCond  : global::System.Collections.Generic.List~ISO20022.Sese028002.TradeTransactionCondition6Choice~
        + NbOfDaysAcrd  : Decimal
        + DealPric  : ISO20022.Sese028002.Price11
        + SttlmDt  : ISO20022.Sese028002.SettlementDate20Choice
        + TradDt  : ISO20022.Sese028002.TradeDate9Choice
        + PlcOfClr  : ISO20022.Sese028002.PlaceOfClearingIdentification2
        + PlcOfTrad  : ISO20022.Sese028002.PlaceOfTradeIdentification2
        + PrcrTxId  : String
        + AcctOwnrTxId  : global::System.Collections.Generic.List~String~
        + CollTxId  : global::System.Collections.Generic.List~String~
        + TradId  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.TypeOfPrice32Choice
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.TradeTransactionCondition6Choice
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.Price11
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.SettlementDate20Choice
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.TradeDate9Choice
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.PlaceOfClearingIdentification2
    ISO20022.Sese028002.SecuritiesTradeDetails126 *-- ISO20022.Sese028002.PlaceOfTradeIdentification2
    class ISO20022.Sese028002.SecuritiesTransactionType24Code {
        REDI = 
        TURN = 
        TRVO = 
        TRPO = 
        TRAD = 
        SYND = 
        SWIT = 
        SWIF = 
        SUBS = 
        SBBK = 
        SECL = 
        SECB = 
        RVPO = 
        REPU = 
        REDM = 
        REAL = 
        PORT = 
        PLAC = 
        PAIR = 
        NSYN = 
        NETT = 
        MKUP = 
        CLAI = 
        MKDW = 
        ISSU = 
        OWNI = 
        OWNE = 
        ETFT = 
        RELE = 
        CONV = 
        CORP = 
        COLO = 
        COLI = 
        CNCB = 
        BSBK = 
        BYIY = 
        AUTO = 
    }
    class ISO20022.Sese028002.SecuritiesTransactionType49Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.SecuritiesTransactionType49Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Sese028002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Sese028002.SecurityIdentification20 *-- ISO20022.Sese028002.OtherIdentification2
    class ISO20022.Sese028002.SettlementDate20Choice {
        + DtCd  : ISO20022.Sese028002.SettlementDateCode9Choice
        + Dt  : ISO20022.Sese028002.DateAndDateTime2Choice
    }
    ISO20022.Sese028002.SettlementDate20Choice *-- ISO20022.Sese028002.SettlementDateCode9Choice
    ISO20022.Sese028002.SettlementDate20Choice *-- ISO20022.Sese028002.DateAndDateTime2Choice
    class ISO20022.Sese028002.SettlementDate4Code {
        WISS = 
    }
    class ISO20022.Sese028002.SettlementDateCode9Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.SettlementDateCode9Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.SettlementDetails191 {
        + StmpDtyTaxBsis  : ISO20022.Sese028002.GenericIdentification47
        + SctiesRTGS  : ISO20022.Sese028002.SecuritiesRTGS5Choice
        + RpTp  : ISO20022.Sese028002.RepurchaseType17Choice
        + Regn  : ISO20022.Sese028002.Registration11Choice
        + MktClntSd  : ISO20022.Sese028002.MarketClientSide7Choice
        + CshClrSys  : ISO20022.Sese028002.CashSettlementSystem5Choice
        + BnfclOwnrsh  : ISO20022.Sese028002.BeneficialOwnership5Choice
        + PrtlSttlmInd  : String
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Sese028002.SettlementTransactionCondition36Choice~
        + SctiesTxTp  : ISO20022.Sese028002.SecuritiesTransactionType49Choice
        + HldInd  : String
    }
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.GenericIdentification47
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.SecuritiesRTGS5Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.RepurchaseType17Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.Registration11Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.MarketClientSide7Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.CashSettlementSystem5Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.BeneficialOwnership5Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.SettlementTransactionCondition36Choice
    ISO20022.Sese028002.SettlementDetails191 *-- ISO20022.Sese028002.SecuritiesTransactionType49Choice
    class ISO20022.Sese028002.SettlementParties105 {
        + Pty5  : ISO20022.Sese028002.PartyIdentificationAndAccount206
        + Pty4  : ISO20022.Sese028002.PartyIdentificationAndAccount206
        + Pty3  : ISO20022.Sese028002.PartyIdentificationAndAccount206
        + Pty2  : ISO20022.Sese028002.PartyIdentificationAndAccount206
        + Pty1  : ISO20022.Sese028002.PartyIdentificationAndAccount206
        + Dpstry  : ISO20022.Sese028002.PartyIdentification162
    }
    ISO20022.Sese028002.SettlementParties105 *-- ISO20022.Sese028002.PartyIdentificationAndAccount206
    ISO20022.Sese028002.SettlementParties105 *-- ISO20022.Sese028002.PartyIdentificationAndAccount206
    ISO20022.Sese028002.SettlementParties105 *-- ISO20022.Sese028002.PartyIdentificationAndAccount206
    ISO20022.Sese028002.SettlementParties105 *-- ISO20022.Sese028002.PartyIdentificationAndAccount206
    ISO20022.Sese028002.SettlementParties105 *-- ISO20022.Sese028002.PartyIdentificationAndAccount206
    ISO20022.Sese028002.SettlementParties105 *-- ISO20022.Sese028002.PartyIdentification162
    class ISO20022.Sese028002.SettlementTransactionCondition13Code {
        BPSS = 
        NOMC = 
        SPST = 
        SPDL = 
        PHYS = 
        DLWM = 
        DIRT = 
        CLEN = 
    }
    class ISO20022.Sese028002.SettlementTransactionCondition36Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.SettlementTransactionCondition36Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15 {
        + CmonId  : String
        + Pmt  : String
        + SctiesMvmntTp  : String
    }
    class ISO20022.Sese028002.SupplementaryData1 {
        + Envlp  : ISO20022.Sese028002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese028002.SupplementaryData1 *-- ISO20022.Sese028002.SupplementaryDataEnvelope1
    class ISO20022.Sese028002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese028002.TerminationDate7Choice {
        + Cd  : ISO20022.Sese028002.DateCode32Choice
        + Dt  : ISO20022.Sese028002.DateAndDateTime2Choice
    }
    ISO20022.Sese028002.TerminationDate7Choice *-- ISO20022.Sese028002.DateCode32Choice
    ISO20022.Sese028002.TerminationDate7Choice *-- ISO20022.Sese028002.DateAndDateTime2Choice
    class ISO20022.Sese028002.TradeDate9Choice {
        + DtCd  : ISO20022.Sese028002.TradeDateCode4Choice
        + Dt  : ISO20022.Sese028002.DateAndDateTime2Choice
    }
    ISO20022.Sese028002.TradeDate9Choice *-- ISO20022.Sese028002.TradeDateCode4Choice
    ISO20022.Sese028002.TradeDate9Choice *-- ISO20022.Sese028002.DateAndDateTime2Choice
    class ISO20022.Sese028002.TradeDateCode4Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.TradeDateCode4Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.TradeTransactionCondition4Code {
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
    class ISO20022.Sese028002.TradeTransactionCondition6Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.TradeTransactionCondition6Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
    }
    class ISO20022.Sese028002.TypeOfPrice14Code {
        AVER = 
    }
    class ISO20022.Sese028002.TypeOfPrice32Choice {
        + Prtry  : ISO20022.Sese028002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese028002.TypeOfPrice32Choice *-- ISO20022.Sese028002.GenericIdentification47
    class ISO20022.Sese028002.YieldedOrValueType1Choice {
        + ValTp  : String
        + Yldd  : String
    }
    class ISO20022.Sese028002.YieldedOrValueType2Choice {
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

## Value ISO20022.Sese028002.AlternatePartyIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Sese028002.IdentificationType44Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AltrnId""",AltrnId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Sese028002.AmountAndDirection59


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Sese028002.AmountAndDirection72


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Sese028002.ForeignExchangeTerms27||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(Amt))|

---

## Value ISO20022.Sese028002.AmountAndDirection92


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValDt|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
|+|FXDtls|ISO20022.Sese028002.ForeignExchangeTerms27||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValDt),validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Sese028002.BeneficialOwnership5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Sese028002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Sese028002.CashAccountIdentification6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,34}"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,IBAN))|

---

## Value ISO20022.Sese028002.CashParties40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtrAgt|ISO20022.Sese028002.PartyIdentificationAndAccount178||XmlElement()||
|+|Cdtr|ISO20022.Sese028002.PartyIdentificationAndAccount177||XmlElement()||
|+|DbtrAgt|ISO20022.Sese028002.PartyIdentificationAndAccount178||XmlElement()||
|+|Dbtr|ISO20022.Sese028002.PartyIdentificationAndAccount177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CdtrAgt),validElement(Cdtr),validElement(DbtrAgt),validElement(Dbtr))|

---

## Enum ISO20022.Sese028002.CashSettlementSystem2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETS|Int32||XmlEnum("""NETS""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Value ISO20022.Sese028002.CashSettlementSystem5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.ClassificationType33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Sese028002.GenericIdentification86||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6}"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Enum ISO20022.Sese028002.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Sese028002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Sese028002.DateCode32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.DateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Enum ISO20022.Sese028002.DateType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Sese028002.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Sese028002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmTxAllgmtNtfctn|ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesSttlmTxAllgmtNtfctn))|

---

## Enum ISO20022.Sese028002.EventFrequency3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Sese028002.FinancialInstrumentAttributes122


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmAttrAddtlDtls|String||XmlElement()||
|+|UndrlygFinInstrmId|global::System.Collections.Generic.List<ISO20022.Sese028002.SecurityIdentification20>||XmlElement()||
|+|CtrctSz|ISO20022.Sese028002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Sese028002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|StrkPric|ISO20022.Sese028002.Price3||XmlElement()||
|+|ConvsPric|ISO20022.Sese028002.Price3||XmlElement()||
|+|SbcptPric|ISO20022.Sese028002.Price3||XmlElement()||
|+|ExrcPric|ISO20022.Sese028002.Price3||XmlElement()||
|+|MktOrIndctvPric|ISO20022.Sese028002.PriceType5Choice||XmlElement()||
|+|PutblInd|String||XmlElement()||
|+|CllblInd|String||XmlElement()||
|+|VarblRateInd|String||XmlElement()||
|+|PoolNb|ISO20022.Sese028002.GenericIdentification39||XmlElement()||
|+|CpnAttchdNb|ISO20022.Sese028002.Number23Choice||XmlElement()||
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
|+|OptnTp|ISO20022.Sese028002.OptionType7Choice||XmlElement()||
|+|OptnStyle|ISO20022.Sese028002.OptionStyle9Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Sese028002.ClassificationType33Choice||XmlElement()||
|+|VarblRateChngFrqcy|ISO20022.Sese028002.Frequency27Choice||XmlElement()||
|+|PmtSts|ISO20022.Sese028002.SecuritiesPaymentStatus6Choice||XmlElement()||
|+|PmtFrqcy|ISO20022.Sese028002.Frequency27Choice||XmlElement()||
|+|RegnForm|ISO20022.Sese028002.FormOfSecurity7Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Sese028002.InterestComputationMethodFormat5Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Sese028002.MarketIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FinInstrmAttrAddtlDtls""",FinInstrmAttrAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validList("""UndrlygFinInstrmId""",UndrlygFinInstrmId),validElement(UndrlygFinInstrmId),validElement(CtrctSz),validElement(MinNmnlQty),validElement(StrkPric),validElement(ConvsPric),validElement(SbcptPric),validElement(ExrcPric),validElement(MktOrIndctvPric),validElement(PoolNb),validElement(CpnAttchdNb),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3}"""),validElement(OptnTp),validElement(OptnStyle),validElement(ClssfctnTp),validElement(VarblRateChngFrqcy),validElement(PmtSts),validElement(PmtFrqcy),validElement(RegnForm),validElement(DayCntBsis),validElement(PlcOfListg))|

---

## Value ISO20022.Sese028002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Sese028002.ForeignExchangeTerms27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Sese028002.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Sese028002.FormOfSecurity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.Frequency27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.GenericIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese028002.GenericIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""([^/]+/)+([^/]+)\|([^/]*)"""),validPattern("""Id""",Id,"""([^/]+/)+([^/]+)\|([^/]*)"""))|

---

## Value ISO20022.Sese028002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese028002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese028002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Sese028002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese028002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.IdentificationType44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.InterestComputationMethod2Code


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

## Value ISO20022.Sese028002.InterestComputationMethodFormat5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.LegalFramework1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FRAN|Int32||XmlEnum("""FRAN""")||

---

## Value ISO20022.Sese028002.LegalFramework4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.MarketClientSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MAKT|Int32||XmlEnum("""MAKT""")||
||CLNT|Int32||XmlEnum("""CLNT""")||

---

## Value ISO20022.Sese028002.MarketClientSide7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.MarketIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese028002.MarketIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Sese028002.MarketIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese028002.MarketType16Choice||XmlElement()||
|+|Id|ISO20022.Sese028002.MarketIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Sese028002.MarketType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Value ISO20022.Sese028002.NameAndAddress12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Sese028002.Number23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|ISO20022.Sese028002.GenericIdentification18||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lng),validPattern("""Shrt""",Shrt,"""[0-9]{3}"""),validChoice(Lng,Shrt))|

---

## Enum ISO20022.Sese028002.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Value ISO20022.Sese028002.OptionStyle9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Sese028002.OptionType7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.OtherAmounts36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CsmptnTax|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|WhldgTax|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|TxTax|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|StmpDty|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|Othr|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|LclBrkrComssn|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|LclTax|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|ExctgBrkrAmt|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|TradAmt|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|ChrgsFees|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Sese028002.AmountAndDirection72||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CsmptnTax),validElement(WhldgTax),validElement(TxTax),validElement(StmpDty),validElement(Othr),validElement(LclBrkrComssn),validElement(LclTax),validElement(ExctgBrkrAmt),validElement(TradAmt),validElement(ChrgsFees),validElement(AcrdIntrstAmt))|

---

## Value ISO20022.Sese028002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Sese028002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31}"""))|

---

## Value ISO20022.Sese028002.OtherParties37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|ISO20022.Sese028002.PartyIdentification157||XmlElement()||
|+|TradRgltr|ISO20022.Sese028002.PartyIdentification157||XmlElement()||
|+|StockXchg|ISO20022.Sese028002.PartyIdentification157||XmlElement()||
|+|QlfdFrgnIntrmy|ISO20022.Sese028002.PartyIdentification157||XmlElement()||
|+|Invstr|ISO20022.Sese028002.PartyIdentification170||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyAgt),validElement(TradRgltr),validElement(StockXchg),validElement(QlfdFrgnIntrmy),validElement(Invstr))|

---

## Value ISO20022.Sese028002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese028002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese028002.PartyIdentification137Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Sese028002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Sese028002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese028002.PartyIdentification145Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese028002.NameAndAddress12||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,AnyBIC))|

---

## Value ISO20022.Sese028002.PartyIdentification147Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese028002.GenericIdentification84||XmlElement()||
|+|NmAndAdr|ISO20022.Sese028002.NameAndAddress12||XmlElement()||
|+|BICFI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validElement(NmAndAdr),validPattern("""BICFI""",BICFI,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,NmAndAdr,BICFI))|

---

## Value ISO20022.Sese028002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyIdentification157


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyIdentification162


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese028002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese028002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification145Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyIdentification170


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification176Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyIdentification176Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Sese028002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Sese028002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Sese028002.PartyIdentificationAndAccount177


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese028002.PartyTextInformation4||XmlElement()||
|+|TaxAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|ComssnAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|ChrgsAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|CshAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese028002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(TaxAcct),validElement(ComssnAcct),validElement(ChrgsAcct),validElement(CshAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyIdentificationAndAccount178


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese028002.PartyTextInformation4||XmlElement()||
|+|TaxAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|ComssnAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|ChrgsAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|CshAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|AltrnId|ISO20022.Sese028002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification147Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(TaxAcct),validElement(ComssnAcct),validElement(ChrgsAcct),validElement(CshAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyIdentificationAndAccount206


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Sese028002.PartyTextInformation3||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|PrcgDt|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese028002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese028002.SecuritiesAccount30||XmlElement()||
|+|AltrnId|ISO20022.Sese028002.AlternatePartyIdentification9||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese028002.PartyIdentification137Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validPattern("""PrcgId""",PrcgId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(PrcgDt),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese028002.PartyTextInformation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RegnDtls""",RegnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese028002.PartyTextInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PtyCtctDtls""",PtyCtctDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""DclrtnDtls""",DclrtnDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""))|

---

## Value ISO20022.Sese028002.PlaceOfClearingIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese028002.PlaceOfTradeIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Sese028002.MarketIdentification90||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Value ISO20022.Sese028002.Price11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Sese028002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Sese028002.YieldedOrValueType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Sese028002.Price3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Sese028002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Sese028002.YieldedOrValueType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Sese028002.PriceRateOrAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Value ISO20022.Sese028002.PriceType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indctv|ISO20022.Sese028002.Price3||XmlElement()||
|+|Mkt|ISO20022.Sese028002.Price3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indctv),validElement(Mkt),validChoice(Indctv,Mkt))|

---

## Enum ISO20022.Sese028002.PriceValueType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NEGA|Int32||XmlEnum("""NEGA""")||
||PREM|Int32||XmlEnum("""PREM""")||
||PARV|Int32||XmlEnum("""PARV""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Sese028002.PriceValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Sese028002.QuantityAndAccount106


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Sese028002.SafeKeepingPlace4||XmlElement()||
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Sese028002.QuantityBreakdown69>||XmlElement()||
|+|CshAcct|ISO20022.Sese028002.CashAccountIdentification6Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Sese028002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Sese028002.SecuritiesAccount30||XmlElement()||
|+|AcctOwnr|ISO20022.Sese028002.PartyIdentification156||XmlElement()||
|+|DnmtnChc|String||XmlElement()||
|+|SttlmQty|ISO20022.Sese028002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(CshAcct),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""DnmtnChc""",DnmtnChc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(SttlmQty))|

---

## Value ISO20022.Sese028002.QuantityBreakdown69


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TpOfPric|ISO20022.Sese028002.TypeOfPrice32Choice||XmlElement()||
|+|LotPric|ISO20022.Sese028002.Price3||XmlElement()||
|+|LotDtTm|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
|+|LotQty|ISO20022.Sese028002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|LotNb|ISO20022.Sese028002.GenericIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TpOfPric),validElement(LotPric),validElement(LotDtTm),validElement(LotQty),validElement(LotNb))|

---

## Value ISO20022.Sese028002.Rate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Sgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese028002.RateName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RateNm""",RateNm,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""Issr""",Issr,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,8}"""))|

---

## Enum ISO20022.Sese028002.RateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FIXE|Int32||XmlEnum("""FIXE""")||

---

## Value ISO20022.Sese028002.RateType67Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Sese028002.Registration11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.Registration1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YREG|Int32||XmlEnum("""YREG""")||
||NREG|Int32||XmlEnum("""NREG""")||

---

## Value ISO20022.Sese028002.RepurchaseType17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.RepurchaseType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WTHD|Int32||XmlEnum("""WTHD""")||
||TOPU|Int32||XmlEnum("""TOPU""")||
||CADJ|Int32||XmlEnum("""CADJ""")||

---

## Value ISO20022.Sese028002.RestrictedFINActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese028002.RestrictedFINActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Sese028002.SafeKeepingPlace4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|SfkpgPlcFrmt|ISO20022.Sese028002.SafekeepingPlaceFormat39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(SfkpgPlcFrmt))|

---

## Enum ISO20022.Sese028002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Sese028002.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Sese028002.SafekeepingPlaceFormat39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Sese028002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Sese028002.SafekeepingPlaceTypeAndText15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Sese028002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Sese028002.SafekeepingPlaceTypeAndText15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese028002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ScndLegNrrtv|String||XmlElement()||
|+|TermntnTxAmt|ISO20022.Sese028002.AmountAndDirection59||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Sese028002.AmountAndDirection59||XmlElement()||
|+|TxCallDely|String||XmlElement()||
|+|RpRate|ISO20022.Sese028002.Rate2||XmlElement()||
|+|VarblRateSpprt|ISO20022.Sese028002.RateName2||XmlElement()||
|+|IntrstPmt|String||XmlElement()||
|+|MtrtyDtMod|String||XmlElement()||
|+|LglFrmwk|ISO20022.Sese028002.LegalFramework4Choice||XmlElement()||
|+|RateTp|ISO20022.Sese028002.RateType67Choice||XmlElement()||
|+|TermntnDt|ISO20022.Sese028002.TerminationDate7Choice||XmlElement()||
|+|ClsgLegId|String||XmlElement()||
|+|SctiesFincgTradId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ScndLegNrrtv""",ScndLegNrrtv,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validElement(TermntnTxAmt),validElement(AcrdIntrstAmt),validPattern("""TxCallDely""",TxCallDely,"""[0-9]{3}"""),validElement(RpRate),validElement(VarblRateSpprt),validElement(LglFrmwk),validElement(RateTp),validElement(TermntnDt),validPattern("""ClsgLegId""",ClsgLegId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""SctiesFincgTradId""",SctiesFincgTradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52}"""))|

---

## Enum ISO20022.Sese028002.SecuritiesPaymentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||NILL|Int32||XmlEnum("""NILL""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Sese028002.SecuritiesPaymentStatus6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.SecuritiesRTGS5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Entity ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese028002.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Sese028002.OtherParties37||XmlElement()||
|#|OthrAmts|ISO20022.Sese028002.OtherAmounts36||XmlElement()||
|#|SttlmAmt|ISO20022.Sese028002.AmountAndDirection92||XmlElement()||
|#|CshPties|ISO20022.Sese028002.CashParties40||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese028002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese028002.SettlementParties105||XmlElement()||
|#|SttlmParams|ISO20022.Sese028002.SettlementDetails191||XmlElement()||
|#|SctiesFincgDtls|ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese028002.QuantityAndAccount106||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese028002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese028002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese028002.SecuritiesTradeDetails126||XmlElement()||
|#|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|#|MktInfrstrctrTxId|String||XmlElement()||
|#|SttlmTpAndAddtlParams|ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validElement(SctiesFincgDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(SttlmTpAndAddtlParams),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese028002.SecuritiesTradeDetails126


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TpOfPric|ISO20022.Sese028002.TypeOfPrice32Choice||XmlElement()||
|+|TradTxCond|global::System.Collections.Generic.List<ISO20022.Sese028002.TradeTransactionCondition6Choice>||XmlElement()||
|+|NbOfDaysAcrd|Decimal||XmlElement()||
|+|DealPric|ISO20022.Sese028002.Price11||XmlElement()||
|+|SttlmDt|ISO20022.Sese028002.SettlementDate20Choice||XmlElement()||
|+|TradDt|ISO20022.Sese028002.TradeDate9Choice||XmlElement()||
|+|PlcOfClr|ISO20022.Sese028002.PlaceOfClearingIdentification2||XmlElement()||
|+|PlcOfTrad|ISO20022.Sese028002.PlaceOfTradeIdentification2||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CollTxId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TradId|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TpOfPric),validList("""TradTxCond""",TradTxCond),validElement(TradTxCond),validElement(DealPric),validElement(SttlmDt),validElement(TradDt),validElement(PlcOfClr),validElement(PlcOfTrad),validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CollTxId""",CollTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""TradId""",TradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52)"""))|

---

## Enum ISO20022.Sese028002.SecuritiesTransactionType24Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REDI|Int32||XmlEnum("""REDI""")||
||TURN|Int32||XmlEnum("""TURN""")||
||TRVO|Int32||XmlEnum("""TRVO""")||
||TRPO|Int32||XmlEnum("""TRPO""")||
||TRAD|Int32||XmlEnum("""TRAD""")||
||SYND|Int32||XmlEnum("""SYND""")||
||SWIT|Int32||XmlEnum("""SWIT""")||
||SWIF|Int32||XmlEnum("""SWIF""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||SBBK|Int32||XmlEnum("""SBBK""")||
||SECL|Int32||XmlEnum("""SECL""")||
||SECB|Int32||XmlEnum("""SECB""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||REPU|Int32||XmlEnum("""REPU""")||
||REDM|Int32||XmlEnum("""REDM""")||
||REAL|Int32||XmlEnum("""REAL""")||
||PORT|Int32||XmlEnum("""PORT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PAIR|Int32||XmlEnum("""PAIR""")||
||NSYN|Int32||XmlEnum("""NSYN""")||
||NETT|Int32||XmlEnum("""NETT""")||
||MKUP|Int32||XmlEnum("""MKUP""")||
||CLAI|Int32||XmlEnum("""CLAI""")||
||MKDW|Int32||XmlEnum("""MKDW""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||OWNI|Int32||XmlEnum("""OWNI""")||
||OWNE|Int32||XmlEnum("""OWNE""")||
||ETFT|Int32||XmlEnum("""ETFT""")||
||RELE|Int32||XmlEnum("""RELE""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CORP|Int32||XmlEnum("""CORP""")||
||COLO|Int32||XmlEnum("""COLO""")||
||COLI|Int32||XmlEnum("""COLI""")||
||CNCB|Int32||XmlEnum("""CNCB""")||
||BSBK|Int32||XmlEnum("""BSBK""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||AUTO|Int32||XmlEnum("""AUTO""")||

---

## Value ISO20022.Sese028002.SecuritiesTransactionType49Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Sese028002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Sese028002.SettlementDate20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese028002.SettlementDateCode9Choice||XmlElement()||
|+|Dt|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Enum ISO20022.Sese028002.SettlementDate4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WISS|Int32||XmlEnum("""WISS""")||

---

## Value ISO20022.Sese028002.SettlementDateCode9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.SettlementDetails191


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StmpDtyTaxBsis|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese028002.SecuritiesRTGS5Choice||XmlElement()||
|+|RpTp|ISO20022.Sese028002.RepurchaseType17Choice||XmlElement()||
|+|Regn|ISO20022.Sese028002.Registration11Choice||XmlElement()||
|+|MktClntSd|ISO20022.Sese028002.MarketClientSide7Choice||XmlElement()||
|+|CshClrSys|ISO20022.Sese028002.CashSettlementSystem5Choice||XmlElement()||
|+|BnfclOwnrsh|ISO20022.Sese028002.BeneficialOwnership5Choice||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Sese028002.SettlementTransactionCondition36Choice>||XmlElement()||
|+|SctiesTxTp|ISO20022.Sese028002.SecuritiesTransactionType49Choice||XmlElement()||
|+|HldInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmpDtyTaxBsis),validElement(SctiesRTGS),validElement(RpTp),validElement(Regn),validElement(MktClntSd),validElement(CshClrSys),validElement(BnfclOwnrsh),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond),validElement(SctiesTxTp))|

---

## Value ISO20022.Sese028002.SettlementParties105


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Sese028002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty4|ISO20022.Sese028002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty3|ISO20022.Sese028002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty2|ISO20022.Sese028002.PartyIdentificationAndAccount206||XmlElement()||
|+|Pty1|ISO20022.Sese028002.PartyIdentificationAndAccount206||XmlElement()||
|+|Dpstry|ISO20022.Sese028002.PartyIdentification162||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Enum ISO20022.Sese028002.SettlementTransactionCondition13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BPSS|Int32||XmlEnum("""BPSS""")||
||NOMC|Int32||XmlEnum("""NOMC""")||
||SPST|Int32||XmlEnum("""SPST""")||
||SPDL|Int32||XmlEnum("""SPDL""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||DLWM|Int32||XmlEnum("""DLWM""")||
||DIRT|Int32||XmlEnum("""DIRT""")||
||CLEN|Int32||XmlEnum("""CLEN""")||

---

## Value ISO20022.Sese028002.SettlementTransactionCondition36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Value ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmonId|String||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CmonId""",CmonId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese028002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese028002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese028002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese028002.TerminationDate7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Sese028002.DateCode32Choice||XmlElement()||
|+|Dt|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Sese028002.TradeDate9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Sese028002.TradeDateCode4Choice||XmlElement()||
|+|Dt|ISO20022.Sese028002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Sese028002.TradeDateCode4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.TradeTransactionCondition4Code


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

## Value ISO20022.Sese028002.TradeTransactionCondition6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese028002.TypeOfIdentification1Code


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

## Enum ISO20022.Sese028002.TypeOfPrice14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AVER|Int32||XmlEnum("""AVER""")||

---

## Value ISO20022.Sese028002.TypeOfPrice32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese028002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese028002.YieldedOrValueType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValTp|String||XmlElement()||
|+|Yldd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(ValTp,Yldd))|

---

## Value ISO20022.Sese028002.YieldedOrValueType2Choice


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

