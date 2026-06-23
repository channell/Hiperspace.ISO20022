# seev.042.001.13
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev042001.AccountIdentification68 {
        + CorpActnEvtAndBal  : global::System.Collections.Generic.List~ISO20022.Seev042001.CorporateActionEventAndBalance26~
        + SfkpgPlc  : ISO20022.Seev042001.SafekeepingPlaceFormat42Choice
        + AcctOwnr  : ISO20022.Seev042001.PartyIdentification127Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
    }
    ISO20022.Seev042001.AccountIdentification68 *-- ISO20022.Seev042001.CorporateActionEventAndBalance26
    ISO20022.Seev042001.AccountIdentification68 *-- ISO20022.Seev042001.SafekeepingPlaceFormat42Choice
    ISO20022.Seev042001.AccountIdentification68 *-- ISO20022.Seev042001.PartyIdentification127Choice
    class ISO20022.Seev042001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev042001.AmountPrice3 {
        + PricVal  : ISO20022.Seev042001.ActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev042001.AmountPrice3 *-- ISO20022.Seev042001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev042001.AmountPriceType1Code {
        PREM = 
        PLOT = 
        DISC = 
        ACTU = 
    }
    class ISO20022.Seev042001.BalanceFormat11Choice {
        + NotElgblBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + ElgblBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + Bal  : ISO20022.Seev042001.SignedQuantityFormat11
    }
    ISO20022.Seev042001.BalanceFormat11Choice *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.BalanceFormat11Choice *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.BalanceFormat11Choice *-- ISO20022.Seev042001.SignedQuantityFormat11
    class ISO20022.Seev042001.CancelledReason8Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.CancelledReason8Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.CancelledStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042001.CancelledStatusReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042001.CancelledStatus12Choice *-- ISO20022.Seev042001.CancelledStatusReason11
    class ISO20022.Seev042001.CancelledStatusReason11 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042001.CancelledReason8Choice
    }
    ISO20022.Seev042001.CancelledStatusReason11 *-- ISO20022.Seev042001.CancelledReason8Choice
    class ISO20022.Seev042001.CancelledStatusReason6Code {
        OTHR = 
        CSUB = 
        CANS = 
        CANO = 
        CANI = 
    }
    class ISO20022.Seev042001.CorporateActionBalance50 {
        + PdgRctBal  : global::System.Collections.Generic.List~ISO20022.Seev042001.PendingBalance7~
        + PdgDlvryBal  : global::System.Collections.Generic.List~ISO20022.Seev042001.PendingBalance7~
        + OblgtdBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + RegdBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + InTrnsShipmntBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TradDtPosBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + StrtPosBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + SttlmPosBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OutForRegnBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OnLnBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + CollOutBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + CollInBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + BrrwdBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + BlckdBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TtlInstdBalDtls  : ISO20022.Seev042001.InstructedBalance20
        + UinstdBal  : ISO20022.Seev042001.BalanceFormat11Choice
        + TtlElgblBal  : ISO20022.Seev042001.Quantity49Choice
    }
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.PendingBalance7
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.PendingBalance7
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.InstructedBalance20
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.BalanceFormat11Choice
    ISO20022.Seev042001.CorporateActionBalance50 *-- ISO20022.Seev042001.Quantity49Choice
    class ISO20022.Seev042001.CorporateActionEventAndBalance26 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev042001.SupplementaryData1~
        + Bal  : ISO20022.Seev042001.CorporateActionBalance50
        + UndrlygScty  : ISO20022.Seev042001.SecurityIdentification19
        + GnlInf  : ISO20022.Seev042001.EventInformation17
    }
    ISO20022.Seev042001.CorporateActionEventAndBalance26 *-- ISO20022.Seev042001.SupplementaryData1
    ISO20022.Seev042001.CorporateActionEventAndBalance26 *-- ISO20022.Seev042001.CorporateActionBalance50
    ISO20022.Seev042001.CorporateActionEventAndBalance26 *-- ISO20022.Seev042001.SecurityIdentification19
    ISO20022.Seev042001.CorporateActionEventAndBalance26 *-- ISO20022.Seev042001.EventInformation17
    class ISO20022.Seev042001.CorporateActionEventDeadlines3 {
        + CoverPrtctDdln  : ISO20022.Seev042001.DateFormat43Choice
        + PrtctDdln  : ISO20022.Seev042001.DateFormat43Choice
        + MktDdln  : ISO20022.Seev042001.DateFormat43Choice
        + RspnDdln  : ISO20022.Seev042001.DateFormat44Choice
        + EarlyRspnDdln  : ISO20022.Seev042001.DateFormat43Choice
    }
    ISO20022.Seev042001.CorporateActionEventDeadlines3 *-- ISO20022.Seev042001.DateFormat43Choice
    ISO20022.Seev042001.CorporateActionEventDeadlines3 *-- ISO20022.Seev042001.DateFormat43Choice
    ISO20022.Seev042001.CorporateActionEventDeadlines3 *-- ISO20022.Seev042001.DateFormat43Choice
    ISO20022.Seev042001.CorporateActionEventDeadlines3 *-- ISO20022.Seev042001.DateFormat44Choice
    ISO20022.Seev042001.CorporateActionEventDeadlines3 *-- ISO20022.Seev042001.DateFormat43Choice
    class ISO20022.Seev042001.CorporateActionEventType112Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.CorporateActionEventType112Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.CorporateActionEventType40Code {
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
    class ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev042001.SupplementaryData1~
        # AcctAndStmtDtls  : global::System.Collections.Generic.List~ISO20022.Seev042001.AccountIdentification68~
        # StmtGnlDtls  : ISO20022.Seev042001.Statement72
        # Pgntn  : ISO20022.Seev042001.Pagination1
    }
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.SupplementaryData1
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.AccountIdentification68
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.Statement72
    ISO20022.Seev042001.CorporateActionInstructionStatementReportV13 *-- ISO20022.Seev042001.Pagination1
    class ISO20022.Seev042001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev042001.CorporateActionMandatoryVoluntary3Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.CorporateActionMandatoryVoluntary3Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.CorporateActionOption11Code {
        PRUN = 
        SLLE = 
        SECU = 
        QINV = 
        OVER = 
        OTHR = 
        OFFR = 
        NOQU = 
        NOAC = 
        MPUT = 
        LAPS = 
        EXER = 
        CTEN = 
        CONY = 
        CONN = 
        CEXC = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
        ABST = 
    }
    class ISO20022.Seev042001.CorporateActionOption30Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.CorporateActionOption30Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.CorporateActionStatementReportingType1Code {
        SAME = 
        MASE = 
    }
    class ISO20022.Seev042001.CorporateActionStatementType2Code {
        BALI = 
        BALO = 
        ALLL = 
        MISS = 
    }
    class ISO20022.Seev042001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Seev042001.DateCode19Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.DateCode19Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.DateCode21Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.DateCode21Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.DateCodeAndTimeFormat3 {
        + Tm  : DateTime
        + DtCd  : ISO20022.Seev042001.DateCode21Choice
    }
    ISO20022.Seev042001.DateCodeAndTimeFormat3 *-- ISO20022.Seev042001.DateCode21Choice
    class ISO20022.Seev042001.DateFormat43Choice {
        + DtCd  : ISO20022.Seev042001.DateCode19Choice
        + Dt  : ISO20022.Seev042001.DateAndDateTime2Choice
    }
    ISO20022.Seev042001.DateFormat43Choice *-- ISO20022.Seev042001.DateCode19Choice
    ISO20022.Seev042001.DateFormat43Choice *-- ISO20022.Seev042001.DateAndDateTime2Choice
    class ISO20022.Seev042001.DateFormat44Choice {
        + DtCd  : ISO20022.Seev042001.DateCode19Choice
        + DtCdAndTm  : ISO20022.Seev042001.DateCodeAndTimeFormat3
        + Dt  : ISO20022.Seev042001.DateAndDateTime2Choice
    }
    ISO20022.Seev042001.DateFormat44Choice *-- ISO20022.Seev042001.DateCode19Choice
    ISO20022.Seev042001.DateFormat44Choice *-- ISO20022.Seev042001.DateCodeAndTimeFormat3
    ISO20022.Seev042001.DateFormat44Choice *-- ISO20022.Seev042001.DateAndDateTime2Choice
    class ISO20022.Seev042001.DateOrDateTimePeriod1Choice {
        + DtTm  : ISO20022.Seev042001.DateTimePeriod1
        + Dt  : ISO20022.Seev042001.DatePeriod2
    }
    ISO20022.Seev042001.DateOrDateTimePeriod1Choice *-- ISO20022.Seev042001.DateTimePeriod1
    ISO20022.Seev042001.DateOrDateTimePeriod1Choice *-- ISO20022.Seev042001.DatePeriod2
    class ISO20022.Seev042001.DatePeriod2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Seev042001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Seev042001.DateType7Code {
        ONGO = 
    }
    class ISO20022.Seev042001.DateType8Code {
        ONGO = 
        UKWN = 
    }
    class ISO20022.Seev042001.DefaultProcessingOrStandingInstruction2Choice {
        + StgInstrInd  : String
        + DfltOptnInd  : String
    }
    class ISO20022.Seev042001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Seev042001.EventFrequency4Code {
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Seev042001.EventInformation17 {
        + LastNtfctnId  : ISO20022.Seev042001.NotificationIdentification5
        + MndtryVlntryEvtTp  : ISO20022.Seev042001.CorporateActionMandatoryVoluntary3Choice
        + EvtTp  : ISO20022.Seev042001.CorporateActionEventType112Choice
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev042001.EventInformation17 *-- ISO20022.Seev042001.NotificationIdentification5
    ISO20022.Seev042001.EventInformation17 *-- ISO20022.Seev042001.CorporateActionMandatoryVoluntary3Choice
    ISO20022.Seev042001.EventInformation17 *-- ISO20022.Seev042001.CorporateActionEventType112Choice
    class ISO20022.Seev042001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev042001.Frequency25Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.Frequency25Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev042001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev042001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev042001.GenericIdentification30
    }
    ISO20022.Seev042001.GenericIdentification78 *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev042001.InstructedBalance20 {
        + OptnDtls  : global::System.Collections.Generic.List~ISO20022.Seev042001.InstructedCorporateActionOption21~
        + TtlPrtctInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TtlRjctdInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TtlPdgInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TtlCancInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TtlAccptdInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + TtlInstdBal  : ISO20022.Seev042001.BalanceFormat11Choice
    }
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.InstructedCorporateActionOption21
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedBalance20 *-- ISO20022.Seev042001.BalanceFormat11Choice
    class ISO20022.Seev042001.InstructedCorporateActionOption21 {
        + OptnInstrDtls  : global::System.Collections.Generic.List~ISO20022.Seev042001.OptionInstructionDetails11~
        + EvtDdlns  : ISO20022.Seev042001.CorporateActionEventDeadlines3
        + OptnPrtctInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OptnRtrdInstdBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OptnRjctdInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OptnPdgInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OptnCancInstrBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + OptnAccptdInstdBal  : ISO20022.Seev042001.SignedQuantityFormat10
        + DfltActn  : ISO20022.Seev042001.DefaultProcessingOrStandingInstruction2Choice
        + InstdBal  : ISO20022.Seev042001.BalanceFormat11Choice
        + OptnTp  : ISO20022.Seev042001.CorporateActionOption30Choice
        + OptnNb  : String
    }
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.OptionInstructionDetails11
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.CorporateActionEventDeadlines3
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.DefaultProcessingOrStandingInstruction2Choice
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.BalanceFormat11Choice
    ISO20022.Seev042001.InstructedCorporateActionOption21 *-- ISO20022.Seev042001.CorporateActionOption30Choice
    class ISO20022.Seev042001.InstructionProcessingStatus56Choice {
        + Rtrd  : ISO20022.Seev042001.ReturnedStatus2Choice
        + Ucvrd  : ISO20022.Seev042001.NoSpecifiedReason1
        + Cvrd  : ISO20022.Seev042001.NoSpecifiedReason1
        + PdgCxl  : ISO20022.Seev042001.PendingCancellationStatus13Choice
        + Pdg  : ISO20022.Seev042001.PendingStatus71Choice
        + Rjctd  : ISO20022.Seev042001.RejectedStatus58Choice
        + AccptdForFrthrPrcg  : ISO20022.Seev042001.NoSpecifiedReason1
        + Canc  : ISO20022.Seev042001.CancelledStatus12Choice
        + Accptd  : ISO20022.Seev042001.NoSpecifiedReason1
    }
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.ReturnedStatus2Choice
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.NoSpecifiedReason1
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.NoSpecifiedReason1
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.PendingCancellationStatus13Choice
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.PendingStatus71Choice
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.RejectedStatus58Choice
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.NoSpecifiedReason1
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.CancelledStatus12Choice
    ISO20022.Seev042001.InstructionProcessingStatus56Choice *-- ISO20022.Seev042001.NoSpecifiedReason1
    class ISO20022.Seev042001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev042001.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev042001.NotificationIdentification5 {
        + CreDtTm  : ISO20022.Seev042001.DateAndDateTime2Choice
        + Id  : String
    }
    ISO20022.Seev042001.NotificationIdentification5 *-- ISO20022.Seev042001.DateAndDateTime2Choice
    class ISO20022.Seev042001.OptionInstructionDetails11 {
        + InstrSts  : ISO20022.Seev042001.InstructionProcessingStatus56Choice
        + InstrNrrtv  : String
        + CstmrRef  : String
        + CondlQty  : ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
        + BidPric  : ISO20022.Seev042001.PriceFormat74Choice
        + CoverPrtctDt  : DateTime
        + PrtctDt  : DateTime
        + InstrDt  : DateTime
        + InstrQty  : ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
        + PrtctInd  : String
        + InstrSeqNb  : String
        + InstrId  : String
    }
    ISO20022.Seev042001.OptionInstructionDetails11 *-- ISO20022.Seev042001.InstructionProcessingStatus56Choice
    ISO20022.Seev042001.OptionInstructionDetails11 *-- ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev042001.OptionInstructionDetails11 *-- ISO20022.Seev042001.PriceFormat74Choice
    ISO20022.Seev042001.OptionInstructionDetails11 *-- ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev042001.OriginalAndCurrentQuantities6 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + ShrtLngPos  : String
    }
    class ISO20022.Seev042001.OtherIdentification1 {
        + Tp  : ISO20022.Seev042001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev042001.OtherIdentification1 *-- ISO20022.Seev042001.IdentificationSource3Choice
    class ISO20022.Seev042001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Seev042001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Seev042001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev042001.PartyIdentification127Choice *-- ISO20022.Seev042001.GenericIdentification36
    class ISO20022.Seev042001.PendingBalance7 {
        + PdgTxs  : global::System.Collections.Generic.List~ISO20022.Seev042001.SettlementTypeAndIdentification25~
        + Bal  : ISO20022.Seev042001.SignedQuantityFormat10
    }
    ISO20022.Seev042001.PendingBalance7 *-- ISO20022.Seev042001.SettlementTypeAndIdentification25
    ISO20022.Seev042001.PendingBalance7 *-- ISO20022.Seev042001.SignedQuantityFormat10
    class ISO20022.Seev042001.PendingCancellationReason5Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.PendingCancellationReason5Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.PendingCancellationReason5Code {
        OTHR = 
        LATE = 
        DQCS = 
        DQUA = 
        ADEA = 
    }
    class ISO20022.Seev042001.PendingCancellationStatus13Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042001.PendingCancellationStatusReason7~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042001.PendingCancellationStatus13Choice *-- ISO20022.Seev042001.PendingCancellationStatusReason7
    class ISO20022.Seev042001.PendingCancellationStatusReason7 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042001.PendingCancellationReason5Choice
    }
    ISO20022.Seev042001.PendingCancellationStatusReason7 *-- ISO20022.Seev042001.PendingCancellationReason5Choice
    class ISO20022.Seev042001.PendingReason27Code {
        IPED = 
        IPAW = 
        BSTR = 
        SNAV = 
        MTAX = 
        NTAX = 
        ITAX = 
        DQCS = 
        CERT = 
        PENR = 
        DQUA = 
        LATE = 
        LACK = 
        MONY = 
        MCER = 
        FULL = 
        OTHR = 
        ADEA = 
    }
    class ISO20022.Seev042001.PendingReason66Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.PendingReason66Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.PendingStatus71Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042001.PendingStatusReason27~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042001.PendingStatus71Choice *-- ISO20022.Seev042001.PendingStatusReason27
    class ISO20022.Seev042001.PendingStatusReason27 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042001.PendingReason66Choice
    }
    ISO20022.Seev042001.PendingStatusReason27 *-- ISO20022.Seev042001.PendingReason66Choice
    class ISO20022.Seev042001.PercentagePrice2 {
        + PricVal  : Decimal
        + PctgPricTp  : String
    }
    class ISO20022.Seev042001.PriceFormat74Choice {
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev042001.AmountPrice3
        + PctgPric  : ISO20022.Seev042001.PercentagePrice2
    }
    ISO20022.Seev042001.PriceFormat74Choice *-- ISO20022.Seev042001.AmountPrice3
    ISO20022.Seev042001.PriceFormat74Choice *-- ISO20022.Seev042001.PercentagePrice2
    class ISO20022.Seev042001.PriceRateType3Code {
        YIEL = 
        PRCT = 
        PREM = 
        DISC = 
    }
    class ISO20022.Seev042001.PriceValueType10Code {
        UKWN = 
    }
    class ISO20022.Seev042001.ProprietaryQuantity7 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
        + ShrtLngPos  : String
    }
    class ISO20022.Seev042001.ProprietaryQuantity8 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev042001.ProtectTransactionType2Code {
        COVR = 
        COVP = 
        PROT = 
    }
    class ISO20022.Seev042001.Quantity48Choice {
        + PrtryQty  : ISO20022.Seev042001.ProprietaryQuantity8
        + Qty  : ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev042001.Quantity48Choice *-- ISO20022.Seev042001.ProprietaryQuantity8
    ISO20022.Seev042001.Quantity48Choice *-- ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev042001.Quantity49Choice {
        + PrtryQty  : ISO20022.Seev042001.ProprietaryQuantity7
        + QtyChc  : ISO20022.Seev042001.Quantity50Choice
    }
    ISO20022.Seev042001.Quantity49Choice *-- ISO20022.Seev042001.ProprietaryQuantity7
    ISO20022.Seev042001.Quantity49Choice *-- ISO20022.Seev042001.Quantity50Choice
    class ISO20022.Seev042001.Quantity50Choice {
        + SgndQty  : ISO20022.Seev042001.SignedQuantityFormat10
        + OrgnlAndCurFaceAmt  : ISO20022.Seev042001.OriginalAndCurrentQuantities6
    }
    ISO20022.Seev042001.Quantity50Choice *-- ISO20022.Seev042001.SignedQuantityFormat10
    ISO20022.Seev042001.Quantity50Choice *-- ISO20022.Seev042001.OriginalAndCurrentQuantities6
    class ISO20022.Seev042001.RejectedReason58Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.RejectedReason58Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.RejectedStatus58Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042001.RejectedStatusReason57~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042001.RejectedStatus58Choice *-- ISO20022.Seev042001.RejectedStatusReason57
    class ISO20022.Seev042001.RejectedStatusReason57 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042001.RejectedReason58Choice
    }
    ISO20022.Seev042001.RejectedStatusReason57 *-- ISO20022.Seev042001.RejectedReason58Choice
    class ISO20022.Seev042001.RejectionReason86Code {
        IPED = 
        IPAW = 
        REJA = 
        TRTI = 
        PRON = 
        PROT = 
        PROI = 
        DUPL = 
        CTCT = 
        BSTR = 
        SHAR = 
        INIR = 
        DPRG = 
        DCAN = 
        DQBI = 
        DQBV = 
        IRDQ = 
        DQAM = 
        DQCC = 
        DQCS = 
        EVNM = 
        SAFE = 
        REFT = 
        DQUA = 
        OTHR = 
        OPNM = 
        INTV = 
        CANC = 
        FULL = 
        NMTY = 
        LATE = 
        LACK = 
        DSEC = 
        ULNK = 
        OPTY = 
        INVA = 
        CERT = 
        ADEA = 
    }
    class ISO20022.Seev042001.ReturnedReason2Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.ReturnedReason2Choice *-- ISO20022.Seev042001.GenericIdentification30
    class ISO20022.Seev042001.ReturnedStatus1Code {
        PROR = 
        NARR = 
    }
    class ISO20022.Seev042001.ReturnedStatus2Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042001.ReturnedStatusReason2~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042001.ReturnedStatus2Choice *-- ISO20022.Seev042001.ReturnedStatusReason2
    class ISO20022.Seev042001.ReturnedStatusReason2 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042001.ReturnedReason2Choice
    }
    ISO20022.Seev042001.ReturnedStatusReason2 *-- ISO20022.Seev042001.ReturnedReason2Choice
    class ISO20022.Seev042001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev042001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev042001.SafekeepingPlaceFormat42Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification78
        + TpAndId  : ISO20022.Seev042001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev042001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Seev042001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev042001.GenericIdentification78
    ISO20022.Seev042001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev042001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev042001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev042001.SafekeepingPlaceTypeAndText6
    class ISO20022.Seev042001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev042001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev042001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev042001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev042001.SecurityIdentification19 *-- ISO20022.Seev042001.OtherIdentification1
    class ISO20022.Seev042001.SettlementTypeAndIdentification25 {
        + SttlmDt  : ISO20022.Seev042001.DateAndDateTime2Choice
        + TxId  : String
        + Pmt  : String
    }
    ISO20022.Seev042001.SettlementTypeAndIdentification25 *-- ISO20022.Seev042001.DateAndDateTime2Choice
    class ISO20022.Seev042001.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev042001.SignedQuantityFormat10 {
        + Qty  : ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev042001.SignedQuantityFormat10 *-- ISO20022.Seev042001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev042001.SignedQuantityFormat11 {
        + QtyChc  : ISO20022.Seev042001.Quantity48Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev042001.SignedQuantityFormat11 *-- ISO20022.Seev042001.Quantity48Choice
    class ISO20022.Seev042001.Statement72 {
        + NtfctnDdlnPrd  : ISO20022.Seev042001.DateOrDateTimePeriod1Choice
        + ActvtyInd  : String
        + UpdTp  : ISO20022.Seev042001.UpdateType15Choice
        + Frqcy  : ISO20022.Seev042001.Frequency25Choice
        + StmtDtTm  : ISO20022.Seev042001.DateAndDateTime2Choice
        + RptNb  : String
        + InstrAggtnPrd  : ISO20022.Seev042001.DatePeriod2
        + StmtId  : String
        + RptgTp  : String
        + StmtTp  : String
    }
    ISO20022.Seev042001.Statement72 *-- ISO20022.Seev042001.DateOrDateTimePeriod1Choice
    ISO20022.Seev042001.Statement72 *-- ISO20022.Seev042001.UpdateType15Choice
    ISO20022.Seev042001.Statement72 *-- ISO20022.Seev042001.Frequency25Choice
    ISO20022.Seev042001.Statement72 *-- ISO20022.Seev042001.DateAndDateTime2Choice
    ISO20022.Seev042001.Statement72 *-- ISO20022.Seev042001.DatePeriod2
    class ISO20022.Seev042001.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Seev042001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev042001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev042001.SupplementaryData1 *-- ISO20022.Seev042001.SupplementaryDataEnvelope1
    class ISO20022.Seev042001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Seev042001.UpdateType15Choice {
        + Prtry  : ISO20022.Seev042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev042001.UpdateType15Choice *-- ISO20022.Seev042001.GenericIdentification30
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

## Value ISO20022.Seev042001.AccountIdentification68


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnEvtAndBal|global::System.Collections.Generic.List<ISO20022.Seev042001.CorporateActionEventAndBalance26>||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev042001.SafekeepingPlaceFormat42Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Seev042001.PartyIdentification127Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CorpActnEvtAndBal""",CorpActnEvtAndBal),validElement(CorpActnEvtAndBal),validElement(SfkpgPlc),validElement(AcctOwnr))|

---

## Value ISO20022.Seev042001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev042001.AmountPrice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|ISO20022.Seev042001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricVal))|

---

## Enum ISO20022.Seev042001.AmountPriceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREM|Int32||XmlEnum("""PREM""")||
||PLOT|Int32||XmlEnum("""PLOT""")||
||DISC|Int32||XmlEnum("""DISC""")||
||ACTU|Int32||XmlEnum("""ACTU""")||

---

## Value ISO20022.Seev042001.BalanceFormat11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotElgblBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|ElgblBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|Bal|ISO20022.Seev042001.SignedQuantityFormat11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NotElgblBal),validElement(ElgblBal),validElement(Bal),validChoice(NotElgblBal,ElgblBal,Bal))|

---

## Value ISO20022.Seev042001.CancelledReason8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.CancelledStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042001.CancelledStatusReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042001.CancelledStatusReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042001.CancelledReason8Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev042001.CancelledStatusReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev042001.CorporateActionBalance50


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgRctBal|global::System.Collections.Generic.List<ISO20022.Seev042001.PendingBalance7>||XmlElement()||
|+|PdgDlvryBal|global::System.Collections.Generic.List<ISO20022.Seev042001.PendingBalance7>||XmlElement()||
|+|OblgtdBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|RegdBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|InTrnsShipmntBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TradDtPosBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|StrtPosBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|SttlmPosBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OutForRegnBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OnLnBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|CollOutBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|CollInBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|BrrwdBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|BlckdBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TtlInstdBalDtls|ISO20022.Seev042001.InstructedBalance20||XmlElement()||
|+|UinstdBal|ISO20022.Seev042001.BalanceFormat11Choice||XmlElement()||
|+|TtlElgblBal|ISO20022.Seev042001.Quantity49Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PdgRctBal""",PdgRctBal),validElement(PdgRctBal),validList("""PdgDlvryBal""",PdgDlvryBal),validElement(PdgDlvryBal),validElement(OblgtdBal),validElement(RegdBal),validElement(InTrnsShipmntBal),validElement(TradDtPosBal),validElement(StrtPosBal),validElement(SttlmPosBal),validElement(OutForRegnBal),validElement(OnLnBal),validElement(CollOutBal),validElement(CollInBal),validElement(BrrwdBal),validElement(BlckdBal),validElement(TtlInstdBalDtls),validElement(UinstdBal),validElement(TtlElgblBal))|

---

## Value ISO20022.Seev042001.CorporateActionEventAndBalance26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev042001.SupplementaryData1>||XmlElement()||
|+|Bal|ISO20022.Seev042001.CorporateActionBalance50||XmlElement()||
|+|UndrlygScty|ISO20022.Seev042001.SecurityIdentification19||XmlElement()||
|+|GnlInf|ISO20022.Seev042001.EventInformation17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Bal),validElement(UndrlygScty),validElement(GnlInf))|

