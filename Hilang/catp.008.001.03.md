# catp.008.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Catp008001.ATMCompletionAdvice3 {
        + Tx  : ISO20022.Catp008001.ATMTransaction47
        + Cntxt  : ISO20022.Catp008001.ATMContext13
        + Envt  : ISO20022.Catp008001.ATMEnvironment19
    }
    ISO20022.Catp008001.ATMCompletionAdvice3 *-- ISO20022.Catp008001.ATMTransaction47
    ISO20022.Catp008001.ATMCompletionAdvice3 *-- ISO20022.Catp008001.ATMContext13
    ISO20022.Catp008001.ATMCompletionAdvice3 *-- ISO20022.Catp008001.ATMEnvironment19
    class ISO20022.Catp008001.ATMCompletionAdviceV03 {
        # SctyTrlr  : ISO20022.Catp008001.ContentInformationType15
        # ATMCmpltnAdvc  : ISO20022.Catp008001.ATMCompletionAdvice3
        # PrtctdATMCmpltnAdvc  : ISO20022.Catp008001.ContentInformationType10
        # Hdr  : ISO20022.Catp008001.Header32
    }
    ISO20022.Catp008001.ATMCompletionAdviceV03 *-- ISO20022.Catp008001.ContentInformationType15
    ISO20022.Catp008001.ATMCompletionAdviceV03 *-- ISO20022.Catp008001.ATMCompletionAdvice3
    ISO20022.Catp008001.ATMCompletionAdviceV03 *-- ISO20022.Catp008001.ContentInformationType10
    ISO20022.Catp008001.ATMCompletionAdviceV03 *-- ISO20022.Catp008001.Header32
    class ISO20022.Catp008001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Catp008001.ATMContext13 {
        + Svc  : ISO20022.Catp008001.ATMService14
        + SsnRef  : String
    }
    ISO20022.Catp008001.ATMContext13 *-- ISO20022.Catp008001.ATMService14
    class ISO20022.Catp008001.ATMCustomer7 {
        + AuthntcnRslt  : global::System.Collections.Generic.List~ISO20022.Catp008001.TransactionVerificationResult5~
        + SelctdLang  : String
        + Prfl  : ISO20022.Catp008001.ATMCustomerProfile6
    }
    ISO20022.Catp008001.ATMCustomer7 *-- ISO20022.Catp008001.TransactionVerificationResult5
    ISO20022.Catp008001.ATMCustomer7 *-- ISO20022.Catp008001.ATMCustomerProfile6
    class ISO20022.Catp008001.ATMCustomerProfile1Code {
        PREQ = 
        OREQ = 
        CRDF = 
    }
    class ISO20022.Catp008001.ATMCustomerProfile6 {
        + PrefrdLang  : String
        + CstmrId  : String
        + PrflRef  : String
        + RtrvlMd  : String
    }
    class ISO20022.Catp008001.ATMDevice1Code {
        RWDR = 
        RPRN = 
        JPRN = 
        JRNL = 
        DPRN = 
        CDIS = 
    }
    class ISO20022.Catp008001.ATMEnvironment19 {
        + Card  : ISO20022.Catp008001.PaymentCard37
        + Cstmr  : ISO20022.Catp008001.ATMCustomer7
        + ATM  : ISO20022.Catp008001.AutomatedTellerMachine12
        + HstgNtty  : ISO20022.Catp008001.TerminalHosting1
        + ATMMgrId  : String
        + Acqrr  : ISO20022.Catp008001.Acquirer7
    }
    ISO20022.Catp008001.ATMEnvironment19 *-- ISO20022.Catp008001.PaymentCard37
    ISO20022.Catp008001.ATMEnvironment19 *-- ISO20022.Catp008001.ATMCustomer7
    ISO20022.Catp008001.ATMEnvironment19 *-- ISO20022.Catp008001.AutomatedTellerMachine12
    ISO20022.Catp008001.ATMEnvironment19 *-- ISO20022.Catp008001.TerminalHosting1
    ISO20022.Catp008001.ATMEnvironment19 *-- ISO20022.Catp008001.Acquirer7
    class ISO20022.Catp008001.ATMEquipment1 {
        + CfgtnParam  : global::System.Collections.Generic.List~ISO20022.Catp008001.ATMConfigurationParameter1~
        + ApprvlNb  : String
        + ApplVrsn  : String
        + ApplNm  : String
        + ApplPrvdr  : String
        + SrlNb  : String
        + Mdl  : String
        + Manfctr  : String
    }
    ISO20022.Catp008001.ATMEquipment1 *-- ISO20022.Catp008001.ATMConfigurationParameter1
    class ISO20022.Catp008001.ATMFeeComponent1 {
        + FeeLabl  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp008001.ATMMediaType1Code {
        UDTM = 
        STMP = 
        NOTE = 
        CPNS = 
        CMDT = 
        COIN = 
        CARD = 
    }
    class ISO20022.Catp008001.ATMMediaType4Code {
        MLTP = 
        ENVP = 
        CHCK = 
        UDTM = 
        STMP = 
        NOTE = 
        CPNS = 
        CMDT = 
        COIN = 
        CARD = 
    }
    class ISO20022.Catp008001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Catp008001.ATMService14 {
        + SvcVarntId  : global::System.Collections.Generic.List~String~
        + SvcTp  : String
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + SvcRef  : String
    }
    class ISO20022.Catp008001.ATMServiceType7Code {
        TRFP = 
        MCHG = 
        DPSV = 
        DPSN = 
        TRFI = 
        TRFC = 
        SPRV = 
        STDR = 
        PRFL = 
        PATH = 
        PINU = 
        PINR = 
        PINC = 
        CHSN = 
    }
    class ISO20022.Catp008001.ATMTransaction47 {
        + ICCRltdData  : String
        + AuthstnRslt  : ISO20022.Catp008001.AuthorisationResult20
        + CstmrCnsnt  : String
        + RctPrtd  : String
        + ReqdRct  : String
        + RcncltnId  : String
        + IncdntDtl  : global::System.Collections.Generic.List~String~
        + Incdnt  : global::System.Collections.Generic.List~String~
        + TxSts  : String
        + TxId  : ISO20022.Catp008001.TransactionIdentifier3
    }
    ISO20022.Catp008001.ATMTransaction47 *-- ISO20022.Catp008001.AuthorisationResult20
    ISO20022.Catp008001.ATMTransaction47 *-- ISO20022.Catp008001.TransactionIdentifier3
    class ISO20022.Catp008001.ATMTransactionStatus1Code {
        SCSS = 
        FAIL = 
        DOBT = 
    }
    class ISO20022.Catp008001.Acquirer7 {
        + Brnch  : String
        + AcqrgInstn  : String
    }
    class ISO20022.Catp008001.Action7 {
        + ReqToPrfrm  : String
        + MsgToPres  : ISO20022.Catp008001.ActionMessage4
        + ActnTp  : String
    }
    ISO20022.Catp008001.Action7 *-- ISO20022.Catp008001.ActionMessage4
    class ISO20022.Catp008001.ActionMessage4 {
        + MsgCnttSgntr  : String
        + Dvc  : String
        + Ref  : String
        + Msg  : String
        + Frmt  : String
    }
    class ISO20022.Catp008001.ActionType6Code {
        TRCK = 
        PINR = 
        PINL = 
        RQST = 
        CPNS = 
        DISP = 
        CPTR = 
        BUSY = 
        LAMT = 
        HAMT = 
        FEES = 
        DCCQ = 
    }
    class ISO20022.Catp008001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Catp008001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Catp008001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Catp008001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Catp008001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Catp008001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Catp008001.AlgorithmIdentification11 {
        + Param  : ISO20022.Catp008001.Parameter4
        + Algo  : String
    }
    ISO20022.Catp008001.AlgorithmIdentification11 *-- ISO20022.Catp008001.Parameter4
    class ISO20022.Catp008001.AlgorithmIdentification12 {
        + Param  : ISO20022.Catp008001.Parameter5
        + Algo  : String
    }
    ISO20022.Catp008001.AlgorithmIdentification12 *-- ISO20022.Catp008001.Parameter5
    class ISO20022.Catp008001.AlgorithmIdentification13 {
        + Param  : ISO20022.Catp008001.Parameter6
        + Algo  : String
    }
    ISO20022.Catp008001.AlgorithmIdentification13 *-- ISO20022.Catp008001.Parameter6
    class ISO20022.Catp008001.AlgorithmIdentification14 {
        + Param  : ISO20022.Catp008001.Parameter6
        + Algo  : String
    }
    ISO20022.Catp008001.AlgorithmIdentification14 *-- ISO20022.Catp008001.Parameter6
    class ISO20022.Catp008001.AlgorithmIdentification15 {
        + Param  : ISO20022.Catp008001.Parameter7
        + Algo  : String
    }
    ISO20022.Catp008001.AlgorithmIdentification15 *-- ISO20022.Catp008001.Parameter7
    class ISO20022.Catp008001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Catp008001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Catp008001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Catp008001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catp008001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catp008001.AuthenticatedData4 *-- ISO20022.Catp008001.EncapsulatedContent3
    ISO20022.Catp008001.AuthenticatedData4 *-- ISO20022.Catp008001.AlgorithmIdentification15
    ISO20022.Catp008001.AuthenticatedData4 *-- ISO20022.Catp008001.Recipient4Choice
    class ISO20022.Catp008001.AuthenticationEntity2Code {
        TRML = 
        ISSR = 
        ACQR = 
        MERC = 
        AGNT = 
        ICCD = 
    }
    class ISO20022.Catp008001.AuthenticationMethod7Code {
        SCNL = 
        SCRT = 
        PSWD = 
        NPIN = 
        FPIN = 
        OTHR = 
        MOBL = 
        BIOM = 
        TOKA = 
    }
    class ISO20022.Catp008001.AuthorisationResult20 {
        + FeeToAdd  : global::System.Collections.Generic.List~ISO20022.Catp008001.ATMFeeComponent1~
        + Actn  : global::System.Collections.Generic.List~ISO20022.Catp008001.Action7~
        + AuthstnCd  : String
        + RspnTrac  : global::System.Collections.Generic.List~ISO20022.Catp008001.ResponseType8~
        + AuthstnRspn  : ISO20022.Catp008001.ResponseType12
        + AuthstnNtty  : String
    }
    ISO20022.Catp008001.AuthorisationResult20 *-- ISO20022.Catp008001.ATMFeeComponent1
    ISO20022.Catp008001.AuthorisationResult20 *-- ISO20022.Catp008001.Action7
    ISO20022.Catp008001.AuthorisationResult20 *-- ISO20022.Catp008001.ResponseType8
    ISO20022.Catp008001.AuthorisationResult20 *-- ISO20022.Catp008001.ResponseType12
    class ISO20022.Catp008001.AutomatedTellerMachine12 {
        + Eqpmnt  : ISO20022.Catp008001.ATMEquipment1
        + Cpblties  : ISO20022.Catp008001.PointOfInteractionCapabilities10
        + LctnCtgy  : String
        + Lctn  : ISO20022.Catp008001.PostalAddress17
        + BaseCcy  : String
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Catp008001.AutomatedTellerMachine12 *-- ISO20022.Catp008001.ATMEquipment1
    ISO20022.Catp008001.AutomatedTellerMachine12 *-- ISO20022.Catp008001.PointOfInteractionCapabilities10
    ISO20022.Catp008001.AutomatedTellerMachine12 *-- ISO20022.Catp008001.PostalAddress17
    class ISO20022.Catp008001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Catp008001.CardDataReading1Code {
        ECTL = 
        CTLS = 
        DFLE = 
        CICC = 
        MGST = 
        BRCD = 
        PHYS = 
        TAGC = 
    }
    class ISO20022.Catp008001.CardDataReading4Code {
        CTLS = 
        MGST = 
        CICC = 
        ECTL = 
    }
    class ISO20022.Catp008001.CardholderVerificationCapability3Code {
        PCOD = 
        PKIS = 
        FBIG = 
        FBIO = 
        FDSG = 
        FEPN = 
        FCPN = 
        NPIN = 
    }
    class ISO20022.Catp008001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Catp008001.RelativeDistinguishedName1~
    }
    ISO20022.Catp008001.CertificateIssuer1 *-- ISO20022.Catp008001.RelativeDistinguishedName1
    class ISO20022.Catp008001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Catp008001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Catp008001.ContentInformationType10 *-- ISO20022.Catp008001.EnvelopedData4
    class ISO20022.Catp008001.ContentInformationType15 {
        + AuthntcdData  : ISO20022.Catp008001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Catp008001.ContentInformationType15 *-- ISO20022.Catp008001.AuthenticatedData4
    class ISO20022.Catp008001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Catp008001.CurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Catp008001.DataSetCategory7Code {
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
    class ISO20022.Catp008001.DisplayCapabilities5 {
        + AvlblLang  : global::System.Collections.Generic.List~String~
        + LineWidth  : Decimal
        + NbOfLines  : Decimal
        + AvlblFrmt  : global::System.Collections.Generic.List~String~
        + Dstn  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Catp008001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Catp008001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Catp008001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Catp008001.EncryptedContent3 *-- ISO20022.Catp008001.AlgorithmIdentification14
    class ISO20022.Catp008001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Catp008001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Catp008001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catp008001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catp008001.EnvelopedData4 *-- ISO20022.Catp008001.EncryptedContent3
    ISO20022.Catp008001.EnvelopedData4 *-- ISO20022.Catp008001.Recipient4Choice
    class ISO20022.Catp008001.FailureReason9Code {
        RSTR = 
        DCRT = 
        CQRT = 
        QFGC = 
        CFGC = 
        DFGC = 
        CQFG = 
        DCFG = 
        CHFG = 
        VLTE = 
        FMTE = 
        RJCT = 
        CUTO = 
        CDRT = 
        CSRV = 
        USND = 
        UCMP = 
        UCPT = 
        LATE = 
        TIMO = 
        SFRD = 
        SECU = 
        NDCL = 
        MALF = 
        FILL = 
        CDFG = 
        CUDC = 
        CUCL = 
        CDER = 
        CDCL = 
        CDCP = 
    }
    class ISO20022.Catp008001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catp008001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Catp008001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Catp008001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Catp008001.GeographicCoordinates1
    }
    ISO20022.Catp008001.GeographicLocation1Choice *-- ISO20022.Catp008001.UTMCoordinates1
    ISO20022.Catp008001.GeographicLocation1Choice *-- ISO20022.Catp008001.GeographicCoordinates1
    class ISO20022.Catp008001.Header32 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Catp008001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : Decimal
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Catp008001.ATMMessageFunction2
    }
    ISO20022.Catp008001.Header32 *-- ISO20022.Catp008001.Traceability4
    ISO20022.Catp008001.Header32 *-- ISO20022.Catp008001.ATMMessageFunction2
    class ISO20022.Catp008001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Catp008001.CertificateIssuer1
    }
    ISO20022.Catp008001.IssuerAndSerialNumber1 *-- ISO20022.Catp008001.CertificateIssuer1
    class ISO20022.Catp008001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catp008001.AlgorithmIdentification13
        + KEKId  : ISO20022.Catp008001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Catp008001.KEK4 *-- ISO20022.Catp008001.AlgorithmIdentification13
    ISO20022.Catp008001.KEK4 *-- ISO20022.Catp008001.KEKIdentifier2
    class ISO20022.Catp008001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Catp008001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catp008001.AlgorithmIdentification11
        + RcptId  : ISO20022.Catp008001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Catp008001.KeyTransport4 *-- ISO20022.Catp008001.AlgorithmIdentification11
    ISO20022.Catp008001.KeyTransport4 *-- ISO20022.Catp008001.Recipient5Choice
    class ISO20022.Catp008001.MessageFunction11Code {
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
    class ISO20022.Catp008001.OutputFormat1Code {
        HTML = 
        TEXT = 
        MREF = 
    }
    class ISO20022.Catp008001.OutputFormat2Code {
        HTML = 
        TEXT = 
        SREF = 
        MREF = 
    }
    class ISO20022.Catp008001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Catp008001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Catp008001.Parameter4 *-- ISO20022.Catp008001.AlgorithmIdentification12
    class ISO20022.Catp008001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Catp008001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Catp008001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Catp008001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Catp008001.PartyType16Code {
        ATMG = 
        BKAT = 
        BKAF = 
        OTRM = 
        ITAG = 
        DLIS = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Catp008001.PaymentCard37 {
        + ElctrncPrsBal  : ISO20022.Catp008001.CurrencyAndAmount
        + CardCcyCd  : String
        + CardCtryCd  : String
        + PlainCardData  : ISO20022.Catp008001.PlainCardData24
        + PrtctdCardData  : ISO20022.Catp008001.ContentInformationType10
        + FllbckInd  : String
        + CardDataNtryMd  : String
    }
    ISO20022.Catp008001.PaymentCard37 *-- ISO20022.Catp008001.CurrencyAndAmount
    ISO20022.Catp008001.PaymentCard37 *-- ISO20022.Catp008001.PlainCardData24
    ISO20022.Catp008001.PaymentCard37 *-- ISO20022.Catp008001.ContentInformationType10
    class ISO20022.Catp008001.PlainCardData24 {
        + Trck3  : String
        + Trck2  : String
        + Trck1  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PAN  : String
    }
    class ISO20022.Catp008001.PointOfInteractionCapabilities10 {
        + RctPrtg  : String
        + IntractvTxs  : global::System.Collections.Generic.List~String~
        + MsgCpblties  : global::System.Collections.Generic.List~ISO20022.Catp008001.DisplayCapabilities5~
        + DpstdMdia  : global::System.Collections.Generic.List~String~
        + WdrwlMdia  : global::System.Collections.Generic.List~String~
        + CardCaptrCpbl  : String
        + MxScrptLngth  : Decimal
        + ApprvlCdLngth  : Decimal
        + PINLngthCpblties  : Decimal
        + Authntcn  : global::System.Collections.Generic.List~String~
        + CardWrtData  : global::System.Collections.Generic.List~String~
        + CardRdData  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catp008001.PointOfInteractionCapabilities10 *-- ISO20022.Catp008001.DisplayCapabilities5
    class ISO20022.Catp008001.PostalAddress17 {
        + GLctn  : ISO20022.Catp008001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catp008001.PostalAddress17 *-- ISO20022.Catp008001.GeographicLocation1Choice
    class ISO20022.Catp008001.Recipient4Choice {
        + KeyIdr  : ISO20022.Catp008001.KEKIdentifier2
        + KEK  : ISO20022.Catp008001.KEK4
        + KeyTrnsprt  : ISO20022.Catp008001.KeyTransport4
    }
    ISO20022.Catp008001.Recipient4Choice *-- ISO20022.Catp008001.KEKIdentifier2
    ISO20022.Catp008001.Recipient4Choice *-- ISO20022.Catp008001.KEK4
    ISO20022.Catp008001.Recipient4Choice *-- ISO20022.Catp008001.KeyTransport4
    class ISO20022.Catp008001.Recipient5Choice {
        + KeyIdr  : ISO20022.Catp008001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Catp008001.IssuerAndSerialNumber1
    }
    ISO20022.Catp008001.Recipient5Choice *-- ISO20022.Catp008001.KEKIdentifier2
    ISO20022.Catp008001.Recipient5Choice *-- ISO20022.Catp008001.IssuerAndSerialNumber1
    class ISO20022.Catp008001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Catp008001.Response12Code {
        ASUP = 
        PART = 
        DECL = 
        APPR = 
    }
    class ISO20022.Catp008001.ResponseType12 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
    }
    class ISO20022.Catp008001.ResponseType8 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
        + Cdfctn  : String
        + RspndrId  : String
    }
    class ISO20022.Catp008001.ResultDetail5Code {
        FEEM = 
        ADCC = 
        SACT = 
        AGFE = 
        AMMA = 
        SRVI = 
        MEDI = 
        CRDW = 
        NMBW = 
        AMTW = 
        VNDF = 
        VNDR = 
        SVSU = 
        CRDU = 
        CMKY = 
        UNBC = 
        UNBP = 
        UNBO = 
        ORGF = 
        TXND = 
        TXNU = 
        TTLV = 
        ACTT = 
        TRMI = 
        SYSM = 
        SYSP = 
        FRDS = 
        CNTC = 
        SRCH = 
        CRDS = 
        SPCC = 
        SFWE = 
        SRVU = 
        SECV = 
        CRDT = 
        RECD = 
        QMAX = 
        PINE = 
        PINX = 
        PINS = 
        PIND = 
        PINC = 
        SEQO = 
        BALO = 
        OTHR = 
        TXNM = 
        NPRC = 
        ONLP = 
        OFFL = 
        NPRA = 
        PINA = 
        LBLU = 
        CRDA = 
        PINN = 
        ICCM = 
        MACK = 
        MACR = 
        CRDL = 
        LBLA = 
        KEYS = 
        ISSU = 
        ISST = 
        ISSO = 
        ISSF = 
        ISSP = 
        DATI = 
        TXNV = 
        TKID = 
        SGNI = 
        TKKO = 
        PINV = 
        AMTO = 
        CTFV = 
        CRDI = 
        CHDI = 
        BRHI = 
        ADDI = 
        AMTI = 
        ACPI = 
        FNDI = 
        TXNG = 
        FMTR = 
        FDCL = 
        CRDX = 
        NMBD = 
        AMTD = 
        TXNL = 
        FEES = 
        DBER = 
        CTVG = 
        ACTC = 
        CRDF = 
        CRDR = 
        BANK = 
        AUTH = 
        AMTA = 
        AMLV = 
        ACQS = 
        ACTF = 
    }
    class ISO20022.Catp008001.TerminalHosting1 {
        + Id  : String
        + Ctgy  : String
    }
    class ISO20022.Catp008001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Catp008001.GenericIdentification77
    }
    ISO20022.Catp008001.Traceability4 *-- ISO20022.Catp008001.GenericIdentification77
    class ISO20022.Catp008001.TransactionEnvironment2Code {
        PUBL = 
        PRIV = 
    }
    class ISO20022.Catp008001.TransactionEnvironment3Code {
        OTHR = 
        MERC = 
        BRCH = 
    }
    class ISO20022.Catp008001.TransactionIdentifier3 {
        + TxRef  : String
        + HstTxDtTm  : DateTime
        + TxDtTm  : DateTime
    }
    class ISO20022.Catp008001.TransactionVerificationResult5 {
        + AuthntcnTkn  : String
        + AddtlRslt  : String
        + Rslt  : String
        + VrfctnNtty  : String
        + Mtd  : String
    }
    class ISO20022.Catp008001.UTMCoordinates1 {
        + UTMNrthwrd  : Decimal
        + UTMEstwrd  : Decimal
        + UTMZone  : String
    }
    class ISO20022.Catp008001.UserInterface5Code {
        CRDO = 
        CRCP = 
        CDSP = 
    }
    class ISO20022.Catp008001.Verification1Code {
        ERRR = 
        SUCC = 
        PART = 
        NOVF = 
        MISS = 
        FAIL = 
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

## Value ISO20022.Catp008001.ATMCompletionAdvice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tx|ISO20022.Catp008001.ATMTransaction47||XmlElement()||
|+|Cntxt|ISO20022.Catp008001.ATMContext13||XmlElement()||
|+|Envt|ISO20022.Catp008001.ATMEnvironment19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tx),validElement(Cntxt),validElement(Envt))|

---

## Entity ISO20022.Catp008001.ATMCompletionAdviceV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catp008001.ContentInformationType15||XmlElement()||
|#|ATMCmpltnAdvc|ISO20022.Catp008001.ATMCompletionAdvice3||XmlElement()||
|#|PrtctdATMCmpltnAdvc|ISO20022.Catp008001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Catp008001.Header32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMCmpltnAdvc),validElement(PrtctdATMCmpltnAdvc),validElement(Hdr))|

---

## Value ISO20022.Catp008001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.ATMContext13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Svc|ISO20022.Catp008001.ATMService14||XmlElement()||
|+|SsnRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Svc))|

