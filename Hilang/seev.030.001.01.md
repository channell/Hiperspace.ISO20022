# seev.030.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev030001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 {
        # DeactvtnCxlReqSts  : ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice
        # DeactvtnInstrSts  : global::System.Collections.Generic.List~ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1~
        # CorpActnGnlInf  : ISO20022.Seev030001.CorporateActionInformation1
        # AgtCADeactvtnCxlReqId  : ISO20022.Seev030001.DocumentIdentification8
        # AgtCADeactvtnInstrId  : ISO20022.Seev030001.DocumentIdentification8
        # Id  : ISO20022.Seev030001.DocumentIdentification8
    }
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.CorporateActionInformation1
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.DocumentIdentification8
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.DocumentIdentification8
    ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01 *-- ISO20022.Seev030001.DocumentIdentification8
    class ISO20022.Seev030001.AlternateSecurityIdentification3 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Seev030001.CorporateActionDeactivationCancellationProcessingStatus1 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev030001.ProcessedStatus2FormatChoice
    }
    ISO20022.Seev030001.CorporateActionDeactivationCancellationProcessingStatus1 *-- ISO20022.Seev030001.ProcessedStatus2FormatChoice
    class ISO20022.Seev030001.CorporateActionDeactivationCancellationRejectionStatus1 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev030001.RejectionReason7FormatChoice~
    }
    ISO20022.Seev030001.CorporateActionDeactivationCancellationRejectionStatus1 *-- ISO20022.Seev030001.RejectionReason7FormatChoice
    class ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice {
        + RjctdSts  : ISO20022.Seev030001.CorporateActionDeactivationCancellationRejectionStatus1
        + PrcdSts  : ISO20022.Seev030001.CorporateActionDeactivationCancellationProcessingStatus1
    }
    ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice *-- ISO20022.Seev030001.CorporateActionDeactivationCancellationRejectionStatus1
    ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice *-- ISO20022.Seev030001.CorporateActionDeactivationCancellationProcessingStatus1
    class ISO20022.Seev030001.CorporateActionDeactivationInstructionProcessingStatus1 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev030001.ProcessedStatus6FormatChoice
    }
    ISO20022.Seev030001.CorporateActionDeactivationInstructionProcessingStatus1 *-- ISO20022.Seev030001.ProcessedStatus6FormatChoice
    class ISO20022.Seev030001.CorporateActionDeactivationInstructionRejectionStatus1 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev030001.RejectionReason12FormatChoice~
    }
    ISO20022.Seev030001.CorporateActionDeactivationInstructionRejectionStatus1 *-- ISO20022.Seev030001.RejectionReason12FormatChoice
    class ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1 {
        + RjctdSts  : ISO20022.Seev030001.CorporateActionDeactivationInstructionRejectionStatus1
        + PrcdSts  : ISO20022.Seev030001.CorporateActionDeactivationInstructionProcessingStatus1
        + OptnNb  : String
        + OptnTp  : ISO20022.Seev030001.CorporateActionOption1FormatChoice
    }
    ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1 *-- ISO20022.Seev030001.CorporateActionDeactivationInstructionRejectionStatus1
    ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1 *-- ISO20022.Seev030001.CorporateActionDeactivationInstructionProcessingStatus1
    ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1 *-- ISO20022.Seev030001.CorporateActionOption1FormatChoice
    class ISO20022.Seev030001.CorporateActionEventProcessingType1Code {
        REOR = 
        DISN = 
        GENL = 
    }
    class ISO20022.Seev030001.CorporateActionEventProcessingType1FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.CorporateActionEventProcessingType1FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.CorporateActionEventType2Code {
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
    class ISO20022.Seev030001.CorporateActionEventType2FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.CorporateActionEventType2FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.CorporateActionInformation1 {
        + UndrlygScty  : ISO20022.Seev030001.FinancialInstrumentDescription3
        + EvtPrcgTp  : ISO20022.Seev030001.CorporateActionEventProcessingType1FormatChoice
        + MndtryVlntryEvtTp  : ISO20022.Seev030001.CorporateActionMandatoryVoluntary1FormatChoice
        + EvtTp  : ISO20022.Seev030001.CorporateActionEventType2FormatChoice
        + CorpActnPrcgId  : String
        + IssrCorpActnId  : String
        + AgtId  : ISO20022.Seev030001.PartyIdentification2Choice
    }
    ISO20022.Seev030001.CorporateActionInformation1 *-- ISO20022.Seev030001.FinancialInstrumentDescription3
    ISO20022.Seev030001.CorporateActionInformation1 *-- ISO20022.Seev030001.CorporateActionEventProcessingType1FormatChoice
    ISO20022.Seev030001.CorporateActionInformation1 *-- ISO20022.Seev030001.CorporateActionMandatoryVoluntary1FormatChoice
    ISO20022.Seev030001.CorporateActionInformation1 *-- ISO20022.Seev030001.CorporateActionEventType2FormatChoice
    ISO20022.Seev030001.CorporateActionInformation1 *-- ISO20022.Seev030001.PartyIdentification2Choice
    class ISO20022.Seev030001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev030001.CorporateActionMandatoryVoluntary1FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.CorporateActionMandatoryVoluntary1FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.CorporateActionOption1FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.CorporateActionOption1FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.CorporateActionOptionType1Code {
        QINV = 
        OTHR = 
        NOQU = 
        SPLI = 
        SLLE = 
        SECU = 
        OVER = 
        OFFR = 
        NOAC = 
        MPUT = 
        LAPS = 
        EXER = 
        CONY = 
        CONN = 
        CTEN = 
        CEXC = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
    }
    class ISO20022.Seev030001.DocumentIdentification8 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Seev030001.FinancialInstrumentDescription3 {
        + SfkpgPlc  : ISO20022.Seev030001.PartyIdentification2Choice
        + PlcOfListg  : String
        + SctyId  : ISO20022.Seev030001.SecurityIdentification7
    }
    ISO20022.Seev030001.FinancialInstrumentDescription3 *-- ISO20022.Seev030001.PartyIdentification2Choice
    ISO20022.Seev030001.FinancialInstrumentDescription3 *-- ISO20022.Seev030001.SecurityIdentification7
    class ISO20022.Seev030001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev030001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev030001.NameAndAddress5 {
        + Adr  : ISO20022.Seev030001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev030001.NameAndAddress5 *-- ISO20022.Seev030001.PostalAddress1
    class ISO20022.Seev030001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Seev030001.NameAndAddress5
        + PrtryId  : ISO20022.Seev030001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Seev030001.PartyIdentification2Choice *-- ISO20022.Seev030001.NameAndAddress5
    ISO20022.Seev030001.PartyIdentification2Choice *-- ISO20022.Seev030001.GenericIdentification1
    class ISO20022.Seev030001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev030001.ProcessedStatus2Code {
        COMP = 
        RECE = 
    }
    class ISO20022.Seev030001.ProcessedStatus2FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.ProcessedStatus2FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.ProcessedStatus6Code {
        COMP = 
        DEAC = 
        RECE = 
    }
    class ISO20022.Seev030001.ProcessedStatus6FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.ProcessedStatus6FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.RejectionReason12Code {
        NOAP = 
        MICA = 
        SAID = 
        INMV = 
        INPT = 
        INUS = 
        INET = 
        NORO = 
        PEDA = 
        OPTI = 
        MAIN = 
        AGIN = 
        REFI = 
        SAME = 
        FAIL = 
        DEAC = 
    }
    class ISO20022.Seev030001.RejectionReason12FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.RejectionReason12FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.RejectionReason7Code {
        INDT = 
        INDE = 
        INMV = 
        INPT = 
        INUS = 
        INET = 
        DEAO = 
        SAID = 
        AGIN = 
        REFI = 
        INID = 
        PDEA = 
        FAIL = 
        DEAC = 
    }
    class ISO20022.Seev030001.RejectionReason7FormatChoice {
        + Prtry  : ISO20022.Seev030001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev030001.RejectionReason7FormatChoice *-- ISO20022.Seev030001.GenericIdentification13
    class ISO20022.Seev030001.SecurityIdentification7 {
        + Desc  : String
        + OthrId  : ISO20022.Seev030001.AlternateSecurityIdentification3
        + ISIN  : String
    }
    ISO20022.Seev030001.SecurityIdentification7 *-- ISO20022.Seev030001.AlternateSecurityIdentification3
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

## Enum ISO20022.Seev030001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DeactvtnCxlReqSts|ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice||XmlElement()||
|#|DeactvtnInstrSts|global::System.Collections.Generic.List<ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev030001.CorporateActionInformation1||XmlElement()||
|#|AgtCADeactvtnCxlReqId|ISO20022.Seev030001.DocumentIdentification8||XmlElement()||
|#|AgtCADeactvtnInstrId|ISO20022.Seev030001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev030001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DeactvtnCxlReqSts),validRequired("""DeactvtnInstrSts""",DeactvtnInstrSts),validList("""DeactvtnInstrSts""",DeactvtnInstrSts),validElement(DeactvtnInstrSts),validElement(CorpActnGnlInf),validElement(AgtCADeactvtnCxlReqId),validElement(AgtCADeactvtnInstrId),validElement(Id),validChoice(DeactvtnCxlReqSts,DeactvtnInstrSts,CorpActnGnlInf,AgtCADeactvtnCxlReqId,AgtCADeactvtnInstrId,Id))|

---

## Value ISO20022.Seev030001.AlternateSecurityIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2)"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Value ISO20022.Seev030001.CorporateActionDeactivationCancellationProcessingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev030001.ProcessedStatus2FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev030001.CorporateActionDeactivationCancellationRejectionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev030001.RejectionReason7FormatChoice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Value ISO20022.Seev030001.CorporateActionDeactivationCancellationStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev030001.CorporateActionDeactivationCancellationRejectionStatus1||XmlElement()||
|+|PrcdSts|ISO20022.Seev030001.CorporateActionDeactivationCancellationProcessingStatus1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts))|

---

## Value ISO20022.Seev030001.CorporateActionDeactivationInstructionProcessingStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev030001.ProcessedStatus6FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev030001.CorporateActionDeactivationInstructionRejectionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev030001.RejectionReason12FormatChoice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Value ISO20022.Seev030001.CorporateActionDeactivationInstructionStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev030001.CorporateActionDeactivationInstructionRejectionStatus1||XmlElement()||
|+|PrcdSts|ISO20022.Seev030001.CorporateActionDeactivationInstructionProcessingStatus1||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|OptnTp|ISO20022.Seev030001.CorporateActionOption1FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""),validElement(OptnTp),validChoice(RjctdSts,PrcdSts,OptnNb,OptnTp))|

