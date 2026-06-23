# seev.039.002.13
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev039002.AccountIdentification10 {
        + IdCd  : String
    }
    class ISO20022.Seev039002.AccountIdentification72 {
        + SfkpgPlc  : ISO20022.Seev039002.SafekeepingPlaceFormat57Choice
        + AcctOwnr  : ISO20022.Seev039002.PartyIdentification136Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
    }
    ISO20022.Seev039002.AccountIdentification72 *-- ISO20022.Seev039002.SafekeepingPlaceFormat57Choice
    ISO20022.Seev039002.AccountIdentification72 *-- ISO20022.Seev039002.PartyIdentification136Choice
    class ISO20022.Seev039002.AccountIdentification74Choice {
        + AcctsList  : global::System.Collections.Generic.List~ISO20022.Seev039002.AccountIdentification72~
        + ForAllAccts  : ISO20022.Seev039002.AccountIdentification10
    }
    ISO20022.Seev039002.AccountIdentification74Choice *-- ISO20022.Seev039002.AccountIdentification72
    ISO20022.Seev039002.AccountIdentification74Choice *-- ISO20022.Seev039002.AccountIdentification10
    class ISO20022.Seev039002.AdditionalBusinessProcess8Code {
        PPRE = 
        PPUT = 
        FPRE = 
        CONS = 
    }
    class ISO20022.Seev039002.AdditionalBusinessProcessFormat16Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev039002.AdditionalBusinessProcessFormat16Choice *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.CorporateAction74 {
        + LtryTp  : ISO20022.Seev039002.LotteryTypeFormat5Choice
        + AddtlBizPrcInd  : global::System.Collections.Generic.List~ISO20022.Seev039002.AdditionalBusinessProcessFormat16Choice~
        + EvtStag  : ISO20022.Seev039002.CorporateActionEventStageFormat15Choice
        + DtDtls  : ISO20022.Seev039002.CorporateActionDate89
    }
    ISO20022.Seev039002.CorporateAction74 *-- ISO20022.Seev039002.LotteryTypeFormat5Choice
    ISO20022.Seev039002.CorporateAction74 *-- ISO20022.Seev039002.AdditionalBusinessProcessFormat16Choice
    ISO20022.Seev039002.CorporateAction74 *-- ISO20022.Seev039002.CorporateActionEventStageFormat15Choice
    ISO20022.Seev039002.CorporateAction74 *-- ISO20022.Seev039002.CorporateActionDate89
    class ISO20022.Seev039002.CorporateActionCancellation4 {
        + PrcgSts  : ISO20022.Seev039002.CorporateActionEventStatus1
        + CxlRsn  : String
        + CxlRsnCd  : String
    }
    ISO20022.Seev039002.CorporateActionCancellation4 *-- ISO20022.Seev039002.CorporateActionEventStatus1
    class ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev039002.SupplementaryData1~
        # InfAgt  : ISO20022.Seev039002.PartyIdentification137Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # DrpAgt  : ISO20022.Seev039002.PartyIdentification137Choice
        # PhysSctiesAgt  : ISO20022.Seev039002.PartyIdentification137Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # Regar  : ISO20022.Seev039002.PartyIdentification137Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # AddtlTxt  : global::System.Collections.Generic.List~String~
        # CorpActnDtls  : ISO20022.Seev039002.CorporateAction74
        # AcctsDtls  : ISO20022.Seev039002.AccountIdentification74Choice
        # CorpActnGnlInf  : ISO20022.Seev039002.CorporateActionGeneralInformation184
        # CxlAdvcGnlInf  : ISO20022.Seev039002.CorporateActionCancellation4
    }
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.SupplementaryData1
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- String
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.CorporateAction74
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.AccountIdentification74Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.CorporateActionGeneralInformation184
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.CorporateActionCancellation4
    class ISO20022.Seev039002.CorporateActionCancellationReason1Code {
        PROC = 
        WITH = 
    }
    class ISO20022.Seev039002.CorporateActionDate89 {
        + ExDvddDt  : ISO20022.Seev039002.DateFormat41Choice
        + RcrdDt  : ISO20022.Seev039002.DateFormat41Choice
    }
    ISO20022.Seev039002.CorporateActionDate89 *-- ISO20022.Seev039002.DateFormat41Choice
    ISO20022.Seev039002.CorporateActionDate89 *-- ISO20022.Seev039002.DateFormat41Choice
    class ISO20022.Seev039002.CorporateActionEventStage4Code {
        RESC = 
        PART = 
        FULL = 
    }
    class ISO20022.Seev039002.CorporateActionEventStageFormat15Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev039002.CorporateActionEventStageFormat15Choice *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.CorporateActionEventStatus1 {
        + EvtConfSts  : String
        + EvtCmpltnsSts  : String
    }
    class ISO20022.Seev039002.CorporateActionEventType113Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev039002.CorporateActionEventType113Choice *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.CorporateActionEventType35Code {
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
    class ISO20022.Seev039002.CorporateActionGeneralInformation184 {
        + FinInstrmId  : ISO20022.Seev039002.SecurityIdentification20
        + MndtryVlntryEvtTp  : ISO20022.Seev039002.CorporateActionMandatoryVoluntary4Choice
        + EvtTp  : ISO20022.Seev039002.CorporateActionEventType113Choice
        + ClssActnNb  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev039002.CorporateActionGeneralInformation184 *-- ISO20022.Seev039002.SecurityIdentification20
    ISO20022.Seev039002.CorporateActionGeneralInformation184 *-- ISO20022.Seev039002.CorporateActionMandatoryVoluntary4Choice
    ISO20022.Seev039002.CorporateActionGeneralInformation184 *-- ISO20022.Seev039002.CorporateActionEventType113Choice
    class ISO20022.Seev039002.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev039002.CorporateActionMandatoryVoluntary4Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev039002.CorporateActionMandatoryVoluntary4Choice *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.DateCode22Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev039002.DateCode22Choice *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.DateFormat41Choice {
        + DtCd  : ISO20022.Seev039002.DateCode22Choice
        + Dt  : DateTime
    }
    ISO20022.Seev039002.DateFormat41Choice *-- ISO20022.Seev039002.DateCode22Choice
    class ISO20022.Seev039002.DateType8Code {
        ONGO = 
        UKWN = 
    }
    class ISO20022.Seev039002.EventCompletenessStatus1Code {
        INCO = 
        COMP = 
    }
    class ISO20022.Seev039002.EventConfirmationStatus1Code {
        UCON = 
        CONF = 
    }
    class ISO20022.Seev039002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev039002.GenericIdentification84 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev039002.GenericIdentification85 {
        + Id  : String
        + Tp  : ISO20022.Seev039002.GenericIdentification47
    }
    ISO20022.Seev039002.GenericIdentification85 *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.IdentificationSource4Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev039002.LotteryType1Code {
        SUPP = 
        ORIG = 
    }
    class ISO20022.Seev039002.LotteryTypeFormat5Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev039002.LotteryTypeFormat5Choice *-- ISO20022.Seev039002.GenericIdentification47
    class ISO20022.Seev039002.NameAndAddress12 {
        + Nm  : String
    }
    class ISO20022.Seev039002.OtherIdentification2 {
        + Tp  : ISO20022.Seev039002.IdentificationSource4Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev039002.OtherIdentification2 *-- ISO20022.Seev039002.IdentificationSource4Choice
    class ISO20022.Seev039002.PartyIdentification136Choice {
        + PrtryId  : ISO20022.Seev039002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Seev039002.PartyIdentification136Choice *-- ISO20022.Seev039002.GenericIdentification84
    class ISO20022.Seev039002.PartyIdentification137Choice {
        + NmAndAdr  : ISO20022.Seev039002.NameAndAddress12
        + PrtryId  : ISO20022.Seev039002.GenericIdentification84
        + AnyBIC  : String
    }
    ISO20022.Seev039002.PartyIdentification137Choice *-- ISO20022.Seev039002.NameAndAddress12
    ISO20022.Seev039002.PartyIdentification137Choice *-- ISO20022.Seev039002.GenericIdentification84
    class ISO20022.Seev039002.SafekeepingAccountIdentification1Code {
        GENR = 
    }
    class ISO20022.Seev039002.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev039002.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev039002.SafekeepingPlaceFormat57Choice {
        + Prtry  : ISO20022.Seev039002.GenericIdentification85
        + TpAndId  : ISO20022.Seev039002.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev039002.SafekeepingPlaceTypeAndText9
    }
    ISO20022.Seev039002.SafekeepingPlaceFormat57Choice *-- ISO20022.Seev039002.GenericIdentification85
    ISO20022.Seev039002.SafekeepingPlaceFormat57Choice *-- ISO20022.Seev039002.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev039002.SafekeepingPlaceFormat57Choice *-- ISO20022.Seev039002.SafekeepingPlaceTypeAndText9
    class ISO20022.Seev039002.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev039002.SafekeepingPlaceTypeAndText9 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev039002.SecurityIdentification20 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev039002.OtherIdentification2~
        + ISIN  : String
    }
    ISO20022.Seev039002.SecurityIdentification20 *-- ISO20022.Seev039002.OtherIdentification2
    class ISO20022.Seev039002.SupplementaryData1 {
        + Envlp  : ISO20022.Seev039002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev039002.SupplementaryData1 *-- ISO20022.Seev039002.SupplementaryDataEnvelope1
    class ISO20022.Seev039002.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Seev039002.AccountIdentification10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev039002.AccountIdentification72


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev039002.SafekeepingPlaceFormat57Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Seev039002.PartyIdentification136Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validElement(AcctOwnr),validPattern("""BlckChainAdrOrWllt""",BlckChainAdrOrWllt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""),validPattern("""SfkpgAcct""",SfkpgAcct,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,35}"""))|

---

## Value ISO20022.Seev039002.AccountIdentification74Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctsList|global::System.Collections.Generic.List<ISO20022.Seev039002.AccountIdentification72>||XmlElement()||
|+|ForAllAccts|ISO20022.Seev039002.AccountIdentification10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AcctsList""",AcctsList),validList("""AcctsList""",AcctsList),validElement(AcctsList),validElement(ForAllAccts),validChoice(AcctsList,ForAllAccts))|

---

## Enum ISO20022.Seev039002.AdditionalBusinessProcess8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PPRE|Int32||XmlEnum("""PPRE""")||
||PPUT|Int32||XmlEnum("""PPUT""")||
||FPRE|Int32||XmlEnum("""FPRE""")||
||CONS|Int32||XmlEnum("""CONS""")||

---

## Value ISO20022.Seev039002.AdditionalBusinessProcessFormat16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev039002.CorporateAction74


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LtryTp|ISO20022.Seev039002.LotteryTypeFormat5Choice||XmlElement()||
|+|AddtlBizPrcInd|global::System.Collections.Generic.List<ISO20022.Seev039002.AdditionalBusinessProcessFormat16Choice>||XmlElement()||
|+|EvtStag|ISO20022.Seev039002.CorporateActionEventStageFormat15Choice||XmlElement()||
|+|DtDtls|ISO20022.Seev039002.CorporateActionDate89||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LtryTp),validList("""AddtlBizPrcInd""",AddtlBizPrcInd),validElement(AddtlBizPrcInd),validElement(EvtStag),validElement(DtDtls))|

