# semt.018.001.14
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt018001.AcknowledgedAcceptedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.AcknowledgementReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.AcknowledgedAcceptedStatus21Choice *-- ISO20022.Semt018001.AcknowledgementReason9
    class ISO20022.Semt018001.AcknowledgementReason12Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.AcknowledgementReason12Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.AcknowledgementReason5Code {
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
    class ISO20022.Semt018001.AcknowledgementReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.AcknowledgementReason12Choice
    }
    ISO20022.Semt018001.AcknowledgementReason9 *-- ISO20022.Semt018001.AcknowledgementReason12Choice
    class ISO20022.Semt018001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt018001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Semt018001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Semt018001.AmountAndDirection51 {
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Semt018001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Semt018001.ActiveCurrencyAndAmount
    }
    ISO20022.Semt018001.AmountAndDirection51 *-- ISO20022.Semt018001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Semt018001.AmountAndDirection51 *-- ISO20022.Semt018001.ActiveCurrencyAndAmount
    class ISO20022.Semt018001.BeneficialOwnership4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Semt018001.BeneficialOwnership4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Semt018001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt018001.BlockChainAddressWallet3 *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.BlockTrade1Code {
        BLCH = 
        BLPA = 
    }
    class ISO20022.Semt018001.BlockTrade4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.BlockTrade4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.CancellationReason22 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.CancellationReason36Choice
    }
    ISO20022.Semt018001.CancellationReason22 *-- ISO20022.Semt018001.CancellationReason36Choice
    class ISO20022.Semt018001.CancellationReason36Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.CancellationReason36Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.CancellationStatus24Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.CancellationReason22~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.CancellationStatus24Choice *-- ISO20022.Semt018001.CancellationReason22
    class ISO20022.Semt018001.CancelledStatusReason16Code {
        CORP = 
        CANI = 
        CANS = 
        CSUB = 
        CANT = 
        CANZ = 
        CTHP = 
        BYIY = 
        CXLR = 
        OTHR = 
        SCEX = 
    }
    class ISO20022.Semt018001.CashSettlementSystem2Code {
        NETS = 
        GROS = 
    }
    class ISO20022.Semt018001.CashSettlementSystem4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.CashSettlementSystem4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.CentralCounterPartyEligibility4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Semt018001.CentralCounterPartyEligibility4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.CorporateActionEventType110Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.CorporateActionEventType110Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.CorporateActionEventType38Code {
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
    class ISO20022.Semt018001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Semt018001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt018001.DateType3Code {
        VARI = 
    }
    class ISO20022.Semt018001.DateType4Code {
        UKWN = 
        OPEN = 
    }
    class ISO20022.Semt018001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Semt018001.EventFrequency4Code {
        WEEK = 
        INDA = 
        DAIL = 
        MNTH = 
        ADHO = 
        YEAR = 
    }
    class ISO20022.Semt018001.FailingReason11 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.FailingReason16Choice
    }
    ISO20022.Semt018001.FailingReason11 *-- ISO20022.Semt018001.FailingReason16Choice
    class ISO20022.Semt018001.FailingReason16Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.FailingReason16Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.FailingReason4Code {
        PATD = 
        PREL = 
        INBC = 
        CVAL = 
        CSDH = 
        CDLR = 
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
    class ISO20022.Semt018001.FailingStatus13Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.FailingReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.FailingStatus13Choice *-- ISO20022.Semt018001.FailingReason11
    class ISO20022.Semt018001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Semt018001.Frequency25Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.Frequency25Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.GeneratedReason3Code {
        TRAN = 
        THRD = 
        SPLI = 
        RODE = 
        OTHR = 
        CLAI = 
        COLL = 
    }
    class ISO20022.Semt018001.GeneratedReason5 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.GeneratedReasons5Choice
    }
    ISO20022.Semt018001.GeneratedReason5 *-- ISO20022.Semt018001.GeneratedReasons5Choice
    class ISO20022.Semt018001.GeneratedReasons5Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.GeneratedReasons5Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.GeneratedStatus7Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.GeneratedReason5~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.GeneratedStatus7Choice *-- ISO20022.Semt018001.GeneratedReason5
    class ISO20022.Semt018001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt018001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt018001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Semt018001.GenericIdentification30
    }
    ISO20022.Semt018001.GenericIdentification78 *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.HoldIndicator6 {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.RegistrationReason5~
        + Ind  : String
    }
    ISO20022.Semt018001.HoldIndicator6 *-- ISO20022.Semt018001.RegistrationReason5
    class ISO20022.Semt018001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt018001.InstructionProcessingStatus42Choice {
        + ModReqd  : ISO20022.Semt018001.ProprietaryReason4
        + PdgCxl  : ISO20022.Semt018001.PendingStatus38Choice
        + Rpr  : ISO20022.Semt018001.RepairStatus12Choice
        + Gnrtd  : ISO20022.Semt018001.GeneratedStatus7Choice
        + Canc  : ISO20022.Semt018001.CancellationStatus24Choice
        + AckdAccptd  : ISO20022.Semt018001.AcknowledgedAcceptedStatus21Choice
        + CxlReqd  : ISO20022.Semt018001.ProprietaryReason4
        + PdgPrcg  : ISO20022.Semt018001.PendingProcessingStatus18Choice
    }
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.ProprietaryReason4
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.PendingStatus38Choice
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.RepairStatus12Choice
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.GeneratedStatus7Choice
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.CancellationStatus24Choice
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.AcknowledgedAcceptedStatus21Choice
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.ProprietaryReason4
    ISO20022.Semt018001.InstructionProcessingStatus42Choice *-- ISO20022.Semt018001.PendingProcessingStatus18Choice
    class ISO20022.Semt018001.LetterOfGuarantee4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Semt018001.LetterOfGuarantee4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.MarketClientSide1Code {
        MAKT = 
        CLNT = 
    }
    class ISO20022.Semt018001.MarketClientSide6Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.MarketClientSide6Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.MarketIdentification1Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Semt018001.MarketIdentification84 {
        + Tp  : ISO20022.Semt018001.MarketType8Choice
        + Id  : ISO20022.Semt018001.MarketIdentification1Choice
    }
    ISO20022.Semt018001.MarketIdentification84 *-- ISO20022.Semt018001.MarketType8Choice
    ISO20022.Semt018001.MarketIdentification84 *-- ISO20022.Semt018001.MarketIdentification1Choice
    class ISO20022.Semt018001.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Semt018001.MarketType8Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.MarketType8Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.MatchingStatus24Choice {
        + Prtry  : ISO20022.Semt018001.ProprietaryStatusAndReason6
        + Umtchd  : ISO20022.Semt018001.UnmatchedStatus16Choice
        + Mtchd  : ISO20022.Semt018001.ProprietaryReason4
    }
    ISO20022.Semt018001.MatchingStatus24Choice *-- ISO20022.Semt018001.ProprietaryStatusAndReason6
    ISO20022.Semt018001.MatchingStatus24Choice *-- ISO20022.Semt018001.UnmatchedStatus16Choice
    ISO20022.Semt018001.MatchingStatus24Choice *-- ISO20022.Semt018001.ProprietaryReason4
    class ISO20022.Semt018001.NameAndAddress5 {
        + Adr  : ISO20022.Semt018001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Semt018001.NameAndAddress5 *-- ISO20022.Semt018001.PostalAddress1
    class ISO20022.Semt018001.NettingEligibility4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Semt018001.NettingEligibility4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Semt018001.Number3Choice {
        + Lng  : String
        + Shrt  : String
    }
    class ISO20022.Semt018001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Semt018001.OtherIdentification1 {
        + Tp  : ISO20022.Semt018001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt018001.OtherIdentification1 *-- ISO20022.Semt018001.IdentificationSource3Choice
    class ISO20022.Semt018001.OwnershipLegalRestrictions1Code {
        RSTR = 
        NRST = 
        A144 = 
    }
    class ISO20022.Semt018001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt018001.PartyIdentification120Choice {
        + NmAndAdr  : ISO20022.Semt018001.NameAndAddress5
        + PrtryId  : ISO20022.Semt018001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Semt018001.PartyIdentification120Choice *-- ISO20022.Semt018001.NameAndAddress5
    ISO20022.Semt018001.PartyIdentification120Choice *-- ISO20022.Semt018001.GenericIdentification36
    class ISO20022.Semt018001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Semt018001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Semt018001.PartyIdentification127Choice *-- ISO20022.Semt018001.GenericIdentification36
    class ISO20022.Semt018001.PartyIdentification144 {
        + LEI  : String
        + Id  : ISO20022.Semt018001.PartyIdentification127Choice
    }
    ISO20022.Semt018001.PartyIdentification144 *-- ISO20022.Semt018001.PartyIdentification127Choice
    class ISO20022.Semt018001.PartyIdentification257Choice {
        + DgtlLdgrId  : String
        + Ctry  : String
        + NmAndAdr  : ISO20022.Semt018001.NameAndAddress5
        + AnyBIC  : String
    }
    ISO20022.Semt018001.PartyIdentification257Choice *-- ISO20022.Semt018001.NameAndAddress5
    class ISO20022.Semt018001.PartyIdentification314 {
        + PrcgId  : String
        + LEI  : String
        + Id  : ISO20022.Semt018001.PartyIdentification257Choice
    }
    ISO20022.Semt018001.PartyIdentification314 *-- ISO20022.Semt018001.PartyIdentification257Choice
    class ISO20022.Semt018001.PartyIdentificationAndAccount195 {
        + PrcgId  : String
        + BlckChainAdrOrWllt  : ISO20022.Semt018001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Semt018001.SecuritiesAccount19
        + LEI  : String
        + Id  : ISO20022.Semt018001.PartyIdentification120Choice
    }
    ISO20022.Semt018001.PartyIdentificationAndAccount195 *-- ISO20022.Semt018001.BlockChainAddressWallet3
    ISO20022.Semt018001.PartyIdentificationAndAccount195 *-- ISO20022.Semt018001.SecuritiesAccount19
    ISO20022.Semt018001.PartyIdentificationAndAccount195 *-- ISO20022.Semt018001.PartyIdentification120Choice
    class ISO20022.Semt018001.PendingProcessingReason15 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.PendingProcessingReason17Choice
    }
    ISO20022.Semt018001.PendingProcessingReason15 *-- ISO20022.Semt018001.PendingProcessingReason17Choice
    class ISO20022.Semt018001.PendingProcessingReason17Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.PendingProcessingReason17Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.PendingProcessingReason4Code {
        PRSY = 
        PREA = 
        INBC = 
        CDAC = 
        CDLR = 
        CDEL = 
        CVAL = 
        CSDH = 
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
    class ISO20022.Semt018001.PendingProcessingStatus18Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.PendingProcessingReason15~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.PendingProcessingStatus18Choice *-- ISO20022.Semt018001.PendingProcessingReason15
    class ISO20022.Semt018001.PendingReason16 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.PendingReason28Choice
    }
    ISO20022.Semt018001.PendingReason16 *-- ISO20022.Semt018001.PendingReason28Choice
    class ISO20022.Semt018001.PendingReason24Code {
        PATD = 
        PREL = 
        INBC = 
        CDLR = 
        CVAL = 
        CSDH = 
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
        FLIM = 
        DEPO = 
        COLL = 
        YCOL = 
        CMON = 
        NOFX = 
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
        ADEA = 
        AWMO = 
    }
    class ISO20022.Semt018001.PendingReason28Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.PendingReason28Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.PendingReason30 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.PendingReason63Choice
    }
    ISO20022.Semt018001.PendingReason30 *-- ISO20022.Semt018001.PendingReason63Choice
    class ISO20022.Semt018001.PendingReason63Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.PendingReason63Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Semt018001.PendingStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.PendingReason16~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.PendingStatus38Choice *-- ISO20022.Semt018001.PendingReason16
    class ISO20022.Semt018001.PendingStatus67Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.PendingReason30~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.PendingStatus67Choice *-- ISO20022.Semt018001.PendingReason30
    class ISO20022.Semt018001.PlaceOfClearingIdentification2 {
        + LEI  : String
        + Id  : String
    }
    class ISO20022.Semt018001.PlaceOfTradeIdentification1 {
        + LEI  : String
        + MktTpAndId  : ISO20022.Semt018001.MarketIdentification84
    }
    ISO20022.Semt018001.PlaceOfTradeIdentification1 *-- ISO20022.Semt018001.MarketIdentification84
    class ISO20022.Semt018001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Semt018001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Semt018001.GenericIdentification30
    }
    ISO20022.Semt018001.ProprietaryReason4 *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Semt018001.GenericIdentification30
    }
    ISO20022.Semt018001.ProprietaryStatusAndReason6 *-- ISO20022.Semt018001.ProprietaryReason4
    ISO20022.Semt018001.ProprietaryStatusAndReason6 *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.Quantity51Choice {
        + OrgnlAndCurFace  : ISO20022.Semt018001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Semt018001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Semt018001.Quantity51Choice *-- ISO20022.Semt018001.OriginalAndCurrentQuantities1
    ISO20022.Semt018001.Quantity51Choice *-- ISO20022.Semt018001.FinancialInstrumentQuantity33Choice
    class ISO20022.Semt018001.ReceiveDelivery1Code {
        RECE = 
        DELI = 
    }
    class ISO20022.Semt018001.Registration10Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.Registration10Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.Registration1Code {
        YREG = 
        NREG = 
    }
    class ISO20022.Semt018001.Registration2Code {
        CVAL = 
        CDEL = 
        CSDH = 
        PTYH = 
    }
    class ISO20022.Semt018001.Registration9Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.Registration9Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.RegistrationReason5 {
        + AddtlInf  : String
        + Cd  : ISO20022.Semt018001.Registration10Choice
    }
    ISO20022.Semt018001.RegistrationReason5 *-- ISO20022.Semt018001.Registration10Choice
    class ISO20022.Semt018001.RepairReason10Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.RepairReason10Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.RepairReason4Code {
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
    class ISO20022.Semt018001.RepairReason8 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.RepairReason10Choice
    }
    ISO20022.Semt018001.RepairReason8 *-- ISO20022.Semt018001.RepairReason10Choice
    class ISO20022.Semt018001.RepairStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.RepairReason8~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.RepairStatus12Choice *-- ISO20022.Semt018001.RepairReason8
    class ISO20022.Semt018001.RepurchaseType22Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.RepurchaseType22Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.RepurchaseType9Code {
        WTHD = 
        TOPU = 
        CADJ = 
        ROLP = 
        CALL = 
        RATE = 
        PADJ = 
        PAIR = 
    }
    class ISO20022.Semt018001.Restriction5Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.Restriction5Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SafeKeepingPlace5 {
        + LEI  : String
        + SfkpgPlcFrmt  : ISO20022.Semt018001.SafekeepingPlaceFormat41Choice
    }
    ISO20022.Semt018001.SafeKeepingPlace5 *-- ISO20022.Semt018001.SafekeepingPlaceFormat41Choice
    class ISO20022.Semt018001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Semt018001.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Semt018001.SafekeepingPlaceFormat41Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification78
        + TpAndId  : ISO20022.Semt018001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Semt018001.SafekeepingPlaceTypeAndText8
    }
    ISO20022.Semt018001.SafekeepingPlaceFormat41Choice *-- ISO20022.Semt018001.GenericIdentification78
    ISO20022.Semt018001.SafekeepingPlaceFormat41Choice *-- ISO20022.Semt018001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Semt018001.SafekeepingPlaceFormat41Choice *-- ISO20022.Semt018001.SafekeepingPlaceTypeAndText8
    class ISO20022.Semt018001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Semt018001.SafekeepingPlaceTypeAndText8 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Semt018001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Semt018001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt018001.SecuritiesAccount19 *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SecuritiesRTGS4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Semt018001.SecuritiesRTGS4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 {
        # Txs  : global::System.Collections.Generic.List~ISO20022.Semt018001.Transaction163~
        # Sts  : global::System.Collections.Generic.List~ISO20022.Semt018001.StatusAndReason47~
        # BlckChainAdrOrWllt  : ISO20022.Semt018001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt018001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt018001.PartyIdentification144
        # StmtGnlDtls  : ISO20022.Semt018001.Statement64
        # Pgntn  : ISO20022.Semt018001.Pagination1
    }
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.Transaction163
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.StatusAndReason47
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.BlockChainAddressWallet3
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.SecuritiesAccount19
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.PartyIdentification144
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.Statement64
    ISO20022.Semt018001.SecuritiesTransactionPendingReportV14 *-- ISO20022.Semt018001.Pagination1
    class ISO20022.Semt018001.SecuritiesTransactionType26Code {
        REBL = 
        REDI = 
        SBBK = 
        INSP = 
        SLRE = 
        ISSU = 
        ETFT = 
        CONV = 
        SWIT = 
        SWIF = 
        AUTO = 
        CLAI = 
        CORP = 
        SBRE = 
        RELE = 
        OWNI = 
        FCTA = 
        OWNE = 
        CNCB = 
        BYIY = 
        TURN = 
        TRVO = 
        TRPO = 
        TRAD = 
        TBAC = 
        SYND = 
        SUBS = 
        SECL = 
        SECB = 
        RVPO = 
        RODE = 
        REPU = 
        REDM = 
        REAL = 
        PORT = 
        PLAC = 
        PAIR = 
        NSYN = 
        NETT = 
        MKUP = 
        MKDW = 
        COLO = 
        COLI = 
        BSBK = 
    }
    class ISO20022.Semt018001.SecuritiesTransactionType44Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.SecuritiesTransactionType44Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt018001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Semt018001.SecurityIdentification19 *-- ISO20022.Semt018001.OtherIdentification1
    class ISO20022.Semt018001.SettlementDate19Choice {
        + DtCd  : ISO20022.Semt018001.SettlementDateCode8Choice
        + Dt  : ISO20022.Semt018001.DateAndDateTime2Choice
    }
    ISO20022.Semt018001.SettlementDate19Choice *-- ISO20022.Semt018001.SettlementDateCode8Choice
    ISO20022.Semt018001.SettlementDate19Choice *-- ISO20022.Semt018001.DateAndDateTime2Choice
    class ISO20022.Semt018001.SettlementDateCode8Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.SettlementDateCode8Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SettlementDetails184 {
        + PrtlSttlmInd  : String
        + LttrOfGrnt  : ISO20022.Semt018001.LetterOfGuarantee4Choice
        + CCPElgblty  : ISO20022.Semt018001.CentralCounterPartyEligibility4Choice
        + NetgElgblty  : ISO20022.Semt018001.NettingEligibility4Choice
        + SttlmSysMtd  : ISO20022.Semt018001.SettlementSystemMethod4Choice
        + LglRstrctns  : ISO20022.Semt018001.Restriction5Choice
        + BlckTrad  : ISO20022.Semt018001.BlockTrade4Choice
        + MktClntSd  : ISO20022.Semt018001.MarketClientSide6Choice
        + RpTp  : ISO20022.Semt018001.RepurchaseType22Choice
        + TaxCpcty  : ISO20022.Semt018001.TaxCapacityParty4Choice
        + CshClrSys  : ISO20022.Semt018001.CashSettlementSystem4Choice
        + BnfclOwnrsh  : ISO20022.Semt018001.BeneficialOwnership4Choice
        + Regn  : ISO20022.Semt018001.Registration9Choice
        + SctiesRTGS  : ISO20022.Semt018001.SecuritiesRTGS4Choice
        + StmpDtyTaxBsis  : ISO20022.Semt018001.GenericIdentification30
        + SttlgCpcty  : ISO20022.Semt018001.SettlingCapacity7Choice
        + SttlmTxCond  : global::System.Collections.Generic.List~ISO20022.Semt018001.SettlementTransactionCondition34Choice~
        + HldInd  : ISO20022.Semt018001.HoldIndicator6
    }
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.LetterOfGuarantee4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.CentralCounterPartyEligibility4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.NettingEligibility4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.SettlementSystemMethod4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.Restriction5Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.BlockTrade4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.MarketClientSide6Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.RepurchaseType22Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.TaxCapacityParty4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.CashSettlementSystem4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.BeneficialOwnership4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.Registration9Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.SecuritiesRTGS4Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.GenericIdentification30
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.SettlingCapacity7Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.SettlementTransactionCondition34Choice
    ISO20022.Semt018001.SettlementDetails184 *-- ISO20022.Semt018001.HoldIndicator6
    class ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice {
        + CorpActnEvtTp  : ISO20022.Semt018001.CorporateActionEventType110Choice
        + SctiesTxTp  : ISO20022.Semt018001.SecuritiesTransactionType44Choice
    }
    ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice *-- ISO20022.Semt018001.CorporateActionEventType110Choice
    ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice *-- ISO20022.Semt018001.SecuritiesTransactionType44Choice
    class ISO20022.Semt018001.SettlementParties125 {
        + Pty5  : ISO20022.Semt018001.PartyIdentificationAndAccount195
        + Pty4  : ISO20022.Semt018001.PartyIdentificationAndAccount195
        + Pty3  : ISO20022.Semt018001.PartyIdentificationAndAccount195
        + Pty2  : ISO20022.Semt018001.PartyIdentificationAndAccount195
        + Pty1  : ISO20022.Semt018001.PartyIdentificationAndAccount195
        + Dpstry  : ISO20022.Semt018001.PartyIdentification314
    }
    ISO20022.Semt018001.SettlementParties125 *-- ISO20022.Semt018001.PartyIdentificationAndAccount195
    ISO20022.Semt018001.SettlementParties125 *-- ISO20022.Semt018001.PartyIdentificationAndAccount195
    ISO20022.Semt018001.SettlementParties125 *-- ISO20022.Semt018001.PartyIdentificationAndAccount195
    ISO20022.Semt018001.SettlementParties125 *-- ISO20022.Semt018001.PartyIdentificationAndAccount195
    ISO20022.Semt018001.SettlementParties125 *-- ISO20022.Semt018001.PartyIdentificationAndAccount195
    ISO20022.Semt018001.SettlementParties125 *-- ISO20022.Semt018001.PartyIdentification314
    class ISO20022.Semt018001.SettlementStatus30Choice {
        + Prtry  : ISO20022.Semt018001.ProprietaryStatusAndReason6
        + Flng  : ISO20022.Semt018001.FailingStatus13Choice
        + Pdg  : ISO20022.Semt018001.PendingStatus67Choice
    }
    ISO20022.Semt018001.SettlementStatus30Choice *-- ISO20022.Semt018001.ProprietaryStatusAndReason6
    ISO20022.Semt018001.SettlementStatus30Choice *-- ISO20022.Semt018001.FailingStatus13Choice
    ISO20022.Semt018001.SettlementStatus30Choice *-- ISO20022.Semt018001.PendingStatus67Choice
    class ISO20022.Semt018001.SettlementSystemMethod1Code {
        YSET = 
        NSET = 
    }
    class ISO20022.Semt018001.SettlementSystemMethod4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.SettlementSystemMethod4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SettlementTransactionCondition12Code {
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
    class ISO20022.Semt018001.SettlementTransactionCondition34Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.SettlementTransactionCondition34Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Semt018001.SettlingCapacity2Code {
        RISP = 
        SPRI = 
        CUST = 
        SAGE = 
    }
    class ISO20022.Semt018001.SettlingCapacity7Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.SettlingCapacity7Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.Statement64 {
        + ActvtyInd  : String
        + StmtStr  : String
        + UpdTp  : ISO20022.Semt018001.UpdateType15Choice
        + Frqcy  : ISO20022.Semt018001.Frequency25Choice
        + StmtDtTm  : ISO20022.Semt018001.DateAndDateTime2Choice
        + StmtId  : String
        + QryRef  : String
        + RptNb  : ISO20022.Semt018001.Number3Choice
    }
    ISO20022.Semt018001.Statement64 *-- ISO20022.Semt018001.UpdateType15Choice
    ISO20022.Semt018001.Statement64 *-- ISO20022.Semt018001.Frequency25Choice
    ISO20022.Semt018001.Statement64 *-- ISO20022.Semt018001.DateAndDateTime2Choice
    ISO20022.Semt018001.Statement64 *-- ISO20022.Semt018001.Number3Choice
    class ISO20022.Semt018001.StatementStructure1Code {
        TRAN = 
        STAT = 
    }
    class ISO20022.Semt018001.StatementUpdateType1Code {
        DELT = 
        COMP = 
    }
    class ISO20022.Semt018001.Status38Choice {
        + InstrPrcgSts  : ISO20022.Semt018001.InstructionProcessingStatus42Choice
        + SttlmSts  : ISO20022.Semt018001.SettlementStatus30Choice
        + IfrrdMtchgSts  : ISO20022.Semt018001.MatchingStatus24Choice
        + MtchgSts  : ISO20022.Semt018001.MatchingStatus24Choice
        + Prtry  : ISO20022.Semt018001.ProprietaryStatusAndReason6
    }
    ISO20022.Semt018001.Status38Choice *-- ISO20022.Semt018001.InstructionProcessingStatus42Choice
    ISO20022.Semt018001.Status38Choice *-- ISO20022.Semt018001.SettlementStatus30Choice
    ISO20022.Semt018001.Status38Choice *-- ISO20022.Semt018001.MatchingStatus24Choice
    ISO20022.Semt018001.Status38Choice *-- ISO20022.Semt018001.MatchingStatus24Choice
    ISO20022.Semt018001.Status38Choice *-- ISO20022.Semt018001.ProprietaryStatusAndReason6
    class ISO20022.Semt018001.StatusAndReason47 {
        + Tx  : global::System.Collections.Generic.List~ISO20022.Semt018001.Transaction162~
        + StsAndRsn  : ISO20022.Semt018001.Status38Choice
    }
    ISO20022.Semt018001.StatusAndReason47 *-- ISO20022.Semt018001.Transaction162
    ISO20022.Semt018001.StatusAndReason47 *-- ISO20022.Semt018001.Status38Choice
    class ISO20022.Semt018001.SupplementaryData1 {
        + Envlp  : ISO20022.Semt018001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt018001.SupplementaryData1 *-- ISO20022.Semt018001.SupplementaryDataEnvelope1
    class ISO20022.Semt018001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt018001.TaxCapacityParty4Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.TaxCapacityParty4Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.TaxLiability1Code {
        AGEN = 
        PRIN = 
    }
    class ISO20022.Semt018001.TradeDate8Choice {
        + DtCd  : ISO20022.Semt018001.TradeDateCode3Choice
        + Dt  : ISO20022.Semt018001.DateAndDateTime2Choice
    }
    ISO20022.Semt018001.TradeDate8Choice *-- ISO20022.Semt018001.TradeDateCode3Choice
    ISO20022.Semt018001.TradeDate8Choice *-- ISO20022.Semt018001.DateAndDateTime2Choice
    class ISO20022.Semt018001.TradeDateCode3Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.TradeDateCode3Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.Transaction162 {
        + TxDtls  : ISO20022.Semt018001.TransactionDetails170
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + ClntCollInstrId  : String
        + ClntTrptyCollTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + CorpActnEvtId  : String
        + CmonId  : String
        + PoolId  : String
        + UnqTxIdr  : String
        + TradId  : String
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    ISO20022.Semt018001.Transaction162 *-- ISO20022.Semt018001.TransactionDetails170
    class ISO20022.Semt018001.Transaction163 {
        + StsAndRsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.Status38Choice~
        + TxDtls  : ISO20022.Semt018001.TransactionDetails170
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + ClntCollInstrId  : String
        + ClntTrptyCollTxId  : String
        + TrptyAgtSvcPrvdrCollTxId  : String
        + CorpActnEvtId  : String
        + CmonId  : String
        + PoolId  : String
        + UnqTxIdr  : String
        + TradId  : String
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    ISO20022.Semt018001.Transaction163 *-- ISO20022.Semt018001.Status38Choice
    ISO20022.Semt018001.Transaction163 *-- ISO20022.Semt018001.TransactionDetails170
    class ISO20022.Semt018001.TransactionActivity1Code {
        SETT = 
        CORP = 
        COLL = 
        CLAI = 
        BOLE = 
    }
    class ISO20022.Semt018001.TransactionActivity3Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.TransactionActivity3Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.TransactionDetails170 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt018001.SupplementaryData1~
        + TxAddtlDtls  : String
        + RcvgSttlmPties  : ISO20022.Semt018001.SettlementParties125
        + DlvrgSttlmPties  : ISO20022.Semt018001.SettlementParties125
        + MtchdStsTmStmp  : DateTime
        + AckdStsTmStmp  : DateTime
        + XpctdValDt  : ISO20022.Semt018001.DateAndDateTime2Choice
        + LateDlvryDt  : ISO20022.Semt018001.DateAndDateTime2Choice
        + SttlmDt  : ISO20022.Semt018001.SettlementDate19Choice
        + XpctdSttlmDt  : ISO20022.Semt018001.DateAndDateTime2Choice
        + TradDt  : ISO20022.Semt018001.TradeDate8Choice
        + PstngAmt  : ISO20022.Semt018001.AmountAndDirection51
        + PrtlyRlsdQty  : ISO20022.Semt018001.Quantity51Choice
        + PstngQty  : ISO20022.Semt018001.Quantity51Choice
        + FinInstrmId  : ISO20022.Semt018001.SecurityIdentification19
        + PlcOfClr  : ISO20022.Semt018001.PlaceOfClearingIdentification2
        + SfkpgPlc  : ISO20022.Semt018001.SafeKeepingPlace5
        + PlcOfTrad  : ISO20022.Semt018001.PlaceOfTradeIdentification1
        + SttlmParams  : ISO20022.Semt018001.SettlementDetails184
        + Pmt  : String
        + SctiesMvmntTp  : String
        + SttlmTxOrCorpActnEvtTp  : ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice
        + TxActvty  : ISO20022.Semt018001.TransactionActivity3Choice
    }
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SupplementaryData1
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SettlementParties125
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SettlementParties125
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.DateAndDateTime2Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.DateAndDateTime2Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SettlementDate19Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.DateAndDateTime2Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.TradeDate8Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.AmountAndDirection51
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.Quantity51Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.Quantity51Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SecurityIdentification19
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.PlaceOfClearingIdentification2
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SafeKeepingPlace5
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.PlaceOfTradeIdentification1
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SettlementDetails184
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice
    ISO20022.Semt018001.TransactionDetails170 *-- ISO20022.Semt018001.TransactionActivity3Choice
    class ISO20022.Semt018001.UnmatchedReason11Code {
        UNBR = 
        DELN = 
        DTRD = 
        TXST = 
        SETR = 
        SETS = 
        DDAT = 
        DMON = 
        SAFE = 
        RTGS = 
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
        LATE = 
        LEOG = 
        INVE = 
        DQUA = 
        DSEC = 
        DCMX = 
        DMCT = 
        DDEA = 
        NCRR = 
        CLAT = 
        CPCA = 
        IIND = 
        ACRU = 
        ADEA = 
    }
    class ISO20022.Semt018001.UnmatchedReason15 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt018001.UnmatchedReason21Choice
    }
    ISO20022.Semt018001.UnmatchedReason15 *-- ISO20022.Semt018001.UnmatchedReason21Choice
    class ISO20022.Semt018001.UnmatchedReason21Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.UnmatchedReason21Choice *-- ISO20022.Semt018001.GenericIdentification30
    class ISO20022.Semt018001.UnmatchedStatus16Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt018001.UnmatchedReason15~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt018001.UnmatchedStatus16Choice *-- ISO20022.Semt018001.UnmatchedReason15
    class ISO20022.Semt018001.UpdateType15Choice {
        + Prtry  : ISO20022.Semt018001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt018001.UpdateType15Choice *-- ISO20022.Semt018001.GenericIdentification30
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

## Value ISO20022.Semt018001.AcknowledgedAcceptedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.AcknowledgementReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.AcknowledgementReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.AcknowledgementReason5Code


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

## Value ISO20022.Semt018001.AcknowledgementReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.AcknowledgementReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Semt018001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Semt018001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Semt018001.AmountAndDirection51


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Semt018001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Semt018001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Semt018001.BeneficialOwnership4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Semt018001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Semt018001.BlockTrade1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BLCH|Int32||XmlEnum("""BLCH""")||
||BLPA|Int32||XmlEnum("""BLPA""")||

---

## Value ISO20022.Semt018001.BlockTrade4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.CancellationReason22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.CancellationReason36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.CancellationReason36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.CancellationStatus24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.CancellationReason22>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt018001.CancelledStatusReason16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CORP|Int32||XmlEnum("""CORP""")||
||CANI|Int32||XmlEnum("""CANI""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANT|Int32||XmlEnum("""CANT""")||
||CANZ|Int32||XmlEnum("""CANZ""")||
||CTHP|Int32||XmlEnum("""CTHP""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||CXLR|Int32||XmlEnum("""CXLR""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SCEX|Int32||XmlEnum("""SCEX""")||

---

## Enum ISO20022.Semt018001.CashSettlementSystem2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NETS|Int32||XmlEnum("""NETS""")||
||GROS|Int32||XmlEnum("""GROS""")||

---

## Value ISO20022.Semt018001.CashSettlementSystem4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.CentralCounterPartyEligibility4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Value ISO20022.Semt018001.CorporateActionEventType110Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.CorporateActionEventType38Code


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

## Enum ISO20022.Semt018001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Semt018001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Enum ISO20022.Semt018001.DateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Enum ISO20022.Semt018001.DateType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Semt018001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Semt018001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesTxPdgRpt|ISO20022.Semt018001.SecuritiesTransactionPendingReportV14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesTxPdgRpt))|

---

## Enum ISO20022.Semt018001.EventFrequency4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||INDA|Int32||XmlEnum("""INDA""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||ADHO|Int32||XmlEnum("""ADHO""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Semt018001.FailingReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.FailingReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.FailingReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.FailingReason4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PATD|Int32||XmlEnum("""PATD""")||
||PREL|Int32||XmlEnum("""PREL""")||
||INBC|Int32||XmlEnum("""INBC""")||
||CVAL|Int32||XmlEnum("""CVAL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||CDLR|Int32||XmlEnum("""CDLR""")||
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

## Value ISO20022.Semt018001.FailingStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.FailingReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Semt018001.Frequency25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.GeneratedReason3Code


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

## Value ISO20022.Semt018001.GeneratedReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.GeneratedReasons5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.GeneratedReasons5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.GeneratedStatus7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.GeneratedReason5>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt018001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt018001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt018001.HoldIndicator6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.RegistrationReason5>||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Value ISO20022.Semt018001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.InstructionProcessingStatus42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ModReqd|ISO20022.Semt018001.ProprietaryReason4||XmlElement()||
|+|PdgCxl|ISO20022.Semt018001.PendingStatus38Choice||XmlElement()||
|+|Rpr|ISO20022.Semt018001.RepairStatus12Choice||XmlElement()||
|+|Gnrtd|ISO20022.Semt018001.GeneratedStatus7Choice||XmlElement()||
|+|Canc|ISO20022.Semt018001.CancellationStatus24Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Semt018001.AcknowledgedAcceptedStatus21Choice||XmlElement()||
|+|CxlReqd|ISO20022.Semt018001.ProprietaryReason4||XmlElement()||
|+|PdgPrcg|ISO20022.Semt018001.PendingProcessingStatus18Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ModReqd),validElement(PdgCxl),validElement(Rpr),validElement(Gnrtd),validElement(Canc),validElement(AckdAccptd),validElement(CxlReqd),validElement(PdgPrcg),validChoice(ModReqd,PdgCxl,Rpr,Gnrtd,Canc,AckdAccptd,CxlReqd,PdgPrcg))|

---

## Value ISO20022.Semt018001.LetterOfGuarantee4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Enum ISO20022.Semt018001.MarketClientSide1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MAKT|Int32||XmlEnum("""MAKT""")||
||CLNT|Int32||XmlEnum("""CLNT""")||

---

## Value ISO20022.Semt018001.MarketClientSide6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.MarketIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Semt018001.MarketIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt018001.MarketType8Choice||XmlElement()||
|+|Id|ISO20022.Semt018001.MarketIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Enum ISO20022.Semt018001.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Value ISO20022.Semt018001.MarketType8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.MatchingStatus24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.ProprietaryStatusAndReason6||XmlElement()||
|+|Umtchd|ISO20022.Semt018001.UnmatchedStatus16Choice||XmlElement()||
|+|Mtchd|ISO20022.Semt018001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Umtchd),validElement(Mtchd),validChoice(Prtry,Umtchd,Mtchd))|

---

## Value ISO20022.Semt018001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Semt018001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Semt018001.NettingEligibility4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Enum ISO20022.Semt018001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Semt018001.Number3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lng|String||XmlElement()||
|+|Shrt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lng""",Lng,"""[0-9]{5}"""),validPattern("""Shrt""",Shrt,"""[0-9]{3}"""),validChoice(Lng,Shrt))|

---

## Value ISO20022.Semt018001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt018001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt018001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Semt018001.OwnershipLegalRestrictions1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSTR|Int32||XmlEnum("""RSTR""")||
||NRST|Int32||XmlEnum("""NRST""")||
||A144|Int32||XmlEnum("""A144""")||

---

## Value ISO20022.Semt018001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt018001.PartyIdentification120Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Semt018001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Semt018001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Semt018001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt018001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Semt018001.PartyIdentification144


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt018001.PartyIdentification127Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt018001.PartyIdentification257Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Semt018001.NameAndAddress5||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8}"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(DgtlLdgrId,Ctry,NmAndAdr,AnyBIC))|

---

## Value ISO20022.Semt018001.PartyIdentification314


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgId|String||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt018001.PartyIdentification257Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt018001.PartyIdentificationAndAccount195


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgId|String||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Semt018001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Semt018001.SecuritiesAccount19||XmlElement()||
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt018001.PartyIdentification120Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt018001.PendingProcessingReason15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.PendingProcessingReason17Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.PendingProcessingReason17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.PendingProcessingReason4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRSY|Int32||XmlEnum("""PRSY""")||
||PREA|Int32||XmlEnum("""PREA""")||
||INBC|Int32||XmlEnum("""INBC""")||
||CDAC|Int32||XmlEnum("""CDAC""")||
||CDLR|Int32||XmlEnum("""CDLR""")||
||CDEL|Int32||XmlEnum("""CDEL""")||
||CVAL|Int32||XmlEnum("""CVAL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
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

## Value ISO20022.Semt018001.PendingProcessingStatus18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.PendingProcessingReason15>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.PendingReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.PendingReason28Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Semt018001.PendingReason24Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PATD|Int32||XmlEnum("""PATD""")||
||PREL|Int32||XmlEnum("""PREL""")||
||INBC|Int32||XmlEnum("""INBC""")||
||CDLR|Int32||XmlEnum("""CDLR""")||
||CVAL|Int32||XmlEnum("""CVAL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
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
||FLIM|Int32||XmlEnum("""FLIM""")||
||DEPO|Int32||XmlEnum("""DEPO""")||
||COLL|Int32||XmlEnum("""COLL""")||
||YCOL|Int32||XmlEnum("""YCOL""")||
||CMON|Int32||XmlEnum("""CMON""")||
||NOFX|Int32||XmlEnum("""NOFX""")||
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
||ADEA|Int32||XmlEnum("""ADEA""")||
||AWMO|Int32||XmlEnum("""AWMO""")||

---

## Value ISO20022.Semt018001.PendingReason28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.PendingReason30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.PendingReason63Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.PendingReason63Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt018001.PendingStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.PendingReason16>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.PendingStatus67Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.PendingReason30>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.PlaceOfClearingIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Semt018001.PlaceOfTradeIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|MktTpAndId|ISO20022.Semt018001.MarketIdentification84||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(MktTpAndId))|

---

## Value ISO20022.Semt018001.PostalAddress1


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

## Value ISO20022.Semt018001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Semt018001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Semt018001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Semt018001.Quantity51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Semt018001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Semt018001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Enum ISO20022.Semt018001.ReceiveDelivery1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECE|Int32||XmlEnum("""RECE""")||
||DELI|Int32||XmlEnum("""DELI""")||

---

## Value ISO20022.Semt018001.Registration10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.Registration1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YREG|Int32||XmlEnum("""YREG""")||
||NREG|Int32||XmlEnum("""NREG""")||

---

## Enum ISO20022.Semt018001.Registration2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CVAL|Int32||XmlEnum("""CVAL""")||
||CDEL|Int32||XmlEnum("""CDEL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||PTYH|Int32||XmlEnum("""PTYH""")||

---

## Value ISO20022.Semt018001.Registration9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.RegistrationReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.Registration10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.RepairReason10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.RepairReason4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Value ISO20022.Semt018001.RepairReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.RepairReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.RepairStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.RepairReason8>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.RepurchaseType22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.RepurchaseType9Code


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

## Value ISO20022.Semt018001.Restriction5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.SafeKeepingPlace5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|SfkpgPlcFrmt|ISO20022.Semt018001.SafekeepingPlaceFormat41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(SfkpgPlcFrmt))|

---

## Enum ISO20022.Semt018001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Semt018001.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Semt018001.SafekeepingPlaceFormat41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Semt018001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Semt018001.SafekeepingPlaceTypeAndText8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8}"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Semt018001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Semt018001.SafekeepingPlaceTypeAndText8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt018001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt018001.SecuritiesRTGS4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Entity ISO20022.Semt018001.SecuritiesTransactionPendingReportV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Txs|global::System.Collections.Generic.List<ISO20022.Semt018001.Transaction163>||XmlElement()||
|#|Sts|global::System.Collections.Generic.List<ISO20022.Semt018001.StatusAndReason47>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt018001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt018001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt018001.PartyIdentification144||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt018001.Statement64||XmlElement()||
|#|Pgntn|ISO20022.Semt018001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Txs""",Txs),validElement(Txs),validList("""Sts""",Sts),validElement(Sts),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

---

## Enum ISO20022.Semt018001.SecuritiesTransactionType26Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REBL|Int32||XmlEnum("""REBL""")||
||REDI|Int32||XmlEnum("""REDI""")||
||SBBK|Int32||XmlEnum("""SBBK""")||
||INSP|Int32||XmlEnum("""INSP""")||
||SLRE|Int32||XmlEnum("""SLRE""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||ETFT|Int32||XmlEnum("""ETFT""")||
||CONV|Int32||XmlEnum("""CONV""")||
||SWIT|Int32||XmlEnum("""SWIT""")||
||SWIF|Int32||XmlEnum("""SWIF""")||
||AUTO|Int32||XmlEnum("""AUTO""")||
||CLAI|Int32||XmlEnum("""CLAI""")||
||CORP|Int32||XmlEnum("""CORP""")||
||SBRE|Int32||XmlEnum("""SBRE""")||
||RELE|Int32||XmlEnum("""RELE""")||
||OWNI|Int32||XmlEnum("""OWNI""")||
||FCTA|Int32||XmlEnum("""FCTA""")||
||OWNE|Int32||XmlEnum("""OWNE""")||
||CNCB|Int32||XmlEnum("""CNCB""")||
||BYIY|Int32||XmlEnum("""BYIY""")||
||TURN|Int32||XmlEnum("""TURN""")||
||TRVO|Int32||XmlEnum("""TRVO""")||
||TRPO|Int32||XmlEnum("""TRPO""")||
||TRAD|Int32||XmlEnum("""TRAD""")||
||TBAC|Int32||XmlEnum("""TBAC""")||
||SYND|Int32||XmlEnum("""SYND""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||SECL|Int32||XmlEnum("""SECL""")||
||SECB|Int32||XmlEnum("""SECB""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||RODE|Int32||XmlEnum("""RODE""")||
||REPU|Int32||XmlEnum("""REPU""")||
||REDM|Int32||XmlEnum("""REDM""")||
||REAL|Int32||XmlEnum("""REAL""")||
||PORT|Int32||XmlEnum("""PORT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PAIR|Int32||XmlEnum("""PAIR""")||
||NSYN|Int32||XmlEnum("""NSYN""")||
||NETT|Int32||XmlEnum("""NETT""")||
||MKUP|Int32||XmlEnum("""MKUP""")||
||MKDW|Int32||XmlEnum("""MKDW""")||
||COLO|Int32||XmlEnum("""COLO""")||
||COLI|Int32||XmlEnum("""COLI""")||
||BSBK|Int32||XmlEnum("""BSBK""")||

---

## Value ISO20022.Semt018001.SecuritiesTransactionType44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt018001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Semt018001.SettlementDate19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Semt018001.SettlementDateCode8Choice||XmlElement()||
|+|Dt|ISO20022.Semt018001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Semt018001.SettlementDateCode8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.SettlementDetails184


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtlSttlmInd|String||XmlElement()||
|+|LttrOfGrnt|ISO20022.Semt018001.LetterOfGuarantee4Choice||XmlElement()||
|+|CCPElgblty|ISO20022.Semt018001.CentralCounterPartyEligibility4Choice||XmlElement()||
|+|NetgElgblty|ISO20022.Semt018001.NettingEligibility4Choice||XmlElement()||
|+|SttlmSysMtd|ISO20022.Semt018001.SettlementSystemMethod4Choice||XmlElement()||
|+|LglRstrctns|ISO20022.Semt018001.Restriction5Choice||XmlElement()||
|+|BlckTrad|ISO20022.Semt018001.BlockTrade4Choice||XmlElement()||
|+|MktClntSd|ISO20022.Semt018001.MarketClientSide6Choice||XmlElement()||
|+|RpTp|ISO20022.Semt018001.RepurchaseType22Choice||XmlElement()||
|+|TaxCpcty|ISO20022.Semt018001.TaxCapacityParty4Choice||XmlElement()||
|+|CshClrSys|ISO20022.Semt018001.CashSettlementSystem4Choice||XmlElement()||
|+|BnfclOwnrsh|ISO20022.Semt018001.BeneficialOwnership4Choice||XmlElement()||
|+|Regn|ISO20022.Semt018001.Registration9Choice||XmlElement()||
|+|SctiesRTGS|ISO20022.Semt018001.SecuritiesRTGS4Choice||XmlElement()||
|+|StmpDtyTaxBsis|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|SttlgCpcty|ISO20022.Semt018001.SettlingCapacity7Choice||XmlElement()||
|+|SttlmTxCond|global::System.Collections.Generic.List<ISO20022.Semt018001.SettlementTransactionCondition34Choice>||XmlElement()||
|+|HldInd|ISO20022.Semt018001.HoldIndicator6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LttrOfGrnt),validElement(CCPElgblty),validElement(NetgElgblty),validElement(SttlmSysMtd),validElement(LglRstrctns),validElement(BlckTrad),validElement(MktClntSd),validElement(RpTp),validElement(TaxCpcty),validElement(CshClrSys),validElement(BnfclOwnrsh),validElement(Regn),validElement(SctiesRTGS),validElement(StmpDtyTaxBsis),validElement(SttlgCpcty),validList("""SttlmTxCond""",SttlmTxCond),validElement(SttlmTxCond),validElement(HldInd))|

---

## Value ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnEvtTp|ISO20022.Semt018001.CorporateActionEventType110Choice||XmlElement()||
|+|SctiesTxTp|ISO20022.Semt018001.SecuritiesTransactionType44Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnEvtTp),validElement(SctiesTxTp),validChoice(CorpActnEvtTp,SctiesTxTp))|

---

## Value ISO20022.Semt018001.SettlementParties125


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Semt018001.PartyIdentificationAndAccount195||XmlElement()||
|+|Pty4|ISO20022.Semt018001.PartyIdentificationAndAccount195||XmlElement()||
|+|Pty3|ISO20022.Semt018001.PartyIdentificationAndAccount195||XmlElement()||
|+|Pty2|ISO20022.Semt018001.PartyIdentificationAndAccount195||XmlElement()||
|+|Pty1|ISO20022.Semt018001.PartyIdentificationAndAccount195||XmlElement()||
|+|Dpstry|ISO20022.Semt018001.PartyIdentification314||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Value ISO20022.Semt018001.SettlementStatus30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.ProprietaryStatusAndReason6||XmlElement()||
|+|Flng|ISO20022.Semt018001.FailingStatus13Choice||XmlElement()||
|+|Pdg|ISO20022.Semt018001.PendingStatus67Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Enum ISO20022.Semt018001.SettlementSystemMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YSET|Int32||XmlEnum("""YSET""")||
||NSET|Int32||XmlEnum("""NSET""")||

---

## Value ISO20022.Semt018001.SettlementSystemMethod4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.SettlementTransactionCondition12Code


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

## Value ISO20022.Semt018001.SettlementTransactionCondition34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Enum ISO20022.Semt018001.SettlingCapacity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RISP|Int32||XmlEnum("""RISP""")||
||SPRI|Int32||XmlEnum("""SPRI""")||
||CUST|Int32||XmlEnum("""CUST""")||
||SAGE|Int32||XmlEnum("""SAGE""")||

---

## Value ISO20022.Semt018001.SettlingCapacity7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.Statement64


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtyInd|String||XmlElement()||
|+|StmtStr|String||XmlElement()||
|+|UpdTp|ISO20022.Semt018001.UpdateType15Choice||XmlElement()||
|+|Frqcy|ISO20022.Semt018001.Frequency25Choice||XmlElement()||
|+|StmtDtTm|ISO20022.Semt018001.DateAndDateTime2Choice||XmlElement()||
|+|StmtId|String||XmlElement()||
|+|QryRef|String||XmlElement()||
|+|RptNb|ISO20022.Semt018001.Number3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UpdTp),validElement(Frqcy),validElement(StmtDtTm),validElement(RptNb))|

