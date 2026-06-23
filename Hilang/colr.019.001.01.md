# colr.019.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr019001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr019001.AdditionalInformation24 {
        + Note  : String
        + CollInstr  : String
    }
    class ISO20022.Colr019001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Colr019001.AlternatePartyIdentification7 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Colr019001.IdentificationType42Choice
    }
    ISO20022.Colr019001.AlternatePartyIdentification7 *-- ISO20022.Colr019001.IdentificationType42Choice
    class ISO20022.Colr019001.AmountAndDirection49 {
        + FXDtls  : ISO20022.Colr019001.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Colr019001.ActiveCurrencyAndAmount
    }
    ISO20022.Colr019001.AmountAndDirection49 *-- ISO20022.Colr019001.ForeignExchangeTerms23
    ISO20022.Colr019001.AmountAndDirection49 *-- ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Colr019001.AmountAndDirection49 *-- ISO20022.Colr019001.ActiveCurrencyAndAmount
    class ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1 {
        + ElgbltySetPrfl  : ISO20022.Colr019001.GenericIdentification1
        + ExclsnBsktId  : ISO20022.Colr019001.GenericIdentification1
        + FllbckStartgBsktId  : ISO20022.Colr019001.GenericIdentification1
        + PrfrntlBsktIdNb  : ISO20022.Colr019001.GenericIdentification1
    }
    ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1 *-- ISO20022.Colr019001.GenericIdentification1
    ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1 *-- ISO20022.Colr019001.GenericIdentification1
    ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1 *-- ISO20022.Colr019001.GenericIdentification1
    ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1 *-- ISO20022.Colr019001.GenericIdentification1
    class ISO20022.Colr019001.BenchmarkCurveName13Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Colr019001.BenchmarkCurveName13Choice *-- ISO20022.Colr019001.GenericIdentification1
    class ISO20022.Colr019001.BenchmarkCurveName7Code {
        WIBO = 
        TREA = 
        TOAR = 
        TIBO = 
        TLBO = 
        SWAP = 
        STBO = 
        SONA = 
        SOFR = 
        RCTR = 
        PRBO = 
        PFAN = 
        OBFR = 
        NIBO = 
        BJUO = 
        MAAA = 
        MOSP = 
        LIBO = 
        LIBI = 
        JIBA = 
        ETIO = 
        ISDA = 
        HKIO = 
        GCFR = 
        FUSW = 
        EFFR = 
        EUCH = 
        EUUS = 
        EURI = 
        ESTR = 
        EONS = 
        EONA = 
        CZNA = 
        CORA = 
        CIBO = 
        CDOR = 
        BCOL = 
        BUBO = 
        BBSW = 
    }
    class ISO20022.Colr019001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Colr019001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Colr019001.BlockChainAddressWallet3 *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.CalculationMethod1Code {
        COMP = 
        SIMP = 
    }
    class ISO20022.Colr019001.CashAccountIdentification5Choice {
        + Prtry  : String
        + IBAN  : String
    }
    class ISO20022.Colr019001.CashMovement8 {
        + TrptyAgtSvcPrvdrCshMvmntId  : String
        + ClntCshMvmntId  : String
        + CollMvmnt  : String
        + CshAcct  : ISO20022.Colr019001.CashAccountIdentification5Choice
        + CshAmt  : ISO20022.Colr019001.ActiveCurrencyAndAmount
        + CshMvmnt  : String
    }
    ISO20022.Colr019001.CashMovement8 *-- ISO20022.Colr019001.CashAccountIdentification5Choice
    ISO20022.Colr019001.CashMovement8 *-- ISO20022.Colr019001.ActiveCurrencyAndAmount
    class ISO20022.Colr019001.ClosingDate4Choice {
        + Cd  : ISO20022.Colr019001.Date3Choice
        + Dt  : ISO20022.Colr019001.DateAndDateTime2Choice
    }
    ISO20022.Colr019001.ClosingDate4Choice *-- ISO20022.Colr019001.Date3Choice
    ISO20022.Colr019001.ClosingDate4Choice *-- ISO20022.Colr019001.DateAndDateTime2Choice
    class ISO20022.Colr019001.CollateralAmount18 {
        + ValSght  : ISO20022.Colr019001.AmountAndDirection49
        + TxAmtBrkdwn  : global::System.Collections.Generic.List~ISO20022.Colr019001.CollateralTransactionAmountBreakdown2~
        + IntrstPmtDely  : String
        + PmtFrqcy  : ISO20022.Colr019001.Frequency38Choice
        + CmpndSmplAcrlClctn  : String
        + Acrd  : ISO20022.Colr019001.AmountAndDirection49
        + Termntn  : ISO20022.Colr019001.AmountAndDirection49
        + Tx  : ISO20022.Colr019001.AmountAndDirection49
    }
    ISO20022.Colr019001.CollateralAmount18 *-- ISO20022.Colr019001.AmountAndDirection49
    ISO20022.Colr019001.CollateralAmount18 *-- ISO20022.Colr019001.CollateralTransactionAmountBreakdown2
    ISO20022.Colr019001.CollateralAmount18 *-- ISO20022.Colr019001.Frequency38Choice
    ISO20022.Colr019001.CollateralAmount18 *-- ISO20022.Colr019001.AmountAndDirection49
    ISO20022.Colr019001.CollateralAmount18 *-- ISO20022.Colr019001.AmountAndDirection49
    ISO20022.Colr019001.CollateralAmount18 *-- ISO20022.Colr019001.AmountAndDirection49
    class ISO20022.Colr019001.CollateralDate2 {
        + SttlmDt  : DateTime
        + ReqdExctnDt  : ISO20022.Colr019001.DateAndDateTime2Choice
        + TradDt  : DateTime
    }
    ISO20022.Colr019001.CollateralDate2 *-- ISO20022.Colr019001.DateAndDateTime2Choice
    class ISO20022.Colr019001.CollateralEntryType1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Colr019001.CollateralParameters10 {
        + AddtlInf  : ISO20022.Colr019001.AdditionalInformation24
        + RspnSts  : ISO20022.Colr019001.ResponseStatus9Choice
        + BsktIdAndElgbltySetPrfl  : ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1
        + MainTradgAcctCollstn  : String
        + FaildSttlmSlvtn  : String
        + AutomtcAllcn  : String
        + Prty  : ISO20022.Colr019001.GenericIdentification30
        + SttlmPrc  : ISO20022.Colr019001.GenericIdentification30
        + TrfTitl  : String
        + ValSghtMrgnRate  : ISO20022.Colr019001.RateOrType1Choice
        + CollSd  : String
        + XpsrTp  : ISO20022.Colr019001.ExposureType23Choice
        + CollInstrTp  : ISO20022.Colr019001.CollateralTransactionType1Choice
    }
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.AdditionalInformation24
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.ResponseStatus9Choice
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.GenericIdentification30
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.GenericIdentification30
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.RateOrType1Choice
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.ExposureType23Choice
    ISO20022.Colr019001.CollateralParameters10 *-- ISO20022.Colr019001.CollateralTransactionType1Choice
    class ISO20022.Colr019001.CollateralParties10 {
        + CollAcct  : ISO20022.Colr019001.SecuritiesAccount19
        + TrptyAgt  : ISO20022.Colr019001.PartyIdentification136
        + ClntPtyB  : ISO20022.Colr019001.PartyIdentificationAndAccount203
        + PtyB  : ISO20022.Colr019001.PartyIdentificationAndAccount203
        + ClntPtyA  : ISO20022.Colr019001.PartyIdentificationAndAccount202
        + PtyA  : ISO20022.Colr019001.PartyIdentificationAndAccount202
    }
    ISO20022.Colr019001.CollateralParties10 *-- ISO20022.Colr019001.SecuritiesAccount19
    ISO20022.Colr019001.CollateralParties10 *-- ISO20022.Colr019001.PartyIdentification136
    ISO20022.Colr019001.CollateralParties10 *-- ISO20022.Colr019001.PartyIdentificationAndAccount203
    ISO20022.Colr019001.CollateralParties10 *-- ISO20022.Colr019001.PartyIdentificationAndAccount203
    ISO20022.Colr019001.CollateralParties10 *-- ISO20022.Colr019001.PartyIdentificationAndAccount202
    ISO20022.Colr019001.CollateralParties10 *-- ISO20022.Colr019001.PartyIdentificationAndAccount202
    class ISO20022.Colr019001.CollateralRole1Code {
        TAKE = 
        GIVE = 
    }
    class ISO20022.Colr019001.CollateralTransactionAmountBreakdown2 {
        + Prd  : ISO20022.Colr019001.Period4Choice
        + TxAmt  : ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount
        + LotNb  : ISO20022.Colr019001.GenericIdentification178
    }
    ISO20022.Colr019001.CollateralTransactionAmountBreakdown2 *-- ISO20022.Colr019001.Period4Choice
    ISO20022.Colr019001.CollateralTransactionAmountBreakdown2 *-- ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Colr019001.CollateralTransactionAmountBreakdown2 *-- ISO20022.Colr019001.GenericIdentification178
    class ISO20022.Colr019001.CollateralTransactionType1Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.CollateralTransactionType1Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.CollateralTransactionType1Code {
        TERM = 
        RATA = 
        PADJ = 
        MADJ = 
        INIT = 
        DBVT = 
        DADJ = 
        CADJ = 
        CDTA = 
        AADJ = 
    }
    class ISO20022.Colr019001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Colr019001.CrystallisationDay1 {
        + Prd  : String
        + Day  : String
    }
    class ISO20022.Colr019001.Date3Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.Date3Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr019001.DateType2Code {
        OPEN = 
    }
    class ISO20022.Colr019001.DealTransactionDetails5 {
        + TermntnOptn  : String
        + OptnTp  : ISO20022.Colr019001.OptionType6Choice
        + Pmt  : String
        + DayCntBsis  : ISO20022.Colr019001.InterestComputationMethodFormat4Choice
        + Sprd  : Decimal
        + OvrnghtFrqcyRateFxg  : ISO20022.Colr019001.FrequencyRateFixing1Choice
        + PricgRateAndIndx  : ISO20022.Colr019001.RateOrName4Choice
        + DealDtlsAmt  : ISO20022.Colr019001.CollateralAmount18
        + ClsgDt  : ISO20022.Colr019001.ClosingDate4Choice
        + MinNtcePrd  : String
        + CncntrtnLmt  : String
        + PlcOfTrad  : ISO20022.Colr019001.PlaceOfTradeIdentification1
    }
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.OptionType6Choice
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.InterestComputationMethodFormat4Choice
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.FrequencyRateFixing1Choice
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.RateOrName4Choice
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.CollateralAmount18
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.ClosingDate4Choice
    ISO20022.Colr019001.DealTransactionDetails5 *-- ISO20022.Colr019001.PlaceOfTradeIdentification1
    class ISO20022.Colr019001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Colr019001.DocumentNumber5Choice {
        + PrtryNb  : ISO20022.Colr019001.GenericIdentification36
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Colr019001.DocumentNumber5Choice *-- ISO20022.Colr019001.GenericIdentification36
    class ISO20022.Colr019001.EventFrequency12Code {
        ONDE = 
        WEEK = 
        TWMN = 
        SEMI = 
        QUTR = 
        MNTH = 
        INDA = 
        TOWK = 
        TOMN = 
        DAIL = 
        YEAR = 
        ADHO = 
    }
    class ISO20022.Colr019001.ExposureType14Code {
        MGLD = 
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
    class ISO20022.Colr019001.ExposureType23Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.ExposureType23Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Colr019001.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Colr019001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Colr019001.ForeignExchangeTerms23 *-- ISO20022.Colr019001.ActiveCurrencyAndAmount
    class ISO20022.Colr019001.Frequency38Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.Frequency38Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.FrequencyRateFixing1Choice {
        + NbOfDays  : String
        + Cd  : String
    }
    class ISO20022.Colr019001.FrequencyRateFixing1Code {
        PRDC = 
        OVNG = 
        NONE = 
    }
    class ISO20022.Colr019001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Colr019001.GenericIdentification178 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr019001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr019001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr019001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Colr019001.IdentificationType42Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.IdentificationType42Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.InterestComputationMethod2Code {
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
    class ISO20022.Colr019001.InterestComputationMethodFormat4Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.InterestComputationMethodFormat4Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.InterestRateIndexTenor2Code {
        TOWK = 
        WEEK = 
        OVNG = 
        SEMI = 
        FOMN = 
        QUTR = 
        TOMN = 
        YEAR = 
        MNTH = 
        INDA = 
    }
    class ISO20022.Colr019001.Linkages58 {
        + Refs  : ISO20022.Colr019001.References70Choice
        + MsgNb  : ISO20022.Colr019001.DocumentNumber5Choice
    }
    ISO20022.Colr019001.Linkages58 *-- ISO20022.Colr019001.References70Choice
    ISO20022.Colr019001.Linkages58 *-- ISO20022.Colr019001.DocumentNumber5Choice
    class ISO20022.Colr019001.MarketIdentification1Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Colr019001.MarketIdentification84 {
        + Tp  : ISO20022.Colr019001.MarketType8Choice
        + Id  : ISO20022.Colr019001.MarketIdentification1Choice
    }
    ISO20022.Colr019001.MarketIdentification84 *-- ISO20022.Colr019001.MarketType8Choice
    ISO20022.Colr019001.MarketIdentification84 *-- ISO20022.Colr019001.MarketIdentification1Choice
    class ISO20022.Colr019001.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Colr019001.MarketType8Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.MarketType8Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.NameAndAddress5 {
        + Adr  : ISO20022.Colr019001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Colr019001.NameAndAddress5 *-- ISO20022.Colr019001.PostalAddress1
    class ISO20022.Colr019001.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Colr019001.OptionType6Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.OptionType6Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.OtherIdentification1 {
        + Tp  : ISO20022.Colr019001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Colr019001.OtherIdentification1 *-- ISO20022.Colr019001.IdentificationSource3Choice
    class ISO20022.Colr019001.OtherParties38 {
        + Invstr  : global::System.Collections.Generic.List~ISO20022.Colr019001.PartyIdentification149~
        + Issr  : ISO20022.Colr019001.PartyIdentification136
    }
    ISO20022.Colr019001.OtherParties38 *-- ISO20022.Colr019001.PartyIdentification149
    ISO20022.Colr019001.OtherParties38 *-- ISO20022.Colr019001.PartyIdentification136
    class ISO20022.Colr019001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Colr019001.PartyIdentification120Choice {
        + NmAndAdr  : ISO20022.Colr019001.NameAndAddress5
        + PrtryId  : ISO20022.Colr019001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr019001.PartyIdentification120Choice *-- ISO20022.Colr019001.NameAndAddress5
    ISO20022.Colr019001.PartyIdentification120Choice *-- ISO20022.Colr019001.GenericIdentification36
    class ISO20022.Colr019001.PartyIdentification134Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Colr019001.NameAndAddress5
        + PrtryId  : ISO20022.Colr019001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr019001.PartyIdentification134Choice *-- ISO20022.Colr019001.NameAndAddress5
    ISO20022.Colr019001.PartyIdentification134Choice *-- ISO20022.Colr019001.GenericIdentification36
    class ISO20022.Colr019001.PartyIdentification136 {
        + LEI  : String
        + Id  : ISO20022.Colr019001.PartyIdentification120Choice
    }
    ISO20022.Colr019001.PartyIdentification136 *-- ISO20022.Colr019001.PartyIdentification120Choice
    class ISO20022.Colr019001.PartyIdentification149 {
        + LEI  : String
        + Id  : ISO20022.Colr019001.PartyIdentification134Choice
    }
    ISO20022.Colr019001.PartyIdentification149 *-- ISO20022.Colr019001.PartyIdentification134Choice
    class ISO20022.Colr019001.PartyIdentificationAndAccount202 {
        + PtyCpcty  : ISO20022.Colr019001.TradingPartyCapacity5Choice
        + AcctOwnr  : ISO20022.Colr019001.PartyIdentification136
        + BlckChainAdrOrWllt  : ISO20022.Colr019001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr019001.SecuritiesAccount19
        + AltrnId  : ISO20022.Colr019001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr019001.PartyIdentification120Choice
    }
    ISO20022.Colr019001.PartyIdentificationAndAccount202 *-- ISO20022.Colr019001.TradingPartyCapacity5Choice
    ISO20022.Colr019001.PartyIdentificationAndAccount202 *-- ISO20022.Colr019001.PartyIdentification136
    ISO20022.Colr019001.PartyIdentificationAndAccount202 *-- ISO20022.Colr019001.BlockChainAddressWallet3
    ISO20022.Colr019001.PartyIdentificationAndAccount202 *-- ISO20022.Colr019001.SecuritiesAccount19
    ISO20022.Colr019001.PartyIdentificationAndAccount202 *-- ISO20022.Colr019001.AlternatePartyIdentification7
    ISO20022.Colr019001.PartyIdentificationAndAccount202 *-- ISO20022.Colr019001.PartyIdentification120Choice
    class ISO20022.Colr019001.PartyIdentificationAndAccount203 {
        + PtyCpcty  : ISO20022.Colr019001.TradingPartyCapacity5Choice
        + BlckChainAdrOrWllt  : ISO20022.Colr019001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr019001.SecuritiesAccount19
        + AltrnId  : ISO20022.Colr019001.AlternatePartyIdentification7
        + LEI  : String
        + Id  : ISO20022.Colr019001.PartyIdentification120Choice
    }
    ISO20022.Colr019001.PartyIdentificationAndAccount203 *-- ISO20022.Colr019001.TradingPartyCapacity5Choice
    ISO20022.Colr019001.PartyIdentificationAndAccount203 *-- ISO20022.Colr019001.BlockChainAddressWallet3
    ISO20022.Colr019001.PartyIdentificationAndAccount203 *-- ISO20022.Colr019001.SecuritiesAccount19
    ISO20022.Colr019001.PartyIdentificationAndAccount203 *-- ISO20022.Colr019001.AlternatePartyIdentification7
    ISO20022.Colr019001.PartyIdentificationAndAccount203 *-- ISO20022.Colr019001.PartyIdentification120Choice
    class ISO20022.Colr019001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Colr019001.Period4Choice {
        + FrDtToDt  : ISO20022.Colr019001.Period2
        + ToDt  : DateTime
        + FrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Colr019001.Period4Choice *-- ISO20022.Colr019001.Period2
    class ISO20022.Colr019001.PlaceOfTradeIdentification1 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Colr019001.MarketIdentification84
    }
    ISO20022.Colr019001.PlaceOfTradeIdentification1 *-- ISO20022.Colr019001.MarketIdentification84
    class ISO20022.Colr019001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Colr019001.RateOrName4Choice {
        + RateIndxDtls  : ISO20022.Colr019001.RateTypeAndLookback2
        + Rate  : Decimal
    }
    ISO20022.Colr019001.RateOrName4Choice *-- ISO20022.Colr019001.RateTypeAndLookback2
    class ISO20022.Colr019001.RateOrType1Choice {
        + Tp  : ISO20022.Colr019001.GenericIdentification1
        + Rate  : Decimal
    }
    ISO20022.Colr019001.RateOrType1Choice *-- ISO20022.Colr019001.GenericIdentification1
    class ISO20022.Colr019001.RateTypeAndLookback2 {
        + Ccy  : String
        + Tnr  : String
        + CrstllstnDt  : ISO20022.Colr019001.CrystallisationDay1
        + LookBckDays  : String
        + Tp  : ISO20022.Colr019001.BenchmarkCurveName13Choice
    }
    ISO20022.Colr019001.RateTypeAndLookback2 *-- ISO20022.Colr019001.CrystallisationDay1
    ISO20022.Colr019001.RateTypeAndLookback2 *-- ISO20022.Colr019001.BenchmarkCurveName13Choice
    class ISO20022.Colr019001.References70Choice {
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + ClntCollInstrId  : String
    }
    class ISO20022.Colr019001.RepoTerminationOption1Code {
        ETSB = 
        EGRN = 
    }
    class ISO20022.Colr019001.ResponseStatus2Code {
        DKNY = 
        CONF = 
    }
    class ISO20022.Colr019001.ResponseStatus9Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.ResponseStatus9Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Colr019001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Colr019001.SecuritiesAccount19 *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.SecuritiesMovement9 {
        + TrptyAgtSvcPrvdrSctiesMvmntId  : String
        + ClntSctiesMvmntId  : String
        + CollMvmnt  : String
        + BlckChainAdrOrWllt  : ISO20022.Colr019001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Colr019001.SecuritiesAccount19
        + Qty  : ISO20022.Colr019001.FinancialInstrumentQuantity33Choice
        + FinInstrmId  : ISO20022.Colr019001.SecurityIdentification19
        + SctiesMvmntTp  : String
    }
    ISO20022.Colr019001.SecuritiesMovement9 *-- ISO20022.Colr019001.BlockChainAddressWallet3
    ISO20022.Colr019001.SecuritiesMovement9 *-- ISO20022.Colr019001.SecuritiesAccount19
    ISO20022.Colr019001.SecuritiesMovement9 *-- ISO20022.Colr019001.FinancialInstrumentQuantity33Choice
    ISO20022.Colr019001.SecuritiesMovement9 *-- ISO20022.Colr019001.SecurityIdentification19
    class ISO20022.Colr019001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Colr019001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Colr019001.SecurityIdentification19 *-- ISO20022.Colr019001.OtherIdentification1
    class ISO20022.Colr019001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr019001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr019001.SupplementaryData1 *-- ISO20022.Colr019001.SupplementaryDataEnvelope1
    class ISO20022.Colr019001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Colr019001.TradingCapacity7Code {
        PRIN = 
        AGEN = 
    }
    class ISO20022.Colr019001.TradingPartyCapacity5Choice {
        + Prtry  : ISO20022.Colr019001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr019001.TradingPartyCapacity5Choice *-- ISO20022.Colr019001.GenericIdentification30
    class ISO20022.Colr019001.TransactionIdentifications45 {
        + CmonTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + ClntCollTxId  : String
        + ClntCollInstrId  : String
    }
    class ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr019001.SupplementaryData1~
        # OthrPties  : ISO20022.Colr019001.OtherParties38
        # CshMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr019001.CashMovement8~
        # SctiesMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr019001.SecuritiesMovement9~
        # DealTxDt  : ISO20022.Colr019001.CollateralDate2
        # DealTxDtls  : ISO20022.Colr019001.DealTransactionDetails5
        # CollPties  : ISO20022.Colr019001.CollateralParties10
        # GnlParams  : ISO20022.Colr019001.CollateralParameters10
        # Pgntn  : ISO20022.Colr019001.Pagination1
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Colr019001.Linkages58~
        # TxInstrId  : ISO20022.Colr019001.TransactionIdentifications45
    }
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.SupplementaryData1
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.OtherParties38
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CashMovement8
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.SecuritiesMovement9
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CollateralDate2
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.DealTransactionDetails5
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CollateralParties10
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CollateralParameters10
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.Pagination1
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.Linkages58
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.TransactionIdentifications45
    class ISO20022.Colr019001.TypeOfIdentification1Code {
        TXID = 
        FIIN = 
        DRLC = 
        CORP = 
        CHTY = 
        CCPT = 
        ARNU = 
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

## Value ISO20022.Colr019001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr019001.AdditionalInformation24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Note|String||XmlElement()||
|+|CollInstr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Colr019001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Colr019001.AlternatePartyIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Colr019001.IdentificationType42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Colr019001.AmountAndDirection49


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Colr019001.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Colr019001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElgbltySetPrfl|ISO20022.Colr019001.GenericIdentification1||XmlElement()||
|+|ExclsnBsktId|ISO20022.Colr019001.GenericIdentification1||XmlElement()||
|+|FllbckStartgBsktId|ISO20022.Colr019001.GenericIdentification1||XmlElement()||
|+|PrfrntlBsktIdNb|ISO20022.Colr019001.GenericIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ElgbltySetPrfl),validElement(ExclsnBsktId),validElement(FllbckStartgBsktId),validElement(PrfrntlBsktIdNb))|

---

## Value ISO20022.Colr019001.BenchmarkCurveName13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr019001.BenchmarkCurveName7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WIBO|Int32||XmlEnum("""WIBO""")||
||TREA|Int32||XmlEnum("""TREA""")||
||TOAR|Int32||XmlEnum("""TOAR""")||
||TIBO|Int32||XmlEnum("""TIBO""")||
||TLBO|Int32||XmlEnum("""TLBO""")||
||SWAP|Int32||XmlEnum("""SWAP""")||
||STBO|Int32||XmlEnum("""STBO""")||
||SONA|Int32||XmlEnum("""SONA""")||
||SOFR|Int32||XmlEnum("""SOFR""")||
||RCTR|Int32||XmlEnum("""RCTR""")||
||PRBO|Int32||XmlEnum("""PRBO""")||
||PFAN|Int32||XmlEnum("""PFAN""")||
||OBFR|Int32||XmlEnum("""OBFR""")||
||NIBO|Int32||XmlEnum("""NIBO""")||
||BJUO|Int32||XmlEnum("""BJUO""")||
||MAAA|Int32||XmlEnum("""MAAA""")||
||MOSP|Int32||XmlEnum("""MOSP""")||
||LIBO|Int32||XmlEnum("""LIBO""")||
||LIBI|Int32||XmlEnum("""LIBI""")||
||JIBA|Int32||XmlEnum("""JIBA""")||
||ETIO|Int32||XmlEnum("""ETIO""")||
||ISDA|Int32||XmlEnum("""ISDA""")||
||HKIO|Int32||XmlEnum("""HKIO""")||
||GCFR|Int32||XmlEnum("""GCFR""")||
||FUSW|Int32||XmlEnum("""FUSW""")||
||EFFR|Int32||XmlEnum("""EFFR""")||
||EUCH|Int32||XmlEnum("""EUCH""")||
||EUUS|Int32||XmlEnum("""EUUS""")||
||EURI|Int32||XmlEnum("""EURI""")||
||ESTR|Int32||XmlEnum("""ESTR""")||
||EONS|Int32||XmlEnum("""EONS""")||
||EONA|Int32||XmlEnum("""EONA""")||
||CZNA|Int32||XmlEnum("""CZNA""")||
||CORA|Int32||XmlEnum("""CORA""")||
||CIBO|Int32||XmlEnum("""CIBO""")||
||CDOR|Int32||XmlEnum("""CDOR""")||
||BCOL|Int32||XmlEnum("""BCOL""")||
||BUBO|Int32||XmlEnum("""BUBO""")||
||BBSW|Int32||XmlEnum("""BBSW""")||

---

## Value ISO20022.Colr019001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Colr019001.CalculationMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMP|Int32||XmlEnum("""COMP""")||
||SIMP|Int32||XmlEnum("""SIMP""")||

---

## Value ISO20022.Colr019001.CashAccountIdentification5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,IBAN))|

---

## Value ISO20022.Colr019001.CashMovement8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgtSvcPrvdrCshMvmntId|String||XmlElement()||
|+|ClntCshMvmntId|String||XmlElement()||
|+|CollMvmnt|String||XmlElement()||
|+|CshAcct|ISO20022.Colr019001.CashAccountIdentification5Choice||XmlElement()||
|+|CshAmt|ISO20022.Colr019001.ActiveCurrencyAndAmount||XmlElement()||
|+|CshMvmnt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CshAcct),validElement(CshAmt))|

---

## Value ISO20022.Colr019001.ClosingDate4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Colr019001.Date3Choice||XmlElement()||
|+|Dt|ISO20022.Colr019001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Colr019001.CollateralAmount18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ValSght|ISO20022.Colr019001.AmountAndDirection49||XmlElement()||
|+|TxAmtBrkdwn|global::System.Collections.Generic.List<ISO20022.Colr019001.CollateralTransactionAmountBreakdown2>||XmlElement()||
|+|IntrstPmtDely|String||XmlElement()||
|+|PmtFrqcy|ISO20022.Colr019001.Frequency38Choice||XmlElement()||
|+|CmpndSmplAcrlClctn|String||XmlElement()||
|+|Acrd|ISO20022.Colr019001.AmountAndDirection49||XmlElement()||
|+|Termntn|ISO20022.Colr019001.AmountAndDirection49||XmlElement()||
|+|Tx|ISO20022.Colr019001.AmountAndDirection49||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValSght),validList("""TxAmtBrkdwn""",TxAmtBrkdwn),validElement(TxAmtBrkdwn),validPattern("""IntrstPmtDely""",IntrstPmtDely,"""[0-9]{1,3}"""),validElement(PmtFrqcy),validElement(Acrd),validElement(Termntn),validElement(Tx))|

---

## Value ISO20022.Colr019001.CollateralDate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmDt|DateTime||XmlElement()||
|+|ReqdExctnDt|ISO20022.Colr019001.DateAndDateTime2Choice||XmlElement()||
|+|TradDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqdExctnDt))|

