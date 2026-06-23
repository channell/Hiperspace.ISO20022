# canm.002.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Canm002001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Canm002001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Canm002001.AdditionalData2 *-- ISO20022.Canm002001.AdditionalData1
    class ISO20022.Canm002001.AdditionalFee3 {
        + Desc  : String
        + OthrAssgnr  : String
        + Assgnr  : String
        + RcncltnFctvXchgRate  : Decimal
        + RcncltnCcy  : String
        + RcncltnAmt  : Decimal
        + Ccy  : String
        + Amt  : Decimal
        + CdtDbt  : String
        + Dscrptr  : String
        + Prgm  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Canm002001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Canm002001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Canm002001.MACData1
    }
    ISO20022.Canm002001.ContentInformationType41 *-- ISO20022.Canm002001.MACData1
    class ISO20022.Canm002001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Canm002001.ErrorDetails3 {
        + DataElmtInErr  : global::System.Collections.Generic.List~String~
        + Desc  : String
        + Cd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Canm002001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Canm002001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Canm002001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalData1~
        + RcptPty  : ISO20022.Canm002001.GenericIdentification183
        + InitgPty  : ISO20022.Canm002001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Canm002001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Canm002001.Header71 *-- ISO20022.Canm002001.Traceability10
    ISO20022.Canm002001.Header71 *-- ISO20022.Canm002001.AdditionalData1
    ISO20022.Canm002001.Header71 *-- ISO20022.Canm002001.GenericIdentification183
    ISO20022.Canm002001.Header71 *-- ISO20022.Canm002001.GenericIdentification183
    ISO20022.Canm002001.Header71 *-- ISO20022.Canm002001.BatchManagementInformation1
    class ISO20022.Canm002001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Canm002001.MACData1 {
        + InitlstnVctr  : String
        + PddgMtd  : String
        + KeyIndx  : String
        + KeyPrtcn  : String
        + KeyLngth  : String
        + Algo  : String
        + DrvdInf  : String
        + KeySetIdr  : String
        + Ctrl  : String
    }
    class ISO20022.Canm002001.MessageError1Code {
        ICOL = 
        IBAT = 
        IDRM = 
        IDWM = 
        DUME = 
        ITDE = 
        OTHN = 
        UDFD = 
        SECU = 
        RDEM = 
        PRVE = 
        OTHP = 
        MEPE = 
        INMF = 
        INME = 
        IDEV = 
        IDEL = 
        IDEF = 
    }
    class ISO20022.Canm002001.NetworkManagementResponseV04 {
        # SctyTrlr  : ISO20022.Canm002001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Canm002001.SupplementaryData1~
        # OrgnlRspnCd  : String
        # PrcgRslt  : ISO20022.Canm002001.ProcessingResult23
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalData2~
        # TxDesc  : String
        # Rcncltn  : ISO20022.Canm002001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Canm002001.SettlementService6
        # Jursdctn  : ISO20022.Canm002001.Jurisdiction2
        # LifeCyclId  : String
        # RtrvlRefNb  : String
        # TrnsmssnDtTm  : DateTime
        # SysTracAudtNb  : String
        # MaxNbOfMsgs  : Decimal
        # NbOfMsgs  : Decimal
        # Prgrmm  : ISO20022.Canm002001.ProgrammeMode5
        # AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        # MsgRsn  : global::System.Collections.Generic.List~String~
        # OthrNtwkMgmtTp  : String
        # NtwkMgmtTp  : String
        # Hdr  : ISO20022.Canm002001.Header71
    }
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.ContentInformationType41
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.SupplementaryData1
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.ProcessingResult23
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.AdditionalData2
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.Reconciliation4
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.AdditionalFee3
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.SettlementService6
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.Jurisdiction2
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.ProgrammeMode5
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- String
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- String
    ISO20022.Canm002001.NetworkManagementResponseV04 *-- ISO20022.Canm002001.Header71
    class ISO20022.Canm002001.NetworkManagementType1Code {
        ERBI = 
        DRBI = 
        SYCL = 
        IART = 
        SPIN = 
        MOSB = 
        TSUN = 
        DSFW = 
        SGNN = 
        SGNF = 
        OTHP = 
        OTHN = 
        ESFW = 
        ECTS = 
    }
    class ISO20022.Canm002001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Canm002001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Canm002001.PartyType26Code {
        OTHP = 
        OTHN = 
        AGNT = 
        DLIS = 
        CISS = 
        ICCA = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Canm002001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Canm002001.PartyType9Code {
        SCHP = 
        CSCH = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
    }
    class ISO20022.Canm002001.ProcessingResult23 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalData1~
        + ErrDtl  : global::System.Collections.Generic.List~ISO20022.Canm002001.ErrorDetails3~
        + RspnCd  : String
        + RspnSrcShrtNm  : String
        + RspnSrcCtry  : String
        + RspnSrcAssgnr  : String
        + RspnSrcOthrTp  : String
        + RspnSrcTp  : String
        + RspnSrcId  : String
    }
    ISO20022.Canm002001.ProcessingResult23 *-- ISO20022.Canm002001.AdditionalData1
    ISO20022.Canm002001.ProcessingResult23 *-- ISO20022.Canm002001.ErrorDetails3
    class ISO20022.Canm002001.ProgrammeMode5 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalData1~
        + ApldId  : String
    }
    ISO20022.Canm002001.ProgrammeMode5 *-- ISO20022.Canm002001.AdditionalData1
    class ISO20022.Canm002001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Canm002001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Canm002001.AdditionalData1~
        + RptgNttyId  : String
        + RptgNttyTp  : String
        + CutOffTm  : DateTime
        + Prd  : String
        + Tm  : DateTime
        + Dt  : DateTime
        + Dfrrd  : String
        + ReqdDt  : DateTime
        + Id  : String
        + Tp  : String
    }
    ISO20022.Canm002001.SettlementService6 *-- ISO20022.Canm002001.AdditionalData1
    class ISO20022.Canm002001.SupplementaryData1 {
        + Envlp  : ISO20022.Canm002001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Canm002001.SupplementaryData1 *-- ISO20022.Canm002001.SupplementaryDataEnvelope1
    class ISO20022.Canm002001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Canm002001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Canm002001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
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

## Value ISO20022.Canm002001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Canm002001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Canm002001.AdditionalFee3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrAssgnr|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|RcncltnFctvXchgRate|Decimal||XmlElement()||
|+|RcncltnCcy|String||XmlElement()||
|+|RcncltnAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Dscrptr|String||XmlElement()||
|+|Prgm|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RcncltnCcy""",RcncltnCcy,"""[0-9]{3,3}"""),validPattern("""Ccy""",Ccy,"""[0-9]{3,3}"""))|

---

## Value ISO20022.Canm002001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15}"""))|