---

## Value ISO20022.Seev042001.CorporateActionEventDeadlines3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CoverPrtctDdln|ISO20022.Seev042001.DateFormat43Choice||XmlElement()||
|+|PrtctDdln|ISO20022.Seev042001.DateFormat43Choice||XmlElement()||
|+|MktDdln|ISO20022.Seev042001.DateFormat43Choice||XmlElement()||
|+|RspnDdln|ISO20022.Seev042001.DateFormat44Choice||XmlElement()||
|+|EarlyRspnDdln|ISO20022.Seev042001.DateFormat43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CoverPrtctDdln),validElement(PrtctDdln),validElement(MktDdln),validElement(RspnDdln),validElement(EarlyRspnDdln))|

---

## Value ISO20022.Seev042001.CorporateActionEventType112Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042001.CorporateActionEventType40Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Entity ISO20022.Seev042001.CorporateActionInstructionStatementReportV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev042001.SupplementaryData1>||XmlElement()||
|#|AcctAndStmtDtls|global::System.Collections.Generic.List<ISO20022.Seev042001.AccountIdentification68>||XmlElement()||
|#|StmtGnlDtls|ISO20022.Seev042001.Statement72||XmlElement()||
|#|Pgntn|ISO20022.Seev042001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""AcctAndStmtDtls""",AcctAndStmtDtls),validList("""AcctAndStmtDtls""",AcctAndStmtDtls),validElement(AcctAndStmtDtls),validElement(StmtGnlDtls),validElement(Pgntn))|