---

## Enum ISO20022.Colr019001.CollateralEntryType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Colr019001.CollateralParameters10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Colr019001.AdditionalInformation24||XmlElement()||
|+|RspnSts|ISO20022.Colr019001.ResponseStatus9Choice||XmlElement()||
|+|BsktIdAndElgbltySetPrfl|ISO20022.Colr019001.BasketIdentificationAndEligibilitySetProfile1||XmlElement()||
|+|MainTradgAcctCollstn|String||XmlElement()||
|+|FaildSttlmSlvtn|String||XmlElement()||
|+|AutomtcAllcn|String||XmlElement()||
|+|Prty|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|SttlmPrc|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|TrfTitl|String||XmlElement()||
|+|ValSghtMrgnRate|ISO20022.Colr019001.RateOrType1Choice||XmlElement()||
|+|CollSd|String||XmlElement()||
|+|XpsrTp|ISO20022.Colr019001.ExposureType23Choice||XmlElement()||
|+|CollInstrTp|ISO20022.Colr019001.CollateralTransactionType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(RspnSts),validElement(BsktIdAndElgbltySetPrfl),validElement(Prty),validElement(SttlmPrc),validElement(ValSghtMrgnRate),validElement(XpsrTp),validElement(CollInstrTp))|

---

## Value ISO20022.Colr019001.CollateralParties10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollAcct|ISO20022.Colr019001.SecuritiesAccount19||XmlElement()||
|+|TrptyAgt|ISO20022.Colr019001.PartyIdentification136||XmlElement()||
|+|ClntPtyB|ISO20022.Colr019001.PartyIdentificationAndAccount203||XmlElement()||
|+|PtyB|ISO20022.Colr019001.PartyIdentificationAndAccount203||XmlElement()||
|+|ClntPtyA|ISO20022.Colr019001.PartyIdentificationAndAccount202||XmlElement()||
|+|PtyA|ISO20022.Colr019001.PartyIdentificationAndAccount202||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollAcct),validElement(TrptyAgt),validElement(ClntPtyB),validElement(PtyB),validElement(ClntPtyA),validElement(PtyA))|

