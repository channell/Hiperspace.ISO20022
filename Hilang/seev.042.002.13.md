# seev.042.002.13
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev042002.AccountIdentification74 {
        + CorpActnEvtAndBal  : global::System.Collections.Generic.List~ISO20022.Seev042002.CorporateActionEventAndBalance27~
        + SfkpgPlc  : ISO20022.Seev042002.SafekeepingPlaceFormat46Choice
        + AcctOwnr  : ISO20022.Seev042002.PartyIdentification136Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
    }
    ISO20022.Seev042002.AccountIdentification74 *-- ISO20022.Seev042002.CorporateActionEventAndBalance27
    ISO20022.Seev042002.AccountIdentification74 *-- ISO20022.Seev042002.SafekeepingPlaceFormat46Choice
    ISO20022.Seev042002.AccountIdentification74 *-- ISO20022.Seev042002.PartyIdentification136Choice
    class ISO20022.Seev042002.AmountPrice5 {
        + PricVal  : ISO20022.Seev042002.RestrictedFINActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev042002.AmountPrice5 *-- ISO20022.Seev042002.RestrictedFINActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev042002.AmountPriceType1Code {
        PREM = 
        PLOT = 
        DISC = 
        ACTU = 
    }
    class ISO20022.Seev042002.BalanceFormat14Choice {
        + NotElgblBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + ElgblBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + Bal  : ISO20022.Seev042002.SignedQuantityFormat12
    }
    ISO20022.Seev042002.BalanceFormat14Choice *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.BalanceFormat14Choice *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.BalanceFormat14Choice *-- ISO20022.Seev042002.SignedQuantityFormat12
    class ISO20022.Seev042002.CancelledReason11Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.CancelledReason11Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.CancelledStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042002.CancelledStatusReason14~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042002.CancelledStatus15Choice *-- ISO20022.Seev042002.CancelledStatusReason14
    class ISO20022.Seev042002.CancelledStatusReason14 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042002.CancelledReason11Choice
    }
    ISO20022.Seev042002.CancelledStatusReason14 *-- ISO20022.Seev042002.CancelledReason11Choice
    class ISO20022.Seev042002.CancelledStatusReason6Code {
        OTHR = 
        CSUB = 
        CANS = 
        CANO = 
        CANI = 
    }
    class ISO20022.Seev042002.CorporateActionBalance51 {
        + PdgRctBal  : global::System.Collections.Generic.List~ISO20022.Seev042002.PendingBalance8~
        + PdgDlvryBal  : global::System.Collections.Generic.List~ISO20022.Seev042002.PendingBalance8~
        + OblgtdBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + RegdBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + InTrnsShipmntBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TradDtPosBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + StrtPosBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + SttlmPosBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + OutForRegnBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + OnLnBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + CollOutBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + CollInBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + BrrwdBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + BlckdBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TtlInstdBalDtls  : ISO20022.Seev042002.InstructedBalance21
        + UinstdBal  : ISO20022.Seev042002.BalanceFormat14Choice
        + TtlElgblBal  : ISO20022.Seev042002.Quantity80Choice
    }
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.PendingBalance8
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.PendingBalance8
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.InstructedBalance21
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.BalanceFormat14Choice
    ISO20022.Seev042002.CorporateActionBalance51 *-- ISO20022.Seev042002.Quantity80Choice
    class ISO20022.Seev042002.CorporateActionEventAndBalance27 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev042002.SupplementaryData1~
        + Bal  : ISO20022.Seev042002.CorporateActionBalance51
        + UndrlygScty  : ISO20022.Seev042002.SecurityIdentification20
        + GnlInf  : ISO20022.Seev042002.EventInformation18
    }
    ISO20022.Seev042002.CorporateActionEventAndBalance27 *-- ISO20022.Seev042002.SupplementaryData1
    ISO20022.Seev042002.CorporateActionEventAndBalance27 *-- ISO20022.Seev042002.CorporateActionBalance51
    ISO20022.Seev042002.CorporateActionEventAndBalance27 *-- ISO20022.Seev042002.SecurityIdentification20
    ISO20022.Seev042002.CorporateActionEventAndBalance27 *-- ISO20022.Seev042002.EventInformation18
    class ISO20022.Seev042002.CorporateActionEventDeadlines4 {
        + CoverPrtctDdln  : ISO20022.Seev042002.DateFormat49Choice
        + PrtctDdln  : ISO20022.Seev042002.DateFormat49Choice
        + MktDdln  : ISO20022.Seev042002.DateFormat49Choice
        + RspnDdln  : ISO20022.Seev042002.DateFormat54Choice
        + EarlyRspnDdln  : ISO20022.Seev042002.DateFormat49Choice
    }
    ISO20022.Seev042002.CorporateActionEventDeadlines4 *-- ISO20022.Seev042002.DateFormat49Choice
    ISO20022.Seev042002.CorporateActionEventDeadlines4 *-- ISO20022.Seev042002.DateFormat49Choice
    ISO20022.Seev042002.CorporateActionEventDeadlines4 *-- ISO20022.Seev042002.DateFormat49Choice
    ISO20022.Seev042002.CorporateActionEventDeadlines4 *-- ISO20022.Seev042002.DateFormat54Choice
    ISO20022.Seev042002.CorporateActionEventDeadlines4 *-- ISO20022.Seev042002.DateFormat49Choice
    class ISO20022.Seev042002.CorporateActionEventType117Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.CorporateActionEventType117Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.CorporateActionEventType40Code {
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
    class ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev042002.SupplementaryData1~
        # AcctAndStmtDtls  : global::System.Collections.Generic.List~ISO20022.Seev042002.AccountIdentification74~
        # StmtGnlDtls  : ISO20022.Seev042002.Statement75
        # Pgntn  : ISO20022.Seev042002.Pagination1
    }
    ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13 *-- ISO20022.Seev042002.SupplementaryData1
    ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13 *-- ISO20022.Seev042002.AccountIdentification74
    ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13 *-- ISO20022.Seev042002.Statement75
    ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13 *-- ISO20022.Seev042002.Pagination1
    class ISO20022.Seev042002.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev042002.CorporateActionMandatoryVoluntary4Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.CorporateActionMandatoryVoluntary4Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.CorporateActionOption11Code {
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
    class ISO20022.Seev042002.CorporateActionOption36Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.CorporateActionOption36Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.CorporateActionStatementReportingType1Code {
        SAME = 
        MASE = 
    }
    class ISO20022.Seev042002.CorporateActionStatementType2Code {
        BALI = 
        BALO = 
        ALLL = 
        MISS = 
    }
    class ISO20022.Seev042002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Seev042002.DateCode22Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.DateCode22Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.DateCode26Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.DateCode26Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.DateCodeAndTimeFormat4 {
        + Tm  : DateTime
        + DtCd  : ISO20022.Seev042002.DateCode26Choice
    }
    ISO20022.Seev042002.DateCodeAndTimeFormat4 *-- ISO20022.Seev042002.DateCode26Choice
    class ISO20022.Seev042002.DateFormat49Choice {
        + DtCd  : ISO20022.Seev042002.DateCode22Choice
        + Dt  : ISO20022.Seev042002.DateAndDateTime2Choice
    }
    ISO20022.Seev042002.DateFormat49Choice *-- ISO20022.Seev042002.DateCode22Choice
    ISO20022.Seev042002.DateFormat49Choice *-- ISO20022.Seev042002.DateAndDateTime2Choice
    class ISO20022.Seev042002.DateFormat54Choice {
        + DtCd  : ISO20022.Seev042002.DateCode22Choice
        + DtCdAndTm  : ISO20022.Seev042002.DateCodeAndTimeFormat4
        + Dt  : ISO20022.Seev042002.DateAndDateTime2Choice
    }
    ISO20022.Seev042002.DateFormat54Choice *-- ISO20022.Seev042002.DateCode22Choice
    ISO20022.Seev042002.DateFormat54Choice *-- ISO20022.Seev042002.DateCodeAndTimeFormat4
    ISO20022.Seev042002.DateFormat54Choice *-- ISO20022.Seev042002.DateAndDateTime2Choice
    class ISO20022.Seev042002.DateOrDateTimePeriod1Choice {
        + DtTm  : ISO20022.Seev042002.DateTimePeriod1
        + Dt  : ISO20022.Seev042002.DatePeriod2
    }
    ISO20022.Seev042002.DateOrDateTimePeriod1Choice *-- ISO20022.Seev042002.DateTimePeriod1
    ISO20022.Seev042002.DateOrDateTimePeriod1Choice *-- ISO20022.Seev042002.DatePeriod2
    class ISO20022.Seev042002.DatePeriod2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Seev042002.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Seev042002.DateType7Code {
        ONGO = 
    }
    class ISO20022.Seev042002.DateType8Code {
        ONGO = 
        UKWN = 
    }
    class ISO20022.Seev042002.DefaultProcessingOrStandingInstruction2Choice {
        + StgInstrInd  : String
        + DfltOptnInd  : String
    }
    class ISO20022.Seev042002.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Seev042002.EventFrequency4Code {
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Seev042002.EventInformation18 {
        + LastNtfctnId  : ISO20022.Seev042002.NotificationIdentification6
        + MndtryVlntryEvtTp  : ISO20022.Seev042002.CorporateActionMandatoryVoluntary4Choice
        + EvtTp  : ISO20022.Seev042002.CorporateActionEventType117Choice
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev042002.EventInformation18 *-- ISO20022.Seev042002.NotificationIdentification6
    ISO20022.Seev042002.EventInformation18 *-- ISO20022.Seev042002.CorporateActionMandatoryVoluntary4Choice
    ISO20022.Seev042002.EventInformation18 *-- ISO20022.Seev042002.CorporateActionEventType117Choice
    class ISO20022.Seev042002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev042002.Frequency26Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.Frequency26Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev042002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev042002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Seev042002.GenericIdentification47
    }
    ISO20022.Seev042002.GenericIdentification85 *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev042002.InstructedBalance21 {
        + OptnDtls  : global::System.Collections.Generic.List~ISO20022.Seev042002.InstructedCorporateActionOption22~
        + TtlPrtctInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TtlRjctdInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TtlPdgInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TtlCancInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TtlAccptdInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + TtlInstdBal  : ISO20022.Seev042002.BalanceFormat14Choice
    }
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.InstructedCorporateActionOption22
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedBalance21 *-- ISO20022.Seev042002.BalanceFormat14Choice
    class ISO20022.Seev042002.InstructedCorporateActionOption22 {
        + OptnInstrDtls  : global::System.Collections.Generic.List~ISO20022.Seev042002.OptionInstructionDetails12~
        + EvtDdlns  : ISO20022.Seev042002.CorporateActionEventDeadlines4
        + OptnPrtctInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + OptnRtrdInstdBal  : ISO20022.Seev042002.SignedQuantityFormat16
        + OptnRjctdInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + OptnPdgInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + OptnCancInstrBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + OptnAccptdInstdBal  : ISO20022.Seev042002.SignedQuantityFormat13
        + DfltActn  : ISO20022.Seev042002.DefaultProcessingOrStandingInstruction2Choice
        + InstdBal  : ISO20022.Seev042002.BalanceFormat14Choice
        + OptnTp  : ISO20022.Seev042002.CorporateActionOption36Choice
        + OptnNb  : String
    }
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.OptionInstructionDetails12
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.CorporateActionEventDeadlines4
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.SignedQuantityFormat16
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.DefaultProcessingOrStandingInstruction2Choice
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.BalanceFormat14Choice
    ISO20022.Seev042002.InstructedCorporateActionOption22 *-- ISO20022.Seev042002.CorporateActionOption36Choice
    class ISO20022.Seev042002.InstructionProcessingStatus57Choice {
        + Rtrd  : ISO20022.Seev042002.ReturnedStatus1Choice
        + Ucvrd  : ISO20022.Seev042002.NoSpecifiedReason1
        + Cvrd  : ISO20022.Seev042002.NoSpecifiedReason1
        + PdgCxl  : ISO20022.Seev042002.PendingCancellationStatus16Choice
        + Pdg  : ISO20022.Seev042002.PendingStatus72Choice
        + Rjctd  : ISO20022.Seev042002.RejectedStatus59Choice
        + AccptdForFrthrPrcg  : ISO20022.Seev042002.NoSpecifiedReason1
        + Canc  : ISO20022.Seev042002.CancelledStatus15Choice
        + Accptd  : ISO20022.Seev042002.NoSpecifiedReason1
    }
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.ReturnedStatus1Choice
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.NoSpecifiedReason1
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.NoSpecifiedReason1
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.PendingCancellationStatus16Choice
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.PendingStatus72Choice
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.RejectedStatus59Choice
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.NoSpecifiedReason1
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.CancelledStatus15Choice
    ISO20022.Seev042002.InstructionProcessingStatus57Choice *-- ISO20022.Seev042002.NoSpecifiedReason1
    class ISO20022.Seev042002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev042002.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev042002.NotificationIdentification6 {
        + CreDtTm  : ISO20022.Seev042002.DateAndDateTime2Choice
        + Id  : String
    }
    ISO20022.Seev042002.NotificationIdentification6 *-- ISO20022.Seev042002.DateAndDateTime2Choice
    class ISO20022.Seev042002.OptionInstructionDetails12 {
        + InstrSts  : ISO20022.Seev042002.InstructionProcessingStatus57Choice
        + InstrNrrtv  : String
        + CstmrRef  : String
        + CondlQty  : ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
        + BidPric  : ISO20022.Seev042002.PriceFormat82Choice
        + CoverPrtctDt  : DateTime
        + PrtctDt  : DateTime
        + InstrDt  : DateTime
        + InstrQty  : ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
        + PrtctInd  : String
        + InstrSeqNb  : String
        + InstrId  : String
    }
    ISO20022.Seev042002.OptionInstructionDetails12 *-- ISO20022.Seev042002.InstructionProcessingStatus57Choice
    ISO20022.Seev042002.OptionInstructionDetails12 *-- ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
    ISO20022.Seev042002.OptionInstructionDetails12 *-- ISO20022.Seev042002.PriceFormat82Choice
    ISO20022.Seev042002.OptionInstructionDetails12 *-- ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev042002.OriginalAndCurrentQuantities7 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + ShrtLngPos  : String
    }
    class ISO20022.Seev042002.OtherIdentification2 {
        + Tp  : ISO20022.Seev042002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev042002.OtherIdentification2 *-- ISO20022.Seev042002.IdentificationSource4Choice
    class ISO20022.Seev042002.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Seev042002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Seev042002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Seev042002.PartyIdentification136Choice *-- ISO20022.Seev042002.GenericIdentification84
    class ISO20022.Seev042002.PendingBalance8 {
        + PdgTxs  : global::System.Collections.Generic.List~ISO20022.Seev042002.SettlementTypeAndIdentification26~
        + Bal  : ISO20022.Seev042002.SignedQuantityFormat13
    }
    ISO20022.Seev042002.PendingBalance8 *-- ISO20022.Seev042002.SettlementTypeAndIdentification26
    ISO20022.Seev042002.PendingBalance8 *-- ISO20022.Seev042002.SignedQuantityFormat13
    class ISO20022.Seev042002.PendingCancellationReason5Code {
        OTHR = 
        LATE = 
        DQCS = 
        DQUA = 
        ADEA = 
    }
    class ISO20022.Seev042002.PendingCancellationReason6Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.PendingCancellationReason6Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.PendingCancellationStatus16Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042002.PendingCancellationStatusReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042002.PendingCancellationStatus16Choice *-- ISO20022.Seev042002.PendingCancellationStatusReason9
    class ISO20022.Seev042002.PendingCancellationStatusReason9 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042002.PendingCancellationReason6Choice
    }
    ISO20022.Seev042002.PendingCancellationStatusReason9 *-- ISO20022.Seev042002.PendingCancellationReason6Choice
    class ISO20022.Seev042002.PendingReason27Code {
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
    class ISO20022.Seev042002.PendingReason68Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.PendingReason68Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.PendingStatus72Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042002.PendingStatusReason28~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042002.PendingStatus72Choice *-- ISO20022.Seev042002.PendingStatusReason28
    class ISO20022.Seev042002.PendingStatusReason28 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042002.PendingReason68Choice
    }
    ISO20022.Seev042002.PendingStatusReason28 *-- ISO20022.Seev042002.PendingReason68Choice
    class ISO20022.Seev042002.PercentagePrice2 {
        + PricVal  : Decimal
        + PctgPricTp  : String
    }
    class ISO20022.Seev042002.PriceFormat82Choice {
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev042002.AmountPrice5
        + PctgPric  : ISO20022.Seev042002.PercentagePrice2
    }
    ISO20022.Seev042002.PriceFormat82Choice *-- ISO20022.Seev042002.AmountPrice5
    ISO20022.Seev042002.PriceFormat82Choice *-- ISO20022.Seev042002.PercentagePrice2
    class ISO20022.Seev042002.PriceRateType3Code {
        YIEL = 
        PRCT = 
        PREM = 
        DISC = 
    }
    class ISO20022.Seev042002.PriceValueType10Code {
        UKWN = 
    }
    class ISO20022.Seev042002.ProprietaryQuantity10 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
        + ShrtLngPos  : String
    }
    class ISO20022.Seev042002.ProprietaryQuantity9 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev042002.ProtectTransactionType2Code {
        COVR = 
        COVP = 
        PROT = 
    }
    class ISO20022.Seev042002.Quantity53Choice {
        + PrtryQty  : ISO20022.Seev042002.ProprietaryQuantity9
        + Qty  : ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Seev042002.Quantity53Choice *-- ISO20022.Seev042002.ProprietaryQuantity9
    ISO20022.Seev042002.Quantity53Choice *-- ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev042002.Quantity57Choice {
        + SgndQty  : ISO20022.Seev042002.SignedQuantityFormat13
        + OrgnlAndCurFaceAmt  : ISO20022.Seev042002.OriginalAndCurrentQuantities7
    }
    ISO20022.Seev042002.Quantity57Choice *-- ISO20022.Seev042002.SignedQuantityFormat13
    ISO20022.Seev042002.Quantity57Choice *-- ISO20022.Seev042002.OriginalAndCurrentQuantities7
    class ISO20022.Seev042002.Quantity80Choice {
        + PrtryQty  : ISO20022.Seev042002.ProprietaryQuantity10
        + QtyChc  : ISO20022.Seev042002.Quantity57Choice
    }
    ISO20022.Seev042002.Quantity80Choice *-- ISO20022.Seev042002.ProprietaryQuantity10
    ISO20022.Seev042002.Quantity80Choice *-- ISO20022.Seev042002.Quantity57Choice
    class ISO20022.Seev042002.RejectedReason61Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.RejectedReason61Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.RejectedStatus59Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042002.RejectedStatusReason58~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042002.RejectedStatus59Choice *-- ISO20022.Seev042002.RejectedStatusReason58
    class ISO20022.Seev042002.RejectedStatusReason58 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042002.RejectedReason61Choice
    }
    ISO20022.Seev042002.RejectedStatusReason58 *-- ISO20022.Seev042002.RejectedReason61Choice
    class ISO20022.Seev042002.RejectionReason86Code {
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
    class ISO20022.Seev042002.RestrictedFINActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev042002.ReturnedReason1Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.ReturnedReason1Choice *-- ISO20022.Seev042002.GenericIdentification47
    class ISO20022.Seev042002.ReturnedStatus1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev042002.ReturnedStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev042002.ReturnedStatus1Choice *-- ISO20022.Seev042002.ReturnedStatusReason1
    class ISO20022.Seev042002.ReturnedStatus1Code {
        PROR = 
        NARR = 
    }
    class ISO20022.Seev042002.ReturnedStatusReason1 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev042002.ReturnedReason1Choice
    }
    ISO20022.Seev042002.ReturnedStatusReason1 *-- ISO20022.Seev042002.ReturnedReason1Choice
    class ISO20022.Seev042002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev042002.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev042002.SafekeepingPlaceFormat46Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification85
        + TpAndId  : ISO20022.Seev042002.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev042002.SafekeepingPlaceTypeAndText9
    }
    ISO20022.Seev042002.SafekeepingPlaceFormat46Choice *-- ISO20022.Seev042002.GenericIdentification85
    ISO20022.Seev042002.SafekeepingPlaceFormat46Choice *-- ISO20022.Seev042002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev042002.SafekeepingPlaceFormat46Choice *-- ISO20022.Seev042002.SafekeepingPlaceTypeAndText9
    class ISO20022.Seev042002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev042002.SafekeepingPlaceTypeAndText9 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev042002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev042002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Seev042002.SecurityIdentification20 *-- ISO20022.Seev042002.OtherIdentification2
    class ISO20022.Seev042002.SettlementTypeAndIdentification26 {
        + SttlmDt  : ISO20022.Seev042002.DateAndDateTime2Choice
        + TxId  : String
        + Pmt  : String
    }
    ISO20022.Seev042002.SettlementTypeAndIdentification26 *-- ISO20022.Seev042002.DateAndDateTime2Choice
    class ISO20022.Seev042002.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev042002.SignedQuantityFormat12 {
        + QtyChc  : ISO20022.Seev042002.Quantity53Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev042002.SignedQuantityFormat12 *-- ISO20022.Seev042002.Quantity53Choice
    class ISO20022.Seev042002.SignedQuantityFormat13 {
        + Qty  : ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev042002.SignedQuantityFormat13 *-- ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev042002.SignedQuantityFormat16 {
        + Qty  : ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev042002.SignedQuantityFormat16 *-- ISO20022.Seev042002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev042002.Statement75 {
        + NtfctnDdlnPrd  : ISO20022.Seev042002.DateOrDateTimePeriod1Choice
        + ActvtyInd  : String
        + UpdTp  : ISO20022.Seev042002.UpdateType16Choice
        + Frqcy  : ISO20022.Seev042002.Frequency26Choice
        + StmtDtTm  : ISO20022.Seev042002.DateAndDateTime2Choice
        + RptNb  : String
        + InstrAggtnPrd  : ISO20022.Seev042002.DatePeriod2
        + StmtId  : String
        + RptgTp  : String
        + StmtTp  : String
    }
    ISO20022.Seev042002.Statement75 *-- ISO20022.Seev042002.DateOrDateTimePeriod1Choice
    ISO20022.Seev042002.Statement75 *-- ISO20022.Seev042002.UpdateType16Choice
    ISO20022.Seev042002.Statement75 *-- ISO20022.Seev042002.Frequency26Choice
    ISO20022.Seev042002.Statement75 *-- ISO20022.Seev042002.DateAndDateTime2Choice
    ISO20022.Seev042002.Statement75 *-- ISO20022.Seev042002.DatePeriod2
    class ISO20022.Seev042002.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Seev042002.SupplementaryData1 {
        + Envlp  : ISO20022.Seev042002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev042002.SupplementaryData1 *-- ISO20022.Seev042002.SupplementaryDataEnvelope1
    class ISO20022.Seev042002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Seev042002.UpdateType16Choice {
        + Prtry  : ISO20022.Seev042002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev042002.UpdateType16Choice *-- ISO20022.Seev042002.GenericIdentification47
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

## Value ISO20022.Seev042002.AccountIdentification74


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnEvtAndBal|global::System.Collections.Generic.List<ISO20022.Seev042002.CorporateActionEventAndBalance27>||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev042002.SafekeepingPlaceFormat46Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Seev042002.PartyIdentification136Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CorpActnEvtAndBal""",CorpActnEvtAndBal),validElement(CorpActnEvtAndBal),validElement(SfkpgPlc),validElement(AcctOwnr),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Seev042002.AmountPrice5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|ISO20022.Seev042002.RestrictedFINActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricVal))|

---

## Enum ISO20022.Seev042002.AmountPriceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREM|Int32||XmlEnum("""PREM""")||
||PLOT|Int32||XmlEnum("""PLOT""")||
||DISC|Int32||XmlEnum("""DISC""")||
||ACTU|Int32||XmlEnum("""ACTU""")||

---

## Value ISO20022.Seev042002.BalanceFormat14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotElgblBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|ElgblBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|Bal|ISO20022.Seev042002.SignedQuantityFormat12||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NotElgblBal),validElement(ElgblBal),validElement(Bal),validChoice(NotElgblBal,ElgblBal,Bal))|

---

## Value ISO20022.Seev042002.CancelledReason11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.CancelledStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042002.CancelledStatusReason14>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042002.CancelledStatusReason14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042002.CancelledReason11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev042002.CancelledStatusReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev042002.CorporateActionBalance51


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgRctBal|global::System.Collections.Generic.List<ISO20022.Seev042002.PendingBalance8>||XmlElement()||
|+|PdgDlvryBal|global::System.Collections.Generic.List<ISO20022.Seev042002.PendingBalance8>||XmlElement()||
|+|OblgtdBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|RegdBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|InTrnsShipmntBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TradDtPosBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|StrtPosBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|SttlmPosBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OutForRegnBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OnLnBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|CollOutBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|CollInBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|BrrwdBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|BlckdBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TtlInstdBalDtls|ISO20022.Seev042002.InstructedBalance21||XmlElement()||
|+|UinstdBal|ISO20022.Seev042002.BalanceFormat14Choice||XmlElement()||
|+|TtlElgblBal|ISO20022.Seev042002.Quantity80Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PdgRctBal""",PdgRctBal),validElement(PdgRctBal),validList("""PdgDlvryBal""",PdgDlvryBal),validElement(PdgDlvryBal),validElement(OblgtdBal),validElement(RegdBal),validElement(InTrnsShipmntBal),validElement(TradDtPosBal),validElement(StrtPosBal),validElement(SttlmPosBal),validElement(OutForRegnBal),validElement(OnLnBal),validElement(CollOutBal),validElement(CollInBal),validElement(BrrwdBal),validElement(BlckdBal),validElement(TtlInstdBalDtls),validElement(UinstdBal),validElement(TtlElgblBal))|

---

## Value ISO20022.Seev042002.CorporateActionEventAndBalance27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev042002.SupplementaryData1>||XmlElement()||
|+|Bal|ISO20022.Seev042002.CorporateActionBalance51||XmlElement()||
|+|UndrlygScty|ISO20022.Seev042002.SecurityIdentification20||XmlElement()||
|+|GnlInf|ISO20022.Seev042002.EventInformation18||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Bal),validElement(UndrlygScty),validElement(GnlInf))|

---

## Value ISO20022.Seev042002.CorporateActionEventDeadlines4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CoverPrtctDdln|ISO20022.Seev042002.DateFormat49Choice||XmlElement()||
|+|PrtctDdln|ISO20022.Seev042002.DateFormat49Choice||XmlElement()||
|+|MktDdln|ISO20022.Seev042002.DateFormat49Choice||XmlElement()||
|+|RspnDdln|ISO20022.Seev042002.DateFormat54Choice||XmlElement()||
|+|EarlyRspnDdln|ISO20022.Seev042002.DateFormat49Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CoverPrtctDdln),validElement(PrtctDdln),validElement(MktDdln),validElement(RspnDdln),validElement(EarlyRspnDdln))|

