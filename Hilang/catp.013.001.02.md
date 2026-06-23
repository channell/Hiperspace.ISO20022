# catp.013.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Catp013001.ATMAccountUsage1Code {
        SRCE = 
        DSTN = 
        BOTH = 
    }
    class ISO20022.Catp013001.ATMCommand4Code {
        RPTC = 
        SNDM = 
        DISC = 
        CCNT = 
        CFGT = 
        ASTS = 
        ABAL = 
    }
    class ISO20022.Catp013001.ATMCommand7 {
        + CmdParams  : ISO20022.Catp013001.ATMCommandParameters1Choice
        + CmdId  : ISO20022.Catp013001.ATMCommandIdentification1
        + DtTm  : DateTime
        + Urgcy  : String
        + Tp  : String
    }
    ISO20022.Catp013001.ATMCommand7 *-- ISO20022.Catp013001.ATMCommandParameters1Choice
    ISO20022.Catp013001.ATMCommand7 *-- ISO20022.Catp013001.ATMCommandIdentification1
    class ISO20022.Catp013001.ATMCommandIdentification1 {
        + Prcr  : String
        + Ref  : String
        + Orgn  : String
    }
    class ISO20022.Catp013001.ATMCommandParameters1Choice {
        + ReqrdCfgtnParam  : ISO20022.Catp013001.ATMConfigurationParameter1
        + XpctdMsgFctn  : String
        + ATMReqrdGblSts  : String
    }
    ISO20022.Catp013001.ATMCommandParameters1Choice *-- ISO20022.Catp013001.ATMConfigurationParameter1
    class ISO20022.Catp013001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Catp013001.ATMContext11 {
        + Svc  : ISO20022.Catp013001.ATMService12
        + SsnRef  : String
    }
    ISO20022.Catp013001.ATMContext11 *-- ISO20022.Catp013001.ATMService12
    class ISO20022.Catp013001.ATMCustomer9 {
        + PrefrdLang  : String
        + AuthntcnRslt  : global::System.Collections.Generic.List~ISO20022.Catp013001.TransactionVerificationResult5~
        + Prfl  : ISO20022.Catp013001.ATMCustomerProfile2
    }
    ISO20022.Catp013001.ATMCustomer9 *-- ISO20022.Catp013001.TransactionVerificationResult5
    ISO20022.Catp013001.ATMCustomer9 *-- ISO20022.Catp013001.ATMCustomerProfile2
    class ISO20022.Catp013001.ATMCustomerProfile2 {
        + CstmrId  : String
        + PrflRef  : String
    }
    class ISO20022.Catp013001.ATMDepositComponent1 {
        + DpstdMdia  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMDepositedMedia4~
        + DtldReqdAmt  : global::System.Collections.Generic.List~ISO20022.Catp013001.DetailedAmount16~
        + PrtctdAcctData  : global::System.Collections.Generic.List~ISO20022.Catp013001.ContentInformationType10~
        + AcctData  : global::System.Collections.Generic.List~ISO20022.Catp013001.CardAccount21~
        + SubDpstId  : String
    }
    ISO20022.Catp013001.ATMDepositComponent1 *-- ISO20022.Catp013001.ATMDepositedMedia4
    ISO20022.Catp013001.ATMDepositComponent1 *-- ISO20022.Catp013001.DetailedAmount16
    ISO20022.Catp013001.ATMDepositComponent1 *-- ISO20022.Catp013001.ContentInformationType10
    ISO20022.Catp013001.ATMDepositComponent1 *-- ISO20022.Catp013001.CardAccount21
    class ISO20022.Catp013001.ATMDepositResponse2 {
        + Tx  : ISO20022.Catp013001.ATMTransaction44
        + Cntxt  : ISO20022.Catp013001.ATMContext11
        + Envt  : ISO20022.Catp013001.ATMEnvironment21
    }
    ISO20022.Catp013001.ATMDepositResponse2 *-- ISO20022.Catp013001.ATMTransaction44
    ISO20022.Catp013001.ATMDepositResponse2 *-- ISO20022.Catp013001.ATMContext11
    ISO20022.Catp013001.ATMDepositResponse2 *-- ISO20022.Catp013001.ATMEnvironment21
    class ISO20022.Catp013001.ATMDepositResponseV02 {
        # SctyTrlr  : ISO20022.Catp013001.ContentInformationType15
        # ATMDpstRspn  : ISO20022.Catp013001.ATMDepositResponse2
        # PrtctdATMDpstRspn  : ISO20022.Catp013001.ContentInformationType10
        # Hdr  : ISO20022.Catp013001.Header31
    }
    ISO20022.Catp013001.ATMDepositResponseV02 *-- ISO20022.Catp013001.ContentInformationType15
    ISO20022.Catp013001.ATMDepositResponseV02 *-- ISO20022.Catp013001.ATMDepositResponse2
    ISO20022.Catp013001.ATMDepositResponseV02 *-- ISO20022.Catp013001.ContentInformationType10
    ISO20022.Catp013001.ATMDepositResponseV02 *-- ISO20022.Catp013001.Header31
    class ISO20022.Catp013001.ATMDepositedMedia4 {
        + MdiaItm  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMDepositedMediaItem1~
        + MdiaCtgy  : String
        + MdiaTp  : String
        + AcctSeqNb  : Decimal
    }
    ISO20022.Catp013001.ATMDepositedMedia4 *-- ISO20022.Catp013001.ATMDepositedMediaItem1
    class ISO20022.Catp013001.ATMDepositedMediaItem1 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Catp013001.GenericInformation1~
        + Ref  : String
        + RjctdRsn  : String
        + MdiaSts  : String
        + CnfdncLvl  : Decimal
        + ScnndVal  : Decimal
        + CdLine  : String
        + CdLineFrmt  : String
        + Ccy  : String
        + UnitVal  : Decimal
        + Cnt  : Decimal
        + MdiaId  : String
    }
    ISO20022.Catp013001.ATMDepositedMediaItem1 *-- ISO20022.Catp013001.GenericInformation1
    class ISO20022.Catp013001.ATMDevice1Code {
        RWDR = 
        RPRN = 
        JPRN = 
        JRNL = 
        DPRN = 
        CDIS = 
    }
    class ISO20022.Catp013001.ATMEnvironment21 {
        + PlainCardData  : ISO20022.Catp013001.PlainCardData24
        + PrtctdCardData  : ISO20022.Catp013001.ContentInformationType10
        + Cstmr  : ISO20022.Catp013001.ATMCustomer9
        + ATM  : ISO20022.Catp013001.AutomatedTellerMachine2
        + HstgNtty  : ISO20022.Catp013001.TerminalHosting1
        + ATMMgr  : ISO20022.Catp013001.Acquirer8
        + Acqrr  : ISO20022.Catp013001.Acquirer7
    }
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.PlainCardData24
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.ContentInformationType10
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.ATMCustomer9
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.AutomatedTellerMachine2
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.TerminalHosting1
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.Acquirer8
    ISO20022.Catp013001.ATMEnvironment21 *-- ISO20022.Catp013001.Acquirer7
    class ISO20022.Catp013001.ATMFeeComponent1 {
        + FeeLabl  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp013001.ATMMediaStatus1Code {
        REJT = 
        ACPT = 
    }
    class ISO20022.Catp013001.ATMMediaType3Code {
        UNRG = 
        UNFT = 
        SPCT = 
        FITU = 
        FITN = 
        CNTR = 
    }
    class ISO20022.Catp013001.ATMMediaType4Code {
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
    class ISO20022.Catp013001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Catp013001.ATMService12 {
        + MultiAcct  : String
        + CshBck  : String
        + SvcVarntId  : global::System.Collections.Generic.List~String~
        + SvcTp  : String
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + SvcRef  : String
    }
    class ISO20022.Catp013001.ATMService18 {
        + Labl  : String
        + Id  : String
    }
    class ISO20022.Catp013001.ATMService29 {
        + Lmts  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMTransactionAmounts6~
        + SvcVarnt  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMService18~
        + SvcTp  : String
    }
    ISO20022.Catp013001.ATMService29 *-- ISO20022.Catp013001.ATMTransactionAmounts6
    ISO20022.Catp013001.ATMService29 *-- ISO20022.Catp013001.ATMService18
    class ISO20022.Catp013001.ATMServiceType13Code {
        TRFP = 
        DPSV = 
        SPRV = 
        PINU = 
        PINR = 
        DPSN = 
        MCHG = 
        TRFI = 
        TRFC = 
        CHSN = 
        PATH = 
        PRFL = 
        STDR = 
        PINC = 
        BLCQ = 
        ASTS = 
    }
    class ISO20022.Catp013001.ATMServiceType6Code {
        DPSV = 
        DPSN = 
        MCHG = 
    }
    class ISO20022.Catp013001.ATMStatus1Code {
        OUTS = 
        INSV = 
    }
    class ISO20022.Catp013001.ATMTransaction44 {
        + DpstdMdia  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMDepositedMedia4~
        + AcctInf  : global::System.Collections.Generic.List~ISO20022.Catp013001.CardAccount18~
        + Cmd  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMCommand7~
        + ICCRltdData  : String
        + AuthstnRslt  : ISO20022.Catp013001.AuthorisationResult20
        + AddtlChrg  : global::System.Collections.Generic.List~ISO20022.Catp013001.DetailedAmount13~
        + SubDpst  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMDepositComponent1~
        + TtlReqdAmt  : global::System.Collections.Generic.List~Decimal~
        + TtlAuthrsdAmt  : global::System.Collections.Generic.List~ISO20022.Catp013001.AmountAndCurrency1~
        + CmpltnReqrd  : String
        + RcncltnId  : String
        + TxId  : ISO20022.Catp013001.TransactionIdentifier3
    }
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.ATMDepositedMedia4
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.CardAccount18
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.ATMCommand7
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.AuthorisationResult20
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.DetailedAmount13
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.ATMDepositComponent1
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.AmountAndCurrency1
    ISO20022.Catp013001.ATMTransaction44 *-- ISO20022.Catp013001.TransactionIdentifier3
    class ISO20022.Catp013001.ATMTransactionAmounts10 {
        + DispFlg  : String
        + MaxNb  : Decimal
        + MinNb  : Decimal
        + Ccy  : String
        + MdiaTp  : String
    }
    class ISO20022.Catp013001.ATMTransactionAmounts11 {
        + DpstLmts  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMTransactionAmounts10~
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMTransactionAmounts7~
        + MinPssblAmt  : Decimal
        + MaxPssblAmt  : Decimal
        + Ccy  : String
    }
    ISO20022.Catp013001.ATMTransactionAmounts11 *-- ISO20022.Catp013001.ATMTransactionAmounts10
    ISO20022.Catp013001.ATMTransactionAmounts11 *-- ISO20022.Catp013001.ATMTransactionAmounts7
    class ISO20022.Catp013001.ATMTransactionAmounts6 {
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMTransactionAmounts7~
        + MinPssblAmt  : Decimal
        + MaxPssblAmt  : Decimal
        + Ccy  : String
    }
    ISO20022.Catp013001.ATMTransactionAmounts6 *-- ISO20022.Catp013001.ATMTransactionAmounts7
    class ISO20022.Catp013001.ATMTransactionAmounts7 {
        + Labl  : String
        + Ccy  : String
        + Amt  : Decimal
        + Tp  : String
    }
    class ISO20022.Catp013001.AccountChoiceMethod1Code {
        TPSL = 
        NOSL = 
        IMPL = 
        IMAC = 
        ENTR = 
        ACSL = 
    }
    class ISO20022.Catp013001.AccountIdentification80Choice {
        + Email  : String
        + MSISDN  : String
        + DmstAcct  : ISO20022.Catp013001.SimpleIdentificationInformation4
        + UPIC  : String
        + BBAN  : String
        + IBAN  : String
    }
    ISO20022.Catp013001.AccountIdentification80Choice *-- ISO20022.Catp013001.SimpleIdentificationInformation4
    class ISO20022.Catp013001.Acquirer7 {
        + Brnch  : String
        + AcqrgInstn  : String
    }
    class ISO20022.Catp013001.Acquirer8 {
        + ApplVrsn  : String
        + Id  : String
    }
    class ISO20022.Catp013001.Action7 {
        + ReqToPrfrm  : String
        + MsgToPres  : ISO20022.Catp013001.ActionMessage4
        + ActnTp  : String
    }
    ISO20022.Catp013001.Action7 *-- ISO20022.Catp013001.ActionMessage4
    class ISO20022.Catp013001.ActionMessage4 {
        + MsgCnttSgntr  : String
        + Dvc  : String
        + Ref  : String
        + Msg  : String
        + Frmt  : String
    }
    class ISO20022.Catp013001.ActionType6Code {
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
    class ISO20022.Catp013001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Catp013001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Catp013001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Catp013001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Catp013001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Catp013001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Catp013001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Catp013001.AlgorithmIdentification11 {
        + Param  : ISO20022.Catp013001.Parameter4
        + Algo  : String
    }
    ISO20022.Catp013001.AlgorithmIdentification11 *-- ISO20022.Catp013001.Parameter4
    class ISO20022.Catp013001.AlgorithmIdentification12 {
        + Param  : ISO20022.Catp013001.Parameter5
        + Algo  : String
    }
    ISO20022.Catp013001.AlgorithmIdentification12 *-- ISO20022.Catp013001.Parameter5
    class ISO20022.Catp013001.AlgorithmIdentification13 {
        + Param  : ISO20022.Catp013001.Parameter6
        + Algo  : String
    }
    ISO20022.Catp013001.AlgorithmIdentification13 *-- ISO20022.Catp013001.Parameter6
    class ISO20022.Catp013001.AlgorithmIdentification14 {
        + Param  : ISO20022.Catp013001.Parameter6
        + Algo  : String
    }
    ISO20022.Catp013001.AlgorithmIdentification14 *-- ISO20022.Catp013001.Parameter6
    class ISO20022.Catp013001.AlgorithmIdentification15 {
        + Param  : ISO20022.Catp013001.Parameter7
        + Algo  : String
    }
    ISO20022.Catp013001.AlgorithmIdentification15 *-- ISO20022.Catp013001.Parameter7
    class ISO20022.Catp013001.AmountAndCurrency1 {
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp013001.AmountAndDirection111 {
        + Labl  : String
        + Dt  : DateTime
        + Sgn  : String
        + Amt  : ISO20022.Catp013001.CurrencyAndAmount
    }
    ISO20022.Catp013001.AmountAndDirection111 *-- ISO20022.Catp013001.CurrencyAndAmount
    class ISO20022.Catp013001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Catp013001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Catp013001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Catp013001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catp013001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catp013001.AuthenticatedData4 *-- ISO20022.Catp013001.EncapsulatedContent3
    ISO20022.Catp013001.AuthenticatedData4 *-- ISO20022.Catp013001.AlgorithmIdentification15
    ISO20022.Catp013001.AuthenticatedData4 *-- ISO20022.Catp013001.Recipient4Choice
    class ISO20022.Catp013001.AuthenticationEntity2Code {
        TRML = 
        ISSR = 
        ACQR = 
        MERC = 
        AGNT = 
        ICCD = 
    }
    class ISO20022.Catp013001.AuthenticationMethod7Code {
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
    class ISO20022.Catp013001.AuthorisationResult20 {
        + FeeToAdd  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMFeeComponent1~
        + Actn  : global::System.Collections.Generic.List~ISO20022.Catp013001.Action7~
        + AuthstnCd  : String
        + RspnTrac  : global::System.Collections.Generic.List~ISO20022.Catp013001.ResponseType8~
        + AuthstnRspn  : ISO20022.Catp013001.ResponseType12
        + AuthstnNtty  : String
    }
    ISO20022.Catp013001.AuthorisationResult20 *-- ISO20022.Catp013001.ATMFeeComponent1
    ISO20022.Catp013001.AuthorisationResult20 *-- ISO20022.Catp013001.Action7
    ISO20022.Catp013001.AuthorisationResult20 *-- ISO20022.Catp013001.ResponseType8
    ISO20022.Catp013001.AuthorisationResult20 *-- ISO20022.Catp013001.ResponseType12
    class ISO20022.Catp013001.AutomatedTellerMachine2 {
        + Lctn  : ISO20022.Catp013001.PostalAddress17
        + BaseCcy  : String
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Catp013001.AutomatedTellerMachine2 *-- ISO20022.Catp013001.PostalAddress17
    class ISO20022.Catp013001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Catp013001.CardAccount18 {
        + AllwdSvc  : global::System.Collections.Generic.List~ISO20022.Catp013001.ATMService29~
        + DfltAcctInd  : String
        + BalDispFlg  : String
        + Bal  : global::System.Collections.Generic.List~ISO20022.Catp013001.AmountAndDirection111~
        + Svcr  : ISO20022.Catp013001.PartyIdentification177Choice
        + CdtRef  : String
        + AcctIdr  : ISO20022.Catp013001.AccountIdentification80Choice
        + Ccy  : String
        + AcctUsgCd  : String
        + AcctNm  : String
        + AcctTp  : String
    }
    ISO20022.Catp013001.CardAccount18 *-- ISO20022.Catp013001.ATMService29
    ISO20022.Catp013001.CardAccount18 *-- ISO20022.Catp013001.AmountAndDirection111
    ISO20022.Catp013001.CardAccount18 *-- ISO20022.Catp013001.PartyIdentification177Choice
    ISO20022.Catp013001.CardAccount18 *-- ISO20022.Catp013001.AccountIdentification80Choice
    class ISO20022.Catp013001.CardAccount21 {
        + Lmts  : ISO20022.Catp013001.ATMTransactionAmounts11
        + DfltAcctInd  : String
        + BalDispFlg  : String
        + Bal  : ISO20022.Catp013001.AmountAndDirection111
        + Svcr  : ISO20022.Catp013001.PartyIdentification177Choice
        + CdtRef  : String
        + AcctIdr  : ISO20022.Catp013001.AccountIdentification80Choice
        + Ccy  : String
        + AcctOwnr  : ISO20022.Catp013001.NameAndAddress3
        + AcctNm  : String
        + SelctdAcctTp  : String
        + SelctnMtd  : String
        + AcctSeqNb  : Decimal
    }
    ISO20022.Catp013001.CardAccount21 *-- ISO20022.Catp013001.ATMTransactionAmounts11
    ISO20022.Catp013001.CardAccount21 *-- ISO20022.Catp013001.AmountAndDirection111
    ISO20022.Catp013001.CardAccount21 *-- ISO20022.Catp013001.PartyIdentification177Choice
    ISO20022.Catp013001.CardAccount21 *-- ISO20022.Catp013001.AccountIdentification80Choice
    ISO20022.Catp013001.CardAccount21 *-- ISO20022.Catp013001.NameAndAddress3
    class ISO20022.Catp013001.CardAccountType3Code {
        FLTC = 
        PRPD = 
        UVRL = 
        STBD = 
        SVNG = 
        RVLV = 
        RTRM = 
        MTGL = 
        MNMC = 
        MNMK = 
        MBNW = 
        LCDT = 
        INVS = 
        ISTL = 
        HEQL = 
        EPRS = 
        DFLT = 
        CDBT = 
        CURR = 
        CRDT = 
        CHCK = 
        CTDP = 
    }
    class ISO20022.Catp013001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Catp013001.RelativeDistinguishedName1~
    }
    ISO20022.Catp013001.CertificateIssuer1 *-- ISO20022.Catp013001.RelativeDistinguishedName1
    class ISO20022.Catp013001.CheckCodeLine1Code {
        OCRF = 
        OCRB = 
        OCRA = 
        E13B = 
        CMC7 = 
    }
    class ISO20022.Catp013001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Catp013001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Catp013001.ContentInformationType10 *-- ISO20022.Catp013001.EnvelopedData4
    class ISO20022.Catp013001.ContentInformationType15 {
        + AuthntcdData  : ISO20022.Catp013001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Catp013001.ContentInformationType15 *-- ISO20022.Catp013001.AuthenticatedData4
    class ISO20022.Catp013001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Catp013001.CurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Catp013001.DataSetCategory7Code {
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
    class ISO20022.Catp013001.DetailedAmount13 {
        + Labl  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp013001.DetailedAmount16 {
        + Dontn  : global::System.Collections.Generic.List~ISO20022.Catp013001.DetailedAmount13~
        + Fees  : global::System.Collections.Generic.List~ISO20022.Catp013001.DetailedAmount13~
        + CshBckAmt  : Decimal
        + Ccy  : String
        + AmtToDpst  : Decimal
        + AcctSeqNb  : Decimal
    }
    ISO20022.Catp013001.DetailedAmount16 *-- ISO20022.Catp013001.DetailedAmount13
    ISO20022.Catp013001.DetailedAmount16 *-- ISO20022.Catp013001.DetailedAmount13
    class ISO20022.Catp013001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Catp013001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Catp013001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Catp013001.EncryptedContent3 *-- ISO20022.Catp013001.AlgorithmIdentification14
    class ISO20022.Catp013001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Catp013001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Catp013001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catp013001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catp013001.EnvelopedData4 *-- ISO20022.Catp013001.EncryptedContent3
    ISO20022.Catp013001.EnvelopedData4 *-- ISO20022.Catp013001.Recipient4Choice
    class ISO20022.Catp013001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Catp013001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catp013001.GenericInformation1 {
        + Val  : String
        + Nm  : String
    }
    class ISO20022.Catp013001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Catp013001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Catp013001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Catp013001.GeographicCoordinates1
    }
    ISO20022.Catp013001.GeographicLocation1Choice *-- ISO20022.Catp013001.UTMCoordinates1
    ISO20022.Catp013001.GeographicLocation1Choice *-- ISO20022.Catp013001.GeographicCoordinates1
    class ISO20022.Catp013001.Header31 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Catp013001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Catp013001.ATMMessageFunction2
    }
    ISO20022.Catp013001.Header31 *-- ISO20022.Catp013001.Traceability4
    ISO20022.Catp013001.Header31 *-- ISO20022.Catp013001.ATMMessageFunction2
    class ISO20022.Catp013001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Catp013001.CertificateIssuer1
    }
    ISO20022.Catp013001.IssuerAndSerialNumber1 *-- ISO20022.Catp013001.CertificateIssuer1
    class ISO20022.Catp013001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catp013001.AlgorithmIdentification13
        + KEKId  : ISO20022.Catp013001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Catp013001.KEK4 *-- ISO20022.Catp013001.AlgorithmIdentification13
    ISO20022.Catp013001.KEK4 *-- ISO20022.Catp013001.KEKIdentifier2
    class ISO20022.Catp013001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Catp013001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catp013001.AlgorithmIdentification11
        + RcptId  : ISO20022.Catp013001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Catp013001.KeyTransport4 *-- ISO20022.Catp013001.AlgorithmIdentification11
    ISO20022.Catp013001.KeyTransport4 *-- ISO20022.Catp013001.Recipient5Choice
    class ISO20022.Catp013001.MessageFunction11Code {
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
    class ISO20022.Catp013001.MessageFunction8Code {
        SSTS = 
        KEYQ = 
        INQC = 
        DSEC = 
        GSTS = 
        BALN = 
    }
    class ISO20022.Catp013001.NameAndAddress3 {
        + Adr  : ISO20022.Catp013001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Catp013001.NameAndAddress3 *-- ISO20022.Catp013001.PostalAddress1
    class ISO20022.Catp013001.OutputFormat2Code {
        HTML = 
        TEXT = 
        SREF = 
        MREF = 
    }
    class ISO20022.Catp013001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Catp013001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Catp013001.Parameter4 *-- ISO20022.Catp013001.AlgorithmIdentification12
    class ISO20022.Catp013001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Catp013001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Catp013001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Catp013001.PartyIdentification177Choice {
        + PrtryId  : ISO20022.Catp013001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Catp013001.PartyIdentification177Choice *-- ISO20022.Catp013001.GenericIdentification1
    class ISO20022.Catp013001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Catp013001.PartyType16Code {
        ATMG = 
        BKAT = 
        BKAF = 
        OTRM = 
        ITAG = 
        DLIS = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Catp013001.PlainCardData24 {
        + Trck3  : String
        + Trck2  : String
        + Trck1  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PAN  : String
    }
    class ISO20022.Catp013001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Catp013001.PostalAddress17 {
        + GLctn  : ISO20022.Catp013001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catp013001.PostalAddress17 *-- ISO20022.Catp013001.GeographicLocation1Choice
    class ISO20022.Catp013001.Recipient4Choice {
        + KeyIdr  : ISO20022.Catp013001.KEKIdentifier2
        + KEK  : ISO20022.Catp013001.KEK4
        + KeyTrnsprt  : ISO20022.Catp013001.KeyTransport4
    }
    ISO20022.Catp013001.Recipient4Choice *-- ISO20022.Catp013001.KEKIdentifier2
    ISO20022.Catp013001.Recipient4Choice *-- ISO20022.Catp013001.KEK4
    ISO20022.Catp013001.Recipient4Choice *-- ISO20022.Catp013001.KeyTransport4
    class ISO20022.Catp013001.Recipient5Choice {
        + KeyIdr  : ISO20022.Catp013001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Catp013001.IssuerAndSerialNumber1
    }
    ISO20022.Catp013001.Recipient5Choice *-- ISO20022.Catp013001.KEKIdentifier2
    ISO20022.Catp013001.Recipient5Choice *-- ISO20022.Catp013001.IssuerAndSerialNumber1
    class ISO20022.Catp013001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Catp013001.Response12Code {
        ASUP = 
        PART = 
        DECL = 
        APPR = 
    }
    class ISO20022.Catp013001.ResponseType12 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
    }
    class ISO20022.Catp013001.ResponseType8 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
        + Cdfctn  : String
        + RspndrId  : String
    }
    class ISO20022.Catp013001.ResultDetail5Code {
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
    class ISO20022.Catp013001.SimpleIdentificationInformation4 {
        + Id  : String
    }
    class ISO20022.Catp013001.TMSContactLevel2Code {
        ENCS = 
        DTIM = 
        CRIT = 
        ASAP = 
    }
    class ISO20022.Catp013001.TerminalHosting1 {
        + Id  : String
        + Ctgy  : String
    }
    class ISO20022.Catp013001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Catp013001.GenericIdentification77
    }
    ISO20022.Catp013001.Traceability4 *-- ISO20022.Catp013001.GenericIdentification77
    class ISO20022.Catp013001.TransactionEnvironment3Code {
        OTHR = 
        MERC = 
        BRCH = 
    }
    class ISO20022.Catp013001.TransactionIdentifier3 {
        + TxRef  : String
        + HstTxDtTm  : DateTime
        + TxDtTm  : DateTime
    }
    class ISO20022.Catp013001.TransactionVerificationResult5 {
        + AuthntcnTkn  : String
        + AddtlRslt  : String
        + Rslt  : String
        + VrfctnNtty  : String
        + Mtd  : String
    }
    class ISO20022.Catp013001.UTMCoordinates1 {
        + UTMNrthwrd  : Decimal
        + UTMEstwrd  : Decimal
        + UTMZone  : String
    }
    class ISO20022.Catp013001.Verification1Code {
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

## Enum ISO20022.Catp013001.ATMAccountUsage1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SRCE|Int32||XmlEnum("""SRCE""")||
||DSTN|Int32||XmlEnum("""DSTN""")||
||BOTH|Int32||XmlEnum("""BOTH""")||

---

## Enum ISO20022.Catp013001.ATMCommand4Code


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

## Value ISO20022.Catp013001.ATMCommand7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmdParams|ISO20022.Catp013001.ATMCommandParameters1Choice||XmlElement()||
|+|CmdId|ISO20022.Catp013001.ATMCommandIdentification1||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Urgcy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmdParams),validElement(CmdId))|

---

## Value ISO20022.Catp013001.ATMCommandIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcr|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Orgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ATMCommandParameters1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqrdCfgtnParam|ISO20022.Catp013001.ATMConfigurationParameter1||XmlElement()||
|+|XpctdMsgFctn|String||XmlElement()||
|+|ATMReqrdGblSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqrdCfgtnParam),validChoice(ReqrdCfgtnParam,XpctdMsgFctn,ATMReqrdGblSts))|

---

## Value ISO20022.Catp013001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ATMContext11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Svc|ISO20022.Catp013001.ATMService12||XmlElement()||
|+|SsnRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Svc))|

---

## Value ISO20022.Catp013001.ATMCustomer9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdLang|String||XmlElement()||
|+|AuthntcnRslt|global::System.Collections.Generic.List<ISO20022.Catp013001.TransactionVerificationResult5>||XmlElement()||
|+|Prfl|ISO20022.Catp013001.ATMCustomerProfile2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AuthntcnRslt""",AuthntcnRslt),validElement(AuthntcnRslt),validElement(Prfl))|

---

## Value ISO20022.Catp013001.ATMCustomerProfile2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrId|String||XmlElement()||
|+|PrflRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ATMDepositComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DpstdMdia|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMDepositedMedia4>||XmlElement()||
|+|DtldReqdAmt|global::System.Collections.Generic.List<ISO20022.Catp013001.DetailedAmount16>||XmlElement()||
|+|PrtctdAcctData|global::System.Collections.Generic.List<ISO20022.Catp013001.ContentInformationType10>||XmlElement()||
|+|AcctData|global::System.Collections.Generic.List<ISO20022.Catp013001.CardAccount21>||XmlElement()||
|+|SubDpstId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DpstdMdia""",DpstdMdia),validElement(DpstdMdia),validList("""DtldReqdAmt""",DtldReqdAmt),validElement(DtldReqdAmt),validList("""PrtctdAcctData""",PrtctdAcctData),validElement(PrtctdAcctData),validList("""AcctData""",AcctData),validElement(AcctData))|

---

## Value ISO20022.Catp013001.ATMDepositResponse2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tx|ISO20022.Catp013001.ATMTransaction44||XmlElement()||
|+|Cntxt|ISO20022.Catp013001.ATMContext11||XmlElement()||
|+|Envt|ISO20022.Catp013001.ATMEnvironment21||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tx),validElement(Cntxt),validElement(Envt))|

