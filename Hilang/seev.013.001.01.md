# seev.013.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev013001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev013001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 {
        # CtctDtls  : ISO20022.Seev013001.ContactPerson1
        # AmddElctnDtls  : ISO20022.Seev013001.CorporateActionElection2
        # OrgnlElctnDtls  : ISO20022.Seev013001.CorporateActionElection1
        # AcctDtls  : ISO20022.Seev013001.SecuritiesAccount7
        # CorpActnGnlInf  : ISO20022.Seev013001.CorporateActionInformation1
        # AgtCAElctnAdvcId  : ISO20022.Seev013001.DocumentIdentification8
        # Id  : ISO20022.Seev013001.DocumentIdentification8
    }
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.ContactPerson1
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.CorporateActionElection2
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.CorporateActionElection1
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.SecuritiesAccount7
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.CorporateActionInformation1
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.DocumentIdentification8
    ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01 *-- ISO20022.Seev013001.DocumentIdentification8
    class ISO20022.Seev013001.AlternateSecurityIdentification3 {
        + PrtryIdSrc  : String
        + DmstIdSrc  : String
        + Id  : String
    }
    class ISO20022.Seev013001.ContactIdentification4 {
        + EmailAdr  : String
        + FaxNb  : String
        + PhneNb  : String
        + Role  : String
        + GvnNm  : String
        + NmPrfx  : String
        + Nm  : String
    }
    class ISO20022.Seev013001.ContactPerson1 {
        + InstnId  : ISO20022.Seev013001.PartyIdentification2Choice
        + CtctPrsn  : ISO20022.Seev013001.ContactIdentification4
    }
    ISO20022.Seev013001.ContactPerson1 *-- ISO20022.Seev013001.PartyIdentification2Choice
    ISO20022.Seev013001.ContactPerson1 *-- ISO20022.Seev013001.ContactIdentification4
    class ISO20022.Seev013001.CorporateActionElection1 {
        + RmngQty  : ISO20022.Seev013001.UnitOrFaceAmount1Choice
        + OrgnlInstdQty  : ISO20022.Seev013001.UnitOrFaceAmount1Choice
        + OptnNb  : String
        + OptnTp  : ISO20022.Seev013001.CorporateActionOption1FormatChoice
    }
    ISO20022.Seev013001.CorporateActionElection1 *-- ISO20022.Seev013001.UnitOrFaceAmount1Choice
    ISO20022.Seev013001.CorporateActionElection1 *-- ISO20022.Seev013001.UnitOrFaceAmount1Choice
    ISO20022.Seev013001.CorporateActionElection1 *-- ISO20022.Seev013001.CorporateActionOption1FormatChoice
    class ISO20022.Seev013001.CorporateActionElection2 {
        + Rsn  : String
        + NewInstdQty  : ISO20022.Seev013001.UnitOrFaceAmount1Choice
        + OptnNb  : String
        + OptnTp  : ISO20022.Seev013001.CorporateActionOption1FormatChoice
    }
    ISO20022.Seev013001.CorporateActionElection2 *-- ISO20022.Seev013001.UnitOrFaceAmount1Choice
    ISO20022.Seev013001.CorporateActionElection2 *-- ISO20022.Seev013001.CorporateActionOption1FormatChoice
    class ISO20022.Seev013001.CorporateActionEventProcessingType1Code {
        REOR = 
        DISN = 
        GENL = 
    }
    class ISO20022.Seev013001.CorporateActionEventProcessingType1FormatChoice {
        + Prtry  : ISO20022.Seev013001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev013001.CorporateActionEventProcessingType1FormatChoice *-- ISO20022.Seev013001.GenericIdentification13
    class ISO20022.Seev013001.CorporateActionEventType2Code {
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
    class ISO20022.Seev013001.CorporateActionEventType2FormatChoice {
        + Prtry  : ISO20022.Seev013001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev013001.CorporateActionEventType2FormatChoice *-- ISO20022.Seev013001.GenericIdentification13
    class ISO20022.Seev013001.CorporateActionInformation1 {
        + UndrlygScty  : ISO20022.Seev013001.FinancialInstrumentDescription3
        + EvtPrcgTp  : ISO20022.Seev013001.CorporateActionEventProcessingType1FormatChoice
        + MndtryVlntryEvtTp  : ISO20022.Seev013001.CorporateActionMandatoryVoluntary1FormatChoice
        + EvtTp  : ISO20022.Seev013001.CorporateActionEventType2FormatChoice
        + CorpActnPrcgId  : String
        + IssrCorpActnId  : String
        + AgtId  : ISO20022.Seev013001.PartyIdentification2Choice
    }
    ISO20022.Seev013001.CorporateActionInformation1 *-- ISO20022.Seev013001.FinancialInstrumentDescription3
    ISO20022.Seev013001.CorporateActionInformation1 *-- ISO20022.Seev013001.CorporateActionEventProcessingType1FormatChoice
    ISO20022.Seev013001.CorporateActionInformation1 *-- ISO20022.Seev013001.CorporateActionMandatoryVoluntary1FormatChoice
    ISO20022.Seev013001.CorporateActionInformation1 *-- ISO20022.Seev013001.CorporateActionEventType2FormatChoice
    ISO20022.Seev013001.CorporateActionInformation1 *-- ISO20022.Seev013001.PartyIdentification2Choice
    class ISO20022.Seev013001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev013001.CorporateActionMandatoryVoluntary1FormatChoice {
        + Prtry  : ISO20022.Seev013001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev013001.CorporateActionMandatoryVoluntary1FormatChoice *-- ISO20022.Seev013001.GenericIdentification13
    class ISO20022.Seev013001.CorporateActionOption1FormatChoice {
        + Prtry  : ISO20022.Seev013001.GenericIdentification13
        + Cd  : String
    }
    ISO20022.Seev013001.CorporateActionOption1FormatChoice *-- ISO20022.Seev013001.GenericIdentification13
    class ISO20022.Seev013001.CorporateActionOptionType1Code {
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
    class ISO20022.Seev013001.DocumentIdentification8 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Seev013001.FinancialInstrumentDescription3 {
        + SfkpgPlc  : ISO20022.Seev013001.PartyIdentification2Choice
        + PlcOfListg  : String
        + SctyId  : ISO20022.Seev013001.SecurityIdentification7
    }
    ISO20022.Seev013001.FinancialInstrumentDescription3 *-- ISO20022.Seev013001.PartyIdentification2Choice
    ISO20022.Seev013001.FinancialInstrumentDescription3 *-- ISO20022.Seev013001.SecurityIdentification7
    class ISO20022.Seev013001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev013001.GenericIdentification13 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Seev013001.NameAndAddress5 {
        + Adr  : ISO20022.Seev013001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev013001.NameAndAddress5 *-- ISO20022.Seev013001.PostalAddress1
    class ISO20022.Seev013001.NamePrefix1Code {
        MADM = 
        MISS = 
        MIST = 
        DOCT = 
    }
    class ISO20022.Seev013001.PartyIdentification2Choice {
        + NmAndAdr  : ISO20022.Seev013001.NameAndAddress5
        + PrtryId  : ISO20022.Seev013001.GenericIdentification1
        + BICOrBEI  : String
    }
    ISO20022.Seev013001.PartyIdentification2Choice *-- ISO20022.Seev013001.NameAndAddress5
    ISO20022.Seev013001.PartyIdentification2Choice *-- ISO20022.Seev013001.GenericIdentification1
    class ISO20022.Seev013001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev013001.SecuritiesAccount7 {
        + AcctId  : String
        + AcctOwnrId  : ISO20022.Seev013001.PartyIdentification2Choice
    }
    ISO20022.Seev013001.SecuritiesAccount7 *-- ISO20022.Seev013001.PartyIdentification2Choice
    class ISO20022.Seev013001.SecurityIdentification7 {
        + Desc  : String
        + OthrId  : ISO20022.Seev013001.AlternateSecurityIdentification3
        + ISIN  : String
    }
    ISO20022.Seev013001.SecurityIdentification7 *-- ISO20022.Seev013001.AlternateSecurityIdentification3
    class ISO20022.Seev013001.UnitOrFaceAmount1Choice {
        + FaceAmt  : ISO20022.Seev013001.ActiveCurrencyAndAmount
        + Unit  : Decimal
    }
    ISO20022.Seev013001.UnitOrFaceAmount1Choice *-- ISO20022.Seev013001.ActiveCurrencyAndAmount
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

## Value ISO20022.Seev013001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Seev013001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CtctDtls|ISO20022.Seev013001.ContactPerson1||XmlElement()||
|#|AmddElctnDtls|ISO20022.Seev013001.CorporateActionElection2||XmlElement()||
|#|OrgnlElctnDtls|ISO20022.Seev013001.CorporateActionElection1||XmlElement()||
|#|AcctDtls|ISO20022.Seev013001.SecuritiesAccount7||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev013001.CorporateActionInformation1||XmlElement()||
|#|AgtCAElctnAdvcId|ISO20022.Seev013001.DocumentIdentification8||XmlElement()||
|#|Id|ISO20022.Seev013001.DocumentIdentification8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validElement(AmddElctnDtls),validElement(OrgnlElctnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(AgtCAElctnAdvcId),validElement(Id))|

---

## Value ISO20022.Seev013001.AlternateSecurityIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryIdSrc|String||XmlElement()||
|+|DmstIdSrc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""DmstIdSrc""",DmstIdSrc,"""[A-Z]{2,2)"""),validChoice(PrtryIdSrc,DmstIdSrc,Id))|

---

## Value ISO20022.Seev013001.ContactIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EmailAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Role|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Seev013001.ContactPerson1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstnId|ISO20022.Seev013001.PartyIdentification2Choice||XmlElement()||
|+|CtctPrsn|ISO20022.Seev013001.ContactIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstnId),validElement(CtctPrsn))|

---

## Value ISO20022.Seev013001.CorporateActionElection1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RmngQty|ISO20022.Seev013001.UnitOrFaceAmount1Choice||XmlElement()||
|+|OrgnlInstdQty|ISO20022.Seev013001.UnitOrFaceAmount1Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|OptnTp|ISO20022.Seev013001.CorporateActionOption1FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RmngQty),validElement(OrgnlInstdQty),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""),validElement(OptnTp))|

---

## Value ISO20022.Seev013001.CorporateActionElection2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|String||XmlElement()||
|+|NewInstdQty|ISO20022.Seev013001.UnitOrFaceAmount1Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
|+|OptnTp|ISO20022.Seev013001.CorporateActionOption1FormatChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NewInstdQty),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""),validElement(OptnTp))|

---

## Enum ISO20022.Seev013001.CorporateActionEventProcessingType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||DISN|Int32||XmlEnum("""DISN""")||
||GENL|Int32||XmlEnum("""GENL""")||

---

## Value ISO20022.Seev013001.CorporateActionEventProcessingType1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev013001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev013001.CorporateActionEventType2Code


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

## Value ISO20022.Seev013001.CorporateActionEventType2FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev013001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev013001.CorporateActionInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|ISO20022.Seev013001.FinancialInstrumentDescription3||XmlElement()||
|+|EvtPrcgTp|ISO20022.Seev013001.CorporateActionEventProcessingType1FormatChoice||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev013001.CorporateActionMandatoryVoluntary1FormatChoice||XmlElement()||
|+|EvtTp|ISO20022.Seev013001.CorporateActionEventType2FormatChoice||XmlElement()||
|+|CorpActnPrcgId|String||XmlElement()||
|+|IssrCorpActnId|String||XmlElement()||
|+|AgtId|ISO20022.Seev013001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UndrlygScty),validElement(EvtPrcgTp),validElement(MndtryVlntryEvtTp),validElement(EvtTp),validElement(AgtId))|

---

## Enum ISO20022.Seev013001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev013001.CorporateActionMandatoryVoluntary1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev013001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev013001.CorporateActionOption1FormatChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev013001.GenericIdentification13||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev013001.CorporateActionOptionType1Code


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

## Type ISO20022.Seev013001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCAElctnAmdmntReq|ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCAElctnAmdmntReq))|

---

## Value ISO20022.Seev013001.DocumentIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev013001.FinancialInstrumentDescription3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev013001.PartyIdentification2Choice||XmlElement()||
|+|PlcOfListg|String||XmlElement()||
|+|SctyId|ISO20022.Seev013001.SecurityIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validPattern("""PlcOfListg""",PlcOfListg,"""[A-Z0-9]{4,4)"""),validElement(SctyId))|

---

## Value ISO20022.Seev013001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev013001.GenericIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{1,4)"""))|

---

## Value ISO20022.Seev013001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev013001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Seev013001.NamePrefix1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MADM|Int32||XmlEnum("""MADM""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Seev013001.PartyIdentification2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Seev013001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev013001.GenericIdentification1||XmlElement()||
|+|BICOrBEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BICOrBEI""",BICOrBEI,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,BICOrBEI))|

---

## Value ISO20022.Seev013001.PostalAddress1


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

## Value ISO20022.Seev013001.SecuritiesAccount7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctId|String||XmlElement()||
|+|AcctOwnrId|ISO20022.Seev013001.PartyIdentification2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctOwnrId))|

---

## Value ISO20022.Seev013001.SecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|ISO20022.Seev013001.AlternateSecurityIdentification3||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z0-9]{12,12)"""),validChoice(Desc,OthrId,ISIN))|

---

## Value ISO20022.Seev013001.UnitOrFaceAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FaceAmt|ISO20022.Seev013001.ActiveCurrencyAndAmount||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FaceAmt),validChoice(FaceAmt,Unit))|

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