---

## Value ISO20022.Seev042002.CorporateActionEventType117Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042002.CorporateActionEventType40Code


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

## Entity ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev042002.SupplementaryData1>||XmlElement()||
|#|AcctAndStmtDtls|global::System.Collections.Generic.List<ISO20022.Seev042002.AccountIdentification74>||XmlElement()||
|#|StmtGnlDtls|ISO20022.Seev042002.Statement75||XmlElement()||
|#|Pgntn|ISO20022.Seev042002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""AcctAndStmtDtls""",AcctAndStmtDtls),validList("""AcctAndStmtDtls""",AcctAndStmtDtls),validElement(AcctAndStmtDtls),validElement(StmtGnlDtls),validElement(Pgntn))|

---

## Enum ISO20022.Seev042002.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev042002.CorporateActionMandatoryVoluntary4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042002.CorporateActionOption11Code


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

## Value ISO20022.Seev042002.CorporateActionOption36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev042002.CorporateActionStatementReportingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SAME|Int32||XmlEnum("""SAME""")||
||MASE|Int32||XmlEnum("""MASE""")||

---

## Enum ISO20022.Seev042002.CorporateActionStatementType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BALI|Int32||XmlEnum("""BALI""")||
||BALO|Int32||XmlEnum("""BALO""")||
||ALLL|Int32||XmlEnum("""ALLL""")||
||MISS|Int32||XmlEnum("""MISS""")||

