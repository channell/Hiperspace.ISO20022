# caam.002.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caam002001.ATMCommand14 {
        + CmdParams  : ISO20022.Caam002001.ATMCommandParameters3Choice
        + AddtlRsnInf  : String
        + TracRsn  : global::System.Collections.Generic.List~String~
        + Rsn  : String
        + CmdId  : ISO20022.Caam002001.ATMCommandIdentification1
        + DtTm  : DateTime
        + Urgcy  : String
        + Tp  : String
    }
    ISO20022.Caam002001.ATMCommand14 *-- ISO20022.Caam002001.ATMCommandParameters3Choice
    ISO20022.Caam002001.ATMCommand14 *-- ISO20022.Caam002001.ATMCommandIdentification1
    class ISO20022.Caam002001.ATMCommand7Code {
        RREQ = 
        KCHG = 
        HKRV = 
        HKCG = 
        SNDM = 
        SSTU = 
        SSCU = 
        SCFU = 
        KRMV = 
        KDWL = 
        KDAC = 
        KACT = 
        DISC = 
        CCNT = 
        CFGT = 
        ASTS = 
        ABAL = 
    }
    class ISO20022.Caam002001.ATMCommandIdentification1 {
        + Prcr  : String
        + Ref  : String
        + Orgn  : String
    }
    class ISO20022.Caam002001.ATMCommandParameters1 {
        + ReqrdSts  : String
        + ReqrdCfgtn  : ISO20022.Caam002001.ATMSecurityConfiguration1
        + SrlNb  : String
    }
    ISO20022.Caam002001.ATMCommandParameters1 *-- ISO20022.Caam002001.ATMSecurityConfiguration1
    class ISO20022.Caam002001.ATMCommandParameters3Choice {
        + Key  : ISO20022.Caam002001.ATMConfigurationParameter2
        + SctyDvc  : ISO20022.Caam002001.ATMCommandParameters1
        + ReqrdSctySchme  : String
        + ReqrdCfgtnParam  : ISO20022.Caam002001.ATMConfigurationParameter1
        + XpctdMsgFctn  : String
        + ATMReqrdGblSts  : String
    }
    ISO20022.Caam002001.ATMCommandParameters3Choice *-- ISO20022.Caam002001.ATMConfigurationParameter2
    ISO20022.Caam002001.ATMCommandParameters3Choice *-- ISO20022.Caam002001.ATMCommandParameters1
    ISO20022.Caam002001.ATMCommandParameters3Choice *-- ISO20022.Caam002001.ATMConfigurationParameter1
    class ISO20022.Caam002001.ATMCommandReason1Code {
        UPDT = 
        SYNC = 
        SECU = 
        MONI = 
        DIAG = 
    }
    class ISO20022.Caam002001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Caam002001.ATMConfigurationParameter2 {
        + KeyProps  : global::System.Collections.Generic.List~ISO20022.Caam002001.KEKIdentifier4~
        + Cert  : global::System.Collections.Generic.List~String~
        + HstChllng  : String
        + KeyCtgy  : String
    }
    ISO20022.Caam002001.ATMConfigurationParameter2 *-- ISO20022.Caam002001.KEKIdentifier4
    class ISO20022.Caam002001.ATMDeviceControl3 {
        + Cmd  : global::System.Collections.Generic.List~ISO20022.Caam002001.ATMCommand14~
        + Envt  : ISO20022.Caam002001.ATMEnvironment7
    }
    ISO20022.Caam002001.ATMDeviceControl3 *-- ISO20022.Caam002001.ATMCommand14
    ISO20022.Caam002001.ATMDeviceControl3 *-- ISO20022.Caam002001.ATMEnvironment7
    class ISO20022.Caam002001.ATMDeviceControlV04 {
        # SctyTrlr  : ISO20022.Caam002001.ContentInformationType13
        # ATMDvcCtrl  : ISO20022.Caam002001.ATMDeviceControl3
        # PrtctdATMDvcCtrl  : ISO20022.Caam002001.ContentInformationType10
        # Hdr  : ISO20022.Caam002001.Header31
    }
    ISO20022.Caam002001.ATMDeviceControlV04 *-- ISO20022.Caam002001.ContentInformationType13
    ISO20022.Caam002001.ATMDeviceControlV04 *-- ISO20022.Caam002001.ATMDeviceControl3
    ISO20022.Caam002001.ATMDeviceControlV04 *-- ISO20022.Caam002001.ContentInformationType10
    ISO20022.Caam002001.ATMDeviceControlV04 *-- ISO20022.Caam002001.Header31
    class ISO20022.Caam002001.ATMEnvironment7 {
        + ATM  : ISO20022.Caam002001.AutomatedTellerMachine3
        + HstgNtty  : ISO20022.Caam002001.TerminalHosting1
        + ATMMgr  : ISO20022.Caam002001.Acquirer8
        + Acqrr  : ISO20022.Caam002001.Acquirer7
    }
    ISO20022.Caam002001.ATMEnvironment7 *-- ISO20022.Caam002001.AutomatedTellerMachine3
    ISO20022.Caam002001.ATMEnvironment7 *-- ISO20022.Caam002001.TerminalHosting1
    ISO20022.Caam002001.ATMEnvironment7 *-- ISO20022.Caam002001.Acquirer8
    ISO20022.Caam002001.ATMEnvironment7 *-- ISO20022.Caam002001.Acquirer7
    class ISO20022.Caam002001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Caam002001.ATMSecurityConfiguration1 {
        + MsgPrtcn  : global::System.Collections.Generic.List~String~
        + PIN  : ISO20022.Caam002001.ATMSecurityConfiguration5
        + DgtlSgntr  : ISO20022.Caam002001.ATMSecurityConfiguration4
        + DgstAlgo  : global::System.Collections.Generic.List~String~
        + MACAlgo  : global::System.Collections.Generic.List~String~
        + Ncrptn  : ISO20022.Caam002001.ATMSecurityConfiguration3
        + Keys  : ISO20022.Caam002001.ATMSecurityConfiguration2
    }
    ISO20022.Caam002001.ATMSecurityConfiguration1 *-- ISO20022.Caam002001.ATMSecurityConfiguration5
    ISO20022.Caam002001.ATMSecurityConfiguration1 *-- ISO20022.Caam002001.ATMSecurityConfiguration4
    ISO20022.Caam002001.ATMSecurityConfiguration1 *-- ISO20022.Caam002001.ATMSecurityConfiguration3
    ISO20022.Caam002001.ATMSecurityConfiguration1 *-- ISO20022.Caam002001.ATMSecurityConfiguration2
    class ISO20022.Caam002001.ATMSecurityConfiguration2 {
        + MaxRootKeyLngth  : Decimal
        + MaxRSAKeyLngth  : Decimal
        + MaxAsmmtrcKey  : Decimal
        + MaxSmmtrcKey  : Decimal
    }
    class ISO20022.Caam002001.ATMSecurityConfiguration3 {
        + NcrptnFrmt  : global::System.Collections.Generic.List~String~
        + SmmtrcNcrptnAlgo  : global::System.Collections.Generic.List~String~
        + SmmtrcTrnsprtKeyAlgo  : global::System.Collections.Generic.List~String~
        + SmmtrcTrnsprtKey  : String
        + AsmmtrcNcrptnAlgo  : global::System.Collections.Generic.List~String~
        + AsmmtrcKeyStdId  : String
        + AsmmtrcNcrptn  : String
    }
    class ISO20022.Caam002001.ATMSecurityConfiguration4 {
        + DgtlSgntrAlgo  : global::System.Collections.Generic.List~String~
        + MaxSgntrs  : Decimal
        + MaxCerts  : Decimal
    }
    class ISO20022.Caam002001.ATMSecurityConfiguration5 {
        + PINLngthCpblties  : Decimal
        + PINFrmt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Caam002001.ATMSecurityScheme4Code {
        TR34 = 
        SIGN = 
        PKIP = 
        MANU = 
        LUXG = 
        DTCH = 
        FRAN = 
        CERT = 
        APPK = 
    }
    class ISO20022.Caam002001.ATMStatus1Code {
        OUTS = 
        INSV = 
    }
    class ISO20022.Caam002001.ATMStatus2Code {
        OUTS = 
        OPER = 
    }
    class ISO20022.Caam002001.Acquirer7 {
        + Brnch  : String
        + AcqrgInstn  : String
    }
    class ISO20022.Caam002001.Acquirer8 {
        + ApplVrsn  : String
        + Id  : String
    }
    class ISO20022.Caam002001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Caam002001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Caam002001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam002001.Algorithm14Code {
        RPSS = 
        ERS1 = 
        ERS2 = 
    }
    class ISO20022.Caam002001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam002001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Caam002001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Caam002001.AlgorithmIdentification11 {
        + Param  : ISO20022.Caam002001.Parameter4
        + Algo  : String
    }
    ISO20022.Caam002001.AlgorithmIdentification11 *-- ISO20022.Caam002001.Parameter4
    class ISO20022.Caam002001.AlgorithmIdentification12 {
        + Param  : ISO20022.Caam002001.Parameter5
        + Algo  : String
    }
    ISO20022.Caam002001.AlgorithmIdentification12 *-- ISO20022.Caam002001.Parameter5
    class ISO20022.Caam002001.AlgorithmIdentification13 {
        + Param  : ISO20022.Caam002001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam002001.AlgorithmIdentification13 *-- ISO20022.Caam002001.Parameter6
    class ISO20022.Caam002001.AlgorithmIdentification14 {
        + Param  : ISO20022.Caam002001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam002001.AlgorithmIdentification14 *-- ISO20022.Caam002001.Parameter6
    class ISO20022.Caam002001.AlgorithmIdentification15 {
        + Param  : ISO20022.Caam002001.Parameter7
        + Algo  : String
    }
    ISO20022.Caam002001.AlgorithmIdentification15 *-- ISO20022.Caam002001.Parameter7
    class ISO20022.Caam002001.AlgorithmIdentification16 {
        + Algo  : String
    }
    class ISO20022.Caam002001.AlgorithmIdentification17 {
        + Param  : ISO20022.Caam002001.Parameter8
        + Algo  : String
    }
    ISO20022.Caam002001.AlgorithmIdentification17 *-- ISO20022.Caam002001.Parameter8
    class ISO20022.Caam002001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Caam002001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Caam002001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Caam002001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam002001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam002001.AuthenticatedData4 *-- ISO20022.Caam002001.EncapsulatedContent3
    ISO20022.Caam002001.AuthenticatedData4 *-- ISO20022.Caam002001.AlgorithmIdentification15
    ISO20022.Caam002001.AuthenticatedData4 *-- ISO20022.Caam002001.Recipient4Choice
    class ISO20022.Caam002001.AutomatedTellerMachine3 {
        + Lctn  : ISO20022.Caam002001.PostalAddress17
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Caam002001.AutomatedTellerMachine3 *-- ISO20022.Caam002001.PostalAddress17
    class ISO20022.Caam002001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Caam002001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Caam002001.RelativeDistinguishedName1~
    }
    ISO20022.Caam002001.CertificateIssuer1 *-- ISO20022.Caam002001.RelativeDistinguishedName1
    class ISO20022.Caam002001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Caam002001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Caam002001.ContentInformationType10 *-- ISO20022.Caam002001.EnvelopedData4
    class ISO20022.Caam002001.ContentInformationType13 {
        + SgndData  : ISO20022.Caam002001.SignedData4
        + AuthntcdData  : ISO20022.Caam002001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Caam002001.ContentInformationType13 *-- ISO20022.Caam002001.SignedData4
    ISO20022.Caam002001.ContentInformationType13 *-- ISO20022.Caam002001.AuthenticatedData4
    class ISO20022.Caam002001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Caam002001.CryptographicKeyType4Code {
        WRKG = 
        PINK = 
        MACK = 
        KENC = 
        DYNC = 
        DATA = 
        APPL = 
    }
    class ISO20022.Caam002001.DataSetCategory7Code {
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
    class ISO20022.Caam002001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Caam002001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Caam002001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Caam002001.EncryptedContent3 *-- ISO20022.Caam002001.AlgorithmIdentification14
    class ISO20022.Caam002001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Caam002001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Caam002001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam002001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam002001.EnvelopedData4 *-- ISO20022.Caam002001.EncryptedContent3
    ISO20022.Caam002001.EnvelopedData4 *-- ISO20022.Caam002001.Recipient4Choice
    class ISO20022.Caam002001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caam002001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Caam002001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Caam002001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Caam002001.GeographicCoordinates1
    }
    ISO20022.Caam002001.GeographicLocation1Choice *-- ISO20022.Caam002001.UTMCoordinates1
    ISO20022.Caam002001.GeographicLocation1Choice *-- ISO20022.Caam002001.GeographicCoordinates1
    class ISO20022.Caam002001.Header31 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Caam002001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Caam002001.ATMMessageFunction2
    }
    ISO20022.Caam002001.Header31 *-- ISO20022.Caam002001.Traceability4
    ISO20022.Caam002001.Header31 *-- ISO20022.Caam002001.ATMMessageFunction2
    class ISO20022.Caam002001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Caam002001.CertificateIssuer1
    }
    ISO20022.Caam002001.IssuerAndSerialNumber1 *-- ISO20022.Caam002001.CertificateIssuer1
    class ISO20022.Caam002001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam002001.AlgorithmIdentification13
        + KEKId  : ISO20022.Caam002001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Caam002001.KEK4 *-- ISO20022.Caam002001.AlgorithmIdentification13
    ISO20022.Caam002001.KEK4 *-- ISO20022.Caam002001.KEKIdentifier2
    class ISO20022.Caam002001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Caam002001.KEKIdentifier4 {
        + KeyVrsn  : String
        + KeyId  : String
        + Nm  : String
    }
    class ISO20022.Caam002001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam002001.AlgorithmIdentification11
        + RcptId  : ISO20022.Caam002001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caam002001.KeyTransport4 *-- ISO20022.Caam002001.AlgorithmIdentification11
    ISO20022.Caam002001.KeyTransport4 *-- ISO20022.Caam002001.Recipient5Choice
    class ISO20022.Caam002001.MessageFunction11Code {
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
    class ISO20022.Caam002001.MessageFunction8Code {
        SSTS = 
        KEYQ = 
        INQC = 
        DSEC = 
        GSTS = 
        BALN = 
    }
    class ISO20022.Caam002001.MessageProtection1Code {
        UNPR = 
        MACM = 
        MACB = 
        EVLP = 
    }
    class ISO20022.Caam002001.PINFormat4Code {
        VIS3 = 
        VIS2 = 
        ISO5 = 
        ISO4 = 
        ISO3 = 
        ISO2 = 
        ISO1 = 
        ISO0 = 
        IBM3 = 
        EMVS = 
        ECI3 = 
        ECI2 = 
        DBLC = 
        DBLD = 
        BKSY = 
        BNCM = 
        ANSI = 
    }
    class ISO20022.Caam002001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Caam002001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Caam002001.Parameter4 *-- ISO20022.Caam002001.AlgorithmIdentification12
    class ISO20022.Caam002001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Caam002001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Caam002001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Caam002001.Parameter8 {
        + TrlrFld  : Decimal
        + SaltLngth  : Decimal
        + MskGnrtrAlgo  : ISO20022.Caam002001.AlgorithmIdentification12
        + DgstAlgo  : String
    }
    ISO20022.Caam002001.Parameter8 *-- ISO20022.Caam002001.AlgorithmIdentification12
    class ISO20022.Caam002001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Caam002001.PostalAddress17 {
        + GLctn  : ISO20022.Caam002001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caam002001.PostalAddress17 *-- ISO20022.Caam002001.GeographicLocation1Choice
    class ISO20022.Caam002001.Recipient4Choice {
        + KeyIdr  : ISO20022.Caam002001.KEKIdentifier2
        + KEK  : ISO20022.Caam002001.KEK4
        + KeyTrnsprt  : ISO20022.Caam002001.KeyTransport4
    }
    ISO20022.Caam002001.Recipient4Choice *-- ISO20022.Caam002001.KEKIdentifier2
    ISO20022.Caam002001.Recipient4Choice *-- ISO20022.Caam002001.KEK4
    ISO20022.Caam002001.Recipient4Choice *-- ISO20022.Caam002001.KeyTransport4
    class ISO20022.Caam002001.Recipient5Choice {
        + KeyIdr  : ISO20022.Caam002001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Caam002001.IssuerAndSerialNumber1
    }
    ISO20022.Caam002001.Recipient5Choice *-- ISO20022.Caam002001.KEKIdentifier2
    ISO20022.Caam002001.Recipient5Choice *-- ISO20022.Caam002001.IssuerAndSerialNumber1
    class ISO20022.Caam002001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Caam002001.SignedData4 {
        + Sgnr  : global::System.Collections.Generic.List~ISO20022.Caam002001.Signer3~
        + Cert  : global::System.Collections.Generic.List~String~
        + NcpsltdCntt  : ISO20022.Caam002001.EncapsulatedContent3
        + DgstAlgo  : global::System.Collections.Generic.List~ISO20022.Caam002001.AlgorithmIdentification16~
        + Vrsn  : Decimal
    }
    ISO20022.Caam002001.SignedData4 *-- ISO20022.Caam002001.Signer3
    ISO20022.Caam002001.SignedData4 *-- ISO20022.Caam002001.EncapsulatedContent3
    ISO20022.Caam002001.SignedData4 *-- ISO20022.Caam002001.AlgorithmIdentification16
    class ISO20022.Caam002001.Signer3 {
        + Sgntr  : String
        + SgntrAlgo  : ISO20022.Caam002001.AlgorithmIdentification17
        + DgstAlgo  : ISO20022.Caam002001.AlgorithmIdentification16
        + SgnrId  : ISO20022.Caam002001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caam002001.Signer3 *-- ISO20022.Caam002001.AlgorithmIdentification17
    ISO20022.Caam002001.Signer3 *-- ISO20022.Caam002001.AlgorithmIdentification16
    ISO20022.Caam002001.Signer3 *-- ISO20022.Caam002001.Recipient5Choice
    class ISO20022.Caam002001.TMSContactLevel2Code {
        ENCS = 
        DTIM = 
        CRIT = 
        ASAP = 
    }
    class ISO20022.Caam002001.TerminalHosting1 {
        + Id  : String
        + Ctgy  : String
    }
    class ISO20022.Caam002001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Caam002001.GenericIdentification77
    }
    ISO20022.Caam002001.Traceability4 *-- ISO20022.Caam002001.GenericIdentification77
    class ISO20022.Caam002001.TransactionEnvironment3Code {
        OTHR = 
        MERC = 
        BRCH = 
    }
    class ISO20022.Caam002001.UTMCoordinates1 {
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

## Value ISO20022.Caam002001.ATMCommand14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmdParams|ISO20022.Caam002001.ATMCommandParameters3Choice||XmlElement()||
|+|AddtlRsnInf|String||XmlElement()||
|+|TracRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|CmdId|ISO20022.Caam002001.ATMCommandIdentification1||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Urgcy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmdParams),validElement(CmdId))|

---

## Enum ISO20022.Caam002001.ATMCommand7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RREQ|Int32||XmlEnum("""RREQ""")||
||KCHG|Int32||XmlEnum("""KCHG""")||
||HKRV|Int32||XmlEnum("""HKRV""")||
||HKCG|Int32||XmlEnum("""HKCG""")||
||SNDM|Int32||XmlEnum("""SNDM""")||
||SSTU|Int32||XmlEnum("""SSTU""")||
||SSCU|Int32||XmlEnum("""SSCU""")||
||SCFU|Int32||XmlEnum("""SCFU""")||
||KRMV|Int32||XmlEnum("""KRMV""")||
||KDWL|Int32||XmlEnum("""KDWL""")||
||KDAC|Int32||XmlEnum("""KDAC""")||
||KACT|Int32||XmlEnum("""KACT""")||
||DISC|Int32||XmlEnum("""DISC""")||
||CCNT|Int32||XmlEnum("""CCNT""")||
||CFGT|Int32||XmlEnum("""CFGT""")||
||ASTS|Int32||XmlEnum("""ASTS""")||
||ABAL|Int32||XmlEnum("""ABAL""")||

---

## Value ISO20022.Caam002001.ATMCommandIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcr|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Orgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.ATMCommandParameters1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqrdSts|String||XmlElement()||
|+|ReqrdCfgtn|ISO20022.Caam002001.ATMSecurityConfiguration1||XmlElement()||
|+|SrlNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqrdCfgtn))|

---

## Value ISO20022.Caam002001.ATMCommandParameters3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Key|ISO20022.Caam002001.ATMConfigurationParameter2||XmlElement()||
|+|SctyDvc|ISO20022.Caam002001.ATMCommandParameters1||XmlElement()||
|+|ReqrdSctySchme|String||XmlElement()||
|+|ReqrdCfgtnParam|ISO20022.Caam002001.ATMConfigurationParameter1||XmlElement()||
|+|XpctdMsgFctn|String||XmlElement()||
|+|ATMReqrdGblSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Key),validElement(SctyDvc),validElement(ReqrdCfgtnParam),validChoice(Key,SctyDvc,ReqrdSctySchme,ReqrdCfgtnParam,XpctdMsgFctn,ATMReqrdGblSts))|