---

## Enum ISO20022.Seev042001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev042001.CorporateActionMandatoryVoluntary3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042001.CorporateActionOption11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRUN|Int32||XmlEnum("""PRUN""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||QINV|Int32||XmlEnum("""QINV""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||
||ABST|Int32||XmlEnum("""ABST""")||

---

## Value ISO20022.Seev042001.CorporateActionOption30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042001.CorporateActionStatementReportingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SAME|Int32||XmlEnum("""SAME""")||
||MASE|Int32||XmlEnum("""MASE""")||

---

## Enum ISO20022.Seev042001.CorporateActionStatementType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BALI|Int32||XmlEnum("""BALI""")||
||BALO|Int32||XmlEnum("""BALO""")||
||ALLL|Int32||XmlEnum("""ALLL""")||
||MISS|Int32||XmlEnum("""MISS""")||

---

## Value ISO20022.Seev042001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Seev042001.DateCode19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.DateCode21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.DateCodeAndTimeFormat3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|DtCd|ISO20022.Seev042001.DateCode21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd))|

---

## Value ISO20022.Seev042001.DateFormat43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev042001.DateCode19Choice||XmlElement()||
|+|Dt|ISO20022.Seev042001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Seev042001.DateFormat44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev042001.DateCode19Choice||XmlElement()||
|+|DtCdAndTm|ISO20022.Seev042001.DateCodeAndTimeFormat3||XmlElement()||
|+|Dt|ISO20022.Seev042001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(DtCdAndTm),validElement(Dt),validChoice(DtCd,DtCdAndTm,Dt))|