---

## Value ISO20022.Seev039002.CorporateActionCancellation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgSts|ISO20022.Seev039002.CorporateActionEventStatus1||XmlElement()||
|+|CxlRsn|String||XmlElement()||
|+|CxlRsnCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrcgSts),validPattern("""CxlRsn""",CxlRsn,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140}"""))|

---

## Entity ISO20022.Seev039002.CorporateActionCancellationAdvice002V13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev039002.SupplementaryData1>||XmlElement()||
|#|InfAgt|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|Regar|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev039002.CorporateAction74||XmlElement()||
|#|AcctsDtls|ISO20022.Seev039002.AccountIdentification74Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev039002.CorporateActionGeneralInformation184||XmlElement()||
|#|CxlAdvcGnlInf|ISO20022.Seev039002.CorporateActionCancellation4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validPattern("""AddtlTxt""",AddtlTxt,"""[0-9a-zA-Z!"%&\*;<> \.,\(\)\n\r/='\+:\?@\{\-_]{1,8000)"""),validElement(CorpActnDtls),validElement(AcctsDtls),validElement(CorpActnGnlInf),validElement(CxlAdvcGnlInf))|

---

## Enum ISO20022.Seev039002.CorporateActionCancellationReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROC|Int32||XmlEnum("""PROC""")||
||WITH|Int32||XmlEnum("""WITH""")||

