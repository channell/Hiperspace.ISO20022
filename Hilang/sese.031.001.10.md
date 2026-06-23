# sese.031.001.10
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese031001.AcknowledgedAcceptedStatus21Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031001.AcknowledgementReason9~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031001.AcknowledgedAcceptedStatus21Choice *-- ISO20022.Sese031001.AcknowledgementReason9
    class ISO20022.Sese031001.AcknowledgementReason12Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.AcknowledgementReason12Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.AcknowledgementReason5Code {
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
    class ISO20022.Sese031001.AcknowledgementReason9 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031001.AcknowledgementReason12Choice
    }
    ISO20022.Sese031001.AcknowledgementReason9 *-- ISO20022.Sese031001.AcknowledgementReason12Choice
    class ISO20022.Sese031001.AutoBorrowing2Code {
        RTRN = 
        YBOR = 
        NBOR = 
        LAMI = 
    }
    class ISO20022.Sese031001.AutomaticBorrowing7Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.AutomaticBorrowing7Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.BlockChainAddressWallet3 {
        + Nm  : String
        + Tp  : ISO20022.Sese031001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Sese031001.BlockChainAddressWallet3 *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.DeniedReason10 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031001.DeniedReason15Choice
    }
    ISO20022.Sese031001.DeniedReason10 *-- ISO20022.Sese031001.DeniedReason15Choice
    class ISO20022.Sese031001.DeniedReason15Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.DeniedReason15Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.DeniedReason6Code {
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
    class ISO20022.Sese031001.DeniedStatus15Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031001.DeniedReason10~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031001.DeniedStatus15Choice *-- ISO20022.Sese031001.DeniedReason10
    class ISO20022.Sese031001.DocumentNumber5Choice {
        + PrtryNb  : ISO20022.Sese031001.GenericIdentification36
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Sese031001.DocumentNumber5Choice *-- ISO20022.Sese031001.GenericIdentification36
    class ISO20022.Sese031001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese031001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Sese031001.HoldIndicator6 {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031001.RegistrationReason5~
        + Ind  : String
    }
    ISO20022.Sese031001.HoldIndicator6 *-- ISO20022.Sese031001.RegistrationReason5
    class ISO20022.Sese031001.LinkageType1Code {
        SOFT = 
        UNLK = 
        LINK = 
    }
    class ISO20022.Sese031001.LinkageType3Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.LinkageType3Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.Linkages74 {
        + RefOwnr  : ISO20022.Sese031001.PartyIdentification127Choice
        + Ref  : ISO20022.Sese031001.References81Choice
        + MsgNb  : ISO20022.Sese031001.DocumentNumber5Choice
        + PrcgPos  : ISO20022.Sese031001.ProcessingPosition8Choice
    }
    ISO20022.Sese031001.Linkages74 *-- ISO20022.Sese031001.PartyIdentification127Choice
    ISO20022.Sese031001.Linkages74 *-- ISO20022.Sese031001.References81Choice
    ISO20022.Sese031001.Linkages74 *-- ISO20022.Sese031001.DocumentNumber5Choice
    ISO20022.Sese031001.Linkages74 *-- ISO20022.Sese031001.ProcessingPosition8Choice
    class ISO20022.Sese031001.MatchingDenied3Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.MatchingDenied3Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.MatchingProcess1Code {
        MTRE = 
        UNMT = 
    }
    class ISO20022.Sese031001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Sese031001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Sese031001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Sese031001.PartyIdentification127Choice *-- ISO20022.Sese031001.GenericIdentification36
    class ISO20022.Sese031001.PartyIdentification144 {
        + LEI  : String
        + Id  : ISO20022.Sese031001.PartyIdentification127Choice
    }
    ISO20022.Sese031001.PartyIdentification144 *-- ISO20022.Sese031001.PartyIdentification127Choice
    class ISO20022.Sese031001.PendingReason16 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031001.PendingReason28Choice
    }
    ISO20022.Sese031001.PendingReason16 *-- ISO20022.Sese031001.PendingReason28Choice
    class ISO20022.Sese031001.PendingReason28Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.PendingReason28Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.PendingReason6Code {
        CDRE = 
        CDCY = 
        CDRG = 
        OTHR = 
        CONF = 
        ADEA = 
    }
    class ISO20022.Sese031001.PendingStatus38Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031001.PendingReason16~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031001.PendingStatus38Choice *-- ISO20022.Sese031001.PendingReason16
    class ISO20022.Sese031001.PriorityNumeric4Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Nmrc  : String
    }
    ISO20022.Sese031001.PriorityNumeric4Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.ProcessingPosition4Code {
        WITH = 
        BEFO = 
        AFTE = 
    }
    class ISO20022.Sese031001.ProcessingPosition8Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.ProcessingPosition8Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.ProcessingStatus85Choice {
        + Prtry  : ISO20022.Sese031001.ProprietaryStatusAndReason6
        + Pdg  : ISO20022.Sese031001.PendingStatus38Choice
        + Dnd  : ISO20022.Sese031001.DeniedStatus15Choice
        + Cmpltd  : ISO20022.Sese031001.ProprietaryReason4
        + Rjctd  : ISO20022.Sese031001.RejectionOrRepairStatus42Choice
        + AckdAccptd  : ISO20022.Sese031001.AcknowledgedAcceptedStatus21Choice
    }
    ISO20022.Sese031001.ProcessingStatus85Choice *-- ISO20022.Sese031001.ProprietaryStatusAndReason6
    ISO20022.Sese031001.ProcessingStatus85Choice *-- ISO20022.Sese031001.PendingStatus38Choice
    ISO20022.Sese031001.ProcessingStatus85Choice *-- ISO20022.Sese031001.DeniedStatus15Choice
    ISO20022.Sese031001.ProcessingStatus85Choice *-- ISO20022.Sese031001.ProprietaryReason4
    ISO20022.Sese031001.ProcessingStatus85Choice *-- ISO20022.Sese031001.RejectionOrRepairStatus42Choice
    ISO20022.Sese031001.ProcessingStatus85Choice *-- ISO20022.Sese031001.AcknowledgedAcceptedStatus21Choice
    class ISO20022.Sese031001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Sese031001.GenericIdentification30
    }
    ISO20022.Sese031001.ProprietaryReason4 *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Sese031001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Sese031001.GenericIdentification30
    }
    ISO20022.Sese031001.ProprietaryStatusAndReason6 *-- ISO20022.Sese031001.ProprietaryReason4
    ISO20022.Sese031001.ProprietaryStatusAndReason6 *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.References30 {
        + UnqTxIdr  : String
        + TradId  : String
        + CmonId  : String
        + PoolId  : String
        + PrcrTxId  : String
        + CtrPtyMktInfrstrctrTxId  : String
        + MktInfrstrctrTxId  : String
        + AcctSvcrTxId  : String
        + AcctOwnrTxId  : String
    }
    class ISO20022.Sese031001.References81Choice {
        + OthrTxId  : String
        + UnqTxIdr  : String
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
    class ISO20022.Sese031001.Registration10Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.Registration10Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.Registration2Code {
        CVAL = 
        CDEL = 
        CSDH = 
        PTYH = 
    }
    class ISO20022.Sese031001.RegistrationReason5 {
        + AddtlInf  : String
        + Cd  : ISO20022.Sese031001.Registration10Choice
    }
    ISO20022.Sese031001.RegistrationReason5 *-- ISO20022.Sese031001.Registration10Choice
    class ISO20022.Sese031001.RejectionAndRepairReason37Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.RejectionAndRepairReason37Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.RejectionOrRepairReason37 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Sese031001.RejectionAndRepairReason37Choice
    }
    ISO20022.Sese031001.RejectionOrRepairReason37 *-- ISO20022.Sese031001.RejectionAndRepairReason37Choice
    class ISO20022.Sese031001.RejectionOrRepairStatus42Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Sese031001.RejectionOrRepairReason37~
        + NoSpcfdRsn  : String
    }
    ISO20022.Sese031001.RejectionOrRepairStatus42Choice *-- ISO20022.Sese031001.RejectionOrRepairReason37
    class ISO20022.Sese031001.RejectionReason71Code {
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
    class ISO20022.Sese031001.RequestDetails32 {
        + Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese031001.Linkages74~
        + UnltrlSplt  : ISO20022.Sese031001.UnilateralSplit3Choice
        + MtchgDnl  : ISO20022.Sese031001.MatchingDenied3Choice
        + HldInd  : ISO20022.Sese031001.HoldIndicator6
        + SctiesRTGS  : ISO20022.Sese031001.SecuritiesRTGS4Choice
        + PrtlSttlmInd  : String
        + OthrPrcg  : global::System.Collections.Generic.List~ISO20022.Sese031001.GenericIdentification30~
        + Prty  : ISO20022.Sese031001.PriorityNumeric4Choice
        + Lkg  : ISO20022.Sese031001.LinkageType3Choice
        + RtnInd  : String
        + AutomtcBrrwg  : ISO20022.Sese031001.AutomaticBorrowing7Choice
        + RstrctnRef  : global::System.Collections.Generic.List~ISO20022.Sese031001.RestrictionIdentification1~
        + Ref  : ISO20022.Sese031001.References30
    }
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.Linkages74
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.UnilateralSplit3Choice
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.MatchingDenied3Choice
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.HoldIndicator6
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.SecuritiesRTGS4Choice
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.GenericIdentification30
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.PriorityNumeric4Choice
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.LinkageType3Choice
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.AutomaticBorrowing7Choice
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.RestrictionIdentification1
    ISO20022.Sese031001.RequestDetails32 *-- ISO20022.Sese031001.References30
    class ISO20022.Sese031001.RestrictionIdentification1 {
        + Id  : String
        + Cd  : String
    }
    class ISO20022.Sese031001.RestrictionReference1Code {
        REMS = 
        REMC = 
        ADDS = 
        ADDC = 
    }
    class ISO20022.Sese031001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Sese031001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Sese031001.SecuritiesAccount19 *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.SecuritiesRTGS4Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Ind  : String
    }
    ISO20022.Sese031001.SecuritiesRTGS4Choice *-- ISO20022.Sese031001.GenericIdentification30
    class ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese031001.SupplementaryData1~
        # PrcgSts  : ISO20022.Sese031001.ProcessingStatus85Choice
        # ReqDtls  : ISO20022.Sese031001.RequestDetails32
        # BlckChainAdrOrWllt  : ISO20022.Sese031001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese031001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese031001.PartyIdentification144
        # ReqRef  : String
    }
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.SupplementaryData1
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.ProcessingStatus85Choice
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.RequestDetails32
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.BlockChainAddressWallet3
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.SecuritiesAccount19
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.PartyIdentification144
    class ISO20022.Sese031001.SecuritiesTransactionType5Code {
        TRAD = 
    }
    class ISO20022.Sese031001.SettlementTransactionCondition5Code {
        PARQ = 
        PARC = 
        NPAR = 
        PART = 
    }
    class ISO20022.Sese031001.SupplementaryData1 {
        + Envlp  : ISO20022.Sese031001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Sese031001.SupplementaryData1 *-- ISO20022.Sese031001.SupplementaryDataEnvelope1
    class ISO20022.Sese031001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Sese031001.UnilateralSplit3Choice {
        + Prtry  : ISO20022.Sese031001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Sese031001.UnilateralSplit3Choice *-- ISO20022.Sese031001.GenericIdentification30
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

## Value ISO20022.Sese031001.AcknowledgedAcceptedStatus21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031001.AcknowledgementReason9>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese031001.AcknowledgementReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031001.AcknowledgementReason5Code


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

## Value ISO20022.Sese031001.AcknowledgementReason9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031001.AcknowledgementReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Sese031001.AutoBorrowing2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RTRN|Int32||XmlEnum("""RTRN""")||
||YBOR|Int32||XmlEnum("""YBOR""")||
||NBOR|Int32||XmlEnum("""NBOR""")||
||LAMI|Int32||XmlEnum("""LAMI""")||

---

## Value ISO20022.Sese031001.AutomaticBorrowing7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031001.BlockChainAddressWallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Sese031001.DeniedReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031001.DeniedReason15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese031001.DeniedReason15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031001.DeniedReason6Code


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

## Value ISO20022.Sese031001.DeniedStatus15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031001.DeniedReason10>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Type ISO20022.Sese031001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesSttlmCondModStsAdvc|ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesSttlmCondModStsAdvc))|

---

## Value ISO20022.Sese031001.DocumentNumber5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Sese031001.GenericIdentification36||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Sese031001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Sese031001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese031001.HoldIndicator6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031001.RegistrationReason5>||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Enum ISO20022.Sese031001.LinkageType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SOFT|Int32||XmlEnum("""SOFT""")||
||UNLK|Int32||XmlEnum("""UNLK""")||
||LINK|Int32||XmlEnum("""LINK""")||

---

## Value ISO20022.Sese031001.LinkageType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031001.Linkages74


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RefOwnr|ISO20022.Sese031001.PartyIdentification127Choice||XmlElement()||
|+|Ref|ISO20022.Sese031001.References81Choice||XmlElement()||
|+|MsgNb|ISO20022.Sese031001.DocumentNumber5Choice||XmlElement()||
|+|PrcgPos|ISO20022.Sese031001.ProcessingPosition8Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefOwnr),validElement(Ref),validElement(MsgNb),validElement(PrcgPos))|