---

## Value ISO20022.Catp008001.ATMCustomer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnRslt|global::System.Collections.Generic.List<ISO20022.Catp008001.TransactionVerificationResult5>||XmlElement()||
|+|SelctdLang|String||XmlElement()||
|+|Prfl|ISO20022.Catp008001.ATMCustomerProfile6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AuthntcnRslt""",AuthntcnRslt),validList("""AuthntcnRslt""",AuthntcnRslt),validElement(AuthntcnRslt),validElement(Prfl))|

---

## Enum ISO20022.Catp008001.ATMCustomerProfile1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREQ|Int32||XmlEnum("""PREQ""")||
||OREQ|Int32||XmlEnum("""OREQ""")||
||CRDF|Int32||XmlEnum("""CRDF""")||

---

## Value ISO20022.Catp008001.ATMCustomerProfile6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdLang|String||XmlElement()||
|+|CstmrId|String||XmlElement()||
|+|PrflRef|String||XmlElement()||
|+|RtrvlMd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.ATMDevice1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RWDR|Int32||XmlEnum("""RWDR""")||
||RPRN|Int32||XmlEnum("""RPRN""")||
||JPRN|Int32||XmlEnum("""JPRN""")||
||JRNL|Int32||XmlEnum("""JRNL""")||
||DPRN|Int32||XmlEnum("""DPRN""")||
||CDIS|Int32||XmlEnum("""CDIS""")||

---

## Value ISO20022.Catp008001.ATMEnvironment19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Card|ISO20022.Catp008001.PaymentCard37||XmlElement()||
|+|Cstmr|ISO20022.Catp008001.ATMCustomer7||XmlElement()||
|+|ATM|ISO20022.Catp008001.AutomatedTellerMachine12||XmlElement()||
|+|HstgNtty|ISO20022.Catp008001.TerminalHosting1||XmlElement()||
|+|ATMMgrId|String||XmlElement()||
|+|Acqrr|ISO20022.Catp008001.Acquirer7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Card),validElement(Cstmr),validElement(ATM),validElement(HstgNtty),validElement(Acqrr))|

---

## Value ISO20022.Catp008001.ATMEquipment1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CfgtnParam|global::System.Collections.Generic.List<ISO20022.Catp008001.ATMConfigurationParameter1>||XmlElement()||
|+|ApprvlNb|String||XmlElement()||
|+|ApplVrsn|String||XmlElement()||
|+|ApplNm|String||XmlElement()||
|+|ApplPrvdr|String||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|Mdl|String||XmlElement()||
|+|Manfctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CfgtnParam""",CfgtnParam),validElement(CfgtnParam))|