---

## Enum ISO20022.Seev030001.CorporateActionEventProcessingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||DISN|Int32||XmlEnum("""DISN""")||
||GENL|Int32||XmlEnum("""GENL""")||

---

## Value ISO20022.Seev030001.CorporateActionEventProcessingType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev030001.CorporateActionEventType2Code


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

## Value ISO20022.Seev030001.CorporateActionEventType2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev030001.CorporateActionInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev030001.FinancialInstrumentDescription3||XmlElement()||
|+|EvtPrcgTp|ISO20022.Seev030001.CorporateActionEventProcessingType1FormatChoice||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev030001.CorporateActionMandatoryVoluntary1FormatChoice||XmlElement()||
|+|EvtTp|ISO20022.Seev030001.CorporateActionEventType2FormatChoice||XmlElement()||
|+|CorpActnPrcgId|String||XmlElement()||
|+|IssrCorpActnId|String||XmlElement()||
|+|AgtId|ISO20022.Seev030001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validElement(EvtPrcgTp),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validElement(AgtId))|

---

## Enum ISO20022.Seev030001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev030001.CorporateActionMandatoryVoluntary1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev030001.CorporateActionOption1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev030001.CorporateActionOptionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||QINV|Int32||XmlEnum("""QINV""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||SPLI|Int32||XmlEnum("""SPLI""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||

