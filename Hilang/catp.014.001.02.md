# catp.014.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Catp014001.ATMCassette3 {
        + CssttSts  : String
        + MdiaCntrs  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMCassetteCounters6~
        + MdiaTp  : String
        + SubTp  : global::System.Collections.Generic.List~String~
        + Tp  : String
        + SrlNb  : String
        + LogclId  : String
        + PhysId  : String
    }
    ISO20022.Catp014001.ATMCassette3 *-- ISO20022.Catp014001.ATMCassetteCounters6
    class ISO20022.Catp014001.ATMCassetteCounters5 {
        + InitlAmt  : Decimal
        + InitlNb  : Decimal
        + PresntdNb  : Decimal
        + RjctdNb  : Decimal
        + RtrctdAmt  : Decimal
        + RtrctdNb  : Decimal
        + RcycldNb  : Decimal
        + DpstdAmt  : Decimal
        + DpstdNb  : Decimal
        + DspnsdNb  : Decimal
        + RmvdAmt  : Decimal
        + RmvdNb  : Decimal
        + AddedNb  : Decimal
        + Tp  : String
    }
    class ISO20022.Catp014001.ATMCassetteCounters6 {
        + FlowTtls  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMCassetteCounters5~
        + CurAmt  : Decimal
        + CurNb  : Decimal
        + InitlCnt  : Decimal
        + MdiaCtgy  : String
        + Ccy  : String
        + UnitVal  : Decimal
    }
    ISO20022.Catp014001.ATMCassetteCounters6 *-- ISO20022.Catp014001.ATMCassetteCounters5
    class ISO20022.Catp014001.ATMCassetteStatus1Code {
        CUMP = 
        CUNR = 
        CUNA = 
        CUMS = 
        CUNP = 
        CUMT = 
        CULW = 
        CUHG = 
        CUFL = 
        CUOK = 
    }
    class ISO20022.Catp014001.ATMCassetteType1Code {
        RTRC = 
        RPLT = 
        RJCT = 
        RCYC = 
        DISP = 
        DPST = 
    }
    class ISO20022.Catp014001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Catp014001.ATMContext12 {
        + Svc  : ISO20022.Catp014001.ATMService13
        + SsnRef  : String
    }
    ISO20022.Catp014001.ATMContext12 *-- ISO20022.Catp014001.ATMService13
    class ISO20022.Catp014001.ATMCounterType3Code {
        SLRP = 
        OPER = 
        PRTN = 
        BDAY = 
        CTOF = 
        CTXN = 
        INQU = 
    }
    class ISO20022.Catp014001.ATMCustomer7 {
        + AuthntcnRslt  : global::System.Collections.Generic.List~ISO20022.Catp014001.TransactionVerificationResult5~
        + SelctdLang  : String
        + Prfl  : ISO20022.Catp014001.ATMCustomerProfile6
    }
    ISO20022.Catp014001.ATMCustomer7 *-- ISO20022.Catp014001.TransactionVerificationResult5
    ISO20022.Catp014001.ATMCustomer7 *-- ISO20022.Catp014001.ATMCustomerProfile6
    class ISO20022.Catp014001.ATMCustomerProfile1Code {
        PREQ = 
        OREQ = 
        CRDF = 
    }
    class ISO20022.Catp014001.ATMCustomerProfile6 {
        + PrefrdLang  : String
        + CstmrId  : String
        + PrflRef  : String
        + RtrvlMd  : String
    }
    class ISO20022.Catp014001.ATMDepositCompletionAdvice2 {
        + Tx  : ISO20022.Catp014001.ATMTransaction51
        + Cntxt  : ISO20022.Catp014001.ATMContext12
        + Envt  : ISO20022.Catp014001.ATMEnvironment19
    }
    ISO20022.Catp014001.ATMDepositCompletionAdvice2 *-- ISO20022.Catp014001.ATMTransaction51
    ISO20022.Catp014001.ATMDepositCompletionAdvice2 *-- ISO20022.Catp014001.ATMContext12
    ISO20022.Catp014001.ATMDepositCompletionAdvice2 *-- ISO20022.Catp014001.ATMEnvironment19
    class ISO20022.Catp014001.ATMDepositCompletionAdviceV02 {
        # SctyTrlr  : ISO20022.Catp014001.ContentInformationType15
        # ATMDpstCmpltnAdvc  : ISO20022.Catp014001.ATMDepositCompletionAdvice2
        # PrtctdATMDpstCmpltnAdvc  : ISO20022.Catp014001.ContentInformationType10
        # Hdr  : ISO20022.Catp014001.Header32
    }
    ISO20022.Catp014001.ATMDepositCompletionAdviceV02 *-- ISO20022.Catp014001.ContentInformationType15
    ISO20022.Catp014001.ATMDepositCompletionAdviceV02 *-- ISO20022.Catp014001.ATMDepositCompletionAdvice2
    ISO20022.Catp014001.ATMDepositCompletionAdviceV02 *-- ISO20022.Catp014001.ContentInformationType10
    ISO20022.Catp014001.ATMDepositCompletionAdviceV02 *-- ISO20022.Catp014001.Header32
    class ISO20022.Catp014001.ATMDepositComponent1 {
        + DpstdMdia  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMDepositedMedia4~
        + DtldReqdAmt  : global::System.Collections.Generic.List~ISO20022.Catp014001.DetailedAmount16~
        + PrtctdAcctData  : global::System.Collections.Generic.List~ISO20022.Catp014001.ContentInformationType10~
        + AcctData  : global::System.Collections.Generic.List~ISO20022.Catp014001.CardAccount21~
        + SubDpstId  : String
    }
    ISO20022.Catp014001.ATMDepositComponent1 *-- ISO20022.Catp014001.ATMDepositedMedia4
    ISO20022.Catp014001.ATMDepositComponent1 *-- ISO20022.Catp014001.DetailedAmount16
    ISO20022.Catp014001.ATMDepositComponent1 *-- ISO20022.Catp014001.ContentInformationType10
    ISO20022.Catp014001.ATMDepositComponent1 *-- ISO20022.Catp014001.CardAccount21
    class ISO20022.Catp014001.ATMDepositedMedia4 {
        + MdiaItm  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMDepositedMediaItem1~
        + MdiaCtgy  : String
        + MdiaTp  : String
        + AcctSeqNb  : Decimal
    }
    ISO20022.Catp014001.ATMDepositedMedia4 *-- ISO20022.Catp014001.ATMDepositedMediaItem1
    class ISO20022.Catp014001.ATMDepositedMediaItem1 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Catp014001.GenericInformation1~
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
    ISO20022.Catp014001.ATMDepositedMediaItem1 *-- ISO20022.Catp014001.GenericInformation1
    class ISO20022.Catp014001.ATMDevice1Code {
        RWDR = 
        RPRN = 
        JPRN = 
        JRNL = 
        DPRN = 
        CDIS = 
    }
    class ISO20022.Catp014001.ATMEnvironment19 {
        + Card  : ISO20022.Catp014001.PaymentCard37
        + Cstmr  : ISO20022.Catp014001.ATMCustomer7
        + ATM  : ISO20022.Catp014001.AutomatedTellerMachine12
        + HstgNtty  : ISO20022.Catp014001.TerminalHosting1
        + ATMMgrId  : String
        + Acqrr  : ISO20022.Catp014001.Acquirer7
    }
    ISO20022.Catp014001.ATMEnvironment19 *-- ISO20022.Catp014001.PaymentCard37
    ISO20022.Catp014001.ATMEnvironment19 *-- ISO20022.Catp014001.ATMCustomer7
    ISO20022.Catp014001.ATMEnvironment19 *-- ISO20022.Catp014001.AutomatedTellerMachine12
    ISO20022.Catp014001.ATMEnvironment19 *-- ISO20022.Catp014001.TerminalHosting1
    ISO20022.Catp014001.ATMEnvironment19 *-- ISO20022.Catp014001.Acquirer7
    class ISO20022.Catp014001.ATMEquipment1 {
        + CfgtnParam  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMConfigurationParameter1~
        + ApprvlNb  : String
        + ApplVrsn  : String
        + ApplNm  : String
        + ApplPrvdr  : String
        + SrlNb  : String
        + Mdl  : String
        + Manfctr  : String
    }
    ISO20022.Catp014001.ATMEquipment1 *-- ISO20022.Catp014001.ATMConfigurationParameter1
    class ISO20022.Catp014001.ATMFeeComponent1 {
        + FeeLabl  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp014001.ATMMediaStatus1Code {
        REJT = 
        ACPT = 
    }
    class ISO20022.Catp014001.ATMMediaType1Code {
        UDTM = 
        STMP = 
        NOTE = 
        CPNS = 
        CMDT = 
        COIN = 
        CARD = 
    }
    class ISO20022.Catp014001.ATMMediaType3Code {
        UNRG = 
        UNFT = 
        SPCT = 
        FITU = 
        FITN = 
        CNTR = 
    }
    class ISO20022.Catp014001.ATMMediaType4Code {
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
    class ISO20022.Catp014001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Catp014001.ATMNoteType1Code {
        UNFT = 
        SCNT = 
        IDVD = 
        CNTR = 
        ALLT = 
    }
    class ISO20022.Catp014001.ATMService13 {
        + PrtlDpst  : String
        + MultiAcct  : String
        + CshBck  : String
        + SvcVarntId  : global::System.Collections.Generic.List~String~
        + SvcTp  : String
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + SvcRef  : String
    }
    class ISO20022.Catp014001.ATMServiceType6Code {
        DPSV = 
        DPSN = 
        MCHG = 
    }
    class ISO20022.Catp014001.ATMTotals4 {
        + ATMCurNb  : Decimal
        + ATMBalNb  : Decimal
        + ATMCur  : Decimal
        + ATMBal  : Decimal
        + Ccy  : String
        + MdiaTp  : String
    }
    class ISO20022.Catp014001.ATMTransaction51 {
        + ICCRltdData  : String
        + Csstt  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMCassette3~
        + ATMTtls  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMTotals4~
        + ToBeRcncldMdiaCntrs  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMDepositedMedia4~
        + AuthstnRslt  : ISO20022.Catp014001.AuthorisationResult20
        + RctPrtd  : String
        + ReqdRct  : String
        + AddtlChrg  : global::System.Collections.Generic.List~ISO20022.Catp014001.DetailedAmount13~
        + SubDpst  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMDepositComponent1~
        + DtldReqdAmt  : ISO20022.Catp014001.DetailedAmount16
        + TtlReqdAmt  : global::System.Collections.Generic.List~Decimal~
        + TtlAuthrsdAmt  : global::System.Collections.Generic.List~Decimal~
        + TtlDpstdAmt  : global::System.Collections.Generic.List~ISO20022.Catp014001.AmountAndCurrency1~
        + IncdntDtl  : global::System.Collections.Generic.List~String~
        + Incdnt  : global::System.Collections.Generic.List~String~
        + RcncltnId  : String
        + TxSts  : String
        + TxId  : ISO20022.Catp014001.TransactionIdentifier3
    }
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.ATMCassette3
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.ATMTotals4
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.ATMDepositedMedia4
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.AuthorisationResult20
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.DetailedAmount13
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.ATMDepositComponent1
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.DetailedAmount16
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.AmountAndCurrency1
    ISO20022.Catp014001.ATMTransaction51 *-- ISO20022.Catp014001.TransactionIdentifier3
    class ISO20022.Catp014001.ATMTransactionAmounts10 {
        + DispFlg  : String
        + MaxNb  : Decimal
        + MinNb  : Decimal
        + Ccy  : String
        + MdiaTp  : String
    }
    class ISO20022.Catp014001.ATMTransactionAmounts11 {
        + DpstLmts  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMTransactionAmounts10~
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMTransactionAmounts7~
        + MinPssblAmt  : Decimal
        + MaxPssblAmt  : Decimal
        + Ccy  : String
    }
    ISO20022.Catp014001.ATMTransactionAmounts11 *-- ISO20022.Catp014001.ATMTransactionAmounts10
    ISO20022.Catp014001.ATMTransactionAmounts11 *-- ISO20022.Catp014001.ATMTransactionAmounts7
    class ISO20022.Catp014001.ATMTransactionAmounts7 {
        + Labl  : String
        + Ccy  : String
        + Amt  : Decimal
        + Tp  : String
    }
    class ISO20022.Catp014001.ATMTransactionStatus1Code {
        SCSS = 
        FAIL = 
        DOBT = 
    }
    class ISO20022.Catp014001.AccountChoiceMethod1Code {
        TPSL = 
        NOSL = 
        IMPL = 
        IMAC = 
        ENTR = 
        ACSL = 
    }
    class ISO20022.Catp014001.AccountIdentification80Choice {
        + Email  : String
        + MSISDN  : String
        + DmstAcct  : ISO20022.Catp014001.SimpleIdentificationInformation4
        + UPIC  : String
        + BBAN  : String
        + IBAN  : String
    }
    ISO20022.Catp014001.AccountIdentification80Choice *-- ISO20022.Catp014001.SimpleIdentificationInformation4
    class ISO20022.Catp014001.Acquirer7 {
        + Brnch  : String
        + AcqrgInstn  : String
    }
    class ISO20022.Catp014001.Action7 {
        + ReqToPrfrm  : String
        + MsgToPres  : ISO20022.Catp014001.ActionMessage4
        + ActnTp  : String
    }
    ISO20022.Catp014001.Action7 *-- ISO20022.Catp014001.ActionMessage4
    class ISO20022.Catp014001.ActionMessage4 {
        + MsgCnttSgntr  : String
        + Dvc  : String
        + Ref  : String
        + Msg  : String
        + Frmt  : String
    }
    class ISO20022.Catp014001.ActionType6Code {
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
    class ISO20022.Catp014001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Catp014001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Catp014001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Catp014001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Catp014001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Catp014001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Catp014001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Catp014001.AlgorithmIdentification11 {
        + Param  : ISO20022.Catp014001.Parameter4
        + Algo  : String
    }
    ISO20022.Catp014001.AlgorithmIdentification11 *-- ISO20022.Catp014001.Parameter4
    class ISO20022.Catp014001.AlgorithmIdentification12 {
        + Param  : ISO20022.Catp014001.Parameter5
        + Algo  : String
    }
    ISO20022.Catp014001.AlgorithmIdentification12 *-- ISO20022.Catp014001.Parameter5
    class ISO20022.Catp014001.AlgorithmIdentification13 {
        + Param  : ISO20022.Catp014001.Parameter6
        + Algo  : String
    }
    ISO20022.Catp014001.AlgorithmIdentification13 *-- ISO20022.Catp014001.Parameter6
    class ISO20022.Catp014001.AlgorithmIdentification14 {
        + Param  : ISO20022.Catp014001.Parameter6
        + Algo  : String
    }
    ISO20022.Catp014001.AlgorithmIdentification14 *-- ISO20022.Catp014001.Parameter6
    class ISO20022.Catp014001.AlgorithmIdentification15 {
        + Param  : ISO20022.Catp014001.Parameter7
        + Algo  : String
    }
    ISO20022.Catp014001.AlgorithmIdentification15 *-- ISO20022.Catp014001.Parameter7
    class ISO20022.Catp014001.AmountAndCurrency1 {
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp014001.AmountAndDirection111 {
        + Labl  : String
        + Dt  : DateTime
        + Sgn  : String
        + Amt  : ISO20022.Catp014001.CurrencyAndAmount
    }
    ISO20022.Catp014001.AmountAndDirection111 *-- ISO20022.Catp014001.CurrencyAndAmount
    class ISO20022.Catp014001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Catp014001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Catp014001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Catp014001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catp014001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catp014001.AuthenticatedData4 *-- ISO20022.Catp014001.EncapsulatedContent3
    ISO20022.Catp014001.AuthenticatedData4 *-- ISO20022.Catp014001.AlgorithmIdentification15
    ISO20022.Catp014001.AuthenticatedData4 *-- ISO20022.Catp014001.Recipient4Choice
    class ISO20022.Catp014001.AuthenticationEntity2Code {
        TRML = 
        ISSR = 
        ACQR = 
        MERC = 
        AGNT = 
        ICCD = 
    }
    class ISO20022.Catp014001.AuthenticationMethod7Code {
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
    class ISO20022.Catp014001.AuthorisationResult20 {
        + FeeToAdd  : global::System.Collections.Generic.List~ISO20022.Catp014001.ATMFeeComponent1~
        + Actn  : global::System.Collections.Generic.List~ISO20022.Catp014001.Action7~
        + AuthstnCd  : String
        + RspnTrac  : global::System.Collections.Generic.List~ISO20022.Catp014001.ResponseType8~
        + AuthstnRspn  : ISO20022.Catp014001.ResponseType12
        + AuthstnNtty  : String
    }
    ISO20022.Catp014001.AuthorisationResult20 *-- ISO20022.Catp014001.ATMFeeComponent1
    ISO20022.Catp014001.AuthorisationResult20 *-- ISO20022.Catp014001.Action7
    ISO20022.Catp014001.AuthorisationResult20 *-- ISO20022.Catp014001.ResponseType8
    ISO20022.Catp014001.AuthorisationResult20 *-- ISO20022.Catp014001.ResponseType12
    class ISO20022.Catp014001.AutomatedTellerMachine12 {
        + Eqpmnt  : ISO20022.Catp014001.ATMEquipment1
        + Cpblties  : ISO20022.Catp014001.PointOfInteractionCapabilities10
        + LctnCtgy  : String
        + Lctn  : ISO20022.Catp014001.PostalAddress17
        + BaseCcy  : String
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Catp014001.AutomatedTellerMachine12 *-- ISO20022.Catp014001.ATMEquipment1
    ISO20022.Catp014001.AutomatedTellerMachine12 *-- ISO20022.Catp014001.PointOfInteractionCapabilities10
    ISO20022.Catp014001.AutomatedTellerMachine12 *-- ISO20022.Catp014001.PostalAddress17
    class ISO20022.Catp014001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Catp014001.CardAccount21 {
        + Lmts  : ISO20022.Catp014001.ATMTransactionAmounts11
        + DfltAcctInd  : String
        + BalDispFlg  : String
        + Bal  : ISO20022.Catp014001.AmountAndDirection111
        + Svcr  : ISO20022.Catp014001.PartyIdentification177Choice
        + CdtRef  : String
        + AcctIdr  : ISO20022.Catp014001.AccountIdentification80Choice
        + Ccy  : String
        + AcctOwnr  : ISO20022.Catp014001.NameAndAddress3
        + AcctNm  : String
        + SelctdAcctTp  : String
        + SelctnMtd  : String
        + AcctSeqNb  : Decimal
    }
    ISO20022.Catp014001.CardAccount21 *-- ISO20022.Catp014001.ATMTransactionAmounts11
    ISO20022.Catp014001.CardAccount21 *-- ISO20022.Catp014001.AmountAndDirection111
    ISO20022.Catp014001.CardAccount21 *-- ISO20022.Catp014001.PartyIdentification177Choice
    ISO20022.Catp014001.CardAccount21 *-- ISO20022.Catp014001.AccountIdentification80Choice
    ISO20022.Catp014001.CardAccount21 *-- ISO20022.Catp014001.NameAndAddress3
    class ISO20022.Catp014001.CardAccountType3Code {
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
    class ISO20022.Catp014001.CardDataReading1Code {
        ECTL = 
        CTLS = 
        DFLE = 
        CICC = 
        MGST = 
        BRCD = 
        PHYS = 
        TAGC = 
    }
    class ISO20022.Catp014001.CardDataReading4Code {
        CTLS = 
        MGST = 
        CICC = 
        ECTL = 
    }
    class ISO20022.Catp014001.CardholderVerificationCapability3Code {
        PCOD = 
        PKIS = 
        FBIG = 
        FBIO = 
        FDSG = 
        FEPN = 
        FCPN = 
        NPIN = 
    }
    class ISO20022.Catp014001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Catp014001.RelativeDistinguishedName1~
    }
    ISO20022.Catp014001.CertificateIssuer1 *-- ISO20022.Catp014001.RelativeDistinguishedName1
    class ISO20022.Catp014001.CheckCodeLine1Code {
        OCRF = 
        OCRB = 
        OCRA = 
        E13B = 
        CMC7 = 
    }
    class ISO20022.Catp014001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Catp014001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Catp014001.ContentInformationType10 *-- ISO20022.Catp014001.EnvelopedData4
    class ISO20022.Catp014001.ContentInformationType15 {
        + AuthntcdData  : ISO20022.Catp014001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Catp014001.ContentInformationType15 *-- ISO20022.Catp014001.AuthenticatedData4
    class ISO20022.Catp014001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Catp014001.CurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Catp014001.DataSetCategory7Code {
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
    class ISO20022.Catp014001.DetailedAmount13 {
        + Labl  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Catp014001.DetailedAmount16 {
        + Dontn  : global::System.Collections.Generic.List~ISO20022.Catp014001.DetailedAmount13~
        + Fees  : global::System.Collections.Generic.List~ISO20022.Catp014001.DetailedAmount13~
        + CshBckAmt  : Decimal
        + Ccy  : String
        + AmtToDpst  : Decimal
        + AcctSeqNb  : Decimal
    }
    ISO20022.Catp014001.DetailedAmount16 *-- ISO20022.Catp014001.DetailedAmount13
    ISO20022.Catp014001.DetailedAmount16 *-- ISO20022.Catp014001.DetailedAmount13
    class ISO20022.Catp014001.DisplayCapabilities5 {
        + AvlblLang  : global::System.Collections.Generic.List~String~
        + LineWidth  : Decimal
        + NbOfLines  : Decimal
        + AvlblFrmt  : global::System.Collections.Generic.List~String~
        + Dstn  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Catp014001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Catp014001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Catp014001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Catp014001.EncryptedContent3 *-- ISO20022.Catp014001.AlgorithmIdentification14
    class ISO20022.Catp014001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Catp014001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Catp014001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catp014001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catp014001.EnvelopedData4 *-- ISO20022.Catp014001.EncryptedContent3
    ISO20022.Catp014001.EnvelopedData4 *-- ISO20022.Catp014001.Recipient4Choice
    class ISO20022.Catp014001.FailureReason9Code {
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
    class ISO20022.Catp014001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Catp014001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catp014001.GenericInformation1 {
        + Val  : String
        + Nm  : String
    }
    class ISO20022.Catp014001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Catp014001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Catp014001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Catp014001.GeographicCoordinates1
    }
    ISO20022.Catp014001.GeographicLocation1Choice *-- ISO20022.Catp014001.UTMCoordinates1
    ISO20022.Catp014001.GeographicLocation1Choice *-- ISO20022.Catp014001.GeographicCoordinates1
    class ISO20022.Catp014001.Header32 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Catp014001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : Decimal
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Catp014001.ATMMessageFunction2
    }
    ISO20022.Catp014001.Header32 *-- ISO20022.Catp014001.Traceability4
    ISO20022.Catp014001.Header32 *-- ISO20022.Catp014001.ATMMessageFunction2
    class ISO20022.Catp014001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Catp014001.CertificateIssuer1
    }
    ISO20022.Catp014001.IssuerAndSerialNumber1 *-- ISO20022.Catp014001.CertificateIssuer1
    class ISO20022.Catp014001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catp014001.AlgorithmIdentification13
        + KEKId  : ISO20022.Catp014001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Catp014001.KEK4 *-- ISO20022.Catp014001.AlgorithmIdentification13
    ISO20022.Catp014001.KEK4 *-- ISO20022.Catp014001.KEKIdentifier2
    class ISO20022.Catp014001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Catp014001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catp014001.AlgorithmIdentification11
        + RcptId  : ISO20022.Catp014001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Catp014001.KeyTransport4 *-- ISO20022.Catp014001.AlgorithmIdentification11
    ISO20022.Catp014001.KeyTransport4 *-- ISO20022.Catp014001.Recipient5Choice
    class ISO20022.Catp014001.MessageFunction11Code {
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
    class ISO20022.Catp014001.NameAndAddress3 {
        + Adr  : ISO20022.Catp014001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Catp014001.NameAndAddress3 *-- ISO20022.Catp014001.PostalAddress1
    class ISO20022.Catp014001.OutputFormat1Code {
        HTML = 
        TEXT = 
        MREF = 
    }
    class ISO20022.Catp014001.OutputFormat2Code {
        HTML = 
        TEXT = 
        SREF = 
        MREF = 
    }
    class ISO20022.Catp014001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Catp014001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Catp014001.Parameter4 *-- ISO20022.Catp014001.AlgorithmIdentification12
    class ISO20022.Catp014001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Catp014001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Catp014001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Catp014001.PartyIdentification177Choice {
        + PrtryId  : ISO20022.Catp014001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Catp014001.PartyIdentification177Choice *-- ISO20022.Catp014001.GenericIdentification1
    class ISO20022.Catp014001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Catp014001.PartyType16Code {
        ATMG = 
        BKAT = 
        BKAF = 
        OTRM = 
        ITAG = 
        DLIS = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Catp014001.PaymentCard37 {
        + ElctrncPrsBal  : ISO20022.Catp014001.CurrencyAndAmount
        + CardCcyCd  : String
        + CardCtryCd  : String
        + PlainCardData  : ISO20022.Catp014001.PlainCardData24
        + PrtctdCardData  : ISO20022.Catp014001.ContentInformationType10
        + FllbckInd  : String
        + CardDataNtryMd  : String
    }
    ISO20022.Catp014001.PaymentCard37 *-- ISO20022.Catp014001.CurrencyAndAmount
    ISO20022.Catp014001.PaymentCard37 *-- ISO20022.Catp014001.PlainCardData24
    ISO20022.Catp014001.PaymentCard37 *-- ISO20022.Catp014001.ContentInformationType10
    class ISO20022.Catp014001.PlainCardData24 {
        + Trck3  : String
        + Trck2  : String
        + Trck1  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PAN  : String
    }
    class ISO20022.Catp014001.PointOfInteractionCapabilities10 {
        + RctPrtg  : String
        + IntractvTxs  : global::System.Collections.Generic.List~String~
        + MsgCpblties  : global::System.Collections.Generic.List~ISO20022.Catp014001.DisplayCapabilities5~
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
    ISO20022.Catp014001.PointOfInteractionCapabilities10 *-- ISO20022.Catp014001.DisplayCapabilities5
    class ISO20022.Catp014001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Catp014001.PostalAddress17 {
        + GLctn  : ISO20022.Catp014001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catp014001.PostalAddress17 *-- ISO20022.Catp014001.GeographicLocation1Choice
    class ISO20022.Catp014001.Recipient4Choice {
        + KeyIdr  : ISO20022.Catp014001.KEKIdentifier2
        + KEK  : ISO20022.Catp014001.KEK4
        + KeyTrnsprt  : ISO20022.Catp014001.KeyTransport4
    }
    ISO20022.Catp014001.Recipient4Choice *-- ISO20022.Catp014001.KEKIdentifier2
    ISO20022.Catp014001.Recipient4Choice *-- ISO20022.Catp014001.KEK4
    ISO20022.Catp014001.Recipient4Choice *-- ISO20022.Catp014001.KeyTransport4
    class ISO20022.Catp014001.Recipient5Choice {
        + KeyIdr  : ISO20022.Catp014001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Catp014001.IssuerAndSerialNumber1
    }
    ISO20022.Catp014001.Recipient5Choice *-- ISO20022.Catp014001.KEKIdentifier2
    ISO20022.Catp014001.Recipient5Choice *-- ISO20022.Catp014001.IssuerAndSerialNumber1
    class ISO20022.Catp014001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Catp014001.Response12Code {
        ASUP = 
        PART = 
        DECL = 
        APPR = 
    }
    class ISO20022.Catp014001.ResponseType12 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
    }
    class ISO20022.Catp014001.ResponseType8 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
        + Cdfctn  : String
        + RspndrId  : String
    }
    class ISO20022.Catp014001.ResultDetail5Code {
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
    class ISO20022.Catp014001.SimpleIdentificationInformation4 {
        + Id  : String
    }
    class ISO20022.Catp014001.TerminalHosting1 {
        + Id  : String
        + Ctgy  : String
    }
    class ISO20022.Catp014001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Catp014001.GenericIdentification77
    }
    ISO20022.Catp014001.Traceability4 *-- ISO20022.Catp014001.GenericIdentification77
    class ISO20022.Catp014001.TransactionEnvironment2Code {
        PUBL = 
        PRIV = 
    }
    class ISO20022.Catp014001.TransactionEnvironment3Code {
        OTHR = 
        MERC = 
        BRCH = 
    }
    class ISO20022.Catp014001.TransactionIdentifier3 {
        + TxRef  : String
        + HstTxDtTm  : DateTime
        + TxDtTm  : DateTime
    }
    class ISO20022.Catp014001.TransactionVerificationResult5 {
        + AuthntcnTkn  : String
        + AddtlRslt  : String
        + Rslt  : String
        + VrfctnNtty  : String
        + Mtd  : String
    }
    class ISO20022.Catp014001.UTMCoordinates1 {
        + UTMNrthwrd  : Decimal
        + UTMEstwrd  : Decimal
        + UTMZone  : String
    }
    class ISO20022.Catp014001.UserInterface5Code {
        CRDO = 
        CRCP = 
        CDSP = 
    }
    class ISO20022.Catp014001.Verification1Code {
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

## Value ISO20022.Catp014001.ATMCassette3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CssttSts|String||XmlElement()||
|+|MdiaCntrs|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMCassetteCounters6>||XmlElement()||
|+|MdiaTp|String||XmlElement()||
|+|SubTp|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Tp|String||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|LogclId|String||XmlElement()||
|+|PhysId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MdiaCntrs""",MdiaCntrs),validElement(MdiaCntrs))|

---

## Value ISO20022.Catp014001.ATMCassetteCounters5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InitlAmt|Decimal||XmlElement()||
|+|InitlNb|Decimal||XmlElement()||
|+|PresntdNb|Decimal||XmlElement()||
|+|RjctdNb|Decimal||XmlElement()||
|+|RtrctdAmt|Decimal||XmlElement()||
|+|RtrctdNb|Decimal||XmlElement()||
|+|RcycldNb|Decimal||XmlElement()||
|+|DpstdAmt|Decimal||XmlElement()||
|+|DpstdNb|Decimal||XmlElement()||
|+|DspnsdNb|Decimal||XmlElement()||
|+|RmvdAmt|Decimal||XmlElement()||
|+|RmvdNb|Decimal||XmlElement()||
|+|AddedNb|Decimal||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.ATMCassetteCounters6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FlowTtls|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMCassetteCounters5>||XmlElement()||
|+|CurAmt|Decimal||XmlElement()||
|+|CurNb|Decimal||XmlElement()||
|+|InitlCnt|Decimal||XmlElement()||
|+|MdiaCtgy|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|UnitVal|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FlowTtls""",FlowTtls),validElement(FlowTtls),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Catp014001.ATMCassetteStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CUMP|Int32||XmlEnum("""CUMP""")||
||CUNR|Int32||XmlEnum("""CUNR""")||
||CUNA|Int32||XmlEnum("""CUNA""")||
||CUMS|Int32||XmlEnum("""CUMS""")||
||CUNP|Int32||XmlEnum("""CUNP""")||
||CUMT|Int32||XmlEnum("""CUMT""")||
||CULW|Int32||XmlEnum("""CULW""")||
||CUHG|Int32||XmlEnum("""CUHG""")||
||CUFL|Int32||XmlEnum("""CUFL""")||
||CUOK|Int32||XmlEnum("""CUOK""")||

---

## Enum ISO20022.Catp014001.ATMCassetteType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RTRC|Int32||XmlEnum("""RTRC""")||
||RPLT|Int32||XmlEnum("""RPLT""")||
||RJCT|Int32||XmlEnum("""RJCT""")||
||RCYC|Int32||XmlEnum("""RCYC""")||
||DISP|Int32||XmlEnum("""DISP""")||
||DPST|Int32||XmlEnum("""DPST""")||

---

## Value ISO20022.Catp014001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.ATMContext12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Svc|ISO20022.Catp014001.ATMService13||XmlElement()||
|+|SsnRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Svc))|

---

## Enum ISO20022.Catp014001.ATMCounterType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SLRP|Int32||XmlEnum("""SLRP""")||
||OPER|Int32||XmlEnum("""OPER""")||
||PRTN|Int32||XmlEnum("""PRTN""")||
||BDAY|Int32||XmlEnum("""BDAY""")||
||CTOF|Int32||XmlEnum("""CTOF""")||
||CTXN|Int32||XmlEnum("""CTXN""")||
||INQU|Int32||XmlEnum("""INQU""")||

---

## Value ISO20022.Catp014001.ATMCustomer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnRslt|global::System.Collections.Generic.List<ISO20022.Catp014001.TransactionVerificationResult5>||XmlElement()||
|+|SelctdLang|String||XmlElement()||
|+|Prfl|ISO20022.Catp014001.ATMCustomerProfile6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AuthntcnRslt""",AuthntcnRslt),validList("""AuthntcnRslt""",AuthntcnRslt),validElement(AuthntcnRslt),validElement(Prfl))|

---

## Enum ISO20022.Catp014001.ATMCustomerProfile1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREQ|Int32||XmlEnum("""PREQ""")||
||OREQ|Int32||XmlEnum("""OREQ""")||
||CRDF|Int32||XmlEnum("""CRDF""")||

---

## Value ISO20022.Catp014001.ATMCustomerProfile6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdLang|String||XmlElement()||
|+|CstmrId|String||XmlElement()||
|+|PrflRef|String||XmlElement()||
|+|RtrvlMd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.ATMDepositCompletionAdvice2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tx|ISO20022.Catp014001.ATMTransaction51||XmlElement()||
|+|Cntxt|ISO20022.Catp014001.ATMContext12||XmlElement()||
|+|Envt|ISO20022.Catp014001.ATMEnvironment19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tx),validElement(Cntxt),validElement(Envt))|

---

## Entity ISO20022.Catp014001.ATMDepositCompletionAdviceV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catp014001.ContentInformationType15||XmlElement()||
|#|ATMDpstCmpltnAdvc|ISO20022.Catp014001.ATMDepositCompletionAdvice2||XmlElement()||
|#|PrtctdATMDpstCmpltnAdvc|ISO20022.Catp014001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Catp014001.Header32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMDpstCmpltnAdvc),validElement(PrtctdATMDpstCmpltnAdvc),validElement(Hdr))|

---

## Value ISO20022.Catp014001.ATMDepositComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DpstdMdia|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMDepositedMedia4>||XmlElement()||
|+|DtldReqdAmt|global::System.Collections.Generic.List<ISO20022.Catp014001.DetailedAmount16>||XmlElement()||
|+|PrtctdAcctData|global::System.Collections.Generic.List<ISO20022.Catp014001.ContentInformationType10>||XmlElement()||
|+|AcctData|global::System.Collections.Generic.List<ISO20022.Catp014001.CardAccount21>||XmlElement()||
|+|SubDpstId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DpstdMdia""",DpstdMdia),validElement(DpstdMdia),validList("""DtldReqdAmt""",DtldReqdAmt),validElement(DtldReqdAmt),validList("""PrtctdAcctData""",PrtctdAcctData),validElement(PrtctdAcctData),validList("""AcctData""",AcctData),validElement(AcctData))|

---

## Value ISO20022.Catp014001.ATMDepositedMedia4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MdiaItm|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMDepositedMediaItem1>||XmlElement()||
|+|MdiaCtgy|String||XmlElement()||
|+|MdiaTp|String||XmlElement()||
|+|AcctSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""MdiaItm""",MdiaItm),validList("""MdiaItm""",MdiaItm),validElement(MdiaItm))|

---

## Value ISO20022.Catp014001.ATMDepositedMediaItem1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Catp014001.GenericInformation1>||XmlElement()||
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

## Enum ISO20022.Catp014001.ATMDevice1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RWDR|Int32||XmlEnum("""RWDR""")||
||RPRN|Int32||XmlEnum("""RPRN""")||
||JPRN|Int32||XmlEnum("""JPRN""")||
||JRNL|Int32||XmlEnum("""JRNL""")||
||DPRN|Int32||XmlEnum("""DPRN""")||
||CDIS|Int32||XmlEnum("""CDIS""")||

---

## Value ISO20022.Catp014001.ATMEnvironment19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Card|ISO20022.Catp014001.PaymentCard37||XmlElement()||
|+|Cstmr|ISO20022.Catp014001.ATMCustomer7||XmlElement()||
|+|ATM|ISO20022.Catp014001.AutomatedTellerMachine12||XmlElement()||
|+|HstgNtty|ISO20022.Catp014001.TerminalHosting1||XmlElement()||
|+|ATMMgrId|String||XmlElement()||
|+|Acqrr|ISO20022.Catp014001.Acquirer7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Card),validElement(Cstmr),validElement(ATM),validElement(HstgNtty),validElement(Acqrr))|

---

## Value ISO20022.Catp014001.ATMEquipment1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CfgtnParam|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMConfigurationParameter1>||XmlElement()||
|+|ApprvlNb|String||XmlElement()||
|+|ApplVrsn|String||XmlElement()||
|+|ApplNm|String||XmlElement()||
|+|ApplPrvdr|String||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|Mdl|String||XmlElement()||
|+|Manfctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CfgtnParam""",CfgtnParam),validElement(CfgtnParam))|

---

## Value ISO20022.Catp014001.ATMFeeComponent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FeeLabl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp014001.ATMMediaStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REJT|Int32||XmlEnum("""REJT""")||
||ACPT|Int32||XmlEnum("""ACPT""")||

---

## Enum ISO20022.Catp014001.ATMMediaType1Code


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

## Enum ISO20022.Catp014001.ATMMediaType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNRG|Int32||XmlEnum("""UNRG""")||
||UNFT|Int32||XmlEnum("""UNFT""")||
||SPCT|Int32||XmlEnum("""SPCT""")||
||FITU|Int32||XmlEnum("""FITU""")||
||FITN|Int32||XmlEnum("""FITN""")||
||CNTR|Int32||XmlEnum("""CNTR""")||

---

## Enum ISO20022.Catp014001.ATMMediaType4Code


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

## Value ISO20022.Catp014001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp014001.ATMNoteType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNFT|Int32||XmlEnum("""UNFT""")||
||SCNT|Int32||XmlEnum("""SCNT""")||
||IDVD|Int32||XmlEnum("""IDVD""")||
||CNTR|Int32||XmlEnum("""CNTR""")||
||ALLT|Int32||XmlEnum("""ALLT""")||

---

## Value ISO20022.Catp014001.ATMService13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtlDpst|String||XmlElement()||
|+|MultiAcct|String||XmlElement()||
|+|CshBck|String||XmlElement()||
|+|SvcVarntId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvcTp|String||XmlElement()||
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|SvcRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp014001.ATMServiceType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DPSV|Int32||XmlEnum("""DPSV""")||
||DPSN|Int32||XmlEnum("""DPSN""")||
||MCHG|Int32||XmlEnum("""MCHG""")||

---

## Value ISO20022.Catp014001.ATMTotals4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMCurNb|Decimal||XmlElement()||
|+|ATMBalNb|Decimal||XmlElement()||
|+|ATMCur|Decimal||XmlElement()||
|+|ATMBal|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|MdiaTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp014001.ATMTransaction51


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ICCRltdData|String||XmlElement()||
|+|Csstt|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMCassette3>||XmlElement()||
|+|ATMTtls|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMTotals4>||XmlElement()||
|+|ToBeRcncldMdiaCntrs|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMDepositedMedia4>||XmlElement()||
|+|AuthstnRslt|ISO20022.Catp014001.AuthorisationResult20||XmlElement()||
|+|RctPrtd|String||XmlElement()||
|+|ReqdRct|String||XmlElement()||
|+|AddtlChrg|global::System.Collections.Generic.List<ISO20022.Catp014001.DetailedAmount13>||XmlElement()||
|+|SubDpst|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMDepositComponent1>||XmlElement()||
|+|DtldReqdAmt|ISO20022.Catp014001.DetailedAmount16||XmlElement()||
|+|TtlReqdAmt|global::System.Collections.Generic.List<Decimal>||XmlElement()||
|+|TtlAuthrsdAmt|global::System.Collections.Generic.List<Decimal>||XmlElement()||
|+|TtlDpstdAmt|global::System.Collections.Generic.List<ISO20022.Catp014001.AmountAndCurrency1>||XmlElement()||
|+|IncdntDtl|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Incdnt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|RcncltnId|String||XmlElement()||
|+|TxSts|String||XmlElement()||
|+|TxId|ISO20022.Catp014001.TransactionIdentifier3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Csstt""",Csstt),validElement(Csstt),validList("""ATMTtls""",ATMTtls),validElement(ATMTtls),validList("""ToBeRcncldMdiaCntrs""",ToBeRcncldMdiaCntrs),validElement(ToBeRcncldMdiaCntrs),validElement(AuthstnRslt),validList("""AddtlChrg""",AddtlChrg),validElement(AddtlChrg),validList("""SubDpst""",SubDpst),validElement(SubDpst),validElement(DtldReqdAmt),validRequired("""TtlAuthrsdAmt""",TtlAuthrsdAmt),validRequired("""TtlDpstdAmt""",TtlDpstdAmt),validList("""TtlDpstdAmt""",TtlDpstdAmt),validElement(TtlDpstdAmt),validElement(TxId))|

---

## Value ISO20022.Catp014001.ATMTransactionAmounts10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DispFlg|String||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|MinNb|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|MdiaTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp014001.ATMTransactionAmounts11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DpstLmts|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMTransactionAmounts10>||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMTransactionAmounts7>||XmlElement()||
|+|MinPssblAmt|Decimal||XmlElement()||
|+|MaxPssblAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DpstLmts""",DpstLmts),validElement(DpstLmts),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp014001.ATMTransactionAmounts7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp014001.ATMTransactionStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCSS|Int32||XmlEnum("""SCSS""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||DOBT|Int32||XmlEnum("""DOBT""")||

---

## Enum ISO20022.Catp014001.AccountChoiceMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TPSL|Int32||XmlEnum("""TPSL""")||
||NOSL|Int32||XmlEnum("""NOSL""")||
||IMPL|Int32||XmlEnum("""IMPL""")||
||IMAC|Int32||XmlEnum("""IMAC""")||
||ENTR|Int32||XmlEnum("""ENTR""")||
||ACSL|Int32||XmlEnum("""ACSL""")||

---

## Value ISO20022.Catp014001.AccountIdentification80Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Email|String||XmlElement()||
|+|MSISDN|String||XmlElement()||
|+|DmstAcct|ISO20022.Catp014001.SimpleIdentificationInformation4||XmlElement()||
|+|UPIC|String||XmlElement()||
|+|BBAN|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DmstAcct),validPattern("""UPIC""",UPIC,"""[0-9]{8,17)"""),validPattern("""BBAN""",BBAN,"""[a-zA-Z0-9]{1,30)"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2)[0-9]{2,2)[a-zA-Z0-9]{1,30)"""),validChoice(Email,MSISDN,DmstAcct,UPIC,BBAN,IBAN))|

---

## Value ISO20022.Catp014001.Acquirer7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brnch|String||XmlElement()||
|+|AcqrgInstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.Action7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqToPrfrm|String||XmlElement()||
|+|MsgToPres|ISO20022.Catp014001.ActionMessage4||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MsgToPres))|

---

## Value ISO20022.Catp014001.ActionMessage4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgCnttSgntr|String||XmlElement()||
|+|Dvc|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Msg|String||XmlElement()||
|+|Frmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp014001.ActionType6Code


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

## Enum ISO20022.Catp014001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Enum ISO20022.Catp014001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Catp014001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Catp014001.Algorithm13Code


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

## Enum ISO20022.Catp014001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Catp014001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Catp014001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Catp014001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp014001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp014001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp014001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp014001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp014001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp014001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp014001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp014001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catp014001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catp014001.AmountAndCurrency1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp014001.AmountAndDirection111


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Sgn|String||XmlElement()||
|+|Amt|ISO20022.Catp014001.CurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Enum ISO20022.Catp014001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Catp014001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Catp014001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Catp014001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catp014001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Catp014001.AuthenticationEntity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRML|Int32||XmlEnum("""TRML""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ICCD|Int32||XmlEnum("""ICCD""")||

---

## Enum ISO20022.Catp014001.AuthenticationMethod7Code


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

## Value ISO20022.Catp014001.AuthorisationResult20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FeeToAdd|global::System.Collections.Generic.List<ISO20022.Catp014001.ATMFeeComponent1>||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Catp014001.Action7>||XmlElement()||
|+|AuthstnCd|String||XmlElement()||
|+|RspnTrac|global::System.Collections.Generic.List<ISO20022.Catp014001.ResponseType8>||XmlElement()||
|+|AuthstnRspn|ISO20022.Catp014001.ResponseType12||XmlElement()||
|+|AuthstnNtty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FeeToAdd""",FeeToAdd),validElement(FeeToAdd),validList("""Actn""",Actn),validElement(Actn),validList("""RspnTrac""",RspnTrac),validElement(RspnTrac),validElement(AuthstnRspn))|

---

## Value ISO20022.Catp014001.AutomatedTellerMachine12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Eqpmnt|ISO20022.Catp014001.ATMEquipment1||XmlElement()||
|+|Cpblties|ISO20022.Catp014001.PointOfInteractionCapabilities10||XmlElement()||
|+|LctnCtgy|String||XmlElement()||
|+|Lctn|ISO20022.Catp014001.PostalAddress17||XmlElement()||
|+|BaseCcy|String||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Eqpmnt),validElement(Cpblties),validElement(Lctn),validPattern("""BaseCcy""",BaseCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp014001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Catp014001.CardAccount21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lmts|ISO20022.Catp014001.ATMTransactionAmounts11||XmlElement()||
|+|DfltAcctInd|String||XmlElement()||
|+|BalDispFlg|String||XmlElement()||
|+|Bal|ISO20022.Catp014001.AmountAndDirection111||XmlElement()||
|+|Svcr|ISO20022.Catp014001.PartyIdentification177Choice||XmlElement()||
|+|CdtRef|String||XmlElement()||
|+|AcctIdr|ISO20022.Catp014001.AccountIdentification80Choice||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|AcctOwnr|ISO20022.Catp014001.NameAndAddress3||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|SelctdAcctTp|String||XmlElement()||
|+|SelctnMtd|String||XmlElement()||
|+|AcctSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lmts),validElement(Bal),validElement(Svcr),validElement(AcctIdr),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""),validElement(AcctOwnr))|

