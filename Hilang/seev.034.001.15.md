# seev.034.001.15
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev034001.AcceptedReason10Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.AcceptedReason10Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.AcceptedStatus2 {
        + AccptdRsn  : ISO20022.Seev034001.AcceptedStatus8Choice
        + AccptdQty  : ISO20022.Seev034001.Quantity51Choice
    }
    ISO20022.Seev034001.AcceptedStatus2 *-- ISO20022.Seev034001.AcceptedStatus8Choice
    ISO20022.Seev034001.AcceptedStatus2 *-- ISO20022.Seev034001.Quantity51Choice
    class ISO20022.Seev034001.AcceptedStatus8Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034001.AcceptedStatusReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034001.AcceptedStatus8Choice *-- ISO20022.Seev034001.AcceptedStatusReason9
    class ISO20022.Seev034001.AcceptedStatusReason9 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034001.AcceptedReason10Choice
    }
    ISO20022.Seev034001.AcceptedStatusReason9 *-- ISO20022.Seev034001.AcceptedReason10Choice
    class ISO20022.Seev034001.AcknowledgementReason7Code {
        OTHR = 
        NSTP = 
    }
    class ISO20022.Seev034001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev034001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Seev034001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Seev034001.BlockChainAddressWallet3 *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.CancelledReason8Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.CancelledReason8Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.CancelledStatus12Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034001.CancelledStatusReason11~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034001.CancelledStatus12Choice *-- ISO20022.Seev034001.CancelledStatusReason11
    class ISO20022.Seev034001.CancelledStatus5 {
        + CxlRsn  : ISO20022.Seev034001.CancelledStatus12Choice
        + CancQty  : ISO20022.Seev034001.Quantity51Choice
    }
    ISO20022.Seev034001.CancelledStatus5 *-- ISO20022.Seev034001.CancelledStatus12Choice
    ISO20022.Seev034001.CancelledStatus5 *-- ISO20022.Seev034001.Quantity51Choice
    class ISO20022.Seev034001.CancelledStatusReason11 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034001.CancelledReason8Choice
    }
    ISO20022.Seev034001.CancelledStatusReason11 *-- ISO20022.Seev034001.CancelledReason8Choice
    class ISO20022.Seev034001.CancelledStatusReason6Code {
        OTHR = 
        CSUB = 
        CANS = 
        CANO = 
        CANI = 
    }
    class ISO20022.Seev034001.CashAccountIdentification9Choice {
        + Prtry  : String
        + BlckChainCshWllt  : ISO20022.Seev034001.BlockChainAddressWallet3
        + IBAN  : String
    }
    ISO20022.Seev034001.CashAccountIdentification9Choice *-- ISO20022.Seev034001.BlockChainAddressWallet3
    class ISO20022.Seev034001.CorporateActionEventType112Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.CorporateActionEventType112Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.CorporateActionEventType40Code {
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
    class ISO20022.Seev034001.CorporateActionGeneralInformation182 {
        + EvtTp  : ISO20022.Seev034001.CorporateActionEventType112Choice
        + ClssActnNb  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev034001.CorporateActionGeneralInformation182 *-- ISO20022.Seev034001.CorporateActionEventType112Choice
    class ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev034001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev034001.CorporateActionNarrative10
        # PrtctInstr  : ISO20022.Seev034001.ProtectInstruction2
        # CorpActnInstr  : ISO20022.Seev034001.CorporateActionOption238
        # InstrPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev034001.InstructionProcessingStatus55Choice~
        # CorpActnGnlInf  : ISO20022.Seev034001.CorporateActionGeneralInformation182
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev034001.DocumentIdentification33~
        # InstrId  : ISO20022.Seev034001.DocumentIdentification9
    }
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.SupplementaryData1
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.CorporateActionNarrative10
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.ProtectInstruction2
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.CorporateActionOption238
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.InstructionProcessingStatus55Choice
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.CorporateActionGeneralInformation182
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.DocumentIdentification33
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.DocumentIdentification9
    class ISO20022.Seev034001.CorporateActionNarrative10 {
        + PtyCtctNrrtv  : global::System.Collections.Generic.List~String~
        + AddtlTxt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Seev034001.CorporateActionOption17Code {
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
    class ISO20022.Seev034001.CorporateActionOption238 {
        + SlctnDealrFeeInd  : String
        + StsCshAmt  : ISO20022.Seev034001.ActiveCurrencyAndAmount
        + StsQty  : ISO20022.Seev034001.Quantity51Choice
        + PrtctBal  : ISO20022.Seev034001.SignedQuantityFormat11
        + UinstdBal  : ISO20022.Seev034001.SignedQuantityFormat11
        + InstdBal  : ISO20022.Seev034001.SignedQuantityFormat11
        + TtlElgblBal  : ISO20022.Seev034001.SignedQuantityFormat11
        + FinInstrmId  : ISO20022.Seev034001.SecurityIdentification19
        + SfkpgPlc  : ISO20022.Seev034001.SafekeepingPlaceFormat42Choice
        + CshAcct  : ISO20022.Seev034001.CashAccountIdentification9Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + AcctOwnr  : ISO20022.Seev034001.PartyIdentification127Choice
        + OptnFeatrs  : ISO20022.Seev034001.OptionFeaturesFormat25Choice
        + OptnTp  : ISO20022.Seev034001.CorporateActionOption41Choice
        + OptnNb  : ISO20022.Seev034001.OptionNumber1Choice
    }
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.ActiveCurrencyAndAmount
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.Quantity51Choice
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.SignedQuantityFormat11
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.SignedQuantityFormat11
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.SignedQuantityFormat11
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.SignedQuantityFormat11
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.SecurityIdentification19
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.SafekeepingPlaceFormat42Choice
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.CashAccountIdentification9Choice
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.PartyIdentification127Choice
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.OptionFeaturesFormat25Choice
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.CorporateActionOption41Choice
    ISO20022.Seev034001.CorporateActionOption238 *-- ISO20022.Seev034001.OptionNumber1Choice
    class ISO20022.Seev034001.CorporateActionOption41Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.CorporateActionOption41Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.DocumentIdentification33 {
        + DocNb  : ISO20022.Seev034001.DocumentNumber5Choice
        + Id  : ISO20022.Seev034001.DocumentIdentification3Choice
    }
    ISO20022.Seev034001.DocumentIdentification33 *-- ISO20022.Seev034001.DocumentNumber5Choice
    ISO20022.Seev034001.DocumentIdentification33 *-- ISO20022.Seev034001.DocumentIdentification3Choice
    class ISO20022.Seev034001.DocumentIdentification3Choice {
        + AcctOwnrDocId  : String
        + AcctSvcrDocId  : String
    }
    class ISO20022.Seev034001.DocumentIdentification9 {
        + Id  : String
    }
    class ISO20022.Seev034001.DocumentNumber5Choice {
        + PrtryNb  : ISO20022.Seev034001.GenericIdentification36
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Seev034001.DocumentNumber5Choice *-- ISO20022.Seev034001.GenericIdentification36
    class ISO20022.Seev034001.FinancialInstrumentQuantity18Choice {
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev034001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev034001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev034001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev034001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev034001.GenericIdentification30
    }
    ISO20022.Seev034001.GenericIdentification78 *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev034001.InstructionProcessingStatus55Choice {
        + PrtrySts  : ISO20022.Seev034001.ProprietaryStatusAndReason6
        + RcvdByIssrOrOfferr  : ISO20022.Seev034001.NoSpecifiedReason1
        + StgInstr  : ISO20022.Seev034001.NoSpecifiedReason1
        + DfltActn  : ISO20022.Seev034001.NoSpecifiedReason1
        + Rtrd  : ISO20022.Seev034001.ReturnedStatus2Choice
        + Pdg  : ISO20022.Seev034001.PendingStatus1
        + Rjctd  : ISO20022.Seev034001.RejectedStatus11
        + Fwdd  : ISO20022.Seev034001.NoSpecifiedReason1
        + AccptdForFrthrPrcg  : ISO20022.Seev034001.AcceptedStatus2
        + Canc  : ISO20022.Seev034001.CancelledStatus5
    }
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.ProprietaryStatusAndReason6
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.NoSpecifiedReason1
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.NoSpecifiedReason1
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.NoSpecifiedReason1
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.ReturnedStatus2Choice
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.PendingStatus1
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.RejectedStatus11
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.NoSpecifiedReason1
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.AcceptedStatus2
    ISO20022.Seev034001.InstructionProcessingStatus55Choice *-- ISO20022.Seev034001.CancelledStatus5
    class ISO20022.Seev034001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev034001.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev034001.OptionFeatures12Code {
        OPLF = 
    }
    class ISO20022.Seev034001.OptionFeaturesFormat25Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.OptionFeaturesFormat25Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.OptionNumber1Choice {
        + Cd  : String
        + Nb  : String
    }
    class ISO20022.Seev034001.OptionNumber1Code {
        UNSO = 
    }
    class ISO20022.Seev034001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev034001.OtherIdentification1 {
        + Tp  : ISO20022.Seev034001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev034001.OtherIdentification1 *-- ISO20022.Seev034001.IdentificationSource3Choice
    class ISO20022.Seev034001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Seev034001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev034001.PartyIdentification127Choice *-- ISO20022.Seev034001.GenericIdentification36
    class ISO20022.Seev034001.PendingReason27Code {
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
    class ISO20022.Seev034001.PendingReason66Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.PendingReason66Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.PendingStatus1 {
        + PdgRsn  : ISO20022.Seev034001.PendingStatus71Choice
        + PdgQty  : ISO20022.Seev034001.Quantity51Choice
    }
    ISO20022.Seev034001.PendingStatus1 *-- ISO20022.Seev034001.PendingStatus71Choice
    ISO20022.Seev034001.PendingStatus1 *-- ISO20022.Seev034001.Quantity51Choice
    class ISO20022.Seev034001.PendingStatus71Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034001.PendingStatusReason27~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034001.PendingStatus71Choice *-- ISO20022.Seev034001.PendingStatusReason27
    class ISO20022.Seev034001.PendingStatusReason27 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034001.PendingReason66Choice
    }
    ISO20022.Seev034001.PendingStatusReason27 *-- ISO20022.Seev034001.PendingReason66Choice
    class ISO20022.Seev034001.ProprietaryQuantity8 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev034001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Seev034001.GenericIdentification30
    }
    ISO20022.Seev034001.ProprietaryReason4 *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Seev034001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Seev034001.GenericIdentification30
    }
    ISO20022.Seev034001.ProprietaryStatusAndReason6 *-- ISO20022.Seev034001.ProprietaryReason4
    ISO20022.Seev034001.ProprietaryStatusAndReason6 *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.ProtectInstruction2 {
        + UcvrdPrtctQty  : ISO20022.Seev034001.FinancialInstrumentQuantity18Choice
        + PrtctDt  : DateTime
        + PrtctSfkpgAcct  : String
        + TxId  : String
        + PrtctTxSts  : String
        + TxTp  : String
    }
    ISO20022.Seev034001.ProtectInstruction2 *-- ISO20022.Seev034001.FinancialInstrumentQuantity18Choice
    class ISO20022.Seev034001.ProtectInstructionStatus3Code {
        EXPI = 
        COVR = 
        OPEN = 
    }
    class ISO20022.Seev034001.ProtectTransactionType2Code {
        COVR = 
        COVP = 
        PROT = 
    }
    class ISO20022.Seev034001.Quantity48Choice {
        + PrtryQty  : ISO20022.Seev034001.ProprietaryQuantity8
        + Qty  : ISO20022.Seev034001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev034001.Quantity48Choice *-- ISO20022.Seev034001.ProprietaryQuantity8
    ISO20022.Seev034001.Quantity48Choice *-- ISO20022.Seev034001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev034001.Quantity51Choice {
        + OrgnlAndCurFace  : ISO20022.Seev034001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Seev034001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev034001.Quantity51Choice *-- ISO20022.Seev034001.OriginalAndCurrentQuantities1
    ISO20022.Seev034001.Quantity51Choice *-- ISO20022.Seev034001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev034001.RejectedReason60Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.RejectedReason60Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.RejectedStatus11 {
        + RjctdRsn  : ISO20022.Seev034001.RejectedStatus56Choice
        + RjctdQty  : ISO20022.Seev034001.Quantity51Choice
    }
    ISO20022.Seev034001.RejectedStatus11 *-- ISO20022.Seev034001.RejectedStatus56Choice
    ISO20022.Seev034001.RejectedStatus11 *-- ISO20022.Seev034001.Quantity51Choice
    class ISO20022.Seev034001.RejectedStatus56Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034001.RejectedStatusReason56~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034001.RejectedStatus56Choice *-- ISO20022.Seev034001.RejectedStatusReason56
    class ISO20022.Seev034001.RejectedStatusReason56 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034001.RejectedReason60Choice
    }
    ISO20022.Seev034001.RejectedStatusReason56 *-- ISO20022.Seev034001.RejectedReason60Choice
    class ISO20022.Seev034001.RejectionReason85Code {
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
    class ISO20022.Seev034001.ReturnedReason2Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev034001.ReturnedReason2Choice *-- ISO20022.Seev034001.GenericIdentification30
    class ISO20022.Seev034001.ReturnedStatus1Code {
        PROR = 
        NARR = 
    }
    class ISO20022.Seev034001.ReturnedStatus2Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev034001.ReturnedStatusReason2~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev034001.ReturnedStatus2Choice *-- ISO20022.Seev034001.ReturnedStatusReason2
    class ISO20022.Seev034001.ReturnedStatusReason2 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev034001.ReturnedReason2Choice
    }
    ISO20022.Seev034001.ReturnedStatusReason2 *-- ISO20022.Seev034001.ReturnedReason2Choice
    class ISO20022.Seev034001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev034001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev034001.SafekeepingPlaceFormat42Choice {
        + Prtry  : ISO20022.Seev034001.GenericIdentification78
        + TpAndId  : ISO20022.Seev034001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev034001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Seev034001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev034001.GenericIdentification78
    ISO20022.Seev034001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev034001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev034001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev034001.SafekeepingPlaceTypeAndText6
    class ISO20022.Seev034001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev034001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev034001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev034001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev034001.SecurityIdentification19 *-- ISO20022.Seev034001.OtherIdentification1
    class ISO20022.Seev034001.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev034001.SignedQuantityFormat11 {
        + QtyChc  : ISO20022.Seev034001.Quantity48Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev034001.SignedQuantityFormat11 *-- ISO20022.Seev034001.Quantity48Choice
    class ISO20022.Seev034001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev034001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev034001.SupplementaryData1 *-- ISO20022.Seev034001.SupplementaryDataEnvelope1
    class ISO20022.Seev034001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Seev034001.AcceptedReason10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034001.AcceptedStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AccptdRsn|ISO20022.Seev034001.AcceptedStatus8Choice||XmlElement()||
|+|AccptdQty|ISO20022.Seev034001.Quantity51Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AccptdRsn),validElement(AccptdQty))|

---

## Value ISO20022.Seev034001.AcceptedStatus8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034001.AcceptedStatusReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034001.AcceptedStatusReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034001.AcceptedReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev034001.AcknowledgementReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||NSTP|Int32||XmlEnum("""NSTP""")||

---

## Value ISO20022.Seev034001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev034001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev034001.CancelledReason8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034001.CancelledStatus12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034001.CancelledStatusReason11>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034001.CancelledStatus5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlRsn|ISO20022.Seev034001.CancelledStatus12Choice||XmlElement()||
|+|CancQty|ISO20022.Seev034001.Quantity51Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlRsn),validElement(CancQty))|

---

## Value ISO20022.Seev034001.CancelledStatusReason11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034001.CancelledReason8Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev034001.CancelledStatusReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CSUB|Int32||XmlEnum("""CSUB""")||
||CANS|Int32||XmlEnum("""CANS""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev034001.CashAccountIdentification9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|BlckChainCshWllt|ISO20022.Seev034001.BlockChainAddressWallet3||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlckChainCshWllt),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,BlckChainCshWllt,IBAN))|

---

## Value ISO20022.Seev034001.CorporateActionEventType112Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev034001.CorporateActionEventType40Code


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

## Value ISO20022.Seev034001.CorporateActionGeneralInformation182


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTp|ISO20022.Seev034001.CorporateActionEventType112Choice||XmlElement()||
|+|ClssActnNb|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp))|

---

## Entity ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev034001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev034001.CorporateActionNarrative10||XmlElement()||
|#|PrtctInstr|ISO20022.Seev034001.ProtectInstruction2||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev034001.CorporateActionOption238||XmlElement()||
|#|InstrPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev034001.InstructionProcessingStatus55Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev034001.CorporateActionGeneralInformation182||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev034001.DocumentIdentification33>||XmlElement()||
|#|InstrId|ISO20022.Seev034001.DocumentIdentification9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrPrcgSts""",InstrPrcgSts),validList("""InstrPrcgSts""",InstrPrcgSts),validElement(InstrPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId))|

---

## Value ISO20022.Seev034001.CorporateActionNarrative10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctNrrtv|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev034001.CorporateActionOption17Code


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

## Value ISO20022.Seev034001.CorporateActionOption238


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SlctnDealrFeeInd|String||XmlElement()||
|+|StsCshAmt|ISO20022.Seev034001.ActiveCurrencyAndAmount||XmlElement()||
|+|StsQty|ISO20022.Seev034001.Quantity51Choice||XmlElement()||
|+|PrtctBal|ISO20022.Seev034001.SignedQuantityFormat11||XmlElement()||
|+|UinstdBal|ISO20022.Seev034001.SignedQuantityFormat11||XmlElement()||
|+|InstdBal|ISO20022.Seev034001.SignedQuantityFormat11||XmlElement()||
|+|TtlElgblBal|ISO20022.Seev034001.SignedQuantityFormat11||XmlElement()||
|+|FinInstrmId|ISO20022.Seev034001.SecurityIdentification19||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev034001.SafekeepingPlaceFormat42Choice||XmlElement()||
|+|CshAcct|ISO20022.Seev034001.CashAccountIdentification9Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AcctOwnr|ISO20022.Seev034001.PartyIdentification127Choice||XmlElement()||
|+|OptnFeatrs|ISO20022.Seev034001.OptionFeaturesFormat25Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev034001.CorporateActionOption41Choice||XmlElement()||
|+|OptnNb|ISO20022.Seev034001.OptionNumber1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsCshAmt),validElement(StsQty),validElement(PrtctBal),validElement(UinstdBal),validElement(InstdBal),validElement(TtlElgblBal),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(CshAcct),validElement(AcctOwnr),validElement(OptnFeatrs),validElement(OptnTp),validElement(OptnNb))|