---

## Value ISO20022.Seev042001.DateOrDateTimePeriod1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|ISO20022.Seev042001.DateTimePeriod1||XmlElement()||
|+|Dt|ISO20022.Seev042001.DatePeriod2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtTm),validElement(Dt),validChoice(DtTm,Dt))|

---

## Value ISO20022.Seev042001.DatePeriod2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev042001.DateType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||

---

## Enum ISO20022.Seev042001.DateType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev042001.DefaultProcessingOrStandingInstruction2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StgInstrInd|String||XmlElement()||
|+|DfltOptnInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(StgInstrInd,DfltOptnInd))|

---

## Enum ISO20022.Seev042001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Seev042001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrStmtRpt|ISO20022.Seev042001.CorporateActionInstructionStatementReportV13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrStmtRpt))|

---

## Enum ISO20022.Seev042001.EventFrequency4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Seev042001.EventInformation17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNtfctnId|ISO20022.Seev042001.NotificationIdentification5||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev042001.CorporateActionMandatoryVoluntary3Choice||XmlElement()||
|+|EvtTp|ISO20022.Seev042001.CorporateActionEventType112Choice||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LastNtfctnId),validElement(MndtryVlntryEvtTp),validElement(EvtTp))|

---

## Value ISO20022.Seev042001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev042001.Frequency25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev042001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev042001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.InstructedBalance20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OptnDtls|global::System.Collections.Generic.List<ISO20022.Seev042001.InstructedCorporateActionOption21>||XmlElement()||
|+|TtlPrtctInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TtlRjctdInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TtlPdgInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TtlCancInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TtlAccptdInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|TtlInstdBal|ISO20022.Seev042001.BalanceFormat11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OptnDtls""",OptnDtls),validElement(OptnDtls),validElement(TtlPrtctInstrBal),validElement(TtlRjctdInstrBal),validElement(TtlPdgInstrBal),validElement(TtlCancInstrBal),validElement(TtlAccptdInstrBal),validElement(TtlInstdBal))|

---

## Value ISO20022.Seev042001.InstructedCorporateActionOption21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OptnInstrDtls|global::System.Collections.Generic.List<ISO20022.Seev042001.OptionInstructionDetails11>||XmlElement()||
|+|EvtDdlns|ISO20022.Seev042001.CorporateActionEventDeadlines3||XmlElement()||
|+|OptnPrtctInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OptnRtrdInstdBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OptnRjctdInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OptnPdgInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OptnCancInstrBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OptnAccptdInstdBal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|DfltActn|ISO20022.Seev042001.DefaultProcessingOrStandingInstruction2Choice||XmlElement()||
|+|InstdBal|ISO20022.Seev042001.BalanceFormat11Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev042001.CorporateActionOption30Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OptnInstrDtls""",OptnInstrDtls),validElement(OptnInstrDtls),validElement(EvtDdlns),validElement(OptnPrtctInstrBal),validElement(OptnRtrdInstdBal),validElement(OptnRjctdInstrBal),validElement(OptnPdgInstrBal),validElement(OptnCancInstrBal),validElement(OptnAccptdInstdBal),validElement(DfltActn),validElement(InstdBal),validElement(OptnTp),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""))|