---

## Enum ISO20022.Colr019001.CollateralRole1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||GIVE|Int32||XmlEnum("""GIVE""")||

---

## Value ISO20022.Colr019001.CollateralTransactionAmountBreakdown2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prd|ISO20022.Colr019001.Period4Choice||XmlElement()||
|+|TxAmt|ISO20022.Colr019001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|LotNb|ISO20022.Colr019001.GenericIdentification178||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prd),validElement(TxAmt),validElement(LotNb))|

---

## Value ISO20022.Colr019001.CollateralTransactionType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr019001.CollateralTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TERM|Int32||XmlEnum("""TERM""")||
||RATA|Int32||XmlEnum("""RATA""")||
||PADJ|Int32||XmlEnum("""PADJ""")||
||MADJ|Int32||XmlEnum("""MADJ""")||
||INIT|Int32||XmlEnum("""INIT""")||
||DBVT|Int32||XmlEnum("""DBVT""")||
||DADJ|Int32||XmlEnum("""DADJ""")||
||CADJ|Int32||XmlEnum("""CADJ""")||
||CDTA|Int32||XmlEnum("""CDTA""")||
||AADJ|Int32||XmlEnum("""AADJ""")||

---

## Enum ISO20022.Colr019001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Colr019001.CrystallisationDay1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prd|String||XmlElement()||
|+|Day|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prd""",Prd,"""[0-9]{1,3}"""))|

---

## Value ISO20022.Colr019001.Date3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Enum ISO20022.Colr019001.DateType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Value ISO20022.Colr019001.DealTransactionDetails5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TermntnOptn|String||XmlElement()||
|+|OptnTp|ISO20022.Colr019001.OptionType6Choice||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|DayCntBsis|ISO20022.Colr019001.InterestComputationMethodFormat4Choice||XmlElement()||
|+|Sprd|Decimal||XmlElement()||
|+|OvrnghtFrqcyRateFxg|ISO20022.Colr019001.FrequencyRateFixing1Choice||XmlElement()||
|+|PricgRateAndIndx|ISO20022.Colr019001.RateOrName4Choice||XmlElement()||
|+|DealDtlsAmt|ISO20022.Colr019001.CollateralAmount18||XmlElement()||
|+|ClsgDt|ISO20022.Colr019001.ClosingDate4Choice||XmlElement()||
|+|MinNtcePrd|String||XmlElement()||
|+|CncntrtnLmt|String||XmlElement()||
|+|PlcOfTrad|ISO20022.Colr019001.PlaceOfTradeIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OptnTp),validElement(DayCntBsis),validElement(OvrnghtFrqcyRateFxg),validElement(PricgRateAndIndx),validElement(DealDtlsAmt),validElement(ClsgDt),validPattern("""MinNtcePrd""",MinNtcePrd,"""[0-9]{3}"""),validElement(PlcOfTrad))|

---

## Enum ISO20022.Colr019001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Colr019001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyCollTxInstr|ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyCollTxInstr))|

---

## Value ISO20022.Colr019001.DocumentNumber5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Colr019001.GenericIdentification36||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Enum ISO20022.Colr019001.EventFrequency12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONDE|Int32||XmlEnum("""ONDE""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||TWMN|Int32||XmlEnum("""TWMN""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||INDA|Int32||XmlEnum("""INDA""")||
||TOWK|Int32||XmlEnum("""TOWK""")||
||TOMN|Int32||XmlEnum("""TOMN""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||YEAR|Int32||XmlEnum("""YEAR""")||
||ADHO|Int32||XmlEnum("""ADHO""")||

---

## Enum ISO20022.Colr019001.ExposureType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGLD|Int32||XmlEnum("""MGLD""")||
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

## Value ISO20022.Colr019001.ExposureType23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Colr019001.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Colr019001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr019001.Frequency38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.FrequencyRateFixing1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NbOfDays|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NbOfDays""",NbOfDays,"""[0-9]{1,3}"""),validChoice(NbOfDays,Cd))|

---

## Enum ISO20022.Colr019001.FrequencyRateFixing1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRDC|Int32||XmlEnum("""PRDC""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||NONE|Int32||XmlEnum("""NONE""")||

---

## Value ISO20022.Colr019001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr019001.GenericIdentification178


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr019001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Colr019001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr019001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.IdentificationType42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr019001.InterestComputationMethod2Code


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

## Value ISO20022.Colr019001.InterestComputationMethodFormat4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr019001.InterestRateIndexTenor2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TOWK|Int32||XmlEnum("""TOWK""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||OVNG|Int32||XmlEnum("""OVNG""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||FOMN|Int32||XmlEnum("""FOMN""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||TOMN|Int32||XmlEnum("""TOMN""")||
||YEAR|Int32||XmlEnum("""YEAR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||INDA|Int32||XmlEnum("""INDA""")||

---

## Value ISO20022.Colr019001.Linkages58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Refs|ISO20022.Colr019001.References70Choice||XmlElement()||
|+|MsgNb|ISO20022.Colr019001.DocumentNumber5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Refs),validElement(MsgNb))|

---

## Value ISO20022.Colr019001.MarketIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Colr019001.MarketIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Colr019001.MarketType8Choice||XmlElement()||
|+|Id|ISO20022.Colr019001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Enum ISO20022.Colr019001.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Value ISO20022.Colr019001.MarketType8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr019001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Colr019001.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Colr019001.OptionType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Colr019001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr019001.OtherParties38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Invstr|global::System.Collections.Generic.List<ISO20022.Colr019001.PartyIdentification149>||XmlElement()||
|+|Issr|ISO20022.Colr019001.PartyIdentification136||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Invstr""",Invstr),validElement(Invstr),validElement(Issr))|

