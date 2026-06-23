# seev.041.001.14
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev041001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev041001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Seev041001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Seev041001.BlockChainAddressWallet3 *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.CancelledReason9Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev041001.CancelledReason9Choice *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.CancelledStatus11Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev041001.CancelledStatusReason12~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev041001.CancelledStatus11Choice *-- ISO20022.Seev041001.CancelledStatusReason12
    class ISO20022.Seev041001.CancelledStatusReason12 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev041001.CancelledReason9Choice
    }
    ISO20022.Seev041001.CancelledStatusReason12 *-- ISO20022.Seev041001.CancelledReason9Choice
    class ISO20022.Seev041001.CancelledStatusReason5Code {
        OTHR = 
        CANI = 
    }
    class ISO20022.Seev041001.CashAccountIdentification9Choice {
        + Prtry  : String
        + BlckChainCshWllt  : ISO20022.Seev041001.BlockChainAddressWallet3
        + IBAN  : String
    }
    ISO20022.Seev041001.CashAccountIdentification9Choice *-- ISO20022.Seev041001.BlockChainAddressWallet3
    class ISO20022.Seev041001.CorporateActionEventType112Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev041001.CorporateActionEventType112Choice *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.CorporateActionEventType40Code {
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
    class ISO20022.Seev041001.CorporateActionGeneralInformation182 {
        + EvtTp  : ISO20022.Seev041001.CorporateActionEventType112Choice
        + ClssActnNb  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev041001.CorporateActionGeneralInformation182 *-- ISO20022.Seev041001.CorporateActionEventType112Choice
    class ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev041001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev041001.CorporateActionNarrative10
        # PrtctInstr  : ISO20022.Seev041001.ProtectInstruction4
        # CorpActnInstr  : ISO20022.Seev041001.CorporateActionOption239
        # InstrCxlReqSts  : global::System.Collections.Generic.List~ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice~
        # CorpActnGnlInf  : ISO20022.Seev041001.CorporateActionGeneralInformation182
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev041001.DocumentIdentification33~
        # InstrCxlReqId  : ISO20022.Seev041001.DocumentIdentification9
    }
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.SupplementaryData1
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.CorporateActionNarrative10
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.ProtectInstruction4
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.CorporateActionOption239
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.CorporateActionGeneralInformation182
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.DocumentIdentification33
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.DocumentIdentification9
    class ISO20022.Seev041001.CorporateActionNarrative10 {
        + PtyCtctNrrtv  : global::System.Collections.Generic.List~String~
        + AddtlTxt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Seev041001.CorporateActionOption17Code {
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
    class ISO20022.Seev041001.CorporateActionOption239 {
        + StsCshAmt  : ISO20022.Seev041001.ActiveCurrencyAndAmount
        + StsQty  : ISO20022.Seev041001.Quantity51Choice
        + PrtctBal  : ISO20022.Seev041001.SignedQuantityFormat11
        + UinstdBal  : ISO20022.Seev041001.SignedQuantityFormat11
        + InstdBal  : ISO20022.Seev041001.SignedQuantityFormat11
        + TtlElgblBal  : ISO20022.Seev041001.SignedQuantityFormat11
        + FinInstrmId  : ISO20022.Seev041001.SecurityIdentification19
        + SfkpgPlc  : ISO20022.Seev041001.SafekeepingPlaceFormat42Choice
        + CshAcct  : ISO20022.Seev041001.CashAccountIdentification9Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + AcctOwnr  : ISO20022.Seev041001.PartyIdentification127Choice
        + OptnFeatrs  : ISO20022.Seev041001.OptionFeaturesFormat25Choice
        + OptnTp  : ISO20022.Seev041001.CorporateActionOption41Choice
        + OptnNb  : ISO20022.Seev041001.OptionNumber1Choice
    }
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.ActiveCurrencyAndAmount
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.Quantity51Choice
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.SignedQuantityFormat11
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.SignedQuantityFormat11
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.SignedQuantityFormat11
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.SignedQuantityFormat11
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.SecurityIdentification19
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.SafekeepingPlaceFormat42Choice
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.CashAccountIdentification9Choice
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.PartyIdentification127Choice
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.OptionFeaturesFormat25Choice
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.CorporateActionOption41Choice
    ISO20022.Seev041001.CorporateActionOption239 *-- ISO20022.Seev041001.OptionNumber1Choice
    class ISO20022.Seev041001.CorporateActionOption41Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev041001.CorporateActionOption41Choice *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.DocumentIdentification33 {
        + DocNb  : ISO20022.Seev041001.DocumentNumber5Choice
        + Id  : ISO20022.Seev041001.DocumentIdentification3Choice
    }
    ISO20022.Seev041001.DocumentIdentification33 *-- ISO20022.Seev041001.DocumentNumber5Choice
    ISO20022.Seev041001.DocumentIdentification33 *-- ISO20022.Seev041001.DocumentIdentification3Choice
    class ISO20022.Seev041001.DocumentIdentification3Choice {
        + AcctOwnrDocId  : String
        + AcctSvcrDocId  : String
    }
    class ISO20022.Seev041001.DocumentIdentification9 {
        + Id  : String
    }
    class ISO20022.Seev041001.DocumentNumber5Choice {
        + PrtryNb  : ISO20022.Seev041001.GenericIdentification36
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Seev041001.DocumentNumber5Choice *-- ISO20022.Seev041001.GenericIdentification36
    class ISO20022.Seev041001.FinancialInstrumentQuantity18Choice {
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev041001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev041001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev041001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev041001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev041001.GenericIdentification30
    }
    ISO20022.Seev041001.GenericIdentification78 *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice {
        + PrtrySts  : ISO20022.Seev041001.ProprietaryStatusAndReason6
        + PdgCxl  : ISO20022.Seev041001.PendingCancellationStatus13Choice
        + Rjctd  : ISO20022.Seev041001.RejectedStatus53Choice
        + Accptd  : ISO20022.Seev041001.NoSpecifiedReason1
        + CxlCmpltd  : ISO20022.Seev041001.CancelledStatus11Choice
    }
    ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice *-- ISO20022.Seev041001.ProprietaryStatusAndReason6
    ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice *-- ISO20022.Seev041001.PendingCancellationStatus13Choice
    ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice *-- ISO20022.Seev041001.RejectedStatus53Choice
    ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice *-- ISO20022.Seev041001.NoSpecifiedReason1
    ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice *-- ISO20022.Seev041001.CancelledStatus11Choice
    class ISO20022.Seev041001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev041001.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev041001.OptionFeatures12Code {
        OPLF = 
    }
    class ISO20022.Seev041001.OptionFeaturesFormat25Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev041001.OptionFeaturesFormat25Choice *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.OptionNumber1Choice {
        + Cd  : String
        + Nb  : String
    }
    class ISO20022.Seev041001.OptionNumber1Code {
        UNSO = 
    }
    class ISO20022.Seev041001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev041001.OtherIdentification1 {
        + Tp  : ISO20022.Seev041001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev041001.OtherIdentification1 *-- ISO20022.Seev041001.IdentificationSource3Choice
    class ISO20022.Seev041001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Seev041001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev041001.PartyIdentification127Choice *-- ISO20022.Seev041001.GenericIdentification36
    class ISO20022.Seev041001.PendingCancellationReason5Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev041001.PendingCancellationReason5Choice *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.PendingCancellationReason5Code {
        OTHR = 
        LATE = 
        DQCS = 
        DQUA = 
        ADEA = 
    }
    class ISO20022.Seev041001.PendingCancellationStatus13Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev041001.PendingCancellationStatusReason7~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev041001.PendingCancellationStatus13Choice *-- ISO20022.Seev041001.PendingCancellationStatusReason7
    class ISO20022.Seev041001.PendingCancellationStatusReason7 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev041001.PendingCancellationReason5Choice
    }
    ISO20022.Seev041001.PendingCancellationStatusReason7 *-- ISO20022.Seev041001.PendingCancellationReason5Choice
    class ISO20022.Seev041001.ProprietaryQuantity8 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev041001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Seev041001.GenericIdentification30
    }
    ISO20022.Seev041001.ProprietaryReason4 *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Seev041001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Seev041001.GenericIdentification30
    }
    ISO20022.Seev041001.ProprietaryStatusAndReason6 *-- ISO20022.Seev041001.ProprietaryReason4
    ISO20022.Seev041001.ProprietaryStatusAndReason6 *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.ProtectInstruction4 {
        + UcvrdPrtctQty  : ISO20022.Seev041001.FinancialInstrumentQuantity18Choice
        + PrtctDt  : DateTime
        + TxId  : String
        + PrtctTxSts  : String
        + TxTp  : String
    }
    ISO20022.Seev041001.ProtectInstruction4 *-- ISO20022.Seev041001.FinancialInstrumentQuantity18Choice
    class ISO20022.Seev041001.ProtectInstructionStatus4Code {
        OPEN = 
    }
    class ISO20022.Seev041001.ProtectTransactionType3Code {
        PROT = 
    }
    class ISO20022.Seev041001.Quantity48Choice {
        + PrtryQty  : ISO20022.Seev041001.ProprietaryQuantity8
        + Qty  : ISO20022.Seev041001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev041001.Quantity48Choice *-- ISO20022.Seev041001.ProprietaryQuantity8
    ISO20022.Seev041001.Quantity48Choice *-- ISO20022.Seev041001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev041001.Quantity51Choice {
        + OrgnlAndCurFace  : ISO20022.Seev041001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Seev041001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev041001.Quantity51Choice *-- ISO20022.Seev041001.OriginalAndCurrentQuantities1
    ISO20022.Seev041001.Quantity51Choice *-- ISO20022.Seev041001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev041001.RejectedReason55Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev041001.RejectedReason55Choice *-- ISO20022.Seev041001.GenericIdentification30
    class ISO20022.Seev041001.RejectedStatus53Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev041001.RejectedStatusReason52~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev041001.RejectedStatus53Choice *-- ISO20022.Seev041001.RejectedStatusReason52
    class ISO20022.Seev041001.RejectedStatusReason52 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev041001.RejectedReason55Choice
    }
    ISO20022.Seev041001.RejectedStatusReason52 *-- ISO20022.Seev041001.RejectedReason55Choice
    class ISO20022.Seev041001.RejectionReason79Code {
        DUPL = 
        TRTI = 
        PROI = 
        SAFE = 
        PROT = 
        DQUA = 
        DSEC = 
        CTCT = 
        REJA = 
        DPRG = 
        DCAN = 
        OTHR = 
        LATE = 
        ULNK = 
        INIR = 
        ADEA = 
    }
    class ISO20022.Seev041001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev041001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev041001.SafekeepingPlaceFormat42Choice {
        + Prtry  : ISO20022.Seev041001.GenericIdentification78
        + TpAndId  : ISO20022.Seev041001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev041001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Seev041001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev041001.GenericIdentification78
    ISO20022.Seev041001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev041001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev041001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev041001.SafekeepingPlaceTypeAndText6
    class ISO20022.Seev041001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev041001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev041001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev041001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev041001.SecurityIdentification19 *-- ISO20022.Seev041001.OtherIdentification1
    class ISO20022.Seev041001.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev041001.SignedQuantityFormat11 {
        + QtyChc  : ISO20022.Seev041001.Quantity48Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev041001.SignedQuantityFormat11 *-- ISO20022.Seev041001.Quantity48Choice
    class ISO20022.Seev041001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev041001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev041001.SupplementaryData1 *-- ISO20022.Seev041001.SupplementaryDataEnvelope1
    class ISO20022.Seev041001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Seev041001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev041001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev041001.CancelledReason9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041001.CancelledStatus11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev041001.CancelledStatusReason12>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev041001.CancelledStatusReason12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev041001.CancelledReason9Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev041001.CancelledStatusReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev041001.CashAccountIdentification9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|BlckChainCshWllt|ISO20022.Seev041001.BlockChainAddressWallet3||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlckChainCshWllt),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,BlckChainCshWllt,IBAN))|

---

## Value ISO20022.Seev041001.CorporateActionEventType112Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev041001.CorporateActionEventType40Code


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

## Value ISO20022.Seev041001.CorporateActionGeneralInformation182


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTp|ISO20022.Seev041001.CorporateActionEventType112Choice||XmlElement()||
|+|ClssActnNb|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp))|