---

## Entity ISO20022.Catp013001.ATMDepositResponseV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catp013001.ContentInformationType15||XmlElement()||
|#|ATMDpstRspn|ISO20022.Catp013001.ATMDepositResponse2||XmlElement()||
|#|PrtctdATMDpstRspn|ISO20022.Catp013001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Catp013001.Header31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMDpstRspn),validElement(PrtctdATMDpstRspn),validElement(Hdr))|

---

## Value ISO20022.Catp013001.ATMDepositedMedia4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MdiaItm|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMDepositedMediaItem1>||XmlElement()||
|+|MdiaCtgy|String||XmlElement()||
|+|MdiaTp|String||XmlElement()||
|+|AcctSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""MdiaItm""",MdiaItm),validList("""MdiaItm""",MdiaItm),validElement(MdiaItm))|

---

## Value ISO20022.Catp013001.ATMDepositedMediaItem1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Catp013001.GenericInformation1>||XmlElement()||
|+|Ref|String||XmlElement()||
|+|RjctdRsn|String||XmlElement()||
|+|MdiaSts|String||XmlElement()||
|+|CnfdncLvl|Decimal||XmlElement()||
|+|ScnndVal|Decimal||XmlElement()||
|+|CdLine|String||XmlElement()||
|+|CdLineFrmt|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|UnitVal|Decimal||XmlElement()||
|+|Cnt|Decimal||XmlElement()||
|+|MdiaId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp013001.ATMDevice1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RWDR|Int32||XmlEnum("""RWDR""")||
||RPRN|Int32||XmlEnum("""RPRN""")||
||JPRN|Int32||XmlEnum("""JPRN""")||
||JRNL|Int32||XmlEnum("""JRNL""")||
||DPRN|Int32||XmlEnum("""DPRN""")||
||CDIS|Int32||XmlEnum("""CDIS""")||

---

## Value ISO20022.Catp013001.ATMEnvironment21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PlainCardData|ISO20022.Catp013001.PlainCardData24||XmlElement()||
|+|PrtctdCardData|ISO20022.Catp013001.ContentInformationType10||XmlElement()||
|+|Cstmr|ISO20022.Catp013001.ATMCustomer9||XmlElement()||
|+|ATM|ISO20022.Catp013001.AutomatedTellerMachine2||XmlElement()||
|+|HstgNtty|ISO20022.Catp013001.TerminalHosting1||XmlElement()||
|+|ATMMgr|ISO20022.Catp013001.Acquirer8||XmlElement()||
|+|Acqrr|ISO20022.Catp013001.Acquirer7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PlainCardData),validElement(PrtctdCardData),validElement(Cstmr),validElement(ATM),validElement(HstgNtty),validElement(ATMMgr),validElement(Acqrr))|

---

## Value ISO20022.Catp013001.ATMFeeComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FeeLabl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp013001.ATMMediaStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REJT|Int32||XmlEnum("""REJT""")||
||ACPT|Int32||XmlEnum("""ACPT""")||

---

## Enum ISO20022.Catp013001.ATMMediaType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNRG|Int32||XmlEnum("""UNRG""")||
||UNFT|Int32||XmlEnum("""UNFT""")||
||SPCT|Int32||XmlEnum("""SPCT""")||
||FITU|Int32||XmlEnum("""FITU""")||
||FITN|Int32||XmlEnum("""FITN""")||
||CNTR|Int32||XmlEnum("""CNTR""")||

---

## Enum ISO20022.Catp013001.ATMMediaType4Code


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

## Value ISO20022.Catp013001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ATMService12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MultiAcct|String||XmlElement()||
|+|CshBck|String||XmlElement()||
|+|SvcVarntId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvcTp|String||XmlElement()||
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|SvcRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ATMService18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ATMService29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lmts|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMTransactionAmounts6>||XmlElement()||
|+|SvcVarnt|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMService18>||XmlElement()||
|+|SvcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Lmts""",Lmts),validElement(Lmts),validList("""SvcVarnt""",SvcVarnt),validElement(SvcVarnt))|

