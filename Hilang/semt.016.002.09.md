# semt.016.002.09
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt016002.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt016002.AmountAndDirection55 {
        + FXDtls  : ISO20022.Semt016002.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Semt016002.AmountAndDirection55 *-- ISO20022.Semt016002.ForeignExchangeTerms23
    ISO20022.Semt016002.AmountAndDirection55 *-- ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt016002.AmountAndDirection55 *-- ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount
    class ISO20022.Semt016002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Semt016002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt016002.BlockChainAddressWallet7 *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.ClassificationType33Choice {
        + AltrnClssfctn  : ISO20022.Semt016002.GenericIdentification86
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Semt016002.ClassificationType33Choice *-- ISO20022.Semt016002.GenericIdentification86
    class ISO20022.Semt016002.CorporateActionEventType101Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.CorporateActionEventType101Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.CorporateActionEventType33Code {
        TNDP = 
        INFO = 
        MTNG = 
        ACCU = 
        WRTH = 
        WTRC = 
        EXWA = 
        SUSP = 
        DLST = 
        TEND = 
        TREC = 
        SPLF = 
        DVSE = 
        SOFF = 
        SMAL = 
        SHPR = 
        DVSC = 
        RHTS = 
        SPLR = 
        BIDS = 
        REMK = 
        REDO = 
        BPUT = 
        PRIO = 
        PDEF = 
        PLAC = 
        PINK = 
        PRED = 
        PCAL = 
        PARI = 
        OTHR = 
        ODLT = 
        CERT = 
        NOOF = 
        MRGR = 
        EXTM = 
        LIQU = 
        RHDI = 
        INTR = 
        PPMT = 
        INCR = 
        MCAL = 
        REDM = 
        EXOF = 
        DTCH = 
        DRAW = 
        DRIP = 
        DVOP = 
        DSCL = 
        DETI = 
        DECR = 
        CREV = 
        CONV = 
        CONS = 
        CLSA = 
        COOP = 
        CHAN = 
        DVCA = 
        DRCA = 
        CAPI = 
        CAPG = 
        CAPD = 
        EXRI = 
        BONU = 
        DFLT = 
        BRUP = 
        ATTI = 
        ACTV = 
    }
    class ISO20022.Semt016002.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Semt016002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt016002.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Semt016002.EventFrequency3Code {
        WEEK = 
        SEMI = 
        QUTR = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Semt016002.EventFrequency4Code {
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Semt016002.FinancialInstrumentAttributes119 {
        + FinInstrmAttrAddtlDtls  : String
        + UndrlygFinInstrmId  : global::System.Collections.Generic.List~ISO20022.Semt016002.SecurityIdentification32~
        + CtrctSz  : ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
        + MinNmnlQty  : ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
        + StrkPric  : ISO20022.Semt016002.Price3
        + ConvsPric  : ISO20022.Semt016002.Price3
        + SbcptPric  : ISO20022.Semt016002.Price3
        + ExrcPric  : ISO20022.Semt016002.Price3
        + MktOrIndctvPric  : ISO20022.Semt016002.PriceType5Choice
        + PutblInd  : String
        + CllblInd  : String
        + VarblRateInd  : String
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Semt016002.QuantityBreakdown64~
        + PoolNb  : ISO20022.Semt016002.GenericIdentification39
        + CpnAttchdNb  : ISO20022.Semt016002.Number23Choice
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
        + OptnTp  : ISO20022.Semt016002.OptionType7Choice
        + OptnStyle  : ISO20022.Semt016002.OptionStyle9Choice
        + ClssfctnTp  : ISO20022.Semt016002.ClassificationType33Choice
        + VarblRateChngFrqcy  : ISO20022.Semt016002.Frequency27Choice
        + PmtSts  : ISO20022.Semt016002.SecuritiesPaymentStatus6Choice
        + PmtFrqcy  : ISO20022.Semt016002.Frequency27Choice
        + RegnForm  : ISO20022.Semt016002.FormOfSecurity7Choice
        + DayCntBsis  : ISO20022.Semt016002.InterestComputationMethodFormat5Choice
        + PlcOfListg  : ISO20022.Semt016002.MarketIdentification4Choice
    }
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.SecurityIdentification32
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Price3
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Price3
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Price3
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Price3
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.PriceType5Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.QuantityBreakdown64
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.GenericIdentification39
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Number23Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.OptionType7Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.OptionStyle9Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.ClassificationType33Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Frequency27Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.SecuritiesPaymentStatus6Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.Frequency27Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.FormOfSecurity7Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.InterestComputationMethodFormat5Choice
    ISO20022.Semt016002.FinancialInstrumentAttributes119 *-- ISO20022.Semt016002.MarketIdentification4Choice
    class ISO20022.Semt016002.FinancialInstrumentDetails44 {
        + SubBal  : global::System.Collections.Generic.List~ISO20022.Semt016002.IntraPositionDetails63~
        + FinInstrmAttrbts  : ISO20022.Semt016002.FinancialInstrumentAttributes119
        + FinInstrmId  : ISO20022.Semt016002.SecurityIdentification20
    }
    ISO20022.Semt016002.FinancialInstrumentDetails44 *-- ISO20022.Semt016002.IntraPositionDetails63
    ISO20022.Semt016002.FinancialInstrumentDetails44 *-- ISO20022.Semt016002.FinancialInstrumentAttributes119
    ISO20022.Semt016002.FinancialInstrumentDetails44 *-- ISO20022.Semt016002.SecurityIdentification20
    class ISO20022.Semt016002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Semt016002.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Semt016002.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Semt016002.ForeignExchangeTerms23 *-- ISO20022.Semt016002.ActiveCurrencyAndAmount
    class ISO20022.Semt016002.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Semt016002.FormOfSecurity7Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.FormOfSecurity7Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.Frequency26Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.Frequency26Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.Frequency27Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.Frequency27Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.GenericIdentification18 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Semt016002.GenericIdentification39 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Semt016002.GenericIdentification47
    }
    ISO20022.Semt016002.GenericIdentification85 *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016002.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt016002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt016002.InterestComputationMethod2Code {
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
    class ISO20022.Semt016002.InterestComputationMethodFormat5Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.InterestComputationMethodFormat5Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.IntraPositionDetails63 {
        + IntraPosMvmnt  : global::System.Collections.Generic.List~ISO20022.Semt016002.IntraPositionMovementDetails20~
        + BalFr  : ISO20022.Semt016002.SecuritiesBalanceType8Choice
        + SfkpgPlc  : ISO20022.Semt016002.SafekeepingPlaceFormat39Choice
    }
    ISO20022.Semt016002.IntraPositionDetails63 *-- ISO20022.Semt016002.IntraPositionMovementDetails20
    ISO20022.Semt016002.IntraPositionDetails63 *-- ISO20022.Semt016002.SecuritiesBalanceType8Choice
    ISO20022.Semt016002.IntraPositionDetails63 *-- ISO20022.Semt016002.SafekeepingPlaceFormat39Choice
    class ISO20022.Semt016002.IntraPositionMovementDetails20 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt016002.SupplementaryData1~
        + InstrPrcgAddtlDtls  : String
        + CollMntrAmt  : ISO20022.Semt016002.AmountAndDirection55
        + CorpActnEvtTp  : ISO20022.Semt016002.CorporateActionEventType101Choice
        + AckdStsTmStmp  : DateTime
        + AvlblDt  : ISO20022.Semt016002.DateAndDateTime2Choice
        + SttlmDt  : ISO20022.Semt016002.DateAndDateTime2Choice
        + BalTo  : ISO20022.Semt016002.SecuritiesBalanceType8Choice
        + SctiesSubBalId  : ISO20022.Semt016002.GenericIdentification39
        + RmngToBeSttldQty  : ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
        + PrevslySttldQty  : ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
        + SttldQty  : ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
        + Id  : ISO20022.Semt016002.References75Choice
    }
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.SupplementaryData1
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.AmountAndDirection55
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.CorporateActionEventType101Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.DateAndDateTime2Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.DateAndDateTime2Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.SecuritiesBalanceType8Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.GenericIdentification39
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt016002.IntraPositionMovementDetails20 *-- ISO20022.Semt016002.References75Choice
    class ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 {
        # FinInstrm  : global::System.Collections.Generic.List~ISO20022.Semt016002.FinancialInstrumentDetails44~
        # BlckChainAdrOrWllt  : ISO20022.Semt016002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt016002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt016002.PartyIdentification136Choice
        # StmtGnlDtls  : ISO20022.Semt016002.Statement81
        # Pgntn  : ISO20022.Semt016002.Pagination1
    }
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.FinancialInstrumentDetails44
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.BlockChainAddressWallet7
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.SecuritiesAccount30
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.PartyIdentification136Choice
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.Statement81
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.Pagination1
    class ISO20022.Semt016002.MarketIdentification4Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Semt016002.Number23Choice {
        + Lng  : ISO20022.Semt016002.GenericIdentification18
        + Shrt  : String
    }
    ISO20022.Semt016002.Number23Choice *-- ISO20022.Semt016002.GenericIdentification18
    class ISO20022.Semt016002.Number3Choice {
        + Lng  : String
        + Shrt  : String
    }
    class ISO20022.Semt016002.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Semt016002.OptionStyle9Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.OptionStyle9Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Semt016002.OptionType7Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.OptionType7Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.OtherIdentification2 {
        + Tp  : ISO20022.Semt016002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt016002.OtherIdentification2 *-- ISO20022.Semt016002.IdentificationSource4Choice
    class ISO20022.Semt016002.OtherIdentification3 {
        + Tp  : ISO20022.Semt016002.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt016002.OtherIdentification3 *-- ISO20022.Semt016002.IdentificationSource3Choice
    class ISO20022.Semt016002.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt016002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Semt016002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Semt016002.PartyIdentification136Choice *-- ISO20022.Semt016002.GenericIdentification84
    class ISO20022.Semt016002.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Semt016002.Period7Choice {
        + FrDtToDt  : ISO20022.Semt016002.Period2
        + FrDtTmToDtTm  : ISO20022.Semt016002.DateTimePeriod1
    }
    ISO20022.Semt016002.Period7Choice *-- ISO20022.Semt016002.Period2
    ISO20022.Semt016002.Period7Choice *-- ISO20022.Semt016002.DateTimePeriod1
    class ISO20022.Semt016002.Price3 {
        + Val  : ISO20022.Semt016002.PriceRateOrAmount1Choice
        + Tp  : ISO20022.Semt016002.YieldedOrValueType1Choice
    }
    ISO20022.Semt016002.Price3 *-- ISO20022.Semt016002.PriceRateOrAmount1Choice
    ISO20022.Semt016002.Price3 *-- ISO20022.Semt016002.YieldedOrValueType1Choice
    class ISO20022.Semt016002.PriceRateOrAmount1Choice {
        + Amt  : ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Semt016002.PriceRateOrAmount1Choice *-- ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Semt016002.PriceType5Choice {
        + Indctv  : ISO20022.Semt016002.Price3
        + Mkt  : ISO20022.Semt016002.Price3
    }
    ISO20022.Semt016002.PriceType5Choice *-- ISO20022.Semt016002.Price3
    ISO20022.Semt016002.PriceType5Choice *-- ISO20022.Semt016002.Price3
    class ISO20022.Semt016002.PriceValueType1Code {
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Semt016002.QuantityBreakdown64 {
        + LotQty  : ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
        + LotNb  : ISO20022.Semt016002.GenericIdentification39
    }
    ISO20022.Semt016002.QuantityBreakdown64 *-- ISO20022.Semt016002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt016002.QuantityBreakdown64 *-- ISO20022.Semt016002.GenericIdentification39
    class ISO20022.Semt016002.References75Choice {
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + PoolId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt016002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Semt016002.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Semt016002.SafekeepingPlaceFormat39Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification85
        + TpAndId  : ISO20022.Semt016002.SafekeepingPlaceTypeAndIdentification1
        + Ctry  : String
        + Id  : ISO20022.Semt016002.SafekeepingPlaceTypeAndText15
    }
    ISO20022.Semt016002.SafekeepingPlaceFormat39Choice *-- ISO20022.Semt016002.GenericIdentification85
    ISO20022.Semt016002.SafekeepingPlaceFormat39Choice *-- ISO20022.Semt016002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Semt016002.SafekeepingPlaceFormat39Choice *-- ISO20022.Semt016002.SafekeepingPlaceTypeAndText15
    class ISO20022.Semt016002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Semt016002.SafekeepingPlaceTypeAndText15 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Semt016002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Semt016002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt016002.SecuritiesAccount30 *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.SecuritiesBalanceType11Code {
        LODE = 
        QUAS = 
        ISSU = 
        UNRG = 
        SPOS = 
        NOMI = 
        DIRT = 
        CLEN = 
        DRAW = 
        TRAN = 
        OTHR = 
        RSTR = 
        REGO = 
        PLED = 
        PEDA = 
        PECA = 
        MARG = 
        LOAN = 
        COLA = 
        COLO = 
        COLI = 
        BORR = 
        BLOV = 
        BLOT = 
        BLCA = 
        AVAI = 
        AWAS = 
        BLOK = 
    }
    class ISO20022.Semt016002.SecuritiesBalanceType8Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.SecuritiesBalanceType8Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.SecuritiesPaymentStatus1Code {
        PART = 
        NILL = 
        FULL = 
    }
    class ISO20022.Semt016002.SecuritiesPaymentStatus6Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.SecuritiesPaymentStatus6Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt016002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Semt016002.SecurityIdentification20 *-- ISO20022.Semt016002.OtherIdentification2
    class ISO20022.Semt016002.SecurityIdentification32 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt016002.OtherIdentification3~
        + ISIN  : String
    }
    ISO20022.Semt016002.SecurityIdentification32 *-- ISO20022.Semt016002.OtherIdentification3
    class ISO20022.Semt016002.Statement81 {
        + ActvtyInd  : String
        + UpdTp  : ISO20022.Semt016002.UpdateType16Choice
        + Frqcy  : ISO20022.Semt016002.Frequency26Choice
        + StmtPrd  : ISO20022.Semt016002.Period7Choice
        + StmtId  : String
        + QryRef  : String
        + RptNb  : ISO20022.Semt016002.Number3Choice
    }
    ISO20022.Semt016002.Statement81 *-- ISO20022.Semt016002.UpdateType16Choice
    ISO20022.Semt016002.Statement81 *-- ISO20022.Semt016002.Frequency26Choice
    ISO20022.Semt016002.Statement81 *-- ISO20022.Semt016002.Period7Choice
    ISO20022.Semt016002.Statement81 *-- ISO20022.Semt016002.Number3Choice
    class ISO20022.Semt016002.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Semt016002.SupplementaryData1 {
        + Envlp  : ISO20022.Semt016002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt016002.SupplementaryData1 *-- ISO20022.Semt016002.SupplementaryDataEnvelope1
    class ISO20022.Semt016002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt016002.UpdateType16Choice {
        + Prtry  : ISO20022.Semt016002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt016002.UpdateType16Choice *-- ISO20022.Semt016002.GenericIdentification47
    class ISO20022.Semt016002.YieldedOrValueType1Choice {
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

## Value ISO20022.Semt016002.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt016002.AmountAndDirection55


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Semt016002.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Semt016002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Semt016002.ClassificationType33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Semt016002.GenericIdentification86||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6}"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Value ISO20022.Semt016002.CorporateActionEventType101Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016002.CorporateActionEventType33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TNDP|Int32||XmlEnum("""TNDP""")||
||INFO|Int32||XmlEnum("""INFO""")||
||MTNG|Int32||XmlEnum("""MTNG""")||
||ACCU|Int32||XmlEnum("""ACCU""")||
||WRTH|Int32||XmlEnum("""WRTH""")||
||WTRC|Int32||XmlEnum("""WTRC""")||
||EXWA|Int32||XmlEnum("""EXWA""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||DLST|Int32||XmlEnum("""DLST""")||
||TEND|Int32||XmlEnum("""TEND""")||
||TREC|Int32||XmlEnum("""TREC""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||SMAL|Int32||XmlEnum("""SMAL""")||
||SHPR|Int32||XmlEnum("""SHPR""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||RHTS|Int32||XmlEnum("""RHTS""")||
||SPLR|Int32||XmlEnum("""SPLR""")||
||BIDS|Int32||XmlEnum("""BIDS""")||
||REMK|Int32||XmlEnum("""REMK""")||
||REDO|Int32||XmlEnum("""REDO""")||
||BPUT|Int32||XmlEnum("""BPUT""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||PDEF|Int32||XmlEnum("""PDEF""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PINK|Int32||XmlEnum("""PINK""")||
||PRED|Int32||XmlEnum("""PRED""")||
||PCAL|Int32||XmlEnum("""PCAL""")||
||PARI|Int32||XmlEnum("""PARI""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||CERT|Int32||XmlEnum("""CERT""")||
||NOOF|Int32||XmlEnum("""NOOF""")||
||MRGR|Int32||XmlEnum("""MRGR""")||
||EXTM|Int32||XmlEnum("""EXTM""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||RHDI|Int32||XmlEnum("""RHDI""")||
||INTR|Int32||XmlEnum("""INTR""")||
||PPMT|Int32||XmlEnum("""PPMT""")||
||INCR|Int32||XmlEnum("""INCR""")||
||MCAL|Int32||XmlEnum("""MCAL""")||
||REDM|Int32||XmlEnum("""REDM""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DSCL|Int32||XmlEnum("""DSCL""")||
||DETI|Int32||XmlEnum("""DETI""")||
||DECR|Int32||XmlEnum("""DECR""")||
||CREV|Int32||XmlEnum("""CREV""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CONS|Int32||XmlEnum("""CONS""")||
||CLSA|Int32||XmlEnum("""CLSA""")||
||COOP|Int32||XmlEnum("""COOP""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DRCA|Int32||XmlEnum("""DRCA""")||
||CAPI|Int32||XmlEnum("""CAPI""")||
||CAPG|Int32||XmlEnum("""CAPG""")||
||CAPD|Int32||XmlEnum("""CAPD""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||BONU|Int32||XmlEnum("""BONU""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||BRUP|Int32||XmlEnum("""BRUP""")||
||ATTI|Int32||XmlEnum("""ATTI""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Enum ISO20022.Semt016002.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Semt016002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Semt016002.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Semt016002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraPosMvmntPstngRpt|ISO20022.Semt016002.IntraPositionMovementPostingReport002V09||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntraPosMvmntPstngRpt))|

---

## Enum ISO20022.Semt016002.EventFrequency3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Enum ISO20022.Semt016002.EventFrequency4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Semt016002.FinancialInstrumentAttributes119


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmAttrAddtlDtls|String||XmlElement()||
|+|UndrlygFinInstrmId|global::System.Collections.Generic.List<ISO20022.Semt016002.SecurityIdentification32>||XmlElement()||
|+|CtrctSz|ISO20022.Semt016002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Semt016002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|StrkPric|ISO20022.Semt016002.Price3||XmlElement()||
|+|ConvsPric|ISO20022.Semt016002.Price3||XmlElement()||
|+|SbcptPric|ISO20022.Semt016002.Price3||XmlElement()||
|+|ExrcPric|ISO20022.Semt016002.Price3||XmlElement()||
|+|MktOrIndctvPric|ISO20022.Semt016002.PriceType5Choice||XmlElement()||
|+|PutblInd|String||XmlElement()||
|+|CllblInd|String||XmlElement()||
|+|VarblRateInd|String||XmlElement()||
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Semt016002.QuantityBreakdown64>||XmlElement()||
|+|PoolNb|ISO20022.Semt016002.GenericIdentification39||XmlElement()||
|+|CpnAttchdNb|ISO20022.Semt016002.Number23Choice||XmlElement()||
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
|+|OptnTp|ISO20022.Semt016002.OptionType7Choice||XmlElement()||
|+|OptnStyle|ISO20022.Semt016002.OptionStyle9Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Semt016002.ClassificationType33Choice||XmlElement()||
|+|VarblRateChngFrqcy|ISO20022.Semt016002.Frequency27Choice||XmlElement()||
|+|PmtSts|ISO20022.Semt016002.SecuritiesPaymentStatus6Choice||XmlElement()||
|+|PmtFrqcy|ISO20022.Semt016002.Frequency27Choice||XmlElement()||
|+|RegnForm|ISO20022.Semt016002.FormOfSecurity7Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Semt016002.InterestComputationMethodFormat5Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Semt016002.MarketIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FinInstrmAttrAddtlDtls""",FinInstrmAttrAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validList("""UndrlygFinInstrmId""",UndrlygFinInstrmId),validElement(UndrlygFinInstrmId),validElement(CtrctSz),validElement(MinNmnlQty),validElement(StrkPric),validElement(ConvsPric),validElement(SbcptPric),validElement(ExrcPric),validElement(MktOrIndctvPric),validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(PoolNb),validElement(CpnAttchdNb),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3}"""),validElement(OptnTp),validElement(OptnStyle),validElement(ClssfctnTp),validElement(VarblRateChngFrqcy),validElement(PmtSts),validElement(PmtFrqcy),validElement(RegnForm),validElement(DayCntBsis),validElement(PlcOfListg))|

---

## Value ISO20022.Semt016002.FinancialInstrumentDetails44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubBal|global::System.Collections.Generic.List<ISO20022.Semt016002.IntraPositionDetails63>||XmlElement()||
|+|FinInstrmAttrbts|ISO20022.Semt016002.FinancialInstrumentAttributes119||XmlElement()||
|+|FinInstrmId|ISO20022.Semt016002.SecurityIdentification20||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""SubBal""",SubBal),validList("""SubBal""",SubBal),validElement(SubBal),validElement(FinInstrmAttrbts),validElement(FinInstrmId))|

---

## Value ISO20022.Semt016002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Semt016002.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Semt016002.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Semt016002.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Semt016002.FormOfSecurity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.Frequency26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.Frequency27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.GenericIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt016002.GenericIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""([^/]+/)+([^/]+)\|([^/]*)"""),validPattern("""Id""",Id,"""([^/]+/)+([^/]+)\|([^/]*)"""))|

---

## Value ISO20022.Semt016002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt016002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt016002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Semt016002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt016002.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016002.InterestComputationMethod2Code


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

## Value ISO20022.Semt016002.InterestComputationMethodFormat5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.IntraPositionDetails63


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraPosMvmnt|global::System.Collections.Generic.List<ISO20022.Semt016002.IntraPositionMovementDetails20>||XmlElement()||
|+|BalFr|ISO20022.Semt016002.SecuritiesBalanceType8Choice||XmlElement()||
|+|SfkpgPlc|ISO20022.Semt016002.SafekeepingPlaceFormat39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""IntraPosMvmnt""",IntraPosMvmnt),validList("""IntraPosMvmnt""",IntraPosMvmnt),validElement(IntraPosMvmnt),validElement(BalFr),validElement(SfkpgPlc))|

---

## Value ISO20022.Semt016002.IntraPositionMovementDetails20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt016002.SupplementaryData1>||XmlElement()||
|+|InstrPrcgAddtlDtls|String||XmlElement()||
|+|CollMntrAmt|ISO20022.Semt016002.AmountAndDirection55||XmlElement()||
|+|CorpActnEvtTp|ISO20022.Semt016002.CorporateActionEventType101Choice||XmlElement()||
|+|AckdStsTmStmp|DateTime||XmlElement()||
|+|AvlblDt|ISO20022.Semt016002.DateAndDateTime2Choice||XmlElement()||
|+|SttlmDt|ISO20022.Semt016002.DateAndDateTime2Choice||XmlElement()||
|+|BalTo|ISO20022.Semt016002.SecuritiesBalanceType8Choice||XmlElement()||
|+|SctiesSubBalId|ISO20022.Semt016002.GenericIdentification39||XmlElement()||
|+|RmngToBeSttldQty|ISO20022.Semt016002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|PrevslySttldQty|ISO20022.Semt016002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|SttldQty|ISO20022.Semt016002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|Id|ISO20022.Semt016002.References75Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validPattern("""InstrPrcgAddtlDtls""",InstrPrcgAddtlDtls,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350}"""),validElement(CollMntrAmt),validElement(CorpActnEvtTp),validElement(AvlblDt),validElement(SttlmDt),validElement(BalTo),validElement(SctiesSubBalId),validElement(RmngToBeSttldQty),validElement(PrevslySttldQty),validElement(SttldQty),validElement(Id))|

---

## Entity ISO20022.Semt016002.IntraPositionMovementPostingReport002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FinInstrm|global::System.Collections.Generic.List<ISO20022.Semt016002.FinancialInstrumentDetails44>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt016002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt016002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt016002.PartyIdentification136Choice||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt016002.Statement81||XmlElement()||
|#|Pgntn|ISO20022.Semt016002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FinInstrm""",FinInstrm),validElement(FinInstrm),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

---

## Value ISO20022.Semt016002.MarketIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4)"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Semt016002.Number23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|ISO20022.Semt016002.GenericIdentification18||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lng),validPattern("""Shrt""",Shrt,"""[0-9]{3)"""),validChoice(Lng,Shrt))|

---

## Value ISO20022.Semt016002.Number3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|String||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lng""",Lng,"""[0-9]{5)"""),validPattern("""Shrt""",Shrt,"""[0-9]{3)"""),validChoice(Lng,Shrt))|

---

## Enum ISO20022.Semt016002.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Value ISO20022.Semt016002.OptionStyle9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016002.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Semt016002.OptionType7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt016002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Semt016002.OtherIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt016002.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Semt016002.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Semt016002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt016002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Semt016002.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016002.Period7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Semt016002.Period2||XmlElement()||
|+|FrDtTmToDtTm|ISO20022.Semt016002.DateTimePeriod1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validElement(FrDtTmToDtTm),validChoice(FrDtToDt,FrDtTmToDtTm))|

---

## Value ISO20022.Semt016002.Price3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Semt016002.PriceRateOrAmount1Choice||XmlElement()||
|+|Tp|ISO20022.Semt016002.YieldedOrValueType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Semt016002.PriceRateOrAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Value ISO20022.Semt016002.PriceType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indctv|ISO20022.Semt016002.Price3||XmlElement()||
|+|Mkt|ISO20022.Semt016002.Price3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indctv),validElement(Mkt),validChoice(Indctv,Mkt))|

---

## Enum ISO20022.Semt016002.PriceValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Semt016002.QuantityBreakdown64


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LotQty|ISO20022.Semt016002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|LotNb|ISO20022.Semt016002.GenericIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LotQty),validElement(LotNb))|

---

## Value ISO20022.Semt016002.References75Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CtrPtyMktInfrstrctrTxId""",CtrPtyMktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validChoice(PrcrTxId,CtrPtyMktInfrstrctrTxId,MktInfrstrctrTxId,PoolId,AcctSvcrTxId,AcctOwnrTxId))|

---

## Value ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Semt016002.RestrictedFINActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Semt016002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Semt016002.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Semt016002.SafekeepingPlaceFormat39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Semt016002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Semt016002.SafekeepingPlaceTypeAndText15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,Ctry,Id))|

---

## Value ISO20022.Semt016002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Semt016002.SafekeepingPlaceTypeAndText15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt016002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35)"""))|

---

## Enum ISO20022.Semt016002.SecuritiesBalanceType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LODE|Int32||XmlEnum("""LODE""")||
||QUAS|Int32||XmlEnum("""QUAS""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||UNRG|Int32||XmlEnum("""UNRG""")||
||SPOS|Int32||XmlEnum("""SPOS""")||
||NOMI|Int32||XmlEnum("""NOMI""")||
||DIRT|Int32||XmlEnum("""DIRT""")||
||CLEN|Int32||XmlEnum("""CLEN""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||RSTR|Int32||XmlEnum("""RSTR""")||
||REGO|Int32||XmlEnum("""REGO""")||
||PLED|Int32||XmlEnum("""PLED""")||
||PEDA|Int32||XmlEnum("""PEDA""")||
||PECA|Int32||XmlEnum("""PECA""")||
||MARG|Int32||XmlEnum("""MARG""")||
||LOAN|Int32||XmlEnum("""LOAN""")||
||COLA|Int32||XmlEnum("""COLA""")||
||COLO|Int32||XmlEnum("""COLO""")||
||COLI|Int32||XmlEnum("""COLI""")||
||BORR|Int32||XmlEnum("""BORR""")||
||BLOV|Int32||XmlEnum("""BLOV""")||
||BLOT|Int32||XmlEnum("""BLOT""")||
||BLCA|Int32||XmlEnum("""BLCA""")||
||AVAI|Int32||XmlEnum("""AVAI""")||
||AWAS|Int32||XmlEnum("""AWAS""")||
||BLOK|Int32||XmlEnum("""BLOK""")||

---

## Value ISO20022.Semt016002.SecuritiesBalanceType8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016002.SecuritiesPaymentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||NILL|Int32||XmlEnum("""NILL""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Semt016002.SecuritiesPaymentStatus6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt016002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Semt016002.SecurityIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt016002.OtherIdentification3>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Semt016002.Statement81


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtyInd|String||XmlElement()||
|+|UpdTp|ISO20022.Semt016002.UpdateType16Choice||XmlElement()||
|+|Frqcy|ISO20022.Semt016002.Frequency26Choice||XmlElement()||
|+|StmtPrd|ISO20022.Semt016002.Period7Choice||XmlElement()||
|+|StmtId|String||XmlElement()||
|+|QryRef|String||XmlElement()||
|+|RptNb|ISO20022.Semt016002.Number3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UpdTp),validElement(Frqcy),validElement(StmtPrd),validPattern("""StmtId""",StmtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""QryRef""",QryRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(RptNb))|

---

## Enum ISO20022.Semt016002.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt016002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt016002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt016002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016002.UpdateType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016002.YieldedOrValueType1Choice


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