---

## Value ISO20022.Colr019001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Colr019001.PartyIdentification120Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr019001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Colr019001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr019001.PartyIdentification134Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Colr019001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Colr019001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr019001.PartyIdentification136


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr019001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr019001.PartyIdentification149


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr019001.PartyIdentification134Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr019001.PartyIdentificationAndAccount202


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Colr019001.TradingPartyCapacity5Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Colr019001.PartyIdentification136||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr019001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr019001.SecuritiesAccount19||XmlElement()||
|+|AltrnId|ISO20022.Colr019001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr019001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(AcctOwnr),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr019001.PartyIdentificationAndAccount203


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Colr019001.TradingPartyCapacity5Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr019001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr019001.SecuritiesAccount19||XmlElement()||
|+|AltrnId|ISO20022.Colr019001.AlternatePartyIdentification7||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Colr019001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AltrnId),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Colr019001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr019001.Period4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Colr019001.Period2||XmlElement()||
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validChoice(FrDtToDt,ToDt,FrDt,Dt))|

---

## Value ISO20022.Colr019001.PlaceOfTradeIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Colr019001.MarketIdentification84||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Value ISO20022.Colr019001.PostalAddress1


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

## Value ISO20022.Colr019001.RateOrName4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateIndxDtls|ISO20022.Colr019001.RateTypeAndLookback2||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateIndxDtls),validChoice(RateIndxDtls,Rate))|

