# seev.041.002.14
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev041002.BlockChainAddressWallet11 {
        + Nm  : String
        + Tp  : ISO20022.Seev041002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Seev041002.BlockChainAddressWallet11 *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.CancelledReason10Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev041002.CancelledReason10Choice *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.CancelledStatus14Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev041002.CancelledStatusReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev041002.CancelledStatus14Choice *-- ISO20022.Seev041002.CancelledStatusReason13
    class ISO20022.Seev041002.CancelledStatusReason13 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev041002.CancelledReason10Choice
    }
    ISO20022.Seev041002.CancelledStatusReason13 *-- ISO20022.Seev041002.CancelledReason10Choice
    class ISO20022.Seev041002.CancelledStatusReason5Code {
        OTHR = 
        CANI = 
    }
    class ISO20022.Seev041002.CashAccountIdentification10Choice {
        + Prtry  : String
        + BlckChainCshWllt  : ISO20022.Seev041002.BlockChainAddressWallet11
        + IBAN  : String
    }
    ISO20022.Seev041002.CashAccountIdentification10Choice *-- ISO20022.Seev041002.BlockChainAddressWallet11
    class ISO20022.Seev041002.CorporateActionEventType115Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev041002.CorporateActionEventType115Choice *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.CorporateActionEventType40Code {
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
    class ISO20022.Seev041002.CorporateActionGeneralInformation186 {
        + EvtTp  : ISO20022.Seev041002.CorporateActionEventType115Choice
        + ClssActnNb  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev041002.CorporateActionGeneralInformation186 *-- ISO20022.Seev041002.CorporateActionEventType115Choice
    class ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev041002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev041002.CorporateActionNarrative19
        # PrtctInstr  : ISO20022.Seev041002.ProtectInstruction8
        # CorpActnInstr  : ISO20022.Seev041002.CorporateActionOption241
        # InstrCxlReqSts  : global::System.Collections.Generic.List~ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice~
        # CorpActnGnlInf  : ISO20022.Seev041002.CorporateActionGeneralInformation186
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev041002.DocumentIdentification34~
        # InstrCxlReqId  : ISO20022.Seev041002.DocumentIdentification17
    }
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.SupplementaryData1
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.CorporateActionNarrative19
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.ProtectInstruction8
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.CorporateActionOption241
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.CorporateActionGeneralInformation186
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.DocumentIdentification34
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.DocumentIdentification17
    class ISO20022.Seev041002.CorporateActionNarrative19 {
        + PtyCtctNrrtv  : global::System.Collections.Generic.List~String~
        + AddtlTxt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Seev041002.CorporateActionOption17Code {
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
    class ISO20022.Seev041002.CorporateActionOption241 {
        + StsCshAmt  : ISO20022.Seev041002.RestrictedFINActiveCurrencyAndAmount
        + StsQty  : ISO20022.Seev041002.Quantity54Choice
        + PrtctBal  : ISO20022.Seev041002.SignedQuantityFormat12
        + UinstdBal  : ISO20022.Seev041002.SignedQuantityFormat12
        + InstdBal  : ISO20022.Seev041002.SignedQuantityFormat12
        + TtlElgblBal  : ISO20022.Seev041002.SignedQuantityFormat12
        + FinInstrmId  : ISO20022.Seev041002.SecurityIdentification20
        + SfkpgPlc  : ISO20022.Seev041002.SafekeepingPlaceFormat44Choice
        + CshAcct  : ISO20022.Seev041002.CashAccountIdentification10Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
        + AcctOwnr  : ISO20022.Seev041002.PartyIdentification136Choice
        + OptnFeatrs  : ISO20022.Seev041002.OptionFeaturesFormat27Choice
        + OptnTp  : ISO20022.Seev041002.CorporateActionOption42Choice
        + OptnNb  : ISO20022.Seev041002.OptionNumber1Choice
    }
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.RestrictedFINActiveCurrencyAndAmount
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.Quantity54Choice
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.SignedQuantityFormat12
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.SignedQuantityFormat12
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.SignedQuantityFormat12
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.SignedQuantityFormat12
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.SecurityIdentification20
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.SafekeepingPlaceFormat44Choice
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.CashAccountIdentification10Choice
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.PartyIdentification136Choice
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.OptionFeaturesFormat27Choice
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.CorporateActionOption42Choice
    ISO20022.Seev041002.CorporateActionOption241 *-- ISO20022.Seev041002.OptionNumber1Choice
    class ISO20022.Seev041002.CorporateActionOption42Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev041002.CorporateActionOption42Choice *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.DocumentIdentification17 {
        + Id  : String
    }
    class ISO20022.Seev041002.DocumentIdentification34 {
        + DocNb  : ISO20022.Seev041002.DocumentNumber6Choice
        + Id  : ISO20022.Seev041002.DocumentIdentification4Choice
    }
    ISO20022.Seev041002.DocumentIdentification34 *-- ISO20022.Seev041002.DocumentNumber6Choice
    ISO20022.Seev041002.DocumentIdentification34 *-- ISO20022.Seev041002.DocumentIdentification4Choice
    class ISO20022.Seev041002.DocumentIdentification4Choice {
        + AcctOwnrDocId  : String
        + AcctSvcrDocId  : String
    }
    class ISO20022.Seev041002.DocumentNumber6Choice {
        + PrtryNb  : ISO20022.Seev041002.GenericIdentification86
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Seev041002.DocumentNumber6Choice *-- ISO20022.Seev041002.GenericIdentification86
    class ISO20022.Seev041002.FinancialInstrumentQuantity31Choice {
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev041002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev041002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev041002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev041002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Seev041002.GenericIdentification47
    }
    ISO20022.Seev041002.GenericIdentification85 *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev041002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice {
        + PrtrySts  : ISO20022.Seev041002.ProprietaryStatusAndReason7
        + PdgCxl  : ISO20022.Seev041002.PendingCancellationStatus15Choice
        + Rjctd  : ISO20022.Seev041002.RejectedStatus54Choice
        + Accptd  : ISO20022.Seev041002.NoSpecifiedReason1
        + CxlCmpltd  : ISO20022.Seev041002.CancelledStatus14Choice
    }
    ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice *-- ISO20022.Seev041002.ProprietaryStatusAndReason7
    ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice *-- ISO20022.Seev041002.PendingCancellationStatus15Choice
    ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice *-- ISO20022.Seev041002.RejectedStatus54Choice
    ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice *-- ISO20022.Seev041002.NoSpecifiedReason1
    ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice *-- ISO20022.Seev041002.CancelledStatus14Choice
    class ISO20022.Seev041002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev041002.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev041002.OptionFeatures12Code {
        OPLF = 
    }
    class ISO20022.Seev041002.OptionFeaturesFormat27Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev041002.OptionFeaturesFormat27Choice *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.OptionNumber1Choice {
        + Cd  : String
        + Nb  : String
    }
    class ISO20022.Seev041002.OptionNumber1Code {
        UNSO = 
    }
    class ISO20022.Seev041002.OriginalAndCurrentQuantities4 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev041002.OtherIdentification2 {
        + Tp  : ISO20022.Seev041002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev041002.OtherIdentification2 *-- ISO20022.Seev041002.IdentificationSource4Choice
    class ISO20022.Seev041002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Seev041002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Seev041002.PartyIdentification136Choice *-- ISO20022.Seev041002.GenericIdentification84
    class ISO20022.Seev041002.PendingCancellationReason5Code {
        OTHR = 
        LATE = 
        DQCS = 
        DQUA = 
        ADEA = 
    }
    class ISO20022.Seev041002.PendingCancellationReason6Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev041002.PendingCancellationReason6Choice *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.PendingCancellationStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev041002.PendingCancellationStatusReason8~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev041002.PendingCancellationStatus15Choice *-- ISO20022.Seev041002.PendingCancellationStatusReason8
    class ISO20022.Seev041002.PendingCancellationStatusReason8 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev041002.PendingCancellationReason6Choice
    }
    ISO20022.Seev041002.PendingCancellationStatusReason8 *-- ISO20022.Seev041002.PendingCancellationReason6Choice
    class ISO20022.Seev041002.ProprietaryQuantity9 {
        + SchmeNm  : String
        + Issr  : String
        + QtyTp  : String
        + Qty  : Decimal
    }
    class ISO20022.Seev041002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Seev041002.GenericIdentification47
    }
    ISO20022.Seev041002.ProprietaryReason5 *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Seev041002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Seev041002.GenericIdentification47
    }
    ISO20022.Seev041002.ProprietaryStatusAndReason7 *-- ISO20022.Seev041002.ProprietaryReason5
    ISO20022.Seev041002.ProprietaryStatusAndReason7 *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.ProtectInstruction8 {
        + UcvrdPrtctQty  : ISO20022.Seev041002.FinancialInstrumentQuantity31Choice
        + PrtctDt  : DateTime
        + TxId  : String
        + PrtctTxSts  : String
        + TxTp  : String
    }
    ISO20022.Seev041002.ProtectInstruction8 *-- ISO20022.Seev041002.FinancialInstrumentQuantity31Choice
    class ISO20022.Seev041002.ProtectInstructionStatus4Code {
        OPEN = 
    }
    class ISO20022.Seev041002.ProtectTransactionType3Code {
        PROT = 
    }
    class ISO20022.Seev041002.Quantity53Choice {
        + PrtryQty  : ISO20022.Seev041002.ProprietaryQuantity9
        + Qty  : ISO20022.Seev041002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Seev041002.Quantity53Choice *-- ISO20022.Seev041002.ProprietaryQuantity9
    ISO20022.Seev041002.Quantity53Choice *-- ISO20022.Seev041002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev041002.Quantity54Choice {
        + OrgnlAndCurFace  : ISO20022.Seev041002.OriginalAndCurrentQuantities4
        + Qty  : ISO20022.Seev041002.FinancialInstrumentQuantity36Choice
    }
    ISO20022.Seev041002.Quantity54Choice *-- ISO20022.Seev041002.OriginalAndCurrentQuantities4
    ISO20022.Seev041002.Quantity54Choice *-- ISO20022.Seev041002.FinancialInstrumentQuantity36Choice
    class ISO20022.Seev041002.RejectedReason56Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev041002.RejectedReason56Choice *-- ISO20022.Seev041002.GenericIdentification47
    class ISO20022.Seev041002.RejectedStatus54Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev041002.RejectedStatusReason53~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev041002.RejectedStatus54Choice *-- ISO20022.Seev041002.RejectedStatusReason53
    class ISO20022.Seev041002.RejectedStatusReason53 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev041002.RejectedReason56Choice
    }
    ISO20022.Seev041002.RejectedStatusReason53 *-- ISO20022.Seev041002.RejectedReason56Choice
    class ISO20022.Seev041002.RejectionReason79Code {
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
    class ISO20022.Seev041002.RestrictedFINActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev041002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev041002.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev041002.SafekeepingPlaceFormat44Choice {
        + Prtry  : ISO20022.Seev041002.GenericIdentification85
        + TpAndId  : ISO20022.Seev041002.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev041002.SafekeepingPlaceTypeAndText9
    }
    ISO20022.Seev041002.SafekeepingPlaceFormat44Choice *-- ISO20022.Seev041002.GenericIdentification85
    ISO20022.Seev041002.SafekeepingPlaceFormat44Choice *-- ISO20022.Seev041002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev041002.SafekeepingPlaceFormat44Choice *-- ISO20022.Seev041002.SafekeepingPlaceTypeAndText9
    class ISO20022.Seev041002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev041002.SafekeepingPlaceTypeAndText9 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev041002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev041002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Seev041002.SecurityIdentification20 *-- ISO20022.Seev041002.OtherIdentification2
    class ISO20022.Seev041002.ShortLong1Code {
        LONG = 
        SHOR = 
    }
    class ISO20022.Seev041002.SignedQuantityFormat12 {
        + QtyChc  : ISO20022.Seev041002.Quantity53Choice
        + ShrtLngPos  : String
    }
    ISO20022.Seev041002.SignedQuantityFormat12 *-- ISO20022.Seev041002.Quantity53Choice
    class ISO20022.Seev041002.SupplementaryData1 {
        + Envlp  : ISO20022.Seev041002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev041002.SupplementaryData1 *-- ISO20022.Seev041002.SupplementaryDataEnvelope1
    class ISO20022.Seev041002.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Seev041002.BlockChainAddressWallet11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev041002.CancelledReason10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041002.CancelledStatus14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev041002.CancelledStatusReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev041002.CancelledStatusReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev041002.CancelledReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev041002.CancelledStatusReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||CANI|Int32||XmlEnum("""CANI""")||

---

## Value ISO20022.Seev041002.CashAccountIdentification10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|BlckChainCshWllt|ISO20022.Seev041002.BlockChainAddressWallet11||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,34}"""),validElement(BlckChainCshWllt),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,BlckChainCshWllt,IBAN))|

---

## Value ISO20022.Seev041002.CorporateActionEventType115Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev041002.CorporateActionEventType40Code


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

## Value ISO20022.Seev041002.CorporateActionGeneralInformation186


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTp|ISO20022.Seev041002.CorporateActionEventType115Choice||XmlElement()||
|+|ClssActnNb|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp),validPattern("""ClssActnNb""",ClssActnNb,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""OffclCorpActnEvtId""",OffclCorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Entity ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev041002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev041002.CorporateActionNarrative19||XmlElement()||
|#|PrtctInstr|ISO20022.Seev041002.ProtectInstruction8||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev041002.CorporateActionOption241||XmlElement()||
|#|InstrCxlReqSts|global::System.Collections.Generic.List<ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev041002.CorporateActionGeneralInformation186||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev041002.DocumentIdentification34>||XmlElement()||
|#|InstrCxlReqId|ISO20022.Seev041002.DocumentIdentification17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrCxlReqSts""",InstrCxlReqSts),validList("""InstrCxlReqSts""",InstrCxlReqSts),validElement(InstrCxlReqSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrCxlReqId))|

---

## Value ISO20022.Seev041002.CorporateActionNarrative19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctNrrtv|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PtyCtctNrrtv""",PtyCtctNrrtv,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validPattern("""AddtlTxt""",AddtlTxt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""))|

---

## Enum ISO20022.Seev041002.CorporateActionOption17Code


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

## Value ISO20022.Seev041002.CorporateActionOption241


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StsCshAmt|ISO20022.Seev041002.RestrictedFINActiveCurrencyAndAmount||XmlElement()||
|+|StsQty|ISO20022.Seev041002.Quantity54Choice||XmlElement()||
|+|PrtctBal|ISO20022.Seev041002.SignedQuantityFormat12||XmlElement()||
|+|UinstdBal|ISO20022.Seev041002.SignedQuantityFormat12||XmlElement()||
|+|InstdBal|ISO20022.Seev041002.SignedQuantityFormat12||XmlElement()||
|+|TtlElgblBal|ISO20022.Seev041002.SignedQuantityFormat12||XmlElement()||
|+|FinInstrmId|ISO20022.Seev041002.SecurityIdentification20||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev041002.SafekeepingPlaceFormat44Choice||XmlElement()||
|+|CshAcct|ISO20022.Seev041002.CashAccountIdentification10Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|AcctOwnr|ISO20022.Seev041002.PartyIdentification136Choice||XmlElement()||
|+|OptnFeatrs|ISO20022.Seev041002.OptionFeaturesFormat27Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev041002.CorporateActionOption42Choice||XmlElement()||
|+|OptnNb|ISO20022.Seev041002.OptionNumber1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsCshAmt),validElement(StsQty),validElement(PrtctBal),validElement(UinstdBal),validElement(InstdBal),validElement(TtlElgblBal),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(CshAcct),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35)"""),validElement(AcctOwnr),validElement(OptnFeatrs),validElement(OptnTp),validElement(OptnNb))|

---

## Value ISO20022.Seev041002.CorporateActionOption42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev041002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrCxlReqStsAdvc|ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrCxlReqStsAdvc))|

---

## Value ISO20022.Seev041002.DocumentIdentification17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev041002.DocumentIdentification34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DocNb|ISO20022.Seev041002.DocumentNumber6Choice||XmlElement()||
|+|Id|ISO20022.Seev041002.DocumentIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DocNb),validElement(Id))|

---

## Value ISO20022.Seev041002.DocumentIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctOwnrDocId|String||XmlElement()||
|+|AcctSvcrDocId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AcctOwnrDocId""",AcctOwnrDocId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrDocId""",AcctSvcrDocId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validChoice(AcctOwnrDocId,AcctSvcrDocId))|

---

## Value ISO20022.Seev041002.DocumentNumber6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Seev041002.GenericIdentification86||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4)\.[0-9]{3)\.[0-9]{3)\.[0-9]{2)"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3)"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Seev041002.FinancialInstrumentQuantity31Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(FaceAmt,Unit))|

---

## Value ISO20022.Seev041002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev041002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev041002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev041002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Seev041002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev041002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Seev041002.ProprietaryStatusAndReason7||XmlElement()||
|+|PdgCxl|ISO20022.Seev041002.PendingCancellationStatus15Choice||XmlElement()||
|+|Rjctd|ISO20022.Seev041002.RejectedStatus54Choice||XmlElement()||
|+|Accptd|ISO20022.Seev041002.NoSpecifiedReason1||XmlElement()||
|+|CxlCmpltd|ISO20022.Seev041002.CancelledStatus14Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(PdgCxl),validElement(Rjctd),validElement(Accptd),validElement(CxlCmpltd),validChoice(PrtrySts,PdgCxl,Rjctd,Accptd,CxlCmpltd))|

---

## Enum ISO20022.Seev041002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev041002.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev041002.OptionFeatures12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPLF|Int32||XmlEnum("""OPLF""")||

---

## Value ISO20022.Seev041002.OptionFeaturesFormat27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041002.OptionNumber1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nb""",Nb,"""[0-9]{3)"""),validChoice(Cd,Nb))|