---

## Value ISO20022.Seev034001.CorporateActionOption41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev034001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrStsAdvc|ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrStsAdvc))|

---

## Value ISO20022.Seev034001.DocumentIdentification33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DocNb|ISO20022.Seev034001.DocumentNumber5Choice||XmlElement()||
|+|Id|ISO20022.Seev034001.DocumentIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DocNb),validElement(Id))|

---

## Value ISO20022.Seev034001.DocumentIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctOwnrDocId|String||XmlElement()||
|+|AcctSvcrDocId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AcctOwnrDocId,AcctSvcrDocId))|

---

## Value ISO20022.Seev034001.DocumentIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev034001.DocumentNumber5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Seev034001.GenericIdentification36||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4)\.[0-9]{3)\.[0-9]{3)\.[0-9]{2)"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3)"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Seev034001.FinancialInstrumentQuantity18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(FaceAmt,Unit))|

---

## Value ISO20022.Seev034001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev034001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev034001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev034001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev034001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034001.InstructionProcessingStatus55Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Seev034001.ProprietaryStatusAndReason6||XmlElement()||
|+|RcvdByIssrOrOfferr|ISO20022.Seev034001.NoSpecifiedReason1||XmlElement()||
|+|StgInstr|ISO20022.Seev034001.NoSpecifiedReason1||XmlElement()||
|+|DfltActn|ISO20022.Seev034001.NoSpecifiedReason1||XmlElement()||
|+|Rtrd|ISO20022.Seev034001.ReturnedStatus2Choice||XmlElement()||
|+|Pdg|ISO20022.Seev034001.PendingStatus1||XmlElement()||
|+|Rjctd|ISO20022.Seev034001.RejectedStatus11||XmlElement()||
|+|Fwdd|ISO20022.Seev034001.NoSpecifiedReason1||XmlElement()||
|+|AccptdForFrthrPrcg|ISO20022.Seev034001.AcceptedStatus2||XmlElement()||
|+|Canc|ISO20022.Seev034001.CancelledStatus5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(RcvdByIssrOrOfferr),validElement(StgInstr),validElement(DfltActn),validElement(Rtrd),validElement(Pdg),validElement(Rjctd),validElement(Fwdd),validElement(AccptdForFrthrPrcg),validElement(Canc),validChoice(PrtrySts,RcvdByIssrOrOfferr,StgInstr,DfltActn,Rtrd,Pdg,Rjctd,Fwdd,AccptdForFrthrPrcg,Canc))|

