# seev.011.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev011001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev011001.AgentCANotificationStatusAdviceV03 {
        # CorpActnGnlInf  : ISO20022.Seev011001.CorporateActionGeneralInformation175
        # AgtDocIdAndSts  : ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice
    }
    ISO20022.Seev011001.AgentCANotificationStatusAdviceV03 *-- ISO20022.Seev011001.CorporateActionGeneralInformation175
    ISO20022.Seev011001.AgentCANotificationStatusAdviceV03 *-- ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice
    class ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice {
        + AgtCANtfctnCxlReqIdAndSts  : ISO20022.Seev011001.AgentNotificationCancellationIdentificationAndStatus1
        + AgtCANtfctnAdvcIdAndSts  : ISO20022.Seev011001.AgentNotificationIdentificationAndStatus1
    }
    ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice *-- ISO20022.Seev011001.AgentNotificationCancellationIdentificationAndStatus1
    ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice *-- ISO20022.Seev011001.AgentNotificationIdentificationAndStatus1
    class ISO20022.Seev011001.AgentNotificationCancellationIdentificationAndStatus1 {
        + Sts  : ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice
        + CreDtTm  : DateTime
        + Id  : String
    }
    ISO20022.Seev011001.AgentNotificationCancellationIdentificationAndStatus1 *-- ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice
    class ISO20022.Seev011001.AgentNotificationIdentificationAndStatus1 {
        + Sts  : ISO20022.Seev011001.NotificationAdviceStatus2Choice
        + CreDtTm  : DateTime
        + Id  : String
    }
    ISO20022.Seev011001.AgentNotificationIdentificationAndStatus1 *-- ISO20022.Seev011001.NotificationAdviceStatus2Choice
    class ISO20022.Seev011001.CorporateActionEventProcessingType2Code {
        REOR = 
        REDM = 
        GENL = 
        DISN = 
    }
    class ISO20022.Seev011001.CorporateActionEventProcessingType4Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.CorporateActionEventProcessingType4Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.CorporateActionEventType107Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.CorporateActionEventType107Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.CorporateActionEventType35Code {
        RCLA = 
        TNDP = 
        INFO = 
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
    class ISO20022.Seev011001.CorporateActionGeneralInformation175 {
        + UndrlygScty  : ISO20022.Seev011001.FinancialInstrumentDescription5
        + MndtryVlntryEvtTp  : ISO20022.Seev011001.CorporateActionMandatoryVoluntary3Choice
        + EvtTp  : ISO20022.Seev011001.CorporateActionEventType107Choice
        + EvtPrcgTp  : ISO20022.Seev011001.CorporateActionEventProcessingType4Choice
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
        + AgtId  : ISO20022.Seev011001.PartyIdentification129Choice
    }
    ISO20022.Seev011001.CorporateActionGeneralInformation175 *-- ISO20022.Seev011001.FinancialInstrumentDescription5
    ISO20022.Seev011001.CorporateActionGeneralInformation175 *-- ISO20022.Seev011001.CorporateActionMandatoryVoluntary3Choice
    ISO20022.Seev011001.CorporateActionGeneralInformation175 *-- ISO20022.Seev011001.CorporateActionEventType107Choice
    ISO20022.Seev011001.CorporateActionGeneralInformation175 *-- ISO20022.Seev011001.CorporateActionEventProcessingType4Choice
    ISO20022.Seev011001.CorporateActionGeneralInformation175 *-- ISO20022.Seev011001.PartyIdentification129Choice
    class ISO20022.Seev011001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev011001.CorporateActionMandatoryVoluntary3Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.CorporateActionMandatoryVoluntary3Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.FinancialInstrumentDescription5 {
        + SfkpgPlc  : ISO20022.Seev011001.SafekeepingPlaceFormat42Choice
        + PlcOfListg  : ISO20022.Seev011001.MarketIdentification3Choice
        + FinInstrmId  : ISO20022.Seev011001.SecurityIdentification19
    }
    ISO20022.Seev011001.FinancialInstrumentDescription5 *-- ISO20022.Seev011001.SafekeepingPlaceFormat42Choice
    ISO20022.Seev011001.FinancialInstrumentDescription5 *-- ISO20022.Seev011001.MarketIdentification3Choice
    ISO20022.Seev011001.FinancialInstrumentDescription5 *-- ISO20022.Seev011001.SecurityIdentification19
    class ISO20022.Seev011001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev011001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev011001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev011001.GenericIdentification30
    }
    ISO20022.Seev011001.GenericIdentification78 *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev011001.MarketIdentification3Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Seev011001.NameAndAddress5 {
        + Adr  : ISO20022.Seev011001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev011001.NameAndAddress5 *-- ISO20022.Seev011001.PostalAddress1
    class ISO20022.Seev011001.NotificationAdviceStatus2Choice {
        + RjctdSts  : ISO20022.Seev011001.NotificationRejectionReason2
        + PrcdSts  : ISO20022.Seev011001.NotificationProcessingStatus2
    }
    ISO20022.Seev011001.NotificationAdviceStatus2Choice *-- ISO20022.Seev011001.NotificationRejectionReason2
    ISO20022.Seev011001.NotificationAdviceStatus2Choice *-- ISO20022.Seev011001.NotificationProcessingStatus2
    class ISO20022.Seev011001.NotificationCancellationProcessingStatus2 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev011001.ProcessedStatus2Format1Choice
    }
    ISO20022.Seev011001.NotificationCancellationProcessingStatus2 *-- ISO20022.Seev011001.ProcessedStatus2Format1Choice
    class ISO20022.Seev011001.NotificationCancellationRejectionReason2 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev011001.RejectionReason11Format1Choice~
    }
    ISO20022.Seev011001.NotificationCancellationRejectionReason2 *-- ISO20022.Seev011001.RejectionReason11Format1Choice
    class ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice {
        + RjctdSts  : ISO20022.Seev011001.NotificationCancellationRejectionReason2
        + PrcdSts  : ISO20022.Seev011001.NotificationCancellationProcessingStatus2
    }
    ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice *-- ISO20022.Seev011001.NotificationCancellationRejectionReason2
    ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice *-- ISO20022.Seev011001.NotificationCancellationProcessingStatus2
    class ISO20022.Seev011001.NotificationProcessingStatus2 {
        + AddtlInf  : String
        + Sts  : ISO20022.Seev011001.ProcessedStatus1Format1Choice
    }
    ISO20022.Seev011001.NotificationProcessingStatus2 *-- ISO20022.Seev011001.ProcessedStatus1Format1Choice
    class ISO20022.Seev011001.NotificationRejectionReason2 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev011001.RejectionReason6Format1Choice~
    }
    ISO20022.Seev011001.NotificationRejectionReason2 *-- ISO20022.Seev011001.RejectionReason6Format1Choice
    class ISO20022.Seev011001.OtherIdentification1 {
        + Tp  : ISO20022.Seev011001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev011001.OtherIdentification1 *-- ISO20022.Seev011001.IdentificationSource3Choice
    class ISO20022.Seev011001.PartyIdentification129Choice {
        + LEI  : String
        + NmAndAdr  : ISO20022.Seev011001.NameAndAddress5
        + PrtryId  : ISO20022.Seev011001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev011001.PartyIdentification129Choice *-- ISO20022.Seev011001.NameAndAddress5
    ISO20022.Seev011001.PartyIdentification129Choice *-- ISO20022.Seev011001.GenericIdentification36
    class ISO20022.Seev011001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev011001.ProcessedStatus1Format1Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.ProcessedStatus1Format1Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.ProcessedStatus2Code {
        COMP = 
        RECE = 
    }
    class ISO20022.Seev011001.ProcessedStatus2Format1Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.ProcessedStatus2Format1Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.ProcessedStatus7Code {
        PEND = 
        PACK = 
        WARN = 
        SNAV = 
        SENT = 
        RECE = 
    }
    class ISO20022.Seev011001.RejectionReason11Format1Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.RejectionReason11Format1Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.RejectionReason6Format1Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev011001.RejectionReason6Format1Choice *-- ISO20022.Seev011001.GenericIdentification30
    class ISO20022.Seev011001.RejectionReason80Code {
        ISSC = 
        ISSR = 
        ROUN = 
        PBAS = 
        FRAC = 
        IDIS = 
        MDIS = 
        CINL = 
        PTYP = 
        SERT = 
        CSRT = 
        UNSP = 
        SUCH = 
        SUPR = 
        PRCH = 
        MPRI = 
        ODLT = 
        MFCF = 
        COND = 
        BACK = 
        SFEE = 
        RITR = 
        OVFL = 
        OVCH = 
        OVPR = 
        LAST = 
        FIRS = 
        MAXP = 
        MINP = 
        BIDI = 
        PROR = 
        SECT = 
        VALU = 
        ACRU = 
        RDTE = 
        PERI = 
        DISP = 
        AGID = 
        BDAY = 
        ELIG = 
        NPAT = 
        NOAC = 
        RESU = 
        STAR = 
        ENDP = 
        SECO = 
        XRAT = 
        DFLT = 
        MCER = 
        GAMN = 
        FAIL = 
        PDAY = 
    }
    class ISO20022.Seev011001.RejectionReason81Code {
        DPRG = 
        DCAN = 
        REFI = 
        FAIL = 
    }
    class ISO20022.Seev011001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev011001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev011001.SafekeepingPlaceFormat42Choice {
        + Prtry  : ISO20022.Seev011001.GenericIdentification78
        + TpAndId  : ISO20022.Seev011001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev011001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Seev011001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev011001.GenericIdentification78
    ISO20022.Seev011001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev011001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev011001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev011001.SafekeepingPlaceTypeAndText6
    class ISO20022.Seev011001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev011001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev011001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev011001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev011001.SecurityIdentification19 *-- ISO20022.Seev011001.OtherIdentification1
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

## Enum ISO20022.Seev011001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev011001.AgentCANotificationStatusAdviceV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CorpActnGnlInf|ISO20022.Seev011001.CorporateActionGeneralInformation175||XmlElement()||
|#|AgtDocIdAndSts|ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnGnlInf),validElement(AgtDocIdAndSts))|

---

## Value ISO20022.Seev011001.AgentDocumentIdentificationAndStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCANtfctnCxlReqIdAndSts|ISO20022.Seev011001.AgentNotificationCancellationIdentificationAndStatus1||XmlElement()||
|+|AgtCANtfctnAdvcIdAndSts|ISO20022.Seev011001.AgentNotificationIdentificationAndStatus1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCANtfctnCxlReqIdAndSts),validElement(AgtCANtfctnAdvcIdAndSts),validChoice(AgtCANtfctnCxlReqIdAndSts,AgtCANtfctnAdvcIdAndSts))|

---

## Value ISO20022.Seev011001.AgentNotificationCancellationIdentificationAndStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sts|ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev011001.AgentNotificationIdentificationAndStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sts|ISO20022.Seev011001.NotificationAdviceStatus2Choice||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Enum ISO20022.Seev011001.CorporateActionEventProcessingType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||REDM|Int32||XmlEnum("""REDM""")||
||GENL|Int32||XmlEnum("""GENL""")||
||DISN|Int32||XmlEnum("""DISN""")||

---

## Value ISO20022.Seev011001.CorporateActionEventProcessingType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev011001.CorporateActionEventType107Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev011001.CorporateActionEventType35Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RCLA|Int32||XmlEnum("""RCLA""")||
||TNDP|Int32||XmlEnum("""TNDP""")||
||INFO|Int32||XmlEnum("""INFO""")||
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

## Value ISO20022.Seev011001.CorporateActionGeneralInformation175


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev011001.FinancialInstrumentDescription5||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev011001.CorporateActionMandatoryVoluntary3Choice||XmlElement()||
|+|EvtTp|ISO20022.Seev011001.CorporateActionEventType107Choice||XmlElement()||
|+|EvtPrcgTp|ISO20022.Seev011001.CorporateActionEventProcessingType4Choice||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|AgtId|ISO20022.Seev011001.PartyIdentification129Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validElement(EvtPrcgTp),validElement(AgtId))|

