# semt.042.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt042001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Semt042001.DateAndDateTimeChoice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Semt042001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt042001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Semt042001.HoldingAccountLevel1Code {
        LVL9 = 
        LVL8 = 
        LVL7 = 
        LVL6 = 
        LVL5 = 
        LVL4 = 
        LVL3 = 
        LVL2 = 
        LVL1 = 
        SAFE = 
    }
    class ISO20022.Semt042001.HoldingRejectionReason41Code {
        NTAV = 
        OWNT = 
        SAID = 
        REFE = 
        PERI = 
        ELIG = 
        NINV = 
        INNA = 
        MUNO = 
        IPOA = 
        MCER = 
        BOIS = 
        MINO = 
        LATT = 
        INUK = 
        VALR = 
        INVL = 
        INVN = 
        INVE = 
        ICOL = 
        INHO = 
        CONL = 
        COMC = 
        CASH = 
        ADEA = 
        INVB = 
        NRGN = 
        NARR = 
        ULNK = 
        TERM = 
        DDEA = 
        UKWN = 
        SETR = 
        TQNP = 
        NCRR = 
        DMON = 
        SAFE = 
        RCUS = 
        DEPT = 
        EQTY = 
        DQUA = 
        QUNP = 
        IVAG = 
        PRIC = 
        PLCE = 
        INPS = 
        CORR = 
        DISP = 
        AGID = 
        NAUT = 
        NOAP = 
        NINS = 
        NOHO = 
        SECO = 
        STAR = 
        ENDP = 
        DSEC = 
        INUS = 
        INVM = 
        INMO = 
        OPTY = 
        OPTI = 
        INDT = 
        INVA = 
        IACT = 
        DCUS = 
        DADR = 
        BREF = 
        BPAR = 
        CERT = 
        INTE = 
        AGIN = 
        INID = 
        INPR = 
    }
    class ISO20022.Semt042001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Semt042001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Semt042001.NameAndAddress5 {
        + Adr  : ISO20022.Semt042001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Semt042001.NameAndAddress5 *-- ISO20022.Semt042001.PostalAddress1
    class ISO20022.Semt042001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Semt042001.NumberOfItemsPerStatus1 {
        + NbOfItms  : String
        + Sts  : String
    }
    class ISO20022.Semt042001.OtherIdentification1 {
        + Tp  : ISO20022.Semt042001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Semt042001.OtherIdentification1 *-- ISO20022.Semt042001.IdentificationSource3Choice
    class ISO20022.Semt042001.Pagination {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Semt042001.PartyIdentification100 {
        + LEI  : String
        + Id  : ISO20022.Semt042001.PartyIdentification71Choice
    }
    ISO20022.Semt042001.PartyIdentification100 *-- ISO20022.Semt042001.PartyIdentification71Choice
    class ISO20022.Semt042001.PartyIdentification71Choice {
        + NmAndAdr  : ISO20022.Semt042001.NameAndAddress5
        + PrtryId  : ISO20022.Semt042001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Semt042001.PartyIdentification71Choice *-- ISO20022.Semt042001.NameAndAddress5
    ISO20022.Semt042001.PartyIdentification71Choice *-- ISO20022.Semt042001.GenericIdentification36
    class ISO20022.Semt042001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Semt042001.ReportItem1 {
        + ItmDt  : DateTime
        + FinInstrmId  : ISO20022.Semt042001.SecurityIdentification19
        + AcctLvl  : String
        + AcctId  : ISO20022.Semt042001.SecuritiesAccount19
    }
    ISO20022.Semt042001.ReportItem1 *-- ISO20022.Semt042001.SecurityIdentification19
    ISO20022.Semt042001.ReportItem1 *-- ISO20022.Semt042001.SecuritiesAccount19
    class ISO20022.Semt042001.ReportItemRejectionReason1Choice {
        + Prtry  : ISO20022.Semt042001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Semt042001.ReportItemRejectionReason1Choice *-- ISO20022.Semt042001.GenericIdentification30
    class ISO20022.Semt042001.ReportItemStatus1 {
        + RptItm  : global::System.Collections.Generic.List~ISO20022.Semt042001.ReportItem1~
        + AddtlRsnInf  : String
        + Xcptn  : ISO20022.Semt042001.ReportItemRejectionReason1Choice
    }
    ISO20022.Semt042001.ReportItemStatus1 *-- ISO20022.Semt042001.ReportItem1
    ISO20022.Semt042001.ReportItemStatus1 *-- ISO20022.Semt042001.ReportItemRejectionReason1Choice
    class ISO20022.Semt042001.ReportItemStatus1Choice {
        + Rjctd  : ISO20022.Semt042001.ReportItemStatus1
        + AccptdWthXcptn  : global::System.Collections.Generic.List~ISO20022.Semt042001.ReportItemStatus1~
        + Accptd  : String
    }
    ISO20022.Semt042001.ReportItemStatus1Choice *-- ISO20022.Semt042001.ReportItemStatus1
    ISO20022.Semt042001.ReportItemStatus1Choice *-- ISO20022.Semt042001.ReportItemStatus1
    class ISO20022.Semt042001.ReportItemStatus1Code {
        REJT = 
        ACPD = 
    }
    class ISO20022.Semt042001.SecuritiesAccount19 {
        + Nm  : String
        + Tp  : ISO20022.Semt042001.GenericIdentification30
        + Id  : String
    }
    ISO20022.Semt042001.SecuritiesAccount19 *-- ISO20022.Semt042001.GenericIdentification30
    class ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 {
        # MsgId  : ISO20022.Semt042001.MessageIdentification1
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt042001.SupplementaryData1~
        + NbOfItmsPerSts  : global::System.Collections.Generic.List~ISO20022.Semt042001.NumberOfItemsPerStatus1~
        + Sts  : ISO20022.Semt042001.ReportItemStatus1Choice
        + RltdStmt  : ISO20022.Semt042001.StatementReference1
        + RcvrId  : ISO20022.Semt042001.PartyIdentification100
        + SndrId  : ISO20022.Semt042001.PartyIdentification100
    }
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.MessageIdentification1
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.SupplementaryData1
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.NumberOfItemsPerStatus1
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.ReportItemStatus1Choice
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.StatementReference1
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.PartyIdentification100
    ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01 *-- ISO20022.Semt042001.PartyIdentification100
    class ISO20022.Semt042001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Semt042001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Semt042001.SecurityIdentification19 *-- ISO20022.Semt042001.OtherIdentification1
    class ISO20022.Semt042001.StatementReference1 {
        + Pgntn  : ISO20022.Semt042001.Pagination
        + StmtDtTm  : ISO20022.Semt042001.DateAndDateTimeChoice
        + StmtId  : String
    }
    ISO20022.Semt042001.StatementReference1 *-- ISO20022.Semt042001.Pagination
    ISO20022.Semt042001.StatementReference1 *-- ISO20022.Semt042001.DateAndDateTimeChoice
    class ISO20022.Semt042001.SupplementaryData1 {
        + Envlp  : ISO20022.Semt042001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Semt042001.SupplementaryData1 *-- ISO20022.Semt042001.SupplementaryDataEnvelope1
    class ISO20022.Semt042001.SupplementaryDataEnvelope1 {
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

## Enum ISO20022.Semt042001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Semt042001.DateAndDateTimeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Type ISO20022.Semt042001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesBalTrnsprncyRptStsAdvc|ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesBalTrnsprncyRptStsAdvc))|

---

## Value ISO20022.Semt042001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Semt042001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Semt042001.HoldingAccountLevel1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LVL9|Int32||XmlEnum("""LVL9""")||
||LVL8|Int32||XmlEnum("""LVL8""")||
||LVL7|Int32||XmlEnum("""LVL7""")||
||LVL6|Int32||XmlEnum("""LVL6""")||
||LVL5|Int32||XmlEnum("""LVL5""")||
||LVL4|Int32||XmlEnum("""LVL4""")||
||LVL3|Int32||XmlEnum("""LVL3""")||
||LVL2|Int32||XmlEnum("""LVL2""")||
||LVL1|Int32||XmlEnum("""LVL1""")||
||SAFE|Int32||XmlEnum("""SAFE""")||

---

## Enum ISO20022.Semt042001.HoldingRejectionReason41Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NTAV|Int32||XmlEnum("""NTAV""")||
||OWNT|Int32||XmlEnum("""OWNT""")||
||SAID|Int32||XmlEnum("""SAID""")||
||REFE|Int32||XmlEnum("""REFE""")||
||PERI|Int32||XmlEnum("""PERI""")||
||ELIG|Int32||XmlEnum("""ELIG""")||
||NINV|Int32||XmlEnum("""NINV""")||
||INNA|Int32||XmlEnum("""INNA""")||
||MUNO|Int32||XmlEnum("""MUNO""")||
||IPOA|Int32||XmlEnum("""IPOA""")||
||MCER|Int32||XmlEnum("""MCER""")||
||BOIS|Int32||XmlEnum("""BOIS""")||
||MINO|Int32||XmlEnum("""MINO""")||
||LATT|Int32||XmlEnum("""LATT""")||
||INUK|Int32||XmlEnum("""INUK""")||
||VALR|Int32||XmlEnum("""VALR""")||
||INVL|Int32||XmlEnum("""INVL""")||
||INVN|Int32||XmlEnum("""INVN""")||
||INVE|Int32||XmlEnum("""INVE""")||
||ICOL|Int32||XmlEnum("""ICOL""")||
||INHO|Int32||XmlEnum("""INHO""")||
||CONL|Int32||XmlEnum("""CONL""")||
||COMC|Int32||XmlEnum("""COMC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||INVB|Int32||XmlEnum("""INVB""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||NARR|Int32||XmlEnum("""NARR""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||TERM|Int32||XmlEnum("""TERM""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||UKWN|Int32||XmlEnum("""UKWN""")||
||SETR|Int32||XmlEnum("""SETR""")||
||TQNP|Int32||XmlEnum("""TQNP""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||DMON|Int32||XmlEnum("""DMON""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RCUS|Int32||XmlEnum("""RCUS""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||EQTY|Int32||XmlEnum("""EQTY""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||QUNP|Int32||XmlEnum("""QUNP""")||
||IVAG|Int32||XmlEnum("""IVAG""")||
||PRIC|Int32||XmlEnum("""PRIC""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||INPS|Int32||XmlEnum("""INPS""")||
||CORR|Int32||XmlEnum("""CORR""")||
||DISP|Int32||XmlEnum("""DISP""")||
||AGID|Int32||XmlEnum("""AGID""")||
||NAUT|Int32||XmlEnum("""NAUT""")||
||NOAP|Int32||XmlEnum("""NOAP""")||
||NINS|Int32||XmlEnum("""NINS""")||
||NOHO|Int32||XmlEnum("""NOHO""")||
||SECO|Int32||XmlEnum("""SECO""")||
||STAR|Int32||XmlEnum("""STAR""")||
||ENDP|Int32||XmlEnum("""ENDP""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||INUS|Int32||XmlEnum("""INUS""")||
||INVM|Int32||XmlEnum("""INVM""")||
||INMO|Int32||XmlEnum("""INMO""")||
||OPTY|Int32||XmlEnum("""OPTY""")||
||OPTI|Int32||XmlEnum("""OPTI""")||
||INDT|Int32||XmlEnum("""INDT""")||
||INVA|Int32||XmlEnum("""INVA""")||
||IACT|Int32||XmlEnum("""IACT""")||
||DCUS|Int32||XmlEnum("""DCUS""")||
||DADR|Int32||XmlEnum("""DADR""")||
||BREF|Int32||XmlEnum("""BREF""")||
||BPAR|Int32||XmlEnum("""BPAR""")||
||CERT|Int32||XmlEnum("""CERT""")||
||INTE|Int32||XmlEnum("""INTE""")||
||AGIN|Int32||XmlEnum("""AGIN""")||
||INID|Int32||XmlEnum("""INID""")||
||INPR|Int32||XmlEnum("""INPR""")||

---

## Value ISO20022.Semt042001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt042001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Semt042001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Semt042001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Semt042001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Semt042001.NumberOfItemsPerStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NbOfItms|String||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NbOfItms""",NbOfItms,"""[0-9]{1,15}"""))|

---

## Value ISO20022.Semt042001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Semt042001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Semt042001.Pagination


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5}"""))|

---

## Value ISO20022.Semt042001.PartyIdentification100


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Id|ISO20022.Semt042001.PartyIdentification71Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Id))|

---

## Value ISO20022.Semt042001.PartyIdentification71Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Semt042001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Semt042001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Semt042001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Semt042001.ReportItem1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ItmDt|DateTime||XmlElement()||
|+|FinInstrmId|ISO20022.Semt042001.SecurityIdentification19||XmlElement()||
|+|AcctLvl|String||XmlElement()||
|+|AcctId|ISO20022.Semt042001.SecuritiesAccount19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmId),validElement(AcctId))|

---

## Value ISO20022.Semt042001.ReportItemRejectionReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Semt042001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Semt042001.ReportItemStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RptItm|global::System.Collections.Generic.List<ISO20022.Semt042001.ReportItem1>||XmlElement()||
|+|AddtlRsnInf|String||XmlElement()||
|+|Xcptn|ISO20022.Semt042001.ReportItemRejectionReason1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RptItm""",RptItm),validElement(RptItm),validElement(Xcptn))|

---

## Value ISO20022.Semt042001.ReportItemStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rjctd|ISO20022.Semt042001.ReportItemStatus1||XmlElement()||
|+|AccptdWthXcptn|global::System.Collections.Generic.List<ISO20022.Semt042001.ReportItemStatus1>||XmlElement()||
|+|Accptd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rjctd),validRequired("""AccptdWthXcptn""",AccptdWthXcptn),validList("""AccptdWthXcptn""",AccptdWthXcptn),validElement(AccptdWthXcptn),validChoice(Rjctd,AccptdWthXcptn,Accptd))|

---

## Enum ISO20022.Semt042001.ReportItemStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REJT|Int32||XmlEnum("""REJT""")||
||ACPD|Int32||XmlEnum("""ACPD""")||

---

## Value ISO20022.Semt042001.SecuritiesAccount19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Semt042001.GenericIdentification30||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Entity ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Semt042001.MessageIdentification1||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt042001.SupplementaryData1>||XmlElement()||
|+|NbOfItmsPerSts|global::System.Collections.Generic.List<ISO20022.Semt042001.NumberOfItemsPerStatus1>||XmlElement()||
|+|Sts|ISO20022.Semt042001.ReportItemStatus1Choice||XmlElement()||
|+|RltdStmt|ISO20022.Semt042001.StatementReference1||XmlElement()||
|+|RcvrId|ISO20022.Semt042001.PartyIdentification100||XmlElement()||
|+|SndrId|ISO20022.Semt042001.PartyIdentification100||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""NbOfItmsPerSts""",NbOfItmsPerSts),validListMax("""NbOfItmsPerSts""",NbOfItmsPerSts,2),validElement(NbOfItmsPerSts),validElement(Sts),validElement(RltdStmt),validElement(RcvrId),validElement(SndrId),validElement(MsgId))|

---

## Value ISO20022.Semt042001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Semt042001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""))|

---

## Value ISO20022.Semt042001.StatementReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pgntn|ISO20022.Semt042001.Pagination||XmlElement()||
|+|StmtDtTm|ISO20022.Semt042001.DateAndDateTimeChoice||XmlElement()||
|+|StmtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pgntn),validElement(StmtDtTm))|

---

## Value ISO20022.Semt042001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Semt042001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Semt042001.SupplementaryDataEnvelope1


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