---

## Value ISO20022.Catp008001.ATMFeeComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FeeLabl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp008001.ATMMediaType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UDTM|Int32||XmlEnum("""UDTM""")||
||STMP|Int32||XmlEnum("""STMP""")||
||NOTE|Int32||XmlEnum("""NOTE""")||
||CPNS|Int32||XmlEnum("""CPNS""")||
||CMDT|Int32||XmlEnum("""CMDT""")||
||COIN|Int32||XmlEnum("""COIN""")||
||CARD|Int32||XmlEnum("""CARD""")||

---

## Enum ISO20022.Catp008001.ATMMediaType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MLTP|Int32||XmlEnum("""MLTP""")||
||ENVP|Int32||XmlEnum("""ENVP""")||
||CHCK|Int32||XmlEnum("""CHCK""")||
||UDTM|Int32||XmlEnum("""UDTM""")||
||STMP|Int32||XmlEnum("""STMP""")||
||NOTE|Int32||XmlEnum("""NOTE""")||
||CPNS|Int32||XmlEnum("""CPNS""")||
||CMDT|Int32||XmlEnum("""CMDT""")||
||COIN|Int32||XmlEnum("""COIN""")||
||CARD|Int32||XmlEnum("""CARD""")||

---

## Value ISO20022.Catp008001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.ATMService14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SvcVarntId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvcTp|String||XmlElement()||
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|SvcRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.ATMServiceType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRFP|Int32||XmlEnum("""TRFP""")||
||MCHG|Int32||XmlEnum("""MCHG""")||
||DPSV|Int32||XmlEnum("""DPSV""")||
||DPSN|Int32||XmlEnum("""DPSN""")||
||TRFI|Int32||XmlEnum("""TRFI""")||
||TRFC|Int32||XmlEnum("""TRFC""")||
||SPRV|Int32||XmlEnum("""SPRV""")||
||STDR|Int32||XmlEnum("""STDR""")||
||PRFL|Int32||XmlEnum("""PRFL""")||
||PATH|Int32||XmlEnum("""PATH""")||
||PINU|Int32||XmlEnum("""PINU""")||
||PINR|Int32||XmlEnum("""PINR""")||
||PINC|Int32||XmlEnum("""PINC""")||
||CHSN|Int32||XmlEnum("""CHSN""")||