---

## Enum ISO20022.Catp013001.ATMServiceType13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRFP|Int32||XmlEnum("""TRFP""")||
||DPSV|Int32||XmlEnum("""DPSV""")||
||SPRV|Int32||XmlEnum("""SPRV""")||
||PINU|Int32||XmlEnum("""PINU""")||
||PINR|Int32||XmlEnum("""PINR""")||
||DPSN|Int32||XmlEnum("""DPSN""")||
||MCHG|Int32||XmlEnum("""MCHG""")||
||TRFI|Int32||XmlEnum("""TRFI""")||
||TRFC|Int32||XmlEnum("""TRFC""")||
||CHSN|Int32||XmlEnum("""CHSN""")||
||PATH|Int32||XmlEnum("""PATH""")||
||PRFL|Int32||XmlEnum("""PRFL""")||
||STDR|Int32||XmlEnum("""STDR""")||
||PINC|Int32||XmlEnum("""PINC""")||
||BLCQ|Int32||XmlEnum("""BLCQ""")||
||ASTS|Int32||XmlEnum("""ASTS""")||

---

## Enum ISO20022.Catp013001.ATMServiceType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DPSV|Int32||XmlEnum("""DPSV""")||
||DPSN|Int32||XmlEnum("""DPSN""")||
||MCHG|Int32||XmlEnum("""MCHG""")||