---

## Enum ISO20022.Caam002001.ATMCommandReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPDT|Int32||XmlEnum("""UPDT""")||
||SYNC|Int32||XmlEnum("""SYNC""")||
||SECU|Int32||XmlEnum("""SECU""")||
||MONI|Int32||XmlEnum("""MONI""")||
||DIAG|Int32||XmlEnum("""DIAG""")||

---

## Value ISO20022.Caam002001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.ATMConfigurationParameter2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyProps|global::System.Collections.Generic.List<ISO20022.Caam002001.KEKIdentifier4>||XmlElement()||
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|HstChllng|String||XmlElement()||
|+|KeyCtgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""KeyProps""",KeyProps),validElement(KeyProps))|

---

## Value ISO20022.Caam002001.ATMDeviceControl3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmd|global::System.Collections.Generic.List<ISO20022.Caam002001.ATMCommand14>||XmlElement()||
|+|Envt|ISO20022.Caam002001.ATMEnvironment7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmd""",Cmd),validElement(Cmd),validElement(Envt))|

---

## Entity ISO20022.Caam002001.ATMDeviceControlV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caam002001.ContentInformationType13||XmlElement()||
|#|ATMDvcCtrl|ISO20022.Caam002001.ATMDeviceControl3||XmlElement()||
|#|PrtctdATMDvcCtrl|ISO20022.Caam002001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Caam002001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMDvcCtrl),validElement(PrtctdATMDvcCtrl),validElement(Hdr))|