---

## Value ISO20022.Catp008001.ATMTransaction47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ICCRltdData|String||XmlElement()||
|+|AuthstnRslt|ISO20022.Catp008001.AuthorisationResult20||XmlElement()||
|+|CstmrCnsnt|String||XmlElement()||
|+|RctPrtd|String||XmlElement()||
|+|ReqdRct|String||XmlElement()||
|+|RcncltnId|String||XmlElement()||
|+|IncdntDtl|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Incdnt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxSts|String||XmlElement()||
|+|TxId|ISO20022.Catp008001.TransactionIdentifier3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthstnRslt),validElement(TxId))|

---

## Enum ISO20022.Catp008001.ATMTransactionStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCSS|Int32||XmlEnum("""SCSS""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||DOBT|Int32||XmlEnum("""DOBT""")||

---

## Value ISO20022.Catp008001.Acquirer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brnch|String||XmlElement()||
|+|AcqrgInstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.Action7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqToPrfrm|String||XmlElement()||
|+|MsgToPres|ISO20022.Catp008001.ActionMessage4||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgToPres))|

---

## Value ISO20022.Catp008001.ActionMessage4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgCnttSgntr|String||XmlElement()||
|+|Dvc|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Msg|String||XmlElement()||
|+|Frmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.ActionType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRCK|Int32||XmlEnum("""TRCK""")||
||PINR|Int32||XmlEnum("""PINR""")||
||PINL|Int32||XmlEnum("""PINL""")||
||RQST|Int32||XmlEnum("""RQST""")||
||CPNS|Int32||XmlEnum("""CPNS""")||
||DISP|Int32||XmlEnum("""DISP""")||
||CPTR|Int32||XmlEnum("""CPTR""")||
||BUSY|Int32||XmlEnum("""BUSY""")||
||LAMT|Int32||XmlEnum("""LAMT""")||
||HAMT|Int32||XmlEnum("""HAMT""")||
||FEES|Int32||XmlEnum("""FEES""")||
||DCCQ|Int32||XmlEnum("""DCCQ""")||