---

## Enum ISO20022.Catp013001.ATMStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OUTS|Int32||XmlEnum("""OUTS""")||
||INSV|Int32||XmlEnum("""INSV""")||

---

## Value ISO20022.Catp013001.ATMTransaction44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DpstdMdia|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMDepositedMedia4>||XmlElement()||
|+|AcctInf|global::System.Collections.Generic.List<ISO20022.Catp013001.CardAccount18>||XmlElement()||
|+|Cmd|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMCommand7>||XmlElement()||
|+|ICCRltdData|String||XmlElement()||
|+|AuthstnRslt|ISO20022.Catp013001.AuthorisationResult20||XmlElement()||
|+|AddtlChrg|global::System.Collections.Generic.List<ISO20022.Catp013001.DetailedAmount13>||XmlElement()||
|+|SubDpst|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMDepositComponent1>||XmlElement()||
|+|TtlReqdAmt|global::System.Collections.Generic.List<Decimal>||XmlElement()||
|+|TtlAuthrsdAmt|global::System.Collections.Generic.List<ISO20022.Catp013001.AmountAndCurrency1>||XmlElement()||
|+|CmpltnReqrd|String||XmlElement()||
|+|RcncltnId|String||XmlElement()||
|+|TxId|ISO20022.Catp013001.TransactionIdentifier3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DpstdMdia""",DpstdMdia),validElement(DpstdMdia),validList("""AcctInf""",AcctInf),validElement(AcctInf),validList("""Cmd""",Cmd),validElement(Cmd),validElement(AuthstnRslt),validList("""AddtlChrg""",AddtlChrg),validElement(AddtlChrg),validList("""SubDpst""",SubDpst),validElement(SubDpst),validRequired("""TtlAuthrsdAmt""",TtlAuthrsdAmt),validList("""TtlAuthrsdAmt""",TtlAuthrsdAmt),validElement(TtlAuthrsdAmt),validElement(TxId))|

---

## Value ISO20022.Catp013001.ATMTransactionAmounts10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DispFlg|String||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|MinNb|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|MdiaTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp013001.ATMTransactionAmounts11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DpstLmts|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMTransactionAmounts10>||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMTransactionAmounts7>||XmlElement()||
|+|MinPssblAmt|Decimal||XmlElement()||
|+|MaxPssblAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DpstLmts""",DpstLmts),validElement(DpstLmts),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp013001.ATMTransactionAmounts6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMTransactionAmounts7>||XmlElement()||
|+|MinPssblAmt|Decimal||XmlElement()||
|+|MaxPssblAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp013001.ATMTransactionAmounts7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp013001.AccountChoiceMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TPSL|Int32||XmlEnum("""TPSL""")||
||NOSL|Int32||XmlEnum("""NOSL""")||
||IMPL|Int32||XmlEnum("""IMPL""")||
||IMAC|Int32||XmlEnum("""IMAC""")||
||ENTR|Int32||XmlEnum("""ENTR""")||
||ACSL|Int32||XmlEnum("""ACSL""")||