---

## Entity ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev041001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev041001.CorporateActionNarrative10||XmlElement()||
|#|PrtctInstr|ISO20022.Seev041001.ProtectInstruction4||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev041001.CorporateActionOption239||XmlElement()||
|#|InstrCxlReqSts|global::System.Collections.Generic.List<ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev041001.CorporateActionGeneralInformation182||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev041001.DocumentIdentification33>||XmlElement()||
|#|InstrCxlReqId|ISO20022.Seev041001.DocumentIdentification9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrCxlReqSts""",InstrCxlReqSts),validList("""InstrCxlReqSts""",InstrCxlReqSts),validElement(InstrCxlReqSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrCxlReqId))|

---

## Value ISO20022.Seev041001.CorporateActionNarrative10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctNrrtv|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev041001.CorporateActionOption17Code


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

## Value ISO20022.Seev041001.CorporateActionOption239


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StsCshAmt|ISO20022.Seev041001.ActiveCurrencyAndAmount||XmlElement()||
|+|StsQty|ISO20022.Seev041001.Quantity51Choice||XmlElement()||
|+|PrtctBal|ISO20022.Seev041001.SignedQuantityFormat11||XmlElement()||
|+|UinstdBal|ISO20022.Seev041001.SignedQuantityFormat11||XmlElement()||
|+|InstdBal|ISO20022.Seev041001.SignedQuantityFormat11||XmlElement()||
|+|TtlElgblBal|ISO20022.Seev041001.SignedQuantityFormat11||XmlElement()||
|+|FinInstrmId|ISO20022.Seev041001.SecurityIdentification19||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev041001.SafekeepingPlaceFormat42Choice||XmlElement()||
|+|CshAcct|ISO20022.Seev041001.CashAccountIdentification9Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AcctOwnr|ISO20022.Seev041001.PartyIdentification127Choice||XmlElement()||
|+|OptnFeatrs|ISO20022.Seev041001.OptionFeaturesFormat25Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev041001.CorporateActionOption41Choice||XmlElement()||
|+|OptnNb|ISO20022.Seev041001.OptionNumber1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsCshAmt),validElement(StsQty),validElement(PrtctBal),validElement(UinstdBal),validElement(InstdBal),validElement(TtlElgblBal),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(CshAcct),validElement(AcctOwnr),validElement(OptnFeatrs),validElement(OptnTp),validElement(OptnNb))|

