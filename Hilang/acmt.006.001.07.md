# acmt.006.001.07
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Acmt006001.AcceptedStatusReason1Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.AcceptedStatusReason1Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.AcceptedStatusReason1Code {
        SECT = 
        PLAC = 
    }
    class ISO20022.Acmt006001.Account23 {
        + RltdAcctDtls  : ISO20022.Acmt006001.GenericIdentification1
        + AcctId  : String
    }
    ISO20022.Acmt006001.Account23 *-- ISO20022.Acmt006001.GenericIdentification1
    class ISO20022.Acmt006001.AccountManagementStatus1Code {
        STNP = 
        EXEC = 
        ACCP = 
        RECE = 
    }
    class ISO20022.Acmt006001.AccountManagementStatusAndReason5 {
        + CRSRptgDt  : DateTime
        + FATCARptgDt  : DateTime
        + BlckdSts  : ISO20022.Acmt006001.BlockedStatusReason2Choice
        + AcctSts  : ISO20022.Acmt006001.AccountStatus2
        + AcctId  : String
        + ExstgAcctId  : global::System.Collections.Generic.List~ISO20022.Acmt006001.Account23~
        + AcctApplId  : String
        + StsRsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.AcceptedStatusReason1Choice~
        + Sts  : ISO20022.Acmt006001.Status25Choice
    }
    ISO20022.Acmt006001.AccountManagementStatusAndReason5 *-- ISO20022.Acmt006001.BlockedStatusReason2Choice
    ISO20022.Acmt006001.AccountManagementStatusAndReason5 *-- ISO20022.Acmt006001.AccountStatus2
    ISO20022.Acmt006001.AccountManagementStatusAndReason5 *-- ISO20022.Acmt006001.Account23
    ISO20022.Acmt006001.AccountManagementStatusAndReason5 *-- ISO20022.Acmt006001.AcceptedStatusReason1Choice
    ISO20022.Acmt006001.AccountManagementStatusAndReason5 *-- ISO20022.Acmt006001.Status25Choice
    class ISO20022.Acmt006001.AccountManagementStatusReportV07 {
        # MsgId  : ISO20022.Acmt006001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.Extension1~
        + MktPrctcVrsn  : ISO20022.Acmt006001.MarketPracticeVersion1
        + StsRpt  : ISO20022.Acmt006001.AccountManagementStatusAndReason5
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Acmt006001.AdditionalReference13~
    }
    ISO20022.Acmt006001.AccountManagementStatusReportV07 *-- ISO20022.Acmt006001.MessageIdentification1
    ISO20022.Acmt006001.AccountManagementStatusReportV07 *-- ISO20022.Acmt006001.Extension1
    ISO20022.Acmt006001.AccountManagementStatusReportV07 *-- ISO20022.Acmt006001.MarketPracticeVersion1
    ISO20022.Acmt006001.AccountManagementStatusReportV07 *-- ISO20022.Acmt006001.AccountManagementStatusAndReason5
    ISO20022.Acmt006001.AccountManagementStatusReportV07 *-- ISO20022.Acmt006001.AdditionalReference13
    class ISO20022.Acmt006001.AccountStatus2 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Acmt006001.OtherAccountStatus1~
        + ClsrPdg  : ISO20022.Acmt006001.ClosurePendingStatusReason1Choice
        + Clsd  : ISO20022.Acmt006001.ClosedStatusReason1Choice
        + Profrm  : ISO20022.Acmt006001.ProformaStatusReason1Choice
        + PdgOpng  : ISO20022.Acmt006001.PendingOpeningStatusReason1Choice
        + Pdg  : ISO20022.Acmt006001.PendingStatusReason1Choice
        + Dsbld  : ISO20022.Acmt006001.DisabledStatusReason1Choice
        + Nbld  : ISO20022.Acmt006001.EnabledStatusReason1Choice
    }
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.OtherAccountStatus1
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.ClosurePendingStatusReason1Choice
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.ClosedStatusReason1Choice
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.ProformaStatusReason1Choice
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.PendingOpeningStatusReason1Choice
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.PendingStatusReason1Choice
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.DisabledStatusReason1Choice
    ISO20022.Acmt006001.AccountStatus2 *-- ISO20022.Acmt006001.EnabledStatusReason1Choice
    class ISO20022.Acmt006001.AdditionalReference13 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Acmt006001.PartyIdentification125Choice
        + Ref  : String
    }
    ISO20022.Acmt006001.AdditionalReference13 *-- ISO20022.Acmt006001.PartyIdentification125Choice
    class ISO20022.Acmt006001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Acmt006001.BlockedReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt006001.BlockedReason2Choice *-- ISO20022.Acmt006001.GenericIdentification47
    class ISO20022.Acmt006001.BlockedReason2Code {
        TRAN = 
        SANC = 
        TRPE = 
        PLDG = 
        PCOM = 
        MORT = 
        CNFS = 
        CMMT = 
        BKRP = 
    }
    class ISO20022.Acmt006001.BlockedStatusReason2 {
        + AddtlInf  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.BlockedReason2Choice~
        + Blckd  : String
        + TxTp  : ISO20022.Acmt006001.TransactionType5Choice
    }
    ISO20022.Acmt006001.BlockedStatusReason2 *-- ISO20022.Acmt006001.BlockedReason2Choice
    ISO20022.Acmt006001.BlockedStatusReason2 *-- ISO20022.Acmt006001.TransactionType5Choice
    class ISO20022.Acmt006001.BlockedStatusReason2Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.BlockedStatusReason2~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.BlockedStatusReason2Choice *-- ISO20022.Acmt006001.BlockedStatusReason2
    class ISO20022.Acmt006001.ClosedStatusReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.ClosedStatusReason2Choice
    }
    ISO20022.Acmt006001.ClosedStatusReason1 *-- ISO20022.Acmt006001.ClosedStatusReason2Choice
    class ISO20022.Acmt006001.ClosedStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.ClosedStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.ClosedStatusReason1Choice *-- ISO20022.Acmt006001.ClosedStatusReason1
    class ISO20022.Acmt006001.ClosedStatusReason1Code {
        CLIN = 
        ASIN = 
    }
    class ISO20022.Acmt006001.ClosedStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.ClosedStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.ClosurePendingStatusReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.ClosurePendingStatusReason2Choice
    }
    ISO20022.Acmt006001.ClosurePendingStatusReason1 *-- ISO20022.Acmt006001.ClosurePendingStatusReason2Choice
    class ISO20022.Acmt006001.ClosurePendingStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.ClosurePendingStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.ClosurePendingStatusReason1Choice *-- ISO20022.Acmt006001.ClosurePendingStatusReason1
    class ISO20022.Acmt006001.ClosurePendingStatusReason1Code {
        PEND = 
        CLOS = 
    }
    class ISO20022.Acmt006001.ClosurePendingStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.ClosurePendingStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.DisabledReason2Code {
        REJT = 
        TRAN = 
        SANC = 
        TRPE = 
        PLDG = 
        PCOM = 
        MORT = 
        CNFS = 
        CMMT = 
        BKRP = 
        CLOS = 
    }
    class ISO20022.Acmt006001.DisabledStatusReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.DisabledStatusReason2Choice
    }
    ISO20022.Acmt006001.DisabledStatusReason1 *-- ISO20022.Acmt006001.DisabledStatusReason2Choice
    class ISO20022.Acmt006001.DisabledStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.DisabledStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.DisabledStatusReason1Choice *-- ISO20022.Acmt006001.DisabledStatusReason1
    class ISO20022.Acmt006001.DisabledStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.DisabledStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.EnabledStatusReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.EnabledStatusReason2Choice
    }
    ISO20022.Acmt006001.EnabledStatusReason1 *-- ISO20022.Acmt006001.EnabledStatusReason2Choice
    class ISO20022.Acmt006001.EnabledStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.EnabledStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.EnabledStatusReason1Choice *-- ISO20022.Acmt006001.EnabledStatusReason1
    class ISO20022.Acmt006001.EnabledStatusReason1Code {
        MODI = 
    }
    class ISO20022.Acmt006001.EnabledStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.EnabledStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Acmt006001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Acmt006001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Acmt006001.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Acmt006001.InvestmentFundTransactionType1Code {
        SUAA = 
        SSPL = 
        RDIV = 
        RWPL = 
        REAA = 
        OTHR = 
        INSP = 
        DIVI = 
        CROO = 
        CROI = 
        CAEV = 
        DIVP = 
        CWIT = 
        CDEP = 
        REDM = 
        SUBS = 
        TOUT = 
        TRIN = 
        SWIO = 
        BUYI = 
        SELL = 
        ALLL = 
    }
    class ISO20022.Acmt006001.MarketPracticeVersion1 {
        + Nb  : String
        + Dt  : String
        + Nm  : String
    }
    class ISO20022.Acmt006001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Acmt006001.NameAndAddress5 {
        + Adr  : ISO20022.Acmt006001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Acmt006001.NameAndAddress5 *-- ISO20022.Acmt006001.PostalAddress1
    class ISO20022.Acmt006001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Acmt006001.OtherAccountStatus1 {
        + Rsn  : ISO20022.Acmt006001.GenericIdentification36
        + Sts  : ISO20022.Acmt006001.GenericIdentification36
    }
    ISO20022.Acmt006001.OtherAccountStatus1 *-- ISO20022.Acmt006001.GenericIdentification36
    ISO20022.Acmt006001.OtherAccountStatus1 *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.PartyIdentification125Choice {
        + NmAndAdr  : ISO20022.Acmt006001.NameAndAddress5
        + PrtryId  : ISO20022.Acmt006001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Acmt006001.PartyIdentification125Choice *-- ISO20022.Acmt006001.NameAndAddress5
    ISO20022.Acmt006001.PartyIdentification125Choice *-- ISO20022.Acmt006001.GenericIdentification1
    class ISO20022.Acmt006001.PendingOpeningStatusReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.PendingOpeningStatusReason2Choice
    }
    ISO20022.Acmt006001.PendingOpeningStatusReason1 *-- ISO20022.Acmt006001.PendingOpeningStatusReason2Choice
    class ISO20022.Acmt006001.PendingOpeningStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.PendingOpeningStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.PendingOpeningStatusReason1Choice *-- ISO20022.Acmt006001.PendingOpeningStatusReason1
    class ISO20022.Acmt006001.PendingOpeningStatusReason1Code {
        RIGH = 
        REST = 
        NOTO = 
        KYCM = 
        FRDM = 
        ATHP = 
        ATHR = 
    }
    class ISO20022.Acmt006001.PendingOpeningStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.PendingOpeningStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.PendingStatusReason14 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.PendingStatusReason2Choice
    }
    ISO20022.Acmt006001.PendingStatusReason14 *-- ISO20022.Acmt006001.PendingStatusReason2Choice
    class ISO20022.Acmt006001.PendingStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.PendingStatusReason14~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.PendingStatusReason1Choice *-- ISO20022.Acmt006001.PendingStatusReason14
    class ISO20022.Acmt006001.PendingStatusReason1Code {
        MODI = 
        ATHP = 
        ATHR = 
        RIGH = 
        FRDM = 
        KYCM = 
    }
    class ISO20022.Acmt006001.PendingStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.PendingStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Acmt006001.ProformaStatusReason1 {
        + AddtlInf  : String
        + Cd  : ISO20022.Acmt006001.ProformaStatusReason2Choice
    }
    ISO20022.Acmt006001.ProformaStatusReason1 *-- ISO20022.Acmt006001.ProformaStatusReason2Choice
    class ISO20022.Acmt006001.ProformaStatusReason1Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Acmt006001.ProformaStatusReason1~
        + NoSpcfdRsn  : String
    }
    ISO20022.Acmt006001.ProformaStatusReason1Choice *-- ISO20022.Acmt006001.ProformaStatusReason1
    class ISO20022.Acmt006001.ProformaStatusReason1Code {
        RIGH = 
        MODI = 
    }
    class ISO20022.Acmt006001.ProformaStatusReason2Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.ProformaStatusReason2Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.RejectedReason16Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Acmt006001.RejectedReason16Choice *-- ISO20022.Acmt006001.GenericIdentification36
    class ISO20022.Acmt006001.RejectedStatusReason6Code {
        NSLA = 
        SAFE = 
    }
    class ISO20022.Acmt006001.RejectionReason31 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Acmt006001.RejectedReason16Choice
    }
    ISO20022.Acmt006001.RejectionReason31 *-- ISO20022.Acmt006001.RejectedReason16Choice
    class ISO20022.Acmt006001.Status25Choice {
        + Rjctd  : global::System.Collections.Generic.List~ISO20022.Acmt006001.RejectionReason31~
        + Sts  : String
    }
    ISO20022.Acmt006001.Status25Choice *-- ISO20022.Acmt006001.RejectionReason31
    class ISO20022.Acmt006001.TransactionType5Choice {
        + Prtry  : ISO20022.Acmt006001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Acmt006001.TransactionType5Choice *-- ISO20022.Acmt006001.GenericIdentification47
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

## Value ISO20022.Acmt006001.AcceptedStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt006001.AcceptedStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECT|Int32||XmlEnum("""SECT""")||
||PLAC|Int32||XmlEnum("""PLAC""")||

---

## Value ISO20022.Acmt006001.Account23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltdAcctDtls|ISO20022.Acmt006001.GenericIdentification1||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RltdAcctDtls))|

---

## Enum ISO20022.Acmt006001.AccountManagementStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STNP|Int32||XmlEnum("""STNP""")||
||EXEC|Int32||XmlEnum("""EXEC""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||RECE|Int32||XmlEnum("""RECE""")||

---

## Value ISO20022.Acmt006001.AccountManagementStatusAndReason5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CRSRptgDt|DateTime||XmlElement()||
|+|FATCARptgDt|DateTime||XmlElement()||
|+|BlckdSts|ISO20022.Acmt006001.BlockedStatusReason2Choice||XmlElement()||
|+|AcctSts|ISO20022.Acmt006001.AccountStatus2||XmlElement()||
|+|AcctId|String||XmlElement()||
|+|ExstgAcctId|global::System.Collections.Generic.List<ISO20022.Acmt006001.Account23>||XmlElement()||
|+|AcctApplId|String||XmlElement()||
|+|StsRsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.AcceptedStatusReason1Choice>||XmlElement()||
|+|Sts|ISO20022.Acmt006001.Status25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BlckdSts),validElement(AcctSts),validList("""ExstgAcctId""",ExstgAcctId),validElement(ExstgAcctId),validList("""StsRsn""",StsRsn),validElement(StsRsn),validElement(Sts))|

---

## Entity ISO20022.Acmt006001.AccountManagementStatusReportV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt006001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.Extension1>||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Acmt006001.MarketPracticeVersion1||XmlElement()||
|+|StsRpt|ISO20022.Acmt006001.AccountManagementStatusAndReason5||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Acmt006001.AdditionalReference13>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validElement(StsRpt),validRequired("""RltdRef""",RltdRef),validList("""RltdRef""",RltdRef),validListMax("""RltdRef""",RltdRef,2),validElement(RltdRef),validElement(MsgId))|

---

## Value ISO20022.Acmt006001.AccountStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Acmt006001.OtherAccountStatus1>||XmlElement()||
|+|ClsrPdg|ISO20022.Acmt006001.ClosurePendingStatusReason1Choice||XmlElement()||
|+|Clsd|ISO20022.Acmt006001.ClosedStatusReason1Choice||XmlElement()||
|+|Profrm|ISO20022.Acmt006001.ProformaStatusReason1Choice||XmlElement()||
|+|PdgOpng|ISO20022.Acmt006001.PendingOpeningStatusReason1Choice||XmlElement()||
|+|Pdg|ISO20022.Acmt006001.PendingStatusReason1Choice||XmlElement()||
|+|Dsbld|ISO20022.Acmt006001.DisabledStatusReason1Choice||XmlElement()||
|+|Nbld|ISO20022.Acmt006001.EnabledStatusReason1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validElement(ClsrPdg),validElement(Clsd),validElement(Profrm),validElement(PdgOpng),validElement(Pdg),validElement(Dsbld),validElement(Nbld))|

---

## Value ISO20022.Acmt006001.AdditionalReference13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Acmt006001.PartyIdentification125Choice||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Acmt006001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Acmt006001.BlockedReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt006001.BlockedReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAN|Int32||XmlEnum("""TRAN""")||
||SANC|Int32||XmlEnum("""SANC""")||
||TRPE|Int32||XmlEnum("""TRPE""")||
||PLDG|Int32||XmlEnum("""PLDG""")||
||PCOM|Int32||XmlEnum("""PCOM""")||
||MORT|Int32||XmlEnum("""MORT""")||
||CNFS|Int32||XmlEnum("""CNFS""")||
||CMMT|Int32||XmlEnum("""CMMT""")||
||BKRP|Int32||XmlEnum("""BKRP""")||

---

## Value ISO20022.Acmt006001.BlockedStatusReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.BlockedReason2Choice>||XmlElement()||
|+|Blckd|String||XmlElement()||
|+|TxTp|ISO20022.Acmt006001.TransactionType5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rsn""",Rsn),validElement(Rsn),validElement(TxTp))|