---

## Value ISO20022.Colr019001.RateOrType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Colr019001.GenericIdentification1||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validChoice(Tp,Rate))|

---

## Value ISO20022.Colr019001.RateTypeAndLookback2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|Tnr|String||XmlElement()||
|+|CrstllstnDt|ISO20022.Colr019001.CrystallisationDay1||XmlElement()||
|+|LookBckDays|String||XmlElement()||
|+|Tp|ISO20022.Colr019001.BenchmarkCurveName13Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(CrstllstnDt),validPattern("""LookBckDays""",LookBckDays,"""[0-9]{1,3}"""),validElement(Tp))|

---

## Value ISO20022.Colr019001.References70Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(TrptyAgtSvcPrvdrCollInstrId,ClntCollInstrId))|

---

## Enum ISO20022.Colr019001.RepoTerminationOption1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ETSB|Int32||XmlEnum("""ETSB""")||
||EGRN|Int32||XmlEnum("""EGRN""")||

---

## Enum ISO20022.Colr019001.ResponseStatus2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DKNY|Int32||XmlEnum("""DKNY""")||
||CONF|Int32||XmlEnum("""CONF""")||

---

## Value ISO20022.Colr019001.ResponseStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr019001.SecuritiesMovement9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgtSvcPrvdrSctiesMvmntId|String||XmlElement()||
|+|ClntSctiesMvmntId|String||XmlElement()||
|+|CollMvmnt|String||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr019001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Colr019001.SecuritiesAccount19||XmlElement()||
|+|Qty|ISO20022.Colr019001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Colr019001.SecurityIdentification19||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(Qty),validElement(FinInstrmId))|