---

## Enum ISO20022.Seev011001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev011001.CorporateActionMandatoryVoluntary3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev011001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCANtfctnStsAdvc|ISO20022.Seev011001.AgentCANotificationStatusAdviceV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCANtfctnStsAdvc))|

---

## Value ISO20022.Seev011001.FinancialInstrumentDescription5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev011001.SafekeepingPlaceFormat42Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Seev011001.MarketIdentification3Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Seev011001.SecurityIdentification19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validElement(PlcOfListg),validElement(FinInstrmId))|

---

## Value ISO20022.Seev011001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev011001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev011001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev011001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev011001.MarketIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4)"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Seev011001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev011001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Seev011001.NotificationAdviceStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev011001.NotificationRejectionReason2||XmlElement()||
|+|PrcdSts|ISO20022.Seev011001.NotificationProcessingStatus2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts))|

---

## Value ISO20022.Seev011001.NotificationCancellationProcessingStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev011001.ProcessedStatus2Format1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev011001.NotificationCancellationRejectionReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev011001.RejectionReason11Format1Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Value ISO20022.Seev011001.NotificationCancellationRequestStatus2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdSts|ISO20022.Seev011001.NotificationCancellationRejectionReason2||XmlElement()||
|+|PrcdSts|ISO20022.Seev011001.NotificationCancellationProcessingStatus2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctdSts),validElement(PrcdSts),validChoice(RjctdSts,PrcdSts))|