---

## Value ISO20022.Seev039002.CorporateActionDate89


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ExDvddDt|ISO20022.Seev039002.DateFormat41Choice||XmlElement()||
|+|RcrdDt|ISO20022.Seev039002.DateFormat41Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ExDvddDt),validElement(RcrdDt))|

---

## Enum ISO20022.Seev039002.CorporateActionEventStage4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RESC|Int32||XmlEnum("""RESC""")||
||PART|Int32||XmlEnum("""PART""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Seev039002.CorporateActionEventStageFormat15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev039002.CorporateActionEventStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtConfSts|String||XmlElement()||
|+|EvtCmpltnsSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev039002.CorporateActionEventType113Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev039002.CorporateActionEventType35Code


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

## Value ISO20022.Seev039002.CorporateActionGeneralInformation184


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmId|ISO20022.Seev039002.SecurityIdentification20||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev039002.CorporateActionMandatoryVoluntary4Choice||XmlElement()||
|+|EvtTp|ISO20022.Seev039002.CorporateActionEventType113Choice||XmlElement()||
|+|ClssActnNb|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmId),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validPattern("""ClssActnNb""",ClssActnNb,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""OffclCorpActnEvtId""",OffclCorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Seev039002.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev039002.CorporateActionMandatoryVoluntary4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev039002.DateCode22Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev039002.DateFormat41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev039002.DateCode22Choice||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validChoice(DtCd,Dt))|