---

## Value ISO20022.Caam002001.ATMEnvironment7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATM|ISO20022.Caam002001.AutomatedTellerMachine3||XmlElement()||
|+|HstgNtty|ISO20022.Caam002001.TerminalHosting1||XmlElement()||
|+|ATMMgr|ISO20022.Caam002001.Acquirer8||XmlElement()||
|+|Acqrr|ISO20022.Caam002001.Acquirer7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATM),validElement(HstgNtty),validElement(ATMMgr),validElement(Acqrr))|

---

## Value ISO20022.Caam002001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.ATMSecurityConfiguration1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgPrtcn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PIN|ISO20022.Caam002001.ATMSecurityConfiguration5||XmlElement()||
|+|DgtlSgntr|ISO20022.Caam002001.ATMSecurityConfiguration4||XmlElement()||
|+|DgstAlgo|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MACAlgo|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Ncrptn|ISO20022.Caam002001.ATMSecurityConfiguration3||XmlElement()||
|+|Keys|ISO20022.Caam002001.ATMSecurityConfiguration2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PIN),validElement(DgtlSgntr),validElement(Ncrptn),validElement(Keys))|

---

## Value ISO20022.Caam002001.ATMSecurityConfiguration2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MaxRootKeyLngth|Decimal||XmlElement()||
|+|MaxRSAKeyLngth|Decimal||XmlElement()||
|+|MaxAsmmtrcKey|Decimal||XmlElement()||
|+|MaxSmmtrcKey|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.ATMSecurityConfiguration3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptnFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SmmtrcNcrptnAlgo|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SmmtrcTrnsprtKeyAlgo|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SmmtrcTrnsprtKey|String||XmlElement()||
|+|AsmmtrcNcrptnAlgo|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AsmmtrcKeyStdId|String||XmlElement()||
|+|AsmmtrcNcrptn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.ATMSecurityConfiguration4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlSgntrAlgo|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MaxSgntrs|Decimal||XmlElement()||
|+|MaxCerts|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.ATMSecurityConfiguration5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PINLngthCpblties|Decimal||XmlElement()||
|+|PINFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam002001.ATMSecurityScheme4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||PKIP|Int32||XmlEnum("""PKIP""")||
||MANU|Int32||XmlEnum("""MANU""")||
||LUXG|Int32||XmlEnum("""LUXG""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||FRAN|Int32||XmlEnum("""FRAN""")||
||CERT|Int32||XmlEnum("""CERT""")||
||APPK|Int32||XmlEnum("""APPK""")||

---

## Enum ISO20022.Caam002001.ATMStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OUTS|Int32||XmlEnum("""OUTS""")||
||INSV|Int32||XmlEnum("""INSV""")||

---

## Enum ISO20022.Caam002001.ATMStatus2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OUTS|Int32||XmlEnum("""OUTS""")||
||OPER|Int32||XmlEnum("""OPER""")||

---

## Value ISO20022.Caam002001.Acquirer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brnch|String||XmlElement()||
|+|AcqrgInstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.Acquirer8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApplVrsn|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam002001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Caam002001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Caam002001.Algorithm13Code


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

## Enum ISO20022.Caam002001.Algorithm14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RPSS|Int32||XmlEnum("""RPSS""")||
||ERS1|Int32||XmlEnum("""ERS1""")||
||ERS2|Int32||XmlEnum("""ERS2""")||

---

## Enum ISO20022.Caam002001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Caam002001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Caam002001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Caam002001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam002001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam002001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam002001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam002001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam002001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam002001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam002001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam002001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam002001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam002001.AlgorithmIdentification16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.AlgorithmIdentification17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam002001.Parameter8||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Caam002001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Caam002001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caam002001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Caam002001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam002001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam002001.AutomatedTellerMachine3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lctn|ISO20022.Caam002001.PostalAddress17||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lctn))|

---

## Enum ISO20022.Caam002001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Caam002001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Caam002001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Caam002001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Caam002001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Caam002001.ContentInformationType13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgndData|ISO20022.Caam002001.SignedData4||XmlElement()||
|+|AuthntcdData|ISO20022.Caam002001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgndData),validElement(AuthntcdData))|

---

## Enum ISO20022.Caam002001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Caam002001.CryptographicKeyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WRKG|Int32||XmlEnum("""WRKG""")||
||PINK|Int32||XmlEnum("""PINK""")||
||MACK|Int32||XmlEnum("""MACK""")||
||KENC|Int32||XmlEnum("""KENC""")||
||DYNC|Int32||XmlEnum("""DYNC""")||
||DATA|Int32||XmlEnum("""DATA""")||
||APPL|Int32||XmlEnum("""APPL""")||

---

## Enum ISO20022.Caam002001.DataSetCategory7Code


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

## Type ISO20022.Caam002001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMDvcCtrl|ISO20022.Caam002001.ATMDeviceControlV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMDvcCtrl))|

---

## Value ISO20022.Caam002001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Caam002001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Caam002001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Caam002001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Caam002001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam002001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam002001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caam002001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Caam002001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Caam002001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Caam002001.Header31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Caam002001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Caam002001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Caam002001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Caam002001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Caam002001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam002001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Caam002001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Caam002001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.KEKIdentifier4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam002001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Caam002001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Caam002001.MessageFunction11Code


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

## Enum ISO20022.Caam002001.MessageFunction8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSTS|Int32||XmlEnum("""SSTS""")||
||KEYQ|Int32||XmlEnum("""KEYQ""")||
||INQC|Int32||XmlEnum("""INQC""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||GSTS|Int32||XmlEnum("""GSTS""")||
||BALN|Int32||XmlEnum("""BALN""")||

---

## Enum ISO20022.Caam002001.MessageProtection1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNPR|Int32||XmlEnum("""UNPR""")||
||MACM|Int32||XmlEnum("""MACM""")||
||MACB|Int32||XmlEnum("""MACB""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Enum ISO20022.Caam002001.PINFormat4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VIS3|Int32||XmlEnum("""VIS3""")||
||VIS2|Int32||XmlEnum("""VIS2""")||
||ISO5|Int32||XmlEnum("""ISO5""")||
||ISO4|Int32||XmlEnum("""ISO4""")||
||ISO3|Int32||XmlEnum("""ISO3""")||
||ISO2|Int32||XmlEnum("""ISO2""")||
||ISO1|Int32||XmlEnum("""ISO1""")||
||ISO0|Int32||XmlEnum("""ISO0""")||
||IBM3|Int32||XmlEnum("""IBM3""")||
||EMVS|Int32||XmlEnum("""EMVS""")||
||ECI3|Int32||XmlEnum("""ECI3""")||
||ECI2|Int32||XmlEnum("""ECI2""")||
||DBLC|Int32||XmlEnum("""DBLC""")||
||DBLD|Int32||XmlEnum("""DBLD""")||
||BKSY|Int32||XmlEnum("""BKSY""")||
||BNCM|Int32||XmlEnum("""BNCM""")||
||ANSI|Int32||XmlEnum("""ANSI""")||

---

## Value ISO20022.Caam002001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Caam002001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Caam002001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.Parameter8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrlrFld|Decimal||XmlElement()||
|+|SaltLngth|Decimal||XmlElement()||
|+|MskGnrtrAlgo|ISO20022.Caam002001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Enum ISO20022.Caam002001.PartyType12Code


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

## Value ISO20022.Caam002001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Caam002001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Caam002001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam002001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Caam002001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Caam002001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Caam002001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam002001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Caam002001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Caam002001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.SignedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgnr|global::System.Collections.Generic.List<ISO20022.Caam002001.Signer3>||XmlElement()||
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caam002001.EncapsulatedContent3||XmlElement()||
|+|DgstAlgo|global::System.Collections.Generic.List<ISO20022.Caam002001.AlgorithmIdentification16>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Sgnr""",Sgnr),validList("""Sgnr""",Sgnr),validElement(Sgnr),validElement(NcpsltdCntt),validRequired("""DgstAlgo""",DgstAlgo),validList("""DgstAlgo""",DgstAlgo),validElement(DgstAlgo))|

---

## Value ISO20022.Caam002001.Signer3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgntr|String||XmlElement()||
|+|SgntrAlgo|ISO20022.Caam002001.AlgorithmIdentification17||XmlElement()||
|+|DgstAlgo|ISO20022.Caam002001.AlgorithmIdentification16||XmlElement()||
|+|SgnrId|ISO20022.Caam002001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgntrAlgo),validElement(DgstAlgo),validElement(SgnrId))|

---

## Enum ISO20022.Caam002001.TMSContactLevel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENCS|Int32||XmlEnum("""ENCS""")||
||DTIM|Int32||XmlEnum("""DTIM""")||
||CRIT|Int32||XmlEnum("""CRIT""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Value ISO20022.Caam002001.TerminalHosting1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam002001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Caam002001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Enum ISO20022.Caam002001.TransactionEnvironment3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||BRCH|Int32||XmlEnum("""BRCH""")||

---

## Value ISO20022.Caam002001.UTMCoordinates1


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

