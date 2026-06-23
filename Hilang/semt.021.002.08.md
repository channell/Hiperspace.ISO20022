# semt.021.002.08
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt021002.AcknowledgementReason16Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.AcknowledgementReason16Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.AcknowledgementReason18Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.AcknowledgementReason18Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.AcknowledgementReason5Code {
        LATE = 
        RQWV = 
        NSTP = 
        CDRE = 
        CDRG = 
        CDCY = 
        OTHR = 
        SMPG = 
        ADEA = 
    }
    class ISO20022.Semt021002.AdditionalQueryParameters14 {
        + FinInstrmId  : global::System.Collections.Generic.List~ISO20022.Semt021002.SecurityIdentification20~
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt021002.Reason20Choice~
        + Sts  : ISO20022.Semt021002.Status22Choice
    }
    ISO20022.Semt021002.AdditionalQueryParameters14 *-- ISO20022.Semt021002.SecurityIdentification20
    ISO20022.Semt021002.AdditionalQueryParameters14 *-- ISO20022.Semt021002.Reason20Choice
    ISO20022.Semt021002.AdditionalQueryParameters14 *-- ISO20022.Semt021002.Status22Choice
    class ISO20022.Semt021002.AffirmationStatus1Code {
        NAFI = 
        AFFI = 
    }
    class ISO20022.Semt021002.AffirmationStatus9Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.AffirmationStatus9Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.AllocationSatus4Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.AllocationSatus4Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.AllocationStatus1Code {
        AOLP = 
        AOLF = 
    }
    class ISO20022.Semt021002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Semt021002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt021002.BlockChainAddressWallet7 *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.CancellationProcessingStatus1Code {
        REPR = 
        REJT = 
        PARF = 
        PACK = 
        INTE = 
        EXCH = 
        DEND = 
        CANP = 
        CAND = 
    }
    class ISO20022.Semt021002.CancellationProcessingStatus8Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.CancellationProcessingStatus8Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.CancellationReason30Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.CancellationReason30Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.CancelledStatusReason12Code {
        CREG = 
        CANO = 
        OTHR = 
        SCEX = 
        CORP = 
        CANZ = 
        CANT = 
        CXLR = 
        CSUB = 
        CANS = 
        CANI = 
    }
    class ISO20022.Semt021002.CorporateActionEventProcessingStatus1Code {
        RECD = 
        PEND = 
        COMP = 
    }
    class ISO20022.Semt021002.CorporateActionEventProcessingStatus4Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.CorporateActionEventProcessingStatus4Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.CorporateActionEventStage2Code {
        LAPS = 
        CLDE = 
        WHOU = 
        UNAC = 
        APPD = 
        SUAP = 
        PWAL = 
    }
    class ISO20022.Semt021002.CorporateActionEventStage4Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.CorporateActionEventStage4Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt021002.DateAndPeriod3Choice {
        + StmtPrd  : ISO20022.Semt021002.Period7Choice
        + StmtDt  : ISO20022.Semt021002.DateAndDateTime2Choice
    }
    ISO20022.Semt021002.DateAndPeriod3Choice *-- ISO20022.Semt021002.Period7Choice
    ISO20022.Semt021002.DateAndPeriod3Choice *-- ISO20022.Semt021002.DateAndDateTime2Choice
    class ISO20022.Semt021002.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Semt021002.DeniedReason23Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.DeniedReason23Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.DeniedReason7Code {
        OTHR = 
        LATE = 
        IPNC = 
        DSET = 
        DREP = 
        DFOR = 
        DPRG = 
        DCAN = 
        CDRG = 
        CDRE = 
        CDCY = 
        DCAL = 
        ADEA = 
    }
    class ISO20022.Semt021002.DocumentNumber14 {
        + Nb  : ISO20022.Semt021002.DocumentNumber6Choice
    }
    ISO20022.Semt021002.DocumentNumber14 *-- ISO20022.Semt021002.DocumentNumber6Choice
    class ISO20022.Semt021002.DocumentNumber6Choice {
        + PrtryNb  : ISO20022.Semt021002.GenericIdentification86
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Semt021002.DocumentNumber6Choice *-- ISO20022.Semt021002.GenericIdentification86
    class ISO20022.Semt021002.EventFrequency4Code {
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Semt021002.FailingReason15Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.FailingReason15Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.FailingReason1Code {
        PRSY = 
        CERT = 
        SETS = 
        REGT = 
        PRCY = 
        LIQU = 
        LATE = 
        LAAW = 
        FROZ = 
        DKNY = 
        DISA = 
        DENO = 
        CLHT = 
        BOTH = 
        BENO = 
        PHCK = 
        OTHR = 
        IAAD = 
        MINO = 
        CPEC = 
        SBLO = 
        CYCL = 
        BATC = 
        SDUT = 
        REFS = 
        NCON = 
        MONY = 
        LALO = 
        LACK = 
        LINK = 
        INCA = 
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NOFX = 
        PART = 
        PREA = 
        GLOB = 
        MUNO = 
        CLAC = 
        NEWI = 
        CHAS = 
        BLOC = 
        DOCC = 
        MLAT = 
        DOCY = 
        STCD = 
        PHSE = 
        AWSH = 
        OBJT = 
        CAIS = 
        CANR = 
        ADEA = 
        CLAT = 
        BYIY = 
        AWMO = 
    }
    class ISO20022.Semt021002.Frequency26Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.Frequency26Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.GeneratedReason3Code {
        TRAN = 
        THRD = 
        SPLI = 
        RODE = 
        OTHR = 
        CLAI = 
        COLL = 
    }
    class ISO20022.Semt021002.GeneratedReasons6Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.GeneratedReasons6Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt021002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt021002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt021002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt021002.InstructionProcessingStatus1Code {
        MPRC = 
        UNDE = 
        TREA = 
        SUSP = 
        STIN = 
        SESE = 
        REPR = 
        REJT = 
        PPRC = 
        PART = 
        PAFI = 
        PACK = 
        OVER = 
        OPOD = 
        NOTC = 
        INTE = 
        FUTU = 
        FORC = 
        EXSE = 
        EXCH = 
        DONF = 
        DONE = 
        DFLA = 
        CPRC = 
        COSE = 
        CGEN = 
        CANP = 
        CANO = 
        CAND = 
        CAN3 = 
        CAN2 = 
        CAN1 = 
    }
    class ISO20022.Semt021002.InstructionProcessingStatus26Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.InstructionProcessingStatus26Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.MatchingStatus1Code {
        NMAT = 
        MACH = 
    }
    class ISO20022.Semt021002.MatchingStatus28Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.MatchingStatus28Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.OtherIdentification2 {
        + Tp  : ISO20022.Semt021002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt021002.OtherIdentification2 *-- ISO20022.Semt021002.IdentificationSource4Choice
    class ISO20022.Semt021002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Semt021002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Semt021002.PartyIdentification136Choice *-- ISO20022.Semt021002.GenericIdentification84
    class ISO20022.Semt021002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Semt021002.PartyIdentification136Choice
    }
    ISO20022.Semt021002.PartyIdentification156 *-- ISO20022.Semt021002.PartyIdentification136Choice
    class ISO20022.Semt021002.PendingCancellationReasons5Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.PendingCancellationReasons5Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.PendingProcessingReason13Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.PendingProcessingReason13Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.PendingProcessingReason1Code {
        CERT = 
        LIQU = 
        DENO = 
        OTHR = 
        MINO = 
        MONY = 
        LALO = 
        LACK = 
        NEXT = 
        FLIM = 
        COLL = 
        YCOL = 
        GLOB = 
        MUNO = 
        BLOC = 
        NOFX = 
        DOCY = 
        CAIS = 
        ADEA = 
    }
    class ISO20022.Semt021002.PendingReason37Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.PendingReason37Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.PendingReason47Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.PendingReason47Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt021002.PendingReason7Code {
        DQUA = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt021002.PendingReason8Code {
        IPNC = 
        OTHR = 
        CDRE = 
        CONF = 
        CDRG = 
        CDCY = 
        PRSY = 
        VLDA = 
        SETS = 
        REGT = 
        PRCY = 
        PENR = 
        NSEC = 
        NPAY = 
        MCER = 
        LIQU = 
        LATE = 
        LAAW = 
        FROZ = 
        DQUA = 
        DKNY = 
        DISA = 
        DENO = 
        CLHT = 
        BOTH = 
        BENO = 
        PHCK = 
        IAAD = 
        MINO = 
        CPEC = 
        SBLO = 
        CYCL = 
        BATC = 
        SDUT = 
        REFS = 
        NCON = 
        MONY = 
        LALO = 
        LACK = 
        FUTU = 
        LINK = 
        INCA = 
        NOFX = 
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NMAS = 
        PART = 
        PREA = 
        GLOB = 
        MUNO = 
        CLAC = 
        NEWI = 
        CHAS = 
        BLOC = 
        DOCC = 
        DOCY = 
        TAMM = 
        PHSE = 
        AWSH = 
        REFU = 
        CAIS = 
        AUTH = 
        ADEA = 
        AWMO = 
    }
    class ISO20022.Semt021002.Period2 {
        + ToDt  : DateTime
        + FrDt  : DateTime
    }
    class ISO20022.Semt021002.Period7Choice {
        + FrDtToDt  : ISO20022.Semt021002.Period2
        + FrDtTmToDtTm  : ISO20022.Semt021002.DateTimePeriod1
    }
    ISO20022.Semt021002.Period7Choice *-- ISO20022.Semt021002.Period2
    ISO20022.Semt021002.Period7Choice *-- ISO20022.Semt021002.DateTimePeriod1
    class ISO20022.Semt021002.Reason20Choice {
        + UmtchdRsn  : ISO20022.Semt021002.UnmatchedReason29Choice
        + PdgModRsn  : ISO20022.Semt021002.PendingReason37Choice
        + RprRsn  : ISO20022.Semt021002.RepairReason18Choice
        + RjctnRsn  : ISO20022.Semt021002.RejectionReason51Choice
        + PdgPrcgRsn  : ISO20022.Semt021002.PendingProcessingReason13Choice
        + FlngRsn  : ISO20022.Semt021002.FailingReason15Choice
        + PdgRsn  : ISO20022.Semt021002.PendingReason47Choice
        + AckdAccptdRsn  : ISO20022.Semt021002.AcknowledgementReason16Choice
        + DndRsn  : ISO20022.Semt021002.DeniedReason23Choice
        + GnrtdRsn  : ISO20022.Semt021002.GeneratedReasons6Choice
        + PdgCxlRsn  : ISO20022.Semt021002.PendingCancellationReasons5Choice
        + CxlRsn  : ISO20022.Semt021002.CancellationReason30Choice
        + RepoCallAckRsn  : ISO20022.Semt021002.AcknowledgementReason18Choice
    }
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.UnmatchedReason29Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.PendingReason37Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.RepairReason18Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.RejectionReason51Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.PendingProcessingReason13Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.FailingReason15Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.PendingReason47Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.AcknowledgementReason16Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.DeniedReason23Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.GeneratedReasons6Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.PendingCancellationReasons5Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.CancellationReason30Choice
    ISO20022.Semt021002.Reason20Choice *-- ISO20022.Semt021002.AcknowledgementReason18Choice
    class ISO20022.Semt021002.RegistrationProcessingStatus1Code {
        REJT = 
        PACK = 
    }
    class ISO20022.Semt021002.RegistrationProcessingStatus4Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.RegistrationProcessingStatus4Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.RejectionReason51Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.RejectionReason51Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.RejectionReason76Code {
        PLIS = 
        INVE = 
        IEXE = 
        OTHR = 
        DEPT = 
        ICAG = 
        ICUS = 
        FORF = 
        SDUT = 
        INPS = 
        VASU = 
        TERM = 
        SETR = 
        FEEE = 
        DORD = 
        DISE = 
        DISC = 
        DDAT = 
        CPTY = 
        CONL = 
        COMC = 
        CASY = 
        CAEV = 
        BUSE = 
        BREF = 
        BPAR = 
        ICOL = 
        INNA = 
        PLCE = 
        IIND = 
        DTRD = 
        SETS = 
        RSPR = 
        RERT = 
        REQM = 
        RREA = 
        REPP = 
        REPO = 
        REPA = 
        TXST = 
        REQW = 
        MUNO = 
        NRGN = 
        OWNT = 
        DDEA = 
        CASH = 
        CADE = 
        BATC = 
        MLEG = 
        NRGM = 
        MINO = 
        SHAR = 
        SIGN = 
        STAM = 
        STAT = 
        EVNM = 
        DPRG = 
        DCAN = 
        OPTY = 
        DMON = 
        OPNM = 
        NMTY = 
        LATE = 
        LACK = 
        REFE = 
        PHYS = 
        REFT = 
        INVA = 
        INTV = 
        CANC = 
        INIR = 
        DADR = 
        DSEC = 
        NCRR = 
        RTGS = 
        ADEA = 
        DQUA = 
        SAFE = 
        ULNK = 
    }
    class ISO20022.Semt021002.RepairReason18Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.RepairReason18Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.RepairReason6Code {
        ULNK = 
        NRGN = 
        NRGM = 
        INNA = 
        FEEE = 
        COMC = 
        BUSE = 
        ADEA = 
        FORF = 
        TERM = 
        REPP = 
        REPO = 
        VASU = 
        RSPR = 
        RERT = 
        CADE = 
        REPA = 
        ICUS = 
        DEPT = 
        ICAG = 
        IEXE = 
        OTHR = 
        SDUT = 
        INPS = 
        TXST = 
        SETS = 
        SETR = 
        SAFE = 
        RTGS = 
        REFE = 
        PLCE = 
        PHYS = 
        NCRR = 
        MUNO = 
        MINO = 
        IIND = 
        DTRD = 
        DSEC = 
        DQUA = 
        DMON = 
        DDEA = 
        DDAT = 
        CASY = 
        CASH = 
        CAEV = 
        BATC = 
    }
    class ISO20022.Semt021002.ReplacementProcessingStatus1Code {
        REPR = 
        REPL = 
        REJT = 
        PEND = 
        PART = 
        PACK = 
        INTE = 
        EXCH = 
        DEND = 
    }
    class ISO20022.Semt021002.ReplacementProcessingStatus9Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.ReplacementProcessingStatus9Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.RepoCallAcknowledgementReason2Code {
        ADEA = 
        CALP = 
        CALD = 
    }
    class ISO20022.Semt021002.RepoCallRequestStatus10Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.RepoCallRequestStatus10Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.RepoCallRequestStatus1Code {
        DEND = 
        CACK = 
    }
    class ISO20022.Semt021002.ResponseStatus1Code {
        SUBR = 
        REJT = 
        ACCT = 
        ACCP = 
    }
    class ISO20022.Semt021002.ResponseStatus7Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.ResponseStatus7Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Semt021002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt021002.SecuritiesAccount30 *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.SecuritiesSettlementStatus2Code {
        PAIN = 
        SETT = 
        USET = 
        PENF = 
        PEND = 
    }
    class ISO20022.Semt021002.SecuritiesStatementQuery002V08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt021002.SupplementaryData1~
        # AddtlQryParams  : global::System.Collections.Generic.List~ISO20022.Semt021002.AdditionalQueryParameters14~
        # BlckChainAdrOrWllt  : ISO20022.Semt021002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt021002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt021002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Semt021002.Statement84
        # StmtReqd  : ISO20022.Semt021002.DocumentNumber14
    }
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.SupplementaryData1
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.AdditionalQueryParameters14
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.BlockChainAddressWallet7
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.SecuritiesAccount30
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.PartyIdentification156
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.Statement84
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.DocumentNumber14
    class ISO20022.Semt021002.SecuritiesStatementType1Code {
        ACCT = 
        CUST = 
    }
    class ISO20022.Semt021002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt021002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Semt021002.SecurityIdentification20 *-- ISO20022.Semt021002.OtherIdentification2
    class ISO20022.Semt021002.SettlementConditionModificationStatus1Code {
        MODC = 
        DEND = 
        MODP = 
        REJT = 
        PACK = 
    }
    class ISO20022.Semt021002.SettlementConditionModificationStatus4Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.SettlementConditionModificationStatus4Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.SettlementStatus25Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.SettlementStatus25Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.Statement84 {
        + StmtTp  : ISO20022.Semt021002.StatementType6Choice
        + StmtBsis  : ISO20022.Semt021002.StatementBasis9Choice
        + UpdTp  : ISO20022.Semt021002.UpdateType16Choice
        + Frqcy  : ISO20022.Semt021002.Frequency26Choice
        + StmtDtOrPrd  : ISO20022.Semt021002.DateAndPeriod3Choice
    }
    ISO20022.Semt021002.Statement84 *-- ISO20022.Semt021002.StatementType6Choice
    ISO20022.Semt021002.Statement84 *-- ISO20022.Semt021002.StatementBasis9Choice
    ISO20022.Semt021002.Statement84 *-- ISO20022.Semt021002.UpdateType16Choice
    ISO20022.Semt021002.Statement84 *-- ISO20022.Semt021002.Frequency26Choice
    ISO20022.Semt021002.Statement84 *-- ISO20022.Semt021002.DateAndPeriod3Choice
    class ISO20022.Semt021002.StatementBasis1Code {
        TRAD = 
        SETT = 
        CONT = 
    }
    class ISO20022.Semt021002.StatementBasis9Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.StatementBasis9Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.StatementType6Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.StatementType6Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Semt021002.Status22Choice {
        + SttlmCondModSts  : ISO20022.Semt021002.SettlementConditionModificationStatus4Choice
        + SttlmSts  : ISO20022.Semt021002.SettlementStatus25Choice
        + CxlPrcgSts  : ISO20022.Semt021002.CancellationProcessingStatus8Choice
        + RplcmntPrcgSts  : ISO20022.Semt021002.ReplacementProcessingStatus9Choice
        + RspnSts  : ISO20022.Semt021002.ResponseStatus7Choice
        + RegnPrcgSts  : ISO20022.Semt021002.RegistrationProcessingStatus4Choice
        + MtchgSts  : ISO20022.Semt021002.MatchingStatus28Choice
        + InstrPrcgSts  : ISO20022.Semt021002.InstructionProcessingStatus26Choice
        + IfrrdMtchgSts  : ISO20022.Semt021002.MatchingStatus28Choice
        + CorpActnEvtStag  : ISO20022.Semt021002.CorporateActionEventStage4Choice
        + CorpActnEvtPrcgSts  : ISO20022.Semt021002.CorporateActionEventProcessingStatus4Choice
        + RepoCallReqSts  : ISO20022.Semt021002.RepoCallRequestStatus10Choice
        + AllcnSts  : ISO20022.Semt021002.AllocationSatus4Choice
        + AffirmSts  : ISO20022.Semt021002.AffirmationStatus9Choice
    }
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.SettlementConditionModificationStatus4Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.SettlementStatus25Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.CancellationProcessingStatus8Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.ReplacementProcessingStatus9Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.ResponseStatus7Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.RegistrationProcessingStatus4Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.MatchingStatus28Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.InstructionProcessingStatus26Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.MatchingStatus28Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.CorporateActionEventStage4Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.CorporateActionEventProcessingStatus4Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.RepoCallRequestStatus10Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.AllocationSatus4Choice
    ISO20022.Semt021002.Status22Choice *-- ISO20022.Semt021002.AffirmationStatus9Choice
    class ISO20022.Semt021002.SupplementaryData1 {
        + Envlp  : ISO20022.Semt021002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt021002.SupplementaryData1 *-- ISO20022.Semt021002.SupplementaryDataEnvelope1
    class ISO20022.Semt021002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt021002.UnmatchedReason14Code {
        DMCT = 
        DCMX = 
        VASU = 
        UNBR = 
        DELN = 
        DEAL = 
        DTRD = 
        TXST = 
        SETR = 
        SETS = 
        DDAT = 
        DMON = 
        SAFE = 
        RTGS = 
        RSPR = 
        RERT = 
        REPO = 
        REPP = 
        CADE = 
        REPA = 
        REGD = 
        IEXE = 
        ICUS = 
        ICAG = 
        DEPT = 
        PODU = 
        PLCE = 
        INPS = 
        PLIS = 
        PHYS = 
        FRAP = 
        OTHR = 
        DTRA = 
        NMAS = 
        CMIS = 
        MIME = 
        MCAN = 
        LATE = 
        INVE = 
        LEOG = 
        FORF = 
        DQUA = 
        DSEC = 
        EXEC = 
        DDEA = 
        NCRR = 
        CLAT = 
        CPCA = 
        IIND = 
        TERM = 
        CHAR = 
        ACRU = 
        ADEA = 
    }
    class ISO20022.Semt021002.UnmatchedReason29Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.UnmatchedReason29Choice *-- ISO20022.Semt021002.GenericIdentification47
    class ISO20022.Semt021002.UpdateType16Choice {
        + Prtry  : ISO20022.Semt021002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt021002.UpdateType16Choice *-- ISO20022.Semt021002.GenericIdentification47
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

## Value ISO20022.Semt021002.AcknowledgementReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.AcknowledgementReason18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.AcknowledgementReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LATE|Int32||XmlEnum("""LATE""")||
||RQWV|Int32||XmlEnum("""RQWV""")||
||NSTP|Int32||XmlEnum("""NSTP""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMPG|Int32||XmlEnum("""SMPG""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt021002.AdditionalQueryParameters14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmId|global::System.Collections.Generic.List<ISO20022.Semt021002.SecurityIdentification20>||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt021002.Reason20Choice>||XmlElement()||
|+|Sts|ISO20022.Semt021002.Status22Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FinInstrmId""",FinInstrmId),validElement(FinInstrmId),validList("""Rsn""",Rsn),validElement(Rsn),validElement(Sts))|

---

## Enum ISO20022.Semt021002.AffirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NAFI|Int32||XmlEnum("""NAFI""")||
||AFFI|Int32||XmlEnum("""AFFI""")||

---

## Value ISO20022.Semt021002.AffirmationStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.AllocationSatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.AllocationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AOLP|Int32||XmlEnum("""AOLP""")||
||AOLF|Int32||XmlEnum("""AOLF""")||

---

## Value ISO20022.Semt021002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Enum ISO20022.Semt021002.CancellationProcessingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REPR|Int32||XmlEnum("""REPR""")||
||REJT|Int32||XmlEnum("""REJT""")||
||PARF|Int32||XmlEnum("""PARF""")||
||PACK|Int32||XmlEnum("""PACK""")||
||INTE|Int32||XmlEnum("""INTE""")||
||EXCH|Int32||XmlEnum("""EXCH""")||
||DEND|Int32||XmlEnum("""DEND""")||
||CANP|Int32||XmlEnum("""CANP""")||
||CAND|Int32||XmlEnum("""CAND""")||

---

## Value ISO20022.Semt021002.CancellationProcessingStatus8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.CancellationReason30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.CancelledStatusReason12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CREG|Int32||XmlEnum("""CREG""")||
||CANO|Int32||XmlEnum("""CANO""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SCEX|Int32||XmlEnum("""SCEX""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CANZ|Int32||XmlEnum("""CANZ""")||
||CANT|Int32||XmlEnum("""CANT""")||
||CXLR|Int32||XmlEnum("""CXLR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Enum ISO20022.Semt021002.CorporateActionEventProcessingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECD|Int32||XmlEnum("""RECD""")||
||PEND|Int32||XmlEnum("""PEND""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt021002.CorporateActionEventProcessingStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.CorporateActionEventStage2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LAPS|Int32||XmlEnum("""LAPS""")||
||CLDE|Int32||XmlEnum("""CLDE""")||
||WHOU|Int32||XmlEnum("""WHOU""")||
||UNAC|Int32||XmlEnum("""UNAC""")||
||APPD|Int32||XmlEnum("""APPD""")||
||SUAP|Int32||XmlEnum("""SUAP""")||
||PWAL|Int32||XmlEnum("""PWAL""")||

---

## Value ISO20022.Semt021002.CorporateActionEventStage4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Semt021002.DateAndPeriod3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StmtPrd|ISO20022.Semt021002.Period7Choice||XmlElement()||
|+|StmtDt|ISO20022.Semt021002.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmtPrd),validElement(StmtDt),validChoice(StmtPrd,StmtDt))|

---

## Value ISO20022.Semt021002.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt021002.DeniedReason23Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.DeniedReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||IPNC|Int32||XmlEnum("""IPNC""")||
||DSET|Int32||XmlEnum("""DSET""")||
||DREP|Int32||XmlEnum("""DREP""")||
||DFOR|Int32||XmlEnum("""DFOR""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||DCAL|Int32||XmlEnum("""DCAL""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Type ISO20022.Semt021002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesStmtQry|ISO20022.Semt021002.SecuritiesStatementQuery002V08||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesStmtQry))|

---

## Value ISO20022.Semt021002.DocumentNumber14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|ISO20022.Semt021002.DocumentNumber6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Nb))|

---

## Value ISO20022.Semt021002.DocumentNumber6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Semt021002.GenericIdentification86||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Enum ISO20022.Semt021002.EventFrequency4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Semt021002.FailingReason15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.FailingReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRSY|Int32||XmlEnum("""PRSY""")||
||CERT|Int32||XmlEnum("""CERT""")||
||SETS|Int32||XmlEnum("""SETS""")||
||REGT|Int32||XmlEnum("""REGT""")||
||PRCY|Int32||XmlEnum("""PRCY""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LAAW|Int32||XmlEnum("""LAAW""")||
||FROZ|Int32||XmlEnum("""FROZ""")||
||DKNY|Int32||XmlEnum("""DKNY""")||
||DISA|Int32||XmlEnum("""DISA""")||
||DENO|Int32||XmlEnum("""DENO""")||
||CLHT|Int32||XmlEnum("""CLHT""")||
||BOTH|Int32||XmlEnum("""BOTH""")||
||BENO|Int32||XmlEnum("""BENO""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||MINO|Int32||XmlEnum("""MINO""")||
||CPEC|Int32||XmlEnum("""CPEC""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||BATC|Int32||XmlEnum("""BATC""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||REFS|Int32||XmlEnum("""REFS""")||
||NCON|Int32||XmlEnum("""NCON""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||LINK|Int32||XmlEnum("""LINK""")||
||INCA|Int32||XmlEnum("""INCA""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||PART|Int32||XmlEnum("""PART""")||
||PREA|Int32||XmlEnum("""PREA""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||NEWI|Int32||XmlEnum("""NEWI""")||
||CHAS|Int32||XmlEnum("""CHAS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||MLAT|Int32||XmlEnum("""MLAT""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||STCD|Int32||XmlEnum("""STCD""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||AWSH|Int32||XmlEnum("""AWSH""")||
||OBJT|Int32||XmlEnum("""OBJT""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||CANR|Int32||XmlEnum("""CANR""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Semt021002.Frequency26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.GeneratedReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAN|Int32||XmlEnum("""TRAN""")||
||THRD|Int32||XmlEnum("""THRD""")||
||SPLI|Int32||XmlEnum("""SPLI""")||
||RODE|Int32||XmlEnum("""RODE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CLAI|Int32||XmlEnum("""CLAI""")||
||COLL|Int32||XmlEnum("""COLL""")||

---

## Value ISO20022.Semt021002.GeneratedReasons6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt021002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt021002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt021002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.InstructionProcessingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MPRC|Int32||XmlEnum("""MPRC""")||
||UNDE|Int32||XmlEnum("""UNDE""")||
||TREA|Int32||XmlEnum("""TREA""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||STIN|Int32||XmlEnum("""STIN""")||
||SESE|Int32||XmlEnum("""SESE""")||
||REPR|Int32||XmlEnum("""REPR""")||
||REJT|Int32||XmlEnum("""REJT""")||
||PPRC|Int32||XmlEnum("""PPRC""")||
||PART|Int32||XmlEnum("""PART""")||
||PAFI|Int32||XmlEnum("""PAFI""")||
||PACK|Int32||XmlEnum("""PACK""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OPOD|Int32||XmlEnum("""OPOD""")||
||NOTC|Int32||XmlEnum("""NOTC""")||
||INTE|Int32||XmlEnum("""INTE""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||FORC|Int32||XmlEnum("""FORC""")||
||EXSE|Int32||XmlEnum("""EXSE""")||
||EXCH|Int32||XmlEnum("""EXCH""")||
||DONF|Int32||XmlEnum("""DONF""")||
||DONE|Int32||XmlEnum("""DONE""")||
||DFLA|Int32||XmlEnum("""DFLA""")||
||CPRC|Int32||XmlEnum("""CPRC""")||
||COSE|Int32||XmlEnum("""COSE""")||
||CGEN|Int32||XmlEnum("""CGEN""")||
||CANP|Int32||XmlEnum("""CANP""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CAND|Int32||XmlEnum("""CAND""")||
||CAN3|Int32||XmlEnum("""CAN3""")||
||CAN2|Int32||XmlEnum("""CAN2""")||
||CAN1|Int32||XmlEnum("""CAN1""")||

---

## Value ISO20022.Semt021002.InstructionProcessingStatus26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.MatchingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NMAT|Int32||XmlEnum("""NMAT""")||
||MACH|Int32||XmlEnum("""MACH""")||

---

## Value ISO20022.Semt021002.MatchingStatus28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt021002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31}"""))|

---

## Value ISO20022.Semt021002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt021002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Semt021002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt021002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt021002.PendingCancellationReasons5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.PendingProcessingReason13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.PendingProcessingReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CERT|Int32||XmlEnum("""CERT""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||DENO|Int32||XmlEnum("""DENO""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MINO|Int32||XmlEnum("""MINO""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||NEXT|Int32||XmlEnum("""NEXT""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt021002.PendingReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.PendingReason47Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt021002.PendingReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DQUA|Int32||XmlEnum("""DQUA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Semt021002.PendingReason8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IPNC|Int32||XmlEnum("""IPNC""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CONF|Int32||XmlEnum("""CONF""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||PRSY|Int32||XmlEnum("""PRSY""")||
||VLDA|Int32||XmlEnum("""VLDA""")||
||SETS|Int32||XmlEnum("""SETS""")||
||REGT|Int32||XmlEnum("""REGT""")||
||PRCY|Int32||XmlEnum("""PRCY""")||
||PENR|Int32||XmlEnum("""PENR""")||
||NSEC|Int32||XmlEnum("""NSEC""")||
||NPAY|Int32||XmlEnum("""NPAY""")||
||MCER|Int32||XmlEnum("""MCER""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LAAW|Int32||XmlEnum("""LAAW""")||
||FROZ|Int32||XmlEnum("""FROZ""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DKNY|Int32||XmlEnum("""DKNY""")||
||DISA|Int32||XmlEnum("""DISA""")||
||DENO|Int32||XmlEnum("""DENO""")||
||CLHT|Int32||XmlEnum("""CLHT""")||
||BOTH|Int32||XmlEnum("""BOTH""")||
||BENO|Int32||XmlEnum("""BENO""")||
||PHCK|Int32||XmlEnum("""PHCK""")||
||IAAD|Int32||XmlEnum("""IAAD""")||
||MINO|Int32||XmlEnum("""MINO""")||
||CPEC|Int32||XmlEnum("""CPEC""")||
||SBLO|Int32||XmlEnum("""SBLO""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||BATC|Int32||XmlEnum("""BATC""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||REFS|Int32||XmlEnum("""REFS""")||
||NCON|Int32||XmlEnum("""NCON""")||
||MONY|Int32||XmlEnum("""MONY""")||
||LALO|Int32||XmlEnum("""LALO""")||
||LACK|Int32||XmlEnum("""LACK""")||
||FUTU|Int32||XmlEnum("""FUTU""")||
||LINK|Int32||XmlEnum("""LINK""")||
||INCA|Int32||XmlEnum("""INCA""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NMAS|Int32||XmlEnum("""NMAS""")||
||PART|Int32||XmlEnum("""PART""")||
||PREA|Int32||XmlEnum("""PREA""")||
||GLOB|Int32||XmlEnum("""GLOB""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||CLAC|Int32||XmlEnum("""CLAC""")||
||NEWI|Int32||XmlEnum("""NEWI""")||
||CHAS|Int32||XmlEnum("""CHAS""")||
||BLOC|Int32||XmlEnum("""BLOC""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||DOCY|Int32||XmlEnum("""DOCY""")||
||TAMM|Int32||XmlEnum("""TAMM""")||
||PHSE|Int32||XmlEnum("""PHSE""")||
||AWSH|Int32||XmlEnum("""AWSH""")||
||REFU|Int32||XmlEnum("""REFU""")||
||CAIS|Int32||XmlEnum("""CAIS""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Semt021002.Period2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDt|DateTime||XmlElement()||
|+|FrDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt021002.Period7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrDtToDt|ISO20022.Semt021002.Period2||XmlElement()||
|+|FrDtTmToDtTm|ISO20022.Semt021002.DateTimePeriod1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrDtToDt),validElement(FrDtTmToDtTm),validChoice(FrDtToDt,FrDtTmToDtTm))|

---

## Value ISO20022.Semt021002.Reason20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UmtchdRsn|ISO20022.Semt021002.UnmatchedReason29Choice||XmlElement()||
|+|PdgModRsn|ISO20022.Semt021002.PendingReason37Choice||XmlElement()||
|+|RprRsn|ISO20022.Semt021002.RepairReason18Choice||XmlElement()||
|+|RjctnRsn|ISO20022.Semt021002.RejectionReason51Choice||XmlElement()||
|+|PdgPrcgRsn|ISO20022.Semt021002.PendingProcessingReason13Choice||XmlElement()||
|+|FlngRsn|ISO20022.Semt021002.FailingReason15Choice||XmlElement()||
|+|PdgRsn|ISO20022.Semt021002.PendingReason47Choice||XmlElement()||
|+|AckdAccptdRsn|ISO20022.Semt021002.AcknowledgementReason16Choice||XmlElement()||
|+|DndRsn|ISO20022.Semt021002.DeniedReason23Choice||XmlElement()||
|+|GnrtdRsn|ISO20022.Semt021002.GeneratedReasons6Choice||XmlElement()||
|+|PdgCxlRsn|ISO20022.Semt021002.PendingCancellationReasons5Choice||XmlElement()||
|+|CxlRsn|ISO20022.Semt021002.CancellationReason30Choice||XmlElement()||
|+|RepoCallAckRsn|ISO20022.Semt021002.AcknowledgementReason18Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UmtchdRsn),validElement(PdgModRsn),validElement(RprRsn),validElement(RjctnRsn),validElement(PdgPrcgRsn),validElement(FlngRsn),validElement(PdgRsn),validElement(AckdAccptdRsn),validElement(DndRsn),validElement(GnrtdRsn),validElement(PdgCxlRsn),validElement(CxlRsn),validElement(RepoCallAckRsn),validChoice(UmtchdRsn,PdgModRsn,RprRsn,RjctnRsn,PdgPrcgRsn,FlngRsn,PdgRsn,AckdAccptdRsn,DndRsn,GnrtdRsn,PdgCxlRsn,CxlRsn,RepoCallAckRsn))|

---

## Enum ISO20022.Semt021002.RegistrationProcessingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REJT|Int32||XmlEnum("""REJT""")||
||PACK|Int32||XmlEnum("""PACK""")||

---

## Value ISO20022.Semt021002.RegistrationProcessingStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.RejectionReason51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.RejectionReason76Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PLIS|Int32||XmlEnum("""PLIS""")||
||INVE|Int32||XmlEnum("""INVE""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||FORF|Int32||XmlEnum("""FORF""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||INPS|Int32||XmlEnum("""INPS""")||
||VASU|Int32||XmlEnum("""VASU""")||
||TERM|Int32||XmlEnum("""TERM""")||
||SETR|Int32||XmlEnum("""SETR""")||
||FEEE|Int32||XmlEnum("""FEEE""")||
||DORD|Int32||XmlEnum("""DORD""")||
||DISE|Int32||XmlEnum("""DISE""")||
||DISC|Int32||XmlEnum("""DISC""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CPTY|Int32||XmlEnum("""CPTY""")||
||CONL|Int32||XmlEnum("""CONL""")||
||COMC|Int32||XmlEnum("""COMC""")||
||CASY|Int32||XmlEnum("""CASY""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||BUSE|Int32||XmlEnum("""BUSE""")||
||BREF|Int32||XmlEnum("""BREF""")||
||BPAR|Int32||XmlEnum("""BPAR""")||
||ICOL|Int32||XmlEnum("""ICOL""")||
||INNA|Int32||XmlEnum("""INNA""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||IIND|Int32||XmlEnum("""IIND""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||SETS|Int32||XmlEnum("""SETS""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REQM|Int32||XmlEnum("""REQM""")||
||RREA|Int32||XmlEnum("""RREA""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||REPA|Int32||XmlEnum("""REPA""")||
||TXST|Int32||XmlEnum("""TXST""")||
||REQW|Int32||XmlEnum("""REQW""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||OWNT|Int32||XmlEnum("""OWNT""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CADE|Int32||XmlEnum("""CADE""")||
||BATC|Int32||XmlEnum("""BATC""")||
||MLEG|Int32||XmlEnum("""MLEG""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||MINO|Int32||XmlEnum("""MINO""")||
||SHAR|Int32||XmlEnum("""SHAR""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||STAM|Int32||XmlEnum("""STAM""")||
||STAT|Int32||XmlEnum("""STAT""")||
||EVNM|Int32||XmlEnum("""EVNM""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||OPTY|Int32||XmlEnum("""OPTY""")||
||DMON|Int32||XmlEnum("""DMON""")||
||OPNM|Int32||XmlEnum("""OPNM""")||
||NMTY|Int32||XmlEnum("""NMTY""")||
||LATE|Int32||XmlEnum("""LATE""")||
||LACK|Int32||XmlEnum("""LACK""")||
||REFE|Int32||XmlEnum("""REFE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||REFT|Int32||XmlEnum("""REFT""")||
||INVA|Int32||XmlEnum("""INVA""")||
||INTV|Int32||XmlEnum("""INTV""")||
||CANC|Int32||XmlEnum("""CANC""")||
||INIR|Int32||XmlEnum("""INIR""")||
||DADR|Int32||XmlEnum("""DADR""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||ULNK|Int32||XmlEnum("""ULNK""")||

---

## Value ISO20022.Semt021002.RepairReason18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.RepairReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ULNK|Int32||XmlEnum("""ULNK""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||INNA|Int32||XmlEnum("""INNA""")||
||FEEE|Int32||XmlEnum("""FEEE""")||
||COMC|Int32||XmlEnum("""COMC""")||
||BUSE|Int32||XmlEnum("""BUSE""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||FORF|Int32||XmlEnum("""FORF""")||
||TERM|Int32||XmlEnum("""TERM""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||VASU|Int32||XmlEnum("""VASU""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||CADE|Int32||XmlEnum("""CADE""")||
||REPA|Int32||XmlEnum("""REPA""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SDUT|Int32||XmlEnum("""SDUT""")||
||INPS|Int32||XmlEnum("""INPS""")||
||TXST|Int32||XmlEnum("""TXST""")||
||SETS|Int32||XmlEnum("""SETS""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||REFE|Int32||XmlEnum("""REFE""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||MINO|Int32||XmlEnum("""MINO""")||
||IIND|Int32||XmlEnum("""IIND""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DMON|Int32||XmlEnum("""DMON""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CASY|Int32||XmlEnum("""CASY""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||BATC|Int32||XmlEnum("""BATC""")||

---

## Enum ISO20022.Semt021002.ReplacementProcessingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REPR|Int32||XmlEnum("""REPR""")||
||REPL|Int32||XmlEnum("""REPL""")||
||REJT|Int32||XmlEnum("""REJT""")||
||PEND|Int32||XmlEnum("""PEND""")||
||PART|Int32||XmlEnum("""PART""")||
||PACK|Int32||XmlEnum("""PACK""")||
||INTE|Int32||XmlEnum("""INTE""")||
||EXCH|Int32||XmlEnum("""EXCH""")||
||DEND|Int32||XmlEnum("""DEND""")||

---

## Value ISO20022.Semt021002.ReplacementProcessingStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.RepoCallAcknowledgementReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ADEA|Int32||XmlEnum("""ADEA""")||
||CALP|Int32||XmlEnum("""CALP""")||
||CALD|Int32||XmlEnum("""CALD""")||

---

## Value ISO20022.Semt021002.RepoCallRequestStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.RepoCallRequestStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DEND|Int32||XmlEnum("""DEND""")||
||CACK|Int32||XmlEnum("""CACK""")||

---

## Enum ISO20022.Semt021002.ResponseStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUBR|Int32||XmlEnum("""SUBR""")||
||REJT|Int32||XmlEnum("""REJT""")||
||ACCT|Int32||XmlEnum("""ACCT""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Value ISO20022.Semt021002.ResponseStatus7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Enum ISO20022.Semt021002.SecuritiesSettlementStatus2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PAIN|Int32||XmlEnum("""PAIN""")||
||SETT|Int32||XmlEnum("""SETT""")||
||USET|Int32||XmlEnum("""USET""")||
||PENF|Int32||XmlEnum("""PENF""")||
||PEND|Int32||XmlEnum("""PEND""")||

---

## Entity ISO20022.Semt021002.SecuritiesStatementQuery002V08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt021002.SupplementaryData1>||XmlElement()||
|#|AddtlQryParams|global::System.Collections.Generic.List<ISO20022.Semt021002.AdditionalQueryParameters14>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt021002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt021002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt021002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt021002.Statement84||XmlElement()||
|#|StmtReqd|ISO20022.Semt021002.DocumentNumber14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""AddtlQryParams""",AddtlQryParams),validElement(AddtlQryParams),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(StmtReqd))|

---

## Enum ISO20022.Semt021002.SecuritiesStatementType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACCT|Int32||XmlEnum("""ACCT""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Value ISO20022.Semt021002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt021002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Semt021002.SettlementConditionModificationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MODC|Int32||XmlEnum("""MODC""")||
||DEND|Int32||XmlEnum("""DEND""")||
||MODP|Int32||XmlEnum("""MODP""")||
||REJT|Int32||XmlEnum("""REJT""")||
||PACK|Int32||XmlEnum("""PACK""")||

---

## Value ISO20022.Semt021002.SettlementConditionModificationStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.SettlementStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.Statement84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StmtTp|ISO20022.Semt021002.StatementType6Choice||XmlElement()||
|+|StmtBsis|ISO20022.Semt021002.StatementBasis9Choice||XmlElement()||
|+|UpdTp|ISO20022.Semt021002.UpdateType16Choice||XmlElement()||
|+|Frqcy|ISO20022.Semt021002.Frequency26Choice||XmlElement()||
|+|StmtDtOrPrd|ISO20022.Semt021002.DateAndPeriod3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmtTp),validElement(StmtBsis),validElement(UpdTp),validElement(Frqcy),validElement(StmtDtOrPrd))|

---

## Enum ISO20022.Semt021002.StatementBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAD|Int32||XmlEnum("""TRAD""")||
||SETT|Int32||XmlEnum("""SETT""")||
||CONT|Int32||XmlEnum("""CONT""")||

---

## Value ISO20022.Semt021002.StatementBasis9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.StatementType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt021002.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt021002.Status22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmCondModSts|ISO20022.Semt021002.SettlementConditionModificationStatus4Choice||XmlElement()||
|+|SttlmSts|ISO20022.Semt021002.SettlementStatus25Choice||XmlElement()||
|+|CxlPrcgSts|ISO20022.Semt021002.CancellationProcessingStatus8Choice||XmlElement()||
|+|RplcmntPrcgSts|ISO20022.Semt021002.ReplacementProcessingStatus9Choice||XmlElement()||
|+|RspnSts|ISO20022.Semt021002.ResponseStatus7Choice||XmlElement()||
|+|RegnPrcgSts|ISO20022.Semt021002.RegistrationProcessingStatus4Choice||XmlElement()||
|+|MtchgSts|ISO20022.Semt021002.MatchingStatus28Choice||XmlElement()||
|+|InstrPrcgSts|ISO20022.Semt021002.InstructionProcessingStatus26Choice||XmlElement()||
|+|IfrrdMtchgSts|ISO20022.Semt021002.MatchingStatus28Choice||XmlElement()||
|+|CorpActnEvtStag|ISO20022.Semt021002.CorporateActionEventStage4Choice||XmlElement()||
|+|CorpActnEvtPrcgSts|ISO20022.Semt021002.CorporateActionEventProcessingStatus4Choice||XmlElement()||
|+|RepoCallReqSts|ISO20022.Semt021002.RepoCallRequestStatus10Choice||XmlElement()||
|+|AllcnSts|ISO20022.Semt021002.AllocationSatus4Choice||XmlElement()||
|+|AffirmSts|ISO20022.Semt021002.AffirmationStatus9Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmCondModSts),validElement(SttlmSts),validElement(CxlPrcgSts),validElement(RplcmntPrcgSts),validElement(RspnSts),validElement(RegnPrcgSts),validElement(MtchgSts),validElement(InstrPrcgSts),validElement(IfrrdMtchgSts),validElement(CorpActnEvtStag),validElement(CorpActnEvtPrcgSts),validElement(RepoCallReqSts),validElement(AllcnSts),validElement(AffirmSts),validChoice(SttlmCondModSts,SttlmSts,CxlPrcgSts,RplcmntPrcgSts,RspnSts,RegnPrcgSts,MtchgSts,InstrPrcgSts,IfrrdMtchgSts,CorpActnEvtStag,CorpActnEvtPrcgSts,RepoCallReqSts,AllcnSts,AffirmSts))|

---

## Value ISO20022.Semt021002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt021002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt021002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Semt021002.UnmatchedReason14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DMCT|Int32||XmlEnum("""DMCT""")||
||DCMX|Int32||XmlEnum("""DCMX""")||
||VASU|Int32||XmlEnum("""VASU""")||
||UNBR|Int32||XmlEnum("""UNBR""")||
||DELN|Int32||XmlEnum("""DELN""")||
||DEAL|Int32||XmlEnum("""DEAL""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||TXST|Int32||XmlEnum("""TXST""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SETS|Int32||XmlEnum("""SETS""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DMON|Int32||XmlEnum("""DMON""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REPO|Int32||XmlEnum("""REPO""")||
||REPP|Int32||XmlEnum("""REPP""")||
||CADE|Int32||XmlEnum("""CADE""")||
||REPA|Int32||XmlEnum("""REPA""")||
||REGD|Int32||XmlEnum("""REGD""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||PODU|Int32||XmlEnum("""PODU""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||INPS|Int32||XmlEnum("""INPS""")||
||PLIS|Int32||XmlEnum("""PLIS""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||FRAP|Int32||XmlEnum("""FRAP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||DTRA|Int32||XmlEnum("""DTRA""")||
||NMAS|Int32||XmlEnum("""NMAS""")||
||CMIS|Int32||XmlEnum("""CMIS""")||
||MIME|Int32||XmlEnum("""MIME""")||
||MCAN|Int32||XmlEnum("""MCAN""")||
||LATE|Int32||XmlEnum("""LATE""")||
||INVE|Int32||XmlEnum("""INVE""")||
||LEOG|Int32||XmlEnum("""LEOG""")||
||FORF|Int32||XmlEnum("""FORF""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||EXEC|Int32||XmlEnum("""EXEC""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||CPCA|Int32||XmlEnum("""CPCA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||TERM|Int32||XmlEnum("""TERM""")||
||CHAR|Int32||XmlEnum("""CHAR""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt021002.UnmatchedReason29Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt021002.UpdateType16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt021002.GenericIdentification47||XmlElement()||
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

