# seev.032.002.09
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev032002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev032002.CorporateActionNarrative19
        # EvtPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev032002.EventProcessingStatus8Choice~
        # CorpActnGnlInf  : ISO20022.Seev032002.CorporateActionGeneralInformation185
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev032002.DocumentIdentification34~
        # NtfctnId  : ISO20022.Seev032002.DocumentIdentification17
    }
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.SupplementaryData1
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.CorporateActionNarrative19
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.EventProcessingStatus8Choice
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.CorporateActionGeneralInformation185
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.DocumentIdentification34
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.DocumentIdentification17
    class ISO20022.Seev032002.CorporateActionEventType114Choice {
        + Prtry  : ISO20022.Seev032002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev032002.CorporateActionEventType114Choice *-- ISO20022.Seev032002.GenericIdentification47
    class ISO20022.Seev032002.CorporateActionEventType40Code {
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
    class ISO20022.Seev032002.CorporateActionGeneralInformation185 {
        + EvtTp  : ISO20022.Seev032002.CorporateActionEventType114Choice
        + ClssActnNb  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev032002.CorporateActionGeneralInformation185 *-- ISO20022.Seev032002.CorporateActionEventType114Choice
    class ISO20022.Seev032002.CorporateActionNarrative19 {
        + PtyCtctNrrtv  : global::System.Collections.Generic.List~String~
        + AddtlTxt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Seev032002.DocumentIdentification17 {
        + Id  : String
    }
    class ISO20022.Seev032002.DocumentIdentification34 {
        + DocNb  : ISO20022.Seev032002.DocumentNumber6Choice
        + Id  : ISO20022.Seev032002.DocumentIdentification4Choice
    }
    ISO20022.Seev032002.DocumentIdentification34 *-- ISO20022.Seev032002.DocumentNumber6Choice
    ISO20022.Seev032002.DocumentIdentification34 *-- ISO20022.Seev032002.DocumentIdentification4Choice
    class ISO20022.Seev032002.DocumentIdentification4Choice {
        + AcctOwnrDocId  : String
        + AcctSvcrDocId  : String
    }
    class ISO20022.Seev032002.DocumentNumber6Choice {
        + PrtryNb  : ISO20022.Seev032002.GenericIdentification86
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Seev032002.DocumentNumber6Choice *-- ISO20022.Seev032002.GenericIdentification86
    class ISO20022.Seev032002.EventProcessingStatus8Choice {
        + PrtrySts  : ISO20022.Seev032002.ProprietaryStatusAndReason7
        + Pdg  : ISO20022.Seev032002.PendingStatus75Choice
        + Rcncld  : ISO20022.Seev032002.NoSpecifiedReason1
        + Cmplt  : ISO20022.Seev032002.NoSpecifiedReason1
    }
    ISO20022.Seev032002.EventProcessingStatus8Choice *-- ISO20022.Seev032002.ProprietaryStatusAndReason7
    ISO20022.Seev032002.EventProcessingStatus8Choice *-- ISO20022.Seev032002.PendingStatus75Choice
    ISO20022.Seev032002.EventProcessingStatus8Choice *-- ISO20022.Seev032002.NoSpecifiedReason1
    ISO20022.Seev032002.EventProcessingStatus8Choice *-- ISO20022.Seev032002.NoSpecifiedReason1
    class ISO20022.Seev032002.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev032002.GenericIdentification86 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev032002.NoReasonCode {
        NORE = 
    }
    class ISO20022.Seev032002.NoSpecifiedReason1 {
        + NoSpcfdRsn  : String
    }
    class ISO20022.Seev032002.PendingReason29Code {
        AUTH = 
        OTHR = 
        NSEC = 
        NPAY = 
    }
    class ISO20022.Seev032002.PendingReason71Choice {
        + Prtry  : ISO20022.Seev032002.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Seev032002.PendingReason71Choice *-- ISO20022.Seev032002.GenericIdentification47
    class ISO20022.Seev032002.PendingStatus75Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Seev032002.PendingStatusReason30~
        + NoSpcfdRsn  : String
    }
    ISO20022.Seev032002.PendingStatus75Choice *-- ISO20022.Seev032002.PendingStatusReason30
    class ISO20022.Seev032002.PendingStatusReason30 {
        + AddtlRsnInf  : String
        + RsnCd  : ISO20022.Seev032002.PendingReason71Choice
    }
    ISO20022.Seev032002.PendingStatusReason30 *-- ISO20022.Seev032002.PendingReason71Choice
    class ISO20022.Seev032002.ProprietaryReason5 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Seev032002.GenericIdentification47
    }
    ISO20022.Seev032002.ProprietaryReason5 *-- ISO20022.Seev032002.GenericIdentification47
    class ISO20022.Seev032002.ProprietaryStatusAndReason7 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Seev032002.ProprietaryReason5~
        + PrtrySts  : ISO20022.Seev032002.GenericIdentification47
    }
    ISO20022.Seev032002.ProprietaryStatusAndReason7 *-- ISO20022.Seev032002.ProprietaryReason5
    ISO20022.Seev032002.ProprietaryStatusAndReason7 *-- ISO20022.Seev032002.GenericIdentification47
    class ISO20022.Seev032002.SupplementaryData1 {
        + Envlp  : ISO20022.Seev032002.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev032002.SupplementaryData1 *-- ISO20022.Seev032002.SupplementaryDataEnvelope1
    class ISO20022.Seev032002.SupplementaryDataEnvelope1 {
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

## Entity ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev032002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev032002.CorporateActionNarrative19||XmlElement()||
|#|EvtPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev032002.EventProcessingStatus8Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev032002.CorporateActionGeneralInformation185||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev032002.DocumentIdentification34>||XmlElement()||
|#|NtfctnId|ISO20022.Seev032002.DocumentIdentification17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validRequired("""EvtPrcgSts""",EvtPrcgSts),validList("""EvtPrcgSts""",EvtPrcgSts),validElement(EvtPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(NtfctnId))|

---

## Value ISO20022.Seev032002.CorporateActionEventType114Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev032002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev032002.CorporateActionEventType40Code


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

## Value ISO20022.Seev032002.CorporateActionGeneralInformation185


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtTp|ISO20022.Seev032002.CorporateActionEventType114Choice||XmlElement()||
|+|ClssActnNb|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtTp),validPattern("""ClssActnNb""",ClssActnNb,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""OffclCorpActnEvtId""",OffclCorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev032002.CorporateActionNarrative19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctNrrtv|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PtyCtctNrrtv""",PtyCtctNrrtv,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""),validPattern("""AddtlTxt""",AddtlTxt,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,350)"""))|

---

## Type ISO20022.Seev032002.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnEvtPrcgStsAdvc|ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnEvtPrcgStsAdvc))|

---

## Value ISO20022.Seev032002.DocumentIdentification17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Value ISO20022.Seev032002.DocumentIdentification34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DocNb|ISO20022.Seev032002.DocumentNumber6Choice||XmlElement()||
|+|Id|ISO20022.Seev032002.DocumentIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DocNb),validElement(Id))|

---

## Value ISO20022.Seev032002.DocumentIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctOwnrDocId|String||XmlElement()||
|+|AcctSvcrDocId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AcctOwnrDocId""",AcctOwnrDocId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrDocId""",AcctSvcrDocId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validChoice(AcctOwnrDocId,AcctSvcrDocId))|

---

## Value ISO20022.Seev032002.DocumentNumber6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Seev032002.GenericIdentification86||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4)\.[0-9]{3)\.[0-9]{3)\.[0-9]{2)"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3)"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Value ISO20022.Seev032002.EventProcessingStatus8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Seev032002.ProprietaryStatusAndReason7||XmlElement()||
|+|Pdg|ISO20022.Seev032002.PendingStatus75Choice||XmlElement()||
|+|Rcncld|ISO20022.Seev032002.NoSpecifiedReason1||XmlElement()||
|+|Cmplt|ISO20022.Seev032002.NoSpecifiedReason1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(Pdg),validElement(Rcncld),validElement(Cmplt),validChoice(PrtrySts,Pdg,Rcncld,Cmplt))|

---

## Value ISO20022.Seev032002.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev032002.GenericIdentification86


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4)"""),validPattern("""Id""",Id,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

---

## Enum ISO20022.Seev032002.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Seev032002.NoSpecifiedReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev032002.PendingReason29Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NSEC|Int32||XmlEnum("""NSEC""")||
||NPAY|Int32||XmlEnum("""NPAY""")||

---

## Value ISO20022.Seev032002.PendingReason71Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev032002.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev032002.PendingStatus75Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Seev032002.PendingStatusReason30>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Seev032002.PendingStatusReason30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|RsnCd|ISO20022.Seev032002.PendingReason71Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(RsnCd))|

---

## Value ISO20022.Seev032002.ProprietaryReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Seev032002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AddtlRsnInf""",AddtlRsnInf,"""[0-9a-zA-Z/\-\?:\(\)\.\n\r,'\+ ]{1,210)"""),validElement(Rsn))|

---

## Value ISO20022.Seev032002.ProprietaryStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Seev032002.ProprietaryReason5>||XmlElement()||
|+|PrtrySts|ISO20022.Seev032002.GenericIdentification47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Seev032002.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev032002.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev032002.SupplementaryDataEnvelope1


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

