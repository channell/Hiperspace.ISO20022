# setr.057.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr057001.AdditionalReference8 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Setr057001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr057001.AdditionalReference8 *-- ISO20022.Setr057001.PartyIdentification113
    class ISO20022.Setr057001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Setr057001.AlternateSecurityIdentification7 {
        + IdSrc  : ISO20022.Setr057001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Setr057001.AlternateSecurityIdentification7 *-- ISO20022.Setr057001.IdentificationSource1Choice
    class ISO20022.Setr057001.ConfirmationRejectedReason1Choice {
        + Prtry  : ISO20022.Setr057001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr057001.ConfirmationRejectedReason1Choice *-- ISO20022.Setr057001.GenericIdentification1
    class ISO20022.Setr057001.ConfirmationRejectedStatus2 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr057001.ConfirmationRejectedReason1Choice
    }
    ISO20022.Setr057001.ConfirmationRejectedStatus2 *-- ISO20022.Setr057001.ConfirmationRejectedReason1Choice
    class ISO20022.Setr057001.ConfirmationStatus1Choice {
        + Sts  : String
        + AmdmntRjctd  : global::System.Collections.Generic.List~ISO20022.Setr057001.ConfirmationRejectedStatus2~
        + ConfRjctd  : global::System.Collections.Generic.List~ISO20022.Setr057001.ConfirmationRejectedStatus2~
    }
    ISO20022.Setr057001.ConfirmationStatus1Choice *-- ISO20022.Setr057001.ConfirmationRejectedStatus2
    ISO20022.Setr057001.ConfirmationStatus1Choice *-- ISO20022.Setr057001.ConfirmationRejectedStatus2
    class ISO20022.Setr057001.DateFormat42Choice {
        + YrMnthDay  : DateTime
        + YrMnth  : String
    }
    class ISO20022.Setr057001.DistributionPolicy1Code {
        ACCU = 
        DIST = 
    }
    class ISO20022.Setr057001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Setr057001.FinancialInstrument57 {
        + SrsId  : ISO20022.Setr057001.Series1
        + PdctGrp  : String
        + DstrbtnPlcy  : String
        + SctiesForm  : String
        + ClssTp  : String
        + SplmtryId  : String
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Setr057001.SecurityIdentification25Choice
    }
    ISO20022.Setr057001.FinancialInstrument57 *-- ISO20022.Setr057001.Series1
    ISO20022.Setr057001.FinancialInstrument57 *-- ISO20022.Setr057001.SecurityIdentification25Choice
    class ISO20022.Setr057001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Setr057001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Setr057001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2 {
        + FinInstrmDtls  : ISO20022.Setr057001.FinancialInstrument57
        + InvstmtAcctDtls  : ISO20022.Setr057001.InvestmentAccount58
        + StsInitr  : ISO20022.Setr057001.PartyIdentification113
        + DealRef  : String
        + ClntRef  : String
        + Conf  : ISO20022.Setr057001.ConfirmationStatus1Choice
        + OrdrRef  : String
        + MstrRef  : String
    }
    ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2 *-- ISO20022.Setr057001.FinancialInstrument57
    ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2 *-- ISO20022.Setr057001.InvestmentAccount58
    ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2 *-- ISO20022.Setr057001.PartyIdentification113
    ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2 *-- ISO20022.Setr057001.ConfirmationStatus1Choice
    class ISO20022.Setr057001.InvestmentAccount58 {
        + SubAcctDtls  : ISO20022.Setr057001.SubAccount6
        + OrdrOrgtrElgblty  : String
        + AcctSvcr  : ISO20022.Setr057001.PartyIdentification113
        + OwnrId  : global::System.Collections.Generic.List~ISO20022.Setr057001.PartyIdentification113~
        + AcctDsgnt  : String
        + AcctNm  : String
        + AcctId  : String
    }
    ISO20022.Setr057001.InvestmentAccount58 *-- ISO20022.Setr057001.SubAccount6
    ISO20022.Setr057001.InvestmentAccount58 *-- ISO20022.Setr057001.PartyIdentification113
    ISO20022.Setr057001.InvestmentAccount58 *-- ISO20022.Setr057001.PartyIdentification113
    class ISO20022.Setr057001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Setr057001.NameAndAddress5 {
        + Adr  : ISO20022.Setr057001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Setr057001.NameAndAddress5 *-- ISO20022.Setr057001.PostalAddress1
    class ISO20022.Setr057001.OrderConfirmationStatus1Code {
        CREC = 
        COAC = 
        CPNP = 
        STNP = 
    }
    class ISO20022.Setr057001.OrderConfirmationStatusReportV02 {
        # MsgId  : ISO20022.Setr057001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr057001.Extension1~
        + IndvOrdrConfDtlsRpt  : global::System.Collections.Generic.List~ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2~
        + Ref  : ISO20022.Setr057001.References61Choice
    }
    ISO20022.Setr057001.OrderConfirmationStatusReportV02 *-- ISO20022.Setr057001.MessageIdentification1
    ISO20022.Setr057001.OrderConfirmationStatusReportV02 *-- ISO20022.Setr057001.Extension1
    ISO20022.Setr057001.OrderConfirmationStatusReportV02 *-- ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2
    ISO20022.Setr057001.OrderConfirmationStatusReportV02 *-- ISO20022.Setr057001.References61Choice
    class ISO20022.Setr057001.OrderOriginatorEligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Setr057001.PartyIdentification113 {
        + LEI  : String
        + Pty  : ISO20022.Setr057001.PartyIdentification90Choice
    }
    ISO20022.Setr057001.PartyIdentification113 *-- ISO20022.Setr057001.PartyIdentification90Choice
    class ISO20022.Setr057001.PartyIdentification90Choice {
        + NmAndAdr  : ISO20022.Setr057001.NameAndAddress5
        + PrtryId  : ISO20022.Setr057001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Setr057001.PartyIdentification90Choice *-- ISO20022.Setr057001.NameAndAddress5
    ISO20022.Setr057001.PartyIdentification90Choice *-- ISO20022.Setr057001.GenericIdentification1
    class ISO20022.Setr057001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Setr057001.References61Choice {
        + OthrRef  : global::System.Collections.Generic.List~ISO20022.Setr057001.AdditionalReference8~
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Setr057001.AdditionalReference8~
    }
    ISO20022.Setr057001.References61Choice *-- ISO20022.Setr057001.AdditionalReference8
    ISO20022.Setr057001.References61Choice *-- ISO20022.Setr057001.AdditionalReference8
    class ISO20022.Setr057001.RejectedConfirmationStatusReason1Code {
        ALAT = 
        NATA = 
        MTAX = 
        MCHA = 
        MCOM = 
        MEUT = 
        NSLA = 
        DDAT = 
        DMON = 
        ICTR = 
        IDIN = 
        IDCU = 
        ICAG = 
        IRIN = 
        IRCU = 
        IVAG = 
        DREF = 
        ULNK = 
        DORF = 
        DLID = 
        DPRA = 
        DPSA = 
        DACO = 
        DACI = 
        DTSA = 
        DTRA = 
        DIMD = 
        DEXD = 
        DSDT = 
        DSAM = 
        DPID = 
        DSCA = 
        DPDD = 
        DTAD = 
        DXOD = 
        DCHD = 
        DFXD = 
        DNAV = 
        DRSC = 
        DPDI = 
        DARR = 
        DLIR = 
        DINP = 
        DGRP = 
        DHRR = 
        DGAM = 
        DNAM = 
        DROU = 
        DORT = 
        DUNB = 
        DCXR = 
        DORD = 
        DPTD = 
        DBEN = 
        DFIN = 
        DSAF = 
    }
    class ISO20022.Setr057001.SecurityIdentification25Choice {
        + OthrPrtryId  : ISO20022.Setr057001.AlternateSecurityIdentification7
        + Cmon  : String
        + Belgn  : String
        + SCVM  : String
        + Vlrn  : String
        + Dtch  : String
        + Wrtppr  : String
        + QUICK  : String
        + CTA  : String
        + Blmbrg  : String
        + TckrSymb  : String
        + RIC  : String
        + CUSIP  : String
        + SEDOL  : String
        + ISIN  : String
    }
    ISO20022.Setr057001.SecurityIdentification25Choice *-- ISO20022.Setr057001.AlternateSecurityIdentification7
    class ISO20022.Setr057001.Series1 {
        + SrsNm  : String
        + SrsDt  : ISO20022.Setr057001.DateFormat42Choice
    }
    ISO20022.Setr057001.Series1 *-- ISO20022.Setr057001.DateFormat42Choice
    class ISO20022.Setr057001.SubAccount6 {
        + AcctDsgnt  : String
        + Chrtc  : String
        + Nm  : String
        + Id  : String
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

## Value ISO20022.Setr057001.AdditionalReference8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Setr057001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Setr057001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Setr057001.AlternateSecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Setr057001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Value ISO20022.Setr057001.ConfirmationRejectedReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr057001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr057001.ConfirmationRejectedStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr057001.ConfirmationRejectedReason1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Setr057001.ConfirmationStatus1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sts|String||XmlElement()||
|+|AmdmntRjctd|global::System.Collections.Generic.List<ISO20022.Setr057001.ConfirmationRejectedStatus2>||XmlElement()||
|+|ConfRjctd|global::System.Collections.Generic.List<ISO20022.Setr057001.ConfirmationRejectedStatus2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AmdmntRjctd""",AmdmntRjctd),validList("""AmdmntRjctd""",AmdmntRjctd),validListMax("""AmdmntRjctd""",AmdmntRjctd,10),validElement(AmdmntRjctd),validRequired("""ConfRjctd""",ConfRjctd),validList("""ConfRjctd""",ConfRjctd),validListMax("""ConfRjctd""",ConfRjctd,10),validElement(ConfRjctd),validChoice(Sts,AmdmntRjctd,ConfRjctd))|

---

## Value ISO20022.Setr057001.DateFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|YrMnthDay|DateTime||XmlElement()||
|+|YrMnth|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(YrMnthDay,YrMnth))|

---

## Enum ISO20022.Setr057001.DistributionPolicy1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACCU|Int32||XmlEnum("""ACCU""")||
||DIST|Int32||XmlEnum("""DIST""")||

---

## Type ISO20022.Setr057001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrdrConfStsRpt|ISO20022.Setr057001.OrderConfirmationStatusReportV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrdrConfStsRpt))|

---

## Value ISO20022.Setr057001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr057001.FinancialInstrument57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrsId|ISO20022.Setr057001.Series1||XmlElement()||
|+|PdctGrp|String||XmlElement()||
|+|DstrbtnPlcy|String||XmlElement()||
|+|SctiesForm|String||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|SplmtryId|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Setr057001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SrsId),validElement(Id))|

---

## Enum ISO20022.Setr057001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Setr057001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr057001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2}"""),validChoice(Prtry,Dmst))|

---

## Value ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmDtls|ISO20022.Setr057001.FinancialInstrument57||XmlElement()||
|+|InvstmtAcctDtls|ISO20022.Setr057001.InvestmentAccount58||XmlElement()||
|+|StsInitr|ISO20022.Setr057001.PartyIdentification113||XmlElement()||
|+|DealRef|String||XmlElement()||
|+|ClntRef|String||XmlElement()||
|+|Conf|ISO20022.Setr057001.ConfirmationStatus1Choice||XmlElement()||
|+|OrdrRef|String||XmlElement()||
|+|MstrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmDtls),validElement(InvstmtAcctDtls),validElement(StsInitr),validElement(Conf))|

