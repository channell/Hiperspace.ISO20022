# caam.014.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caam014001.ATMActionType1Code {
        NONE = 
        APLY = 
    }
    class ISO20022.Caam014001.ATMConfigurationControlComponent1 {
        + ActvtnDt  : DateTime
        + Prprty  : global::System.Collections.Generic.List~ISO20022.Caam014001.ATMPropertyComponent1~
        + ActnReqrd  : String
        + CfgtnVrsn  : String
        + Envt  : ISO20022.Caam014001.ATMEnvironment7
    }
    ISO20022.Caam014001.ATMConfigurationControlComponent1 *-- ISO20022.Caam014001.ATMPropertyComponent1
    ISO20022.Caam014001.ATMConfigurationControlComponent1 *-- ISO20022.Caam014001.ATMEnvironment7
    class ISO20022.Caam014001.ATMConfigurationControlV01 {
        # SctyTrlr  : ISO20022.Caam014001.ContentInformationType15
        # ATMCfgtnCtrl  : ISO20022.Caam014001.ATMConfigurationControlComponent1
        # PrtctdATMCfgtnCtrl  : ISO20022.Caam014001.ContentInformationType10
        # Hdr  : ISO20022.Caam014001.Header31
    }
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.ContentInformationType15
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.ATMConfigurationControlComponent1
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.ContentInformationType10
    ISO20022.Caam014001.ATMConfigurationControlV01 *-- ISO20022.Caam014001.Header31
    class ISO20022.Caam014001.ATMEnvironment7 {
        + ATM  : ISO20022.Caam014001.AutomatedTellerMachine3
        + HstgNtty  : ISO20022.Caam014001.TerminalHosting1
        + ATMMgr  : ISO20022.Caam014001.Acquirer8
        + Acqrr  : ISO20022.Caam014001.Acquirer7
    }
    ISO20022.Caam014001.ATMEnvironment7 *-- ISO20022.Caam014001.AutomatedTellerMachine3
    ISO20022.Caam014001.ATMEnvironment7 *-- ISO20022.Caam014001.TerminalHosting1
    ISO20022.Caam014001.ATMEnvironment7 *-- ISO20022.Caam014001.Acquirer8
    ISO20022.Caam014001.ATMEnvironment7 *-- ISO20022.Caam014001.Acquirer7
    class ISO20022.Caam014001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Caam014001.ATMPropertyComponent1 {
        + PrprtyVal  : String
        + PrprtyTp  : String
        + PrprtyNm  : String
    }
    class ISO20022.Caam014001.ATMPropertyType1Code {
        CSVF = 
        JSON = 
        BOOL = 
        NMBR = 
        STRG = 
    }
    class ISO20022.Caam014001.Acquirer7 {
        + Brnch  : String
        + AcqrgInstn  : String
    }
    class ISO20022.Caam014001.Acquirer8 {
        + ApplVrsn  : String
        + Id  : String
    }
    class ISO20022.Caam014001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Caam014001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Caam014001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam014001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam014001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Caam014001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Caam014001.AlgorithmIdentification11 {
        + Param  : ISO20022.Caam014001.Parameter4
        + Algo  : String
    }
    ISO20022.Caam014001.AlgorithmIdentification11 *-- ISO20022.Caam014001.Parameter4
    class ISO20022.Caam014001.AlgorithmIdentification12 {
        + Param  : ISO20022.Caam014001.Parameter5
        + Algo  : String
    }
    ISO20022.Caam014001.AlgorithmIdentification12 *-- ISO20022.Caam014001.Parameter5
    class ISO20022.Caam014001.AlgorithmIdentification13 {
        + Param  : ISO20022.Caam014001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam014001.AlgorithmIdentification13 *-- ISO20022.Caam014001.Parameter6
    class ISO20022.Caam014001.AlgorithmIdentification14 {
        + Param  : ISO20022.Caam014001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam014001.AlgorithmIdentification14 *-- ISO20022.Caam014001.Parameter6
    class ISO20022.Caam014001.AlgorithmIdentification15 {
        + Param  : ISO20022.Caam014001.Parameter7
        + Algo  : String
    }
    ISO20022.Caam014001.AlgorithmIdentification15 *-- ISO20022.Caam014001.Parameter7
    class ISO20022.Caam014001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Caam014001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Caam014001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Caam014001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam014001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam014001.AuthenticatedData4 *-- ISO20022.Caam014001.EncapsulatedContent3
    ISO20022.Caam014001.AuthenticatedData4 *-- ISO20022.Caam014001.AlgorithmIdentification15
    ISO20022.Caam014001.AuthenticatedData4 *-- ISO20022.Caam014001.Recipient4Choice
    class ISO20022.Caam014001.AutomatedTellerMachine3 {
        + Lctn  : ISO20022.Caam014001.PostalAddress17
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Caam014001.AutomatedTellerMachine3 *-- ISO20022.Caam014001.PostalAddress17
    class ISO20022.Caam014001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Caam014001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Caam014001.RelativeDistinguishedName1~
    }
    ISO20022.Caam014001.CertificateIssuer1 *-- ISO20022.Caam014001.RelativeDistinguishedName1
    class ISO20022.Caam014001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Caam014001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Caam014001.ContentInformationType10 *-- ISO20022.Caam014001.EnvelopedData4
    class ISO20022.Caam014001.ContentInformationType15 {
        + AuthntcdData  : ISO20022.Caam014001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Caam014001.ContentInformationType15 *-- ISO20022.Caam014001.AuthenticatedData4
    class ISO20022.Caam014001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Caam014001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Caam014001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Caam014001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Caam014001.EncryptedContent3 *-- ISO20022.Caam014001.AlgorithmIdentification14
    class ISO20022.Caam014001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Caam014001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Caam014001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam014001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam014001.EnvelopedData4 *-- ISO20022.Caam014001.EncryptedContent3
    ISO20022.Caam014001.EnvelopedData4 *-- ISO20022.Caam014001.Recipient4Choice
    class ISO20022.Caam014001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caam014001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Caam014001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Caam014001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Caam014001.GeographicCoordinates1
    }
    ISO20022.Caam014001.GeographicLocation1Choice *-- ISO20022.Caam014001.UTMCoordinates1
    ISO20022.Caam014001.GeographicLocation1Choice *-- ISO20022.Caam014001.GeographicCoordinates1
    class ISO20022.Caam014001.Header31 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Caam014001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Caam014001.ATMMessageFunction2
    }
    ISO20022.Caam014001.Header31 *-- ISO20022.Caam014001.Traceability4
    ISO20022.Caam014001.Header31 *-- ISO20022.Caam014001.ATMMessageFunction2
    class ISO20022.Caam014001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Caam014001.CertificateIssuer1
    }
    ISO20022.Caam014001.IssuerAndSerialNumber1 *-- ISO20022.Caam014001.CertificateIssuer1
    class ISO20022.Caam014001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam014001.AlgorithmIdentification13
        + KEKId  : ISO20022.Caam014001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Caam014001.KEK4 *-- ISO20022.Caam014001.AlgorithmIdentification13
    ISO20022.Caam014001.KEK4 *-- ISO20022.Caam014001.KEKIdentifier2
    class ISO20022.Caam014001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Caam014001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam014001.AlgorithmIdentification11
        + RcptId  : ISO20022.Caam014001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caam014001.KeyTransport4 *-- ISO20022.Caam014001.AlgorithmIdentification11
    ISO20022.Caam014001.KeyTransport4 *-- ISO20022.Caam014001.Recipient5Choice
    class ISO20022.Caam014001.MessageFunction11Code {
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
    class ISO20022.Caam014001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Caam014001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Caam014001.Parameter4 *-- ISO20022.Caam014001.AlgorithmIdentification12
    class ISO20022.Caam014001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Caam014001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Caam014001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Caam014001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Caam014001.PostalAddress17 {
        + GLctn  : ISO20022.Caam014001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caam014001.PostalAddress17 *-- ISO20022.Caam014001.GeographicLocation1Choice
    class ISO20022.Caam014001.Recipient4Choice {
        + KeyIdr  : ISO20022.Caam014001.KEKIdentifier2
        + KEK  : ISO20022.Caam014001.KEK4
        + KeyTrnsprt  : ISO20022.Caam014001.KeyTransport4
    }
    ISO20022.Caam014001.Recipient4Choice *-- ISO20022.Caam014001.KEKIdentifier2
    ISO20022.Caam014001.Recipient4Choice *-- ISO20022.Caam014001.KEK4
    ISO20022.Caam014001.Recipient4Choice *-- ISO20022.Caam014001.KeyTransport4
    class ISO20022.Caam014001.Recipient5Choice {
        + KeyIdr  : ISO20022.Caam014001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Caam014001.IssuerAndSerialNumber1
    }
    ISO20022.Caam014001.Recipient5Choice *-- ISO20022.Caam014001.KEKIdentifier2
    ISO20022.Caam014001.Recipient5Choice *-- ISO20022.Caam014001.IssuerAndSerialNumber1
    class ISO20022.Caam014001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Caam014001.TerminalHosting1 {
        + Id  : String
        + Ctgy  : String
    }
    class ISO20022.Caam014001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Caam014001.GenericIdentification77
    }
    ISO20022.Caam014001.Traceability4 *-- ISO20022.Caam014001.GenericIdentification77
    class ISO20022.Caam014001.TransactionEnvironment3Code {
        OTHR = 
        MERC = 
        BRCH = 
    }
    class ISO20022.Caam014001.UTMCoordinates1 {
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

## Enum ISO20022.Caam014001.ATMActionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NONE|Int32||XmlEnum("""NONE""")||
||APLY|Int32||XmlEnum("""APLY""")||

---

## Value ISO20022.Caam014001.ATMConfigurationControlComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActvtnDt|DateTime||XmlElement()||
|+|Prprty|global::System.Collections.Generic.List<ISO20022.Caam014001.ATMPropertyComponent1>||XmlElement()||
|+|ActnReqrd|String||XmlElement()||
|+|CfgtnVrsn|String||XmlElement()||
|+|Envt|ISO20022.Caam014001.ATMEnvironment7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Prprty""",Prprty),validElement(Prprty),validElement(Envt))|

---

## Entity ISO20022.Caam014001.ATMConfigurationControlV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caam014001.ContentInformationType15||XmlElement()||
|#|ATMCfgtnCtrl|ISO20022.Caam014001.ATMConfigurationControlComponent1||XmlElement()||
|#|PrtctdATMCfgtnCtrl|ISO20022.Caam014001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Caam014001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMCfgtnCtrl),validElement(PrtctdATMCfgtnCtrl),validElement(Hdr))|

---

## Value ISO20022.Caam014001.ATMEnvironment7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATM|ISO20022.Caam014001.AutomatedTellerMachine3||XmlElement()||
|+|HstgNtty|ISO20022.Caam014001.TerminalHosting1||XmlElement()||
|+|ATMMgr|ISO20022.Caam014001.Acquirer8||XmlElement()||
|+|Acqrr|ISO20022.Caam014001.Acquirer7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATM),validElement(HstgNtty),validElement(ATMMgr),validElement(Acqrr))|

---

## Value ISO20022.Caam014001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.ATMPropertyComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrprtyVal|String||XmlElement()||
|+|PrprtyTp|String||XmlElement()||
|+|PrprtyNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam014001.ATMPropertyType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CSVF|Int32||XmlEnum("""CSVF""")||
||JSON|Int32||XmlEnum("""JSON""")||
||BOOL|Int32||XmlEnum("""BOOL""")||
||NMBR|Int32||XmlEnum("""NMBR""")||
||STRG|Int32||XmlEnum("""STRG""")||

---

## Value ISO20022.Caam014001.Acquirer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brnch|String||XmlElement()||
|+|AcqrgInstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.Acquirer8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApplVrsn|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam014001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Caam014001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Caam014001.Algorithm13Code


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

## Enum ISO20022.Caam014001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Caam014001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Caam014001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Caam014001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam014001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam014001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam014001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam014001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam014001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam014001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam014001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam014001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam014001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Caam014001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Caam014001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caam014001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Caam014001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam014001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam014001.AutomatedTellerMachine3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lctn|ISO20022.Caam014001.PostalAddress17||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lctn))|

---

## Enum ISO20022.Caam014001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Caam014001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Caam014001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Caam014001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Caam014001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Caam014001.ContentInformationType15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Caam014001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Enum ISO20022.Caam014001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Type ISO20022.Caam014001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMCfgtnCtrl|ISO20022.Caam014001.ATMConfigurationControlV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMCfgtnCtrl))|

---

## Value ISO20022.Caam014001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Caam014001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Caam014001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Caam014001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Caam014001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam014001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam014001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caam014001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Caam014001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Caam014001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Caam014001.Header31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Caam014001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Caam014001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Caam014001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Caam014001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Caam014001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam014001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Caam014001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Caam014001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam014001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Caam014001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Caam014001.MessageFunction11Code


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

## Value ISO20022.Caam014001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Caam014001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Caam014001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam014001.PartyType12Code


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

## Value ISO20022.Caam014001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Caam014001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Caam014001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam014001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Caam014001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Caam014001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Caam014001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam014001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Caam014001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Caam014001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.TerminalHosting1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam014001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Caam014001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Enum ISO20022.Caam014001.TransactionEnvironment3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||BRCH|Int32||XmlEnum("""BRCH""")||

---

## Value ISO20022.Caam014001.UTMCoordinates1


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

