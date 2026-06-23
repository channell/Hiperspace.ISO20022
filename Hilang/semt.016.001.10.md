# semt.016.001.10
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt016001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt016001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt016001.AmountAndDirection44 {
        + FXDtls  : ISO20022.Semt016001.ForeignExchangeTerms23
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Semt016001.AmountAndDirection44 *-- ISO20022.Semt016001.ForeignExchangeTerms23
    ISO20022.Semt016001.AmountAndDirection44 *-- ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt016001.AmountAndDirection44 *-- ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Semt016001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Semt016001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt016001.BlockChainAddressWallet3 *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.ClassificationType32Choice {
        + AltrnClssfctn  : ISO20022.Semt016001.GenericIdentification36
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Semt016001.ClassificationType32Choice *-- ISO20022.Semt016001.GenericIdentification36
    class ISO20022.Semt016001.CorporateActionEventType110Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.CorporateActionEventType110Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.CorporateActionEventType38Code {
        RCLA = 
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
    class ISO20022.Semt016001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Semt016001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt016001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Semt016001.EventFrequency3Code {
        WEEK = 
        SEMI = 
        QUTR = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Semt016001.EventFrequency4Code {
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Semt016001.FinancialInstrumentAttributes112 {
        + FinInstrmAttrAddtlDtls  : String
        + UndrlygFinInstrmId  : global::System.Collections.Generic.List~ISO20022.Semt016001.SecurityIdentification19~
        + CtrctSz  : ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
        + MinNmnlQty  : ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
        + StrkPric  : ISO20022.Semt016001.Price7
        + ConvsPric  : ISO20022.Semt016001.Price7
        + SbcptPric  : ISO20022.Semt016001.Price7
        + ExrcPric  : ISO20022.Semt016001.Price7
        + MktOrIndctvPric  : ISO20022.Semt016001.PriceType4Choice
        + PutblInd  : String
        + CllblInd  : String
        + VarblRateInd  : String
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Semt016001.QuantityBreakdown60~
        + PoolNb  : ISO20022.Semt016001.GenericIdentification37
        + CpnAttchdNb  : ISO20022.Semt016001.Number22Choice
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
        + OptnTp  : ISO20022.Semt016001.OptionType6Choice
        + OptnStyle  : ISO20022.Semt016001.OptionStyle8Choice
        + ClssfctnTp  : ISO20022.Semt016001.ClassificationType32Choice
        + VarblRateChngFrqcy  : ISO20022.Semt016001.Frequency23Choice
        + PmtSts  : ISO20022.Semt016001.SecuritiesPaymentStatus5Choice
        + PmtFrqcy  : ISO20022.Semt016001.Frequency23Choice
        + RegnForm  : ISO20022.Semt016001.FormOfSecurity6Choice
        + DayCntBsis  : ISO20022.Semt016001.InterestComputationMethodFormat4Choice
        + PlcOfListg  : ISO20022.Semt016001.MarketIdentification3Choice
    }
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.SecurityIdentification19
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Price7
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Price7
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Price7
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Price7
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.PriceType4Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.QuantityBreakdown60
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.GenericIdentification37
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Number22Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.OptionType6Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.OptionStyle8Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.ClassificationType32Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Frequency23Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.SecuritiesPaymentStatus5Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.Frequency23Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.FormOfSecurity6Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.InterestComputationMethodFormat4Choice
    ISO20022.Semt016001.FinancialInstrumentAttributes112 *-- ISO20022.Semt016001.MarketIdentification3Choice
    class ISO20022.Semt016001.FinancialInstrumentDetails47 {
        + SubBal  : global::System.Collections.Generic.List~ISO20022.Semt016001.IntraPositionDetails66~
        + FinInstrmAttrbts  : ISO20022.Semt016001.FinancialInstrumentAttributes112
        + FinInstrmId  : ISO20022.Semt016001.SecurityIdentification19
    }
    ISO20022.Semt016001.FinancialInstrumentDetails47 *-- ISO20022.Semt016001.IntraPositionDetails66
    ISO20022.Semt016001.FinancialInstrumentDetails47 *-- ISO20022.Semt016001.FinancialInstrumentAttributes112
    ISO20022.Semt016001.FinancialInstrumentDetails47 *-- ISO20022.Semt016001.SecurityIdentification19
    class ISO20022.Semt016001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Semt016001.ForeignExchangeTerms23 {
        + RsltgAmt  : ISO20022.Semt016001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Semt016001.ForeignExchangeTerms23 *-- ISO20022.Semt016001.ActiveCurrencyAndAmount
    class ISO20022.Semt016001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Semt016001.FormOfSecurity6Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.FormOfSecurity6Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.Frequency23Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.Frequency23Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.Frequency25Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.Frequency25Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Semt016001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016001.GenericIdentification37 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt016001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Semt016001.GenericIdentification30
    }
    ISO20022.Semt016001.GenericIdentification78 *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt016001.InterestComputationMethod2Code {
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
    class ISO20022.Semt016001.InterestComputationMethodFormat4Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.InterestComputationMethodFormat4Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.IntraPositionDetails66 {
        + IntraPosMvmnt  : global::System.Collections.Generic.List~ISO20022.Semt016001.IntraPositionMovementDetails21~
        + BalFr  : ISO20022.Semt016001.SecuritiesBalanceType6Choice
        + SfkpgPlc  : ISO20022.Semt016001.SafekeepingPlaceFormat41Choice
    }
    ISO20022.Semt016001.IntraPositionDetails66 *-- ISO20022.Semt016001.IntraPositionMovementDetails21
    ISO20022.Semt016001.IntraPositionDetails66 *-- ISO20022.Semt016001.SecuritiesBalanceType6Choice
    ISO20022.Semt016001.IntraPositionDetails66 *-- ISO20022.Semt016001.SafekeepingPlaceFormat41Choice
    class ISO20022.Semt016001.IntraPositionMovementDetails21 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt016001.SupplementaryData1~
        + InstrPrcgAddtlDtls  : String
        + CollMntrAmt  : ISO20022.Semt016001.AmountAndDirection44
        + CorpActnEvtTp  : ISO20022.Semt016001.CorporateActionEventType110Choice
        + AckdStsTmStmp  : DateTime
        + AvlblDt  : ISO20022.Semt016001.DateAndDateTime2Choice
        + SttlmDt  : ISO20022.Semt016001.DateAndDateTime2Choice
        + BalTo  : ISO20022.Semt016001.SecuritiesBalanceType6Choice
        + SctiesSubBalId  : ISO20022.Semt016001.GenericIdentification37
        + RmngToBeSttldQty  : ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
        + PrevslySttldQty  : ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
        + SttldQty  : ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
        + Id  : ISO20022.Semt016001.References72Choice
    }
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.SupplementaryData1
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.AmountAndDirection44
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.CorporateActionEventType110Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.DateAndDateTime2Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.DateAndDateTime2Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.SecuritiesBalanceType6Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.GenericIdentification37
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt016001.IntraPositionMovementDetails21 *-- ISO20022.Semt016001.References72Choice
    class ISO20022.Semt016001.IntraPositionMovementPostingReportV10 {
        # FinInstrm  : global::System.Collections.Generic.List~ISO20022.Semt016001.FinancialInstrumentDetails47~
        # BlckChainAdrOrWllt  : ISO20022.Semt016001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt016001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt016001.PartyIdentification127Choice
        # StmtGnlDtls  : ISO20022.Semt016001.Statement80
        # Pgntn  : ISO20022.Semt016001.Pagination1
    }
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.FinancialInstrumentDetails47
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.BlockChainAddressWallet3
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.SecuritiesAccount19
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.PartyIdentification127Choice
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.Statement80
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.Pagination1
    class ISO20022.Semt016001.MarketIdentification3Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Semt016001.Number22Choice {
        + Lng  : ISO20022.Semt016001.GenericIdentification1
        + Shrt  : String
    }
    ISO20022.Semt016001.Number22Choice *-- ISO20022.Semt016001.GenericIdentification1
    class ISO20022.Semt016001.Number3Choice {
        + Lng  : String
        + Shrt  : String
    }
    class ISO20022.Semt016001.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Semt016001.OptionStyle8Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.OptionStyle8Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.OptionType1Code {
        PUTO = 
        CALL = 
    }
    class ISO20022.Semt016001.OptionType6Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.OptionType6Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.OtherIdentification1 {
        + Tp  : ISO20022.Semt016001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt016001.OtherIdentification1 *-- ISO20022.Semt016001.IdentificationSource3Choice
    class ISO20022.Semt016001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt016001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Semt016001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Semt016001.PartyIdentification127Choice *-- ISO20022.Semt016001.GenericIdentification36
    class ISO20022.Semt016001.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Semt016001.Period7Choice {
        + FrDtToDt  : ISO20022.Semt016001.Period2
        + FrDtTmToDtTm  : ISO20022.Semt016001.DateTimePeriod1
    }
    ISO20022.Semt016001.Period7Choice *-- ISO20022.Semt016001.Period2
    ISO20022.Semt016001.Period7Choice *-- ISO20022.Semt016001.DateTimePeriod1
    class ISO20022.Semt016001.Price7 {
        + Val  : ISO20022.Semt016001.PriceRateOrAmount3Choice
        + Tp  : ISO20022.Semt016001.YieldedOrValueType1Choice
    }
    ISO20022.Semt016001.Price7 *-- ISO20022.Semt016001.PriceRateOrAmount3Choice
    ISO20022.Semt016001.Price7 *-- ISO20022.Semt016001.YieldedOrValueType1Choice
    class ISO20022.Semt016001.PriceRateOrAmount3Choice {
        + Amt  : ISO20022.Semt016001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Semt016001.PriceRateOrAmount3Choice *-- ISO20022.Semt016001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Semt016001.PriceType4Choice {
        + Indctv  : ISO20022.Semt016001.Price7
        + Mkt  : ISO20022.Semt016001.Price7
    }
    ISO20022.Semt016001.PriceType4Choice *-- ISO20022.Semt016001.Price7
    ISO20022.Semt016001.PriceType4Choice *-- ISO20022.Semt016001.Price7
    class ISO20022.Semt016001.PriceValueType1Code {
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Semt016001.QuantityBreakdown60 {
        + LotQty  : ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
        + LotNb  : ISO20022.Semt016001.GenericIdentification37
    }
    ISO20022.Semt016001.QuantityBreakdown60 *-- ISO20022.Semt016001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt016001.QuantityBreakdown60 *-- ISO20022.Semt016001.GenericIdentification37
    class ISO20022.Semt016001.References72Choice {
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + PoolId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Semt016001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Semt016001.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Semt016001.SafekeepingPlaceFormat41Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification78
        + TpAndId  : ISO20022.Semt016001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Semt016001.SafekeepingPlaceTypeAndText8
    }
    ISO20022.Semt016001.SafekeepingPlaceFormat41Choice *-- ISO20022.Semt016001.GenericIdentification78
    ISO20022.Semt016001.SafekeepingPlaceFormat41Choice *-- ISO20022.Semt016001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Semt016001.SafekeepingPlaceFormat41Choice *-- ISO20022.Semt016001.SafekeepingPlaceTypeAndText8
    class ISO20022.Semt016001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Semt016001.SafekeepingPlaceTypeAndText8 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Semt016001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Semt016001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt016001.SecuritiesAccount19 *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.SecuritiesBalanceType11Code {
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
    class ISO20022.Semt016001.SecuritiesBalanceType6Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.SecuritiesBalanceType6Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.SecuritiesPaymentStatus1Code {
        PART = 
        NILL = 
        FULL = 
    }
    class ISO20022.Semt016001.SecuritiesPaymentStatus5Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.SecuritiesPaymentStatus5Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt016001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Semt016001.SecurityIdentification19 *-- ISO20022.Semt016001.OtherIdentification1
    class ISO20022.Semt016001.Statement80 {
        + ActvtyInd  : String
        + UpdTp  : ISO20022.Semt016001.UpdateType15Choice
        + Frqcy  : ISO20022.Semt016001.Frequency25Choice
        + StmtPrd  : ISO20022.Semt016001.Period7Choice
        + StmtId  : String
        + QryRef  : String
        + RptNb  : ISO20022.Semt016001.Number3Choice
    }
    ISO20022.Semt016001.Statement80 *-- ISO20022.Semt016001.UpdateType15Choice
    ISO20022.Semt016001.Statement80 *-- ISO20022.Semt016001.Frequency25Choice
    ISO20022.Semt016001.Statement80 *-- ISO20022.Semt016001.Period7Choice
    ISO20022.Semt016001.Statement80 *-- ISO20022.Semt016001.Number3Choice
    class ISO20022.Semt016001.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Semt016001.SupplementaryData1 {
        + Envlp  : ISO20022.Semt016001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt016001.SupplementaryData1 *-- ISO20022.Semt016001.SupplementaryDataEnvelope1
    class ISO20022.Semt016001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt016001.UpdateType15Choice {
        + Prtry  : ISO20022.Semt016001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt016001.UpdateType15Choice *-- ISO20022.Semt016001.GenericIdentification30
    class ISO20022.Semt016001.YieldedOrValueType1Choice {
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

## Value ISO20022.Semt016001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt016001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt016001.AmountAndDirection44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Semt016001.ForeignExchangeTerms23||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Semt016001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Semt016001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt016001.ClassificationType32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Semt016001.GenericIdentification36||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6}"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Value ISO20022.Semt016001.CorporateActionEventType110Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016001.CorporateActionEventType38Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RCLA|Int32||XmlEnum("""RCLA""")||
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

## Enum ISO20022.Semt016001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Semt016001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Semt016001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Semt016001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraPosMvmntPstngRpt|ISO20022.Semt016001.IntraPositionMovementPostingReportV10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntraPosMvmntPstngRpt))|

---

## Enum ISO20022.Semt016001.EventFrequency3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||QUTR|Int32||XmlEnum("""QUTR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Enum ISO20022.Semt016001.EventFrequency4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Semt016001.FinancialInstrumentAttributes112


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmAttrAddtlDtls|String||XmlElement()||
|+|UndrlygFinInstrmId|global::System.Collections.Generic.List<ISO20022.Semt016001.SecurityIdentification19>||XmlElement()||
|+|CtrctSz|ISO20022.Semt016001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Semt016001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|StrkPric|ISO20022.Semt016001.Price7||XmlElement()||
|+|ConvsPric|ISO20022.Semt016001.Price7||XmlElement()||
|+|SbcptPric|ISO20022.Semt016001.Price7||XmlElement()||
|+|ExrcPric|ISO20022.Semt016001.Price7||XmlElement()||
|+|MktOrIndctvPric|ISO20022.Semt016001.PriceType4Choice||XmlElement()||
|+|PutblInd|String||XmlElement()||
|+|CllblInd|String||XmlElement()||
|+|VarblRateInd|String||XmlElement()||
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Semt016001.QuantityBreakdown60>||XmlElement()||
|+|PoolNb|ISO20022.Semt016001.GenericIdentification37||XmlElement()||
|+|CpnAttchdNb|ISO20022.Semt016001.Number22Choice||XmlElement()||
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
|+|OptnTp|ISO20022.Semt016001.OptionType6Choice||XmlElement()||
|+|OptnStyle|ISO20022.Semt016001.OptionStyle8Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Semt016001.ClassificationType32Choice||XmlElement()||
|+|VarblRateChngFrqcy|ISO20022.Semt016001.Frequency23Choice||XmlElement()||
|+|PmtSts|ISO20022.Semt016001.SecuritiesPaymentStatus5Choice||XmlElement()||
|+|PmtFrqcy|ISO20022.Semt016001.Frequency23Choice||XmlElement()||
|+|RegnForm|ISO20022.Semt016001.FormOfSecurity6Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Semt016001.InterestComputationMethodFormat4Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Semt016001.MarketIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""UndrlygFinInstrmId""",UndrlygFinInstrmId),validElement(UndrlygFinInstrmId),validElement(CtrctSz),validElement(MinNmnlQty),validElement(StrkPric),validElement(ConvsPric),validElement(SbcptPric),validElement(ExrcPric),validElement(MktOrIndctvPric),validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(PoolNb),validElement(CpnAttchdNb),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3}"""),validElement(OptnTp),validElement(OptnStyle),validElement(ClssfctnTp),validElement(VarblRateChngFrqcy),validElement(PmtSts),validElement(PmtFrqcy),validElement(RegnForm),validElement(DayCntBsis),validElement(PlcOfListg))|

---

## Value ISO20022.Semt016001.FinancialInstrumentDetails47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubBal|global::System.Collections.Generic.List<ISO20022.Semt016001.IntraPositionDetails66>||XmlElement()||
|+|FinInstrmAttrbts|ISO20022.Semt016001.FinancialInstrumentAttributes112||XmlElement()||
|+|FinInstrmId|ISO20022.Semt016001.SecurityIdentification19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""SubBal""",SubBal),validList("""SubBal""",SubBal),validElement(SubBal),validElement(FinInstrmAttrbts),validElement(FinInstrmId))|

---

## Value ISO20022.Semt016001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Semt016001.ForeignExchangeTerms23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Semt016001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Semt016001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Semt016001.FormOfSecurity6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.Frequency23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.Frequency25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt016001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016001.GenericIdentification37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt016001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016001.InterestComputationMethod2Code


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

## Value ISO20022.Semt016001.InterestComputationMethodFormat4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.IntraPositionDetails66


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraPosMvmnt|global::System.Collections.Generic.List<ISO20022.Semt016001.IntraPositionMovementDetails21>||XmlElement()||
|+|BalFr|ISO20022.Semt016001.SecuritiesBalanceType6Choice||XmlElement()||
|+|SfkpgPlc|ISO20022.Semt016001.SafekeepingPlaceFormat41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""IntraPosMvmnt""",IntraPosMvmnt),validList("""IntraPosMvmnt""",IntraPosMvmnt),validElement(IntraPosMvmnt),validElement(BalFr),validElement(SfkpgPlc))|

---

## Value ISO20022.Semt016001.IntraPositionMovementDetails21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt016001.SupplementaryData1>||XmlElement()||
|+|InstrPrcgAddtlDtls|String||XmlElement()||
|+|CollMntrAmt|ISO20022.Semt016001.AmountAndDirection44||XmlElement()||
|+|CorpActnEvtTp|ISO20022.Semt016001.CorporateActionEventType110Choice||XmlElement()||
|+|AckdStsTmStmp|DateTime||XmlElement()||
|+|AvlblDt|ISO20022.Semt016001.DateAndDateTime2Choice||XmlElement()||
|+|SttlmDt|ISO20022.Semt016001.DateAndDateTime2Choice||XmlElement()||
|+|BalTo|ISO20022.Semt016001.SecuritiesBalanceType6Choice||XmlElement()||
|+|SctiesSubBalId|ISO20022.Semt016001.GenericIdentification37||XmlElement()||
|+|RmngToBeSttldQty|ISO20022.Semt016001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|PrevslySttldQty|ISO20022.Semt016001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|SttldQty|ISO20022.Semt016001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|Id|ISO20022.Semt016001.References72Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CollMntrAmt),validElement(CorpActnEvtTp),validElement(AvlblDt),validElement(SttlmDt),validElement(BalTo),validElement(SctiesSubBalId),validElement(RmngToBeSttldQty),validElement(PrevslySttldQty),validElement(SttldQty),validElement(Id))|

---

## Entity ISO20022.Semt016001.IntraPositionMovementPostingReportV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FinInstrm|global::System.Collections.Generic.List<ISO20022.Semt016001.FinancialInstrumentDetails47>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt016001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt016001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt016001.PartyIdentification127Choice||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt016001.Statement80||XmlElement()||
|#|Pgntn|ISO20022.Semt016001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FinInstrm""",FinInstrm),validElement(FinInstrm),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

---

## Value ISO20022.Semt016001.MarketIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4)"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Semt016001.Number22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|ISO20022.Semt016001.GenericIdentification1||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lng),validPattern("""Shrt""",Shrt,"""[0-9]{3)"""),validChoice(Lng,Shrt))|

---

## Value ISO20022.Semt016001.Number3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|String||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lng""",Lng,"""[0-9]{5)"""),validPattern("""Shrt""",Shrt,"""[0-9]{3)"""),validChoice(Lng,Shrt))|

---

## Enum ISO20022.Semt016001.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Value ISO20022.Semt016001.OptionStyle8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016001.OptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUTO|Int32||XmlEnum("""PUTO""")||
||CALL|Int32||XmlEnum("""CALL""")||

---

## Value ISO20022.Semt016001.OptionType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt016001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt016001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Semt016001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt016001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Semt016001.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016001.Period7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Semt016001.Period2||XmlElement()||
|+|FrDtTmToDtTm|ISO20022.Semt016001.DateTimePeriod1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validElement(FrDtTmToDtTm),validChoice(FrDtToDt,FrDtTmToDtTm))|

---

## Value ISO20022.Semt016001.Price7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Semt016001.PriceRateOrAmount3Choice||XmlElement()||
|+|Tp|ISO20022.Semt016001.YieldedOrValueType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Tp))|

---

## Value ISO20022.Semt016001.PriceRateOrAmount3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Semt016001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Value ISO20022.Semt016001.PriceType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Indctv|ISO20022.Semt016001.Price7||XmlElement()||
|+|Mkt|ISO20022.Semt016001.Price7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Indctv),validElement(Mkt),validChoice(Indctv,Mkt))|

---

## Enum ISO20022.Semt016001.PriceValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Semt016001.QuantityBreakdown60


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LotQty|ISO20022.Semt016001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|LotNb|ISO20022.Semt016001.GenericIdentification37||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LotQty),validElement(LotNb))|