---

## Value ISO20022.Seev042002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Seev042002.DateCode22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.DateCode26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.DateCodeAndTimeFormat4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|DtCd|ISO20022.Seev042002.DateCode26Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd))|

---

## Value ISO20022.Seev042002.DateFormat49Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev042002.DateCode22Choice||XmlElement()||
|+|Dt|ISO20022.Seev042002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Seev042002.DateFormat54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev042002.DateCode22Choice||XmlElement()||
|+|DtCdAndTm|ISO20022.Seev042002.DateCodeAndTimeFormat4||XmlElement()||
|+|Dt|ISO20022.Seev042002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(DtCdAndTm),validElement(Dt),validChoice(DtCd,DtCdAndTm,Dt))|

---

## Value ISO20022.Seev042002.DateOrDateTimePeriod1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|ISO20022.Seev042002.DateTimePeriod1||XmlElement()||
|+|Dt|ISO20022.Seev042002.DatePeriod2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtTm),validElement(Dt),validChoice(DtTm,Dt))|

---

## Value ISO20022.Seev042002.DatePeriod2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042002.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev042002.DateType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||

---

## Enum ISO20022.Seev042002.DateType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev042002.DefaultProcessingOrStandingInstruction2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StgInstrInd|String||XmlElement()||
|+|DfltOptnInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(StgInstrInd,DfltOptnInd))|

