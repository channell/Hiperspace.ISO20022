# seev.027.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev027001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 {
        # StgInstrCxlReqSts  : ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice
        # StgInstrReqSts  : ISO20022.Seev027001.StandingInstructionStatus1Choice
        # StgInstrGnlInf  : ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1
        # AgtCAStgInstrCxlReqId  : ISO20022.Seev027001.DocumentIdentification8
        # AgtCAStgInstrReqId  : ISO20022.Seev027001.DocumentIdentification8
        # Id  : ISO20022.Seev027001.DocumentIdentification8
    }
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.StandingInstructionStatus1Choice
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.DocumentIdentification8
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.DocumentIdentification8
    ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01 *-- ISO20022.Seev027001.DocumentIdentification8
    class ISO20022.Seev027001.AlternateSecurityIdentification3 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Seev027001.CorporateActionEventType2Code {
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
    class ISO20022.Seev027001.CorporateActionEventType2FormatChoice {
        + Prtry  : ISO20022.Seev027001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev027001.CorporateActionEventType2FormatChoice *-- ISO20022.Seev027001.GenericIdentification13
    class ISO20022.Seev027001.CorporateActionStandingInstructionCancellationProcessingStatus1 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev027001.ProcessedStatus4FormatChoice
    }
    ISO20022.Seev027001.CorporateActionStandingInstructionCancellationProcessingStatus1 *-- ISO20022.Seev027001.ProcessedStatus4FormatChoice
    class ISO20022.Seev027001.CorporateActionStandingInstructionCancellationRejectionStatus1 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev027001.RejectionReason10FormatChoice~
    }
    ISO20022.Seev027001.CorporateActionStandingInstructionCancellationRejectionStatus1 *-- ISO20022.Seev027001.RejectionReason10FormatChoice
    class ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1 {
        + UndrlygScty  : ISO20022.Seev027001.FinancialInstrumentDescription3
        + AcctDtls  : global::System.Collections.Generic.List~ISO20022.Seev027001.IncludedAccount1~
        + ClntStgInstrId  : String
        + InstgPtyId  : ISO20022.Seev027001.PartyIdentification2Choice
        + EvtTp  : global::System.Collections.Generic.List~ISO20022.Seev027001.CorporateActionEventType2FormatChoice~
        + StgInstrTp  : String
    }
    ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1 *-- ISO20022.Seev027001.FinancialInstrumentDescription3
    ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1 *-- ISO20022.Seev027001.IncludedAccount1
    ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1 *-- ISO20022.Seev027001.PartyIdentification2Choice
    ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1 *-- ISO20022.Seev027001.CorporateActionEventType2FormatChoice
    class ISO20022.Seev027001.CorporateActionStandingInstructionProcessingStatus1 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev027001.ProcessedStatus3FormatChoice
    }
    ISO20022.Seev027001.CorporateActionStandingInstructionProcessingStatus1 *-- ISO20022.Seev027001.ProcessedStatus3FormatChoice
    class ISO20022.Seev027001.CorporateActionStandingInstructionRejectionStatus1 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev027001.RejectionReason20FormatChoice~
    }
    ISO20022.Seev027001.CorporateActionStandingInstructionRejectionStatus1 *-- ISO20022.Seev027001.RejectionReason20FormatChoice
    class ISO20022.Seev027001.DocumentIdentification8 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Seev027001.FinancialInstrumentDescription3 {
        + SfkpgPlc  : ISO20022.Seev027001.PartyIdentification2Choice
        + PlcOfListg  : String
        + SctyId  : ISO20022.Seev027001.SecurityIdentification7
    }
    ISO20022.Seev027001.FinancialInstrumentDescription3 *-- ISO20022.Seev027001.PartyIdentification2Choice
    ISO20022.Seev027001.FinancialInstrumentDescription3 *-- ISO20022.Seev027001.SecurityIdentification7
    class ISO20022.Seev027001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev027001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev027001.IncludedAccount1 {
        + InclInd  : String
        + SctiesAcctId  : String
    }
    class ISO20022.Seev027001.NameAndAddress5 {
        + Adr  : ISO20022.Seev027001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev027001.NameAndAddress5 *-- ISO20022.Seev027001.PostalAddress1
    class ISO20022.Seev027001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Seev027001.NameAndAddress5
        + PrtryId  : ISO20022.Seev027001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Seev027001.PartyIdentification2Choice *-- ISO20022.Seev027001.NameAndAddress5
    ISO20022.Seev027001.PartyIdentification2Choice *-- ISO20022.Seev027001.GenericIdentification1
    class ISO20022.Seev027001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev027001.ProcessedStatus3Code {
        PACK = 
        PEND = 
        RECE = 
    }
    class ISO20022.Seev027001.ProcessedStatus3FormatChoice {
        + Prtry  : ISO20022.Seev027001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev027001.ProcessedStatus3FormatChoice *-- ISO20022.Seev027001.GenericIdentification13
    class ISO20022.Seev027001.ProcessedStatus4Code {
        PEND = 
        COMP = 
        RECE = 
    }
    class ISO20022.Seev027001.ProcessedStatus4FormatChoice {
        + Prtry  : ISO20022.Seev027001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev027001.ProcessedStatus4FormatChoice *-- ISO20022.Seev027001.GenericIdentification13
    class ISO20022.Seev027001.RejectionReason10Code {
        FAIL = 
    }
    class ISO20022.Seev027001.RejectionReason10FormatChoice {
        + Prtry  : ISO20022.Seev027001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev027001.RejectionReason10FormatChoice *-- ISO20022.Seev027001.GenericIdentification13
    class ISO20022.Seev027001.RejectionReason20Code {
        NOHO = 
        STAN = 
        CORR = 
        CASA = 
        FAIL = 
    }
    class ISO20022.Seev027001.RejectionReason20FormatChoice {
        + Prtry  : ISO20022.Seev027001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev027001.RejectionReason20FormatChoice *-- ISO20022.Seev027001.GenericIdentification13
    class ISO20022.Seev027001.SecurityIdentification7 {
        + Desc  : String
        + OthrId  : ISO20022.Seev027001.AlternateSecurityIdentification3
        + ISIN  : String
    }
    ISO20022.Seev027001.SecurityIdentification7 *-- ISO20022.Seev027001.AlternateSecurityIdentification3
    class ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice {
        + RjctdSts  : ISO20022.Seev027001.CorporateActionStandingInstructionCancellationRejectionStatus1
        + PrcdSts  : ISO20022.Seev027001.CorporateActionStandingInstructionCancellationProcessingStatus1
    }
    ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice *-- ISO20022.Seev027001.CorporateActionStandingInstructionCancellationRejectionStatus1
    ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice *-- ISO20022.Seev027001.CorporateActionStandingInstructionCancellationProcessingStatus1
    class ISO20022.Seev027001.StandingInstructionStatus1Choice {
        + RjctdSts  : ISO20022.Seev027001.CorporateActionStandingInstructionRejectionStatus1
        + PrcdSts  : ISO20022.Seev027001.CorporateActionStandingInstructionProcessingStatus1
    }
    ISO20022.Seev027001.StandingInstructionStatus1Choice *-- ISO20022.Seev027001.CorporateActionStandingInstructionRejectionStatus1
    ISO20022.Seev027001.StandingInstructionStatus1Choice *-- ISO20022.Seev027001.CorporateActionStandingInstructionProcessingStatus1
    class ISO20022.Seev027001.StandingInstructionType1Code {
        SECU = 
        PAYM = 
        CASH = 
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

## Enum ISO20022.Seev027001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StgInstrCxlReqSts|ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice||XmlElement()||
|#|StgInstrReqSts|ISO20022.Seev027001.StandingInstructionStatus1Choice||XmlElement()||
|#|StgInstrGnlInf|ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1||XmlElement()||
|#|AgtCAStgInstrCxlReqId|ISO20022.Seev027001.DocumentIdentification8||XmlElement()||
|#|AgtCAStgInstrReqId|ISO20022.Seev027001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev027001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StgInstrCxlReqSts),validElement(StgInstrReqSts),validElement(StgInstrGnlInf),validElement(AgtCAStgInstrCxlReqId),validElement(AgtCAStgInstrReqId),validElement(Id),validChoice(StgInstrCxlReqSts,StgInstrReqSts,StgInstrGnlInf,AgtCAStgInstrCxlReqId,AgtCAStgInstrReqId,Id))|

---

## Value ISO20022.Seev027001.AlternateSecurityIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2)"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Enum ISO20022.Seev027001.CorporateActionEventType2Code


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

## Value ISO20022.Seev027001.CorporateActionEventType2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev027001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev027001.CorporateActionStandingInstructionCancellationProcessingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev027001.ProcessedStatus4FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev027001.CorporateActionStandingInstructionCancellationRejectionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev027001.RejectionReason10FormatChoice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Value ISO20022.Seev027001.CorporateActionStandingInstructionGeneralInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev027001.FinancialInstrumentDescription3||XmlElement()||
|+|AcctDtls|global::System.Collections.Generic.List<ISO20022.Seev027001.IncludedAccount1>||XmlElement()||
|+|ClntStgInstrId|String||XmlElement()||
|+|InstgPtyId|ISO20022.Seev027001.PartyIdentification2Choice||XmlElement()||
|+|EvtTp|global::System.Collections.Generic.List<ISO20022.Seev027001.CorporateActionEventType2FormatChoice>||XmlElement()||
|+|StgInstrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validList("""AcctDtls""",AcctDtls),validElement(AcctDtls),validElement(InstgPtyId),validList("""EvtTp""",EvtTp),validElement(EvtTp))|

---

## Value ISO20022.Seev027001.CorporateActionStandingInstructionProcessingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev027001.ProcessedStatus3FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev027001.CorporateActionStandingInstructionRejectionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev027001.RejectionReason20FormatChoice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Type ISO20022.Seev027001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCAStgInstrStsAdvc|ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCAStgInstrStsAdvc))|

---

## Value ISO20022.Seev027001.DocumentIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev027001.FinancialInstrumentDescription3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev027001.PartyIdentification2Choice||XmlElement()||
|+|PlcOfListg|String||XmlElement()||
|+|SctyId|ISO20022.Seev027001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4)"""),validElement(SctyId))|

---

## Value ISO20022.Seev027001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev027001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Seev027001.IncludedAccount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InclInd|String||XmlElement()||
|+|SctiesAcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev027001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev027001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev027001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev027001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev027001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Seev027001.PostalAddress1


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

## Enum ISO20022.Seev027001.ProcessedStatus3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PACK|Int32||XmlEnum("""PACK""")||
||PEND|Int32||XmlEnum("""PEND""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev027001.ProcessedStatus3FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev027001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev027001.ProcessedStatus4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PEND|Int32||XmlEnum("""PEND""")||
||COMP|Int32||XmlEnum("""COMP""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev027001.ProcessedStatus4FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev027001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev027001.RejectionReason10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FAIL|Int32||XmlEnum("""FAIL""")||

---

## Value ISO20022.Seev027001.RejectionReason10FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev027001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev027001.RejectionReason20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOHO|Int32||XmlEnum("""NOHO""")||
||STAN|Int32||XmlEnum("""STAN""")||
||CORR|Int32||XmlEnum("""CORR""")||
||CASA|Int32||XmlEnum("""CASA""")||
||FAIL|Int32||XmlEnum("""FAIL""")||

---

## Value ISO20022.Seev027001.RejectionReason20FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev027001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev027001.SecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|ISO20022.Seev027001.AlternateSecurityIdentification3||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12)"""),validChoice(Desc,OthrId,ISIN))|

---

## Value ISO20022.Seev027001.StandingInstructionCancellationStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev027001.CorporateActionStandingInstructionCancellationRejectionStatus1||XmlElement()||
|+|PrcdSts|ISO20022.Seev027001.CorporateActionStandingInstructionCancellationProcessingStatus1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts))|

---

## Value ISO20022.Seev027001.StandingInstructionStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev027001.CorporateActionStandingInstructionRejectionStatus1||XmlElement()||
|+|PrcdSts|ISO20022.Seev027001.CorporateActionStandingInstructionProcessingStatus1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts))|

---

## Enum ISO20022.Seev027001.StandingInstructionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECU|Int32||XmlEnum("""SECU""")||
||PAYM|Int32||XmlEnum("""PAYM""")||
||CASH|Int32||XmlEnum("""CASH""")||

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

