# sese.031.002.09
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese031002.AcknowledgedAcceptedStatus25Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031002.AcknowledgementReason13~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031002.AcknowledgedAcceptedStatus25Choice *-- ISO20022.Sese031002.AcknowledgementReason13
    class ISO20022.Sese031002.AcknowledgementReason13 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031002.AcknowledgementReason16Choice
    }
    ISO20022.Sese031002.AcknowledgementReason13 *-- ISO20022.Sese031002.AcknowledgementReason16Choice
    class ISO20022.Sese031002.AcknowledgementReason16Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.AcknowledgementReason16Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.AcknowledgementReason5Code {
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
    class ISO20022.Sese031002.AutoBorrowing2Code {
        RTRN = 
        YBOR = 
        NBOR = 
        LAMI = 
    }
    class ISO20022.Sese031002.AutomaticBorrowing11Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.AutomaticBorrowing11Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.BlockChainAddressWallet7 {
        + Nm  : String
        + Tp  : ISO20022.Sese031002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese031002.BlockChainAddressWallet7 *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.DeniedReason17 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031002.DeniedReason24Choice
    }
    ISO20022.Sese031002.DeniedReason17 *-- ISO20022.Sese031002.DeniedReason24Choice
    class ISO20022.Sese031002.DeniedReason24Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.DeniedReason24Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.DeniedReason6Code {
        CDRG = 
        OTHR = 
        LATE = 
        DREP = 
        DPRG = 
        DSET = 
        DCAN = 
        CDRE = 
        CDCY = 
        ADEA = 
    }
    class ISO20022.Sese031002.DeniedStatus19Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031002.DeniedReason17~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031002.DeniedStatus19Choice *-- ISO20022.Sese031002.DeniedReason17
    class ISO20022.Sese031002.DocumentNumber16Choice {
        + PrtryNb  : ISO20022.Sese031002.GenericIdentification163
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Sese031002.DocumentNumber16Choice *-- ISO20022.Sese031002.GenericIdentification163
    class ISO20022.Sese031002.GenericIdentification163 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese031002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese031002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese031002.HoldIndicator7 {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031002.RegistrationReason6~
        + Ind  : String
    }
    ISO20022.Sese031002.HoldIndicator7 *-- ISO20022.Sese031002.RegistrationReason6
    class ISO20022.Sese031002.LinkageType1Code {
        SOFT = 
        UNLK = 
        LINK = 
    }
    class ISO20022.Sese031002.LinkageType4Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.LinkageType4Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.Linkages66 {
        + RefOwnr  : ISO20022.Sese031002.PartyIdentification136Choice
        + Ref  : ISO20022.Sese031002.References76Choice
        + MsgNb  : ISO20022.Sese031002.DocumentNumber16Choice
        + PrcgPos  : ISO20022.Sese031002.ProcessingPosition18Choice
    }
    ISO20022.Sese031002.Linkages66 *-- ISO20022.Sese031002.PartyIdentification136Choice
    ISO20022.Sese031002.Linkages66 *-- ISO20022.Sese031002.References76Choice
    ISO20022.Sese031002.Linkages66 *-- ISO20022.Sese031002.DocumentNumber16Choice
    ISO20022.Sese031002.Linkages66 *-- ISO20022.Sese031002.ProcessingPosition18Choice
    class ISO20022.Sese031002.MatchingDenied4Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.MatchingDenied4Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.MatchingProcess1Code {
        MTRE = 
        UNMT = 
    }
    class ISO20022.Sese031002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Sese031002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Sese031002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Sese031002.PartyIdentification136Choice *-- ISO20022.Sese031002.GenericIdentification84
    class ISO20022.Sese031002.PartyIdentification156 {
        + LEI  : String
        + Id  : ISO20022.Sese031002.PartyIdentification136Choice
    }
    ISO20022.Sese031002.PartyIdentification156 *-- ISO20022.Sese031002.PartyIdentification136Choice
    class ISO20022.Sese031002.PendingReason20 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031002.PendingReason37Choice
    }
    ISO20022.Sese031002.PendingReason20 *-- ISO20022.Sese031002.PendingReason37Choice
    class ISO20022.Sese031002.PendingReason37Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.PendingReason37Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Sese031002.PendingStatus46Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031002.PendingReason20~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031002.PendingStatus46Choice *-- ISO20022.Sese031002.PendingReason20
    class ISO20022.Sese031002.PriorityNumeric5Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Nmrc  : String
    }
    ISO20022.Sese031002.PriorityNumeric5Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.ProcessingPosition18Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.ProcessingPosition18Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.ProcessingPosition4Code {
        WITH = 
        BEFO = 
        AFTE = 
    }
    class ISO20022.Sese031002.ProcessingStatus91Choice {
        + Prtry  : ISO20022.Sese031002.ProprietaryStatusAndReason7
        + Pdg  : ISO20022.Sese031002.PendingStatus46Choice
        + Dnd  : ISO20022.Sese031002.DeniedStatus19Choice
        + Cmpltd  : ISO20022.Sese031002.ProprietaryReason5
        + Rjctd  : ISO20022.Sese031002.RejectionOrRepairStatus46Choice
        + AckdAccptd  : ISO20022.Sese031002.AcknowledgedAcceptedStatus25Choice
    }
    ISO20022.Sese031002.ProcessingStatus91Choice *-- ISO20022.Sese031002.ProprietaryStatusAndReason7
    ISO20022.Sese031002.ProcessingStatus91Choice *-- ISO20022.Sese031002.PendingStatus46Choice
    ISO20022.Sese031002.ProcessingStatus91Choice *-- ISO20022.Sese031002.DeniedStatus19Choice
    ISO20022.Sese031002.ProcessingStatus91Choice *-- ISO20022.Sese031002.ProprietaryReason5
    ISO20022.Sese031002.ProcessingStatus91Choice *-- ISO20022.Sese031002.RejectionOrRepairStatus46Choice
    ISO20022.Sese031002.ProcessingStatus91Choice *-- ISO20022.Sese031002.AcknowledgedAcceptedStatus25Choice
    class ISO20022.Sese031002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Sese031002.GenericIdentification47
    }
    ISO20022.Sese031002.ProprietaryReason5 *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Sese031002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Sese031002.GenericIdentification47
    }
    ISO20022.Sese031002.ProprietaryStatusAndReason7 *-- ISO20022.Sese031002.ProprietaryReason5
    ISO20022.Sese031002.ProprietaryStatusAndReason7 *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.References28 {
        + TradId  : String
        + CmonId  : String
        + PoolId  : String
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Sese031002.References76Choice {
        + OthrTxId  : String
        + TradId  : String
        + CmonId  : String
        + PoolId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + IntraBalMvmntId  : String
        + IntraPosMvmntId  : String
        + SctiesSttlmTxId  : String
    }
    class ISO20022.Sese031002.Registration12Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.Registration12Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.Registration2Code {
        CVAL = 
        CDEL = 
        CSDH = 
        PTYH = 
    }
    class ISO20022.Sese031002.RegistrationReason6 {
        + AddtlInf  : String
        + Cd  : ISO20022.Sese031002.Registration12Choice
    }
    ISO20022.Sese031002.RegistrationReason6 *-- ISO20022.Sese031002.Registration12Choice
    class ISO20022.Sese031002.RejectionAndRepairReason41Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.RejectionAndRepairReason41Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.RejectionOrRepairReason41 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031002.RejectionAndRepairReason41Choice
    }
    ISO20022.Sese031002.RejectionOrRepairReason41 *-- ISO20022.Sese031002.RejectionAndRepairReason41Choice
    class ISO20022.Sese031002.RejectionOrRepairStatus46Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031002.RejectionOrRepairReason41~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031002.RejectionOrRepairStatus46Choice *-- ISO20022.Sese031002.RejectionOrRepairReason41
    class ISO20022.Sese031002.RejectionReason71Code {
        INVL = 
        INVM = 
        REFE = 
        OTHR = 
        NRGN = 
        NRGM = 
        SAFE = 
        LATE = 
        ADEA = 
    }
    class ISO20022.Sese031002.RequestDetails29 {
        + Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese031002.Linkages66~
        + UnltrlSplt  : ISO20022.Sese031002.UnilateralSplit4Choice
        + MtchgDnl  : ISO20022.Sese031002.MatchingDenied4Choice
        + HldInd  : ISO20022.Sese031002.HoldIndicator7
        + SctiesRTGS  : ISO20022.Sese031002.SecuritiesRTGS5Choice
        + PrtlSttlmInd  : String
        + OthrPrcg  : global::System.Collections.Generic.List~ISO20022.Sese031002.GenericIdentification47~
        + Prty  : ISO20022.Sese031002.PriorityNumeric5Choice
        + Lkg  : ISO20022.Sese031002.LinkageType4Choice
        + RtnInd  : String
        + AutomtcBrrwg  : ISO20022.Sese031002.AutomaticBorrowing11Choice
        + RstrctnRef  : global::System.Collections.Generic.List~ISO20022.Sese031002.RestrictionIdentification2~
        + Ref  : ISO20022.Sese031002.References28
    }
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.Linkages66
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.UnilateralSplit4Choice
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.MatchingDenied4Choice
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.HoldIndicator7
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.SecuritiesRTGS5Choice
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.GenericIdentification47
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.PriorityNumeric5Choice
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.LinkageType4Choice
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.AutomaticBorrowing11Choice
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.RestrictionIdentification2
    ISO20022.Sese031002.RequestDetails29 *-- ISO20022.Sese031002.References28
    class ISO20022.Sese031002.RestrictionIdentification2 {
        + Id  : String
        + Cd  : String
    }
    class ISO20022.Sese031002.RestrictionReference1Code {
        REMS = 
        REMC = 
        ADDS = 
        ADDC = 
    }
    class ISO20022.Sese031002.SecuritiesAccount30 {
        + Nm  : String
        + Tp  : ISO20022.Sese031002.GenericIdentification47
        + Id  : String
    }
    ISO20022.Sese031002.SecuritiesAccount30 *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.SecuritiesRTGS5Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Ind  : String
    }
    ISO20022.Sese031002.SecuritiesRTGS5Choice *-- ISO20022.Sese031002.GenericIdentification47
    class ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese031002.SupplementaryData1~
        # PrcgSts  : ISO20022.Sese031002.ProcessingStatus91Choice
        # ReqDtls  : ISO20022.Sese031002.RequestDetails29
        # BlckChainAdrOrWllt  : ISO20022.Sese031002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese031002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Sese031002.PartyIdentification156
        # ReqRef  : String
    }
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.SupplementaryData1
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.ProcessingStatus91Choice
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.RequestDetails29
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.BlockChainAddressWallet7
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.SecuritiesAccount30
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.PartyIdentification156
    class ISO20022.Sese031002.SecuritiesTransactionType5Code {
        TRAD = 
    }
    class ISO20022.Sese031002.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese031002.SupplementaryData1 {
        + Envlp  : ISO20022.Sese031002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese031002.SupplementaryData1 *-- ISO20022.Sese031002.SupplementaryDataEnvelope1
    class ISO20022.Sese031002.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese031002.UnilateralSplit4Choice {
        + Prtry  : ISO20022.Sese031002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Sese031002.UnilateralSplit4Choice *-- ISO20022.Sese031002.GenericIdentification47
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

## Value ISO20022.Sese031002.AcknowledgedAcceptedStatus25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031002.AcknowledgementReason13>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese031002.AcknowledgementReason13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031002.AcknowledgementReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese031002.AcknowledgementReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031002.AcknowledgementReason5Code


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

## Enum ISO20022.Sese031002.AutoBorrowing2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RTRN|Int32||XmlEnum("""RTRN""")||
||YBOR|Int32||XmlEnum("""YBOR""")||
||NBOR|Int32||XmlEnum("""NBOR""")||
||LAMI|Int32||XmlEnum("""LAMI""")||

---

## Value ISO20022.Sese031002.AutomaticBorrowing11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031002.BlockChainAddressWallet7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,70}"""),validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Value ISO20022.Sese031002.DeniedReason17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031002.DeniedReason24Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese031002.DeniedReason24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031002.DeniedReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||LATE|Int32||XmlEnum("""LATE""")||
||DREP|Int32||XmlEnum("""DREP""")||
||DPRG|Int32||XmlEnum("""DPRG""")||
||DSET|Int32||XmlEnum("""DSET""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese031002.DeniedStatus19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031002.DeniedReason17>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Type ISO20022.Sese031002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmCondModStsAdvc|ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesSttlmCondModStsAdvc))|

---

## Value ISO20022.Sese031002.DocumentNumber16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Sese031002.GenericIdentification163||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Sese031002.GenericIdentification163


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""))|

---

## Value ISO20022.Sese031002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese031002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese031002.HoldIndicator7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031002.RegistrationReason6>||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Enum ISO20022.Sese031002.LinkageType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SOFT|Int32||XmlEnum("""SOFT""")||
||UNLK|Int32||XmlEnum("""UNLK""")||
||LINK|Int32||XmlEnum("""LINK""")||

---

## Value ISO20022.Sese031002.LinkageType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031002.Linkages66


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RefOwnr|ISO20022.Sese031002.PartyIdentification136Choice||XmlElement()||
|+|Ref|ISO20022.Sese031002.References76Choice||XmlElement()||
|+|MsgNb|ISO20022.Sese031002.DocumentNumber16Choice||XmlElement()||
|+|PrcgPos|ISO20022.Sese031002.ProcessingPosition18Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefOwnr),validElement(Ref),validElement(MsgNb),validElement(PrcgPos))|

---

## Value ISO20022.Sese031002.MatchingDenied4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031002.MatchingProcess1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MTRE|Int32||XmlEnum("""MTRE""")||
||UNMT|Int32||XmlEnum("""UNMT""")||

---

## Enum ISO20022.Sese031002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Sese031002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese031002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese031002.PartyIdentification156


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese031002.PartyIdentification136Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese031002.PendingReason20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031002.PendingReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese031002.PendingReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031002.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese031002.PendingStatus46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031002.PendingReason20>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese031002.PriorityNumeric5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""Nmrc""",Nmrc,"""[0-9]{4}"""),validChoice(Prtry,Nmrc))|

---

## Value ISO20022.Sese031002.ProcessingPosition18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031002.ProcessingPosition4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WITH|Int32||XmlEnum("""WITH""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Sese031002.ProcessingStatus91Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.ProprietaryStatusAndReason7||XmlElement()||
|+|Pdg|ISO20022.Sese031002.PendingStatus46Choice||XmlElement()||
|+|Dnd|ISO20022.Sese031002.DeniedStatus19Choice||XmlElement()||
|+|Cmpltd|ISO20022.Sese031002.ProprietaryReason5||XmlElement()||
|+|Rjctd|ISO20022.Sese031002.RejectionOrRepairStatus46Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Sese031002.AcknowledgedAcceptedStatus25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Pdg),validElement(Dnd),validElement(Cmpltd),validElement(Rjctd),validElement(AckdAccptd),validChoice(Prtry,Pdg,Dnd,Cmpltd,Rjctd,AckdAccptd))|