---

## Value ISO20022.Seev041001.CorporateActionOption41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev041001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrCxlReqStsAdvc|ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrCxlReqStsAdvc))|

---

## Value ISO20022.Seev041001.DocumentIdentification33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DocNb|ISO20022.Seev041001.DocumentNumber5Choice||XmlElement()||
|+|Id|ISO20022.Seev041001.DocumentIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DocNb),validElement(Id))|

---

## Value ISO20022.Seev041001.DocumentIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctOwnrDocId|String||XmlElement()||
|+|AcctSvcrDocId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AcctOwnrDocId,AcctSvcrDocId))|

---

## Value ISO20022.Seev041001.DocumentIdentification9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev041001.DocumentNumber5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Seev041001.GenericIdentification36||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4)\.[0-9]{3)\.[0-9]{3)\.[0-9]{2)"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3)"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Seev041001.FinancialInstrumentQuantity18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(FaceAmt,Unit))|

---

## Value ISO20022.Seev041001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev041001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev041001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev041001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev041001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Seev041001.ProprietaryStatusAndReason6||XmlElement()||
|+|PdgCxl|ISO20022.Seev041001.PendingCancellationStatus13Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev041001.RejectedStatus53Choice||XmlElement()||
|+|Accptd|ISO20022.Seev041001.NoSpecifiedReason1||XmlElement()||
|+|CxlCmpltd|ISO20022.Seev041001.CancelledStatus11Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(PdgCxl),validElement(Rjctd),validElement(Accptd),validElement(CxlCmpltd),validChoice(PrtrySts,PdgCxl,Rjctd,Accptd,CxlCmpltd))|