---

## Enum ISO20022.Seev041002.OptionNumber1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNSO|Int32||XmlEnum("""UNSO""")||

---

## Value ISO20022.Seev041002.OriginalAndCurrentQuantities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev041002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev041002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Seev041002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev041002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Seev041002.PendingCancellationReason5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DQCS|Int32||XmlEnum("""DQCS""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Seev041002.PendingCancellationReason6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041002.PendingCancellationStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev041002.PendingCancellationStatusReason8>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev041002.PendingCancellationStatusReason8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev041002.PendingCancellationReason6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Value ISO20022.Seev041002.ProprietaryQuantity9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|QtyTp|String||XmlElement()||
|+|Qty|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""QtyTp""",QtyTp,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev041002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Rsn))|

---

## Value ISO20022.Seev041002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Seev041002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Seev041002.ProtectInstruction8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UcvrdPrtctQty|ISO20022.Seev041002.FinancialInstrumentQuantity31Choice||XmlElement()||
|+|PrtctDt|DateTime||XmlElement()||
|+|TxId|String||XmlElement()||
|+|PrtctTxSts|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UcvrdPrtctQty))|

---

## Enum ISO20022.Seev041002.ProtectInstructionStatus4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Enum ISO20022.Seev041002.ProtectTransactionType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROT|Int32||XmlEnum("""PROT""")||

---

## Value ISO20022.Seev041002.Quantity53Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryQty|ISO20022.Seev041002.ProprietaryQuantity9||XmlElement()||
|+|Qty|ISO20022.Seev041002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryQty),validElement(Qty),validChoice(PrtryQty,Qty))|

---

## Value ISO20022.Seev041002.Quantity54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Seev041002.OriginalAndCurrentQuantities4||XmlElement()||
|+|Qty|ISO20022.Seev041002.FinancialInstrumentQuantity36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Seev041002.RejectedReason56Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev041002.RejectedStatus54Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev041002.RejectedStatusReason53>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev041002.RejectedStatusReason53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev041002.RejectedReason56Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Enum ISO20022.Seev041002.RejectionReason79Code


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

## Value ISO20022.Seev041002.RestrictedFINActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Seev041002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev041002.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev041002.SafekeepingPlaceFormat44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev041002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Seev041002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev041002.SafekeepingPlaceTypeAndText9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev041002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev041002.SafekeepingPlaceTypeAndText9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev041002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev041002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Enum ISO20022.Seev041002.ShortLong1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LONG|Int32||XmlEnum("""LONG""")||
||SHOR|Int32||XmlEnum("""SHOR""")||

---

## Value ISO20022.Seev041002.SignedQuantityFormat12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyChc|ISO20022.Seev041002.Quantity53Choice||XmlElement()||
|+|ShrtLngPos|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyChc))|

---

## Value ISO20022.Seev041002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev041002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev041002.SupplementaryDataEnvelope1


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