---

## Value ISO20022.Seev042001.InstructionProcessingStatus56Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rtrd|ISO20022.Seev042001.ReturnedStatus2Choice||XmlElement()||
|+|Ucvrd|ISO20022.Seev042001.NoSpecifiedReason1||XmlElement()||
|+|Cvrd|ISO20022.Seev042001.NoSpecifiedReason1||XmlElement()||
|+|PdgCxl|ISO20022.Seev042001.PendingCancellationStatus13Choice||XmlElement()||
|+|Pdg|ISO20022.Seev042001.PendingStatus71Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev042001.RejectedStatus58Choice||XmlElement()||
|+|AccptdForFrthrPrcg|ISO20022.Seev042001.NoSpecifiedReason1||XmlElement()||
|+|Canc|ISO20022.Seev042001.CancelledStatus12Choice||XmlElement()||
|+|Accptd|ISO20022.Seev042001.NoSpecifiedReason1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rtrd),validElement(Ucvrd),validElement(Cvrd),validElement(PdgCxl),validElement(Pdg),validElement(Rjctd),validElement(AccptdForFrthrPrcg),validElement(Canc),validElement(Accptd),validChoice(Rtrd,Ucvrd,Cvrd,PdgCxl,Pdg,Rjctd,AccptdForFrthrPrcg,Canc,Accptd))|