---

## Enum ISO20022.Catp014001.CardAccountType3Code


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

## Enum ISO20022.Catp014001.CardDataReading1Code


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

## Enum ISO20022.Catp014001.CardDataReading4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CTLS|Int32||XmlEnum("""CTLS""")||
||MGST|Int32||XmlEnum("""MGST""")||
||CICC|Int32||XmlEnum("""CICC""")||
||ECTL|Int32||XmlEnum("""ECTL""")||

---

## Enum ISO20022.Catp014001.CardholderVerificationCapability3Code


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

## Value ISO20022.Catp014001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Catp014001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Enum ISO20022.Catp014001.CheckCodeLine1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OCRF|Int32||XmlEnum("""OCRF""")||
||OCRB|Int32||XmlEnum("""OCRB""")||
||OCRA|Int32||XmlEnum("""OCRA""")||
||E13B|Int32||XmlEnum("""E13B""")||
||CMC7|Int32||XmlEnum("""CMC7""")||

---

## Value ISO20022.Catp014001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Catp014001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Catp014001.ContentInformationType15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Catp014001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Enum ISO20022.Catp014001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Value ISO20022.Catp014001.CurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Catp014001.DataSetCategory7Code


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

## Value ISO20022.Catp014001.DetailedAmount13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp014001.DetailedAmount16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dontn|global::System.Collections.Generic.List<ISO20022.Catp014001.DetailedAmount13>||XmlElement()||
|+|Fees|global::System.Collections.Generic.List<ISO20022.Catp014001.DetailedAmount13>||XmlElement()||
|+|CshBckAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|AmtToDpst|Decimal||XmlElement()||
|+|AcctSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dontn""",Dontn),validElement(Dontn),validList("""Fees""",Fees),validElement(Fees),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Catp014001.DisplayCapabilities5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LineWidth|Decimal||XmlElement()||
|+|NbOfLines|Decimal||XmlElement()||
|+|AvlblFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Dstn|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Dstn""",Dstn))|

