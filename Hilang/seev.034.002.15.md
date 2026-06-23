# seev.034.002.15
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev034002.AcceptedReason15Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.AcceptedReason15Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.AcceptedStatus13Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034002.AcceptedStatusReason14~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034002.AcceptedStatus13Choice *-- ISO20022.Seev034002.AcceptedStatusReason14
    class ISO20022.Seev034002.AcceptedStatus3 {
        + AccptdRsn  : ISO20022.Seev034002.AcceptedStatus13Choice
        + AccptdQty  : ISO20022.Seev034002.Quantity54Choice
    }
    ISO20022.Seev034002.AcceptedStatus3 *-- ISO20022.Seev034002.AcceptedStatus13Choice
    ISO20022.Seev034002.AcceptedStatus3 *-- ISO20022.Seev034002.Quantity54Choice
    class ISO20022.Seev034002.AcceptedStatusReason14 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034002.AcceptedReason15Choice
    }
    ISO20022.Seev034002.AcceptedStatusReason14 *-- ISO20022.Seev034002.AcceptedReason15Choice
    class ISO20022.Seev034002.AcknowledgementReason7Code {
        OTHR = 
        NSTP = 
    }
    class ISO20022.Seev034002.BlockChainAddressWallet11 {
        + Nm  : String
        + Tp  : ISO20022.Seev034002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Seev034002.BlockChainAddressWallet11 *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.CancelledReason13Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.CancelledReason13Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.CancelledStatus17Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034002.CancelledStatusReason17~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034002.CancelledStatus17Choice *-- ISO20022.Seev034002.CancelledStatusReason17
    class ISO20022.Seev034002.CancelledStatus6 {
        + CxlRsn  : ISO20022.Seev034002.CancelledStatus17Choice
        + CancQty  : ISO20022.Seev034002.Quantity54Choice
    }
    ISO20022.Seev034002.CancelledStatus6 *-- ISO20022.Seev034002.CancelledStatus17Choice
    ISO20022.Seev034002.CancelledStatus6 *-- ISO20022.Seev034002.Quantity54Choice
    class ISO20022.Seev034002.CancelledStatusReason17 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034002.CancelledReason13Choice
    }
    ISO20022.Seev034002.CancelledStatusReason17 *-- ISO20022.Seev034002.CancelledReason13Choice
    class ISO20022.Seev034002.CancelledStatusReason6Code {
        OTHR = 
        CSUB = 
        CANS = 
        CANO = 
        CANI = 
    }
    class ISO20022.Seev034002.CashAccountIdentification11Choice {
        + Prtry  : String
        + BlckChainCshWllt  : ISO20022.Seev034002.BlockChainAddressWallet11
        + IBAN  : String
    }
    ISO20022.Seev034002.CashAccountIdentification11Choice *-- ISO20022.Seev034002.BlockChainAddressWallet11
    class ISO20022.Seev034002.CorporateActionEventType118Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.CorporateActionEventType118Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.CorporateActionEventType40Code {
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
    class ISO20022.Seev034002.CorporateActionGeneralInformation188 {
        + EvtTp  : ISO20022.Seev034002.CorporateActionEventType118Choice
        + ClssActnNb  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev034002.CorporateActionGeneralInformation188 *-- ISO20022.Seev034002.CorporateActionEventType118Choice
    class ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev034002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev034002.CorporateActionNarrative19
        # PrtctInstr  : ISO20022.Seev034002.ProtectInstruction6
        # CorpActnInstr  : ISO20022.Seev034002.CorporateActionOption242
        # InstrPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev034002.InstructionProcessingStatus58Choice~
        # CorpActnGnlInf  : ISO20022.Seev034002.CorporateActionGeneralInformation188
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev034002.DocumentIdentification34~
        # InstrId  : ISO20022.Seev034002.DocumentIdentification17
    }
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.SupplementaryData1
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.CorporateActionNarrative19
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.ProtectInstruction6
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.CorporateActionOption242
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.InstructionProcessingStatus58Choice
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.CorporateActionGeneralInformation188
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.DocumentIdentification34
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.DocumentIdentification17
    class ISO20022.Seev034002.CorporateActionNarrative19 {
        + PtyCtctNrrtv  : global::System.Collections.Generic.List~String~
        + AddtlTxt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Seev034002.CorporateActionOption17Code {
        BOBD = 
        PRUN = 
        TAXI = 
        SLLE = 
        SECU = 
        QINV = 
        OVER = 
        OTHR = 
        OFFR = 
        NOQU = 
        NOAC = 
        MPUT = 
        MKUP = 
        MKDW = 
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
    class ISO20022.Seev034002.CorporateActionOption242 {
        + SlctnDealrFeeInd  : String
        + StsCshAmt  : ISO20022.Seev034002.RestrictedFINActiveCurrencyAndAmount
        + StsQty  : ISO20022.Seev034002.Quantity54Choice
        + PrtctBal  : ISO20022.Seev034002.SignedQuantityFormat11
        + UinstdBal  : ISO20022.Seev034002.SignedQuantityFormat12
        + InstdBal  : ISO20022.Seev034002.SignedQuantityFormat12
        + TtlElgblBal  : ISO20022.Seev034002.SignedQuantityFormat12
        + FinInstrmId  : ISO20022.Seev034002.SecurityIdentification20
        + SfkpgPlc  : ISO20022.Seev034002.SafekeepingPlaceFormat47Choice
        + CshAcct  : ISO20022.Seev034002.CashAccountIdentification11Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + AcctOwnr  : ISO20022.Seev034002.PartyIdentification136Choice
        + OptnFeatrs  : ISO20022.Seev034002.OptionFeaturesFormat27Choice
        + OptnTp  : ISO20022.Seev034002.CorporateActionOption42Choice
        + OptnNb  : ISO20022.Seev034002.OptionNumber1Choice
    }
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.RestrictedFINActiveCurrencyAndAmount
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.Quantity54Choice
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.SignedQuantityFormat11
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.SignedQuantityFormat12
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.SignedQuantityFormat12
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.SignedQuantityFormat12
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.SecurityIdentification20
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.SafekeepingPlaceFormat47Choice
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.CashAccountIdentification11Choice
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.PartyIdentification136Choice
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.OptionFeaturesFormat27Choice
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.CorporateActionOption42Choice
    ISO20022.Seev034002.CorporateActionOption242 *-- ISO20022.Seev034002.OptionNumber1Choice
    class ISO20022.Seev034002.CorporateActionOption42Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.CorporateActionOption42Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.DocumentIdentification17 {
        + Id  : String
    }
    class ISO20022.Seev034002.DocumentIdentification34 {
        + DocNb  : ISO20022.Seev034002.DocumentNumber6Choice
        + Id  : ISO20022.Seev034002.DocumentIdentification4Choice
    }
    ISO20022.Seev034002.DocumentIdentification34 *-- ISO20022.Seev034002.DocumentNumber6Choice
    ISO20022.Seev034002.DocumentIdentification34 *-- ISO20022.Seev034002.DocumentIdentification4Choice
    class ISO20022.Seev034002.DocumentIdentification4Choice {
        + AcctOwnrDocId  : String
        + AcctSvcrDocId  : String
    }
    class ISO20022.Seev034002.DocumentNumber6Choice {
        + PrtryNb  : ISO20022.Seev034002.GenericIdentification86
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Seev034002.DocumentNumber6Choice *-- ISO20022.Seev034002.GenericIdentification86
    class ISO20022.Seev034002.FinancialInstrumentQuantity31Choice {
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev034002.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev034002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev034002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev034002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev034002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Seev034002.GenericIdentification47
    }
    ISO20022.Seev034002.GenericIdentification85 *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev034002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev034002.InstructionProcessingStatus58Choice {
        + PrtrySts  : ISO20022.Seev034002.ProprietaryStatusAndReason7
        + RcvdByIssrOrOfferr  : ISO20022.Seev034002.NoSpecifiedReason1
        + StgInstr  : ISO20022.Seev034002.NoSpecifiedReason1
        + DfltActn  : ISO20022.Seev034002.NoSpecifiedReason1
        + Rtrd  : ISO20022.Seev034002.ReturnedStatus1Choice
        + Pdg  : ISO20022.Seev034002.PendingStatus2
        + Rjctd  : ISO20022.Seev034002.RejectedStatus12
        + Fwdd  : ISO20022.Seev034002.NoSpecifiedReason1
        + AccptdForFrthrPrcg  : ISO20022.Seev034002.AcceptedStatus3
        + Canc  : ISO20022.Seev034002.CancelledStatus6
    }
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.ProprietaryStatusAndReason7
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.NoSpecifiedReason1
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.NoSpecifiedReason1
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.NoSpecifiedReason1
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.ReturnedStatus1Choice
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.PendingStatus2
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.RejectedStatus12
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.NoSpecifiedReason1
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.AcceptedStatus3
    ISO20022.Seev034002.InstructionProcessingStatus58Choice *-- ISO20022.Seev034002.CancelledStatus6
    class ISO20022.Seev034002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev034002.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev034002.OptionFeatures12Code {
        OPLF = 
    }
    class ISO20022.Seev034002.OptionFeaturesFormat27Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.OptionFeaturesFormat27Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.OptionNumber1Choice {
        + Cd  : String
        + Nb  : String
    }
    class ISO20022.Seev034002.OptionNumber1Code {
        UNSO = 
    }
    class ISO20022.Seev034002.OriginalAndCurrentQuantities4 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev034002.OtherIdentification2 {
        + Tp  : ISO20022.Seev034002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev034002.OtherIdentification2 *-- ISO20022.Seev034002.IdentificationSource4Choice
    class ISO20022.Seev034002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Seev034002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Seev034002.PartyIdentification136Choice *-- ISO20022.Seev034002.GenericIdentification84
    class ISO20022.Seev034002.PendingReason27Code {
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
    class ISO20022.Seev034002.PendingReason72Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.PendingReason72Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.PendingStatus2 {
        + PdgRsn  : ISO20022.Seev034002.PendingStatus76Choice
        + PdgQty  : ISO20022.Seev034002.Quantity54Choice
    }
    ISO20022.Seev034002.PendingStatus2 *-- ISO20022.Seev034002.PendingStatus76Choice
    ISO20022.Seev034002.PendingStatus2 *-- ISO20022.Seev034002.Quantity54Choice
    class ISO20022.Seev034002.PendingStatus76Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034002.PendingStatusReason31~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034002.PendingStatus76Choice *-- ISO20022.Seev034002.PendingStatusReason31
    class ISO20022.Seev034002.PendingStatusReason31 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034002.PendingReason72Choice
    }
    ISO20022.Seev034002.PendingStatusReason31 *-- ISO20022.Seev034002.PendingReason72Choice
    class ISO20022.Seev034002.ProprietaryQuantity8 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev034002.ProprietaryQuantity9 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev034002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Seev034002.GenericIdentification47
    }
    ISO20022.Seev034002.ProprietaryReason5 *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Seev034002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Seev034002.GenericIdentification47
    }
    ISO20022.Seev034002.ProprietaryStatusAndReason7 *-- ISO20022.Seev034002.ProprietaryReason5
    ISO20022.Seev034002.ProprietaryStatusAndReason7 *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.ProtectInstruction6 {
        + UcvrdPrtctQty  : ISO20022.Seev034002.FinancialInstrumentQuantity31Choice
        + PrtctDt  : DateTime
        + PrtctSfkpgAcct  : String
        + TxId  : String
        + PrtctTxSts  : String
        + TxTp  : String
    }
    ISO20022.Seev034002.ProtectInstruction6 *-- ISO20022.Seev034002.FinancialInstrumentQuantity31Choice
    class ISO20022.Seev034002.ProtectInstructionStatus3Code {
        EXPI = 
        COVR = 
        OPEN = 
    }
    class ISO20022.Seev034002.ProtectTransactionType2Code {
        COVR = 
        COVP = 
        PROT = 
    }
    class ISO20022.Seev034002.Quantity48Choice {
        + PrtryQty  : ISO20022.Seev034002.ProprietaryQuantity8
        + Qty  : ISO20022.Seev034002.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev034002.Quantity48Choice *-- ISO20022.Seev034002.ProprietaryQuantity8
    ISO20022.Seev034002.Quantity48Choice *-- ISO20022.Seev034002.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev034002.Quantity53Choice {
        + PrtryQty  : ISO20022.Seev034002.ProprietaryQuantity9
        + Qty  : ISO20022.Seev034002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Seev034002.Quantity53Choice *-- ISO20022.Seev034002.ProprietaryQuantity9
    ISO20022.Seev034002.Quantity53Choice *-- ISO20022.Seev034002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev034002.Quantity54Choice {
        + OrgnlAndCurFace  : ISO20022.Seev034002.OriginalAndCurrentQuantities4
        + Qty  : ISO20022.Seev034002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Seev034002.Quantity54Choice *-- ISO20022.Seev034002.OriginalAndCurrentQuantities4
    ISO20022.Seev034002.Quantity54Choice *-- ISO20022.Seev034002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev034002.RejectedReason63Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.RejectedReason63Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.RejectedStatus12 {
        + RjctdRsn  : ISO20022.Seev034002.RejectedStatus61Choice
        + RjctdQty  : ISO20022.Seev034002.Quantity54Choice
    }
    ISO20022.Seev034002.RejectedStatus12 *-- ISO20022.Seev034002.RejectedStatus61Choice
    ISO20022.Seev034002.RejectedStatus12 *-- ISO20022.Seev034002.Quantity54Choice
    class ISO20022.Seev034002.RejectedStatus61Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034002.RejectedStatusReason60~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034002.RejectedStatus61Choice *-- ISO20022.Seev034002.RejectedStatusReason60
    class ISO20022.Seev034002.RejectedStatusReason60 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034002.RejectedReason63Choice
    }
    ISO20022.Seev034002.RejectedStatusReason60 *-- ISO20022.Seev034002.RejectedReason63Choice
    class ISO20022.Seev034002.RejectionReason85Code {
        IPED = 
        REJA = 
        IPAW = 
        TRTI = 
        PROT = 
        PRON = 
        PROI = 
        DUPL = 
        CTCT = 
        BSTR = 
        ISOL = 
        MTAX = 
        NTAX = 
        ITAX = 
        SHAR = 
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
    class ISO20022.Seev034002.RestrictedFINActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev034002.ReturnedReason1Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev034002.ReturnedReason1Choice *-- ISO20022.Seev034002.GenericIdentification47
    class ISO20022.Seev034002.ReturnedStatus1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034002.ReturnedStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034002.ReturnedStatus1Choice *-- ISO20022.Seev034002.ReturnedStatusReason1
    class ISO20022.Seev034002.ReturnedStatus1Code {
        PROR = 
        NARR = 
    }
    class ISO20022.Seev034002.ReturnedStatusReason1 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034002.ReturnedReason1Choice
    }
    ISO20022.Seev034002.ReturnedStatusReason1 *-- ISO20022.Seev034002.ReturnedReason1Choice
    class ISO20022.Seev034002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev034002.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev034002.SafekeepingPlaceFormat47Choice {
        + Prtry  : ISO20022.Seev034002.GenericIdentification85
        + TpAndId  : ISO20022.Seev034002.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev034002.SafekeepingPlaceTypeAndText9
    }
    ISO20022.Seev034002.SafekeepingPlaceFormat47Choice *-- ISO20022.Seev034002.GenericIdentification85
    ISO20022.Seev034002.SafekeepingPlaceFormat47Choice *-- ISO20022.Seev034002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev034002.SafekeepingPlaceFormat47Choice *-- ISO20022.Seev034002.SafekeepingPlaceTypeAndText9
    class ISO20022.Seev034002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev034002.SafekeepingPlaceTypeAndText9 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev034002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev034002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Seev034002.SecurityIdentification20 *-- ISO20022.Seev034002.OtherIdentification2
    class ISO20022.Seev034002.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev034002.SignedQuantityFormat11 {
        + QtyChc  : ISO20022.Seev034002.Quantity48Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev034002.SignedQuantityFormat11 *-- ISO20022.Seev034002.Quantity48Choice
    class ISO20022.Seev034002.SignedQuantityFormat12 {
        + QtyChc  : ISO20022.Seev034002.Quantity53Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev034002.SignedQuantityFormat12 *-- ISO20022.Seev034002.Quantity53Choice
    class ISO20022.Seev034002.SupplementaryData1 {
        + Envlp  : ISO20022.Seev034002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev034002.SupplementaryData1 *-- ISO20022.Seev034002.SupplementaryDataEnvelope1
    class ISO20022.Seev034002.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Seev034002.AcceptedReason15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.AcceptedStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034002.AcceptedStatusReason14>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034002.AcceptedStatus3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AccptdRsn|ISO20022.Seev034002.AcceptedStatus13Choice||XmlElement()||
|+|AccptdQty|ISO20022.Seev034002.Quantity54Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AccptdRsn),validElement(AccptdQty))|

---

## Value ISO20022.Seev034002.AcceptedStatusReason14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034002.AcceptedReason15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev034002.AcknowledgementReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||NSTP|Int32||XmlEnum("""NSTP""")||

---

## Value ISO20022.Seev034002.BlockChainAddressWallet11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev034002.CancelledReason13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.CancelledStatus17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034002.CancelledStatusReason17>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034002.CancelledStatus6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlRsn|ISO20022.Seev034002.CancelledStatus17Choice||XmlElement()||
|+|CancQty|ISO20022.Seev034002.Quantity54Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlRsn),validElement(CancQty))|

---

## Value ISO20022.Seev034002.CancelledStatusReason17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034002.CancelledReason13Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev034002.CancelledStatusReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev034002.CashAccountIdentification11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|BlckChainCshWllt|ISO20022.Seev034002.BlockChainAddressWallet11||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,34}"""),validElement(BlckChainCshWllt),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,BlckChainCshWllt,IBAN))|

---

## Value ISO20022.Seev034002.CorporateActionEventType118Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev034002.CorporateActionEventType40Code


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

## Value ISO20022.Seev034002.CorporateActionGeneralInformation188


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTp|ISO20022.Seev034002.CorporateActionEventType118Choice||XmlElement()||
|+|ClssActnNb|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp),validPattern("""ClssActnNb""",ClssActnNb,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""OffclCorpActnEvtId""",OffclCorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Entity ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev034002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev034002.CorporateActionNarrative19||XmlElement()||
|#|PrtctInstr|ISO20022.Seev034002.ProtectInstruction6||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev034002.CorporateActionOption242||XmlElement()||
|#|InstrPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev034002.InstructionProcessingStatus58Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev034002.CorporateActionGeneralInformation188||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev034002.DocumentIdentification34>||XmlElement()||
|#|InstrId|ISO20022.Seev034002.DocumentIdentification17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrPrcgSts""",InstrPrcgSts),validList("""InstrPrcgSts""",InstrPrcgSts),validElement(InstrPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId))|

---

## Value ISO20022.Seev034002.CorporateActionNarrative19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctNrrtv|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PtyCtctNrrtv""",PtyCtctNrrtv,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validPattern("""AddtlTxt""",AddtlTxt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""))|

---

## Enum ISO20022.Seev034002.CorporateActionOption17Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOBD|Int32||XmlEnum("""BOBD""")||
||PRUN|Int32||XmlEnum("""PRUN""")||
||TAXI|Int32||XmlEnum("""TAXI""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||QINV|Int32||XmlEnum("""QINV""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||MKUP|Int32||XmlEnum("""MKUP""")||
||MKDW|Int32||XmlEnum("""MKDW""")||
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

## Value ISO20022.Seev034002.CorporateActionOption242


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SlctnDealrFeeInd|String||XmlElement()||
|+|StsCshAmt|ISO20022.Seev034002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|StsQty|ISO20022.Seev034002.Quantity54Choice||XmlElement()||
|+|PrtctBal|ISO20022.Seev034002.SignedQuantityFormat11||XmlElement()||
|+|UinstdBal|ISO20022.Seev034002.SignedQuantityFormat12||XmlElement()||
|+|InstdBal|ISO20022.Seev034002.SignedQuantityFormat12||XmlElement()||
|+|TtlElgblBal|ISO20022.Seev034002.SignedQuantityFormat12||XmlElement()||
|+|FinInstrmId|ISO20022.Seev034002.SecurityIdentification20||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev034002.SafekeepingPlaceFormat47Choice||XmlElement()||
|+|CshAcct|ISO20022.Seev034002.CashAccountIdentification11Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AcctOwnr|ISO20022.Seev034002.PartyIdentification136Choice||XmlElement()||
|+|OptnFeatrs|ISO20022.Seev034002.OptionFeaturesFormat27Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev034002.CorporateActionOption42Choice||XmlElement()||
|+|OptnNb|ISO20022.Seev034002.OptionNumber1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsCshAmt),validElement(StsQty),validElement(PrtctBal),validElement(UinstdBal),validElement(InstdBal),validElement(TtlElgblBal),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(CshAcct),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35)"""),validElement(AcctOwnr),validElement(OptnFeatrs),validElement(OptnTp),validElement(OptnNb))|

---

## Value ISO20022.Seev034002.CorporateActionOption42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev034002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrStsAdvc|ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrStsAdvc))|

---

## Value ISO20022.Seev034002.DocumentIdentification17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev034002.DocumentIdentification34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DocNb|ISO20022.Seev034002.DocumentNumber6Choice||XmlElement()||
|+|Id|ISO20022.Seev034002.DocumentIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DocNb),validElement(Id))|

---

## Value ISO20022.Seev034002.DocumentIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctOwnrDocId|String||XmlElement()||
|+|AcctSvcrDocId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AcctOwnrDocId""",AcctOwnrDocId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrDocId""",AcctSvcrDocId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validChoice(AcctOwnrDocId,AcctSvcrDocId))|

---

## Value ISO20022.Seev034002.DocumentNumber6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Seev034002.GenericIdentification86||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4)\.[0-9]{3)\.[0-9]{3)\.[0-9]{2)"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3)"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Seev034002.FinancialInstrumentQuantity31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(FaceAmt,Unit))|

---

## Value ISO20022.Seev034002.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev034002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev034002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev034002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev034002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Seev034002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev034002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.InstructionProcessingStatus58Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Seev034002.ProprietaryStatusAndReason7||XmlElement()||
|+|RcvdByIssrOrOfferr|ISO20022.Seev034002.NoSpecifiedReason1||XmlElement()||
|+|StgInstr|ISO20022.Seev034002.NoSpecifiedReason1||XmlElement()||
|+|DfltActn|ISO20022.Seev034002.NoSpecifiedReason1||XmlElement()||
|+|Rtrd|ISO20022.Seev034002.ReturnedStatus1Choice||XmlElement()||
|+|Pdg|ISO20022.Seev034002.PendingStatus2||XmlElement()||
|+|Rjctd|ISO20022.Seev034002.RejectedStatus12||XmlElement()||
|+|Fwdd|ISO20022.Seev034002.NoSpecifiedReason1||XmlElement()||
|+|AccptdForFrthrPrcg|ISO20022.Seev034002.AcceptedStatus3||XmlElement()||
|+|Canc|ISO20022.Seev034002.CancelledStatus6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(RcvdByIssrOrOfferr),validElement(StgInstr),validElement(DfltActn),validElement(Rtrd),validElement(Pdg),validElement(Rjctd),validElement(Fwdd),validElement(AccptdForFrthrPrcg),validElement(Canc),validChoice(PrtrySts,RcvdByIssrOrOfferr,StgInstr,DfltActn,Rtrd,Pdg,Rjctd,Fwdd,AccptdForFrthrPrcg,Canc))|

---

## Enum ISO20022.Seev034002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev034002.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev034002.OptionFeatures12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPLF|Int32||XmlEnum("""OPLF""")||

---

## Value ISO20022.Seev034002.OptionFeaturesFormat27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.OptionNumber1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nb""",Nb,"""[0-9]{3)"""),validChoice(Cd,Nb))|