---

## Value ISO20022.Catp013001.AccountIdentification80Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Email|String||XmlElement()||
|+|MSISDN|String||XmlElement()||
|+|DmstAcct|ISO20022.Catp013001.SimpleIdentificationInformation4||XmlElement()||
|+|UPIC|String||XmlElement()||
|+|BBAN|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DmstAcct),validPattern("""UPIC""",UPIC,"""[0-9]{8,17)"""),validPattern("""BBAN""",BBAN,"""[a-zA-Z0-9]{1,30)"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2)[0-9]{2,2)[a-zA-Z0-9]{1,30)"""),validChoice(Email,MSISDN,DmstAcct,UPIC,BBAN,IBAN))|

---

## Value ISO20022.Catp013001.Acquirer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brnch|String||XmlElement()||
|+|AcqrgInstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.Acquirer8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApplVrsn|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.Action7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqToPrfrm|String||XmlElement()||
|+|MsgToPres|ISO20022.Catp013001.ActionMessage4||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgToPres))|

---

## Value ISO20022.Catp013001.ActionMessage4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgCnttSgntr|String||XmlElement()||
|+|Dvc|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Msg|String||XmlElement()||
|+|Frmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp013001.ActionType6Code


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

## Enum ISO20022.Catp013001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Enum ISO20022.Catp013001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Catp013001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Catp013001.Algorithm13Code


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

