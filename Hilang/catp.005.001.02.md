# catp.005.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Catp005001.ATMCommand4Code {
        RPTC = 
        SNDM = 
        DISC = 
        CCNT = 
        CFGT = 
        ASTS = 
        ABAL = 
    }
    class ISO20022.Catp005001.ATMCommand7 {
        + CmdParams  : ISO20022.Catp005001.ATMCommandParameters1Choice
        + CmdId  : ISO20022.Catp005001.ATMCommandIdentification1
        + DtTm  : DateTime
        + Urgcy  : String
        + Tp  : String
    }
    ISO20022.Catp005001.ATMCommand7 *-- ISO20022.Catp005001.ATMCommandParameters1Choice
    ISO20022.Catp005001.ATMCommand7 *-- ISO20022.Catp005001.ATMCommandIdentification1
    class ISO20022.Catp005001.ATMCommandIdentification1 {
        + Prcr  : String
        + Ref  : String
        + Orgn  : String
    }
    class ISO20022.Catp005001.ATMCommandParameters1Choice {
        + ReqrdCfgtnParam  : ISO20022.Catp005001.ATMConfigurationParameter1
        + XpctdMsgFctn  : String
        + ATMReqrdGblSts  : String
    }
    ISO20022.Catp005001.ATMCommandParameters1Choice *-- ISO20022.Catp005001.ATMConfigurationParameter1
    class ISO20022.Catp005001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Catp005001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Catp005001.ATMReject2 {
        + MsgInErr  : String
        + Cmd  : global::System.Collections.Generic.List~ISO20022.Catp005001.ATMCommand7~
        + AddtlInf  : String
        + RjctRsn  : String
        + RjctInitrId  : String
    }
    ISO20022.Catp005001.ATMReject2 *-- ISO20022.Catp005001.ATMCommand7
    class ISO20022.Catp005001.ATMRejectV02 {
        # ATMRjct  : ISO20022.Catp005001.ATMReject2
        # Hdr  : ISO20022.Catp005001.Header33
    }
    ISO20022.Catp005001.ATMRejectV02 *-- ISO20022.Catp005001.ATMReject2
    ISO20022.Catp005001.ATMRejectV02 *-- ISO20022.Catp005001.Header33
    class ISO20022.Catp005001.ATMStatus1Code {
        OUTS = 
        INSV = 
    }
    class ISO20022.Catp005001.DataSetCategory7Code {
        MNOC = 
        LOCC = 
        AMNT = 
        OEXR = 
        CPRC = 
        CRAP = 
        APPR = 
        ATMP = 
        ATMC = 
    }
    class ISO20022.Catp005001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catp005001.Header33 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Catp005001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Catp005001.ATMMessageFunction2
    }
    ISO20022.Catp005001.Header33 *-- ISO20022.Catp005001.Traceability4
    ISO20022.Catp005001.Header33 *-- ISO20022.Catp005001.ATMMessageFunction2
    class ISO20022.Catp005001.MessageFunction11Code {
        RPTC = 
        TRFP = 
        TRFQ = 
        EXPV = 
        EXPK = 
        DPSP = 
        DPSQ = 
        DPSV = 
        DPSK = 
        SSTS = 
        SKSC = 
        DSEC = 
        CSEC = 
        TMOP = 
        H2AQ = 
        H2AP = 
        INQC = 
        WITP = 
        WITQ = 
        WITK = 
        WITV = 
        RJAP = 
        RJAQ = 
        PINP = 
        PINQ = 
        KYAP = 
        KYAQ = 
        INQP = 
        INQQ = 
        GSTS = 
        DIAP = 
        DIAQ = 
        DVCC = 
        ACMD = 
        CMPD = 
        CMPA = 
        BALN = 
    }
    class ISO20022.Catp005001.MessageFunction8Code {
        SSTS = 
        KEYQ = 
        INQC = 
        DSEC = 
        GSTS = 
        BALN = 
    }
    class ISO20022.Catp005001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Catp005001.RejectReason1Code {
        MSGT = 
        VERS = 
        DPMG = 
        RCPP = 
        INTP = 
        SECU = 
        PARS = 
        IMSG = 
        UNPR = 
    }
    class ISO20022.Catp005001.TMSContactLevel2Code {
        ENCS = 
        DTIM = 
        CRIT = 
        ASAP = 
    }
    class ISO20022.Catp005001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Catp005001.GenericIdentification77
    }
    ISO20022.Catp005001.Traceability4 *-- ISO20022.Catp005001.GenericIdentification77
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

## Enum ISO20022.Catp005001.ATMCommand4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RPTC|Int32||XmlEnum("""RPTC""")||
||SNDM|Int32||XmlEnum("""SNDM""")||
||DISC|Int32||XmlEnum("""DISC""")||
||CCNT|Int32||XmlEnum("""CCNT""")||
||CFGT|Int32||XmlEnum("""CFGT""")||
||ASTS|Int32||XmlEnum("""ASTS""")||
||ABAL|Int32||XmlEnum("""ABAL""")||

---

## Value ISO20022.Catp005001.ATMCommand7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmdParams|ISO20022.Catp005001.ATMCommandParameters1Choice||XmlElement()||
|+|CmdId|ISO20022.Catp005001.ATMCommandIdentification1||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Urgcy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmdParams),validElement(CmdId))|

---

## Value ISO20022.Catp005001.ATMCommandIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcr|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Orgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp005001.ATMCommandParameters1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqrdCfgtnParam|ISO20022.Catp005001.ATMConfigurationParameter1||XmlElement()||
|+|XpctdMsgFctn|String||XmlElement()||
|+|ATMReqrdGblSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqrdCfgtnParam),validChoice(ReqrdCfgtnParam,XpctdMsgFctn,ATMReqrdGblSts))|

