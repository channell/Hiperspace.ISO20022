# caam.006.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caam006001.ATMCommand4Code {
        RPTC = 
        SNDM = 
        DISC = 
        CCNT = 
        CFGT = 
        ASTS = 
        ABAL = 
    }
    class ISO20022.Caam006001.ATMCommand7 {
        + CmdParams  : ISO20022.Caam006001.ATMCommandParameters1Choice
        + CmdId  : ISO20022.Caam006001.ATMCommandIdentification1
        + DtTm  : DateTime
        + Urgcy  : String
        + Tp  : String
    }
    ISO20022.Caam006001.ATMCommand7 *-- ISO20022.Caam006001.ATMCommandParameters1Choice
    ISO20022.Caam006001.ATMCommand7 *-- ISO20022.Caam006001.ATMCommandIdentification1
    class ISO20022.Caam006001.ATMCommandIdentification1 {
        + Prcr  : String
        + Ref  : String
        + Orgn  : String
    }
    class ISO20022.Caam006001.ATMCommandParameters1Choice {
        + ReqrdCfgtnParam  : ISO20022.Caam006001.ATMConfigurationParameter1
        + XpctdMsgFctn  : String
        + ATMReqrdGblSts  : String
    }
    ISO20022.Caam006001.ATMCommandParameters1Choice *-- ISO20022.Caam006001.ATMConfigurationParameter1
    class ISO20022.Caam006001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Caam006001.ATMDevice2Code {
        RWDR = 
        SCAN = 
        RPRN = 
        PINR = 
        PSBK = 
        SNSR = 
        JPRN = 
        JRNL = 
        INPM = 
        DOOR = 
        DPRN = 
        DPST = 
        CDIS = 
        CHCK = 
        CSHR = 
        CSHI = 
        CSHD = 
        CRDR = 
        CRDD = 
        CAMR = 
        BRCD = 
        ALRM = 
    }
    class ISO20022.Caam006001.ATMDiagnosticResponse2 {
        + Cmd  : global::System.Collections.Generic.List~ISO20022.Caam006001.ATMCommand7~
        + Envt  : ISO20022.Caam006001.ATMEnvironment6
    }
    ISO20022.Caam006001.ATMDiagnosticResponse2 *-- ISO20022.Caam006001.ATMCommand7
    ISO20022.Caam006001.ATMDiagnosticResponse2 *-- ISO20022.Caam006001.ATMEnvironment6
    class ISO20022.Caam006001.ATMDiagnosticResponseV02 {
        # SctyTrlr  : ISO20022.Caam006001.ContentInformationType15
        # ATMDgnstcRspn  : ISO20022.Caam006001.ATMDiagnosticResponse2
        # PrtctdATMDgnstcRspn  : ISO20022.Caam006001.ContentInformationType10
        # Hdr  : ISO20022.Caam006001.Header31
    }
    ISO20022.Caam006001.ATMDiagnosticResponseV02 *-- ISO20022.Caam006001.ContentInformationType15
    ISO20022.Caam006001.ATMDiagnosticResponseV02 *-- ISO20022.Caam006001.ATMDiagnosticResponse2
    ISO20022.Caam006001.ATMDiagnosticResponseV02 *-- ISO20022.Caam006001.ContentInformationType10
    ISO20022.Caam006001.ATMDiagnosticResponseV02 *-- ISO20022.Caam006001.Header31
    class ISO20022.Caam006001.ATMEnvironment6 {
        + ATM  : ISO20022.Caam006001.AutomatedTellerMachine5
        + HstgNtty  : ISO20022.Caam006001.TerminalHosting1
        + ATMMgrId  : String
        + Acqrr  : ISO20022.Caam006001.Acquirer7
    }
    ISO20022.Caam006001.ATMEnvironment6 *-- ISO20022.Caam006001.AutomatedTellerMachine5
    ISO20022.Caam006001.ATMEnvironment6 *-- ISO20022.Caam006001.TerminalHosting1
    ISO20022.Caam006001.ATMEnvironment6 *-- ISO20022.Caam006001.Acquirer7
    class ISO20022.Caam006001.ATMEquipment1 {
        + CfgtnParam  : global::System.Collections.Generic.List~ISO20022.Caam006001.ATMConfigurationParameter1~
        + ApprvlNb  : String
        + ApplVrsn  : String
        + ApplNm  : String
        + ApplPrvdr  : String
        + SrlNb  : String
        + Mdl  : String
        + Manfctr  : String
    }
    ISO20022.Caam006001.ATMEquipment1 *-- ISO20022.Caam006001.ATMConfigurationParameter1
    class ISO20022.Caam006001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Caam006001.ATMStatus1Code {
        OUTS = 
        INSV = 
    }
    class ISO20022.Caam006001.Acquirer7 {
        + Brnch  : String
        + AcqrgInstn  : String
    }
    class ISO20022.Caam006001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Caam006001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Caam006001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam006001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam006001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Caam006001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Caam006001.AlgorithmIdentification11 {
        + Param  : ISO20022.Caam006001.Parameter4
        + Algo  : String
    }
    ISO20022.Caam006001.AlgorithmIdentification11 *-- ISO20022.Caam006001.Parameter4
    class ISO20022.Caam006001.AlgorithmIdentification12 {
        + Param  : ISO20022.Caam006001.Parameter5
        + Algo  : String
    }
    ISO20022.Caam006001.AlgorithmIdentification12 *-- ISO20022.Caam006001.Parameter5
    class ISO20022.Caam006001.AlgorithmIdentification13 {
        + Param  : ISO20022.Caam006001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam006001.AlgorithmIdentification13 *-- ISO20022.Caam006001.Parameter6
    class ISO20022.Caam006001.AlgorithmIdentification14 {
        + Param  : ISO20022.Caam006001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam006001.AlgorithmIdentification14 *-- ISO20022.Caam006001.Parameter6
    class ISO20022.Caam006001.AlgorithmIdentification15 {
        + Param  : ISO20022.Caam006001.Parameter7
        + Algo  : String
    }
    ISO20022.Caam006001.AlgorithmIdentification15 *-- ISO20022.Caam006001.Parameter7
    class ISO20022.Caam006001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Caam006001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Caam006001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Caam006001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam006001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam006001.AuthenticatedData4 *-- ISO20022.Caam006001.EncapsulatedContent3
    ISO20022.Caam006001.AuthenticatedData4 *-- ISO20022.Caam006001.AlgorithmIdentification15
    ISO20022.Caam006001.AuthenticatedData4 *-- ISO20022.Caam006001.Recipient4Choice
    class ISO20022.Caam006001.AutomatedTellerMachine5 {
        + MsgPrtcn  : String
        + OutOfSvcDvc  : global::System.Collections.Generic.List~String~
        + Eqpmnt  : ISO20022.Caam006001.ATMEquipment1
        + LctnCtgy  : String
        + Lctn  : ISO20022.Caam006001.PostalAddress17
        + BaseCcy  : String
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Caam006001.AutomatedTellerMachine5 *-- ISO20022.Caam006001.ATMEquipment1
    ISO20022.Caam006001.AutomatedTellerMachine5 *-- ISO20022.Caam006001.PostalAddress17
    class ISO20022.Caam006001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Caam006001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Caam006001.RelativeDistinguishedName1~
    }
    ISO20022.Caam006001.CertificateIssuer1 *-- ISO20022.Caam006001.RelativeDistinguishedName1
    class ISO20022.Caam006001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Caam006001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Caam006001.ContentInformationType10 *-- ISO20022.Caam006001.EnvelopedData4
    class ISO20022.Caam006001.ContentInformationType15 {
        + AuthntcdData  : ISO20022.Caam006001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Caam006001.ContentInformationType15 *-- ISO20022.Caam006001.AuthenticatedData4
    class ISO20022.Caam006001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Caam006001.DataSetCategory7Code {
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
    class ISO20022.Caam006001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Caam006001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Caam006001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Caam006001.EncryptedContent3 *-- ISO20022.Caam006001.AlgorithmIdentification14
    class ISO20022.Caam006001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Caam006001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Caam006001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam006001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam006001.EnvelopedData4 *-- ISO20022.Caam006001.EncryptedContent3
    ISO20022.Caam006001.EnvelopedData4 *-- ISO20022.Caam006001.Recipient4Choice
    class ISO20022.Caam006001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caam006001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Caam006001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Caam006001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Caam006001.GeographicCoordinates1
    }
    ISO20022.Caam006001.GeographicLocation1Choice *-- ISO20022.Caam006001.UTMCoordinates1
    ISO20022.Caam006001.GeographicLocation1Choice *-- ISO20022.Caam006001.GeographicCoordinates1
    class ISO20022.Caam006001.Header31 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Caam006001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Caam006001.ATMMessageFunction2
    }
    ISO20022.Caam006001.Header31 *-- ISO20022.Caam006001.Traceability4
    ISO20022.Caam006001.Header31 *-- ISO20022.Caam006001.ATMMessageFunction2
    class ISO20022.Caam006001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Caam006001.CertificateIssuer1
    }
    ISO20022.Caam006001.IssuerAndSerialNumber1 *-- ISO20022.Caam006001.CertificateIssuer1
    class ISO20022.Caam006001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam006001.AlgorithmIdentification13
        + KEKId  : ISO20022.Caam006001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Caam006001.KEK4 *-- ISO20022.Caam006001.AlgorithmIdentification13
    ISO20022.Caam006001.KEK4 *-- ISO20022.Caam006001.KEKIdentifier2
    class ISO20022.Caam006001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Caam006001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam006001.AlgorithmIdentification11
        + RcptId  : ISO20022.Caam006001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caam006001.KeyTransport4 *-- ISO20022.Caam006001.AlgorithmIdentification11
    ISO20022.Caam006001.KeyTransport4 *-- ISO20022.Caam006001.Recipient5Choice
    class ISO20022.Caam006001.MessageFunction11Code {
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
    class ISO20022.Caam006001.MessageFunction8Code {
        SSTS = 
        KEYQ = 
        INQC = 
        DSEC = 
        GSTS = 
        BALN = 
    }
    class ISO20022.Caam006001.MessageProtection1Code {
        UNPR = 
        MACM = 
        MACB = 
        EVLP = 
    }
    class ISO20022.Caam006001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Caam006001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Caam006001.Parameter4 *-- ISO20022.Caam006001.AlgorithmIdentification12
    class ISO20022.Caam006001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Caam006001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Caam006001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Caam006001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Caam006001.PostalAddress17 {
        + GLctn  : ISO20022.Caam006001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caam006001.PostalAddress17 *-- ISO20022.Caam006001.GeographicLocation1Choice
    class ISO20022.Caam006001.Recipient4Choice {
        + KeyIdr  : ISO20022.Caam006001.KEKIdentifier2
        + KEK  : ISO20022.Caam006001.KEK4
        + KeyTrnsprt  : ISO20022.Caam006001.KeyTransport4
    }
    ISO20022.Caam006001.Recipient4Choice *-- ISO20022.Caam006001.KEKIdentifier2
    ISO20022.Caam006001.Recipient4Choice *-- ISO20022.Caam006001.KEK4
    ISO20022.Caam006001.Recipient4Choice *-- ISO20022.Caam006001.KeyTransport4
    class ISO20022.Caam006001.Recipient5Choice {
        + KeyIdr  : ISO20022.Caam006001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Caam006001.IssuerAndSerialNumber1
    }
    ISO20022.Caam006001.Recipient5Choice *-- ISO20022.Caam006001.KEKIdentifier2
    ISO20022.Caam006001.Recipient5Choice *-- ISO20022.Caam006001.IssuerAndSerialNumber1
    class ISO20022.Caam006001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Caam006001.TMSContactLevel2Code {
        ENCS = 
        DTIM = 
        CRIT = 
        ASAP = 
    }
    class ISO20022.Caam006001.TerminalHosting1 {
        + Id  : String
        + Ctgy  : String
    }
    class ISO20022.Caam006001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Caam006001.GenericIdentification77
    }
    ISO20022.Caam006001.Traceability4 *-- ISO20022.Caam006001.GenericIdentification77
    class ISO20022.Caam006001.TransactionEnvironment2Code {
        PUBL = 
        PRIV = 
    }
    class ISO20022.Caam006001.TransactionEnvironment3Code {
        OTHR = 
        MERC = 
        BRCH = 
    }
    class ISO20022.Caam006001.UTMCoordinates1 {
        + UTMNrthwrd  : Decimal
        + UTMEstwrd  : Decimal
        + UTMZone  : String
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

## Enum ISO20022.Caam006001.ATMCommand4Code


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

## Value ISO20022.Caam006001.ATMCommand7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmdParams|ISO20022.Caam006001.ATMCommandParameters1Choice||XmlElement()||
|+|CmdId|ISO20022.Caam006001.ATMCommandIdentification1||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Urgcy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmdParams),validElement(CmdId))|

---

## Value ISO20022.Caam006001.ATMCommandIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcr|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Orgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.ATMCommandParameters1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqrdCfgtnParam|ISO20022.Caam006001.ATMConfigurationParameter1||XmlElement()||
|+|XpctdMsgFctn|String||XmlElement()||
|+|ATMReqrdGblSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqrdCfgtnParam),validChoice(ReqrdCfgtnParam,XpctdMsgFctn,ATMReqrdGblSts))|