## Enum ISO20022.Catp013001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Catp013001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Catp013001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Catp013001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp013001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp013001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp013001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp013001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp013001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp013001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp013001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp013001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp013001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp013001.AmountAndCurrency1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp013001.AmountAndDirection111


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Catp013001.CurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Enum ISO20022.Catp013001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Catp013001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Catp013001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Catp013001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catp013001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Catp013001.AuthenticationEntity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRML|Int32||XmlEnum("""TRML""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ICCD|Int32||XmlEnum("""ICCD""")||

---

## Enum ISO20022.Catp013001.AuthenticationMethod7Code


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

## Value ISO20022.Catp013001.AuthorisationResult20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FeeToAdd|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMFeeComponent1>||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Catp013001.Action7>||XmlElement()||
|+|AuthstnCd|String||XmlElement()||
|+|RspnTrac|global::System.Collections.Generic.List<ISO20022.Catp013001.ResponseType8>||XmlElement()||
|+|AuthstnRspn|ISO20022.Catp013001.ResponseType12||XmlElement()||
|+|AuthstnNtty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FeeToAdd""",FeeToAdd),validElement(FeeToAdd),validList("""Actn""",Actn),validElement(Actn),validList("""RspnTrac""",RspnTrac),validElement(RspnTrac),validElement(AuthstnRspn))|