---

## Enum ISO20022.Seev034002.OptionNumber1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNSO|Int32||XmlEnum("""UNSO""")||

---

## Value ISO20022.Seev034002.OriginalAndCurrentQuantities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev034002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev034002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Seev034002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev034002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Seev034002.PendingReason27Code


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

## Value ISO20022.Seev034002.PendingReason72Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.PendingStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgRsn|ISO20022.Seev034002.PendingStatus76Choice||XmlElement()||
|+|PdgQty|ISO20022.Seev034002.Quantity54Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PdgRsn),validElement(PdgQty))|

---

## Value ISO20022.Seev034002.PendingStatus76Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034002.PendingStatusReason31>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034002.PendingStatusReason31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034002.PendingReason72Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Value ISO20022.Seev034002.ProprietaryQuantity8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev034002.ProprietaryQuantity9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev034002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Rsn))|

---

## Value ISO20022.Seev034002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Seev034002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Seev034002.ProtectInstruction6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UcvrdPrtctQty|ISO20022.Seev034002.FinancialInstrumentQuantity31Choice||XmlElement()||
|+|PrtctDt|DateTime||XmlElement()||
|+|PrtctSfkpgAcct|String||XmlElement()||
|+|TxId|String||XmlElement()||
|+|PrtctTxSts|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UcvrdPrtctQty),validPattern("""PrtctSfkpgAcct""",PrtctSfkpgAcct,"""([^/]+/)+([^/]+)\|([^/]*)"""))|