---

## Enum ISO20022.Catp008001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Catp008001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Catp008001.Algorithm13Code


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

## Enum ISO20022.Catp008001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Catp008001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Catp008001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Catp008001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp008001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp008001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp008001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp008001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp008001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp008001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp008001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp008001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp008001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Catp008001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Catp008001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Catp008001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Catp008001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catp008001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Catp008001.AuthenticationEntity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRML|Int32||XmlEnum("""TRML""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ICCD|Int32||XmlEnum("""ICCD""")||

---

## Enum ISO20022.Catp008001.AuthenticationMethod7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCNL|Int32||XmlEnum("""SCNL""")||
||SCRT|Int32||XmlEnum("""SCRT""")||
||PSWD|Int32||XmlEnum("""PSWD""")||
||NPIN|Int32||XmlEnum("""NPIN""")||
||FPIN|Int32||XmlEnum("""FPIN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MOBL|Int32||XmlEnum("""MOBL""")||
||BIOM|Int32||XmlEnum("""BIOM""")||
||TOKA|Int32||XmlEnum("""TOKA""")||

---

## Value ISO20022.Catp008001.AuthorisationResult20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FeeToAdd|global::System.Collections.Generic.List<ISO20022.Catp008001.ATMFeeComponent1>||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Catp008001.Action7>||XmlElement()||
|+|AuthstnCd|String||XmlElement()||
|+|RspnTrac|global::System.Collections.Generic.List<ISO20022.Catp008001.ResponseType8>||XmlElement()||
|+|AuthstnRspn|ISO20022.Catp008001.ResponseType12||XmlElement()||
|+|AuthstnNtty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FeeToAdd""",FeeToAdd),validElement(FeeToAdd),validList("""Actn""",Actn),validElement(Actn),validList("""RspnTrac""",RspnTrac),validElement(RspnTrac),validElement(AuthstnRspn))|