---

## Type ISO20022.Catp014001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMDpstCmpltnAdvc|ISO20022.Catp014001.ATMDepositCompletionAdviceV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMDpstCmpltnAdvc))|

---

## Value ISO20022.Catp014001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Catp014001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Catp014001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Catp014001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Catp014001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catp014001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Catp014001.FailureReason9Code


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

## Value ISO20022.Catp014001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Catp014001.GenericInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Catp014001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Catp014001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Catp014001.Header32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Catp014001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|Decimal||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Catp014001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Catp014001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Catp014001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Catp014001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catp014001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Catp014001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Catp014001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catp014001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Catp014001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Catp014001.MessageFunction11Code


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

## Value ISO20022.Catp014001.NameAndAddress3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Catp014001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Catp014001.OutputFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Enum ISO20022.Catp014001.OutputFormat2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||SREF|Int32||XmlEnum("""SREF""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Value ISO20022.Catp014001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Catp014001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Catp014001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.PartyIdentification177Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Catp014001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Enum ISO20022.Catp014001.PartyType12Code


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

## Enum ISO20022.Catp014001.PartyType16Code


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

## Value ISO20022.Catp014001.PaymentCard37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ElctrncPrsBal|ISO20022.Catp014001.CurrencyAndAmount||XmlElement()||
|+|CardCcyCd|String||XmlElement()||
|+|CardCtryCd|String||XmlElement()||
|+|PlainCardData|ISO20022.Catp014001.PlainCardData24||XmlElement()||
|+|PrtctdCardData|ISO20022.Catp014001.ContentInformationType10||XmlElement()||
|+|FllbckInd|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ElctrncPrsBal),validPattern("""CardCcyCd""",CardCcyCd,"""[a-zA-Z0-9]{3)"""),validElement(PlainCardData),validElement(PrtctdCardData))|