---

## Enum ISO20022.Seev039002.DateType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Type ISO20022.Seev039002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnCxlAdvc|ISO20022.Seev039002.CorporateActionCancellationAdvice002V13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnCxlAdvc))|

---

## Enum ISO20022.Seev039002.EventCompletenessStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INCO|Int32||XmlEnum("""INCO""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Enum ISO20022.Seev039002.EventConfirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UCON|Int32||XmlEnum("""UCON""")||
||CONF|Int32||XmlEnum("""CONF""")||

---

## Value ISO20022.Seev039002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev039002.GenericIdentification84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev039002.GenericIdentification85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Tp))|

---

## Value ISO20022.Seev039002.IdentificationSource4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prtry""",Prtry,"""XX\|TS"""),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev039002.LotteryType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUPP|Int32||XmlEnum("""SUPP""")||
||ORIG|Int32||XmlEnum("""ORIG""")||

---

## Value ISO20022.Seev039002.LotteryTypeFormat5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev039002.NameAndAddress12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nm""",Nm,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""))|

---

## Value ISO20022.Seev039002.OtherIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev039002.IdentificationSource4Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validPattern("""Id""",Id,"""[0-9a-zA-Z/\-\?:\(\)\.,'\+ ]{1,31)"""))|

---

## Value ISO20022.Seev039002.PartyIdentification136Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev039002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Seev039002.PartyIdentification137Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev039002.NameAndAddress12||XmlElement()||
|+|PrtryId|ISO20022.Seev039002.GenericIdentification84||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Enum ISO20022.Seev039002.SafekeepingAccountIdentification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GENR|Int32||XmlEnum("""GENR""")||

---

## Enum ISO20022.Seev039002.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev039002.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev039002.SafekeepingPlaceFormat57Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev039002.GenericIdentification85||XmlElement()||
|+|TpAndId|ISO20022.Seev039002.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev039002.SafekeepingPlaceTypeAndText9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev039002.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev039002.SafekeepingPlaceTypeAndText9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev039002.SecurityIdentification20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev039002.OtherIdentification2>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Desc""",Desc,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,140)"""),validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev039002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev039002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev039002.SupplementaryDataEnvelope1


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