---

## Enum ISO20022.Semt018001.StatementStructure1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAN|Int32||XmlEnum("""TRAN""")||
||STAT|Int32||XmlEnum("""STAT""")||

---

## Enum ISO20022.Semt018001.StatementUpdateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DELT|Int32||XmlEnum("""DELT""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Value ISO20022.Semt018001.Status38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstrPrcgSts|ISO20022.Semt018001.InstructionProcessingStatus42Choice||XmlElement()||
|+|SttlmSts|ISO20022.Semt018001.SettlementStatus30Choice||XmlElement()||
|+|IfrrdMtchgSts|ISO20022.Semt018001.MatchingStatus24Choice||XmlElement()||
|+|MtchgSts|ISO20022.Semt018001.MatchingStatus24Choice||XmlElement()||
|+|Prtry|ISO20022.Semt018001.ProprietaryStatusAndReason6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstrPrcgSts),validElement(SttlmSts),validElement(IfrrdMtchgSts),validElement(MtchgSts),validElement(Prtry),validChoice(InstrPrcgSts,SttlmSts,IfrrdMtchgSts,MtchgSts,Prtry))|

---

## Value ISO20022.Semt018001.StatusAndReason47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tx|global::System.Collections.Generic.List<ISO20022.Semt018001.Transaction162>||XmlElement()||
|+|StsAndRsn|ISO20022.Semt018001.Status38Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tx""",Tx),validElement(Tx),validElement(StsAndRsn))|

---

## Value ISO20022.Semt018001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt018001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt018001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt018001.TaxCapacityParty4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt018001.TaxLiability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGEN|Int32||XmlEnum("""AGEN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Value ISO20022.Semt018001.TradeDate8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Semt018001.TradeDateCode3Choice||XmlElement()||
|+|Dt|ISO20022.Semt018001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Semt018001.TradeDateCode3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.Transaction162


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxDtls|ISO20022.Semt018001.TransactionDetails170||XmlElement()||
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
|+|ClntTrptyCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|UnqTxIdr|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TxDtls),validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""))|