---

## Value ISO20022.Catp013001.AutomatedTellerMachine2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lctn|ISO20022.Catp013001.PostalAddress17||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lctn),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp013001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Catp013001.CardAccount18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AllwdSvc|global::System.Collections.Generic.List<ISO20022.Catp013001.ATMService29>||XmlElement()||
|+|DfltAcctInd|String||XmlElement()||
|+|BalDispFlg|String||XmlElement()||
|+|Bal|global::System.Collections.Generic.List<ISO20022.Catp013001.AmountAndDirection111>||XmlElement()||
|+|Svcr|ISO20022.Catp013001.PartyIdentification177Choice||XmlElement()||
|+|CdtRef|String||XmlElement()||
|+|AcctIdr|ISO20022.Catp013001.AccountIdentification80Choice||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|AcctUsgCd|String||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AllwdSvc""",AllwdSvc),validElement(AllwdSvc),validList("""Bal""",Bal),validElement(Bal),validElement(Svcr),validElement(AcctIdr),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp013001.CardAccount21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lmts|ISO20022.Catp013001.ATMTransactionAmounts11||XmlElement()||
|+|DfltAcctInd|String||XmlElement()||
|+|BalDispFlg|String||XmlElement()||
|+|Bal|ISO20022.Catp013001.AmountAndDirection111||XmlElement()||
|+|Svcr|ISO20022.Catp013001.PartyIdentification177Choice||XmlElement()||
|+|CdtRef|String||XmlElement()||
|+|AcctIdr|ISO20022.Catp013001.AccountIdentification80Choice||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|AcctOwnr|ISO20022.Catp013001.NameAndAddress3||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|SelctdAcctTp|String||XmlElement()||
|+|SelctnMtd|String||XmlElement()||
|+|AcctSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lmts),validElement(Bal),validElement(Svcr),validElement(AcctIdr),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""),validElement(AcctOwnr))|

---

## Enum ISO20022.Catp013001.CardAccountType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLTC|Int32||XmlEnum("""FLTC""")||
||PRPD|Int32||XmlEnum("""PRPD""")||
||UVRL|Int32||XmlEnum("""UVRL""")||
||STBD|Int32||XmlEnum("""STBD""")||
||SVNG|Int32||XmlEnum("""SVNG""")||
||RVLV|Int32||XmlEnum("""RVLV""")||
||RTRM|Int32||XmlEnum("""RTRM""")||
||MTGL|Int32||XmlEnum("""MTGL""")||
||MNMC|Int32||XmlEnum("""MNMC""")||
||MNMK|Int32||XmlEnum("""MNMK""")||
||MBNW|Int32||XmlEnum("""MBNW""")||
||LCDT|Int32||XmlEnum("""LCDT""")||
||INVS|Int32||XmlEnum("""INVS""")||
||ISTL|Int32||XmlEnum("""ISTL""")||
||HEQL|Int32||XmlEnum("""HEQL""")||
||EPRS|Int32||XmlEnum("""EPRS""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||CDBT|Int32||XmlEnum("""CDBT""")||
||CURR|Int32||XmlEnum("""CURR""")||
||CRDT|Int32||XmlEnum("""CRDT""")||
||CHCK|Int32||XmlEnum("""CHCK""")||
||CTDP|Int32||XmlEnum("""CTDP""")||

