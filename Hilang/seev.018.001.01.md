# seev.018.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev018001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 {
        # IndvMvmntSts  : global::System.Collections.Generic.List~ISO20022.Seev018001.IndividualMovementStatus1~
        # GblMvmntSts  : ISO20022.Seev018001.GlobalDistributionStatus1
        # CorpActnGnlInf  : ISO20022.Seev018001.CorporateActionInformation1
        # AgtCAGblDstrbtnAuthstnReqId  : ISO20022.Seev018001.DocumentIdentification8
        # Id  : ISO20022.Seev018001.DocumentIdentification8
    }
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.IndividualMovementStatus1
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.GlobalDistributionStatus1
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.CorporateActionInformation1
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.DocumentIdentification8
    ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01 *-- ISO20022.Seev018001.DocumentIdentification8
    class ISO20022.Seev018001.AlternateSecurityIdentification3 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Seev018001.CorporateActionEventProcessingType1Code {
        REOR = 
        DISN = 
        GENL = 
    }
    class ISO20022.Seev018001.CorporateActionEventProcessingType1FormatChoice {
        + Prtry  : ISO20022.Seev018001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev018001.CorporateActionEventProcessingType1FormatChoice *-- ISO20022.Seev018001.GenericIdentification13
    class ISO20022.Seev018001.CorporateActionEventType2Code {
        OTHR = 
        WTRC = 
        WRTH = 
        TREC = 
        TEND = 
        SUSP = 
        SPLR = 
        SPLF = 
        SOFF = 
        SMAL = 
        SHPR = 
        RHTS = 
        RHDI = 
        REMK = 
        REDO = 
        REDM = 
        PRIO = 
        PRII = 
        PRED = 
        PPMT = 
        PLAC = 
        PINK = 
        PDEF = 
        PCAL = 
        PARI = 
        ODLT = 
        MRGR = 
        MCAL = 
        LIQU = 
        INTR = 
        INCR = 
        EXWA = 
        EXTM = 
        EXRI = 
        EXOF = 
        DVSE = 
        DVSC = 
        DVOP = 
        DVCA = 
        DTCH = 
        DSCL = 
        DRIP = 
        DRAW = 
        DLST = 
        DFLT = 
        DETI = 
        DECR = 
        COOP = 
        CONV = 
        CONS = 
        CLSA = 
        CHAN = 
        CERT = 
        CAPI = 
        CAPG = 
        BRUP = 
        BPUT = 
        BONU = 
        BIDS = 
        ATTI = 
        ACTV = 
    }
    class ISO20022.Seev018001.CorporateActionEventType2FormatChoice {
        + Prtry  : ISO20022.Seev018001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev018001.CorporateActionEventType2FormatChoice *-- ISO20022.Seev018001.GenericIdentification13
    class ISO20022.Seev018001.CorporateActionInformation1 {
        + UndrlygScty  : ISO20022.Seev018001.FinancialInstrumentDescription3
        + EvtPrcgTp  : ISO20022.Seev018001.CorporateActionEventProcessingType1FormatChoice
        + MndtryVlntryEvtTp  : ISO20022.Seev018001.CorporateActionMandatoryVoluntary1FormatChoice
        + EvtTp  : ISO20022.Seev018001.CorporateActionEventType2FormatChoice
        + CorpActnPrcgId  : String
        + IssrCorpActnId  : String
        + AgtId  : ISO20022.Seev018001.PartyIdentification2Choice
    }
    ISO20022.Seev018001.CorporateActionInformation1 *-- ISO20022.Seev018001.FinancialInstrumentDescription3
    ISO20022.Seev018001.CorporateActionInformation1 *-- ISO20022.Seev018001.CorporateActionEventProcessingType1FormatChoice
    ISO20022.Seev018001.CorporateActionInformation1 *-- ISO20022.Seev018001.CorporateActionMandatoryVoluntary1FormatChoice
    ISO20022.Seev018001.CorporateActionInformation1 *-- ISO20022.Seev018001.CorporateActionEventType2FormatChoice
    ISO20022.Seev018001.CorporateActionInformation1 *-- ISO20022.Seev018001.PartyIdentification2Choice
    class ISO20022.Seev018001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev018001.CorporateActionMandatoryVoluntary1FormatChoice {
        + Prtry  : ISO20022.Seev018001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev018001.CorporateActionMandatoryVoluntary1FormatChoice *-- ISO20022.Seev018001.GenericIdentification13
    class ISO20022.Seev018001.DistributionProcessingStatus1 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev018001.ProcessedStatus3FormatChoice
    }
    ISO20022.Seev018001.DistributionProcessingStatus1 *-- ISO20022.Seev018001.ProcessedStatus3FormatChoice
    class ISO20022.Seev018001.DistributionRejectionStatus1 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev018001.RejectionReason19FormatChoice~
    }
    ISO20022.Seev018001.DistributionRejectionStatus1 *-- ISO20022.Seev018001.RejectionReason19FormatChoice
    class ISO20022.Seev018001.DocumentIdentification8 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Seev018001.FinancialInstrumentDescription3 {
        + SfkpgPlc  : ISO20022.Seev018001.PartyIdentification2Choice
        + PlcOfListg  : String
        + SctyId  : ISO20022.Seev018001.SecurityIdentification7
    }
    ISO20022.Seev018001.FinancialInstrumentDescription3 *-- ISO20022.Seev018001.PartyIdentification2Choice
    ISO20022.Seev018001.FinancialInstrumentDescription3 *-- ISO20022.Seev018001.SecurityIdentification7
    class ISO20022.Seev018001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev018001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev018001.GlobalDistributionStatus1 {
        + RjctdSts  : ISO20022.Seev018001.DistributionRejectionStatus1
        + PrcdSts  : ISO20022.Seev018001.DistributionProcessingStatus1
    }
    ISO20022.Seev018001.GlobalDistributionStatus1 *-- ISO20022.Seev018001.DistributionRejectionStatus1
    ISO20022.Seev018001.GlobalDistributionStatus1 *-- ISO20022.Seev018001.DistributionProcessingStatus1
    class ISO20022.Seev018001.IndividualMovementStatus1 {
        + RjctdSts  : ISO20022.Seev018001.DistributionRejectionStatus1
        + PrcdSts  : ISO20022.Seev018001.MovementProcessingStatus1
        + MvmntId  : String
    }
    ISO20022.Seev018001.IndividualMovementStatus1 *-- ISO20022.Seev018001.DistributionRejectionStatus1
    ISO20022.Seev018001.IndividualMovementStatus1 *-- ISO20022.Seev018001.MovementProcessingStatus1
    class ISO20022.Seev018001.MovementProcessingStatus1 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev018001.ProcessedStatus3FormatChoice
    }
    ISO20022.Seev018001.MovementProcessingStatus1 *-- ISO20022.Seev018001.ProcessedStatus3FormatChoice
    class ISO20022.Seev018001.NameAndAddress5 {
        + Adr  : ISO20022.Seev018001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev018001.NameAndAddress5 *-- ISO20022.Seev018001.PostalAddress1
    class ISO20022.Seev018001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Seev018001.NameAndAddress5
        + PrtryId  : ISO20022.Seev018001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Seev018001.PartyIdentification2Choice *-- ISO20022.Seev018001.NameAndAddress5
    ISO20022.Seev018001.PartyIdentification2Choice *-- ISO20022.Seev018001.GenericIdentification1
    class ISO20022.Seev018001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev018001.ProcessedStatus3Code {
        PACK = 
        PEND = 
        RECE = 
    }
    class ISO20022.Seev018001.ProcessedStatus3FormatChoice {
        + Prtry  : ISO20022.Seev018001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev018001.ProcessedStatus3FormatChoice *-- ISO20022.Seev018001.GenericIdentification13
    class ISO20022.Seev018001.RejectionReason19Code {
        FAIL = 
    }
    class ISO20022.Seev018001.RejectionReason19FormatChoice {
        + Prtry  : ISO20022.Seev018001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev018001.RejectionReason19FormatChoice *-- ISO20022.Seev018001.GenericIdentification13
    class ISO20022.Seev018001.SecurityIdentification7 {
        + Desc  : String
        + OthrId  : ISO20022.Seev018001.AlternateSecurityIdentification3
        + ISIN  : String
    }
    ISO20022.Seev018001.SecurityIdentification7 *-- ISO20022.Seev018001.AlternateSecurityIdentification3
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

## Enum ISO20022.Seev018001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|IndvMvmntSts|global::System.Collections.Generic.List<ISO20022.Seev018001.IndividualMovementStatus1>||XmlElement()||
|#|GblMvmntSts|ISO20022.Seev018001.GlobalDistributionStatus1||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev018001.CorporateActionInformation1||XmlElement()||
|#|AgtCAGblDstrbtnAuthstnReqId|ISO20022.Seev018001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev018001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""IndvMvmntSts""",IndvMvmntSts),validList("""IndvMvmntSts""",IndvMvmntSts),validElement(IndvMvmntSts),validElement(GblMvmntSts),validElement(CorpActnGnlInf),validElement(AgtCAGblDstrbtnAuthstnReqId),validElement(Id),validChoice(IndvMvmntSts,GblMvmntSts,CorpActnGnlInf,AgtCAGblDstrbtnAuthstnReqId,Id))|

---

## Value ISO20022.Seev018001.AlternateSecurityIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2)"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Enum ISO20022.Seev018001.CorporateActionEventProcessingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||DISN|Int32||XmlEnum("""DISN""")||
||GENL|Int32||XmlEnum("""GENL""")||

---

## Value ISO20022.Seev018001.CorporateActionEventProcessingType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev018001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev018001.CorporateActionEventType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||WTRC|Int32||XmlEnum("""WTRC""")||
||WRTH|Int32||XmlEnum("""WRTH""")||
||TREC|Int32||XmlEnum("""TREC""")||
||TEND|Int32||XmlEnum("""TEND""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||SPLR|Int32||XmlEnum("""SPLR""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||SMAL|Int32||XmlEnum("""SMAL""")||
||SHPR|Int32||XmlEnum("""SHPR""")||
||RHTS|Int32||XmlEnum("""RHTS""")||
||RHDI|Int32||XmlEnum("""RHDI""")||
||REMK|Int32||XmlEnum("""REMK""")||
||REDO|Int32||XmlEnum("""REDO""")||
||REDM|Int32||XmlEnum("""REDM""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||PRII|Int32||XmlEnum("""PRII""")||
||PRED|Int32||XmlEnum("""PRED""")||
||PPMT|Int32||XmlEnum("""PPMT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PINK|Int32||XmlEnum("""PINK""")||
||PDEF|Int32||XmlEnum("""PDEF""")||
||PCAL|Int32||XmlEnum("""PCAL""")||
||PARI|Int32||XmlEnum("""PARI""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||MRGR|Int32||XmlEnum("""MRGR""")||
||MCAL|Int32||XmlEnum("""MCAL""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCR|Int32||XmlEnum("""INCR""")||
||EXWA|Int32||XmlEnum("""EXWA""")||
||EXTM|Int32||XmlEnum("""EXTM""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||DSCL|Int32||XmlEnum("""DSCL""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DLST|Int32||XmlEnum("""DLST""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||DETI|Int32||XmlEnum("""DETI""")||
||DECR|Int32||XmlEnum("""DECR""")||
||COOP|Int32||XmlEnum("""COOP""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CONS|Int32||XmlEnum("""CONS""")||
||CLSA|Int32||XmlEnum("""CLSA""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||CERT|Int32||XmlEnum("""CERT""")||
||CAPI|Int32||XmlEnum("""CAPI""")||
||CAPG|Int32||XmlEnum("""CAPG""")||
||BRUP|Int32||XmlEnum("""BRUP""")||
||BPUT|Int32||XmlEnum("""BPUT""")||
||BONU|Int32||XmlEnum("""BONU""")||
||BIDS|Int32||XmlEnum("""BIDS""")||
||ATTI|Int32||XmlEnum("""ATTI""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Value ISO20022.Seev018001.CorporateActionEventType2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev018001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev018001.CorporateActionInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev018001.FinancialInstrumentDescription3||XmlElement()||
|+|EvtPrcgTp|ISO20022.Seev018001.CorporateActionEventProcessingType1FormatChoice||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev018001.CorporateActionMandatoryVoluntary1FormatChoice||XmlElement()||
|+|EvtTp|ISO20022.Seev018001.CorporateActionEventType2FormatChoice||XmlElement()||
|+|CorpActnPrcgId|String||XmlElement()||
|+|IssrCorpActnId|String||XmlElement()||
|+|AgtId|ISO20022.Seev018001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validElement(EvtPrcgTp),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validElement(AgtId))|

---

## Enum ISO20022.Seev018001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev018001.CorporateActionMandatoryVoluntary1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev018001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev018001.DistributionProcessingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev018001.ProcessedStatus3FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev018001.DistributionRejectionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev018001.RejectionReason19FormatChoice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Type ISO20022.Seev018001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCAGblDstrbtnStsAdvc|ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCAGblDstrbtnStsAdvc))|

---

## Value ISO20022.Seev018001.DocumentIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev018001.FinancialInstrumentDescription3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev018001.PartyIdentification2Choice||XmlElement()||
|+|PlcOfListg|String||XmlElement()||
|+|SctyId|ISO20022.Seev018001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4)"""),validElement(SctyId))|

---

## Value ISO20022.Seev018001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev018001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Seev018001.GlobalDistributionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev018001.DistributionRejectionStatus1||XmlElement()||
|+|PrcdSts|ISO20022.Seev018001.DistributionProcessingStatus1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts))|

---

## Value ISO20022.Seev018001.IndividualMovementStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev018001.DistributionRejectionStatus1||XmlElement()||
|+|PrcdSts|ISO20022.Seev018001.MovementProcessingStatus1||XmlElement()||
|+|MvmntId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts,MvmntId))|

---

## Value ISO20022.Seev018001.MovementProcessingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev018001.ProcessedStatus3FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev018001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev018001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev018001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev018001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev018001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Seev018001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Enum ISO20022.Seev018001.ProcessedStatus3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PACK|Int32||XmlEnum("""PACK""")||
||PEND|Int32||XmlEnum("""PEND""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev018001.ProcessedStatus3FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev018001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev018001.RejectionReason19Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FAIL|Int32||XmlEnum("""FAIL""")||

---

## Value ISO20022.Seev018001.RejectionReason19FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev018001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev018001.SecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|ISO20022.Seev018001.AlternateSecurityIdentification3||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12)"""),validChoice(Desc,OthrId,ISIN))|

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