---

## Value ISO20022.Caam006001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam006001.ATMDevice2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RWDR|Int32||XmlEnum("""RWDR""")||
||SCAN|Int32||XmlEnum("""SCAN""")||
||RPRN|Int32||XmlEnum("""RPRN""")||
||PINR|Int32||XmlEnum("""PINR""")||
||PSBK|Int32||XmlEnum("""PSBK""")||
||SNSR|Int32||XmlEnum("""SNSR""")||
||JPRN|Int32||XmlEnum("""JPRN""")||
||JRNL|Int32||XmlEnum("""JRNL""")||
||INPM|Int32||XmlEnum("""INPM""")||
||DOOR|Int32||XmlEnum("""DOOR""")||
||DPRN|Int32||XmlEnum("""DPRN""")||
||DPST|Int32||XmlEnum("""DPST""")||
||CDIS|Int32||XmlEnum("""CDIS""")||
||CHCK|Int32||XmlEnum("""CHCK""")||
||CSHR|Int32||XmlEnum("""CSHR""")||
||CSHI|Int32||XmlEnum("""CSHI""")||
||CSHD|Int32||XmlEnum("""CSHD""")||
||CRDR|Int32||XmlEnum("""CRDR""")||
||CRDD|Int32||XmlEnum("""CRDD""")||
||CAMR|Int32||XmlEnum("""CAMR""")||
||BRCD|Int32||XmlEnum("""BRCD""")||
||ALRM|Int32||XmlEnum("""ALRM""")||