---

## Enum ISO20022.Seev042001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev042001.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.NotificationIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|ISO20022.Seev042001.DateAndDateTime2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CreDtTm))|

---

## Value ISO20022.Seev042001.OptionInstructionDetails11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstrSts|ISO20022.Seev042001.InstructionProcessingStatus56Choice||XmlElement()||
|+|InstrNrrtv|String||XmlElement()||
|+|CstmrRef|String||XmlElement()||
|+|CondlQty|ISO20022.Seev042001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|BidPric|ISO20022.Seev042001.PriceFormat74Choice||XmlElement()||
|+|CoverPrtctDt|DateTime||XmlElement()||
|+|PrtctDt|DateTime||XmlElement()||
|+|InstrDt|DateTime||XmlElement()||
|+|InstrQty|ISO20022.Seev042001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|PrtctInd|String||XmlElement()||
|+|InstrSeqNb|String||XmlElement()||
|+|InstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstrSts),validElement(CondlQty),validElement(BidPric),validElement(InstrQty),validPattern("""InstrSeqNb""",InstrSeqNb,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Seev042001.OriginalAndCurrentQuantities6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev042001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev042001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Seev042001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev042001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Seev042001.PendingBalance7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgTxs|global::System.Collections.Generic.List<ISO20022.Seev042001.SettlementTypeAndIdentification25>||XmlElement()||
|+|Bal|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PdgTxs""",PdgTxs),validElement(PdgTxs),validElement(Bal))|

---

## Value ISO20022.Seev042001.PendingCancellationReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042001.PendingCancellationReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DQCS|Int32||XmlEnum("""DQCS""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev042001.PendingCancellationStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042001.PendingCancellationStatusReason7>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042001.PendingCancellationStatusReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042001.PendingCancellationReason5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev042001.PendingReason27Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IPED|Int32||XmlEnum("""IPED""")||
||IPAW|Int32||XmlEnum("""IPAW""")||
||BSTR|Int32||XmlEnum("""BSTR""")||
||SNAV|Int32||XmlEnum("""SNAV""")||
||MTAX|Int32||XmlEnum("""MTAX""")||
||NTAX|Int32||XmlEnum("""NTAX""")||
||ITAX|Int32||XmlEnum("""ITAX""")||
||DQCS|Int32||XmlEnum("""DQCS""")||
||CERT|Int32||XmlEnum("""CERT""")||
||PENR|Int32||XmlEnum("""PENR""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LACK|Int32||XmlEnum("""LACK""")||
||MONY|Int32||XmlEnum("""MONY""")||
||MCER|Int32||XmlEnum("""MCER""")||
||FULL|Int32||XmlEnum("""FULL""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev042001.PendingReason66Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.PendingStatus71Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042001.PendingStatusReason27>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042001.PendingStatusReason27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042001.PendingReason66Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Value ISO20022.Seev042001.PercentagePrice2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|Decimal||XmlElement()||
|+|PctgPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.PriceFormat74Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev042001.AmountPrice3||XmlElement()||
|+|PctgPric|ISO20022.Seev042001.PercentagePrice2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPric),validElement(PctgPric),validChoice(NotSpcfdPric,AmtPric,PctgPric))|