---

## Enum ISO20022.Seev034001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev034001.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev034001.OptionFeatures12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPLF|Int32||XmlEnum("""OPLF""")||

---

## Value ISO20022.Seev034001.OptionFeaturesFormat25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034001.OptionNumber1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nb""",Nb,"""[0-9]{3)"""),validChoice(Cd,Nb))|

---

## Enum ISO20022.Seev034001.OptionNumber1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNSO|Int32||XmlEnum("""UNSO""")||

---

## Value ISO20022.Seev034001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev034001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev034001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev034001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev034001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Seev034001.PendingReason27Code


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

## Value ISO20022.Seev034001.PendingReason66Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034001.PendingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgRsn|ISO20022.Seev034001.PendingStatus71Choice||XmlElement()||
|+|PdgQty|ISO20022.Seev034001.Quantity51Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PdgRsn),validElement(PdgQty))|

---

## Value ISO20022.Seev034001.PendingStatus71Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034001.PendingStatusReason27>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034001.PendingStatusReason27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034001.PendingReason66Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Value ISO20022.Seev034001.ProprietaryQuantity8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev034001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Seev034001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Seev034001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Seev034001.ProtectInstruction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UcvrdPrtctQty|ISO20022.Seev034001.FinancialInstrumentQuantity18Choice||XmlElement()||
|+|PrtctDt|DateTime||XmlElement()||
|+|PrtctSfkpgAcct|String||XmlElement()||
|+|TxId|String||XmlElement()||
|+|PrtctTxSts|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UcvrdPrtctQty))|