---

## Value ISO20022.Setr057001.InvestmentAccount58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubAcctDtls|ISO20022.Setr057001.SubAccount6||XmlElement()||
|+|OrdrOrgtrElgblty|String||XmlElement()||
|+|AcctSvcr|ISO20022.Setr057001.PartyIdentification113||XmlElement()||
|+|OwnrId|global::System.Collections.Generic.List<ISO20022.Setr057001.PartyIdentification113>||XmlElement()||
|+|AcctDsgnt|String||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubAcctDtls),validElement(AcctSvcr),validList("""OwnrId""",OwnrId),validElement(OwnrId))|

---

## Value ISO20022.Setr057001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr057001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr057001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Setr057001.OrderConfirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CREC|Int32||XmlEnum("""CREC""")||
||COAC|Int32||XmlEnum("""COAC""")||
||CPNP|Int32||XmlEnum("""CPNP""")||
||STNP|Int32||XmlEnum("""STNP""")||

---

## Entity ISO20022.Setr057001.OrderConfirmationStatusReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr057001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr057001.Extension1>||XmlElement()||
|+|IndvOrdrConfDtlsRpt|global::System.Collections.Generic.List<ISO20022.Setr057001.IndividualOrderConfirmationStatusAndReason2>||XmlElement()||
|+|Ref|ISO20022.Setr057001.References61Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validRequired("""IndvOrdrConfDtlsRpt""",IndvOrdrConfDtlsRpt),validList("""IndvOrdrConfDtlsRpt""",IndvOrdrConfDtlsRpt),validElement(IndvOrdrConfDtlsRpt),validElement(Ref),validElement(MsgId))|