---

## Value ISO20022.Catp014001.PlainCardData24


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

## Value ISO20022.Catp014001.PointOfInteractionCapabilities10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RctPrtg|String||XmlElement()||
|+|IntractvTxs|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MsgCpblties|global::System.Collections.Generic.List<ISO20022.Catp014001.DisplayCapabilities5>||XmlElement()||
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

## Value ISO20022.Catp014001.PostalAddress1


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

## Value ISO20022.Catp014001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Catp014001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Catp014001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catp014001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Catp014001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Catp014001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Catp014001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catp014001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Catp014001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Catp014001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp014001.Response12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ASUP|Int32||XmlEnum("""ASUP""")||
||PART|Int32||XmlEnum("""PART""")||
||DECL|Int32||XmlEnum("""DECL""")||
||APPR|Int32||XmlEnum("""APPR""")||

---

## Value ISO20022.Catp014001.ResponseType12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.ResponseType8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
|+|Cdfctn|String||XmlElement()||
|+|RspndrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp014001.ResultDetail5Code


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

## Value ISO20022.Catp014001.SimpleIdentificationInformation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.TerminalHosting1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Ctgy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Catp014001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Enum ISO20022.Catp014001.TransactionEnvironment2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||

---

## Enum ISO20022.Catp014001.TransactionEnvironment3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||BRCH|Int32||XmlEnum("""BRCH""")||

---

## Value ISO20022.Catp014001.TransactionIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRef|String||XmlElement()||
|+|HstTxDtTm|DateTime||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.TransactionVerificationResult5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnTkn|String||XmlElement()||
|+|AddtlRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|VrfctnNtty|String||XmlElement()||
|+|Mtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catp014001.UTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|Decimal||XmlElement()||
|+|UTMEstwrd|Decimal||XmlElement()||
|+|UTMZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catp014001.UserInterface5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRDO|Int32||XmlEnum("""CRDO""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||CDSP|Int32||XmlEnum("""CDSP""")||

---

## Enum ISO20022.Catp014001.Verification1Code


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