---

## Type ISO20022.Seev030001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCADeactvtnStsAdvc|ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCADeactvtnStsAdvc))|

---

## Value ISO20022.Seev030001.DocumentIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev030001.FinancialInstrumentDescription3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev030001.PartyIdentification2Choice||XmlElement()||
|+|PlcOfListg|String||XmlElement()||
|+|SctyId|ISO20022.Seev030001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4)"""),validElement(SctyId))|

---

## Value ISO20022.Seev030001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev030001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Seev030001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev030001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev030001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev030001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev030001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Seev030001.PostalAddress1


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

## Enum ISO20022.Seev030001.ProcessedStatus2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMP|Int32||XmlEnum("""COMP""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev030001.ProcessedStatus2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev030001.ProcessedStatus6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMP|Int32||XmlEnum("""COMP""")||
||DEAC|Int32||XmlEnum("""DEAC""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev030001.ProcessedStatus6FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev030001.RejectionReason12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOAP|Int32||XmlEnum("""NOAP""")||
||MICA|Int32||XmlEnum("""MICA""")||
||SAID|Int32||XmlEnum("""SAID""")||
||INMV|Int32||XmlEnum("""INMV""")||
||INPT|Int32||XmlEnum("""INPT""")||
||INUS|Int32||XmlEnum("""INUS""")||
||INET|Int32||XmlEnum("""INET""")||
||NORO|Int32||XmlEnum("""NORO""")||
||PEDA|Int32||XmlEnum("""PEDA""")||
||OPTI|Int32||XmlEnum("""OPTI""")||
||MAIN|Int32||XmlEnum("""MAIN""")||
||AGIN|Int32||XmlEnum("""AGIN""")||
||REFI|Int32||XmlEnum("""REFI""")||
||SAME|Int32||XmlEnum("""SAME""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||DEAC|Int32||XmlEnum("""DEAC""")||

---

## Value ISO20022.Seev030001.RejectionReason12FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev030001.RejectionReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INDT|Int32||XmlEnum("""INDT""")||
||INDE|Int32||XmlEnum("""INDE""")||
||INMV|Int32||XmlEnum("""INMV""")||
||INPT|Int32||XmlEnum("""INPT""")||
||INUS|Int32||XmlEnum("""INUS""")||
||INET|Int32||XmlEnum("""INET""")||
||DEAO|Int32||XmlEnum("""DEAO""")||
||SAID|Int32||XmlEnum("""SAID""")||
||AGIN|Int32||XmlEnum("""AGIN""")||
||REFI|Int32||XmlEnum("""REFI""")||
||INID|Int32||XmlEnum("""INID""")||
||PDEA|Int32||XmlEnum("""PDEA""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||DEAC|Int32||XmlEnum("""DEAC""")||

---

## Value ISO20022.Seev030001.RejectionReason7FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev030001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev030001.SecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|ISO20022.Seev030001.AlternateSecurityIdentification3||XmlElement()||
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