---

## Value ISO20022.Semt018001.Transaction163


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StsAndRsn|global::System.Collections.Generic.List<ISO20022.Semt018001.Status38Choice>||XmlElement()||
|+|TxDtls|ISO20022.Semt018001.TransactionDetails170||XmlElement()||
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
|+|ClntTrptyCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|UnqTxIdr|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""StsAndRsn""",StsAndRsn),validElement(StsAndRsn),validElement(TxDtls),validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18)[0-9]{2)[A-Z0-9]{0,32)"""))|

---

## Enum ISO20022.Semt018001.TransactionActivity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SETT|Int32||XmlEnum("""SETT""")||
||CORP|Int32||XmlEnum("""CORP""")||
||COLL|Int32||XmlEnum("""COLL""")||
||CLAI|Int32||XmlEnum("""CLAI""")||
||BOLE|Int32||XmlEnum("""BOLE""")||

---

## Value ISO20022.Semt018001.TransactionActivity3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.TransactionDetails170


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt018001.SupplementaryData1>||XmlElement()||
|+|TxAddtlDtls|String||XmlElement()||
|+|RcvgSttlmPties|ISO20022.Semt018001.SettlementParties125||XmlElement()||
|+|DlvrgSttlmPties|ISO20022.Semt018001.SettlementParties125||XmlElement()||
|+|MtchdStsTmStmp|DateTime||XmlElement()||
|+|AckdStsTmStmp|DateTime||XmlElement()||
|+|XpctdValDt|ISO20022.Semt018001.DateAndDateTime2Choice||XmlElement()||
|+|LateDlvryDt|ISO20022.Semt018001.DateAndDateTime2Choice||XmlElement()||
|+|SttlmDt|ISO20022.Semt018001.SettlementDate19Choice||XmlElement()||
|+|XpctdSttlmDt|ISO20022.Semt018001.DateAndDateTime2Choice||XmlElement()||
|+|TradDt|ISO20022.Semt018001.TradeDate8Choice||XmlElement()||
|+|PstngAmt|ISO20022.Semt018001.AmountAndDirection51||XmlElement()||
|+|PrtlyRlsdQty|ISO20022.Semt018001.Quantity51Choice||XmlElement()||
|+|PstngQty|ISO20022.Semt018001.Quantity51Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Semt018001.SecurityIdentification19||XmlElement()||
|+|PlcOfClr|ISO20022.Semt018001.PlaceOfClearingIdentification2||XmlElement()||
|+|SfkpgPlc|ISO20022.Semt018001.SafeKeepingPlace5||XmlElement()||
|+|PlcOfTrad|ISO20022.Semt018001.PlaceOfTradeIdentification1||XmlElement()||
|+|SttlmParams|ISO20022.Semt018001.SettlementDetails184||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|SctiesMvmntTp|String||XmlElement()||
|+|SttlmTxOrCorpActnEvtTp|ISO20022.Semt018001.SettlementOrCorporateActionEvent34Choice||XmlElement()||
|+|TxActvty|ISO20022.Semt018001.TransactionActivity3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(XpctdValDt),validElement(LateDlvryDt),validElement(SttlmDt),validElement(XpctdSttlmDt),validElement(TradDt),validElement(PstngAmt),validElement(PrtlyRlsdQty),validElement(PstngQty),validElement(FinInstrmId),validElement(PlcOfClr),validElement(SfkpgPlc),validElement(PlcOfTrad),validElement(SttlmParams),validElement(SttlmTxOrCorpActnEvtTp),validElement(TxActvty))|

---

## Enum ISO20022.Semt018001.UnmatchedReason11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNBR|Int32||XmlEnum("""UNBR""")||
||DELN|Int32||XmlEnum("""DELN""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||TXST|Int32||XmlEnum("""TXST""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SETS|Int32||XmlEnum("""SETS""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DMON|Int32||XmlEnum("""DMON""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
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
||LATE|Int32||XmlEnum("""LATE""")||
||LEOG|Int32||XmlEnum("""LEOG""")||
||INVE|Int32||XmlEnum("""INVE""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DCMX|Int32||XmlEnum("""DCMX""")||
||DMCT|Int32||XmlEnum("""DMCT""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||CLAT|Int32||XmlEnum("""CLAT""")||
||CPCA|Int32||XmlEnum("""CPCA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Semt018001.UnmatchedReason15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt018001.UnmatchedReason21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt018001.UnmatchedReason21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt018001.UnmatchedStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt018001.UnmatchedReason15>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt018001.UpdateType15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt018001.GenericIdentification30||XmlElement()||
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