---

## Value ISO20022.Canm002001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Canm002001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8}"""),validElement(MACData))|

---

## Enum ISO20022.Canm002001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Type ISO20022.Canm002001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtwkMgmtRspn|ISO20022.Canm002001.NetworkManagementResponseV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtwkMgmtRspn))|

---

## Value ISO20022.Canm002001.ErrorDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DataElmtInErr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Cd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Canm002001.GenericIdentification183


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3}"""))|

---

## Value ISO20022.Canm002001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Canm002001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Canm002001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Canm002001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Canm002001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3}"""))|

---

## Value ISO20022.Canm002001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Canm002001.MACData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InitlstnVctr|String||XmlElement()||
|+|PddgMtd|String||XmlElement()||
|+|KeyIndx|String||XmlElement()||
|+|KeyPrtcn|String||XmlElement()||
|+|KeyLngth|String||XmlElement()||
|+|Algo|String||XmlElement()||
|+|DrvdInf|String||XmlElement()||
|+|KeySetIdr|String||XmlElement()||
|+|Ctrl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""InitlstnVctr""",InitlstnVctr,"""([0-9A-F][0-9A-F]){1,32}"""),validPattern("""PddgMtd""",PddgMtd,"""[0-9]{1,2}"""),validPattern("""KeyIndx""",KeyIndx,"""[0-9]{1,5}"""),validPattern("""KeyPrtcn""",KeyPrtcn,"""[0-9]{1,2}"""),validPattern("""KeyLngth""",KeyLngth,"""[0-9]{1,4}"""),validPattern("""Algo""",Algo,"""[0-9]{1,2}"""),validPattern("""DrvdInf""",DrvdInf,"""([0-9A-F][0-9A-F]){1,32}"""),validPattern("""KeySetIdr""",KeySetIdr,"""[0-9]{1,8}"""),validPattern("""Ctrl""",Ctrl,"""([0-9A-F][0-9A-F]){1}"""))|

---

## Enum ISO20022.Canm002001.MessageError1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICOL|Int32||XmlEnum("""ICOL""")||
||IBAT|Int32||XmlEnum("""IBAT""")||
||IDRM|Int32||XmlEnum("""IDRM""")||
||IDWM|Int32||XmlEnum("""IDWM""")||
||DUME|Int32||XmlEnum("""DUME""")||
||ITDE|Int32||XmlEnum("""ITDE""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||UDFD|Int32||XmlEnum("""UDFD""")||
||SECU|Int32||XmlEnum("""SECU""")||
||RDEM|Int32||XmlEnum("""RDEM""")||
||PRVE|Int32||XmlEnum("""PRVE""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||MEPE|Int32||XmlEnum("""MEPE""")||
||INMF|Int32||XmlEnum("""INMF""")||
||INME|Int32||XmlEnum("""INME""")||
||IDEV|Int32||XmlEnum("""IDEV""")||
||IDEL|Int32||XmlEnum("""IDEL""")||
||IDEF|Int32||XmlEnum("""IDEF""")||

---

## Entity ISO20022.Canm002001.NetworkManagementResponseV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Canm002001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Canm002001.SupplementaryData1>||XmlElement()||
|#|OrgnlRspnCd|String||XmlElement()||
|#|PrcgRslt|ISO20022.Canm002001.ProcessingResult23||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalData2>||XmlElement()||
|#|TxDesc|String||XmlElement()||
|#|Rcncltn|ISO20022.Canm002001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Canm002001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Canm002001.Jurisdiction2||XmlElement()||
|#|LifeCyclId|String||XmlElement()||
|#|RtrvlRefNb|String||XmlElement()||
|#|TrnsmssnDtTm|DateTime||XmlElement()||
|#|SysTracAudtNb|String||XmlElement()||
|#|MaxNbOfMsgs|Decimal||XmlElement()||
|#|NbOfMsgs|Decimal||XmlElement()||
|#|Prgrmm|ISO20022.Canm002001.ProgrammeMode5||XmlElement()||
|#|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|OthrNtwkMgmtTp|String||XmlElement()||
|#|NtwkMgmtTp|String||XmlElement()||
|#|Hdr|ISO20022.Canm002001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validPattern("""OrgnlRspnCd""",OrgnlRspnCd,"""[0-9A-Z]{2,2)"""),validElement(PrcgRslt),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""),validElement(Prgrmm),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validElement(Hdr))|

---

## Enum ISO20022.Canm002001.NetworkManagementType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ERBI|Int32||XmlEnum("""ERBI""")||
||DRBI|Int32||XmlEnum("""DRBI""")||
||SYCL|Int32||XmlEnum("""SYCL""")||
||IART|Int32||XmlEnum("""IART""")||
||SPIN|Int32||XmlEnum("""SPIN""")||
||MOSB|Int32||XmlEnum("""MOSB""")||
||TSUN|Int32||XmlEnum("""TSUN""")||
||DSFW|Int32||XmlEnum("""DSFW""")||
||SGNN|Int32||XmlEnum("""SGNN""")||
||SGNF|Int32||XmlEnum("""SGNF""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ESFW|Int32||XmlEnum("""ESFW""")||
||ECTS|Int32||XmlEnum("""ECTS""")||

---

## Enum ISO20022.Canm002001.PartyType17Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CISP|Int32||XmlEnum("""CISP""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQP|Int32||XmlEnum("""ACQP""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Canm002001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Canm002001.PartyType26Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ICCA|Int32||XmlEnum("""ICCA""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Enum ISO20022.Canm002001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Canm002001.PartyType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCHP|Int32||XmlEnum("""SCHP""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISP|Int32||XmlEnum("""CISP""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQP|Int32||XmlEnum("""ACQP""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Canm002001.ProcessingResult23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalData1>||XmlElement()||
|+|ErrDtl|global::System.Collections.Generic.List<ISO20022.Canm002001.ErrorDetails3>||XmlElement()||
|+|RspnCd|String||XmlElement()||
|+|RspnSrcShrtNm|String||XmlElement()||
|+|RspnSrcCtry|String||XmlElement()||
|+|RspnSrcAssgnr|String||XmlElement()||
|+|RspnSrcOthrTp|String||XmlElement()||
|+|RspnSrcTp|String||XmlElement()||
|+|RspnSrcId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""ErrDtl""",ErrDtl),validElement(ErrDtl),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validPattern("""RspnSrcCtry""",RspnSrcCtry,"""[A-Z]{2,3)"""))|

---

## Value ISO20022.Canm002001.ProgrammeMode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Canm002001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Canm002001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Canm002001.AdditionalData1>||XmlElement()||
|+|RptgNttyId|String||XmlElement()||
|+|RptgNttyTp|String||XmlElement()||
|+|CutOffTm|DateTime||XmlElement()||
|+|Prd|String||XmlElement()||
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Dfrrd|String||XmlElement()||
|+|ReqdDt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf))|

---

## Value ISO20022.Canm002001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Canm002001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Canm002001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Canm002001.Traceability10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTmOut|DateTime||XmlElement()||
|+|DtTmIn|DateTime||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3)"""))|

---

## Enum ISO20022.Canm002001.TypeOfAmount21Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MNIF|Int32||XmlEnum("""MNIF""")||
||MXIF|Int32||XmlEnum("""MXIF""")||
||CSIF|Int32||XmlEnum("""CSIF""")||
||FEEA|Int32||XmlEnum("""FEEA""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||FEEP|Int32||XmlEnum("""FEEP""")||
||INTC|Int32||XmlEnum("""INTC""")||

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