---

## Value ISO20022.Catp013001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Catp013001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Enum ISO20022.Catp013001.CheckCodeLine1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OCRF|Int32||XmlEnum("""OCRF""")||
||OCRB|Int32||XmlEnum("""OCRB""")||
||OCRA|Int32||XmlEnum("""OCRA""")||
||E13B|Int32||XmlEnum("""E13B""")||
||CMC7|Int32||XmlEnum("""CMC7""")||

---

## Value ISO20022.Catp013001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Catp013001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Catp013001.ContentInformationType15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Catp013001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Enum ISO20022.Catp013001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Value ISO20022.Catp013001.CurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp013001.DataSetCategory7Code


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

## Value ISO20022.Catp013001.DetailedAmount13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp013001.DetailedAmount16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dontn|global::System.Collections.Generic.List<ISO20022.Catp013001.DetailedAmount13>||XmlElement()||
|+|Fees|global::System.Collections.Generic.List<ISO20022.Catp013001.DetailedAmount13>||XmlElement()||
|+|CshBckAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|AmtToDpst|Decimal||XmlElement()||
|+|AcctSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dontn""",Dontn),validElement(Dontn),validList("""Fees""",Fees),validElement(Fees),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Type ISO20022.Catp013001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMDpstRspn|ISO20022.Catp013001.ATMDepositResponseV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMDpstRspn))|

---

## Value ISO20022.Catp013001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Catp013001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Catp013001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Catp013001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Catp013001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catp013001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Catp013001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Catp013001.GenericInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Catp013001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Catp013001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Catp013001.Header31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Catp013001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Catp013001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Catp013001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Catp013001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Catp013001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catp013001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Catp013001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Catp013001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catp013001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Catp013001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Catp013001.MessageFunction11Code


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

## Enum ISO20022.Catp013001.MessageFunction8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSTS|Int32||XmlEnum("""SSTS""")||
||KEYQ|Int32||XmlEnum("""KEYQ""")||
||INQC|Int32||XmlEnum("""INQC""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||GSTS|Int32||XmlEnum("""GSTS""")||
||BALN|Int32||XmlEnum("""BALN""")||

---

## Value ISO20022.Catp013001.NameAndAddress3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Catp013001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Catp013001.OutputFormat2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||SREF|Int32||XmlEnum("""SREF""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Value ISO20022.Catp013001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Catp013001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Catp013001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.PartyIdentification177Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Catp013001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Catp013001.PartyType12Code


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

## Enum ISO20022.Catp013001.PartyType16Code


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

## Value ISO20022.Catp013001.PlainCardData24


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

## Value ISO20022.Catp013001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Value ISO20022.Catp013001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Catp013001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Catp013001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catp013001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Catp013001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Catp013001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Catp013001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catp013001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Catp013001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Catp013001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp013001.Response12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ASUP|Int32||XmlEnum("""ASUP""")||
||PART|Int32||XmlEnum("""PART""")||
||DECL|Int32||XmlEnum("""DECL""")||
||APPR|Int32||XmlEnum("""APPR""")||

---

## Value ISO20022.Catp013001.ResponseType12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.ResponseType8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
|+|Cdfctn|String||XmlElement()||
|+|RspndrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp013001.ResultDetail5Code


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

## Value ISO20022.Catp013001.SimpleIdentificationInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp013001.TMSContactLevel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENCS|Int32||XmlEnum("""ENCS""")||
||DTIM|Int32||XmlEnum("""DTIM""")||
||CRIT|Int32||XmlEnum("""CRIT""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Value ISO20022.Catp013001.TerminalHosting1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Catp013001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Enum ISO20022.Catp013001.TransactionEnvironment3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||BRCH|Int32||XmlEnum("""BRCH""")||

---

## Value ISO20022.Catp013001.TransactionIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRef|String||XmlElement()||
|+|HstTxDtTm|DateTime||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.TransactionVerificationResult5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnTkn|String||XmlElement()||
|+|AddtlRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|VrfctnNtty|String||XmlElement()||
|+|Mtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp013001.UTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|Decimal||XmlElement()||
|+|UTMEstwrd|Decimal||XmlElement()||
|+|UTMZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp013001.Verification1Code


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