---

## Value ISO20022.Acmt006001.BlockedStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.BlockedStatusReason2>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Acmt006001.ClosedStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.ClosedStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.ClosedStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.ClosedStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Acmt006001.ClosedStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLIN|Int32||XmlEnum("""CLIN""")||
||ASIN|Int32||XmlEnum("""ASIN""")||

---

## Value ISO20022.Acmt006001.ClosedStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt006001.ClosurePendingStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.ClosurePendingStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.ClosurePendingStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.ClosurePendingStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Acmt006001.ClosurePendingStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PEND|Int32||XmlEnum("""PEND""")||
||CLOS|Int32||XmlEnum("""CLOS""")||

---

## Value ISO20022.Acmt006001.ClosurePendingStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt006001.DisabledReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REJT|Int32||XmlEnum("""REJT""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||SANC|Int32||XmlEnum("""SANC""")||
||TRPE|Int32||XmlEnum("""TRPE""")||
||PLDG|Int32||XmlEnum("""PLDG""")||
||PCOM|Int32||XmlEnum("""PCOM""")||
||MORT|Int32||XmlEnum("""MORT""")||
||CNFS|Int32||XmlEnum("""CNFS""")||
||CMMT|Int32||XmlEnum("""CMMT""")||
||BKRP|Int32||XmlEnum("""BKRP""")||
||CLOS|Int32||XmlEnum("""CLOS""")||