---

## Enum ISO20022.Seev042002.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Seev042002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrStmtRpt|ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrStmtRpt))|

---

## Enum ISO20022.Seev042002.EventFrequency4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Seev042002.EventInformation18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNtfctnId|ISO20022.Seev042002.NotificationIdentification6||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev042002.CorporateActionMandatoryVoluntary4Choice||XmlElement()||
|+|EvtTp|ISO20022.Seev042002.CorporateActionEventType117Choice||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LastNtfctnId),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validPattern("""OffclCorpActnEvtId""",OffclCorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev042002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev042002.Frequency26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev042002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev042002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Seev042002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.InstructedBalance21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OptnDtls|global::System.Collections.Generic.List<ISO20022.Seev042002.InstructedCorporateActionOption22>||XmlElement()||
|+|TtlPrtctInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TtlRjctdInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TtlPdgInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TtlCancInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TtlAccptdInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|TtlInstdBal|ISO20022.Seev042002.BalanceFormat14Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OptnDtls""",OptnDtls),validElement(OptnDtls),validElement(TtlPrtctInstrBal),validElement(TtlRjctdInstrBal),validElement(TtlPdgInstrBal),validElement(TtlCancInstrBal),validElement(TtlAccptdInstrBal),validElement(TtlInstdBal))|

---

## Value ISO20022.Seev042002.InstructedCorporateActionOption22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OptnInstrDtls|global::System.Collections.Generic.List<ISO20022.Seev042002.OptionInstructionDetails12>||XmlElement()||
|+|EvtDdlns|ISO20022.Seev042002.CorporateActionEventDeadlines4||XmlElement()||
|+|OptnPrtctInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OptnRtrdInstdBal|ISO20022.Seev042002.SignedQuantityFormat16||XmlElement()||
|+|OptnRjctdInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OptnPdgInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OptnCancInstrBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OptnAccptdInstdBal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|DfltActn|ISO20022.Seev042002.DefaultProcessingOrStandingInstruction2Choice||XmlElement()||
|+|InstdBal|ISO20022.Seev042002.BalanceFormat14Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev042002.CorporateActionOption36Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OptnInstrDtls""",OptnInstrDtls),validElement(OptnInstrDtls),validElement(EvtDdlns),validElement(OptnPrtctInstrBal),validElement(OptnRtrdInstdBal),validElement(OptnRjctdInstrBal),validElement(OptnPdgInstrBal),validElement(OptnCancInstrBal),validElement(OptnAccptdInstdBal),validElement(DfltActn),validElement(InstdBal),validElement(OptnTp),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""))|