---

## Value ISO20022.Sese031002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Rsn))|

---

## Value ISO20022.Sese031002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Sese031002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Sese031002.References28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TradId""",TradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52}"""),validPattern("""CmonId""",CmonId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CtrPtyMktInfrstrctrTxId""",CtrPtyMktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctOwnrTxId""",AcctOwnrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Sese031002.References76Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrTxId|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|IntraBalMvmntId|String||XmlElement()||
|+|IntraPosMvmntId|String||XmlElement()||
|+|SctiesSttlmTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""OthrTxId""",OthrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""TradId""",TradId,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,52}"""),validPattern("""CmonId""",CmonId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""PoolId""",PoolId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CtrPtyMktInfrstrctrTxId""",CtrPtyMktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""IntraBalMvmntId""",IntraBalMvmntId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""IntraPosMvmntId""",IntraPosMvmntId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""SctiesSttlmTxId""",SctiesSttlmTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validChoice(OthrTxId,TradId,CmonId,PoolId,CtrPtyMktInfrstrctrTxId,MktInfrstrctrTxId,AcctSvcrTxId,IntraBalMvmntId,IntraPosMvmntId,SctiesSttlmTxId))|

---

## Value ISO20022.Sese031002.Registration12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031002.Registration2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CVAL|Int32||XmlEnum("""CVAL""")||
||CDEL|Int32||XmlEnum("""CDEL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||PTYH|Int32||XmlEnum("""PTYH""")||

---

## Value ISO20022.Sese031002.RegistrationReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031002.Registration12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlInf""",AddtlInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese031002.RejectionAndRepairReason41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031002.RejectionOrRepairReason41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031002.RejectionAndRepairReason41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210}"""),validElement(Cd))|

---

## Value ISO20022.Sese031002.RejectionOrRepairStatus46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031002.RejectionOrRepairReason41>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese031002.RejectionReason71Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INVL|Int32||XmlEnum("""INVL""")||
||INVM|Int32||XmlEnum("""INVM""")||
||REFE|Int32||XmlEnum("""REFE""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||LATE|Int32||XmlEnum("""LATE""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese031002.RequestDetails29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese031002.Linkages66>||XmlElement()||
|+|UnltrlSplt|ISO20022.Sese031002.UnilateralSplit4Choice||XmlElement()||
|+|MtchgDnl|ISO20022.Sese031002.MatchingDenied4Choice||XmlElement()||
|+|HldInd|ISO20022.Sese031002.HoldIndicator7||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese031002.SecuritiesRTGS5Choice||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|OthrPrcg|global::System.Collections.Generic.List<ISO20022.Sese031002.GenericIdentification47>||XmlElement()||
|+|Prty|ISO20022.Sese031002.PriorityNumeric5Choice||XmlElement()||
|+|Lkg|ISO20022.Sese031002.LinkageType4Choice||XmlElement()||
|+|RtnInd|String||XmlElement()||
|+|AutomtcBrrwg|ISO20022.Sese031002.AutomaticBorrowing11Choice||XmlElement()||
|+|RstrctnRef|global::System.Collections.Generic.List<ISO20022.Sese031002.RestrictionIdentification2>||XmlElement()||
|+|Ref|ISO20022.Sese031002.References28||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(UnltrlSplt),validElement(MtchgDnl),validElement(HldInd),validElement(SctiesRTGS),validList("""OthrPrcg""",OthrPrcg),validElement(OthrPrcg),validElement(Prty),validElement(Lkg),validElement(AutomtcBrrwg),validList("""RstrctnRef""",RstrctnRef),validElement(RstrctnRef),validElement(Ref))|

---

## Value ISO20022.Sese031002.RestrictionIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese031002.RestrictionReference1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REMS|Int32||XmlEnum("""REMS""")||
||REMC|Int32||XmlEnum("""REMC""")||
||ADDS|Int32||XmlEnum("""ADDS""")||
||ADDC|Int32||XmlEnum("""ADDC""")||

---

## Value ISO20022.Sese031002.SecuritiesAccount30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Sese031002.SecuritiesRTGS5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Entity ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese031002.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Sese031002.ProcessingStatus91Choice||XmlElement()||
|#|ReqDtls|ISO20022.Sese031002.RequestDetails29||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese031002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese031002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Sese031002.PartyIdentification156||XmlElement()||
|#|ReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(ReqDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""ReqRef""",ReqRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Sese031002.SecuritiesTransactionType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAD|Int32||XmlEnum("""TRAD""")||

---

## Enum ISO20022.Sese031002.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Value ISO20022.Sese031002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese031002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese031002.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese031002.UnilateralSplit4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031002.GenericIdentification47||XmlElement()||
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