---

## Value ISO20022.Acmt006001.DisabledStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.DisabledStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.DisabledStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.DisabledStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Acmt006001.DisabledStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Acmt006001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctMgmtStsRpt|ISO20022.Acmt006001.AccountManagementStatusReportV07||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctMgmtStsRpt))|

---

## Value ISO20022.Acmt006001.EnabledStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.EnabledStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.EnabledStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.EnabledStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Acmt006001.EnabledStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MODI|Int32||XmlEnum("""MODI""")||

---

## Value ISO20022.Acmt006001.EnabledStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt006001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt006001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt006001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt006001.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Enum ISO20022.Acmt006001.InvestmentFundTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUAA|Int32||XmlEnum("""SUAA""")||
||SSPL|Int32||XmlEnum("""SSPL""")||
||RDIV|Int32||XmlEnum("""RDIV""")||
||RWPL|Int32||XmlEnum("""RWPL""")||
||REAA|Int32||XmlEnum("""REAA""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||INSP|Int32||XmlEnum("""INSP""")||
||DIVI|Int32||XmlEnum("""DIVI""")||
||CROO|Int32||XmlEnum("""CROO""")||
||CROI|Int32||XmlEnum("""CROI""")||
||CAEV|Int32||XmlEnum("""CAEV""")||
||DIVP|Int32||XmlEnum("""DIVP""")||
||CWIT|Int32||XmlEnum("""CWIT""")||
||CDEP|Int32||XmlEnum("""CDEP""")||
||REDM|Int32||XmlEnum("""REDM""")||
||SUBS|Int32||XmlEnum("""SUBS""")||
||TOUT|Int32||XmlEnum("""TOUT""")||
||TRIN|Int32||XmlEnum("""TRIN""")||
||SWIO|Int32||XmlEnum("""SWIO""")||
||BUYI|Int32||XmlEnum("""BUYI""")||
||SELL|Int32||XmlEnum("""SELL""")||
||ALLL|Int32||XmlEnum("""ALLL""")||

---

## Value ISO20022.Acmt006001.MarketPracticeVersion1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|String||XmlElement()||
|+|Dt|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt006001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt006001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Acmt006001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Acmt006001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Acmt006001.OtherAccountStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Sts|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn),validElement(Sts))|

---

## Value ISO20022.Acmt006001.PartyIdentification125Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Acmt006001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Acmt006001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Acmt006001.PendingOpeningStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.PendingOpeningStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.PendingOpeningStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.PendingOpeningStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Acmt006001.PendingOpeningStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RIGH|Int32||XmlEnum("""RIGH""")||
||REST|Int32||XmlEnum("""REST""")||
||NOTO|Int32||XmlEnum("""NOTO""")||
||KYCM|Int32||XmlEnum("""KYCM""")||
||FRDM|Int32||XmlEnum("""FRDM""")||
||ATHP|Int32||XmlEnum("""ATHP""")||
||ATHR|Int32||XmlEnum("""ATHR""")||

---

## Value ISO20022.Acmt006001.PendingOpeningStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt006001.PendingStatusReason14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.PendingStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.PendingStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.PendingStatusReason14>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Acmt006001.PendingStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MODI|Int32||XmlEnum("""MODI""")||
||ATHP|Int32||XmlEnum("""ATHP""")||
||ATHR|Int32||XmlEnum("""ATHR""")||
||RIGH|Int32||XmlEnum("""RIGH""")||
||FRDM|Int32||XmlEnum("""FRDM""")||
||KYCM|Int32||XmlEnum("""KYCM""")||

---

## Value ISO20022.Acmt006001.PendingStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt006001.PostalAddress1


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

## Value ISO20022.Acmt006001.ProformaStatusReason1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Cd|ISO20022.Acmt006001.ProformaStatusReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Acmt006001.ProformaStatusReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Acmt006001.ProformaStatusReason1>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Acmt006001.ProformaStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RIGH|Int32||XmlEnum("""RIGH""")||
||MODI|Int32||XmlEnum("""MODI""")||

---

## Value ISO20022.Acmt006001.ProformaStatusReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Acmt006001.RejectedReason16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Acmt006001.RejectedStatusReason6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NSLA|Int32||XmlEnum("""NSLA""")||
||SAFE|Int32||XmlEnum("""SAFE""")||

---

## Value ISO20022.Acmt006001.RejectionReason31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Acmt006001.RejectedReason16Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Acmt006001.Status25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rjctd|global::System.Collections.Generic.List<ISO20022.Acmt006001.RejectionReason31>||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rjctd""",Rjctd),validList("""Rjctd""",Rjctd),validListMax("""Rjctd""",Rjctd,10),validElement(Rjctd),validChoice(Rjctd,Sts))|

---

## Value ISO20022.Acmt006001.TransactionType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Acmt006001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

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