---

## Value ISO20022.Seev042002.InstructionProcessingStatus57Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rtrd|ISO20022.Seev042002.ReturnedStatus1Choice||XmlElement()||
|+|Ucvrd|ISO20022.Seev042002.NoSpecifiedReason1||XmlElement()||
|+|Cvrd|ISO20022.Seev042002.NoSpecifiedReason1||XmlElement()||
|+|PdgCxl|ISO20022.Seev042002.PendingCancellationStatus16Choice||XmlElement()||
|+|Pdg|ISO20022.Seev042002.PendingStatus72Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev042002.RejectedStatus59Choice||XmlElement()||
|+|AccptdForFrthrPrcg|ISO20022.Seev042002.NoSpecifiedReason1||XmlElement()||
|+|Canc|ISO20022.Seev042002.CancelledStatus15Choice||XmlElement()||
|+|Accptd|ISO20022.Seev042002.NoSpecifiedReason1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rtrd),validElement(Ucvrd),validElement(Cvrd),validElement(PdgCxl),validElement(Pdg),validElement(Rjctd),validElement(AccptdForFrthrPrcg),validElement(Canc),validElement(Accptd),validChoice(Rtrd,Ucvrd,Cvrd,PdgCxl,Pdg,Rjctd,AccptdForFrthrPrcg,Canc,Accptd))|

