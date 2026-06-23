# seev.040.001.13
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev040001.AccountIdentification69 {
        + SfkpgPlc  : ISO20022.Seev040001.SafekeepingPlaceFormat42Choice
        + AcctOwnr  : ISO20022.Seev040001.PartyIdentification127Choice
        + BlckChainAdrOrWllt  : String
        + SfkpgAcct  : String
    }
    ISO20022.Seev040001.AccountIdentification69 *-- ISO20022.Seev040001.SafekeepingPlaceFormat42Choice
    ISO20022.Seev040001.AccountIdentification69 *-- ISO20022.Seev040001.PartyIdentification127Choice
    class ISO20022.Seev040001.CorporateActionEventType112Choice {
        + Prtry  : ISO20022.Seev040001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev040001.CorporateActionEventType112Choice *-- ISO20022.Seev040001.GenericIdentification30
    class ISO20022.Seev040001.CorporateActionEventType40Code {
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
    class ISO20022.Seev040001.CorporateActionGeneralInformation183 {
        + FinInstrmId  : ISO20022.Seev040001.SecurityIdentification19
        + EvtTp  : ISO20022.Seev040001.CorporateActionEventType112Choice
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
    }
    ISO20022.Seev040001.CorporateActionGeneralInformation183 *-- ISO20022.Seev040001.SecurityIdentification19
    ISO20022.Seev040001.CorporateActionGeneralInformation183 *-- ISO20022.Seev040001.CorporateActionEventType112Choice
    class ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev040001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev040001.CorporateActionNarrative10
        # PrtctInstr  : ISO20022.Seev040001.ProtectInstruction3
        # CorpActnInstr  : ISO20022.Seev040001.CorporateActionOption200
        # AcctDtls  : ISO20022.Seev040001.AccountIdentification69
        # CorpActnGnlInf  : ISO20022.Seev040001.CorporateActionGeneralInformation183
        # InstrId  : ISO20022.Seev040001.DocumentIdentification31
        # ChngInstrInd  : String
    }
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.SupplementaryData1
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.CorporateActionNarrative10
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.ProtectInstruction3
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.CorporateActionOption200
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.AccountIdentification69
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.CorporateActionGeneralInformation183
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.DocumentIdentification31
    class ISO20022.Seev040001.CorporateActionNarrative10 {
        + PtyCtctNrrtv  : global::System.Collections.Generic.List~String~
        + AddtlTxt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Seev040001.CorporateActionOption16Code {
        BOBD = 
        PRUN = 
        TAXI = 
        SLLE = 
        SECU = 
        QINV = 
        OVER = 
        OTHR = 
        OFFR = 
        NOQU = 
        NOAC = 
        MPUT = 
        MKUP = 
        MKDW = 
        LAPS = 
        EXER = 
        CTEN = 
        CONY = 
        CONN = 
        CEXC = 
        CERT = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
        ABST = 
    }
    class ISO20022.Seev040001.CorporateActionOption200 {
        + InstdQty  : ISO20022.Seev040001.Quantity52Choice
        + OptnTp  : ISO20022.Seev040001.CorporateActionOption40Choice
        + OptnNb  : ISO20022.Seev040001.OptionNumber1Choice
    }
    ISO20022.Seev040001.CorporateActionOption200 *-- ISO20022.Seev040001.Quantity52Choice
    ISO20022.Seev040001.CorporateActionOption200 *-- ISO20022.Seev040001.CorporateActionOption40Choice
    ISO20022.Seev040001.CorporateActionOption200 *-- ISO20022.Seev040001.OptionNumber1Choice
    class ISO20022.Seev040001.CorporateActionOption40Choice {
        + Prtry  : ISO20022.Seev040001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev040001.CorporateActionOption40Choice *-- ISO20022.Seev040001.GenericIdentification30
    class ISO20022.Seev040001.DocumentIdentification31 {
        + LkgTp  : ISO20022.Seev040001.ProcessingPosition7Choice
        + Id  : String
    }
    ISO20022.Seev040001.DocumentIdentification31 *-- ISO20022.Seev040001.ProcessingPosition7Choice
    class ISO20022.Seev040001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev040001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev040001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev040001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev040001.GenericIdentification30
    }
    ISO20022.Seev040001.GenericIdentification78 *-- ISO20022.Seev040001.GenericIdentification30
    class ISO20022.Seev040001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev040001.OptionNumber1Choice {
        + Cd  : String
        + Nb  : String
    }
    class ISO20022.Seev040001.OptionNumber1Code {
        UNSO = 
    }
    class ISO20022.Seev040001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev040001.OtherIdentification1 {
        + Tp  : ISO20022.Seev040001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev040001.OtherIdentification1 *-- ISO20022.Seev040001.IdentificationSource3Choice
    class ISO20022.Seev040001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Seev040001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev040001.PartyIdentification127Choice *-- ISO20022.Seev040001.GenericIdentification36
    class ISO20022.Seev040001.ProcessingPosition3Code {
        INFO = 
        BEFO = 
        WITH = 
        AFTE = 
    }
    class ISO20022.Seev040001.ProcessingPosition7Choice {
        + Prtry  : ISO20022.Seev040001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev040001.ProcessingPosition7Choice *-- ISO20022.Seev040001.GenericIdentification30
    class ISO20022.Seev040001.ProtectInstruction3 {
        + PrtctDt  : DateTime
        + TxId  : String
        + TxTp  : String
    }
    class ISO20022.Seev040001.ProtectTransactionType3Code {
        PROT = 
    }
    class ISO20022.Seev040001.Quantity1Code {
        QALL = 
    }
    class ISO20022.Seev040001.Quantity52Choice {
        + Qty  : ISO20022.Seev040001.FinancialInstrumentQuantity33Choice
        + OrgnlAndCurFaceAmt  : ISO20022.Seev040001.OriginalAndCurrentQuantities1
        + Cd  : String
    }
    ISO20022.Seev040001.Quantity52Choice *-- ISO20022.Seev040001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev040001.Quantity52Choice *-- ISO20022.Seev040001.OriginalAndCurrentQuantities1
    class ISO20022.Seev040001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev040001.SafekeepingPlace2Code {
        ALLP = 
        SHHE = 
    }
    class ISO20022.Seev040001.SafekeepingPlaceFormat42Choice {
        + Prtry  : ISO20022.Seev040001.GenericIdentification78
        + TpAndId  : ISO20022.Seev040001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev040001.SafekeepingPlaceTypeAndText6
    }
    ISO20022.Seev040001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev040001.GenericIdentification78
    ISO20022.Seev040001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev040001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev040001.SafekeepingPlaceFormat42Choice *-- ISO20022.Seev040001.SafekeepingPlaceTypeAndText6
    class ISO20022.Seev040001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev040001.SafekeepingPlaceTypeAndText6 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev040001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev040001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev040001.SecurityIdentification19 *-- ISO20022.Seev040001.OtherIdentification1
    class ISO20022.Seev040001.SupplementaryData1 {
        + Envlp  : ISO20022.Seev040001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Seev040001.SupplementaryData1 *-- ISO20022.Seev040001.SupplementaryDataEnvelope1
    class ISO20022.Seev040001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Seev040001.AccountIdentification69


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgPlc|ISO20022.Seev040001.SafekeepingPlaceFormat42Choice||XmlElement()||
|+|AcctOwnr|ISO20022.Seev040001.PartyIdentification127Choice||XmlElement()||
|+|BlckChainAdrOrWllt|String||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SfkpgPlc),validElement(AcctOwnr))|

---

## Value ISO20022.Seev040001.CorporateActionEventType112Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev040001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev040001.CorporateActionEventType40Code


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

## Value ISO20022.Seev040001.CorporateActionGeneralInformation183


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmId|ISO20022.Seev040001.SecurityIdentification19||XmlElement()||
|+|EvtTp|ISO20022.Seev040001.CorporateActionEventType112Choice||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmId),validElement(EvtTp))|

---

## Entity ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev040001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev040001.CorporateActionNarrative10||XmlElement()||
|#|PrtctInstr|ISO20022.Seev040001.ProtectInstruction3||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev040001.CorporateActionOption200||XmlElement()||
|#|AcctDtls|ISO20022.Seev040001.AccountIdentification69||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev040001.CorporateActionGeneralInformation183||XmlElement()||
|#|InstrId|ISO20022.Seev040001.DocumentIdentification31||XmlElement()||
|#|ChngInstrInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(InstrId))|

---

## Value ISO20022.Seev040001.CorporateActionNarrative10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctNrrtv|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev040001.CorporateActionOption16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOBD|Int32||XmlEnum("""BOBD""")||
||PRUN|Int32||XmlEnum("""PRUN""")||
||TAXI|Int32||XmlEnum("""TAXI""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||QINV|Int32||XmlEnum("""QINV""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||MKUP|Int32||XmlEnum("""MKUP""")||
||MKDW|Int32||XmlEnum("""MKDW""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CERT|Int32||XmlEnum("""CERT""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||
||ABST|Int32||XmlEnum("""ABST""")||

---

## Value ISO20022.Seev040001.CorporateActionOption200


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InstdQty|ISO20022.Seev040001.Quantity52Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev040001.CorporateActionOption40Choice||XmlElement()||
|+|OptnNb|ISO20022.Seev040001.OptionNumber1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdQty),validElement(OptnTp),validElement(OptnNb))|

---

## Value ISO20022.Seev040001.CorporateActionOption40Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev040001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev040001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CorpActnInstrCxlReq|ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CorpActnInstrCxlReq))|

---

## Value ISO20022.Seev040001.DocumentIdentification31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LkgTp|ISO20022.Seev040001.ProcessingPosition7Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LkgTp))|

---

## Value ISO20022.Seev040001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev040001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev040001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev040001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev040001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev040001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev040001.OptionNumber1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nb""",Nb,"""[0-9]{3)"""),validChoice(Cd,Nb))|

---

## Enum ISO20022.Seev040001.OptionNumber1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNSO|Int32||XmlEnum("""UNSO""")||

---

## Value ISO20022.Seev040001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev040001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev040001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev040001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev040001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Seev040001.ProcessingPosition3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFO|Int32||XmlEnum("""INFO""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||WITH|Int32||XmlEnum("""WITH""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Seev040001.ProcessingPosition7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev040001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev040001.ProtectInstruction3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctDt|DateTime||XmlElement()||
|+|TxId|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev040001.ProtectTransactionType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROT|Int32||XmlEnum("""PROT""")||

---

## Enum ISO20022.Seev040001.Quantity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||QALL|Int32||XmlEnum("""QALL""")||

---

## Value ISO20022.Seev040001.Quantity52Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|ISO20022.Seev040001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|OrgnlAndCurFaceAmt|ISO20022.Seev040001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Qty),validElement(OrgnlAndCurFaceAmt),validChoice(Qty,OrgnlAndCurFaceAmt,Cd))|

---

## Enum ISO20022.Seev040001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev040001.SafekeepingPlace2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALLP|Int32||XmlEnum("""ALLP""")||
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev040001.SafekeepingPlaceFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev040001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev040001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev040001.SafekeepingPlaceTypeAndText6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev040001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev040001.SafekeepingPlaceTypeAndText6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev040001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev040001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev040001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Seev040001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Seev040001.SupplementaryDataEnvelope1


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