---

## Enum ISO20022.Seev042001.PriceRateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YIEL|Int32||XmlEnum("""YIEL""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Seev042001.PriceValueType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev042001.ProprietaryQuantity7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev042001.ProprietaryQuantity8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Enum ISO20022.Seev042001.ProtectTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COVR|Int32||XmlEnum("""COVR""")||
||COVP|Int32||XmlEnum("""COVP""")||
||PROT|Int32||XmlEnum("""PROT""")||

---

## Value ISO20022.Seev042001.Quantity48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev042001.ProprietaryQuantity8||XmlElement()||
|+|Qty|ISO20022.Seev042001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev042001.Quantity49Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev042001.ProprietaryQuantity7||XmlElement()||
|+|QtyChc|ISO20022.Seev042001.Quantity50Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(QtyChc),validChoice(PrtryQty,QtyChc))|

---

## Value ISO20022.Seev042001.Quantity50Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgndQty|ISO20022.Seev042001.SignedQuantityFormat10||XmlElement()||
|+|OrgnlAndCurFaceAmt|ISO20022.Seev042001.OriginalAndCurrentQuantities6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgndQty),validElement(OrgnlAndCurFaceAmt),validChoice(SgndQty,OrgnlAndCurFaceAmt))|

---

## Value ISO20022.Seev042001.RejectedReason58Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042001.RejectedStatus58Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042001.RejectedStatusReason57>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042001.RejectedStatusReason57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042001.RejectedReason58Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev042001.RejectionReason86Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IPED|Int32||XmlEnum("""IPED""")||
||IPAW|Int32||XmlEnum("""IPAW""")||
||REJA|Int32||XmlEnum("""REJA""")||
||TRTI|Int32||XmlEnum("""TRTI""")||
||PRON|Int32||XmlEnum("""PRON""")||
||PROT|Int32||XmlEnum("""PROT""")||
||PROI|Int32||XmlEnum("""PROI""")||
||DUPL|Int32||XmlEnum("""DUPL""")||
||CTCT|Int32||XmlEnum("""CTCT""")||
||BSTR|Int32||XmlEnum("""BSTR""")||
||SHAR|Int32||XmlEnum("""SHAR""")||
||INIR|Int32||XmlEnum("""INIR""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||DQBI|Int32||XmlEnum("""DQBI""")||
||DQBV|Int32||XmlEnum("""DQBV""")||
||IRDQ|Int32||XmlEnum("""IRDQ""")||
||DQAM|Int32||XmlEnum("""DQAM""")||
||DQCC|Int32||XmlEnum("""DQCC""")||
||DQCS|Int32||XmlEnum("""DQCS""")||
||EVNM|Int32||XmlEnum("""EVNM""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||REFT|Int32||XmlEnum("""REFT""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OPNM|Int32||XmlEnum("""OPNM""")||
||INTV|Int32||XmlEnum("""INTV""")||
||CANC|Int32||XmlEnum("""CANC""")||
||FULL|Int32||XmlEnum("""FULL""")||
||NMTY|Int32||XmlEnum("""NMTY""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LACK|Int32||XmlEnum("""LACK""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||OPTY|Int32||XmlEnum("""OPTY""")||
||INVA|Int32||XmlEnum("""INVA""")||
||CERT|Int32||XmlEnum("""CERT""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev042001.ReturnedReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042001.ReturnedStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROR|Int32||XmlEnum("""PROR""")||
||NARR|Int32||XmlEnum("""NARR""")||

---

## Value ISO20022.Seev042001.ReturnedStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042001.ReturnedStatusReason2>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042001.ReturnedStatusReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042001.ReturnedReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev042001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev042001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev042001.SafekeepingPlaceFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev042001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev042001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev042001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev042001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev042001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev042001.SettlementTypeAndIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmDt|ISO20022.Seev042001.DateAndDateTime2Choice||XmlElement()||
|+|TxId|String||XmlElement()||
|+|Pmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmDt))|

---

## Enum ISO20022.Seev042001.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev042001.SignedQuantityFormat10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|ISO20022.Seev042001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty))|

---

## Value ISO20022.Seev042001.SignedQuantityFormat11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev042001.Quantity48Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev042001.Statement72


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtfctnDdlnPrd|ISO20022.Seev042001.DateOrDateTimePeriod1Choice||XmlElement()||
|+|ActvtyInd|String||XmlElement()||
|+|UpdTp|ISO20022.Seev042001.UpdateType15Choice||XmlElement()||
|+|Frqcy|ISO20022.Seev042001.Frequency25Choice||XmlElement()||
|+|StmtDtTm|ISO20022.Seev042001.DateAndDateTime2Choice||XmlElement()||
|+|RptNb|String||XmlElement()||
|+|InstrAggtnPrd|ISO20022.Seev042001.DatePeriod2||XmlElement()||
|+|StmtId|String||XmlElement()||
|+|RptgTp|String||XmlElement()||
|+|StmtTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtfctnDdlnPrd),validElement(UpdTp),validElement(Frqcy),validElement(StmtDtTm),validPattern("""RptNb""",RptNb,"""[0-9]{1,5)"""),validElement(InstrAggtnPrd))|

---

## Enum ISO20022.Seev042001.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Seev042001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev042001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev042001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042001.UpdateType15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042001.GenericIdentification30||XmlElement()||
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