---

## Enum ISO20022.Seev042002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev042002.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042002.NotificationIdentification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|ISO20022.Seev042002.DateAndDateTime2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CreDtTm),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev042002.OptionInstructionDetails12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstrSts|ISO20022.Seev042002.InstructionProcessingStatus57Choice||XmlElement()||
|+|InstrNrrtv|String||XmlElement()||
|+|CstmrRef|String||XmlElement()||
|+|CondlQty|ISO20022.Seev042002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|BidPric|ISO20022.Seev042002.PriceFormat82Choice||XmlElement()||
|+|CoverPrtctDt|DateTime||XmlElement()||
|+|PrtctDt|DateTime||XmlElement()||
|+|InstrDt|DateTime||XmlElement()||
|+|InstrQty|ISO20022.Seev042002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|PrtctInd|String||XmlElement()||
|+|InstrSeqNb|String||XmlElement()||
|+|InstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstrSts),validPattern("""InstrNrrtv""",InstrNrrtv,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validPattern("""CstmrRef""",CstmrRef,"""([^/]+/)+([^/]+)\|([^/]*)"""),validElement(CondlQty),validElement(BidPric),validElement(InstrQty),validPattern("""InstrSeqNb""",InstrSeqNb,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Seev042002.OriginalAndCurrentQuantities7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev042002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Seev042002.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Seev042002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev042002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Seev042002.PendingBalance8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgTxs|global::System.Collections.Generic.List<ISO20022.Seev042002.SettlementTypeAndIdentification26>||XmlElement()||
|+|Bal|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PdgTxs""",PdgTxs),validElement(PdgTxs),validElement(Bal))|

---

## Enum ISO20022.Seev042002.PendingCancellationReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DQCS|Int32||XmlEnum("""DQCS""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev042002.PendingCancellationReason6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.PendingCancellationStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042002.PendingCancellationStatusReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042002.PendingCancellationStatusReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042002.PendingCancellationReason6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev042002.PendingReason27Code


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

## Value ISO20022.Seev042002.PendingReason68Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.PendingStatus72Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042002.PendingStatusReason28>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042002.PendingStatusReason28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042002.PendingReason68Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Value ISO20022.Seev042002.PercentagePrice2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|Decimal||XmlElement()||
|+|PctgPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042002.PriceFormat82Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev042002.AmountPrice5||XmlElement()||
|+|PctgPric|ISO20022.Seev042002.PercentagePrice2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPric),validElement(PctgPric),validChoice(NotSpcfdPric,AmtPric,PctgPric))|