---

## Value ISO20022.Catp008001.AutomatedTellerMachine12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Eqpmnt|ISO20022.Catp008001.ATMEquipment1||XmlElement()||
|+|Cpblties|ISO20022.Catp008001.PointOfInteractionCapabilities10||XmlElement()||
|+|LctnCtgy|String||XmlElement()||
|+|Lctn|ISO20022.Catp008001.PostalAddress17||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Eqpmnt),validElement(Cpblties),validElement(Lctn),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp008001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Enum ISO20022.Catp008001.CardDataReading1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ECTL|Int32||XmlEnum("""ECTL""")||
||CTLS|Int32||XmlEnum("""CTLS""")||
||DFLE|Int32||XmlEnum("""DFLE""")||
||CICC|Int32||XmlEnum("""CICC""")||
||MGST|Int32||XmlEnum("""MGST""")||
||BRCD|Int32||XmlEnum("""BRCD""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||TAGC|Int32||XmlEnum("""TAGC""")||

---

## Enum ISO20022.Catp008001.CardDataReading4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTLS|Int32||XmlEnum("""CTLS""")||
||MGST|Int32||XmlEnum("""MGST""")||
||CICC|Int32||XmlEnum("""CICC""")||
||ECTL|Int32||XmlEnum("""ECTL""")||

---

## Enum ISO20022.Catp008001.CardholderVerificationCapability3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PCOD|Int32||XmlEnum("""PCOD""")||
||PKIS|Int32||XmlEnum("""PKIS""")||
||FBIG|Int32||XmlEnum("""FBIG""")||
||FBIO|Int32||XmlEnum("""FBIO""")||
||FDSG|Int32||XmlEnum("""FDSG""")||
||FEPN|Int32||XmlEnum("""FEPN""")||
||FCPN|Int32||XmlEnum("""FCPN""")||
||NPIN|Int32||XmlEnum("""NPIN""")||

---

## Value ISO20022.Catp008001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Catp008001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Catp008001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Catp008001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Catp008001.ContentInformationType15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Catp008001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Enum ISO20022.Catp008001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Value ISO20022.Catp008001.CurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp008001.DataSetCategory7Code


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

## Value ISO20022.Catp008001.DisplayCapabilities5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LineWidth|Decimal||XmlElement()||
|+|NbOfLines|Decimal||XmlElement()||
|+|AvlblFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Dstn|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Dstn""",Dstn))|

---

## Type ISO20022.Catp008001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMCmpltnAdvc|ISO20022.Catp008001.ATMCompletionAdviceV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMCmpltnAdvc))|

---