---

## Value ISO20022.Sese031001.MatchingDenied3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031001.MatchingProcess1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MTRE|Int32||XmlEnum("""MTRE""")||
||UNMT|Int32||XmlEnum("""UNMT""")||

---

## Enum ISO20022.Sese031001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Sese031001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Sese031001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Sese031001.PartyIdentification144


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Sese031001.PartyIdentification127Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Sese031001.PendingReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031001.PendingReason28Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese031001.PendingReason28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031001.PendingReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDRE|Int32||XmlEnum("""CDRE""")||
||CDCY|Int32||XmlEnum("""CDCY""")||
||CDRG|Int32||XmlEnum("""CDRG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||CONF|Int32||XmlEnum("""CONF""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Sese031001.PendingStatus38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031001.PendingReason16>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Sese031001.PriorityNumeric4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validPattern("""Nmrc""",Nmrc,"""[0-9]{4}"""),validChoice(Prtry,Nmrc))|

---

## Enum ISO20022.Sese031001.ProcessingPosition4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WITH|Int32||XmlEnum("""WITH""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Sese031001.ProcessingPosition8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031001.ProcessingStatus85Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.ProprietaryStatusAndReason6||XmlElement()||
|+|Pdg|ISO20022.Sese031001.PendingStatus38Choice||XmlElement()||
|+|Dnd|ISO20022.Sese031001.DeniedStatus15Choice||XmlElement()||
|+|Cmpltd|ISO20022.Sese031001.ProprietaryReason4||XmlElement()||
|+|Rjctd|ISO20022.Sese031001.RejectionOrRepairStatus42Choice||XmlElement()||
|+|AckdAccptd|ISO20022.Sese031001.AcknowledgedAcceptedStatus21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Pdg),validElement(Dnd),validElement(Cmpltd),validElement(Rjctd),validElement(AckdAccptd),validChoice(Prtry,Pdg,Dnd,Cmpltd,Rjctd,AckdAccptd))|