---

## Enum ISO20022.Seev042002.PriceRateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YIEL|Int32||XmlEnum("""YIEL""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Seev042002.PriceValueType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev042002.ProprietaryQuantity10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev042002.ProprietaryQuantity9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Enum ISO20022.Seev042002.ProtectTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COVR|Int32||XmlEnum("""COVR""")||
||COVP|Int32||XmlEnum("""COVP""")||
||PROT|Int32||XmlEnum("""PROT""")||

---

## Value ISO20022.Seev042002.Quantity53Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev042002.ProprietaryQuantity9||XmlElement()||
|+|Qty|ISO20022.Seev042002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev042002.Quantity57Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgndQty|ISO20022.Seev042002.SignedQuantityFormat13||XmlElement()||
|+|OrgnlAndCurFaceAmt|ISO20022.Seev042002.OriginalAndCurrentQuantities7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgndQty),validElement(OrgnlAndCurFaceAmt),validChoice(SgndQty,OrgnlAndCurFaceAmt))|

---

## Value ISO20022.Seev042002.Quantity80Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev042002.ProprietaryQuantity10||XmlElement()||
|+|QtyChc|ISO20022.Seev042002.Quantity57Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(QtyChc),validChoice(PrtryQty,QtyChc))|

---

## Value ISO20022.Seev042002.RejectedReason61Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.RejectedStatus59Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042002.RejectedStatusReason58>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev042002.RejectedStatusReason58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042002.RejectedReason61Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev042002.RejectionReason86Code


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