---

## Value ISO20022.Semt016001.References72Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(PrcrTxId,CtrPtyMktInfrstrctrTxId,MktInfrstrctrTxId,PoolId,AcctSvcrTxId,AcctOwnrTxId))|

---

## Enum ISO20022.Semt016001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Semt016001.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Semt016001.SafekeepingPlaceFormat41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Semt016001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Semt016001.SafekeepingPlaceTypeAndText8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Semt016001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Semt016001.SafekeepingPlaceTypeAndText8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Semt016001.SecuritiesBalanceType11Code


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

## Value ISO20022.Semt016001.SecuritiesBalanceType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt016001.SecuritiesPaymentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||NILL|Int32||XmlEnum("""NILL""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Semt016001.SecuritiesPaymentStatus5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt016001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Semt016001.Statement80


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtyInd|String||XmlElement()||
|+|UpdTp|ISO20022.Semt016001.UpdateType15Choice||XmlElement()||
|+|Frqcy|ISO20022.Semt016001.Frequency25Choice||XmlElement()||
|+|StmtPrd|ISO20022.Semt016001.Period7Choice||XmlElement()||
|+|StmtId|String||XmlElement()||
|+|QryRef|String||XmlElement()||
|+|RptNb|ISO20022.Semt016001.Number3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UpdTp),validElement(Frqcy),validElement(StmtPrd),validElement(RptNb))|

---

## Enum ISO20022.Semt016001.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt016001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt016001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt016001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt016001.UpdateType15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt016001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt016001.YieldedOrValueType1Choice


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