## Value ISO20022.Catp008001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Catp008001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Catp008001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Catp008001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Catp008001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catp008001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Catp008001.FailureReason9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSTR|Int32||XmlEnum("""RSTR""")||
||DCRT|Int32||XmlEnum("""DCRT""")||
||CQRT|Int32||XmlEnum("""CQRT""")||
||QFGC|Int32||XmlEnum("""QFGC""")||
||CFGC|Int32||XmlEnum("""CFGC""")||
||DFGC|Int32||XmlEnum("""DFGC""")||
||CQFG|Int32||XmlEnum("""CQFG""")||
||DCFG|Int32||XmlEnum("""DCFG""")||
||CHFG|Int32||XmlEnum("""CHFG""")||
||VLTE|Int32||XmlEnum("""VLTE""")||
||FMTE|Int32||XmlEnum("""FMTE""")||
||RJCT|Int32||XmlEnum("""RJCT""")||
||CUTO|Int32||XmlEnum("""CUTO""")||
||CDRT|Int32||XmlEnum("""CDRT""")||
||CSRV|Int32||XmlEnum("""CSRV""")||
||USND|Int32||XmlEnum("""USND""")||
||UCMP|Int32||XmlEnum("""UCMP""")||
||UCPT|Int32||XmlEnum("""UCPT""")||
||LATE|Int32||XmlEnum("""LATE""")||
||TIMO|Int32||XmlEnum("""TIMO""")||
||SFRD|Int32||XmlEnum("""SFRD""")||
||SECU|Int32||XmlEnum("""SECU""")||
||NDCL|Int32||XmlEnum("""NDCL""")||
||MALF|Int32||XmlEnum("""MALF""")||
||FILL|Int32||XmlEnum("""FILL""")||
||CDFG|Int32||XmlEnum("""CDFG""")||
||CUDC|Int32||XmlEnum("""CUDC""")||
||CUCL|Int32||XmlEnum("""CUCL""")||
||CDER|Int32||XmlEnum("""CDER""")||
||CDCL|Int32||XmlEnum("""CDCL""")||
||CDCP|Int32||XmlEnum("""CDCP""")||

---

## Value ISO20022.Catp008001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Catp008001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Catp008001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Catp008001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Catp008001.Header32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Catp008001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|Decimal||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Catp008001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Catp008001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Catp008001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Catp008001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catp008001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Catp008001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Catp008001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catp008001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Catp008001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Catp008001.MessageFunction11Code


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

## Enum ISO20022.Catp008001.OutputFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Enum ISO20022.Catp008001.OutputFormat2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||SREF|Int32||XmlEnum("""SREF""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Value ISO20022.Catp008001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Catp008001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Catp008001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.PartyType12Code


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

## Enum ISO20022.Catp008001.PartyType16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ATMG|Int32||XmlEnum("""ATMG""")||
||BKAT|Int32||XmlEnum("""BKAT""")||
||BKAF|Int32||XmlEnum("""BKAF""")||
||OTRM|Int32||XmlEnum("""OTRM""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Catp008001.PaymentCard37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElctrncPrsBal|ISO20022.Catp008001.CurrencyAndAmount||XmlElement()||
|+|CardCcyCd|String||XmlElement()||
|+|CardCtryCd|String||XmlElement()||
|+|PlainCardData|ISO20022.Catp008001.PlainCardData24||XmlElement()||
|+|PrtctdCardData|ISO20022.Catp008001.ContentInformationType10||XmlElement()||
|+|FllbckInd|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ElctrncPrsBal),validPattern("""CardCcyCd""",CardCcyCd,"""[a-zA-Z0-9]{3)"""),validElement(PlainCardData),validElement(PrtctdCardData))|

---

## Value ISO20022.Catp008001.PlainCardData24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Trck3|String||XmlElement()||
|+|Trck2|String||XmlElement()||
|+|Trck1|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""XpryDt""",XpryDt,"""([0-9]{4,4)-[0-9]{2,2)-[0-9]{2,2))\|([0-9]{2,2)-[0-9]{2,2))\|([0-9]{4,4)-[0-9]{2,2))"""),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3)"""),validPattern("""PAN""",PAN,"""[0-9]{8,28)"""))|

---

## Value ISO20022.Catp008001.PointOfInteractionCapabilities10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RctPrtg|String||XmlElement()||
|+|IntractvTxs|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MsgCpblties|global::System.Collections.Generic.List<ISO20022.Catp008001.DisplayCapabilities5>||XmlElement()||
|+|DpstdMdia|global::System.Collections.Generic.List<String>||XmlElement()||
|+|WdrwlMdia|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CardCaptrCpbl|String||XmlElement()||
|+|MxScrptLngth|Decimal||XmlElement()||
|+|ApprvlCdLngth|Decimal||XmlElement()||
|+|PINLngthCpblties|Decimal||XmlElement()||
|+|Authntcn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CardWrtData|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CardRdData|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MsgCpblties""",MsgCpblties),validElement(MsgCpblties))|

---

## Value ISO20022.Catp008001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Catp008001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Catp008001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catp008001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Catp008001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Catp008001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Catp008001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catp008001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Catp008001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Catp008001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.Response12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ASUP|Int32||XmlEnum("""ASUP""")||
||PART|Int32||XmlEnum("""PART""")||
||DECL|Int32||XmlEnum("""DECL""")||
||APPR|Int32||XmlEnum("""APPR""")||

---