---

## Value ISO20022.Caam006001.ATMDiagnosticResponse2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmd|global::System.Collections.Generic.List<ISO20022.Caam006001.ATMCommand7>||XmlElement()||
|+|Envt|ISO20022.Caam006001.ATMEnvironment6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmd""",Cmd),validElement(Cmd),validElement(Envt))|

---

## Entity ISO20022.Caam006001.ATMDiagnosticResponseV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caam006001.ContentInformationType15||XmlElement()||
|#|ATMDgnstcRspn|ISO20022.Caam006001.ATMDiagnosticResponse2||XmlElement()||
|#|PrtctdATMDgnstcRspn|ISO20022.Caam006001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Caam006001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMDgnstcRspn),validElement(PrtctdATMDgnstcRspn),validElement(Hdr))|

---

## Value ISO20022.Caam006001.ATMEnvironment6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATM|ISO20022.Caam006001.AutomatedTellerMachine5||XmlElement()||
|+|HstgNtty|ISO20022.Caam006001.TerminalHosting1||XmlElement()||
|+|ATMMgrId|String||XmlElement()||
|+|Acqrr|ISO20022.Caam006001.Acquirer7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATM),validElement(HstgNtty),validElement(Acqrr))|

---

## Value ISO20022.Caam006001.ATMEquipment1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CfgtnParam|global::System.Collections.Generic.List<ISO20022.Caam006001.ATMConfigurationParameter1>||XmlElement()||
|+|ApprvlNb|String||XmlElement()||
|+|ApplVrsn|String||XmlElement()||
|+|ApplNm|String||XmlElement()||
|+|ApplPrvdr|String||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|Mdl|String||XmlElement()||
|+|Manfctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CfgtnParam""",CfgtnParam),validElement(CfgtnParam))|