---

## Value ISO20022.Colr019001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Colr019001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Colr019001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr019001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr019001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Colr019001.TradingCapacity7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIN|Int32||XmlEnum("""PRIN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Value ISO20022.Colr019001.TradingPartyCapacity5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr019001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr019001.TransactionIdentifications45


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmonTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|ClntCollTxId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr019001.SupplementaryData1>||XmlElement()||
|#|OthrPties|ISO20022.Colr019001.OtherParties38||XmlElement()||
|#|CshMvmnt|global::System.Collections.Generic.List<ISO20022.Colr019001.CashMovement8>||XmlElement()||
|#|SctiesMvmnt|global::System.Collections.Generic.List<ISO20022.Colr019001.SecuritiesMovement9>||XmlElement()||
|#|DealTxDt|ISO20022.Colr019001.CollateralDate2||XmlElement()||
|#|DealTxDtls|ISO20022.Colr019001.DealTransactionDetails5||XmlElement()||
|#|CollPties|ISO20022.Colr019001.CollateralParties10||XmlElement()||
|#|GnlParams|ISO20022.Colr019001.CollateralParameters10||XmlElement()||
|#|Pgntn|ISO20022.Colr019001.Pagination1||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Colr019001.Linkages58>||XmlElement()||
|#|TxInstrId|ISO20022.Colr019001.TransactionIdentifications45||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrPties),validList("""CshMvmnt""",CshMvmnt),validElement(CshMvmnt),validList("""SctiesMvmnt""",SctiesMvmnt),validElement(SctiesMvmnt),validElement(DealTxDt),validElement(DealTxDtls),validElement(CollPties),validElement(GnlParams),validElement(Pgntn),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(TxInstrId))|

---

## Enum ISO20022.Colr019001.TypeOfIdentification1Code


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

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = this|
||Tos|Hiperspace.Edge|||To = this|