## Value ISO20022.Catp008001.ResponseType12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.ResponseType8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
|+|Cdfctn|String||XmlElement()||
|+|RspndrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.ResultDetail5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FEEM|Int32||XmlEnum("""FEEM""")||
||ADCC|Int32||XmlEnum("""ADCC""")||
||SACT|Int32||XmlEnum("""SACT""")||
||AGFE|Int32||XmlEnum("""AGFE""")||
||AMMA|Int32||XmlEnum("""AMMA""")||
||SRVI|Int32||XmlEnum("""SRVI""")||
||MEDI|Int32||XmlEnum("""MEDI""")||
||CRDW|Int32||XmlEnum("""CRDW""")||
||NMBW|Int32||XmlEnum("""NMBW""")||
||AMTW|Int32||XmlEnum("""AMTW""")||
||VNDF|Int32||XmlEnum("""VNDF""")||
||VNDR|Int32||XmlEnum("""VNDR""")||
||SVSU|Int32||XmlEnum("""SVSU""")||
||CRDU|Int32||XmlEnum("""CRDU""")||
||CMKY|Int32||XmlEnum("""CMKY""")||
||UNBC|Int32||XmlEnum("""UNBC""")||
||UNBP|Int32||XmlEnum("""UNBP""")||
||UNBO|Int32||XmlEnum("""UNBO""")||
||ORGF|Int32||XmlEnum("""ORGF""")||
||TXND|Int32||XmlEnum("""TXND""")||
||TXNU|Int32||XmlEnum("""TXNU""")||
||TTLV|Int32||XmlEnum("""TTLV""")||
||ACTT|Int32||XmlEnum("""ACTT""")||
||TRMI|Int32||XmlEnum("""TRMI""")||
||SYSM|Int32||XmlEnum("""SYSM""")||
||SYSP|Int32||XmlEnum("""SYSP""")||
||FRDS|Int32||XmlEnum("""FRDS""")||
||CNTC|Int32||XmlEnum("""CNTC""")||
||SRCH|Int32||XmlEnum("""SRCH""")||
||CRDS|Int32||XmlEnum("""CRDS""")||
||SPCC|Int32||XmlEnum("""SPCC""")||
||SFWE|Int32||XmlEnum("""SFWE""")||
||SRVU|Int32||XmlEnum("""SRVU""")||
||SECV|Int32||XmlEnum("""SECV""")||
||CRDT|Int32||XmlEnum("""CRDT""")||
||RECD|Int32||XmlEnum("""RECD""")||
||QMAX|Int32||XmlEnum("""QMAX""")||
||PINE|Int32||XmlEnum("""PINE""")||
||PINX|Int32||XmlEnum("""PINX""")||
||PINS|Int32||XmlEnum("""PINS""")||
||PIND|Int32||XmlEnum("""PIND""")||
||PINC|Int32||XmlEnum("""PINC""")||
||SEQO|Int32||XmlEnum("""SEQO""")||
||BALO|Int32||XmlEnum("""BALO""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||TXNM|Int32||XmlEnum("""TXNM""")||
||NPRC|Int32||XmlEnum("""NPRC""")||
||ONLP|Int32||XmlEnum("""ONLP""")||
||OFFL|Int32||XmlEnum("""OFFL""")||
||NPRA|Int32||XmlEnum("""NPRA""")||
||PINA|Int32||XmlEnum("""PINA""")||
||LBLU|Int32||XmlEnum("""LBLU""")||
||CRDA|Int32||XmlEnum("""CRDA""")||
||PINN|Int32||XmlEnum("""PINN""")||
||ICCM|Int32||XmlEnum("""ICCM""")||
||MACK|Int32||XmlEnum("""MACK""")||
||MACR|Int32||XmlEnum("""MACR""")||
||CRDL|Int32||XmlEnum("""CRDL""")||
||LBLA|Int32||XmlEnum("""LBLA""")||
||KEYS|Int32||XmlEnum("""KEYS""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||ISST|Int32||XmlEnum("""ISST""")||
||ISSO|Int32||XmlEnum("""ISSO""")||
||ISSF|Int32||XmlEnum("""ISSF""")||
||ISSP|Int32||XmlEnum("""ISSP""")||
||DATI|Int32||XmlEnum("""DATI""")||
||TXNV|Int32||XmlEnum("""TXNV""")||
||TKID|Int32||XmlEnum("""TKID""")||
||SGNI|Int32||XmlEnum("""SGNI""")||
||TKKO|Int32||XmlEnum("""TKKO""")||
||PINV|Int32||XmlEnum("""PINV""")||
||AMTO|Int32||XmlEnum("""AMTO""")||
||CTFV|Int32||XmlEnum("""CTFV""")||
||CRDI|Int32||XmlEnum("""CRDI""")||
||CHDI|Int32||XmlEnum("""CHDI""")||
||BRHI|Int32||XmlEnum("""BRHI""")||
||ADDI|Int32||XmlEnum("""ADDI""")||
||AMTI|Int32||XmlEnum("""AMTI""")||
||ACPI|Int32||XmlEnum("""ACPI""")||
||FNDI|Int32||XmlEnum("""FNDI""")||
||TXNG|Int32||XmlEnum("""TXNG""")||
||FMTR|Int32||XmlEnum("""FMTR""")||
||FDCL|Int32||XmlEnum("""FDCL""")||
||CRDX|Int32||XmlEnum("""CRDX""")||
||NMBD|Int32||XmlEnum("""NMBD""")||
||AMTD|Int32||XmlEnum("""AMTD""")||
||TXNL|Int32||XmlEnum("""TXNL""")||
||FEES|Int32||XmlEnum("""FEES""")||
||DBER|Int32||XmlEnum("""DBER""")||
||CTVG|Int32||XmlEnum("""CTVG""")||
||ACTC|Int32||XmlEnum("""ACTC""")||
||CRDF|Int32||XmlEnum("""CRDF""")||
||CRDR|Int32||XmlEnum("""CRDR""")||
||BANK|Int32||XmlEnum("""BANK""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||AMTA|Int32||XmlEnum("""AMTA""")||
||AMLV|Int32||XmlEnum("""AMLV""")||
||ACQS|Int32||XmlEnum("""ACQS""")||
||ACTF|Int32||XmlEnum("""ACTF""")||

---

## Value ISO20022.Catp008001.TerminalHosting1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Catp008001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Enum ISO20022.Catp008001.TransactionEnvironment2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||

---

## Enum ISO20022.Catp008001.TransactionEnvironment3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||BRCH|Int32||XmlEnum("""BRCH""")||

---

## Value ISO20022.Catp008001.TransactionIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRef|String||XmlElement()||
|+|HstTxDtTm|DateTime||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.TransactionVerificationResult5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnTkn|String||XmlElement()||
|+|AddtlRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|VrfctnNtty|String||XmlElement()||
|+|Mtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp008001.UTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|Decimal||XmlElement()||
|+|UTMEstwrd|Decimal||XmlElement()||
|+|UTMZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp008001.UserInterface5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRDO|Int32||XmlEnum("""CRDO""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||CDSP|Int32||XmlEnum("""CDSP""")||

---

## Enum ISO20022.Catp008001.Verification1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ERRR|Int32||XmlEnum("""ERRR""")||
||SUCC|Int32||XmlEnum("""SUCC""")||
||PART|Int32||XmlEnum("""PART""")||
||NOVF|Int32||XmlEnum("""NOVF""")||
||MISS|Int32||XmlEnum("""MISS""")||
||FAIL|Int32||XmlEnum("""FAIL""")||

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