---

## Enum ISO20022.Seev034002.ProtectInstructionStatus3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXPI|Int32||XmlEnum("""EXPI""")||
||COVR|Int32||XmlEnum("""COVR""")||
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Seev034002.ProtectTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COVR|Int32||XmlEnum("""COVR""")||
||COVP|Int32||XmlEnum("""COVP""")||
||PROT|Int32||XmlEnum("""PROT""")||

---

## Value ISO20022.Seev034002.Quantity48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev034002.ProprietaryQuantity8||XmlElement()||
|+|Qty|ISO20022.Seev034002.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev034002.Quantity53Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev034002.ProprietaryQuantity9||XmlElement()||
|+|Qty|ISO20022.Seev034002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev034002.Quantity54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Seev034002.OriginalAndCurrentQuantities4||XmlElement()||
|+|Qty|ISO20022.Seev034002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Seev034002.RejectedReason63Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.RejectedStatus12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdRsn|ISO20022.Seev034002.RejectedStatus61Choice||XmlElement()||
|+|RjctdQty|ISO20022.Seev034002.Quantity54Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdRsn),validElement(RjctdQty))|

---

## Value ISO20022.Seev034002.RejectedStatus61Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034002.RejectedStatusReason60>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034002.RejectedStatusReason60


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034002.RejectedReason63Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev034002.RejectionReason85Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IPED|Int32||XmlEnum("""IPED""")||
||REJA|Int32||XmlEnum("""REJA""")||
||IPAW|Int32||XmlEnum("""IPAW""")||
||TRTI|Int32||XmlEnum("""TRTI""")||
||PROT|Int32||XmlEnum("""PROT""")||
||PRON|Int32||XmlEnum("""PRON""")||
||PROI|Int32||XmlEnum("""PROI""")||
||DUPL|Int32||XmlEnum("""DUPL""")||
||CTCT|Int32||XmlEnum("""CTCT""")||
||BSTR|Int32||XmlEnum("""BSTR""")||
||ISOL|Int32||XmlEnum("""ISOL""")||
||MTAX|Int32||XmlEnum("""MTAX""")||
||NTAX|Int32||XmlEnum("""NTAX""")||
||ITAX|Int32||XmlEnum("""ITAX""")||
||SHAR|Int32||XmlEnum("""SHAR""")||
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

## Value ISO20022.Seev034002.RestrictedFINActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Seev034002.ReturnedReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034002.ReturnedStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034002.ReturnedStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Seev034002.ReturnedStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROR|Int32||XmlEnum("""PROR""")||
||NARR|Int32||XmlEnum("""NARR""")||

---

## Value ISO20022.Seev034002.ReturnedStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034002.ReturnedReason1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev034002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev034002.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev034002.SafekeepingPlaceFormat47Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Seev034002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev034002.SafekeepingPlaceTypeAndText9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev034002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev034002.SafekeepingPlaceTypeAndText9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev034002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev034002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Seev034002.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev034002.SignedQuantityFormat11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev034002.Quantity48Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev034002.SignedQuantityFormat12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev034002.Quantity53Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev034002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev034002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev034002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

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

