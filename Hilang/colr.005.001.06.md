# colr.005.001.06
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr005001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Colr005001.BlockChainAddressWallet5 {
        + Nm  : String
        + Tp  : ISO20022.Colr005001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr005001.BlockChainAddressWallet5 *-- ISO20022.Colr005001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr005001.ClosingDate4Choice {
        + Cd  : ISO20022.Colr005001.Date3Choice
        + Dt  : ISO20022.Colr005001.DateAndDateTime2Choice
    }
    ISO20022.Colr005001.ClosingDate4Choice *-- ISO20022.Colr005001.Date3Choice
    ISO20022.Colr005001.ClosingDate4Choice *-- ISO20022.Colr005001.DateAndDateTime2Choice
    class ISO20022.Colr005001.CollateralAccount3 {
        + Nm  : String
        + Tp  : ISO20022.Colr005001.CollateralAccountIdentificationType3Choice
        + Id  : String
    }
    ISO20022.Colr005001.CollateralAccount3 *-- ISO20022.Colr005001.CollateralAccountIdentificationType3Choice
    class ISO20022.Colr005001.CollateralAccountIdentificationType3Choice {
        + Prtry  : ISO20022.Colr005001.GenericIdentification36
        + Tp  : String
    }
    ISO20022.Colr005001.CollateralAccountIdentificationType3Choice *-- ISO20022.Colr005001.GenericIdentification36
    class ISO20022.Colr005001.CollateralAccountType1Code {
        DFLT = 
        MGIN = 
        LIPR = 
        CLIE = 
        HOUS = 
    }
    class ISO20022.Colr005001.CollateralCancellationReason1 {
        + CxlRsnCd  : ISO20022.Colr005001.CollateralCancellationType1Choice
        + AddtlInf  : String
    }
    ISO20022.Colr005001.CollateralCancellationReason1 *-- ISO20022.Colr005001.CollateralCancellationType1Choice
    class ISO20022.Colr005001.CollateralCancellationType1Choice {
        + Prtry  : ISO20022.Colr005001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr005001.CollateralCancellationType1Choice *-- ISO20022.Colr005001.GenericIdentification30
    class ISO20022.Colr005001.CollateralManagementCancellationReason1Code {
        PNSU = 
        PRER = 
    }
    class ISO20022.Colr005001.CollateralManagementCancellationRequestV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr005001.SupplementaryData1~
        # CxlRsn  : ISO20022.Colr005001.CollateralCancellationReason1
        # Oblgtn  : ISO20022.Colr005001.Obligation8
        # Ref  : ISO20022.Colr005001.Reference3Choice
    }
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.SupplementaryData1
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.CollateralCancellationReason1
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.Obligation8
    ISO20022.Colr005001.CollateralManagementCancellationRequestV06 *-- ISO20022.Colr005001.Reference3Choice
    class ISO20022.Colr005001.CollateralRole1Code {
        TAKE = 
        GIVE = 
    }
    class ISO20022.Colr005001.CollateralTransactionType1Choice {
        + Prtry  : ISO20022.Colr005001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr005001.CollateralTransactionType1Choice *-- ISO20022.Colr005001.GenericIdentification30
    class ISO20022.Colr005001.CollateralTransactionType1Code {
        TERM = 
        RATA = 
        PADJ = 
        MADJ = 
        INIT = 
        DBVT = 
        DADJ = 
        CADJ = 
        CDTA = 
        AADJ = 
    }
    class ISO20022.Colr005001.Date3Choice {
        + Prtry  : ISO20022.Colr005001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr005001.Date3Choice *-- ISO20022.Colr005001.GenericIdentification30
    class ISO20022.Colr005001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Colr005001.DateType2Code {
        OPEN = 
    }
    class ISO20022.Colr005001.ExposureType11Code {
        SHSL = 
        REPO = 
        TRBD = 
        EQUI = 
        CCPC = 
        UDMS = 
        TRCP = 
        TBAS = 
        SWPT = 
        SCIE = 
        SCIR = 
        SLEB = 
        SCRP = 
        SBSC = 
        SLOA = 
        RVPO = 
        OTCD = 
        LIQU = 
        OPTN = 
        FUTR = 
        FORW = 
        FORX = 
        FIXI = 
        EXPT = 
        EXTD = 
        EQUS = 
        EQPT = 
        CRPR = 
        CCIR = 
        CRSP = 
        CRTL = 
        CRDS = 
        COMM = 
        CBCO = 
        PAYM = 
        BFWD = 
    }
    class ISO20022.Colr005001.ExposureType21Choice {
        + Prtry  : ISO20022.Colr005001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Colr005001.ExposureType21Choice *-- ISO20022.Colr005001.GenericIdentification30
    class ISO20022.Colr005001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr005001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Colr005001.NameAndAddress6 {
        + Adr  : ISO20022.Colr005001.PostalAddress2
        + Nm  : String
    }
    ISO20022.Colr005001.NameAndAddress6 *-- ISO20022.Colr005001.PostalAddress2
    class ISO20022.Colr005001.Obligation8 {
        + SttlmPrc  : ISO20022.Colr005001.GenericIdentification30
        + ReqdExctnDt  : ISO20022.Colr005001.DateAndDateTime2Choice
        + ClsgDt  : ISO20022.Colr005001.ClosingDate4Choice
        + ValtnDt  : ISO20022.Colr005001.DateAndDateTime2Choice
        + XpsrAmt  : ISO20022.Colr005001.ActiveOrHistoricCurrencyAndAmount
        + CollSd  : String
        + CollTxTp  : ISO20022.Colr005001.CollateralTransactionType1Choice
        + XpsrTp  : ISO20022.Colr005001.ExposureType21Choice
        + BlckChainAdrOrWllt  : ISO20022.Colr005001.BlockChainAddressWallet5
        + CollAcctId  : ISO20022.Colr005001.CollateralAccount3
        + SvcgPtyB  : ISO20022.Colr005001.PartyIdentification178Choice
        + PtyB  : ISO20022.Colr005001.PartyIdentification178Choice
        + SvcgPtyA  : ISO20022.Colr005001.PartyIdentification178Choice
        + PtyA  : ISO20022.Colr005001.PartyIdentification178Choice
    }
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.GenericIdentification30
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.DateAndDateTime2Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.ClosingDate4Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.DateAndDateTime2Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.CollateralTransactionType1Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.ExposureType21Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.BlockChainAddressWallet5
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.CollateralAccount3
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.PartyIdentification178Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.PartyIdentification178Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.PartyIdentification178Choice
    ISO20022.Colr005001.Obligation8 *-- ISO20022.Colr005001.PartyIdentification178Choice
    class ISO20022.Colr005001.PartyIdentification178Choice {
        + NmAndAdr  : ISO20022.Colr005001.NameAndAddress6
        + PrtryId  : ISO20022.Colr005001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Colr005001.PartyIdentification178Choice *-- ISO20022.Colr005001.NameAndAddress6
    ISO20022.Colr005001.PartyIdentification178Choice *-- ISO20022.Colr005001.GenericIdentification36
    class ISO20022.Colr005001.PostalAddress2 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Colr005001.Reference3Choice {
        + TrptyAgtSvcPrvdrCollTxId  : String
        + TrptyAgtSvcPrvdrCollInstrId  : String
        + MrgnCallRspnId  : String
        + MrgnCallReqId  : String
        + IntrstPmtStmtId  : String
        + IntrstPmtRspnId  : String
        + IntrstPmtReqId  : String
        + DsptNtfctnId  : String
        + CmonTxId  : String
        + CollSbstitnRspnId  : String
        + CollSbstitnReqId  : String
        + CollSbstitnConfId  : String
        + CollPrpslRspnId  : String
        + CollPrpslId  : String
        + ClntCollTxId  : String
        + ClntCollInstrId  : String
    }
    class ISO20022.Colr005001.SupplementaryData1 {
        + Envlp  : ISO20022.Colr005001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Colr005001.SupplementaryData1 *-- ISO20022.Colr005001.SupplementaryDataEnvelope1
    class ISO20022.Colr005001.SupplementaryDataEnvelope1 {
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

## Value ISO20022.Colr005001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Colr005001.BlockChainAddressWallet5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr005001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr005001.ClosingDate4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Colr005001.Date3Choice||XmlElement()||
|+|Dt|ISO20022.Colr005001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Value ISO20022.Colr005001.CollateralAccount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Colr005001.CollateralAccountIdentificationType3Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Colr005001.CollateralAccountIdentificationType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr005001.GenericIdentification36||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Tp))|

---

## Enum ISO20022.Colr005001.CollateralAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFLT|Int32||XmlEnum("""DFLT""")||
||MGIN|Int32||XmlEnum("""MGIN""")||
||LIPR|Int32||XmlEnum("""LIPR""")||
||CLIE|Int32||XmlEnum("""CLIE""")||
||HOUS|Int32||XmlEnum("""HOUS""")||

---

## Value ISO20022.Colr005001.CollateralCancellationReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlRsnCd|ISO20022.Colr005001.CollateralCancellationType1Choice||XmlElement()||
|+|AddtlInf|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CxlRsnCd))|

---

## Value ISO20022.Colr005001.CollateralCancellationType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr005001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr005001.CollateralManagementCancellationReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PNSU|Int32||XmlEnum("""PNSU""")||
||PRER|Int32||XmlEnum("""PRER""")||

---

## Entity ISO20022.Colr005001.CollateralManagementCancellationRequestV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr005001.SupplementaryData1>||XmlElement()||
|#|CxlRsn|ISO20022.Colr005001.CollateralCancellationReason1||XmlElement()||
|#|Oblgtn|ISO20022.Colr005001.Obligation8||XmlElement()||
|#|Ref|ISO20022.Colr005001.Reference3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CxlRsn),validElement(Oblgtn),validElement(Ref))|

---

## Enum ISO20022.Colr005001.CollateralRole1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAKE|Int32||XmlEnum("""TAKE""")||
||GIVE|Int32||XmlEnum("""GIVE""")||

---

## Value ISO20022.Colr005001.CollateralTransactionType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr005001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Colr005001.CollateralTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TERM|Int32||XmlEnum("""TERM""")||
||RATA|Int32||XmlEnum("""RATA""")||
||PADJ|Int32||XmlEnum("""PADJ""")||
||MADJ|Int32||XmlEnum("""MADJ""")||
||INIT|Int32||XmlEnum("""INIT""")||
||DBVT|Int32||XmlEnum("""DBVT""")||
||DADJ|Int32||XmlEnum("""DADJ""")||
||CADJ|Int32||XmlEnum("""CADJ""")||
||CDTA|Int32||XmlEnum("""CDTA""")||
||AADJ|Int32||XmlEnum("""AADJ""")||

---

## Value ISO20022.Colr005001.Date3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr005001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr005001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Enum ISO20022.Colr005001.DateType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Type ISO20022.Colr005001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CollMgmtCxlReq|ISO20022.Colr005001.CollateralManagementCancellationRequestV06||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollMgmtCxlReq))|

---

## Enum ISO20022.Colr005001.ExposureType11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHSL|Int32||XmlEnum("""SHSL""")||
||REPO|Int32||XmlEnum("""REPO""")||
||TRBD|Int32||XmlEnum("""TRBD""")||
||EQUI|Int32||XmlEnum("""EQUI""")||
||CCPC|Int32||XmlEnum("""CCPC""")||
||UDMS|Int32||XmlEnum("""UDMS""")||
||TRCP|Int32||XmlEnum("""TRCP""")||
||TBAS|Int32||XmlEnum("""TBAS""")||
||SWPT|Int32||XmlEnum("""SWPT""")||
||SCIE|Int32||XmlEnum("""SCIE""")||
||SCIR|Int32||XmlEnum("""SCIR""")||
||SLEB|Int32||XmlEnum("""SLEB""")||
||SCRP|Int32||XmlEnum("""SCRP""")||
||SBSC|Int32||XmlEnum("""SBSC""")||
||SLOA|Int32||XmlEnum("""SLOA""")||
||RVPO|Int32||XmlEnum("""RVPO""")||
||OTCD|Int32||XmlEnum("""OTCD""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||FUTR|Int32||XmlEnum("""FUTR""")||
||FORW|Int32||XmlEnum("""FORW""")||
||FORX|Int32||XmlEnum("""FORX""")||
||FIXI|Int32||XmlEnum("""FIXI""")||
||EXPT|Int32||XmlEnum("""EXPT""")||
||EXTD|Int32||XmlEnum("""EXTD""")||
||EQUS|Int32||XmlEnum("""EQUS""")||
||EQPT|Int32||XmlEnum("""EQPT""")||
||CRPR|Int32||XmlEnum("""CRPR""")||
||CCIR|Int32||XmlEnum("""CCIR""")||
||CRSP|Int32||XmlEnum("""CRSP""")||
||CRTL|Int32||XmlEnum("""CRTL""")||
||CRDS|Int32||XmlEnum("""CRDS""")||
||COMM|Int32||XmlEnum("""COMM""")||
||CBCO|Int32||XmlEnum("""CBCO""")||
||PAYM|Int32||XmlEnum("""PAYM""")||
||BFWD|Int32||XmlEnum("""BFWD""")||

---

## Value ISO20022.Colr005001.ExposureType21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Colr005001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Colr005001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Colr005001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Colr005001.NameAndAddress6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Colr005001.PostalAddress2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Value ISO20022.Colr005001.Obligation8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmPrc|ISO20022.Colr005001.GenericIdentification30||XmlElement()||
|+|ReqdExctnDt|ISO20022.Colr005001.DateAndDateTime2Choice||XmlElement()||
|+|ClsgDt|ISO20022.Colr005001.ClosingDate4Choice||XmlElement()||
|+|ValtnDt|ISO20022.Colr005001.DateAndDateTime2Choice||XmlElement()||
|+|XpsrAmt|ISO20022.Colr005001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CollSd|String||XmlElement()||
|+|CollTxTp|ISO20022.Colr005001.CollateralTransactionType1Choice||XmlElement()||
|+|XpsrTp|ISO20022.Colr005001.ExposureType21Choice||XmlElement()||
|+|BlckChainAdrOrWllt|ISO20022.Colr005001.BlockChainAddressWallet5||XmlElement()||
|+|CollAcctId|ISO20022.Colr005001.CollateralAccount3||XmlElement()||
|+|SvcgPtyB|ISO20022.Colr005001.PartyIdentification178Choice||XmlElement()||
|+|PtyB|ISO20022.Colr005001.PartyIdentification178Choice||XmlElement()||
|+|SvcgPtyA|ISO20022.Colr005001.PartyIdentification178Choice||XmlElement()||
|+|PtyA|ISO20022.Colr005001.PartyIdentification178Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmPrc),validElement(ReqdExctnDt),validElement(ClsgDt),validElement(ValtnDt),validElement(XpsrAmt),validElement(CollTxTp),validElement(XpsrTp),validElement(BlckChainAdrOrWllt),validElement(CollAcctId),validElement(SvcgPtyB),validElement(PtyB),validElement(SvcgPtyA),validElement(PtyA))|

---

## Value ISO20022.Colr005001.PartyIdentification178Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Colr005001.NameAndAddress6||XmlElement()||
|+|PrtryId|ISO20022.Colr005001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Colr005001.PostalAddress2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Colr005001.Reference3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgtSvcPrvdrCollTxId|String||XmlElement()||
|+|TrptyAgtSvcPrvdrCollInstrId|String||XmlElement()||
|+|MrgnCallRspnId|String||XmlElement()||
|+|MrgnCallReqId|String||XmlElement()||
|+|IntrstPmtStmtId|String||XmlElement()||
|+|IntrstPmtRspnId|String||XmlElement()||
|+|IntrstPmtReqId|String||XmlElement()||
|+|DsptNtfctnId|String||XmlElement()||
|+|CmonTxId|String||XmlElement()||
|+|CollSbstitnRspnId|String||XmlElement()||
|+|CollSbstitnReqId|String||XmlElement()||
|+|CollSbstitnConfId|String||XmlElement()||
|+|CollPrpslRspnId|String||XmlElement()||
|+|CollPrpslId|String||XmlElement()||
|+|ClntCollTxId|String||XmlElement()||
|+|ClntCollInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(TrptyAgtSvcPrvdrCollTxId,TrptyAgtSvcPrvdrCollInstrId,MrgnCallRspnId,MrgnCallReqId,IntrstPmtStmtId,IntrstPmtRspnId,IntrstPmtReqId,DsptNtfctnId,CmonTxId,CollSbstitnRspnId,CollSbstitnReqId,CollSbstitnConfId,CollPrpslRspnId,CollPrpslId,ClntCollTxId,ClntCollInstrId))|

---

## Value ISO20022.Colr005001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Colr005001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Colr005001.SupplementaryDataEnvelope1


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