---

## Value ISO20022.Caam006001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam006001.ATMStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OUTS|Int32||XmlEnum("""OUTS""")||
||INSV|Int32||XmlEnum("""INSV""")||

---

## Value ISO20022.Caam006001.Acquirer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brnch|String||XmlElement()||
|+|AcqrgInstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam006001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Caam006001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Caam006001.Algorithm13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||UKA1|Int32||XmlEnum("""UKA1""")||
||UKPT|Int32||XmlEnum("""UKPT""")||
||DKP9|Int32||XmlEnum("""DKP9""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Caam006001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Caam006001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Caam006001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Caam006001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam006001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam006001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam006001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam006001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam006001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam006001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam006001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam006001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam006001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Caam006001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Caam006001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caam006001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Caam006001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam006001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam006001.AutomatedTellerMachine5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgPrtcn|String||XmlElement()||
|+|OutOfSvcDvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Eqpmnt|ISO20022.Caam006001.ATMEquipment1||XmlElement()||
|+|LctnCtgy|String||XmlElement()||
|+|Lctn|ISO20022.Caam006001.PostalAddress17||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Eqpmnt),validElement(Lctn),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caam006001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Caam006001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Caam006001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Caam006001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Caam006001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Caam006001.ContentInformationType15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Caam006001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Enum ISO20022.Caam006001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Caam006001.DataSetCategory7Code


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

## Type ISO20022.Caam006001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMDgnstcRspn|ISO20022.Caam006001.ATMDiagnosticResponseV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMDgnstcRspn))|

---

## Value ISO20022.Caam006001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Caam006001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Caam006001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Caam006001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Caam006001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam006001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam006001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caam006001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Caam006001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Caam006001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Caam006001.Header31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Caam006001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Caam006001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Caam006001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Caam006001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Caam006001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam006001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Caam006001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Caam006001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam006001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Caam006001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Caam006001.MessageFunction11Code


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

## Enum ISO20022.Caam006001.MessageFunction8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSTS|Int32||XmlEnum("""SSTS""")||
||KEYQ|Int32||XmlEnum("""KEYQ""")||
||INQC|Int32||XmlEnum("""INQC""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||GSTS|Int32||XmlEnum("""GSTS""")||
||BALN|Int32||XmlEnum("""BALN""")||

---

## Enum ISO20022.Caam006001.MessageProtection1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNPR|Int32||XmlEnum("""UNPR""")||
||MACM|Int32||XmlEnum("""MACM""")||
||MACB|Int32||XmlEnum("""MACB""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Value ISO20022.Caam006001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Caam006001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Caam006001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam006001.PartyType12Code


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

## Value ISO20022.Caam006001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Caam006001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Caam006001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam006001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Caam006001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Caam006001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Caam006001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam006001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Caam006001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Caam006001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam006001.TMSContactLevel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENCS|Int32||XmlEnum("""ENCS""")||
||DTIM|Int32||XmlEnum("""DTIM""")||
||CRIT|Int32||XmlEnum("""CRIT""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Value ISO20022.Caam006001.TerminalHosting1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam006001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Caam006001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Enum ISO20022.Caam006001.TransactionEnvironment2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||

---

## Enum ISO20022.Caam006001.TransactionEnvironment3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||BRCH|Int32||XmlEnum("""BRCH""")||

---

## Value ISO20022.Caam006001.UTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|Decimal||XmlElement()||
|+|UTMEstwrd|Decimal||XmlElement()||
|+|UTMZone|String||XmlElement()||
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