## Value ISO20022.Seev042002.RestrictedFINActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Seev042002.ReturnedReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev042002.ReturnedStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev042002.ReturnedStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Seev042002.ReturnedStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROR|Int32||XmlEnum("""PROR""")||
||NARR|Int32||XmlEnum("""NARR""")||

---

## Value ISO20022.Seev042002.ReturnedStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev042002.ReturnedReason1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev042002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev042002.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev042002.SafekeepingPlaceFormat46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Seev042002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev042002.SafekeepingPlaceTypeAndText9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev042002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev042002.SafekeepingPlaceTypeAndText9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev042002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev042002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev042002.SettlementTypeAndIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmDt|ISO20022.Seev042002.DateAndDateTime2Choice||XmlElement()||
|+|TxId|String||XmlElement()||
|+|Pmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmDt),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Seev042002.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev042002.SignedQuantityFormat12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev042002.Quantity53Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev042002.SignedQuantityFormat13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|ISO20022.Seev042002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty))|

---

## Value ISO20022.Seev042002.SignedQuantityFormat16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|ISO20022.Seev042002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty))|

---

## Value ISO20022.Seev042002.Statement75


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtfctnDdlnPrd|ISO20022.Seev042002.DateOrDateTimePeriod1Choice||XmlElement()||
|+|ActvtyInd|String||XmlElement()||
|+|UpdTp|ISO20022.Seev042002.UpdateType16Choice||XmlElement()||
|+|Frqcy|ISO20022.Seev042002.Frequency26Choice||XmlElement()||
|+|StmtDtTm|ISO20022.Seev042002.DateAndDateTime2Choice||XmlElement()||
|+|RptNb|String||XmlElement()||
|+|InstrAggtnPrd|ISO20022.Seev042002.DatePeriod2||XmlElement()||
|+|StmtId|String||XmlElement()||
|+|RptgTp|String||XmlElement()||
|+|StmtTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtfctnDdlnPrd),validElement(UpdTp),validElement(Frqcy),validElement(StmtDtTm),validPattern("""RptNb""",RptNb,"""[0-9]{1,5)"""),validElement(InstrAggtnPrd),validPattern("""StmtId""",StmtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Seev042002.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Seev042002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev042002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev042002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev042002.UpdateType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev042002.GenericIdentification47||XmlElement()||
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