---

## Enum ISO20022.Seev041001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev041001.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev041001.OptionFeatures12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPLF|Int32||XmlEnum("""OPLF""")||

---

## Value ISO20022.Seev041001.OptionFeaturesFormat25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041001.OptionNumber1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nb""",Nb,"""[0-9]{3)"""),validChoice(Cd,Nb))|

---

## Enum ISO20022.Seev041001.OptionNumber1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNSO|Int32||XmlEnum("""UNSO""")||

---

## Value ISO20022.Seev041001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev041001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev041001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev041001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev041001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Seev041001.PendingCancellationReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev041001.PendingCancellationReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DQCS|Int32||XmlEnum("""DQCS""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev041001.PendingCancellationStatus13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev041001.PendingCancellationStatusReason7>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev041001.PendingCancellationStatusReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev041001.PendingCancellationReason5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Value ISO20022.Seev041001.ProprietaryQuantity8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev041001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Seev041001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Seev041001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Seev041001.ProtectInstruction4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UcvrdPrtctQty|ISO20022.Seev041001.FinancialInstrumentQuantity18Choice||XmlElement()||
|+|PrtctDt|DateTime||XmlElement()||
|+|TxId|String||XmlElement()||
|+|PrtctTxSts|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UcvrdPrtctQty))|

---

## Enum ISO20022.Seev041001.ProtectInstructionStatus4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Seev041001.ProtectTransactionType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROT|Int32||XmlEnum("""PROT""")||

---

## Value ISO20022.Seev041001.Quantity48Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev041001.ProprietaryQuantity8||XmlElement()||
|+|Qty|ISO20022.Seev041001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev041001.Quantity51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Seev041001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Seev041001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Seev041001.RejectedReason55Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041001.RejectedStatus53Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev041001.RejectedStatusReason52>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev041001.RejectedStatusReason52


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev041001.RejectedReason55Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsnCd))|

---

## Enum ISO20022.Seev041001.RejectionReason79Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DUPL|Int32||XmlEnum("""DUPL""")||
||TRTI|Int32||XmlEnum("""TRTI""")||
||PROI|Int32||XmlEnum("""PROI""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||PROT|Int32||XmlEnum("""PROT""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||CTCT|Int32||XmlEnum("""CTCT""")||
||REJA|Int32||XmlEnum("""REJA""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||INIR|Int32||XmlEnum("""INIR""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Enum ISO20022.Seev041001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev041001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev041001.SafekeepingPlaceFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev041001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev041001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev041001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev041001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev041001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev041001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Seev041001.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev041001.SignedQuantityFormat11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev041001.Quantity48Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev041001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev041001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev041001.SupplementaryDataEnvelope1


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