---

## Enum ISO20022.Seev034001.ProtectInstructionStatus3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXPI|Int32||XmlEnum("""EXPI""")||
||COVR|Int32||XmlEnum("""COVR""")||
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Seev034001.ProtectTransactionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COVR|Int32||XmlEnum("""COVR""")||
||COVP|Int32||XmlEnum("""COVP""")||
||PROT|Int32||XmlEnum("""PROT""")||

---

## Value ISO20022.Seev034001.Quantity48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev034001.ProprietaryQuantity8||XmlElement()||
|+|Qty|ISO20022.Seev034001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev034001.Quantity51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Seev034001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Seev034001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Seev034001.RejectedReason60Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev034001.RejectedStatus11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdRsn|ISO20022.Seev034001.RejectedStatus56Choice||XmlElement()||
|+|RjctdQty|ISO20022.Seev034001.Quantity51Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdRsn),validElement(RjctdQty))|

---

## Value ISO20022.Seev034001.RejectedStatus56Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034001.RejectedStatusReason56>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034001.RejectedStatusReason56


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034001.RejectedReason60Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev034001.RejectionReason85Code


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

## Value ISO20022.Seev034001.ReturnedReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev034001.ReturnedStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROR|Int32||XmlEnum("""PROR""")||
||NARR|Int32||XmlEnum("""NARR""")||

---

## Value ISO20022.Seev034001.ReturnedStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev034001.ReturnedStatusReason2>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev034001.ReturnedStatusReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev034001.ReturnedReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev034001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev034001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev034001.SafekeepingPlaceFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev034001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev034001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev034001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev034001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev034001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev034001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev034001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Seev034001.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev034001.SignedQuantityFormat11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev034001.Quantity48Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev034001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev034001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev034001.SupplementaryDataEnvelope1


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