---

## Value ISO20022.Seev011001.NotificationProcessingStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Sts|ISO20022.Seev011001.ProcessedStatus1Format1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sts))|

---

## Value ISO20022.Seev011001.NotificationRejectionReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev011001.RejectionReason6Format1Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn))|

---

## Value ISO20022.Seev011001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev011001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev011001.PartyIdentification129Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev011001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev011001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(LEI,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Seev011001.PostalAddress1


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

## Value ISO20022.Seev011001.ProcessedStatus1Format1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev011001.ProcessedStatus2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMP|Int32||XmlEnum("""COMP""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev011001.ProcessedStatus2Format1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev011001.ProcessedStatus7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PEND|Int32||XmlEnum("""PEND""")||
||PACK|Int32||XmlEnum("""PACK""")||
||WARN|Int32||XmlEnum("""WARN""")||
||SNAV|Int32||XmlEnum("""SNAV""")||
||SENT|Int32||XmlEnum("""SENT""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Seev011001.RejectionReason11Format1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev011001.RejectionReason6Format1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev011001.RejectionReason80Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ISSC|Int32||XmlEnum("""ISSC""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ROUN|Int32||XmlEnum("""ROUN""")||
||PBAS|Int32||XmlEnum("""PBAS""")||
||FRAC|Int32||XmlEnum("""FRAC""")||
||IDIS|Int32||XmlEnum("""IDIS""")||
||MDIS|Int32||XmlEnum("""MDIS""")||
||CINL|Int32||XmlEnum("""CINL""")||
||PTYP|Int32||XmlEnum("""PTYP""")||
||SERT|Int32||XmlEnum("""SERT""")||
||CSRT|Int32||XmlEnum("""CSRT""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||SUCH|Int32||XmlEnum("""SUCH""")||
||SUPR|Int32||XmlEnum("""SUPR""")||
||PRCH|Int32||XmlEnum("""PRCH""")||
||MPRI|Int32||XmlEnum("""MPRI""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||MFCF|Int32||XmlEnum("""MFCF""")||
||COND|Int32||XmlEnum("""COND""")||
||BACK|Int32||XmlEnum("""BACK""")||
||SFEE|Int32||XmlEnum("""SFEE""")||
||RITR|Int32||XmlEnum("""RITR""")||
||OVFL|Int32||XmlEnum("""OVFL""")||
||OVCH|Int32||XmlEnum("""OVCH""")||
||OVPR|Int32||XmlEnum("""OVPR""")||
||LAST|Int32||XmlEnum("""LAST""")||
||FIRS|Int32||XmlEnum("""FIRS""")||
||MAXP|Int32||XmlEnum("""MAXP""")||
||MINP|Int32||XmlEnum("""MINP""")||
||BIDI|Int32||XmlEnum("""BIDI""")||
||PROR|Int32||XmlEnum("""PROR""")||
||SECT|Int32||XmlEnum("""SECT""")||
||VALU|Int32||XmlEnum("""VALU""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||RDTE|Int32||XmlEnum("""RDTE""")||
||PERI|Int32||XmlEnum("""PERI""")||
||DISP|Int32||XmlEnum("""DISP""")||
||AGID|Int32||XmlEnum("""AGID""")||
||BDAY|Int32||XmlEnum("""BDAY""")||
||ELIG|Int32||XmlEnum("""ELIG""")||
||NPAT|Int32||XmlEnum("""NPAT""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||RESU|Int32||XmlEnum("""RESU""")||
||STAR|Int32||XmlEnum("""STAR""")||
||ENDP|Int32||XmlEnum("""ENDP""")||
||SECO|Int32||XmlEnum("""SECO""")||
||XRAT|Int32||XmlEnum("""XRAT""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||MCER|Int32||XmlEnum("""MCER""")||
||GAMN|Int32||XmlEnum("""GAMN""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||PDAY|Int32||XmlEnum("""PDAY""")||

---

## Enum ISO20022.Seev011001.RejectionReason81Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DPRG|Int32||XmlEnum("""DPRG""")||
||DCAN|Int32||XmlEnum("""DCAN""")||
||REFI|Int32||XmlEnum("""REFI""")||
||FAIL|Int32||XmlEnum("""FAIL""")||

---

## Enum ISO20022.Seev011001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev011001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev011001.SafekeepingPlaceFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev011001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev011001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev011001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev011001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev011001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev011001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev011001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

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