---

## Enum ISO20022.Setr057001.OrderOriginatorEligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Setr057001.PartyIdentification113


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Setr057001.PartyIdentification90Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Setr057001.PartyIdentification90Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr057001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Setr057001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Setr057001.PostalAddress1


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

## Value ISO20022.Setr057001.References61Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrRef|global::System.Collections.Generic.List<ISO20022.Setr057001.AdditionalReference8>||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Setr057001.AdditionalReference8>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""OthrRef""",OthrRef),validList("""OthrRef""",OthrRef),validListMax("""OthrRef""",OthrRef,2),validElement(OthrRef),validRequired("""RltdRef""",RltdRef),validList("""RltdRef""",RltdRef),validListMax("""RltdRef""",RltdRef,2),validElement(RltdRef),validChoice(OthrRef,RltdRef))|

---

## Enum ISO20022.Setr057001.RejectedConfirmationStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALAT|Int32||XmlEnum("""ALAT""")||
||NATA|Int32||XmlEnum("""NATA""")||
||MTAX|Int32||XmlEnum("""MTAX""")||
||MCHA|Int32||XmlEnum("""MCHA""")||
||MCOM|Int32||XmlEnum("""MCOM""")||
||MEUT|Int32||XmlEnum("""MEUT""")||
||NSLA|Int32||XmlEnum("""NSLA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||DMON|Int32||XmlEnum("""DMON""")||
||ICTR|Int32||XmlEnum("""ICTR""")||
||IDIN|Int32||XmlEnum("""IDIN""")||
||IDCU|Int32||XmlEnum("""IDCU""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||IRIN|Int32||XmlEnum("""IRIN""")||
||IRCU|Int32||XmlEnum("""IRCU""")||
||IVAG|Int32||XmlEnum("""IVAG""")||
||DREF|Int32||XmlEnum("""DREF""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||DORF|Int32||XmlEnum("""DORF""")||
||DLID|Int32||XmlEnum("""DLID""")||
||DPRA|Int32||XmlEnum("""DPRA""")||
||DPSA|Int32||XmlEnum("""DPSA""")||
||DACO|Int32||XmlEnum("""DACO""")||
||DACI|Int32||XmlEnum("""DACI""")||
||DTSA|Int32||XmlEnum("""DTSA""")||
||DTRA|Int32||XmlEnum("""DTRA""")||
||DIMD|Int32||XmlEnum("""DIMD""")||
||DEXD|Int32||XmlEnum("""DEXD""")||
||DSDT|Int32||XmlEnum("""DSDT""")||
||DSAM|Int32||XmlEnum("""DSAM""")||
||DPID|Int32||XmlEnum("""DPID""")||
||DSCA|Int32||XmlEnum("""DSCA""")||
||DPDD|Int32||XmlEnum("""DPDD""")||
||DTAD|Int32||XmlEnum("""DTAD""")||
||DXOD|Int32||XmlEnum("""DXOD""")||
||DCHD|Int32||XmlEnum("""DCHD""")||
||DFXD|Int32||XmlEnum("""DFXD""")||
||DNAV|Int32||XmlEnum("""DNAV""")||
||DRSC|Int32||XmlEnum("""DRSC""")||
||DPDI|Int32||XmlEnum("""DPDI""")||
||DARR|Int32||XmlEnum("""DARR""")||
||DLIR|Int32||XmlEnum("""DLIR""")||
||DINP|Int32||XmlEnum("""DINP""")||
||DGRP|Int32||XmlEnum("""DGRP""")||
||DHRR|Int32||XmlEnum("""DHRR""")||
||DGAM|Int32||XmlEnum("""DGAM""")||
||DNAM|Int32||XmlEnum("""DNAM""")||
||DROU|Int32||XmlEnum("""DROU""")||
||DORT|Int32||XmlEnum("""DORT""")||
||DUNB|Int32||XmlEnum("""DUNB""")||
||DCXR|Int32||XmlEnum("""DCXR""")||
||DORD|Int32||XmlEnum("""DORD""")||
||DPTD|Int32||XmlEnum("""DPTD""")||
||DBEN|Int32||XmlEnum("""DBEN""")||
||DFIN|Int32||XmlEnum("""DFIN""")||
||DSAF|Int32||XmlEnum("""DSAF""")||

---

## Value ISO20022.Setr057001.SecurityIdentification25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPrtryId|ISO20022.Setr057001.AlternateSecurityIdentification7||XmlElement()||
|+|Cmon|String||XmlElement()||
|+|Belgn|String||XmlElement()||
|+|SCVM|String||XmlElement()||
|+|Vlrn|String||XmlElement()||
|+|Dtch|String||XmlElement()||
|+|Wrtppr|String||XmlElement()||
|+|QUICK|String||XmlElement()||
|+|CTA|String||XmlElement()||
|+|Blmbrg|String||XmlElement()||
|+|TckrSymb|String||XmlElement()||
|+|RIC|String||XmlElement()||
|+|CUSIP|String||XmlElement()||
|+|SEDOL|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPrtryId),validPattern("""Blmbrg""",Blmbrg,"""(BBG)[BCDFGHJKLMNPQRSTVWXYZ\d]{8}\d"""),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validChoice(OthrPrtryId,Cmon,Belgn,SCVM,Vlrn,Dtch,Wrtppr,QUICK,CTA,Blmbrg,TckrSymb,RIC,CUSIP,SEDOL,ISIN))|

---

## Value ISO20022.Setr057001.Series1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrsNm|String||XmlElement()||
|+|SrsDt|ISO20022.Setr057001.DateFormat42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SrsDt))|

---

## Value ISO20022.Setr057001.SubAccount6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDsgnt|String||XmlElement()||
|+|Chrtc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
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