---

## Value ISO20022.Sese031001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Sese031001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Sese031001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Sese031001.References30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnqTxIdr|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|PrcrTxId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|AcctOwnrTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18}[0-9]{2}[A-Z0-9]{0,32}"""))|

---

## Value ISO20022.Sese031001.References81Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrTxId|String||XmlElement()||
|+|UnqTxIdr|String||XmlElement()||
|+|TradId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|AcctSvcrTxId|String||XmlElement()||
|+|IntraBalMvmntId|String||XmlElement()||
|+|IntraPosMvmntId|String||XmlElement()||
|+|SctiesSttlmTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18}[0-9]{2}[A-Z0-9]{0,32}"""),validChoice(OthrTxId,UnqTxIdr,TradId,CmonId,PoolId,CtrPtyMktInfrstrctrTxId,MktInfrstrctrTxId,AcctSvcrTxId,IntraBalMvmntId,IntraPosMvmntId,SctiesSttlmTxId))|

---

## Value ISO20022.Sese031001.Registration10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Sese031001.Registration2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CVAL|Int32||XmlEnum("""CVAL""")||
||CDEL|Int32||XmlEnum("""CDEL""")||
||CSDH|Int32||XmlEnum("""CSDH""")||
||PTYH|Int32||XmlEnum("""PTYH""")||

---

## Value ISO20022.Sese031001.RegistrationReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031001.Registration10Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese031001.RejectionAndRepairReason37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Sese031001.RejectionOrRepairReason37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Sese031001.RejectionAndRepairReason37Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Sese031001.RejectionOrRepairStatus42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Sese031001.RejectionOrRepairReason37>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Sese031001.RejectionReason71Code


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

## Value ISO20022.Sese031001.RequestDetails32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese031001.Linkages74>||XmlElement()||
|+|UnltrlSplt|ISO20022.Sese031001.UnilateralSplit3Choice||XmlElement()||
|+|MtchgDnl|ISO20022.Sese031001.MatchingDenied3Choice||XmlElement()||
|+|HldInd|ISO20022.Sese031001.HoldIndicator6||XmlElement()||
|+|SctiesRTGS|ISO20022.Sese031001.SecuritiesRTGS4Choice||XmlElement()||
|+|PrtlSttlmInd|String||XmlElement()||
|+|OthrPrcg|global::System.Collections.Generic.List<ISO20022.Sese031001.GenericIdentification30>||XmlElement()||
|+|Prty|ISO20022.Sese031001.PriorityNumeric4Choice||XmlElement()||
|+|Lkg|ISO20022.Sese031001.LinkageType3Choice||XmlElement()||
|+|RtnInd|String||XmlElement()||
|+|AutomtcBrrwg|ISO20022.Sese031001.AutomaticBorrowing7Choice||XmlElement()||
|+|RstrctnRef|global::System.Collections.Generic.List<ISO20022.Sese031001.RestrictionIdentification1>||XmlElement()||
|+|Ref|ISO20022.Sese031001.References30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(UnltrlSplt),validElement(MtchgDnl),validElement(HldInd),validElement(SctiesRTGS),validList("""OthrPrcg""",OthrPrcg),validElement(OthrPrcg),validElement(Prty),validElement(Lkg),validElement(AutomtcBrrwg),validList("""RstrctnRef""",RstrctnRef),validElement(RstrctnRef),validElement(Ref))|

---

## Value ISO20022.Sese031001.RestrictionIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Sese031001.RestrictionReference1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REMS|Int32||XmlEnum("""REMS""")||
||REMC|Int32||XmlEnum("""REMC""")||
||ADDS|Int32||XmlEnum("""ADDS""")||
||ADDC|Int32||XmlEnum("""ADDC""")||

---

## Value ISO20022.Sese031001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Sese031001.SecuritiesRTGS4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Ind))|

---

## Entity ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese031001.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Sese031001.ProcessingStatus85Choice||XmlElement()||
|#|ReqDtls|ISO20022.Sese031001.RequestDetails32||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese031001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese031001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese031001.PartyIdentification144||XmlElement()||
|#|ReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(ReqDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr))|

---

## Enum ISO20022.Sese031001.SecuritiesTransactionType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAD|Int32||XmlEnum("""TRAD""")||

---

## Enum ISO20022.Sese031001.SettlementTransactionCondition5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PARQ|Int32||XmlEnum("""PARQ""")||
||PARC|Int32||XmlEnum("""PARC""")||
||NPAR|Int32||XmlEnum("""NPAR""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Value ISO20022.Sese031001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Sese031001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Sese031001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Sese031001.UnilateralSplit3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Sese031001.GenericIdentification30||XmlElement()||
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

