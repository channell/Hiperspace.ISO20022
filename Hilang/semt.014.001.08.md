# semt.014.001.08
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt014001.AcknowledgedAcceptedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014001.AcknowledgementReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014001.AcknowledgedAcceptedStatus21Choice *-- ISO20022.Semt014001.AcknowledgementReason9
    class ISO20022.Semt014001.AcknowledgementReason12Choice {
        + Prtry  : ISO20022.Semt014001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt014001.AcknowledgementReason12Choice *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.AcknowledgementReason5Code {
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
    class ISO20022.Semt014001.AcknowledgementReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014001.AcknowledgementReason12Choice
    }
    ISO20022.Semt014001.AcknowledgementReason9 *-- ISO20022.Semt014001.AcknowledgementReason12Choice
    class ISO20022.Semt014001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Semt014001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt014001.BlockChainAddressWallet3 *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.CancellationReason22 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014001.CancellationReason36Choice
    }
    ISO20022.Semt014001.CancellationReason22 *-- ISO20022.Semt014001.CancellationReason36Choice
    class ISO20022.Semt014001.CancellationReason36Choice {
        + Prtry  : ISO20022.Semt014001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt014001.CancellationReason36Choice *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.CancellationStatus24Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014001.CancellationReason22~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014001.CancellationStatus24Choice *-- ISO20022.Semt014001.CancellationReason22
    class ISO20022.Semt014001.CancelledStatusReason16Code {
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
    class ISO20022.Semt014001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt014001.FailingReason3Code {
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
    class ISO20022.Semt014001.FailingReason7 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014001.FailingReason7Choice
    }
    ISO20022.Semt014001.FailingReason7 *-- ISO20022.Semt014001.FailingReason7Choice
    class ISO20022.Semt014001.FailingReason7Choice {
        + Prtry  : ISO20022.Semt014001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt014001.FailingReason7Choice *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.FailingStatus9Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014001.FailingReason7~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014001.FailingStatus9Choice *-- ISO20022.Semt014001.FailingReason7
    class ISO20022.Semt014001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Semt014001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt014001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt014001.GenericIdentification37 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt014001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt014001.IntraPositionDetails60 {
        + BalTo  : ISO20022.Semt014001.SecuritiesBalanceType7Choice
        + BalFr  : ISO20022.Semt014001.SecuritiesBalanceType7Choice
        + AckdStsTmStmp  : DateTime
        + SttlmDt  : ISO20022.Semt014001.DateAndDateTime2Choice
        + LotNb  : ISO20022.Semt014001.GenericIdentification37
        + SttlmQty  : ISO20022.Semt014001.FinancialInstrumentQuantity33Choice
        + FinInstrmId  : ISO20022.Semt014001.SecurityIdentification19
        + BlckChainAdrOrWllt  : ISO20022.Semt014001.BlockChainAddressWallet3
        + SfkpgAcct  : ISO20022.Semt014001.SecuritiesAccount19
        + AcctOwnr  : ISO20022.Semt014001.PartyIdentification127Choice
        + PoolId  : String
    }
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.SecuritiesBalanceType7Choice
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.SecuritiesBalanceType7Choice
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.DateAndDateTime2Choice
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.GenericIdentification37
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.FinancialInstrumentQuantity33Choice
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.SecurityIdentification19
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.BlockChainAddressWallet3
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.SecuritiesAccount19
    ISO20022.Semt014001.IntraPositionDetails60 *-- ISO20022.Semt014001.PartyIdentification127Choice
    class ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt014001.SupplementaryData1~
        # TxDtls  : ISO20022.Semt014001.IntraPositionDetails60
        # SttlmSts  : ISO20022.Semt014001.SettlementStatus16Choice
        # PrcgSts  : ISO20022.Semt014001.IntraPositionProcessingStatus9Choice
        # Lkg  : ISO20022.Semt014001.Linkages75
        # TxId  : ISO20022.Semt014001.TransactionIdentifications29
    }
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.SupplementaryData1
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.IntraPositionDetails60
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.SettlementStatus16Choice
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.IntraPositionProcessingStatus9Choice
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.Linkages75
    ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08 *-- ISO20022.Semt014001.TransactionIdentifications29
    class ISO20022.Semt014001.IntraPositionProcessingStatus9Choice {
        + Prtry  : ISO20022.Semt014001.ProprietaryStatusAndReason6
        + AckdAccptd  : ISO20022.Semt014001.AcknowledgedAcceptedStatus21Choice
        + Canc  : ISO20022.Semt014001.CancellationStatus24Choice
        + Rpr  : ISO20022.Semt014001.RejectionOrRepairStatus41Choice
        + Rjctd  : ISO20022.Semt014001.RejectionOrRepairStatus41Choice
    }
    ISO20022.Semt014001.IntraPositionProcessingStatus9Choice *-- ISO20022.Semt014001.ProprietaryStatusAndReason6
    ISO20022.Semt014001.IntraPositionProcessingStatus9Choice *-- ISO20022.Semt014001.AcknowledgedAcceptedStatus21Choice
    ISO20022.Semt014001.IntraPositionProcessingStatus9Choice *-- ISO20022.Semt014001.CancellationStatus24Choice
    ISO20022.Semt014001.IntraPositionProcessingStatus9Choice *-- ISO20022.Semt014001.RejectionOrRepairStatus41Choice
    ISO20022.Semt014001.IntraPositionProcessingStatus9Choice *-- ISO20022.Semt014001.RejectionOrRepairStatus41Choice
    class ISO20022.Semt014001.Linkages75 {
        + SctiesSttlmTxId  : String
    }
    class ISO20022.Semt014001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Semt014001.OtherIdentification1 {
        + Tp  : ISO20022.Semt014001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt014001.OtherIdentification1 *-- ISO20022.Semt014001.IdentificationSource3Choice
    class ISO20022.Semt014001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Semt014001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Semt014001.PartyIdentification127Choice *-- ISO20022.Semt014001.GenericIdentification36
    class ISO20022.Semt014001.PendingReason10Code {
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
    class ISO20022.Semt014001.PendingReason14 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Semt014001.PendingReason26Choice
    }
    ISO20022.Semt014001.PendingReason14 *-- ISO20022.Semt014001.PendingReason26Choice
    class ISO20022.Semt014001.PendingReason26Choice {
        + Prtry  : ISO20022.Semt014001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt014001.PendingReason26Choice *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.PendingStatus36Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014001.PendingReason14~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014001.PendingStatus36Choice *-- ISO20022.Semt014001.PendingReason14
    class ISO20022.Semt014001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Semt014001.GenericIdentification30
    }
    ISO20022.Semt014001.ProprietaryReason4 *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Semt014001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Semt014001.GenericIdentification30
    }
    ISO20022.Semt014001.ProprietaryStatusAndReason6 *-- ISO20022.Semt014001.ProprietaryReason4
    ISO20022.Semt014001.ProprietaryStatusAndReason6 *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.RejectionAndRepairReason36Choice {
        + Prtry  : ISO20022.Semt014001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt014001.RejectionAndRepairReason36Choice *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.RejectionOrRepairReason36 {
        + AddtlRsnInf  : String
        + Cd  : global::System.Collections.Generic.List~ISO20022.Semt014001.RejectionAndRepairReason36Choice~
    }
    ISO20022.Semt014001.RejectionOrRepairReason36 *-- ISO20022.Semt014001.RejectionAndRepairReason36Choice
    class ISO20022.Semt014001.RejectionOrRepairStatus41Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Semt014001.RejectionOrRepairReason36~
        + NoSpcfdRsn  : String
    }
    ISO20022.Semt014001.RejectionOrRepairStatus41Choice *-- ISO20022.Semt014001.RejectionOrRepairReason36
    class ISO20022.Semt014001.RejectionReason69Code {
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
    class ISO20022.Semt014001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Semt014001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt014001.SecuritiesAccount19 *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.SecuritiesBalanceType13Code {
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
    class ISO20022.Semt014001.SecuritiesBalanceType7Choice {
        + Prtry  : ISO20022.Semt014001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt014001.SecuritiesBalanceType7Choice *-- ISO20022.Semt014001.GenericIdentification30
    class ISO20022.Semt014001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt014001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Semt014001.SecurityIdentification19 *-- ISO20022.Semt014001.OtherIdentification1
    class ISO20022.Semt014001.SettlementStatus16Choice {
        + Prtry  : ISO20022.Semt014001.ProprietaryStatusAndReason6
        + Flng  : ISO20022.Semt014001.FailingStatus9Choice
        + Pdg  : ISO20022.Semt014001.PendingStatus36Choice
    }
    ISO20022.Semt014001.SettlementStatus16Choice *-- ISO20022.Semt014001.ProprietaryStatusAndReason6
    ISO20022.Semt014001.SettlementStatus16Choice *-- ISO20022.Semt014001.FailingStatus9Choice
    ISO20022.Semt014001.SettlementStatus16Choice *-- ISO20022.Semt014001.PendingStatus36Choice
    class ISO20022.Semt014001.SupplementaryData1 {
        + Envlp  : ISO20022.Semt014001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt014001.SupplementaryData1 *-- ISO20022.Semt014001.SupplementaryDataEnvelope1
    class ISO20022.Semt014001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Semt014001.TransactionIdentifications29 {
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

## Value ISO20022.Semt014001.AcknowledgedAcceptedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014001.AcknowledgementReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt014001.AcknowledgementReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Semt014001.AcknowledgementReason5Code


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

## Value ISO20022.Semt014001.AcknowledgementReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014001.AcknowledgementReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt014001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt014001.CancellationReason22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014001.CancellationReason36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt014001.CancellationReason36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014001.CancellationStatus24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014001.CancellationReason22>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt014001.CancelledStatusReason16Code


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

## Value ISO20022.Semt014001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Semt014001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IntraPosMvmntStsAdvc|ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IntraPosMvmntStsAdvc))|

---

## Enum ISO20022.Semt014001.FailingReason3Code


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

## Value ISO20022.Semt014001.FailingReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014001.FailingReason7Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt014001.FailingReason7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014001.FailingStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014001.FailingReason7>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt014001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Semt014001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt014001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt014001.GenericIdentification37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt014001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014001.IntraPositionDetails60


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BalTo|ISO20022.Semt014001.SecuritiesBalanceType7Choice||XmlElement()||
|+|BalFr|ISO20022.Semt014001.SecuritiesBalanceType7Choice||XmlElement()||
|+|AckdStsTmStmp|DateTime||XmlElement()||
|+|SttlmDt|ISO20022.Semt014001.DateAndDateTime2Choice||XmlElement()||
|+|LotNb|ISO20022.Semt014001.GenericIdentification37||XmlElement()||
|+|SttlmQty|ISO20022.Semt014001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Semt014001.SecurityIdentification19||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Semt014001.BlockChainAddressWallet3||XmlElement()||
|+|SfkpgAcct|ISO20022.Semt014001.SecuritiesAccount19||XmlElement()||
|+|AcctOwnr|ISO20022.Semt014001.PartyIdentification127Choice||XmlElement()||
|+|PoolId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BalTo),validElement(BalFr),validElement(SttlmDt),validElement(LotNb),validElement(SttlmQty),validElement(FinInstrmId),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr))|

---

## Entity ISO20022.Semt014001.IntraPositionMovementStatusAdviceV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt014001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Semt014001.IntraPositionDetails60||XmlElement()||
|#|SttlmSts|ISO20022.Semt014001.SettlementStatus16Choice||XmlElement()||
|#|PrcgSts|ISO20022.Semt014001.IntraPositionProcessingStatus9Choice||XmlElement()||
|#|Lkg|ISO20022.Semt014001.Linkages75||XmlElement()||
|#|TxId|ISO20022.Semt014001.TransactionIdentifications29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(SttlmSts),validElement(PrcgSts),validElement(Lkg),validElement(TxId))|

---

## Value ISO20022.Semt014001.IntraPositionProcessingStatus9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.ProprietaryStatusAndReason6||XmlElement()||
|+|AckdAccptd|ISO20022.Semt014001.AcknowledgedAcceptedStatus21Choice||XmlElement()||
|+|Canc|ISO20022.Semt014001.CancellationStatus24Choice||XmlElement()||
|+|Rpr|ISO20022.Semt014001.RejectionOrRepairStatus41Choice||XmlElement()||
|+|Rjctd|ISO20022.Semt014001.RejectionOrRepairStatus41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(AckdAccptd),validElement(Canc),validElement(Rpr),validElement(Rjctd),validChoice(Prtry,AckdAccptd,Canc,Rpr,Rjctd))|

---

## Value ISO20022.Semt014001.Linkages75


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Semt014001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Semt014001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt014001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt014001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Semt014001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Semt014001.PendingReason10Code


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

## Value ISO20022.Semt014001.PendingReason14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Semt014001.PendingReason26Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Semt014001.PendingReason26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014001.PendingStatus36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014001.PendingReason14>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Semt014001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Semt014001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Semt014001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Semt014001.RejectionAndRepairReason36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014001.RejectionOrRepairReason36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|global::System.Collections.Generic.List<ISO20022.Semt014001.RejectionAndRepairReason36Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cd""",Cd),validElement(Cd))|

---

## Value ISO20022.Semt014001.RejectionOrRepairStatus41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Semt014001.RejectionOrRepairReason36>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Semt014001.RejectionReason69Code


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

## Value ISO20022.Semt014001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Semt014001.SecuritiesBalanceType13Code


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

## Value ISO20022.Semt014001.SecuritiesBalanceType7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt014001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt014001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Semt014001.SettlementStatus16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt014001.ProprietaryStatusAndReason6||XmlElement()||
|+|Flng|ISO20022.Semt014001.FailingStatus9Choice||XmlElement()||
|+|Pdg|ISO20022.Semt014001.PendingStatus36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Flng),validElement(Pdg),validChoice(Prtry,Flng,Pdg))|

---

## Value ISO20022.Semt014001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt014001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt014001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt014001.TransactionIdentifications29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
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