---

## Value ISO20022.Catp005001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp005001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp005001.ATMReject2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgInErr|String||XmlElement()||
|+|Cmd|global::System.Collections.Generic.List<ISO20022.Catp005001.ATMCommand7>||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|RjctRsn|String||XmlElement()||
|+|RjctInitrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmd""",Cmd),validElement(Cmd))|

---

## Entity ISO20022.Catp005001.ATMRejectV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ATMRjct|ISO20022.Catp005001.ATMReject2||XmlElement()||
|#|Hdr|ISO20022.Catp005001.Header33||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMRjct),validElement(Hdr))|

---

## Enum ISO20022.Catp005001.ATMStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OUTS|Int32||XmlEnum("""OUTS""")||
||INSV|Int32||XmlEnum("""INSV""")||

---

## Enum ISO20022.Catp005001.DataSetCategory7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MNOC|Int32||XmlEnum("""MNOC""")||
||LOCC|Int32||XmlEnum("""LOCC""")||
||AMNT|Int32||XmlEnum("""AMNT""")||
||OEXR|Int32||XmlEnum("""OEXR""")||
||CPRC|Int32||XmlEnum("""CPRC""")||
||CRAP|Int32||XmlEnum("""CRAP""")||
||APPR|Int32||XmlEnum("""APPR""")||
||ATMP|Int32||XmlEnum("""ATMP""")||
||ATMC|Int32||XmlEnum("""ATMC""")||

---

## Type ISO20022.Catp005001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMRjct|ISO20022.Catp005001.ATMRejectV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMRjct))|

---

## Value ISO20022.Catp005001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Catp005001.Header33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Catp005001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Catp005001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Enum ISO20022.Catp005001.MessageFunction11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RPTC|Int32||XmlEnum("""RPTC""")||
||TRFP|Int32||XmlEnum("""TRFP""")||
||TRFQ|Int32||XmlEnum("""TRFQ""")||
||EXPV|Int32||XmlEnum("""EXPV""")||
||EXPK|Int32||XmlEnum("""EXPK""")||
||DPSP|Int32||XmlEnum("""DPSP""")||
||DPSQ|Int32||XmlEnum("""DPSQ""")||
||DPSV|Int32||XmlEnum("""DPSV""")||
||DPSK|Int32||XmlEnum("""DPSK""")||
||SSTS|Int32||XmlEnum("""SSTS""")||
||SKSC|Int32||XmlEnum("""SKSC""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||CSEC|Int32||XmlEnum("""CSEC""")||
||TMOP|Int32||XmlEnum("""TMOP""")||
||H2AQ|Int32||XmlEnum("""H2AQ""")||
||H2AP|Int32||XmlEnum("""H2AP""")||
||INQC|Int32||XmlEnum("""INQC""")||
||WITP|Int32||XmlEnum("""WITP""")||
||WITQ|Int32||XmlEnum("""WITQ""")||
||WITK|Int32||XmlEnum("""WITK""")||
||WITV|Int32||XmlEnum("""WITV""")||
||RJAP|Int32||XmlEnum("""RJAP""")||
||RJAQ|Int32||XmlEnum("""RJAQ""")||
||PINP|Int32||XmlEnum("""PINP""")||
||PINQ|Int32||XmlEnum("""PINQ""")||
||KYAP|Int32||XmlEnum("""KYAP""")||
||KYAQ|Int32||XmlEnum("""KYAQ""")||
||INQP|Int32||XmlEnum("""INQP""")||
||INQQ|Int32||XmlEnum("""INQQ""")||
||GSTS|Int32||XmlEnum("""GSTS""")||
||DIAP|Int32||XmlEnum("""DIAP""")||
||DIAQ|Int32||XmlEnum("""DIAQ""")||
||DVCC|Int32||XmlEnum("""DVCC""")||
||ACMD|Int32||XmlEnum("""ACMD""")||
||CMPD|Int32||XmlEnum("""CMPD""")||
||CMPA|Int32||XmlEnum("""CMPA""")||
||BALN|Int32||XmlEnum("""BALN""")||

---

## Enum ISO20022.Catp005001.MessageFunction8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSTS|Int32||XmlEnum("""SSTS""")||
||KEYQ|Int32||XmlEnum("""KEYQ""")||
||INQC|Int32||XmlEnum("""INQC""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||GSTS|Int32||XmlEnum("""GSTS""")||
||BALN|Int32||XmlEnum("""BALN""")||

---

## Enum ISO20022.Catp005001.PartyType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OATM|Int32||XmlEnum("""OATM""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||HSTG|Int32||XmlEnum("""HSTG""")||
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISP|Int32||XmlEnum("""CISP""")||
||ATMG|Int32||XmlEnum("""ATMG""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Catp005001.RejectReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MSGT|Int32||XmlEnum("""MSGT""")||
||VERS|Int32||XmlEnum("""VERS""")||
||DPMG|Int32||XmlEnum("""DPMG""")||
||RCPP|Int32||XmlEnum("""RCPP""")||
||INTP|Int32||XmlEnum("""INTP""")||
||SECU|Int32||XmlEnum("""SECU""")||
||PARS|Int32||XmlEnum("""PARS""")||
||IMSG|Int32||XmlEnum("""IMSG""")||
||UNPR|Int32||XmlEnum("""UNPR""")||

---

## Enum ISO20022.Catp005001.TMSContactLevel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENCS|Int32||XmlEnum("""ENCS""")||
||DTIM|Int32||XmlEnum("""DTIM""")||
||CRIT|Int32||XmlEnum("""CRIT""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Value ISO20022.Catp005001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Catp005001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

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

