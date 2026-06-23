# semt.014.002.07
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt014002.AcknowledgedAcceptedStatus25Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014002.AcknowledgementReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014002.AcknowledgedAcceptedStatus25Choice *-- ISO20022.Semt014002.AcknowledgementReason13
    class ISO20022.Semt014002.AcknowledgementReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014002.AcknowledgementReason16Choice
    }
    ISO20022.Semt014002.AcknowledgementReason13 *-- ISO20022.Semt014002.AcknowledgementReason16Choice
    class ISO20022.Semt014002.AcknowledgementReason16Choice {
        + Prtry  : ISO20022.Semt014002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt014002.AcknowledgementReason16Choice *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.AcknowledgementReason5Code {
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
    class ISO20022.Semt014002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Semt014002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt014002.BlockChainAddressWallet7 *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.CancellationReason24 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014002.CancellationReason37Choice
    }
    ISO20022.Semt014002.CancellationReason24 *-- ISO20022.Semt014002.CancellationReason37Choice
    class ISO20022.Semt014002.CancellationReason37Choice {
        + Prtry  : ISO20022.Semt014002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt014002.CancellationReason37Choice *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.CancellationStatus25Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014002.CancellationReason24~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014002.CancellationStatus25Choice *-- ISO20022.Semt014002.CancellationReason24
    class ISO20022.Semt014002.CancelledStatusReason16Code {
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
    class ISO20022.Semt014002.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt014002.FailingReason10Choice {
        + Prtry  : ISO20022.Semt014002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt014002.FailingReason10Choice *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.FailingReason3Code {
        INBC = 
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
    class ISO20022.Semt014002.FailingReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014002.FailingReason10Choice
    }
    ISO20022.Semt014002.FailingReason9 *-- ISO20022.Semt014002.FailingReason10Choice
    class ISO20022.Semt014002.FailingStatus11Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014002.FailingReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014002.FailingStatus11Choice *-- ISO20022.Semt014002.FailingReason9
    class ISO20022.Semt014002.FinancialInstrumentQuantity36Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Semt014002.GenericIdentification39 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt014002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt014002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt014002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt014002.IntraPositionDetails64 {
        + BalTo  : ISO20022.Semt014002.SecuritiesBalanceType11Choice
        + BalFr  : ISO20022.Semt014002.SecuritiesBalanceType11Choice
        + AckdStsTmStmp  : DateTime
        + SttlmDt  : ISO20022.Semt014002.DateAndDateTime2Choice
        + LotNb  : ISO20022.Semt014002.GenericIdentification39
        + SttlmQty  : ISO20022.Semt014002.FinancialInstrumentQuantity36Choice
        + FinInstrmId  : ISO20022.Semt014002.SecurityIdentification20
        + BlckChainAdrOrWllt  : ISO20022.Semt014002.BlockChainAddressWallet7
        + SfkpgAcct  : ISO20022.Semt014002.SecuritiesAccount30
        + AcctOwnr  : ISO20022.Semt014002.PartyIdentification136Choice
        + PoolId  : String
    }
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.SecuritiesBalanceType11Choice
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.SecuritiesBalanceType11Choice
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.DateAndDateTime2Choice
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.GenericIdentification39
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.FinancialInstrumentQuantity36Choice
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.SecurityIdentification20
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.BlockChainAddressWallet7
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.SecuritiesAccount30
    ISO20022.Semt014002.IntraPositionDetails64 *-- ISO20022.Semt014002.PartyIdentification136Choice
    class ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt014002.SupplementaryData1~
        # TxDtls  : ISO20022.Semt014002.IntraPositionDetails64
        # SttlmSts  : ISO20022.Semt014002.SettlementStatus20Choice
        # PrcgSts  : ISO20022.Semt014002.IntraPositionProcessingStatus10Choice
        # TxId  : ISO20022.Semt014002.TransactionIdentifications34
    }
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.SupplementaryData1
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.IntraPositionDetails64
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.SettlementStatus20Choice
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.IntraPositionProcessingStatus10Choice
    ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07 *-- ISO20022.Semt014002.TransactionIdentifications34
    class ISO20022.Semt014002.IntraPositionProcessingStatus10Choice {
        + Prtry  : ISO20022.Semt014002.ProprietaryStatusAndReason7
        + AckdAccptd  : ISO20022.Semt014002.AcknowledgedAcceptedStatus25Choice
        + Canc  : ISO20022.Semt014002.CancellationStatus25Choice
        + Rpr  : ISO20022.Semt014002.RejectionOrRepairStatus45Choice
        + Rjctd  : ISO20022.Semt014002.RejectionOrRepairStatus45Choice
    }
    ISO20022.Semt014002.IntraPositionProcessingStatus10Choice *-- ISO20022.Semt014002.ProprietaryStatusAndReason7
    ISO20022.Semt014002.IntraPositionProcessingStatus10Choice *-- ISO20022.Semt014002.AcknowledgedAcceptedStatus25Choice
    ISO20022.Semt014002.IntraPositionProcessingStatus10Choice *-- ISO20022.Semt014002.CancellationStatus25Choice
    ISO20022.Semt014002.IntraPositionProcessingStatus10Choice *-- ISO20022.Semt014002.RejectionOrRepairStatus45Choice
    ISO20022.Semt014002.IntraPositionProcessingStatus10Choice *-- ISO20022.Semt014002.RejectionOrRepairStatus45Choice
    class ISO20022.Semt014002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Semt014002.OtherIdentification2 {
        + Tp  : ISO20022.Semt014002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt014002.OtherIdentification2 *-- ISO20022.Semt014002.IdentificationSource4Choice
    class ISO20022.Semt014002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Semt014002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Semt014002.PartyIdentification136Choice *-- ISO20022.Semt014002.GenericIdentification84
    class ISO20022.Semt014002.PendingReason10Code {
        INBC = 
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
    class ISO20022.Semt014002.PendingReason19 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014002.PendingReason36Choice
    }
    ISO20022.Semt014002.PendingReason19 *-- ISO20022.Semt014002.PendingReason36Choice
    class ISO20022.Semt014002.PendingReason36Choice {
        + Prtry  : ISO20022.Semt014002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt014002.PendingReason36Choice *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.PendingStatus45Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014002.PendingReason19~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014002.PendingStatus45Choice *-- ISO20022.Semt014002.PendingReason19
    class ISO20022.Semt014002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Semt014002.GenericIdentification47
    }
    ISO20022.Semt014002.ProprietaryReason5 *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Semt014002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Semt014002.GenericIdentification47
    }
    ISO20022.Semt014002.ProprietaryStatusAndReason7 *-- ISO20022.Semt014002.ProprietaryReason5
    ISO20022.Semt014002.ProprietaryStatusAndReason7 *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.RejectionAndRepairReason40Choice {
        + Prtry  : ISO20022.Semt014002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt014002.RejectionAndRepairReason40Choice *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.RejectionOrRepairReason40 {
        + AddtlRsnInf  : String
        + Cd  : global::System.Collections.Generic.List~ISO20022.Semt014002.RejectionAndRepairReason40Choice~
    }
    ISO20022.Semt014002.RejectionOrRepairReason40 *-- ISO20022.Semt014002.RejectionAndRepairReason40Choice
    class ISO20022.Semt014002.RejectionOrRepairStatus45Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014002.RejectionOrRepairReason40~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014002.RejectionOrRepairStatus45Choice *-- ISO20022.Semt014002.RejectionOrRepairReason40
    class ISO20022.Semt014002.RejectionReason69Code {
        VALR = 
        MUNO = 
        MINO = 
        INVN = 
        INVL = 
        INVB = 
        DSEC = 
        DQUA = 
        OTHR = 
        REFE = 
        DDAT = 
        CAEV = 
        LATE = 
        ADEA = 
        SAFE = 
    }
    class ISO20022.Semt014002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Semt014002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Semt014002.SecuritiesAccount30 *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.SecuritiesBalanceType11Choice {
        + Prtry  : ISO20022.Semt014002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Semt014002.SecuritiesBalanceType11Choice *-- ISO20022.Semt014002.GenericIdentification47
    class ISO20022.Semt014002.SecuritiesBalanceType13Code {
        COLA = 
        QUAS = 
        ISSU = 
        UNRG = 
        SPOS = 
        OTHR = 
        RSTR = 
        REGO = 
        PLED = 
        NOMI = 
        AVAI = 
        AWAS = 
        BLOK = 
    }
    class ISO20022.Semt014002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt014002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Semt014002.SecurityIdentification20 *-- ISO20022.Semt014002.OtherIdentification2
    class ISO20022.Semt014002.SettlementStatus20Choice {
        + Prtry  : ISO20022.Semt014002.ProprietaryStatusAndReason7
        + Flng  : ISO20022.Semt014002.FailingStatus11Choice
        + Pdg  : ISO20022.Semt014002.PendingStatus45Choice
    }
    ISO20022.Semt014002.SettlementStatus20Choice *-- ISO20022.Semt014002.ProprietaryStatusAndReason7
    ISO20022.Semt014002.SettlementStatus20Choice *-- ISO20022.Semt014002.FailingStatus11Choice
    ISO20022.Semt014002.SettlementStatus20Choice *-- ISO20022.Semt014002.PendingStatus45Choice
    class ISO20022.Semt014002.SupplementaryData1 {
        + Envlp  : ISO20022.Semt014002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt014002.SupplementaryData1 *-- ISO20022.Semt014002.SupplementaryDataEnvelope1
    class ISO20022.Semt014002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt014002.TransactionIdentifications34 {
        + PrcrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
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

## Value ISO20022.Semt014002.AcknowledgedAcceptedStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014002.AcknowledgementReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt014002.AcknowledgementReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014002.AcknowledgementReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt014002.AcknowledgementReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt014002.AcknowledgementReason5Code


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

## Value ISO20022.Semt014002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Semt014002.CancellationReason24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014002.CancellationReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt014002.CancellationReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014002.CancellationStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014002.CancellationReason24>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt014002.CancelledStatusReason16Code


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

## Value ISO20022.Semt014002.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Semt014002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraPosMvmntStsAdvc|ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntraPosMvmntStsAdvc))|

---

## Value ISO20022.Semt014002.FailingReason10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt014002.FailingReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBC|Int32||XmlEnum("""INBC""")||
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

## Value ISO20022.Semt014002.FailingReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014002.FailingReason10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Semt014002.FailingStatus11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014002.FailingReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt014002.FinancialInstrumentQuantity36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Semt014002.GenericIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Issr""",Issr,"""([^/]+/)+([^/]+)\|([^/]*)"""),validPattern("""Id""",Id,"""([^/]+/)+([^/]+)\|([^/]*)"""))|

---

## Value ISO20022.Semt014002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt014002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Semt014002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014002.IntraPositionDetails64


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BalTo|ISO20022.Semt014002.SecuritiesBalanceType11Choice||XmlElement()||
|+|BalFr|ISO20022.Semt014002.SecuritiesBalanceType11Choice||XmlElement()||
|+|AckdStsTmStmp|DateTime||XmlElement()||
|+|SttlmDt|ISO20022.Semt014002.DateAndDateTime2Choice||XmlElement()||
|+|LotNb|ISO20022.Semt014002.GenericIdentification39||XmlElement()||
|+|SttlmQty|ISO20022.Semt014002.FinancialInstrumentQuantity36Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Semt014002.SecurityIdentification20||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Semt014002.BlockChainAddressWallet7||XmlElement()||
|+|SfkpgAcct|ISO20022.Semt014002.SecuritiesAccount30||XmlElement()||
|+|AcctOwnr|ISO20022.Semt014002.PartyIdentification136Choice||XmlElement()||
|+|PoolId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BalTo),validElement(BalFr),validElement(SttlmDt),validElement(LotNb),validElement(SttlmQty),validElement(FinInstrmId),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Entity ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt014002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Semt014002.IntraPositionDetails64||XmlElement()||
|#|SttlmSts|ISO20022.Semt014002.SettlementStatus20Choice||XmlElement()||
|#|PrcgSts|ISO20022.Semt014002.IntraPositionProcessingStatus10Choice||XmlElement()||
|#|TxId|ISO20022.Semt014002.TransactionIdentifications34||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(SttlmSts),validElement(PrcgSts),validElement(TxId))|

---

## Value ISO20022.Semt014002.IntraPositionProcessingStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.ProprietaryStatusAndReason7||XmlElement()||
|+|AckdAccptd|ISO20022.Semt014002.AcknowledgedAcceptedStatus25Choice||XmlElement()||
|+|Canc|ISO20022.Semt014002.CancellationStatus25Choice||XmlElement()||
|+|Rpr|ISO20022.Semt014002.RejectionOrRepairStatus45Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt014002.RejectionOrRepairStatus45Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(AckdAccptd),validElement(Canc),validElement(Rpr),validElement(Rjctd),validChoice(Prtry,AckdAccptd,Canc,Rpr,Rjctd))|

---

## Enum ISO20022.Semt014002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Semt014002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt014002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Semt014002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt014002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Semt014002.PendingReason10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INBC|Int32||XmlEnum("""INBC""")||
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

## Value ISO20022.Semt014002.PendingReason19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014002.PendingReason36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Cd))|

---

## Value ISO20022.Semt014002.PendingReason36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014002.PendingStatus45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014002.PendingReason19>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt014002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Rsn))|

---

## Value ISO20022.Semt014002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Semt014002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Semt014002.RejectionAndRepairReason40Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014002.RejectionOrRepairReason40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|global::System.Collections.Generic.List<ISO20022.Semt014002.RejectionAndRepairReason40Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validList("""Cd""",Cd),validElement(Cd))|

---

## Value ISO20022.Semt014002.RejectionOrRepairStatus45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014002.RejectionOrRepairReason40>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt014002.RejectionReason69Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VALR|Int32||XmlEnum("""VALR""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||MINO|Int32||XmlEnum("""MINO""")||
||INVN|Int32||XmlEnum("""INVN""")||
||INVL|Int32||XmlEnum("""INVL""")||
||INVB|Int32||XmlEnum("""INVB""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||REFE|Int32||XmlEnum("""REFE""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||SAFE|Int32||XmlEnum("""SAFE""")||

---

## Value ISO20022.Semt014002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35)"""))|

---

## Value ISO20022.Semt014002.SecuritiesBalanceType11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt014002.SecuritiesBalanceType13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COLA|Int32||XmlEnum("""COLA""")||
||QUAS|Int32||XmlEnum("""QUAS""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||UNRG|Int32||XmlEnum("""UNRG""")||
||SPOS|Int32||XmlEnum("""SPOS""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||RSTR|Int32||XmlEnum("""RSTR""")||
||REGO|Int32||XmlEnum("""REGO""")||
||PLED|Int32||XmlEnum("""PLED""")||
||NOMI|Int32||XmlEnum("""NOMI""")||
||AVAI|Int32||XmlEnum("""AVAI""")||
||AWAS|Int32||XmlEnum("""AWAS""")||
||BLOK|Int32||XmlEnum("""BLOK""")||

---

## Value ISO20022.Semt014002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt014002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Semt014002.SettlementStatus20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014002.ProprietaryStatusAndReason7||XmlElement()||
|+|Flng|ISO20022.Semt014002.FailingStatus11Choice||XmlElement()||
|+|Pdg|ISO20022.Semt014002.PendingStatus45Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Value ISO20022.Semt014002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt014002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt014002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt014002.TransactionIdentifications34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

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

