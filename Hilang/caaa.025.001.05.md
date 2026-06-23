# caaa.025.001.05
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05 {
        # SctyTrlr  : ISO20022.Caaa025001.ContentInformationType37
        # RptRspn  : ISO20022.Caaa025001.ReportResponse8
        # Hdr  : ISO20022.Caaa025001.Header70
    }
    ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05 *-- ISO20022.Caaa025001.ContentInformationType37
    ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05 *-- ISO20022.Caaa025001.ReportResponse8
    ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05 *-- ISO20022.Caaa025001.Header70
    class ISO20022.Caaa025001.AccountIdentification4Choice {
        + Othr  : ISO20022.Caaa025001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Caaa025001.AccountIdentification4Choice *-- ISO20022.Caaa025001.GenericAccountIdentification1
    class ISO20022.Caaa025001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.Acquirer10 {
        + ParamsVrsn  : String
        + Id  : ISO20022.Caaa025001.GenericIdentification177
    }
    ISO20022.Caaa025001.Acquirer10 *-- ISO20022.Caaa025001.GenericIdentification177
    class ISO20022.Caaa025001.Action17 {
        + TmCond  : ISO20022.Caaa025001.ProcessTiming6
        + Rtry  : ISO20022.Caaa025001.ProcessRetry3
        + RmotAccs  : ISO20022.Caaa025001.NetworkParameters7
        + MsgToPres  : ISO20022.Caaa025001.ActionMessage11
        + ActnTp  : String
    }
    ISO20022.Caaa025001.Action17 *-- ISO20022.Caaa025001.ProcessTiming6
    ISO20022.Caaa025001.Action17 *-- ISO20022.Caaa025001.ProcessRetry3
    ISO20022.Caaa025001.Action17 *-- ISO20022.Caaa025001.NetworkParameters7
    ISO20022.Caaa025001.Action17 *-- ISO20022.Caaa025001.ActionMessage11
    class ISO20022.Caaa025001.ActionMessage11 {
        + MinDispTm  : Decimal
        + RspnReqrdFlg  : String
        + OutptBrcd  : ISO20022.Caaa025001.OutputBarcode2
        + MsgCnttSgntr  : ISO20022.Caaa025001.ContentInformationType38
        + MsgCntt  : String
        + Frmt  : String
        + InfQlfr  : String
        + MsgDstn  : String
    }
    ISO20022.Caaa025001.ActionMessage11 *-- ISO20022.Caaa025001.OutputBarcode2
    ISO20022.Caaa025001.ActionMessage11 *-- ISO20022.Caaa025001.ContentInformationType38
    class ISO20022.Caaa025001.ActionType15Code {
        NCOF = 
        DNTA = 
        TALT = 
        ACUP = 
        STOR = 
        STAR = 
        CHDA = 
        CDCV = 
        PINQ = 
        FLFW = 
        DCCQ = 
        RQDT = 
        RFRL = 
        PRNT = 
        PINR = 
        PINL = 
        RQID = 
        NOVR = 
        DISP = 
        CPTR = 
        BUSY = 
    }
    class ISO20022.Caaa025001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Caaa025001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Caaa025001.AddressType3Choice {
        + Prtry  : ISO20022.Caaa025001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Caaa025001.AddressType3Choice *-- ISO20022.Caaa025001.GenericIdentification30
    class ISO20022.Caaa025001.AddressVerification1 {
        + PstlCdDgts  : String
        + AdrDgts  : String
    }
    class ISO20022.Caaa025001.AggregationTransaction3 {
        + IndvPmt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.DetailedAmount21~
        + NbOfPmts  : Decimal
        + LastPmtDtTm  : DateTime
        + FrstPmtDtTm  : DateTime
    }
    ISO20022.Caaa025001.AggregationTransaction3 *-- ISO20022.Caaa025001.DetailedAmount21
    class ISO20022.Caaa025001.Algorithm26Code {
        SMS3 = 
        SHK2 = 
        SHK1 = 
        SH35 = 
        SH33 = 
        SH32 = 
        SH31 = 
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Caaa025001.Algorithm27Code {
        S34R = 
        S34C = 
        CCA3 = 
        CCA2 = 
        CCA1 = 
        MCS3 = 
        CM33 = 
        CM32 = 
        CM31 = 
        CMA2 = 
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Caaa025001.Algorithm28Code {
        SM4R = 
        SM4C = 
        UKA3 = 
        UKA1 = 
        SD5C = 
        E36R = 
        E36C = 
        E3DR = 
        EA2R = 
        EA9R = 
        EA5R = 
        N108 = 
        DA25 = 
        DA19 = 
        DA12 = 
        EA5C = 
        EA9C = 
        UKA2 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caaa025001.Algorithm29Code {
        S2S3 = 
        SM25 = 
        SM23 = 
        SM35 = 
        SM32 = 
        SM33 = 
        SM22 = 
        DD25 = 
        DD23 = 
        DD35 = 
        DD33 = 
        DD32 = 
        DD22 = 
        EO25 = 
        EO23 = 
        EO35 = 
        EO22 = 
        EO32 = 
        EF25 = 
        EO33 = 
        EF23 = 
        EF35 = 
        EF33 = 
        EF22 = 
        EF32 = 
        ED22 = 
        ES25 = 
        ES23 = 
        ES35 = 
        ES33 = 
        ES32 = 
        ES22 = 
        ED25 = 
        ED23 = 
        ED35 = 
        ED33 = 
        ED32 = 
        ERS3 = 
        RPSS = 
        ERS1 = 
        ERS2 = 
    }
    class ISO20022.Caaa025001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Caaa025001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Caaa025001.AlgorithmIdentification31 {
        + Param  : ISO20022.Caaa025001.Parameter7
        + Algo  : String
    }
    ISO20022.Caaa025001.AlgorithmIdentification31 *-- ISO20022.Caaa025001.Parameter7
    class ISO20022.Caaa025001.AlgorithmIdentification32 {
        + Param  : ISO20022.Caaa025001.Parameter12
        + Algo  : String
    }
    ISO20022.Caaa025001.AlgorithmIdentification32 *-- ISO20022.Caaa025001.Parameter12
    class ISO20022.Caaa025001.AlgorithmIdentification33 {
        + Param  : ISO20022.Caaa025001.Parameter16
        + Algo  : String
    }
    ISO20022.Caaa025001.AlgorithmIdentification33 *-- ISO20022.Caaa025001.Parameter16
    class ISO20022.Caaa025001.AlgorithmIdentification34 {
        + Param  : ISO20022.Caaa025001.Parameter18
        + Algo  : String
    }
    ISO20022.Caaa025001.AlgorithmIdentification34 *-- ISO20022.Caaa025001.Parameter18
    class ISO20022.Caaa025001.AlgorithmIdentification35 {
        + Param  : ISO20022.Caaa025001.Parameter17
        + Algo  : String
    }
    ISO20022.Caaa025001.AlgorithmIdentification35 *-- ISO20022.Caaa025001.Parameter17
    class ISO20022.Caaa025001.AlgorithmIdentification36 {
        + Algo  : String
    }
    class ISO20022.Caaa025001.Amount5 {
        + Sgn  : String
        + Amt  : Decimal
    }
    class ISO20022.Caaa025001.AmountAndDirection93 {
        + Sgn  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Caaa025001.AmountUnit1Code {
        POIN = 
        MONE = 
    }
    class ISO20022.Caaa025001.AttendanceContext1Code {
        UATT = 
        SATT = 
        ATTD = 
    }
    class ISO20022.Caaa025001.AttendanceContext2Code {
        SELF = 
        FULL = 
        CUST = 
        CARR = 
        ATTL = 
    }
    class ISO20022.Caaa025001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Caaa025001.AuthenticatedData10 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Caaa025001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Caaa025001.AlgorithmIdentification31
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Recipient15Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.AuthenticatedData10 *-- ISO20022.Caaa025001.EncapsulatedContent3
    ISO20022.Caaa025001.AuthenticatedData10 *-- ISO20022.Caaa025001.AlgorithmIdentification31
    ISO20022.Caaa025001.AuthenticatedData10 *-- ISO20022.Caaa025001.Recipient15Choice
    class ISO20022.Caaa025001.AuthenticationEntity2Code {
        TRML = 
        ISSR = 
        ACQR = 
        MERC = 
        AGNT = 
        ICCD = 
    }
    class ISO20022.Caaa025001.AuthenticationMethod6Code {
        TOKP = 
        FPIN = 
        MANU = 
        ADDS = 
        CSEC = 
        PSVE = 
        CSCV = 
        CRYP = 
        CDHI = 
        BIOM = 
        ADDB = 
        CPSG = 
        SNCT = 
        SCNL = 
        SCRT = 
        PSWD = 
        PPSG = 
        NPIN = 
    }
    class ISO20022.Caaa025001.AuthenticationMethod8Code {
        UKNW = 
        TOKN = 
        CPSG = 
        ADDS = 
        SNCT = 
        CSEC = 
        SCNL = 
        SCRT = 
        TOKP = 
        PSWD = 
        PSVE = 
        PPSG = 
        OTHR = 
        NPIN = 
        FPIN = 
        MOBL = 
        MERC = 
        MANU = 
        CSCV = 
        CRYP = 
        CDHI = 
        BIOM = 
        BYPS = 
        ADDB = 
        TOKA = 
    }
    class ISO20022.Caaa025001.AuthenticationResult1Code {
        UCRP = 
        CRPT = 
        AUTH = 
        CARD = 
        MRCH = 
        DENY = 
    }
    class ISO20022.Caaa025001.AuthorisationResult17 {
        + TMSTrggr  : ISO20022.Caaa025001.TMSTrigger1
        + CmpltnReqrd  : String
        + AuthstnCd  : String
        + RspnToAuthstn  : ISO20022.Caaa025001.ResponseType10
        + AuthstnNtty  : ISO20022.Caaa025001.GenericIdentification90
    }
    ISO20022.Caaa025001.AuthorisationResult17 *-- ISO20022.Caaa025001.TMSTrigger1
    ISO20022.Caaa025001.AuthorisationResult17 *-- ISO20022.Caaa025001.ResponseType10
    ISO20022.Caaa025001.AuthorisationResult17 *-- ISO20022.Caaa025001.GenericIdentification90
    class ISO20022.Caaa025001.AuthorisationResult18 {
        + AuthstnCd  : String
        + RspnToAuthstn  : ISO20022.Caaa025001.ResponseType10
        + AuthstnNtty  : ISO20022.Caaa025001.GenericIdentification90
    }
    ISO20022.Caaa025001.AuthorisationResult18 *-- ISO20022.Caaa025001.ResponseType10
    ISO20022.Caaa025001.AuthorisationResult18 *-- ISO20022.Caaa025001.GenericIdentification90
    class ISO20022.Caaa025001.BalanceInquiryResponse6 {
        + Rct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PaymentReceipt6~
        + StordValAcct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.StoredValueAccount2~
        + LltyAcct  : ISO20022.Caaa025001.LoyaltyAccount3
        + PmtAcct  : ISO20022.Caaa025001.PaymentAccount3
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.BalanceInquiryResponse6 *-- ISO20022.Caaa025001.PaymentReceipt6
    ISO20022.Caaa025001.BalanceInquiryResponse6 *-- ISO20022.Caaa025001.StoredValueAccount2
    ISO20022.Caaa025001.BalanceInquiryResponse6 *-- ISO20022.Caaa025001.LoyaltyAccount3
    ISO20022.Caaa025001.BalanceInquiryResponse6 *-- ISO20022.Caaa025001.PaymentAccount3
    ISO20022.Caaa025001.BalanceInquiryResponse6 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.BalanceInquiryResponse6 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.BarcodeType1Code {
        UPCA = 
        P417 = 
        EAN8 = 
        EA13 = 
        C039 = 
        C025 = 
        C128 = 
        COQR = 
    }
    class ISO20022.Caaa025001.BatchResponse7 {
        + PrfrmdTx  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PerformedTransaction7~
        + POIBtchId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleBtchId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.BatchResponse7 *-- ISO20022.Caaa025001.PerformedTransaction7
    ISO20022.Caaa025001.BatchResponse7 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.BatchResponse7 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.BinRange1 {
        + HghrBin  : String
        + LwrBin  : String
    }
    class ISO20022.Caaa025001.BusinessArea2Code {
        TOPT = 
        EOPT = 
        TKNF = 
        PPAY = 
        AIBD = 
    }
    class ISO20022.Caaa025001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Caaa025001.CapturedSignature1 {
        + AddtlInf  : String
        + ImgRef  : String
        + ImgData  : String
        + ImgFrmt  : String
    }
    class ISO20022.Caaa025001.CardAccountType3Code {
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
    class ISO20022.Caaa025001.CardAcquisitionResponse3 {
        + CstmrOrdr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CustomerOrder1~
        + LltyAcct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.LoyaltyAccount3~
        + CstmrLang  : String
        + PmtBrnd  : global::System.Collections.Generic.List~String~
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.CardAcquisitionResponse3 *-- ISO20022.Caaa025001.CustomerOrder1
    ISO20022.Caaa025001.CardAcquisitionResponse3 *-- ISO20022.Caaa025001.LoyaltyAccount3
    ISO20022.Caaa025001.CardAcquisitionResponse3 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.CardAcquisitionResponse3 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.CardDataReading5Code {
        CDFL = 
        ECTL = 
        CTLS = 
        DFLE = 
        CICC = 
        MGST = 
        BRCD = 
        PHYS = 
        TAGC = 
    }
    class ISO20022.Caaa025001.CardDataReading8Code {
        OPTC = 
        QRCD = 
        UNKW = 
        SICC = 
        CDFL = 
        ECTL = 
        CTLS = 
        DFLE = 
        CICC = 
        MGST = 
        BRCD = 
        PHYS = 
        TAGC = 
    }
    class ISO20022.Caaa025001.CardFallback1Code {
        NFLB = 
        SFLB = 
        FFLB = 
    }
    class ISO20022.Caaa025001.CardIdentificationType1Code {
        UUID = 
        PRIV = 
        CPAN = 
        PHON = 
        ISO2 = 
        BARC = 
        ACCT = 
    }
    class ISO20022.Caaa025001.CardPaymentEnvironment81 {
        + SaleEnvt  : ISO20022.Caaa025001.RetailerSaleEnvironment2
        + PrtctdCrdhldrData  : ISO20022.Caaa025001.ContentInformationType40
        + Crdhldr  : ISO20022.Caaa025001.Cardholder21
        + MrchntTkn  : ISO20022.Caaa025001.MerchantToken2
        + PmtTkn  : ISO20022.Caaa025001.Token1
        + Wllt  : ISO20022.Caaa025001.CustomerDevice3
        + CstmrDvc  : ISO20022.Caaa025001.CustomerDevice3
        + LltyAcct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.LoyaltyAccount3~
        + StordValAcct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.StoredValueAccount2~
        + Chck  : ISO20022.Caaa025001.Check1
        + Card  : ISO20022.Caaa025001.PaymentCard35
        + POI  : ISO20022.Caaa025001.PointOfInteraction15
        + Mrchnt  : ISO20022.Caaa025001.Organisation41
        + SvcPrvdr  : ISO20022.Caaa025001.Acquirer10
        + Acqrr  : ISO20022.Caaa025001.Acquirer10
    }
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.RetailerSaleEnvironment2
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.ContentInformationType40
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.Cardholder21
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.MerchantToken2
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.Token1
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.CustomerDevice3
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.CustomerDevice3
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.LoyaltyAccount3
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.StoredValueAccount2
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.Check1
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.PaymentCard35
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.PointOfInteraction15
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.Organisation41
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.Acquirer10
    ISO20022.Caaa025001.CardPaymentEnvironment81 *-- ISO20022.Caaa025001.Acquirer10
    class ISO20022.Caaa025001.CardPaymentServiceType12Code {
        CIDD = 
        CAFL = 
        CAFT = 
        UNLD = 
        VALC = 
        RESA = 
        RFND = 
        QUCH = 
        PINC = 
        ORCR = 
        LOAD = 
        DEFR = 
        CSHD = 
        CSHW = 
        CAVR = 
        CAFH = 
        CRDP = 
        CACT = 
        BALC = 
    }
    class ISO20022.Caaa025001.CardPaymentServiceType15Code {
        DFCL = 
        GOPT = 
        RREC = 
        FREC = 
        ARES = 
        PRES = 
        URES = 
        IRES = 
    }
    class ISO20022.Caaa025001.CardPaymentServiceType16Code {
        PPMS = 
        CAFL = 
        CAFT = 
        UNLD = 
        VALC = 
        RESA = 
        RFND = 
        QUCH = 
        PINC = 
        ORCR = 
        LOAD = 
        DEFR = 
        CSHD = 
        CSHW = 
        CAVR = 
        CAFH = 
        CRDP = 
        CACT = 
        BALC = 
    }
    class ISO20022.Caaa025001.CardPaymentServiceType9Code {
        NRFD = 
        INST = 
        CSHB = 
        INSA = 
        INSI = 
        VCAU = 
        SOAF = 
        RECP = 
        PUCO = 
        NRES = 
        LOYT = 
        GRTT = 
        DCCV = 
        AGGR = 
    }
    class ISO20022.Caaa025001.CardPaymentToken5 {
        + TknInittdInd  : String
        + TknAssrncMtd  : String
        + TknAssrncData  : String
        + TknAssrncLvl  : Decimal
        + TknRqstr  : ISO20022.Caaa025001.PaymentTokenIdentifiers1
        + TknChrtc  : global::System.Collections.Generic.List~String~
        + TknXpryDt  : String
        + CardSeqNb  : String
        + Tkn  : String
    }
    ISO20022.Caaa025001.CardPaymentToken5 *-- ISO20022.Caaa025001.PaymentTokenIdentifiers1
    class ISO20022.Caaa025001.CardPaymentTransaction131 {
        + CcyConvs  : ISO20022.Caaa025001.CurrencyConversion31
        + POIId  : ISO20022.Caaa025001.GenericIdentification32
        + TxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleRefId  : String
    }
    ISO20022.Caaa025001.CardPaymentTransaction131 *-- ISO20022.Caaa025001.CurrencyConversion31
    ISO20022.Caaa025001.CardPaymentTransaction131 *-- ISO20022.Caaa025001.GenericIdentification32
    ISO20022.Caaa025001.CardPaymentTransaction131 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.CardPaymentTransaction144 {
        + CcyConvsElgblty  : ISO20022.Caaa025001.CurrencyConversion29
        + Actn  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Action17~
        + PrtctdBal  : ISO20022.Caaa025001.ContentInformationType40
        + Bal  : ISO20022.Caaa025001.AmountAndDirection93
        + AddtlAvlblPdct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Product5~
        + NotAllwdPdctCd  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Product4~
        + AllwdPdctCd  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Product4~
        + AuthstnRslt  : ISO20022.Caaa025001.AuthorisationResult17
    }
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.CurrencyConversion29
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.Action17
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.ContentInformationType40
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.AmountAndDirection93
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.Product5
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.Product4
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.Product4
    ISO20022.Caaa025001.CardPaymentTransaction144 *-- ISO20022.Caaa025001.AuthorisationResult17
    class ISO20022.Caaa025001.CardPaymentTransactionDetails53 {
        + ICCRltdData  : String
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ExternallyDefinedData5~
        + TtlAuthrsdAmt  : Decimal
        + CmpltnSeqCntr  : Decimal
        + CmpltnSeqNb  : Decimal
        + ReSubmissnCntr  : Decimal
        + DlvryLctn  : String
        + SaleItm  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Product6~
        + PdctCdSetId  : String
        + AggtnTx  : ISO20022.Caaa025001.AggregationTransaction3
        + Rcrng  : ISO20022.Caaa025001.RecurringTransaction6
        + Instlmt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Instalment5~
        + CcyConvsRslt  : ISO20022.Caaa025001.CurrencyConversion30
        + AcctTp  : String
        + UattnddLvlCtgy  : String
        + OnLineRsn  : global::System.Collections.Generic.List~String~
        + VldtyDt  : DateTime
        + InvcAmt  : Decimal
        + AuthrsdAmt  : Decimal
        + ReqdAmt  : Decimal
        + DtldAmt  : ISO20022.Caaa025001.DetailedAmount15
        + AmtQlfr  : String
        + CmltvAmt  : Decimal
        + TtlAmt  : Decimal
        + Ccy  : String
    }
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.ExternallyDefinedData5
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.Product6
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.AggregationTransaction3
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.RecurringTransaction6
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.Instalment5
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.CurrencyConversion30
    ISO20022.Caaa025001.CardPaymentTransactionDetails53 *-- ISO20022.Caaa025001.DetailedAmount15
    class ISO20022.Caaa025001.CardProductType1Code {
        CONS = 
        COMM = 
    }
    class ISO20022.Caaa025001.Cardholder21 {
        + MobData  : global::System.Collections.Generic.List~ISO20022.Caaa025001.MobileData6~
        + PrsnlData  : String
        + TxVrfctnRslt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.TransactionVerificationResult4~
        + Authntcn  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CardholderAuthentication17~
        + Vhcl  : ISO20022.Caaa025001.Vehicle1
        + TripNb  : String
        + ShppgAdr  : ISO20022.Caaa025001.PostalAddress22
        + BllgAdr  : ISO20022.Caaa025001.PostalAddress22
        + Lang  : String
        + Nm  : String
        + Id  : ISO20022.Caaa025001.PersonIdentification15
    }
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.MobileData6
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.TransactionVerificationResult4
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.CardholderAuthentication17
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.Vehicle1
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.PostalAddress22
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.PostalAddress22
    ISO20022.Caaa025001.Cardholder21 *-- ISO20022.Caaa025001.PersonIdentification15
    class ISO20022.Caaa025001.CardholderAuthentication17 {
        + AuthntcnAddtlInf  : ISO20022.Caaa025001.ExternallyDefinedData5
        + AuthntcnRslt  : String
        + AuthntcnLvl  : String
        + AuthntcnTp  : String
        + AdrVrfctn  : ISO20022.Caaa025001.AddressVerification1
        + CrdhldrId  : ISO20022.Caaa025001.PersonIdentification15
        + CrdhldrOnLinePIN  : ISO20022.Caaa025001.OnLinePIN11
        + PrtctdAuthntcnVal  : ISO20022.Caaa025001.ContentInformationType40
        + AuthntcnVal  : String
        + AuthntcnXmptn  : String
        + AuthntcnMtd  : String
    }
    ISO20022.Caaa025001.CardholderAuthentication17 *-- ISO20022.Caaa025001.ExternallyDefinedData5
    ISO20022.Caaa025001.CardholderAuthentication17 *-- ISO20022.Caaa025001.AddressVerification1
    ISO20022.Caaa025001.CardholderAuthentication17 *-- ISO20022.Caaa025001.PersonIdentification15
    ISO20022.Caaa025001.CardholderAuthentication17 *-- ISO20022.Caaa025001.OnLinePIN11
    ISO20022.Caaa025001.CardholderAuthentication17 *-- ISO20022.Caaa025001.ContentInformationType40
    class ISO20022.Caaa025001.CardholderVerificationCapability4Code {
        OTHR = 
        NOVF = 
        NBIO = 
        SCEC = 
        PKIS = 
        NPIN = 
        FEPN = 
        FCPN = 
        FDSG = 
        FBIO = 
        FBIG = 
        MNVR = 
        MNSG = 
        CHDT = 
        APKI = 
    }
    class ISO20022.Caaa025001.CashAccount40 {
        + Prxy  : ISO20022.Caaa025001.ProxyAccountIdentification1
        + Nm  : String
        + Ccy  : String
        + Tp  : ISO20022.Caaa025001.CashAccountType2Choice
        + Id  : ISO20022.Caaa025001.AccountIdentification4Choice
    }
    ISO20022.Caaa025001.CashAccount40 *-- ISO20022.Caaa025001.ProxyAccountIdentification1
    ISO20022.Caaa025001.CashAccount40 *-- ISO20022.Caaa025001.CashAccountType2Choice
    ISO20022.Caaa025001.CashAccount40 *-- ISO20022.Caaa025001.AccountIdentification4Choice
    class ISO20022.Caaa025001.CashAccountType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.CategoryPurpose1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Caaa025001.RelativeDistinguishedName1~
    }
    ISO20022.Caaa025001.CertificateIssuer1 *-- ISO20022.Caaa025001.RelativeDistinguishedName1
    class ISO20022.Caaa025001.Check1 {
        + Ctry  : String
        + ChckTp  : String
        + ChckTrckData2  : ISO20022.Caaa025001.TrackData2
        + ChckCardNb  : String
        + ChckNb  : String
        + AcctNb  : String
        + BkId  : String
    }
    ISO20022.Caaa025001.Check1 *-- ISO20022.Caaa025001.TrackData2
    class ISO20022.Caaa025001.CheckType1Code {
        PERS = 
        PAYR = 
        GOVC = 
        BUSI = 
        BANK = 
    }
    class ISO20022.Caaa025001.Commission18 {
        + AddtlInf  : String
        + Rate  : Decimal
    }
    class ISO20022.Caaa025001.Commission19 {
        + AddtlInf  : String
        + Amt  : Decimal
    }
    class ISO20022.Caaa025001.CommunicationAddress9 {
        + AddtlCtctInf  : String
        + CstmrSvc  : String
        + Phne  : String
        + URLAdr  : String
        + Email  : String
        + PstlAdr  : ISO20022.Caaa025001.PostalAddress22
    }
    ISO20022.Caaa025001.CommunicationAddress9 *-- ISO20022.Caaa025001.PostalAddress22
    class ISO20022.Caaa025001.CommunicationCharacteristics5 {
        + PhysIntrfc  : ISO20022.Caaa025001.PhysicalInterfaceParameter1
        + Params  : ISO20022.Caaa025001.NetworkParameters7
        + Actv  : String
        + RmotPty  : global::System.Collections.Generic.List~String~
        + ComTp  : String
    }
    ISO20022.Caaa025001.CommunicationCharacteristics5 *-- ISO20022.Caaa025001.PhysicalInterfaceParameter1
    ISO20022.Caaa025001.CommunicationCharacteristics5 *-- ISO20022.Caaa025001.NetworkParameters7
    class ISO20022.Caaa025001.Contact13 {
        + PrefrdMtd  : String
        + Othr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.OtherContact1~
        + Dept  : String
        + Rspnsblty  : String
        + JobTitl  : String
        + EmailPurp  : String
        + EmailAdr  : String
        + URLAdr  : String
        + FaxNb  : String
        + MobNb  : String
        + PhneNb  : String
        + Nm  : String
        + NmPrfx  : String
    }
    ISO20022.Caaa025001.Contact13 *-- ISO20022.Caaa025001.OtherContact1
    class ISO20022.Caaa025001.ContentInformationType37 {
        + AuthntcdData  : ISO20022.Caaa025001.AuthenticatedData10
        + CnttTp  : String
    }
    ISO20022.Caaa025001.ContentInformationType37 *-- ISO20022.Caaa025001.AuthenticatedData10
    class ISO20022.Caaa025001.ContentInformationType38 {
        + SgndData  : ISO20022.Caaa025001.SignedData9
        + AuthntcdData  : ISO20022.Caaa025001.AuthenticatedData10
        + CnttTp  : String
    }
    ISO20022.Caaa025001.ContentInformationType38 *-- ISO20022.Caaa025001.SignedData9
    ISO20022.Caaa025001.ContentInformationType38 *-- ISO20022.Caaa025001.AuthenticatedData10
    class ISO20022.Caaa025001.ContentInformationType39 {
        + DgstdData  : ISO20022.Caaa025001.DigestedData6
        + SgndData  : ISO20022.Caaa025001.SignedData9
        + AuthntcdData  : ISO20022.Caaa025001.AuthenticatedData10
        + EnvlpdData  : ISO20022.Caaa025001.EnvelopedData11
        + CnttTp  : String
    }
    ISO20022.Caaa025001.ContentInformationType39 *-- ISO20022.Caaa025001.DigestedData6
    ISO20022.Caaa025001.ContentInformationType39 *-- ISO20022.Caaa025001.SignedData9
    ISO20022.Caaa025001.ContentInformationType39 *-- ISO20022.Caaa025001.AuthenticatedData10
    ISO20022.Caaa025001.ContentInformationType39 *-- ISO20022.Caaa025001.EnvelopedData11
    class ISO20022.Caaa025001.ContentInformationType40 {
        + EnvlpdData  : ISO20022.Caaa025001.EnvelopedData11
        + CnttTp  : String
    }
    ISO20022.Caaa025001.ContentInformationType40 *-- ISO20022.Caaa025001.EnvelopedData11
    class ISO20022.Caaa025001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Caaa025001.CreditTransferContext1 {
        + PrtctdCdtrAcct  : ISO20022.Caaa025001.ContentInformationType39
        + CdtrAcct  : ISO20022.Caaa025001.CashAccount40
        + Cdtr  : ISO20022.Caaa025001.PartyIdentification272
        + PrtctdDbtrAcct  : ISO20022.Caaa025001.ContentInformationType39
        + DbtrAcct  : ISO20022.Caaa025001.CashAccount40
        + Dbtr  : ISO20022.Caaa025001.PartyIdentification272
        + SysToNtfy  : String
        + WaitForNtfctnBfrEndg  : String
        + AutomtcNtfctnOfCshMvmnt  : String
    }
    ISO20022.Caaa025001.CreditTransferContext1 *-- ISO20022.Caaa025001.ContentInformationType39
    ISO20022.Caaa025001.CreditTransferContext1 *-- ISO20022.Caaa025001.CashAccount40
    ISO20022.Caaa025001.CreditTransferContext1 *-- ISO20022.Caaa025001.PartyIdentification272
    ISO20022.Caaa025001.CreditTransferContext1 *-- ISO20022.Caaa025001.ContentInformationType39
    ISO20022.Caaa025001.CreditTransferContext1 *-- ISO20022.Caaa025001.CashAccount40
    ISO20022.Caaa025001.CreditTransferContext1 *-- ISO20022.Caaa025001.PartyIdentification272
    class ISO20022.Caaa025001.CryptographicKey18 {
        + AddtlMgmtInf  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericInformation1~
        + KeyChckVal  : String
        + PrtctdCmpntWthAuthrsdAccs  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ContentInformationType39~
        + CmpntWthAuthrsdAccs  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericIdentification186~
        + KeyVal  : ISO20022.Caaa025001.ContentInformationType39
        + DeactvtnDt  : DateTime
        + ActvtnDt  : DateTime
        + Fctn  : global::System.Collections.Generic.List~String~
        + Tp  : String
        + Vrsn  : String
        + ItmNb  : String
        + SctyPrfl  : String
        + Nm  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Caaa025001.CryptographicKey18 *-- ISO20022.Caaa025001.GenericInformation1
    ISO20022.Caaa025001.CryptographicKey18 *-- ISO20022.Caaa025001.ContentInformationType39
    ISO20022.Caaa025001.CryptographicKey18 *-- ISO20022.Caaa025001.GenericIdentification186
    ISO20022.Caaa025001.CryptographicKey18 *-- ISO20022.Caaa025001.ContentInformationType39
    class ISO20022.Caaa025001.CryptographicKeyType3Code {
        EDE4 = 
        AES5 = 
        AES9 = 
        DKP9 = 
        EDE3 = 
        AES2 = 
    }
    class ISO20022.Caaa025001.CurrencyConversion29 {
        + DclrtnDtls  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ActionMessage11~
        + MrkUpDtls  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Commission18~
        + ComssnDtls  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Commission19~
        + OrgnlAmt  : ISO20022.Caaa025001.OriginalAmountDetails1
        + AplblBinRg  : global::System.Collections.Generic.List~ISO20022.Caaa025001.BinRange1~
        + SrcCcy  : ISO20022.Caaa025001.CurrencyDetails2
        + VldUntil  : DateTime
        + VldFr  : DateTime
        + QtnDt  : DateTime
        + NvrtdXchgRate  : Decimal
        + XchgRate  : Decimal
        + RsltgAmt  : Decimal
        + TrgtCcy  : ISO20022.Caaa025001.CurrencyDetails3
        + CcyConvsId  : String
    }
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.ActionMessage11
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.Commission18
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.Commission19
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.OriginalAmountDetails1
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.BinRange1
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.CurrencyDetails2
    ISO20022.Caaa025001.CurrencyConversion29 *-- ISO20022.Caaa025001.CurrencyDetails3
    class ISO20022.Caaa025001.CurrencyConversion30 {
        + Convs  : ISO20022.Caaa025001.CurrencyConversion29
        + AccptdByCrdhldr  : String
    }
    ISO20022.Caaa025001.CurrencyConversion30 *-- ISO20022.Caaa025001.CurrencyConversion29
    class ISO20022.Caaa025001.CurrencyConversion31 {
        + ConvsDtls  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CurrencyConversion29~
        + RsltRsn  : String
        + Rslt  : String
    }
    ISO20022.Caaa025001.CurrencyConversion31 *-- ISO20022.Caaa025001.CurrencyConversion29
    class ISO20022.Caaa025001.CurrencyConversionResponse3Code {
        CATG = 
        REST = 
        NDCC = 
        IRAT = 
        IPRD = 
        IMER = 
        ICRD = 
        DCCA = 
        ODCC = 
    }
    class ISO20022.Caaa025001.CurrencyDetails2 {
        + Nm  : String
        + Dcml  : Decimal
        + NmrcCd  : String
        + AlphaCd  : String
    }
    class ISO20022.Caaa025001.CurrencyDetails3 {
        + Nm  : String
        + Dcml  : Decimal
        + NmrcCd  : String
        + AlphaCd  : String
    }
    class ISO20022.Caaa025001.CustomerDevice3 {
        + Prvdr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.CustomerOrder1 {
        + AddtlInf  : String
        + AccsdBy  : String
        + Ccy  : String
        + CurAmt  : Decimal
        + FrcstdAmt  : Decimal
        + Unit  : String
        + EndDt  : DateTime
        + StartDt  : DateTime
        + OpnOrdrStat  : String
        + SaleRefId  : String
        + CstmrOrdrId  : String
    }
    class ISO20022.Caaa025001.DateAndPlaceOfBirth1 {
        + CtryOfBirth  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + BirthDt  : DateTime
    }
    class ISO20022.Caaa025001.DetailedAmount15 {
        + Srchrg  : global::System.Collections.Generic.List~ISO20022.Caaa025001.DetailedAmount4~
        + ValAddedTax  : global::System.Collections.Generic.List~ISO20022.Caaa025001.DetailedAmount4~
        + Rbt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.DetailedAmount4~
        + Fees  : global::System.Collections.Generic.List~ISO20022.Caaa025001.DetailedAmount4~
        + Grtty  : Decimal
        + CshBck  : Decimal
        + AmtGoodsAndSvcs  : Decimal
    }
    ISO20022.Caaa025001.DetailedAmount15 *-- ISO20022.Caaa025001.DetailedAmount4
    ISO20022.Caaa025001.DetailedAmount15 *-- ISO20022.Caaa025001.DetailedAmount4
    ISO20022.Caaa025001.DetailedAmount15 *-- ISO20022.Caaa025001.DetailedAmount4
    ISO20022.Caaa025001.DetailedAmount15 *-- ISO20022.Caaa025001.DetailedAmount4
    class ISO20022.Caaa025001.DetailedAmount21 {
        + Labl  : String
        + ICCRltdData  : String
        + CardDataNtryMd  : String
        + DtTm  : DateTime
        + Amt  : Decimal
    }
    class ISO20022.Caaa025001.DetailedAmount4 {
        + Labl  : String
        + Amt  : Decimal
    }
    class ISO20022.Caaa025001.DigestedData6 {
        + Dgst  : String
        + NcpsltdCntt  : ISO20022.Caaa025001.EncapsulatedContent3
        + DgstAlgo  : ISO20022.Caaa025001.AlgorithmIdentification36
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.DigestedData6 *-- ISO20022.Caaa025001.EncapsulatedContent3
    ISO20022.Caaa025001.DigestedData6 *-- ISO20022.Caaa025001.AlgorithmIdentification36
    class ISO20022.Caaa025001.DirectDebitContext1 {
        + MndtRltdInf  : ISO20022.Caaa025001.MandateRelatedInformation17
        + PrtctdCdtrAcct  : ISO20022.Caaa025001.ContentInformationType39
        + CdtrAcct  : ISO20022.Caaa025001.CashAccount40
        + Cdtr  : ISO20022.Caaa025001.PartyIdentification272
        + PrtctdDbtrAcct  : ISO20022.Caaa025001.ContentInformationType39
        + DbtrAcct  : ISO20022.Caaa025001.CashAccount40
        + Dbtr  : ISO20022.Caaa025001.PartyIdentification272
    }
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.MandateRelatedInformation17
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.ContentInformationType39
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.CashAccount40
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.PartyIdentification272
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.ContentInformationType39
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.CashAccount40
    ISO20022.Caaa025001.DirectDebitContext1 *-- ISO20022.Caaa025001.PartyIdentification272
    class ISO20022.Caaa025001.DisplayCapabilities4 {
        + AvlblLang  : global::System.Collections.Generic.List~String~
        + LineWidth  : Decimal
        + NbOfLines  : Decimal
        + AvlblFrmt  : global::System.Collections.Generic.List~String~
        + Dstn  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Caaa025001.DocumentType7Code {
        VCHR = 
        RPIN = 
        SRCP = 
        HRCP = 
        CRCP = 
        JNRL = 
    }
    class ISO20022.Caaa025001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Caaa025001.EncryptedContent7 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Caaa025001.AlgorithmIdentification32
        + CnttTp  : String
    }
    ISO20022.Caaa025001.EncryptedContent7 *-- ISO20022.Caaa025001.AlgorithmIdentification32
    class ISO20022.Caaa025001.EncryptionFormat2Code {
        I238 = 
        TR34 = 
        TR31 = 
    }
    class ISO20022.Caaa025001.EnvelopedData11 {
        + NcrptdCntt  : ISO20022.Caaa025001.EncryptedContent7
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Recipient15Choice~
        + OrgtrInf  : ISO20022.Caaa025001.OriginatorInformation1
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.EnvelopedData11 *-- ISO20022.Caaa025001.EncryptedContent7
    ISO20022.Caaa025001.EnvelopedData11 *-- ISO20022.Caaa025001.Recipient15Choice
    ISO20022.Caaa025001.EnvelopedData11 *-- ISO20022.Caaa025001.OriginatorInformation1
    class ISO20022.Caaa025001.Exemption1Code {
        TMBE = 
        PKGE = 
        TRAE = 
        SCAD = 
        SCPE = 
        RECP = 
        MINT = 
        LOWA = 
    }
    class ISO20022.Caaa025001.ExternallyDefinedData5 {
        + Tp  : String
        + PrtctdVal  : ISO20022.Caaa025001.ContentInformationType39
        + Val  : String
        + Id  : String
    }
    ISO20022.Caaa025001.ExternallyDefinedData5 *-- ISO20022.Caaa025001.ContentInformationType39
    class ISO20022.Caaa025001.Frequency3Code {
        TEND = 
        DAIL = 
        WEEK = 
        MIAN = 
        QURT = 
        MNTH = 
        YEAR = 
    }
    class ISO20022.Caaa025001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Caaa025001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Caaa025001.GenericAccountIdentification1 *-- ISO20022.Caaa025001.AccountSchemeName1Choice
    class ISO20022.Caaa025001.GenericIdentification176 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericIdentification177 {
        + Glctn  : ISO20022.Caaa025001.Geolocation1
        + RmotAccs  : ISO20022.Caaa025001.NetworkParameters7
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    ISO20022.Caaa025001.GenericIdentification177 *-- ISO20022.Caaa025001.Geolocation1
    ISO20022.Caaa025001.GenericIdentification177 *-- ISO20022.Caaa025001.NetworkParameters7
    class ISO20022.Caaa025001.GenericIdentification186 {
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericIdentification32 {
        + ShrtNm  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericIdentification4 {
        + IdTp  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericIdentification48 {
        + Issr  : String
        + Vrsn  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericIdentification90 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caaa025001.GenericInformation1 {
        + Val  : String
        + Nm  : String
    }
    class ISO20022.Caaa025001.GenericOrganisationIdentification3 {
        + Issr  : String
        + SchmeNm  : ISO20022.Caaa025001.OrganisationIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Caaa025001.GenericOrganisationIdentification3 *-- ISO20022.Caaa025001.OrganisationIdentificationSchemeName1Choice
    class ISO20022.Caaa025001.GenericPersonIdentification2 {
        + Issr  : String
        + SchmeNm  : ISO20022.Caaa025001.PersonIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Caaa025001.GenericPersonIdentification2 *-- ISO20022.Caaa025001.PersonIdentificationSchemeName1Choice
    class ISO20022.Caaa025001.Geolocation1 {
        + UTMCordints  : ISO20022.Caaa025001.GeolocationUTMCoordinates1
        + GeogcCordints  : ISO20022.Caaa025001.GeolocationGeographicCoordinates1
    }
    ISO20022.Caaa025001.Geolocation1 *-- ISO20022.Caaa025001.GeolocationUTMCoordinates1
    ISO20022.Caaa025001.Geolocation1 *-- ISO20022.Caaa025001.GeolocationGeographicCoordinates1
    class ISO20022.Caaa025001.GeolocationGeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Caaa025001.GeolocationUTMCoordinates1 {
        + UTMNrthwrd  : String
        + UTMEstwrd  : String
        + UTMZone  : String
    }
    class ISO20022.Caaa025001.GracePeriod1 {
        + OthrUnitTp  : String
        + UnitTp  : String
        + Tm  : String
    }
    class ISO20022.Caaa025001.GracePeriodUnitType1Code {
        DAYS = 
        MNTH = 
        OTHN = 
        OTHP = 
        PMTS = 
        WEKS = 
    }
    class ISO20022.Caaa025001.Header70 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Traceability8~
        + RcptPty  : ISO20022.Caaa025001.GenericIdentification177
        + InitgPty  : ISO20022.Caaa025001.GenericIdentification176
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : Decimal
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Caaa025001.Header70 *-- ISO20022.Caaa025001.Traceability8
    ISO20022.Caaa025001.Header70 *-- ISO20022.Caaa025001.GenericIdentification177
    ISO20022.Caaa025001.Header70 *-- ISO20022.Caaa025001.GenericIdentification176
    class ISO20022.Caaa025001.InformationQualify1Code {
        VCHR = 
        STAT = 
        SOND = 
        RCPT = 
        POIR = 
        INPT = 
        ERRO = 
        DOCT = 
        DISP = 
        CUSA = 
    }
    class ISO20022.Caaa025001.Instalment5 {
        + PlanNtce  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ActionMessage11~
        + GracePrd  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GracePeriod1~
        + IntrstRate  : global::System.Collections.Generic.List~ISO20022.Caaa025001.InterestRateDetails1~
        + DtldChrgs  : global::System.Collections.Generic.List~ISO20022.Caaa025001.InstalmentAmountDetails1~
        + Chrgs  : Decimal
        + LastAmt  : Decimal
        + SbsqntAmt  : Decimal
        + FrstAmt  : Decimal
        + TtlAmt  : ISO20022.Caaa025001.ActiveCurrencyAndAmount
        + FrstPmtDt  : DateTime
        + TtlNbOfPmts  : Decimal
        + InstlmtPrd  : Decimal
        + PrdUnit  : String
        + SeqNb  : Decimal
        + PlanOwnr  : String
        + PlanId  : String
        + InstlmtPlan  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caaa025001.Instalment5 *-- ISO20022.Caaa025001.ActionMessage11
    ISO20022.Caaa025001.Instalment5 *-- ISO20022.Caaa025001.GracePeriod1
    ISO20022.Caaa025001.Instalment5 *-- ISO20022.Caaa025001.InterestRateDetails1
    ISO20022.Caaa025001.Instalment5 *-- ISO20022.Caaa025001.InstalmentAmountDetails1
    ISO20022.Caaa025001.Instalment5 *-- ISO20022.Caaa025001.ActiveCurrencyAndAmount
    class ISO20022.Caaa025001.InstalmentAmountDetails1 {
        + Pctg  : Decimal
        + Amt  : ISO20022.Caaa025001.Amount5
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Caaa025001.InstalmentAmountDetails1 *-- ISO20022.Caaa025001.Amount5
    class ISO20022.Caaa025001.InstalmentAmountDetailsType1Code {
        AFCO = 
        EXPN = 
        FEES = 
        FUNA = 
        INSU = 
        OTHC = 
        OTHN = 
        OTHP = 
        RQST = 
        TAXX = 
    }
    class ISO20022.Caaa025001.InstalmentPeriod1Code {
        ANNU = 
        MNTH = 
    }
    class ISO20022.Caaa025001.InstalmentPlan1Code {
        DFRI = 
        NQPM = 
        EQPM = 
    }
    class ISO20022.Caaa025001.InterestRate1Code {
        OTHP = 
        OTHN = 
        NTRT = 
        GSRT = 
    }
    class ISO20022.Caaa025001.InterestRateDetails1 {
        + Rate  : Decimal
        + Prd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Caaa025001.IssuerAndSerialNumber2 {
        + SrlNb  : String
        + Issr  : ISO20022.Caaa025001.CertificateIssuer1
    }
    ISO20022.Caaa025001.IssuerAndSerialNumber2 *-- ISO20022.Caaa025001.CertificateIssuer1
    class ISO20022.Caaa025001.KEK9 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caaa025001.AlgorithmIdentification32
        + KEKId  : ISO20022.Caaa025001.KEKIdentifier7
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.KEK9 *-- ISO20022.Caaa025001.AlgorithmIdentification32
    ISO20022.Caaa025001.KEK9 *-- ISO20022.Caaa025001.KEKIdentifier7
    class ISO20022.Caaa025001.KEKIdentifier7 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Caaa025001.KeyTransport10 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caaa025001.AlgorithmIdentification35
        + RcptId  : ISO20022.Caaa025001.Recipient13Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.KeyTransport10 *-- ISO20022.Caaa025001.AlgorithmIdentification35
    ISO20022.Caaa025001.KeyTransport10 *-- ISO20022.Caaa025001.Recipient13Choice
    class ISO20022.Caaa025001.KeyUsage1Code {
        KEYD = 
        KEYX = 
        KEYI = 
        KEYG = 
        PINV = 
        PIND = 
        PINE = 
        SUGV = 
        SIGG = 
        MACV = 
        MACG = 
        TRNX = 
        TRNI = 
        DDEC = 
        DENC = 
        DCPT = 
        ENCR = 
    }
    class ISO20022.Caaa025001.LocalInstrument2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.LocationCategory3Code {
        VNDG = 
        SSLE = 
        MSLE = 
        MPMP = 
        MPOI = 
        IPMP = 
        INDR = 
    }
    class ISO20022.Caaa025001.LocationCategory4Code {
        VIRT = 
        FIXD = 
        NMDC = 
        ABRD = 
    }
    class ISO20022.Caaa025001.LoyaltyAccount3 {
        + Bal  : Decimal
        + Ccy  : String
        + Unit  : String
        + OwnrNm  : String
        + Prvdr  : String
        + Brnd  : String
        + IdTp  : String
        + NtryMd  : String
        + LltyId  : String
    }
    class ISO20022.Caaa025001.LoyaltyAmount1 {
        + Amt  : Decimal
        + Ccy  : String
        + Unit  : String
    }
    class ISO20022.Caaa025001.LoyaltyHandling1Code {
        REQU = 
        PROP = 
        PRCS = 
        DENY = 
        ALLO = 
    }
    class ISO20022.Caaa025001.LoyaltyRebates1 {
        + SaleItmRbt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.SaleItemRebate1~
        + RbtLabl  : String
        + TtlRbt  : Decimal
    }
    ISO20022.Caaa025001.LoyaltyRebates1 *-- ISO20022.Caaa025001.SaleItemRebate1
    class ISO20022.Caaa025001.LoyaltyResponse3 {
        + Rslt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.LoyaltyResult3~
        + POIRcncltnId  : String
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.LoyaltyResponse3 *-- ISO20022.Caaa025001.LoyaltyResult3
    ISO20022.Caaa025001.LoyaltyResponse3 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.LoyaltyResponse3 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.LoyaltyResult3 {
        + Rbts  : ISO20022.Caaa025001.LoyaltyRebates1
        + SvrData  : ISO20022.Caaa025001.LoyaltyServerData1
        + Amt  : ISO20022.Caaa025001.LoyaltyAmount1
        + Acct  : ISO20022.Caaa025001.LoyaltyAccount3
    }
    ISO20022.Caaa025001.LoyaltyResult3 *-- ISO20022.Caaa025001.LoyaltyRebates1
    ISO20022.Caaa025001.LoyaltyResult3 *-- ISO20022.Caaa025001.LoyaltyServerData1
    ISO20022.Caaa025001.LoyaltyResult3 *-- ISO20022.Caaa025001.LoyaltyAmount1
    ISO20022.Caaa025001.LoyaltyResult3 *-- ISO20022.Caaa025001.LoyaltyAccount3
    class ISO20022.Caaa025001.LoyaltyServerData1 {
        + HstRcncltnId  : String
        + LltyTxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + ApprvlCd  : String
        + LltySvrId  : String
    }
    ISO20022.Caaa025001.LoyaltyServerData1 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.LoyaltyTransactionTotals1 {
        + DtldAmt  : ISO20022.Caaa025001.DetailedAmount15
        + CmltvAmt  : Decimal
        + TtlNb  : Decimal
        + TxTp  : String
        + Ccy  : String
        + CardPdctPrfl  : String
        + LltyUnit  : String
        + POIGrpId  : String
    }
    ISO20022.Caaa025001.LoyaltyTransactionTotals1 *-- ISO20022.Caaa025001.DetailedAmount15
    class ISO20022.Caaa025001.LoyaltyTypeTransactionTotals1Code {
        REDR = 
        REBR = 
        AWRR = 
        REDE = 
        REBA = 
        AWRD = 
    }
    class ISO20022.Caaa025001.MandateRelatedInformation17 {
        + PrtctdMndtImg  : ISO20022.Caaa025001.ContentInformationType39
        + MndtImg  : String
        + DtOfSgntr  : DateTime
        + MndtId  : String
    }
    ISO20022.Caaa025001.MandateRelatedInformation17 *-- ISO20022.Caaa025001.ContentInformationType39
    class ISO20022.Caaa025001.MemoryCharacteristics1 {
        + Unit  : String
        + FreeSz  : Decimal
        + TtlSz  : Decimal
        + Id  : String
    }
    class ISO20022.Caaa025001.MemoryUnit1Code {
        TERA = 
        PETA = 
        MEGA = 
        KILO = 
        GIGA = 
        EXAB = 
        BYTE = 
    }
    class ISO20022.Caaa025001.MerchantToken2 {
        + TknInittdInd  : String
        + TknAssrncMtd  : String
        + TknAssrncData  : String
        + TknAssrncLvl  : Decimal
        + TknRqstr  : ISO20022.Caaa025001.PaymentTokenIdentifiers1
        + TknChrtc  : global::System.Collections.Generic.List~String~
        + TknXpryDt  : String
        + Tkn  : String
    }
    ISO20022.Caaa025001.MerchantToken2 *-- ISO20022.Caaa025001.PaymentTokenIdentifiers1
    class ISO20022.Caaa025001.MessageFunction46Code {
        DCRP = 
        DCRQ = 
        TRPP = 
        TRPQ = 
        NFRP = 
        NFRQ = 
        TRNA = 
        TRNR = 
        CDDP = 
        CDDR = 
        CDDK = 
        CDDQ = 
        RVRR = 
        RVRA = 
        RCLP = 
        RCLQ = 
        FRVR = 
        FRVA = 
        FCMK = 
        FCMV = 
        FAUP = 
        FAUQ = 
        DGNQ = 
        DGNP = 
        DCCP = 
        DCCQ = 
        DCRR = 
        DCAV = 
        CMPK = 
        CMPV = 
        CCAP = 
        CCAQ = 
        CCAK = 
        CCAV = 
        AUTP = 
        AUTQ = 
    }
    class ISO20022.Caaa025001.MobileData6 {
        + PrtctdMobData  : ISO20022.Caaa025001.ContentInformationType40
        + SnstvMobData  : ISO20022.Caaa025001.SensitiveMobileData1
        + Glctn  : ISO20022.Caaa025001.Geolocation1
        + MobMskdMSISDN  : String
        + MobNtwkCd  : String
        + MobCtryCd  : String
    }
    ISO20022.Caaa025001.MobileData6 *-- ISO20022.Caaa025001.ContentInformationType40
    ISO20022.Caaa025001.MobileData6 *-- ISO20022.Caaa025001.SensitiveMobileData1
    ISO20022.Caaa025001.MobileData6 *-- ISO20022.Caaa025001.Geolocation1
    class ISO20022.Caaa025001.NamePrefix2Code {
        MIKS = 
        MIST = 
        MISS = 
        MADM = 
        DOCT = 
    }
    class ISO20022.Caaa025001.NetworkParameters7 {
        + SctyPrfl  : String
        + ClntCert  : global::System.Collections.Generic.List~String~
        + SvrCertIdr  : global::System.Collections.Generic.List~String~
        + SvrCert  : global::System.Collections.Generic.List~String~
        + AccsCd  : String
        + UsrNm  : String
        + Adr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.NetworkParameters9~
    }
    ISO20022.Caaa025001.NetworkParameters7 *-- ISO20022.Caaa025001.NetworkParameters9
    class ISO20022.Caaa025001.NetworkParameters9 {
        + AdrVal  : String
        + NtwkTp  : String
    }
    class ISO20022.Caaa025001.NetworkType1Code {
        PSTN = 
        IPNW = 
    }
    class ISO20022.Caaa025001.OnLineCapability1Code {
        SMON = 
        ONLN = 
        OFLN = 
    }
    class ISO20022.Caaa025001.OnLinePIN11 {
        + AddtlInpt  : String
        + PINFrmt  : String
        + NcrptdPINBlck  : ISO20022.Caaa025001.ContentInformationType40
    }
    ISO20022.Caaa025001.OnLinePIN11 *-- ISO20022.Caaa025001.ContentInformationType40
    class ISO20022.Caaa025001.OnLineReason2Code {
        IFPR = 
        CRCY = 
        FLOW = 
        CPAN = 
        UBIN = 
        CBIN = 
        TAMT = 
        EXFL = 
        FRLT = 
        ISSF = 
        TRMF = 
        MERF = 
        ICCF = 
        RNDM = 
    }
    class ISO20022.Caaa025001.Organisation26 {
        + RegdIdr  : String
        + MrchntCtgyCd  : String
        + CtryCd  : String
        + Adr  : String
        + CmonNm  : String
    }
    class ISO20022.Caaa025001.Organisation41 {
        + SchmeData  : String
        + LctnAndCtct  : ISO20022.Caaa025001.CommunicationAddress9
        + LctnCtgy  : String
        + CmonNm  : String
        + Id  : ISO20022.Caaa025001.GenericIdentification32
    }
    ISO20022.Caaa025001.Organisation41 *-- ISO20022.Caaa025001.CommunicationAddress9
    ISO20022.Caaa025001.Organisation41 *-- ISO20022.Caaa025001.GenericIdentification32
    class ISO20022.Caaa025001.OrganisationIdentification39 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericOrganisationIdentification3~
        + LEI  : String
        + AnyBIC  : String
    }
    ISO20022.Caaa025001.OrganisationIdentification39 *-- ISO20022.Caaa025001.GenericOrganisationIdentification3
    class ISO20022.Caaa025001.OrganisationIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.OriginalAmountDetails1 {
        + MaxAmt  : Decimal
        + MinAmt  : Decimal
        + ActlAmt  : Decimal
    }
    class ISO20022.Caaa025001.OriginatorInformation1 {
        + Cert  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Caaa025001.OtherContact1 {
        + Id  : String
        + ChanlTp  : String
    }
    class ISO20022.Caaa025001.OutputBarcode2 {
        + QRCdErrCrrctn  : String
        + QRCdNcodgMd  : String
        + QRCdVrsn  : String
        + QRCdBinryVal  : String
        + BrcdVal  : String
        + BrcdTp  : String
    }
    class ISO20022.Caaa025001.OutputFormat1Code {
        HTML = 
        TEXT = 
        MREF = 
    }
    class ISO20022.Caaa025001.OutputFormat3Code {
        HTML = 
        TEXT = 
        SREF = 
        MREF = 
        MENT = 
        BARC = 
    }
    class ISO20022.Caaa025001.PINFormat3Code {
        ISO5 = 
        ISO4 = 
        ISO3 = 
        ISO2 = 
        ISO1 = 
        ISO0 = 
    }
    class ISO20022.Caaa025001.POICommunicationType2Code {
        WT5G = 
        WT4G = 
        WT3G = 
        WT2G = 
        WIFI = 
        USBH = 
        USBD = 
        RS23 = 
        PSTN = 
        GSMF = 
        GPRS = 
        ETHR = 
        BLTH = 
    }
    class ISO20022.Caaa025001.POIComponentAssessment1Code {
        EVAL = 
        CERT = 
        APPL = 
    }
    class ISO20022.Caaa025001.POIComponentStatus1Code {
        DACT = 
        OPER = 
        OUTD = 
        WAIT = 
    }
    class ISO20022.Caaa025001.POIComponentType7Code {
        PROB = 
        RPFL = 
        CONF = 
        SOFT = 
        MDFL = 
        LOGF = 
        SAPR = 
        SACP = 
        TMSP = 
        CRTF = 
        MRPR = 
        OPST = 
        DRVR = 
        MDWR = 
        EMVO = 
        EMVK = 
        APLI = 
        SECM = 
        DVCE = 
        TERM = 
        SERV = 
        SCPR = 
        TLPR = 
        APPR = 
        AQPP = 
    }
    class ISO20022.Caaa025001.PackageType5 {
        + PackgBlck  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ExternallyDefinedData5~
        + OffsetEnd  : Decimal
        + OffsetStart  : Decimal
        + PackgLngth  : Decimal
        + PackgId  : ISO20022.Caaa025001.GenericIdentification176
    }
    ISO20022.Caaa025001.PackageType5 *-- ISO20022.Caaa025001.ExternallyDefinedData5
    ISO20022.Caaa025001.PackageType5 *-- ISO20022.Caaa025001.GenericIdentification176
    class ISO20022.Caaa025001.Parameter12 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Caaa025001.Parameter16 {
        + OIDCrvNm  : String
        + TrlrFld  : Decimal
        + SaltLngth  : Decimal
        + MskGnrtrAlgo  : ISO20022.Caaa025001.AlgorithmIdentification34
        + DgstAlgo  : String
    }
    ISO20022.Caaa025001.Parameter16 *-- ISO20022.Caaa025001.AlgorithmIdentification34
    class ISO20022.Caaa025001.Parameter17 {
        + MskGnrtrAlgo  : ISO20022.Caaa025001.AlgorithmIdentification34
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Caaa025001.Parameter17 *-- ISO20022.Caaa025001.AlgorithmIdentification34
    class ISO20022.Caaa025001.Parameter18 {
        + DgstAlgo  : String
    }
    class ISO20022.Caaa025001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Caaa025001.Party52Choice {
        + PrvtId  : ISO20022.Caaa025001.PersonIdentification18
        + OrgId  : ISO20022.Caaa025001.OrganisationIdentification39
    }
    ISO20022.Caaa025001.Party52Choice *-- ISO20022.Caaa025001.PersonIdentification18
    ISO20022.Caaa025001.Party52Choice *-- ISO20022.Caaa025001.OrganisationIdentification39
    class ISO20022.Caaa025001.PartyIdentification272 {
        + CtctDtls  : ISO20022.Caaa025001.Contact13
        + CtryOfRes  : String
        + Id  : ISO20022.Caaa025001.Party52Choice
        + PstlAdr  : ISO20022.Caaa025001.PostalAddress27
        + Nm  : String
    }
    ISO20022.Caaa025001.PartyIdentification272 *-- ISO20022.Caaa025001.Contact13
    ISO20022.Caaa025001.PartyIdentification272 *-- ISO20022.Caaa025001.Party52Choice
    ISO20022.Caaa025001.PartyIdentification272 *-- ISO20022.Caaa025001.PostalAddress27
    class ISO20022.Caaa025001.PartyType14Code {
        ICCA = 
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Caaa025001.PartyType33Code {
        TMGT = 
        TAXH = 
        MTMG = 
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Caaa025001.PartyType3Code {
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Caaa025001.PartyType4Code {
        TAXH = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
    }
    class ISO20022.Caaa025001.PartyType7Code {
        SALE = 
        TMGT = 
        PCPT = 
        ITAG = 
        ACQR = 
    }
    class ISO20022.Caaa025001.PaymentAccount3 {
        + PmtAcqrrData  : ISO20022.Caaa025001.Acquirer10
        + CurBal  : Decimal
        + Ccy  : String
    }
    ISO20022.Caaa025001.PaymentAccount3 *-- ISO20022.Caaa025001.Acquirer10
    class ISO20022.Caaa025001.PaymentCard35 {
        + AddtlCardData  : String
        + SvcOptn  : String
        + AllwdPdct  : global::System.Collections.Generic.List~String~
        + IntrnlCard  : String
        + CardPdctSubTp  : String
        + CardPdctTp  : String
        + CardBrnd  : String
        + CardPdctPrfl  : String
        + CardCcyCd  : String
        + CardCtryCd  : String
        + IssrBIN  : String
        + MskdPAN  : String
        + PmtAcctRef  : String
        + PlainCardData  : ISO20022.Caaa025001.PlainCardData22
        + PrvtCardData  : String
        + PrtctdCardData  : ISO20022.Caaa025001.ContentInformationType40
    }
    ISO20022.Caaa025001.PaymentCard35 *-- ISO20022.Caaa025001.PlainCardData22
    ISO20022.Caaa025001.PaymentCard35 *-- ISO20022.Caaa025001.ContentInformationType40
    class ISO20022.Caaa025001.PaymentContext29 {
        + SpprtdOptn  : global::System.Collections.Generic.List~String~
        + FllbckInd  : String
        + CardDataNtryMd  : String
        + AttndntLang  : String
        + AttndntMsgCpbl  : String
        + BizArea  : String
        + TxChanl  : String
        + TxEnvt  : String
        + AttndncCntxt  : String
        + OnLineCntxt  : String
        + CrdhldrPres  : String
        + CardPres  : String
    }
    class ISO20022.Caaa025001.PaymentContext30 {
        + DrctDbtCntxt  : ISO20022.Caaa025001.DirectDebitContext1
        + CdtTrfCntxt  : ISO20022.Caaa025001.CreditTransferContext1
        + SaleCntxt  : ISO20022.Caaa025001.SaleContext4
        + PmtCntxt  : ISO20022.Caaa025001.PaymentContext29
    }
    ISO20022.Caaa025001.PaymentContext30 *-- ISO20022.Caaa025001.DirectDebitContext1
    ISO20022.Caaa025001.PaymentContext30 *-- ISO20022.Caaa025001.CreditTransferContext1
    ISO20022.Caaa025001.PaymentContext30 *-- ISO20022.Caaa025001.SaleContext4
    ISO20022.Caaa025001.PaymentContext30 *-- ISO20022.Caaa025001.PaymentContext29
    class ISO20022.Caaa025001.PaymentInstrumentType2Code {
        VCHR = 
        CRTF = 
        DRDT = 
        SVAC = 
        LOYT = 
        CHCK = 
        CASH = 
        CARD = 
    }
    class ISO20022.Caaa025001.PaymentReceipt6 {
        + OutptCntt  : ISO20022.Caaa025001.ActionMessage11
        + ReqrdSgntrFlg  : String
        + IntgrtdPrtFlg  : String
        + DocQlfr  : String
    }
    ISO20022.Caaa025001.PaymentReceipt6 *-- ISO20022.Caaa025001.ActionMessage11
    class ISO20022.Caaa025001.PaymentResponse7 {
        + CstmrOrdr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CustomerOrder1~
        + LltyRslt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.LoyaltyResult3~
        + PmtRct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PaymentReceipt6~
        + RtlrPmtRslt  : ISO20022.Caaa025001.RetailerPaymentResult7
        + IssrRefData  : String
        + POIRcncltnId  : String
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleRefId  : String
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.PaymentResponse7 *-- ISO20022.Caaa025001.CustomerOrder1
    ISO20022.Caaa025001.PaymentResponse7 *-- ISO20022.Caaa025001.LoyaltyResult3
    ISO20022.Caaa025001.PaymentResponse7 *-- ISO20022.Caaa025001.PaymentReceipt6
    ISO20022.Caaa025001.PaymentResponse7 *-- ISO20022.Caaa025001.RetailerPaymentResult7
    ISO20022.Caaa025001.PaymentResponse7 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.PaymentResponse7 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.PaymentTokenIdentifiers1 {
        + RqstrId  : String
        + PrvdrId  : String
    }
    class ISO20022.Caaa025001.PaymentTransaction165 {
        + AddtlTxData  : global::System.Collections.Generic.List~String~
        + SaleToIssrData  : String
        + SaleToAcqrrData  : String
        + SaleToPOIData  : String
        + CardPrgrmmApld  : String
        + CardPrgrmmPropsd  : global::System.Collections.Generic.List~String~
        + CstmrCnsnt  : String
        + CstmrTkn  : ISO20022.Caaa025001.CardPaymentToken5
        + CstmrOrdr  : ISO20022.Caaa025001.CustomerOrder1
        + MrchntRefData  : String
        + AuthstnRslt  : ISO20022.Caaa025001.AuthorisationResult18
        + TxDtls  : ISO20022.Caaa025001.CardPaymentTransactionDetails53
        + MrchntCITId  : String
        + IssrCITId  : String
        + IssrRefData  : String
        + RcncltnId  : String
        + OrgnlTx  : ISO20022.Caaa025001.CardPaymentTransaction131
        + TxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleRefId  : String
        + MrchntCtgyCd  : String
        + LastTxFlg  : String
        + SvcAttr  : String
        + AddtlSvc  : global::System.Collections.Generic.List~String~
        + TxTp  : String
        + PmtTpInf  : ISO20022.Caaa025001.PaymentTypeInformation26
        + PmtInstrm  : global::System.Collections.Generic.List~String~
        + TxCaptr  : String
    }
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.CardPaymentToken5
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.CustomerOrder1
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.AuthorisationResult18
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.CardPaymentTransactionDetails53
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.CardPaymentTransaction131
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.PaymentTransaction165 *-- ISO20022.Caaa025001.PaymentTypeInformation26
    class ISO20022.Caaa025001.PaymentTypeInformation26 {
        + CtgyPurp  : ISO20022.Caaa025001.CategoryPurpose1Choice
        + LclInstrm  : ISO20022.Caaa025001.LocalInstrument2Choice
        + SvcLvl  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ServiceLevel8Choice~
        + InstrPrty  : String
    }
    ISO20022.Caaa025001.PaymentTypeInformation26 *-- ISO20022.Caaa025001.CategoryPurpose1Choice
    ISO20022.Caaa025001.PaymentTypeInformation26 *-- ISO20022.Caaa025001.LocalInstrument2Choice
    ISO20022.Caaa025001.PaymentTypeInformation26 *-- ISO20022.Caaa025001.ServiceLevel8Choice
    class ISO20022.Caaa025001.PerformedTransaction7 {
        + RvsdAmt  : Decimal
        + LltyRslt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.LoyaltyResult3~
        + PmtRslt  : ISO20022.Caaa025001.RetailerPaymentResult7
        + POIRcncltnId  : String
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + Rspn  : ISO20022.Caaa025001.ResponseType11
    }
    ISO20022.Caaa025001.PerformedTransaction7 *-- ISO20022.Caaa025001.LoyaltyResult3
    ISO20022.Caaa025001.PerformedTransaction7 *-- ISO20022.Caaa025001.RetailerPaymentResult7
    ISO20022.Caaa025001.PerformedTransaction7 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.PerformedTransaction7 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.PerformedTransaction7 *-- ISO20022.Caaa025001.ResponseType11
    class ISO20022.Caaa025001.PersonIdentification15 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericIdentification4~
        + DtAndPlcOfBirth  : ISO20022.Caaa025001.DateAndPlaceOfBirth1
        + EmailAdr  : String
        + Dept  : String
        + JobNb  : String
        + MplyeeIdNb  : String
        + MplyrIdNb  : String
        + IdntyCardNb  : String
        + TaxIdNb  : String
        + PsptNb  : String
        + AlnRegnNb  : String
        + SclSctyNb  : String
        + CstmrNb  : String
        + DrvrId  : String
        + DrvrLicNm  : String
        + DrvrLicLctn  : String
        + DrvrLicNb  : String
    }
    ISO20022.Caaa025001.PersonIdentification15 *-- ISO20022.Caaa025001.GenericIdentification4
    ISO20022.Caaa025001.PersonIdentification15 *-- ISO20022.Caaa025001.DateAndPlaceOfBirth1
    class ISO20022.Caaa025001.PersonIdentification18 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericPersonIdentification2~
        + DtAndPlcOfBirth  : ISO20022.Caaa025001.DateAndPlaceOfBirth1
    }
    ISO20022.Caaa025001.PersonIdentification18 *-- ISO20022.Caaa025001.GenericPersonIdentification2
    ISO20022.Caaa025001.PersonIdentification18 *-- ISO20022.Caaa025001.DateAndPlaceOfBirth1
    class ISO20022.Caaa025001.PersonIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.PhysicalInterfaceParameter1 {
        + AddtlParams  : String
        + SctyPrfl  : String
        + AccsCd  : String
        + UsrNm  : String
        + IntrfcTp  : String
        + IntrfcNm  : String
    }
    class ISO20022.Caaa025001.PlainCardData17 {
        + NtryMd  : String
        + AddtlCardData  : global::System.Collections.Generic.List~String~
        + Trck3  : String
        + Trck2  : String
        + Trck1  : String
        + PAN  : String
    }
    class ISO20022.Caaa025001.PlainCardData22 {
        + CrdhldrNm  : String
        + Trck3  : String
        + Trck2  : String
        + Trck1  : String
        + SvcCd  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PAN  : String
    }
    class ISO20022.Caaa025001.PlanOwner1Code {
        OTHP = 
        OTHN = 
        ISSR = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Caaa025001.PointOfInteraction15 {
        + Cmpnt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PointOfInteractionComponent17~
        + TermnlIntgtn  : String
        + TmZone  : String
        + Cpblties  : ISO20022.Caaa025001.PointOfInteractionCapabilities9
        + GrpId  : String
        + SysNm  : String
        + Id  : ISO20022.Caaa025001.GenericIdentification177
    }
    ISO20022.Caaa025001.PointOfInteraction15 *-- ISO20022.Caaa025001.PointOfInteractionComponent17
    ISO20022.Caaa025001.PointOfInteraction15 *-- ISO20022.Caaa025001.PointOfInteractionCapabilities9
    ISO20022.Caaa025001.PointOfInteraction15 *-- ISO20022.Caaa025001.GenericIdentification177
    class ISO20022.Caaa025001.PointOfInteractionCapabilities9 {
        + MsgCpblties  : global::System.Collections.Generic.List~ISO20022.Caaa025001.DisplayCapabilities4~
        + OnLineCpblties  : String
        + CardCaptrCpbl  : String
        + MxScrptLngth  : Decimal
        + ApprvlCdLngth  : Decimal
        + PINLngthCpblties  : Decimal
        + CrdhldrVrfctnCpblties  : global::System.Collections.Generic.List~String~
        + CardRdngCpblties  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caaa025001.PointOfInteractionCapabilities9 *-- ISO20022.Caaa025001.DisplayCapabilities4
    class ISO20022.Caaa025001.PointOfInteractionComponent17 {
        + PrbVal  : String
        + Packg  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PackageType5~
        + Assmnt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PointOfInteractionComponentAssessment1~
        + Chrtcs  : ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10
        + StdCmplc  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericIdentification48~
        + Sts  : ISO20022.Caaa025001.PointOfInteractionComponentStatus3
        + Id  : ISO20022.Caaa025001.PointOfInteractionComponentIdentification2
        + SubTpInf  : String
        + Tp  : String
    }
    ISO20022.Caaa025001.PointOfInteractionComponent17 *-- ISO20022.Caaa025001.PackageType5
    ISO20022.Caaa025001.PointOfInteractionComponent17 *-- ISO20022.Caaa025001.PointOfInteractionComponentAssessment1
    ISO20022.Caaa025001.PointOfInteractionComponent17 *-- ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10
    ISO20022.Caaa025001.PointOfInteractionComponent17 *-- ISO20022.Caaa025001.GenericIdentification48
    ISO20022.Caaa025001.PointOfInteractionComponent17 *-- ISO20022.Caaa025001.PointOfInteractionComponentStatus3
    ISO20022.Caaa025001.PointOfInteractionComponent17 *-- ISO20022.Caaa025001.PointOfInteractionComponentIdentification2
    class ISO20022.Caaa025001.PointOfInteractionComponentAssessment1 {
        + Nb  : String
        + XprtnDt  : DateTime
        + DlvryDt  : DateTime
        + Assgnr  : global::System.Collections.Generic.List~String~
        + Tp  : String
    }
    class ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10 {
        + SctyElmt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CryptographicKey18~
        + SbcbrIdntyMdls  : Decimal
        + SctyAccsMdls  : Decimal
        + Com  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CommunicationCharacteristics5~
        + Mmry  : global::System.Collections.Generic.List~ISO20022.Caaa025001.MemoryCharacteristics1~
    }
    ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10 *-- ISO20022.Caaa025001.CryptographicKey18
    ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10 *-- ISO20022.Caaa025001.CommunicationCharacteristics5
    ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10 *-- ISO20022.Caaa025001.MemoryCharacteristics1
    class ISO20022.Caaa025001.PointOfInteractionComponentIdentification2 {
        + SrlNb  : String
        + Id  : String
        + PrvdrId  : String
        + ItmNb  : String
    }
    class ISO20022.Caaa025001.PointOfInteractionComponentStatus3 {
        + XpryDt  : DateTime
        + Sts  : String
        + VrsnNb  : String
    }
    class ISO20022.Caaa025001.PostalAddress22 {
        + CtryCd  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + SubDept  : String
        + Dept  : String
        + AdrTp  : String
    }
    class ISO20022.Caaa025001.PostalAddress27 {
        + AdrLine  : global::System.Collections.Generic.List~String~
        + Ctry  : String
        + CtrySubDvsn  : String
        + DstrctNm  : String
        + TwnLctnNm  : String
        + TwnNm  : String
        + PstCd  : String
        + Room  : String
        + PstBx  : String
        + UnitNb  : String
        + Flr  : String
        + BldgNm  : String
        + BldgNb  : String
        + StrtNm  : String
        + SubDept  : String
        + Dept  : String
        + CareOf  : String
        + AdrTp  : ISO20022.Caaa025001.AddressType3Choice
    }
    ISO20022.Caaa025001.PostalAddress27 *-- ISO20022.Caaa025001.AddressType3Choice
    class ISO20022.Caaa025001.PreferredContactMethod2Code {
        PHON = 
        ONLI = 
        CELL = 
        LETT = 
        FAXX = 
        MAIL = 
    }
    class ISO20022.Caaa025001.Priority2Code {
        NORM = 
        HIGH = 
    }
    class ISO20022.Caaa025001.ProcessRetry3 {
        + UnitOfTm  : String
        + MaxNb  : Decimal
        + Dely  : String
    }
    class ISO20022.Caaa025001.ProcessTiming6 {
        + UnitOfTm  : String
        + Prd  : String
        + EndTm  : DateTime
        + StartTm  : DateTime
    }
    class ISO20022.Caaa025001.Product4 {
        + AddtlPdctCd  : String
        + PdctCd  : String
    }
    class ISO20022.Caaa025001.Product5 {
        + UnitOfMeasr  : String
        + QtyLmt  : Decimal
        + AmtLmt  : Decimal
        + AddtlPdctCd  : String
        + PdctCd  : String
    }
    class ISO20022.Caaa025001.Product6 {
        + AddtlPdctDesc  : String
        + SaleChanl  : String
        + DlvrySvc  : String
        + DlvryLctn  : String
        + PdctDesc  : String
        + TaxTp  : String
        + ValAddedTax  : Decimal
        + PdctAmtSgn  : String
        + PdctAmt  : Decimal
        + UnitPricSgn  : String
        + UnitPric  : Decimal
        + PdctQty  : Decimal
        + UnitOfMeasr  : String
        + AddtlPdctCd  : String
        + PdctCd  : String
        + ItmId  : String
    }
    class ISO20022.Caaa025001.ProxyAccountIdentification1 {
        + Id  : String
        + Tp  : ISO20022.Caaa025001.ProxyAccountType1Choice
    }
    ISO20022.Caaa025001.ProxyAccountIdentification1 *-- ISO20022.Caaa025001.ProxyAccountType1Choice
    class ISO20022.Caaa025001.ProxyAccountType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.QRCodeEncodingMode1Code {
        NUME = 
        KANJ = 
        BINA = 
        ALFA = 
    }
    class ISO20022.Caaa025001.QRCodeErrorCorrection1Code {
        L007 = 
        H030 = 
        Q025 = 
        M015 = 
    }
    class ISO20022.Caaa025001.Recipient13Choice {
        + SbjtKeyIdr  : String
        + IssrAndSrlNb  : ISO20022.Caaa025001.IssuerAndSerialNumber2
    }
    ISO20022.Caaa025001.Recipient13Choice *-- ISO20022.Caaa025001.IssuerAndSerialNumber2
    class ISO20022.Caaa025001.Recipient15Choice {
        + KeyIdr  : ISO20022.Caaa025001.KEKIdentifier7
        + KEK  : ISO20022.Caaa025001.KEK9
        + KeyTrnsprt  : ISO20022.Caaa025001.KeyTransport10
    }
    ISO20022.Caaa025001.Recipient15Choice *-- ISO20022.Caaa025001.KEKIdentifier7
    ISO20022.Caaa025001.Recipient15Choice *-- ISO20022.Caaa025001.KEK9
    ISO20022.Caaa025001.Recipient15Choice *-- ISO20022.Caaa025001.KeyTransport10
    class ISO20022.Caaa025001.RecurringTransaction6 {
        + PlanNtce  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ActionMessage11~
        + GracePrd  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GracePeriod1~
        + PrdUnit  : String
        + SeqNb  : Decimal
        + PlanId  : String
    }
    ISO20022.Caaa025001.RecurringTransaction6 *-- ISO20022.Caaa025001.ActionMessage11
    ISO20022.Caaa025001.RecurringTransaction6 *-- ISO20022.Caaa025001.GracePeriod1
    class ISO20022.Caaa025001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Caaa025001.ReportGetTotalsResponse2 {
        + TxTtlsSet  : global::System.Collections.Generic.List~ISO20022.Caaa025001.TransactionTotalsSet2~
        + POIRcncltnId  : String
    }
    ISO20022.Caaa025001.ReportGetTotalsResponse2 *-- ISO20022.Caaa025001.TransactionTotalsSet2
    class ISO20022.Caaa025001.ReportResponse8 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Caaa025001.SupplementaryData1~
        + Rspn  : ISO20022.Caaa025001.ResponseType11
        + RptGetTtlsRspn  : ISO20022.Caaa025001.ReportGetTotalsResponse2
        + RptTxRspn  : ISO20022.Caaa025001.ReportTransactionResponse7
        + SvcCntt  : String
        + Cntxt  : ISO20022.Caaa025001.PaymentContext30
        + Envt  : ISO20022.Caaa025001.CardPaymentEnvironment81
    }
    ISO20022.Caaa025001.ReportResponse8 *-- ISO20022.Caaa025001.SupplementaryData1
    ISO20022.Caaa025001.ReportResponse8 *-- ISO20022.Caaa025001.ResponseType11
    ISO20022.Caaa025001.ReportResponse8 *-- ISO20022.Caaa025001.ReportGetTotalsResponse2
    ISO20022.Caaa025001.ReportResponse8 *-- ISO20022.Caaa025001.ReportTransactionResponse7
    ISO20022.Caaa025001.ReportResponse8 *-- ISO20022.Caaa025001.PaymentContext30
    ISO20022.Caaa025001.ReportResponse8 *-- ISO20022.Caaa025001.CardPaymentEnvironment81
    class ISO20022.Caaa025001.ReportTransactionResponse7 {
        + TxRpt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.ServiceResponse9~
        + BlckStop  : Decimal
        + BlckStart  : Decimal
        + RptFullSz  : Decimal
    }
    ISO20022.Caaa025001.ReportTransactionResponse7 *-- ISO20022.Caaa025001.ServiceResponse9
    class ISO20022.Caaa025001.Response11Code {
        SUCC = 
        FAIL = 
        WARN = 
    }
    class ISO20022.Caaa025001.Response9Code {
        TECH = 
        SUSP = 
        PART = 
        DECL = 
        APPR = 
    }
    class ISO20022.Caaa025001.ResponseType10 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
    }
    class ISO20022.Caaa025001.ResponseType11 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
    }
    class ISO20022.Caaa025001.RetailerPaymentResult7 {
        + OnlnFlg  : String
        + CstmrLang  : String
        + MrchntOvrrdFlg  : String
        + PrtctdCaptrdSgntr  : ISO20022.Caaa025001.ContentInformationType40
        + ImgCaptrdSgntr  : ISO20022.Caaa025001.CapturedSignature1
        + CstmrOrdr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CustomerOrder1~
        + TxRspn  : ISO20022.Caaa025001.CardPaymentTransaction144
        + ReqdTx  : ISO20022.Caaa025001.PaymentTransaction165
        + SvcAttr  : String
        + AddtlSvc  : global::System.Collections.Generic.List~String~
        + TxTp  : String
        + PmtTpInf  : ISO20022.Caaa025001.PaymentTypeInformation26
        + PmtInstrm  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caaa025001.RetailerPaymentResult7 *-- ISO20022.Caaa025001.ContentInformationType40
    ISO20022.Caaa025001.RetailerPaymentResult7 *-- ISO20022.Caaa025001.CapturedSignature1
    ISO20022.Caaa025001.RetailerPaymentResult7 *-- ISO20022.Caaa025001.CustomerOrder1
    ISO20022.Caaa025001.RetailerPaymentResult7 *-- ISO20022.Caaa025001.CardPaymentTransaction144
    ISO20022.Caaa025001.RetailerPaymentResult7 *-- ISO20022.Caaa025001.PaymentTransaction165
    ISO20022.Caaa025001.RetailerPaymentResult7 *-- ISO20022.Caaa025001.PaymentTypeInformation26
    class ISO20022.Caaa025001.RetailerResultDetail1Code {
        WIPG = 
        ICAR = 
        IVCA = 
        LOUT = 
        NALW = 
        TNFD = 
        PAYR = 
        REFU = 
        UNVD = 
        UNVS = 
        NHOS = 
        WPIN = 
        DEVO = 
        CANC = 
        BUSY = 
        ABRT = 
    }
    class ISO20022.Caaa025001.RetailerReversalResult7 {
        + CstmrOrdr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.CustomerOrder1~
        + OrgnlPmtTx  : ISO20022.Caaa025001.PaymentTransaction165
        + POIRcncltnId  : String
    }
    ISO20022.Caaa025001.RetailerReversalResult7 *-- ISO20022.Caaa025001.CustomerOrder1
    ISO20022.Caaa025001.RetailerReversalResult7 *-- ISO20022.Caaa025001.PaymentTransaction165
    class ISO20022.Caaa025001.RetailerSaleEnvironment2 {
        + LltyHdlg  : String
        + DbtPrefrdFlg  : String
        + MinSpltAmt  : Decimal
        + MaxCshBckAmt  : Decimal
        + MinAmtToDlvr  : Decimal
        + Ccy  : String
        + SaleCpblties  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Caaa025001.RetailerService3Code {
        FSCP = 
        FSAP = 
        FSEP = 
        FSVP = 
        FSLP = 
        FSBP = 
        FSIP = 
        FSRP = 
        FSPP = 
    }
    class ISO20022.Caaa025001.RetailerService7Code {
        RPAP = 
        RPTP = 
    }
    class ISO20022.Caaa025001.ReversalResponse9 {
        + Rct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PaymentReceipt6~
        + RvsdAmt  : Decimal
        + RvslTxRslt  : ISO20022.Caaa025001.RetailerReversalResult7
        + IssrRefData  : String
        + POIRcncltnId  : String
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleRefId  : String
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.ReversalResponse9 *-- ISO20022.Caaa025001.PaymentReceipt6
    ISO20022.Caaa025001.ReversalResponse9 *-- ISO20022.Caaa025001.RetailerReversalResult7
    ISO20022.Caaa025001.ReversalResponse9 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.ReversalResponse9 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.SaleCapabilities1Code {
        PRVC = 
        PRRP = 
        PRDC = 
        POIR = 
        CUIN = 
        CUER = 
        CUAS = 
        CUDI = 
        CHST = 
        CHIN = 
        CHER = 
        CHDI = 
    }
    class ISO20022.Caaa025001.SaleContext4 {
        + AddtlSaleData  : String
        + SaleTknScp  : String
        + AllwdNtryMd  : global::System.Collections.Generic.List~String~
        + ReuseCardDataFlg  : String
        + ForceOnlnFlg  : String
        + RmngAmt  : Decimal
        + SpltPmt  : String
        + SpnsrdMrchnt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Organisation26~
        + DlvryNoteNb  : String
        + InvcNb  : String
        + PurchsOrdrNb  : String
        + CstmrOrdrReqFlg  : String
        + ShftNb  : String
        + CshrLang  : global::System.Collections.Generic.List~String~
        + CshrId  : String
        + SaleRcncltnId  : String
        + SaleRefNb  : String
        + SaleId  : String
    }
    ISO20022.Caaa025001.SaleContext4 *-- ISO20022.Caaa025001.Organisation26
    class ISO20022.Caaa025001.SaleItemRebate1 {
        + RbtLabl  : String
        + SaleItm  : ISO20022.Caaa025001.Product6
    }
    ISO20022.Caaa025001.SaleItemRebate1 *-- ISO20022.Caaa025001.Product6
    class ISO20022.Caaa025001.SaleTokenScope1Code {
        SNGL = 
        MULT = 
    }
    class ISO20022.Caaa025001.SensitiveMobileData1 {
        + IMEI  : String
        + IMSI  : String
        + MSISDN  : String
    }
    class ISO20022.Caaa025001.ServiceLevel8Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Caaa025001.ServiceResponse9 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Caaa025001.SupplementaryData1~
        + Rspn  : ISO20022.Caaa025001.ResponseType11
        + CardAcqstnRspn  : ISO20022.Caaa025001.CardAcquisitionResponse3
        + BtchRspn  : ISO20022.Caaa025001.BatchResponse7
        + StordValRspn  : ISO20022.Caaa025001.StoredValueResponse8
        + LltyRspn  : ISO20022.Caaa025001.LoyaltyResponse3
        + BalNqryRspn  : ISO20022.Caaa025001.BalanceInquiryResponse6
        + RvslRspn  : ISO20022.Caaa025001.ReversalResponse9
        + PmtRspn  : ISO20022.Caaa025001.PaymentResponse7
        + SvcCntt  : String
        + Cntxt  : ISO20022.Caaa025001.PaymentContext30
        + Envt  : ISO20022.Caaa025001.CardPaymentEnvironment81
    }
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.SupplementaryData1
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.ResponseType11
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.CardAcquisitionResponse3
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.BatchResponse7
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.StoredValueResponse8
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.LoyaltyResponse3
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.BalanceInquiryResponse6
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.ReversalResponse9
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.PaymentResponse7
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.PaymentContext30
    ISO20022.Caaa025001.ServiceResponse9 *-- ISO20022.Caaa025001.CardPaymentEnvironment81
    class ISO20022.Caaa025001.SignedData9 {
        + Sgnr  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Signer8~
        + Cert  : global::System.Collections.Generic.List~String~
        + NcpsltdCntt  : ISO20022.Caaa025001.EncapsulatedContent3
        + DgstAlgo  : global::System.Collections.Generic.List~ISO20022.Caaa025001.AlgorithmIdentification36~
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.SignedData9 *-- ISO20022.Caaa025001.Signer8
    ISO20022.Caaa025001.SignedData9 *-- ISO20022.Caaa025001.EncapsulatedContent3
    ISO20022.Caaa025001.SignedData9 *-- ISO20022.Caaa025001.AlgorithmIdentification36
    class ISO20022.Caaa025001.Signer8 {
        + Sgntr  : String
        + SgntrAlgo  : ISO20022.Caaa025001.AlgorithmIdentification33
        + SgndAttrbts  : global::System.Collections.Generic.List~ISO20022.Caaa025001.GenericInformation1~
        + DgstAlgo  : ISO20022.Caaa025001.AlgorithmIdentification36
        + SgnrId  : ISO20022.Caaa025001.Recipient13Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caaa025001.Signer8 *-- ISO20022.Caaa025001.AlgorithmIdentification33
    ISO20022.Caaa025001.Signer8 *-- ISO20022.Caaa025001.GenericInformation1
    ISO20022.Caaa025001.Signer8 *-- ISO20022.Caaa025001.AlgorithmIdentification36
    ISO20022.Caaa025001.Signer8 *-- ISO20022.Caaa025001.Recipient13Choice
    class ISO20022.Caaa025001.StoredValueAccount2 {
        + Bal  : Decimal
        + Ccy  : String
        + NtryMd  : String
        + XpryDt  : String
        + OwnrNm  : String
        + Prvdr  : String
        + Brnd  : String
        + Id  : String
        + IdTp  : String
        + AcctTp  : String
    }
    class ISO20022.Caaa025001.StoredValueAccountType1Code {
        TRVL = 
        CARD = 
        PHON = 
        OTHR = 
        MERC = 
        OLVC = 
        MLVC = 
        GCER = 
        GIFT = 
        ELMY = 
        CPYA = 
        CWVC = 
        BNKA = 
    }
    class ISO20022.Caaa025001.StoredValueData8 {
        + HstTxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + Ccy  : String
        + ItmAmt  : Decimal
        + EANUPC  : String
        + PdctCd  : String
        + OrgnlPOITx  : ISO20022.Caaa025001.PaymentTransaction165
        + AcctId  : ISO20022.Caaa025001.StoredValueAccount2
        + TxTp  : String
        + Prvdr  : String
    }
    ISO20022.Caaa025001.StoredValueData8 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.StoredValueData8 *-- ISO20022.Caaa025001.PaymentTransaction165
    ISO20022.Caaa025001.StoredValueData8 *-- ISO20022.Caaa025001.StoredValueAccount2
    class ISO20022.Caaa025001.StoredValueResponse8 {
        + Rct  : global::System.Collections.Generic.List~ISO20022.Caaa025001.PaymentReceipt6~
        + Rslt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.StoredValueData8~
        + POITxId  : ISO20022.Caaa025001.TransactionIdentifier1
        + SaleTxId  : ISO20022.Caaa025001.TransactionIdentifier1
    }
    ISO20022.Caaa025001.StoredValueResponse8 *-- ISO20022.Caaa025001.PaymentReceipt6
    ISO20022.Caaa025001.StoredValueResponse8 *-- ISO20022.Caaa025001.StoredValueData8
    ISO20022.Caaa025001.StoredValueResponse8 *-- ISO20022.Caaa025001.TransactionIdentifier1
    ISO20022.Caaa025001.StoredValueResponse8 *-- ISO20022.Caaa025001.TransactionIdentifier1
    class ISO20022.Caaa025001.StoredValueTransactionType3Code {
        BALC = 
        OPEN = 
        DCTV = 
        CLOS = 
        ULOA = 
        REVS = 
        RESV = 
        LOAD = 
        DUPL = 
        ACTV = 
    }
    class ISO20022.Caaa025001.SupplementaryData1 {
        + Envlp  : ISO20022.Caaa025001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Caaa025001.SupplementaryData1 *-- ISO20022.Caaa025001.SupplementaryDataEnvelope1
    class ISO20022.Caaa025001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Caaa025001.SupportedPaymentOption2Code {
        PINQ = 
        INSI = 
        MSRV = 
        PART = 
    }
    class ISO20022.Caaa025001.TMSContactLevel1Code {
        DTIM = 
        ASAP = 
        CRIT = 
    }
    class ISO20022.Caaa025001.TMSTrigger1 {
        + TMSCtctDtTm  : DateTime
        + TMSId  : String
        + TMSCtctLvl  : String
    }
    class ISO20022.Caaa025001.TimeUnit1Code {
        YEAR = 
        WEEK = 
        SECO = 
        MNTH = 
        MINU = 
        HOUR = 
        DAYC = 
    }
    class ISO20022.Caaa025001.Token1 {
        + TknInittdInd  : String
        + TknAssrncMtd  : String
        + TknAssrncData  : String
        + TknRqstrId  : String
        + TknXpryDt  : String
        + PmtTkn  : String
    }
    class ISO20022.Caaa025001.Traceability8 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + PrtcolVrsn  : String
        + PrtcolNm  : String
        + RlayId  : ISO20022.Caaa025001.GenericIdentification177
    }
    ISO20022.Caaa025001.Traceability8 *-- ISO20022.Caaa025001.GenericIdentification177
    class ISO20022.Caaa025001.TrackData2 {
        + TrckVal  : String
        + TrckFrmt  : String
        + TrckNb  : Decimal
    }
    class ISO20022.Caaa025001.TrackFormat1Code {
        JIS2 = 
        JIS1 = 
        ISOF = 
        E13B = 
        CMC7 = 
        AAMV = 
    }
    class ISO20022.Caaa025001.TransactionChannel5Code {
        MPOS = 
        MOBL = 
        SECM = 
        TVPY = 
        ECOM = 
        TLPH = 
        MAIL = 
    }
    class ISO20022.Caaa025001.TransactionEnvironment1Code {
        PUBL = 
        PRIV = 
        MERC = 
    }
    class ISO20022.Caaa025001.TransactionIdentifier1 {
        + TxRef  : String
        + TxDtTm  : DateTime
    }
    class ISO20022.Caaa025001.TransactionTotals8 {
        + DtldAmt  : ISO20022.Caaa025001.DetailedAmount15
        + CmltvAmt  : Decimal
        + TtlNb  : Decimal
        + Tp  : String
        + Ccy  : String
        + CardPdctPrfl  : String
        + POIGrpId  : String
    }
    ISO20022.Caaa025001.TransactionTotals8 *-- ISO20022.Caaa025001.DetailedAmount15
    class ISO20022.Caaa025001.TransactionTotalsSet2 {
        + LltyTxTtl  : global::System.Collections.Generic.List~ISO20022.Caaa025001.LoyaltyTransactionTotals1~
        + TxTtl  : ISO20022.Caaa025001.TransactionTotals8
        + SpnsrdMrchnt  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Organisation26~
        + ShftNb  : String
        + CshrId  : String
        + SaleId  : String
        + POIId  : String
        + Brnd  : String
        + SaleRcncltnId  : String
        + RcncltnId  : String
        + AcqrrId  : String
        + PmtInstrmTp  : String
    }
    ISO20022.Caaa025001.TransactionTotalsSet2 *-- ISO20022.Caaa025001.LoyaltyTransactionTotals1
    ISO20022.Caaa025001.TransactionTotalsSet2 *-- ISO20022.Caaa025001.TransactionTotals8
    ISO20022.Caaa025001.TransactionTotalsSet2 *-- ISO20022.Caaa025001.Organisation26
    class ISO20022.Caaa025001.TransactionVerificationResult4 {
        + AddtlRslt  : String
        + Rslt  : String
        + VrfctnNtty  : String
        + Mtd  : String
    }
    class ISO20022.Caaa025001.TypeOfAmount8Code {
        RESD = 
        DECR = 
        INCR = 
        RPLT = 
        DFLT = 
        MAXI = 
        ESTM = 
        ACTL = 
    }
    class ISO20022.Caaa025001.TypeTransactionTotals3Code {
        RESV = 
        FAIL = 
        DECL = 
        DBTR = 
        DEBT = 
        CRDR = 
        CRDT = 
    }
    class ISO20022.Caaa025001.UnitOfMeasure6Code {
        GGEU = 
        DGEU = 
        KWHO = 
        ACRE = 
        SQIN = 
        SQFO = 
        SQYA = 
        SQMI = 
        SMIL = 
        SCMT = 
        SMET = 
        ARES = 
        HECT = 
        SQKI = 
        YARD = 
        KMET = 
        MILE = 
        USPI = 
        GBPI = 
        USQA = 
        GBQA = 
        USOU = 
        GBOU = 
        MILI = 
        CELI = 
        LITR = 
        MMET = 
        CMET = 
        METR = 
        PUND = 
        KILO = 
        INCH = 
        GRAM = 
        USGA = 
        GBGA = 
        FOOT = 
        TONS = 
        PIEC = 
    }
    class ISO20022.Caaa025001.UserInterface4Code {
        CRDO = 
        MRCP = 
        MDSP = 
        CRCP = 
        CDSP = 
    }
    class ISO20022.Caaa025001.Vehicle1 {
        + AddtlVhclData  : global::System.Collections.Generic.List~ISO20022.Caaa025001.Vehicle2~
        + DrvrOrVhclCard  : ISO20022.Caaa025001.PlainCardData17
        + MntncId  : String
        + RefrHrs  : String
        + TrlrHrs  : String
        + Hbmtr  : Decimal
        + Odmtr  : Decimal
        + RplcmntCar  : String
        + UnitNb  : String
        + VhclTagNtryMd  : String
        + VhclTag  : String
        + TrlrNb  : String
        + VhclNb  : String
    }
    ISO20022.Caaa025001.Vehicle1 *-- ISO20022.Caaa025001.Vehicle2
    ISO20022.Caaa025001.Vehicle1 *-- ISO20022.Caaa025001.PlainCardData17
    class ISO20022.Caaa025001.Vehicle2 {
        + Data  : String
        + NtryMd  : String
        + Tp  : String
    }
    class ISO20022.Caaa025001.Verification1Code {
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

## Entity ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa025001.ContentInformationType37||XmlElement()||
|#|RptRspn|ISO20022.Caaa025001.ReportResponse8||XmlElement()||
|#|Hdr|ISO20022.Caaa025001.Header70||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(RptRspn),validElement(Hdr))|

---

## Value ISO20022.Caaa025001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Caaa025001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2)[0-9]{2,2)[a-zA-Z0-9]{1,30)"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Caaa025001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.Acquirer10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ParamsVrsn|String||XmlElement()||
|+|Id|ISO20022.Caaa025001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Caaa025001.Action17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TmCond|ISO20022.Caaa025001.ProcessTiming6||XmlElement()||
|+|Rtry|ISO20022.Caaa025001.ProcessRetry3||XmlElement()||
|+|RmotAccs|ISO20022.Caaa025001.NetworkParameters7||XmlElement()||
|+|MsgToPres|ISO20022.Caaa025001.ActionMessage11||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TmCond),validElement(Rtry),validElement(RmotAccs),validElement(MsgToPres))|

---

## Value ISO20022.Caaa025001.ActionMessage11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MinDispTm|Decimal||XmlElement()||
|+|RspnReqrdFlg|String||XmlElement()||
|+|OutptBrcd|ISO20022.Caaa025001.OutputBarcode2||XmlElement()||
|+|MsgCnttSgntr|ISO20022.Caaa025001.ContentInformationType38||XmlElement()||
|+|MsgCntt|String||XmlElement()||
|+|Frmt|String||XmlElement()||
|+|InfQlfr|String||XmlElement()||
|+|MsgDstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OutptBrcd),validElement(MsgCnttSgntr))|

---

## Enum ISO20022.Caaa025001.ActionType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NCOF|Int32||XmlEnum("""NCOF""")||
||DNTA|Int32||XmlEnum("""DNTA""")||
||TALT|Int32||XmlEnum("""TALT""")||
||ACUP|Int32||XmlEnum("""ACUP""")||
||STOR|Int32||XmlEnum("""STOR""")||
||STAR|Int32||XmlEnum("""STAR""")||
||CHDA|Int32||XmlEnum("""CHDA""")||
||CDCV|Int32||XmlEnum("""CDCV""")||
||PINQ|Int32||XmlEnum("""PINQ""")||
||FLFW|Int32||XmlEnum("""FLFW""")||
||DCCQ|Int32||XmlEnum("""DCCQ""")||
||RQDT|Int32||XmlEnum("""RQDT""")||
||RFRL|Int32||XmlEnum("""RFRL""")||
||PRNT|Int32||XmlEnum("""PRNT""")||
||PINR|Int32||XmlEnum("""PINR""")||
||PINL|Int32||XmlEnum("""PINL""")||
||RQID|Int32||XmlEnum("""RQID""")||
||NOVR|Int32||XmlEnum("""NOVR""")||
||DISP|Int32||XmlEnum("""DISP""")||
||CPTR|Int32||XmlEnum("""CPTR""")||
||BUSY|Int32||XmlEnum("""BUSY""")||

---

## Value ISO20022.Caaa025001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Caaa025001.AddressType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Caaa025001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.AddressVerification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlCdDgts|String||XmlElement()||
|+|AdrDgts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PstlCdDgts""",PstlCdDgts,"""[0-9]{1,5)"""),validPattern("""AdrDgts""",AdrDgts,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Caaa025001.AggregationTransaction3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndvPmt|global::System.Collections.Generic.List<ISO20022.Caaa025001.DetailedAmount21>||XmlElement()||
|+|NbOfPmts|Decimal||XmlElement()||
|+|LastPmtDtTm|DateTime||XmlElement()||
|+|FrstPmtDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""IndvPmt""",IndvPmt),validElement(IndvPmt))|

---

## Enum ISO20022.Caaa025001.Algorithm26Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SMS3|Int32||XmlEnum("""SMS3""")||
||SHK2|Int32||XmlEnum("""SHK2""")||
||SHK1|Int32||XmlEnum("""SHK1""")||
||SH35|Int32||XmlEnum("""SH35""")||
||SH33|Int32||XmlEnum("""SH33""")||
||SH32|Int32||XmlEnum("""SH32""")||
||SH31|Int32||XmlEnum("""SH31""")||
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Caaa025001.Algorithm27Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||S34R|Int32||XmlEnum("""S34R""")||
||S34C|Int32||XmlEnum("""S34C""")||
||CCA3|Int32||XmlEnum("""CCA3""")||
||CCA2|Int32||XmlEnum("""CCA2""")||
||CCA1|Int32||XmlEnum("""CCA1""")||
||MCS3|Int32||XmlEnum("""MCS3""")||
||CM33|Int32||XmlEnum("""CM33""")||
||CM32|Int32||XmlEnum("""CM32""")||
||CM31|Int32||XmlEnum("""CM31""")||
||CMA2|Int32||XmlEnum("""CMA2""")||
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Caaa025001.Algorithm28Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SM4R|Int32||XmlEnum("""SM4R""")||
||SM4C|Int32||XmlEnum("""SM4C""")||
||UKA3|Int32||XmlEnum("""UKA3""")||
||UKA1|Int32||XmlEnum("""UKA1""")||
||SD5C|Int32||XmlEnum("""SD5C""")||
||E36R|Int32||XmlEnum("""E36R""")||
||E36C|Int32||XmlEnum("""E36C""")||
||E3DR|Int32||XmlEnum("""E3DR""")||
||EA2R|Int32||XmlEnum("""EA2R""")||
||EA9R|Int32||XmlEnum("""EA9R""")||
||EA5R|Int32||XmlEnum("""EA5R""")||
||N108|Int32||XmlEnum("""N108""")||
||DA25|Int32||XmlEnum("""DA25""")||
||DA19|Int32||XmlEnum("""DA19""")||
||DA12|Int32||XmlEnum("""DA12""")||
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||UKA2|Int32||XmlEnum("""UKA2""")||
||UKPT|Int32||XmlEnum("""UKPT""")||
||DKP9|Int32||XmlEnum("""DKP9""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Caaa025001.Algorithm29Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||S2S3|Int32||XmlEnum("""S2S3""")||
||SM25|Int32||XmlEnum("""SM25""")||
||SM23|Int32||XmlEnum("""SM23""")||
||SM35|Int32||XmlEnum("""SM35""")||
||SM32|Int32||XmlEnum("""SM32""")||
||SM33|Int32||XmlEnum("""SM33""")||
||SM22|Int32||XmlEnum("""SM22""")||
||DD25|Int32||XmlEnum("""DD25""")||
||DD23|Int32||XmlEnum("""DD23""")||
||DD35|Int32||XmlEnum("""DD35""")||
||DD33|Int32||XmlEnum("""DD33""")||
||DD32|Int32||XmlEnum("""DD32""")||
||DD22|Int32||XmlEnum("""DD22""")||
||EO25|Int32||XmlEnum("""EO25""")||
||EO23|Int32||XmlEnum("""EO23""")||
||EO35|Int32||XmlEnum("""EO35""")||
||EO22|Int32||XmlEnum("""EO22""")||
||EO32|Int32||XmlEnum("""EO32""")||
||EF25|Int32||XmlEnum("""EF25""")||
||EO33|Int32||XmlEnum("""EO33""")||
||EF23|Int32||XmlEnum("""EF23""")||
||EF35|Int32||XmlEnum("""EF35""")||
||EF33|Int32||XmlEnum("""EF33""")||
||EF22|Int32||XmlEnum("""EF22""")||
||EF32|Int32||XmlEnum("""EF32""")||
||ED22|Int32||XmlEnum("""ED22""")||
||ES25|Int32||XmlEnum("""ES25""")||
||ES23|Int32||XmlEnum("""ES23""")||
||ES35|Int32||XmlEnum("""ES35""")||
||ES33|Int32||XmlEnum("""ES33""")||
||ES32|Int32||XmlEnum("""ES32""")||
||ES22|Int32||XmlEnum("""ES22""")||
||ED25|Int32||XmlEnum("""ED25""")||
||ED23|Int32||XmlEnum("""ED23""")||
||ED35|Int32||XmlEnum("""ED35""")||
||ED33|Int32||XmlEnum("""ED33""")||
||ED32|Int32||XmlEnum("""ED32""")||
||ERS3|Int32||XmlEnum("""ERS3""")||
||RPSS|Int32||XmlEnum("""RPSS""")||
||ERS1|Int32||XmlEnum("""ERS1""")||
||ERS2|Int32||XmlEnum("""ERS2""")||

---

## Enum ISO20022.Caaa025001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Caaa025001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Caaa025001.AlgorithmIdentification31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caaa025001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caaa025001.AlgorithmIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caaa025001.Parameter12||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caaa025001.AlgorithmIdentification33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caaa025001.Parameter16||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caaa025001.AlgorithmIdentification34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caaa025001.Parameter18||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caaa025001.AlgorithmIdentification35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caaa025001.Parameter17||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caaa025001.AlgorithmIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Amount5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.AmountAndDirection93


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgn|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.AmountUnit1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POIN|Int32||XmlEnum("""POIN""")||
||MONE|Int32||XmlEnum("""MONE""")||

---

## Enum ISO20022.Caaa025001.AttendanceContext1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UATT|Int32||XmlEnum("""UATT""")||
||SATT|Int32||XmlEnum("""SATT""")||
||ATTD|Int32||XmlEnum("""ATTD""")||

---

## Enum ISO20022.Caaa025001.AttendanceContext2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SELF|Int32||XmlEnum("""SELF""")||
||FULL|Int32||XmlEnum("""FULL""")||
||CUST|Int32||XmlEnum("""CUST""")||
||CARR|Int32||XmlEnum("""CARR""")||
||ATTL|Int32||XmlEnum("""ATTL""")||

---

## Enum ISO20022.Caaa025001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Caaa025001.AuthenticatedData10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caaa025001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Caaa025001.AlgorithmIdentification31||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caaa025001.Recipient15Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Caaa025001.AuthenticationEntity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRML|Int32||XmlEnum("""TRML""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ICCD|Int32||XmlEnum("""ICCD""")||

---

## Enum ISO20022.Caaa025001.AuthenticationMethod6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TOKP|Int32||XmlEnum("""TOKP""")||
||FPIN|Int32||XmlEnum("""FPIN""")||
||MANU|Int32||XmlEnum("""MANU""")||
||ADDS|Int32||XmlEnum("""ADDS""")||
||CSEC|Int32||XmlEnum("""CSEC""")||
||PSVE|Int32||XmlEnum("""PSVE""")||
||CSCV|Int32||XmlEnum("""CSCV""")||
||CRYP|Int32||XmlEnum("""CRYP""")||
||CDHI|Int32||XmlEnum("""CDHI""")||
||BIOM|Int32||XmlEnum("""BIOM""")||
||ADDB|Int32||XmlEnum("""ADDB""")||
||CPSG|Int32||XmlEnum("""CPSG""")||
||SNCT|Int32||XmlEnum("""SNCT""")||
||SCNL|Int32||XmlEnum("""SCNL""")||
||SCRT|Int32||XmlEnum("""SCRT""")||
||PSWD|Int32||XmlEnum("""PSWD""")||
||PPSG|Int32||XmlEnum("""PPSG""")||
||NPIN|Int32||XmlEnum("""NPIN""")||

---

## Enum ISO20022.Caaa025001.AuthenticationMethod8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKNW|Int32||XmlEnum("""UKNW""")||
||TOKN|Int32||XmlEnum("""TOKN""")||
||CPSG|Int32||XmlEnum("""CPSG""")||
||ADDS|Int32||XmlEnum("""ADDS""")||
||SNCT|Int32||XmlEnum("""SNCT""")||
||CSEC|Int32||XmlEnum("""CSEC""")||
||SCNL|Int32||XmlEnum("""SCNL""")||
||SCRT|Int32||XmlEnum("""SCRT""")||
||TOKP|Int32||XmlEnum("""TOKP""")||
||PSWD|Int32||XmlEnum("""PSWD""")||
||PSVE|Int32||XmlEnum("""PSVE""")||
||PPSG|Int32||XmlEnum("""PPSG""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NPIN|Int32||XmlEnum("""NPIN""")||
||FPIN|Int32||XmlEnum("""FPIN""")||
||MOBL|Int32||XmlEnum("""MOBL""")||
||MERC|Int32||XmlEnum("""MERC""")||
||MANU|Int32||XmlEnum("""MANU""")||
||CSCV|Int32||XmlEnum("""CSCV""")||
||CRYP|Int32||XmlEnum("""CRYP""")||
||CDHI|Int32||XmlEnum("""CDHI""")||
||BIOM|Int32||XmlEnum("""BIOM""")||
||BYPS|Int32||XmlEnum("""BYPS""")||
||ADDB|Int32||XmlEnum("""ADDB""")||
||TOKA|Int32||XmlEnum("""TOKA""")||

---

## Enum ISO20022.Caaa025001.AuthenticationResult1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UCRP|Int32||XmlEnum("""UCRP""")||
||CRPT|Int32||XmlEnum("""CRPT""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||CARD|Int32||XmlEnum("""CARD""")||
||MRCH|Int32||XmlEnum("""MRCH""")||
||DENY|Int32||XmlEnum("""DENY""")||

---

## Value ISO20022.Caaa025001.AuthorisationResult17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TMSTrggr|ISO20022.Caaa025001.TMSTrigger1||XmlElement()||
|+|CmpltnReqrd|String||XmlElement()||
|+|AuthstnCd|String||XmlElement()||
|+|RspnToAuthstn|ISO20022.Caaa025001.ResponseType10||XmlElement()||
|+|AuthstnNtty|ISO20022.Caaa025001.GenericIdentification90||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TMSTrggr),validElement(RspnToAuthstn),validElement(AuthstnNtty))|

---

## Value ISO20022.Caaa025001.AuthorisationResult18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthstnCd|String||XmlElement()||
|+|RspnToAuthstn|ISO20022.Caaa025001.ResponseType10||XmlElement()||
|+|AuthstnNtty|ISO20022.Caaa025001.GenericIdentification90||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RspnToAuthstn),validElement(AuthstnNtty))|

---

## Value ISO20022.Caaa025001.BalanceInquiryResponse6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rct|global::System.Collections.Generic.List<ISO20022.Caaa025001.PaymentReceipt6>||XmlElement()||
|+|StordValAcct|global::System.Collections.Generic.List<ISO20022.Caaa025001.StoredValueAccount2>||XmlElement()||
|+|LltyAcct|ISO20022.Caaa025001.LoyaltyAccount3||XmlElement()||
|+|PmtAcct|ISO20022.Caaa025001.PaymentAccount3||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rct""",Rct),validElement(Rct),validList("""StordValAcct""",StordValAcct),validElement(StordValAcct),validElement(LltyAcct),validElement(PmtAcct),validElement(POITxId),validElement(SaleTxId))|

---

## Enum ISO20022.Caaa025001.BarcodeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPCA|Int32||XmlEnum("""UPCA""")||
||P417|Int32||XmlEnum("""P417""")||
||EAN8|Int32||XmlEnum("""EAN8""")||
||EA13|Int32||XmlEnum("""EA13""")||
||C039|Int32||XmlEnum("""C039""")||
||C025|Int32||XmlEnum("""C025""")||
||C128|Int32||XmlEnum("""C128""")||
||COQR|Int32||XmlEnum("""COQR""")||

---

## Value ISO20022.Caaa025001.BatchResponse7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrfrmdTx|global::System.Collections.Generic.List<ISO20022.Caaa025001.PerformedTransaction7>||XmlElement()||
|+|POIBtchId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleBtchId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrfrmdTx""",PrfrmdTx),validElement(PrfrmdTx),validElement(POIBtchId),validElement(SaleBtchId))|

---

## Value ISO20022.Caaa025001.BinRange1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HghrBin|String||XmlElement()||
|+|LwrBin|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HghrBin""",HghrBin,"""[0-9]{1,15)"""),validPattern("""LwrBin""",LwrBin,"""[0-9]{1,15)"""))|

---

## Enum ISO20022.Caaa025001.BusinessArea2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TOPT|Int32||XmlEnum("""TOPT""")||
||EOPT|Int32||XmlEnum("""EOPT""")||
||TKNF|Int32||XmlEnum("""TKNF""")||
||PPAY|Int32||XmlEnum("""PPAY""")||
||AIBD|Int32||XmlEnum("""AIBD""")||

---

## Enum ISO20022.Caaa025001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Caaa025001.CapturedSignature1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|ImgRef|String||XmlElement()||
|+|ImgData|String||XmlElement()||
|+|ImgFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.CardAccountType3Code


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

## Value ISO20022.Caaa025001.CardAcquisitionResponse3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrOrdr|global::System.Collections.Generic.List<ISO20022.Caaa025001.CustomerOrder1>||XmlElement()||
|+|LltyAcct|global::System.Collections.Generic.List<ISO20022.Caaa025001.LoyaltyAccount3>||XmlElement()||
|+|CstmrLang|String||XmlElement()||
|+|PmtBrnd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CstmrOrdr""",CstmrOrdr),validElement(CstmrOrdr),validList("""LltyAcct""",LltyAcct),validElement(LltyAcct),validElement(POITxId),validElement(SaleTxId))|

---

## Enum ISO20022.Caaa025001.CardDataReading5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDFL|Int32||XmlEnum("""CDFL""")||
||ECTL|Int32||XmlEnum("""ECTL""")||
||CTLS|Int32||XmlEnum("""CTLS""")||
||DFLE|Int32||XmlEnum("""DFLE""")||
||CICC|Int32||XmlEnum("""CICC""")||
||MGST|Int32||XmlEnum("""MGST""")||
||BRCD|Int32||XmlEnum("""BRCD""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||TAGC|Int32||XmlEnum("""TAGC""")||

---

## Enum ISO20022.Caaa025001.CardDataReading8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPTC|Int32||XmlEnum("""OPTC""")||
||QRCD|Int32||XmlEnum("""QRCD""")||
||UNKW|Int32||XmlEnum("""UNKW""")||
||SICC|Int32||XmlEnum("""SICC""")||
||CDFL|Int32||XmlEnum("""CDFL""")||
||ECTL|Int32||XmlEnum("""ECTL""")||
||CTLS|Int32||XmlEnum("""CTLS""")||
||DFLE|Int32||XmlEnum("""DFLE""")||
||CICC|Int32||XmlEnum("""CICC""")||
||MGST|Int32||XmlEnum("""MGST""")||
||BRCD|Int32||XmlEnum("""BRCD""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||TAGC|Int32||XmlEnum("""TAGC""")||

---

## Enum ISO20022.Caaa025001.CardFallback1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NFLB|Int32||XmlEnum("""NFLB""")||
||SFLB|Int32||XmlEnum("""SFLB""")||
||FFLB|Int32||XmlEnum("""FFLB""")||

---

## Enum ISO20022.Caaa025001.CardIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UUID|Int32||XmlEnum("""UUID""")||
||PRIV|Int32||XmlEnum("""PRIV""")||
||CPAN|Int32||XmlEnum("""CPAN""")||
||PHON|Int32||XmlEnum("""PHON""")||
||ISO2|Int32||XmlEnum("""ISO2""")||
||BARC|Int32||XmlEnum("""BARC""")||
||ACCT|Int32||XmlEnum("""ACCT""")||

---

## Value ISO20022.Caaa025001.CardPaymentEnvironment81


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SaleEnvt|ISO20022.Caaa025001.RetailerSaleEnvironment2||XmlElement()||
|+|PrtctdCrdhldrData|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
|+|Crdhldr|ISO20022.Caaa025001.Cardholder21||XmlElement()||
|+|MrchntTkn|ISO20022.Caaa025001.MerchantToken2||XmlElement()||
|+|PmtTkn|ISO20022.Caaa025001.Token1||XmlElement()||
|+|Wllt|ISO20022.Caaa025001.CustomerDevice3||XmlElement()||
|+|CstmrDvc|ISO20022.Caaa025001.CustomerDevice3||XmlElement()||
|+|LltyAcct|global::System.Collections.Generic.List<ISO20022.Caaa025001.LoyaltyAccount3>||XmlElement()||
|+|StordValAcct|global::System.Collections.Generic.List<ISO20022.Caaa025001.StoredValueAccount2>||XmlElement()||
|+|Chck|ISO20022.Caaa025001.Check1||XmlElement()||
|+|Card|ISO20022.Caaa025001.PaymentCard35||XmlElement()||
|+|POI|ISO20022.Caaa025001.PointOfInteraction15||XmlElement()||
|+|Mrchnt|ISO20022.Caaa025001.Organisation41||XmlElement()||
|+|SvcPrvdr|ISO20022.Caaa025001.Acquirer10||XmlElement()||
|+|Acqrr|ISO20022.Caaa025001.Acquirer10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SaleEnvt),validElement(PrtctdCrdhldrData),validElement(Crdhldr),validElement(MrchntTkn),validElement(PmtTkn),validElement(Wllt),validElement(CstmrDvc),validList("""LltyAcct""",LltyAcct),validElement(LltyAcct),validList("""StordValAcct""",StordValAcct),validElement(StordValAcct),validElement(Chck),validElement(Card),validElement(POI),validElement(Mrchnt),validElement(SvcPrvdr),validElement(Acqrr))|

---

## Enum ISO20022.Caaa025001.CardPaymentServiceType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CIDD|Int32||XmlEnum("""CIDD""")||
||CAFL|Int32||XmlEnum("""CAFL""")||
||CAFT|Int32||XmlEnum("""CAFT""")||
||UNLD|Int32||XmlEnum("""UNLD""")||
||VALC|Int32||XmlEnum("""VALC""")||
||RESA|Int32||XmlEnum("""RESA""")||
||RFND|Int32||XmlEnum("""RFND""")||
||QUCH|Int32||XmlEnum("""QUCH""")||
||PINC|Int32||XmlEnum("""PINC""")||
||ORCR|Int32||XmlEnum("""ORCR""")||
||LOAD|Int32||XmlEnum("""LOAD""")||
||DEFR|Int32||XmlEnum("""DEFR""")||
||CSHD|Int32||XmlEnum("""CSHD""")||
||CSHW|Int32||XmlEnum("""CSHW""")||
||CAVR|Int32||XmlEnum("""CAVR""")||
||CAFH|Int32||XmlEnum("""CAFH""")||
||CRDP|Int32||XmlEnum("""CRDP""")||
||CACT|Int32||XmlEnum("""CACT""")||
||BALC|Int32||XmlEnum("""BALC""")||

---

## Enum ISO20022.Caaa025001.CardPaymentServiceType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFCL|Int32||XmlEnum("""DFCL""")||
||GOPT|Int32||XmlEnum("""GOPT""")||
||RREC|Int32||XmlEnum("""RREC""")||
||FREC|Int32||XmlEnum("""FREC""")||
||ARES|Int32||XmlEnum("""ARES""")||
||PRES|Int32||XmlEnum("""PRES""")||
||URES|Int32||XmlEnum("""URES""")||
||IRES|Int32||XmlEnum("""IRES""")||

---

## Enum ISO20022.Caaa025001.CardPaymentServiceType16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PPMS|Int32||XmlEnum("""PPMS""")||
||CAFL|Int32||XmlEnum("""CAFL""")||
||CAFT|Int32||XmlEnum("""CAFT""")||
||UNLD|Int32||XmlEnum("""UNLD""")||
||VALC|Int32||XmlEnum("""VALC""")||
||RESA|Int32||XmlEnum("""RESA""")||
||RFND|Int32||XmlEnum("""RFND""")||
||QUCH|Int32||XmlEnum("""QUCH""")||
||PINC|Int32||XmlEnum("""PINC""")||
||ORCR|Int32||XmlEnum("""ORCR""")||
||LOAD|Int32||XmlEnum("""LOAD""")||
||DEFR|Int32||XmlEnum("""DEFR""")||
||CSHD|Int32||XmlEnum("""CSHD""")||
||CSHW|Int32||XmlEnum("""CSHW""")||
||CAVR|Int32||XmlEnum("""CAVR""")||
||CAFH|Int32||XmlEnum("""CAFH""")||
||CRDP|Int32||XmlEnum("""CRDP""")||
||CACT|Int32||XmlEnum("""CACT""")||
||BALC|Int32||XmlEnum("""BALC""")||

---

## Enum ISO20022.Caaa025001.CardPaymentServiceType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRFD|Int32||XmlEnum("""NRFD""")||
||INST|Int32||XmlEnum("""INST""")||
||CSHB|Int32||XmlEnum("""CSHB""")||
||INSA|Int32||XmlEnum("""INSA""")||
||INSI|Int32||XmlEnum("""INSI""")||
||VCAU|Int32||XmlEnum("""VCAU""")||
||SOAF|Int32||XmlEnum("""SOAF""")||
||RECP|Int32||XmlEnum("""RECP""")||
||PUCO|Int32||XmlEnum("""PUCO""")||
||NRES|Int32||XmlEnum("""NRES""")||
||LOYT|Int32||XmlEnum("""LOYT""")||
||GRTT|Int32||XmlEnum("""GRTT""")||
||DCCV|Int32||XmlEnum("""DCCV""")||
||AGGR|Int32||XmlEnum("""AGGR""")||

---

## Value ISO20022.Caaa025001.CardPaymentToken5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TknInittdInd|String||XmlElement()||
|+|TknAssrncMtd|String||XmlElement()||
|+|TknAssrncData|String||XmlElement()||
|+|TknAssrncLvl|Decimal||XmlElement()||
|+|TknRqstr|ISO20022.Caaa025001.PaymentTokenIdentifiers1||XmlElement()||
|+|TknChrtc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TknXpryDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|Tkn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TknAssrncMtd""",TknAssrncMtd,"""[0-9]{1,2)"""),validElement(TknRqstr),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3)"""),validPattern("""Tkn""",Tkn,"""[0-9]{8,28)"""))|

---

## Value ISO20022.Caaa025001.CardPaymentTransaction131


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyConvs|ISO20022.Caaa025001.CurrencyConversion31||XmlElement()||
|+|POIId|ISO20022.Caaa025001.GenericIdentification32||XmlElement()||
|+|TxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleRefId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CcyConvs),validElement(POIId),validElement(TxId))|

---

## Value ISO20022.Caaa025001.CardPaymentTransaction144


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyConvsElgblty|ISO20022.Caaa025001.CurrencyConversion29||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Caaa025001.Action17>||XmlElement()||
|+|PrtctdBal|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
|+|Bal|ISO20022.Caaa025001.AmountAndDirection93||XmlElement()||
|+|AddtlAvlblPdct|global::System.Collections.Generic.List<ISO20022.Caaa025001.Product5>||XmlElement()||
|+|NotAllwdPdctCd|global::System.Collections.Generic.List<ISO20022.Caaa025001.Product4>||XmlElement()||
|+|AllwdPdctCd|global::System.Collections.Generic.List<ISO20022.Caaa025001.Product4>||XmlElement()||
|+|AuthstnRslt|ISO20022.Caaa025001.AuthorisationResult17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CcyConvsElgblty),validList("""Actn""",Actn),validElement(Actn),validElement(PrtctdBal),validElement(Bal),validList("""AddtlAvlblPdct""",AddtlAvlblPdct),validElement(AddtlAvlblPdct),validList("""NotAllwdPdctCd""",NotAllwdPdctCd),validElement(NotAllwdPdctCd),validList("""AllwdPdctCd""",AllwdPdctCd),validElement(AllwdPdctCd),validElement(AuthstnRslt))|

---

## Value ISO20022.Caaa025001.CardPaymentTransactionDetails53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ICCRltdData|String||XmlElement()||
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Caaa025001.ExternallyDefinedData5>||XmlElement()||
|+|TtlAuthrsdAmt|Decimal||XmlElement()||
|+|CmpltnSeqCntr|Decimal||XmlElement()||
|+|CmpltnSeqNb|Decimal||XmlElement()||
|+|ReSubmissnCntr|Decimal||XmlElement()||
|+|DlvryLctn|String||XmlElement()||
|+|SaleItm|global::System.Collections.Generic.List<ISO20022.Caaa025001.Product6>||XmlElement()||
|+|PdctCdSetId|String||XmlElement()||
|+|AggtnTx|ISO20022.Caaa025001.AggregationTransaction3||XmlElement()||
|+|Rcrng|ISO20022.Caaa025001.RecurringTransaction6||XmlElement()||
|+|Instlmt|global::System.Collections.Generic.List<ISO20022.Caaa025001.Instalment5>||XmlElement()||
|+|CcyConvsRslt|ISO20022.Caaa025001.CurrencyConversion30||XmlElement()||
|+|AcctTp|String||XmlElement()||
|+|UattnddLvlCtgy|String||XmlElement()||
|+|OnLineRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|VldtyDt|DateTime||XmlElement()||
|+|InvcAmt|Decimal||XmlElement()||
|+|AuthrsdAmt|Decimal||XmlElement()||
|+|ReqdAmt|Decimal||XmlElement()||
|+|DtldAmt|ISO20022.Caaa025001.DetailedAmount15||XmlElement()||
|+|AmtQlfr|String||XmlElement()||
|+|CmltvAmt|Decimal||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""SaleItm""",SaleItm),validElement(SaleItm),validElement(AggtnTx),validElement(Rcrng),validList("""Instlmt""",Instlmt),validElement(Instlmt),validElement(CcyConvsRslt),validPattern("""UattnddLvlCtgy""",UattnddLvlCtgy,"""[0-9]{1,35)"""),validElement(DtldAmt),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.CardProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CONS|Int32||XmlEnum("""CONS""")||
||COMM|Int32||XmlEnum("""COMM""")||

---

## Value ISO20022.Caaa025001.Cardholder21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MobData|global::System.Collections.Generic.List<ISO20022.Caaa025001.MobileData6>||XmlElement()||
|+|PrsnlData|String||XmlElement()||
|+|TxVrfctnRslt|global::System.Collections.Generic.List<ISO20022.Caaa025001.TransactionVerificationResult4>||XmlElement()||
|+|Authntcn|global::System.Collections.Generic.List<ISO20022.Caaa025001.CardholderAuthentication17>||XmlElement()||
|+|Vhcl|ISO20022.Caaa025001.Vehicle1||XmlElement()||
|+|TripNb|String||XmlElement()||
|+|ShppgAdr|ISO20022.Caaa025001.PostalAddress22||XmlElement()||
|+|BllgAdr|ISO20022.Caaa025001.PostalAddress22||XmlElement()||
|+|Lang|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Caaa025001.PersonIdentification15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MobData""",MobData),validElement(MobData),validList("""TxVrfctnRslt""",TxVrfctnRslt),validElement(TxVrfctnRslt),validList("""Authntcn""",Authntcn),validElement(Authntcn),validElement(Vhcl),validElement(ShppgAdr),validElement(BllgAdr),validElement(Id))|

---

## Value ISO20022.Caaa025001.CardholderAuthentication17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnAddtlInf|ISO20022.Caaa025001.ExternallyDefinedData5||XmlElement()||
|+|AuthntcnRslt|String||XmlElement()||
|+|AuthntcnLvl|String||XmlElement()||
|+|AuthntcnTp|String||XmlElement()||
|+|AdrVrfctn|ISO20022.Caaa025001.AddressVerification1||XmlElement()||
|+|CrdhldrId|ISO20022.Caaa025001.PersonIdentification15||XmlElement()||
|+|CrdhldrOnLinePIN|ISO20022.Caaa025001.OnLinePIN11||XmlElement()||
|+|PrtctdAuthntcnVal|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
|+|AuthntcnVal|String||XmlElement()||
|+|AuthntcnXmptn|String||XmlElement()||
|+|AuthntcnMtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcnAddtlInf),validElement(AdrVrfctn),validElement(CrdhldrId),validElement(CrdhldrOnLinePIN),validElement(PrtctdAuthntcnVal))|

---

## Enum ISO20022.Caaa025001.CardholderVerificationCapability4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||NOVF|Int32||XmlEnum("""NOVF""")||
||NBIO|Int32||XmlEnum("""NBIO""")||
||SCEC|Int32||XmlEnum("""SCEC""")||
||PKIS|Int32||XmlEnum("""PKIS""")||
||NPIN|Int32||XmlEnum("""NPIN""")||
||FEPN|Int32||XmlEnum("""FEPN""")||
||FCPN|Int32||XmlEnum("""FCPN""")||
||FDSG|Int32||XmlEnum("""FDSG""")||
||FBIO|Int32||XmlEnum("""FBIO""")||
||FBIG|Int32||XmlEnum("""FBIG""")||
||MNVR|Int32||XmlEnum("""MNVR""")||
||MNSG|Int32||XmlEnum("""MNSG""")||
||CHDT|Int32||XmlEnum("""CHDT""")||
||APKI|Int32||XmlEnum("""APKI""")||

---

## Value ISO20022.Caaa025001.CashAccount40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prxy|ISO20022.Caaa025001.ProxyAccountIdentification1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Tp|ISO20022.Caaa025001.CashAccountType2Choice||XmlElement()||
|+|Id|ISO20022.Caaa025001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Caaa025001.CashAccountType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.CategoryPurpose1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Caaa025001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Caaa025001.Check1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|ChckTp|String||XmlElement()||
|+|ChckTrckData2|ISO20022.Caaa025001.TrackData2||XmlElement()||
|+|ChckCardNb|String||XmlElement()||
|+|ChckNb|String||XmlElement()||
|+|AcctNb|String||XmlElement()||
|+|BkId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ChckTrckData2))|

---

## Enum ISO20022.Caaa025001.CheckType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERS|Int32||XmlEnum("""PERS""")||
||PAYR|Int32||XmlEnum("""PAYR""")||
||GOVC|Int32||XmlEnum("""GOVC""")||
||BUSI|Int32||XmlEnum("""BUSI""")||
||BANK|Int32||XmlEnum("""BANK""")||

---

## Value ISO20022.Caaa025001.Commission18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Commission19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.CommunicationAddress9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlCtctInf|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|PstlAdr|ISO20022.Caaa025001.PostalAddress22||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CstmrSvc""",CstmrSvc,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""Phne""",Phne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validElement(PstlAdr))|

---

## Value ISO20022.Caaa025001.CommunicationCharacteristics5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PhysIntrfc|ISO20022.Caaa025001.PhysicalInterfaceParameter1||XmlElement()||
|+|Params|ISO20022.Caaa025001.NetworkParameters7||XmlElement()||
|+|Actv|String||XmlElement()||
|+|RmotPty|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ComTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PhysIntrfc),validElement(Params),validRequired("""RmotPty""",RmotPty))|

---

## Value ISO20022.Caaa025001.Contact13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdMtd|String||XmlElement()||
|+|Othr|global::System.Collections.Generic.List<ISO20022.Caaa025001.OtherContact1>||XmlElement()||
|+|Dept|String||XmlElement()||
|+|Rspnsblty|String||XmlElement()||
|+|JobTitl|String||XmlElement()||
|+|EmailPurp|String||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|MobNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""MobNb""",MobNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Caaa025001.ContentInformationType37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Caaa025001.AuthenticatedData10||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Value ISO20022.Caaa025001.ContentInformationType38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgndData|ISO20022.Caaa025001.SignedData9||XmlElement()||
|+|AuthntcdData|ISO20022.Caaa025001.AuthenticatedData10||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgndData),validElement(AuthntcdData))|

---

## Value ISO20022.Caaa025001.ContentInformationType39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstdData|ISO20022.Caaa025001.DigestedData6||XmlElement()||
|+|SgndData|ISO20022.Caaa025001.SignedData9||XmlElement()||
|+|AuthntcdData|ISO20022.Caaa025001.AuthenticatedData10||XmlElement()||
|+|EnvlpdData|ISO20022.Caaa025001.EnvelopedData11||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DgstdData),validElement(SgndData),validElement(AuthntcdData),validElement(EnvlpdData))|

---

## Value ISO20022.Caaa025001.ContentInformationType40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Caaa025001.EnvelopedData11||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Enum ISO20022.Caaa025001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Value ISO20022.Caaa025001.CreditTransferContext1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctdCdtrAcct|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|CdtrAcct|ISO20022.Caaa025001.CashAccount40||XmlElement()||
|+|Cdtr|ISO20022.Caaa025001.PartyIdentification272||XmlElement()||
|+|PrtctdDbtrAcct|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|DbtrAcct|ISO20022.Caaa025001.CashAccount40||XmlElement()||
|+|Dbtr|ISO20022.Caaa025001.PartyIdentification272||XmlElement()||
|+|SysToNtfy|String||XmlElement()||
|+|WaitForNtfctnBfrEndg|String||XmlElement()||
|+|AutomtcNtfctnOfCshMvmnt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdCdtrAcct),validElement(CdtrAcct),validElement(Cdtr),validElement(PrtctdDbtrAcct),validElement(DbtrAcct),validElement(Dbtr))|

---

## Value ISO20022.Caaa025001.CryptographicKey18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlMgmtInf|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericInformation1>||XmlElement()||
|+|KeyChckVal|String||XmlElement()||
|+|PrtctdCmpntWthAuthrsdAccs|global::System.Collections.Generic.List<ISO20022.Caaa025001.ContentInformationType39>||XmlElement()||
|+|CmpntWthAuthrsdAccs|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericIdentification186>||XmlElement()||
|+|KeyVal|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|DeactvtnDt|DateTime||XmlElement()||
|+|ActvtnDt|DateTime||XmlElement()||
|+|Fctn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|ItmNb|String||XmlElement()||
|+|SctyPrfl|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlMgmtInf""",AddtlMgmtInf),validElement(AddtlMgmtInf),validList("""PrtctdCmpntWthAuthrsdAccs""",PrtctdCmpntWthAuthrsdAccs),validElement(PrtctdCmpntWthAuthrsdAccs),validList("""CmpntWthAuthrsdAccs""",CmpntWthAuthrsdAccs),validElement(CmpntWthAuthrsdAccs),validElement(KeyVal))|

---

## Enum ISO20022.Caaa025001.CryptographicKeyType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EDE4|Int32||XmlEnum("""EDE4""")||
||AES5|Int32||XmlEnum("""AES5""")||
||AES9|Int32||XmlEnum("""AES9""")||
||DKP9|Int32||XmlEnum("""DKP9""")||
||EDE3|Int32||XmlEnum("""EDE3""")||
||AES2|Int32||XmlEnum("""AES2""")||

---

## Value ISO20022.Caaa025001.CurrencyConversion29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DclrtnDtls|global::System.Collections.Generic.List<ISO20022.Caaa025001.ActionMessage11>||XmlElement()||
|+|MrkUpDtls|global::System.Collections.Generic.List<ISO20022.Caaa025001.Commission18>||XmlElement()||
|+|ComssnDtls|global::System.Collections.Generic.List<ISO20022.Caaa025001.Commission19>||XmlElement()||
|+|OrgnlAmt|ISO20022.Caaa025001.OriginalAmountDetails1||XmlElement()||
|+|AplblBinRg|global::System.Collections.Generic.List<ISO20022.Caaa025001.BinRange1>||XmlElement()||
|+|SrcCcy|ISO20022.Caaa025001.CurrencyDetails2||XmlElement()||
|+|VldUntil|DateTime||XmlElement()||
|+|VldFr|DateTime||XmlElement()||
|+|QtnDt|DateTime||XmlElement()||
|+|NvrtdXchgRate|Decimal||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|RsltgAmt|Decimal||XmlElement()||
|+|TrgtCcy|ISO20022.Caaa025001.CurrencyDetails3||XmlElement()||
|+|CcyConvsId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DclrtnDtls""",DclrtnDtls),validElement(DclrtnDtls),validList("""MrkUpDtls""",MrkUpDtls),validElement(MrkUpDtls),validList("""ComssnDtls""",ComssnDtls),validElement(ComssnDtls),validElement(OrgnlAmt),validList("""AplblBinRg""",AplblBinRg),validElement(AplblBinRg),validElement(SrcCcy),validElement(TrgtCcy))|

---

## Value ISO20022.Caaa025001.CurrencyConversion30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Convs|ISO20022.Caaa025001.CurrencyConversion29||XmlElement()||
|+|AccptdByCrdhldr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Convs))|

---

## Value ISO20022.Caaa025001.CurrencyConversion31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ConvsDtls|global::System.Collections.Generic.List<ISO20022.Caaa025001.CurrencyConversion29>||XmlElement()||
|+|RsltRsn|String||XmlElement()||
|+|Rslt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""ConvsDtls""",ConvsDtls),validElement(ConvsDtls))|

---

## Enum ISO20022.Caaa025001.CurrencyConversionResponse3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATG|Int32||XmlEnum("""CATG""")||
||REST|Int32||XmlEnum("""REST""")||
||NDCC|Int32||XmlEnum("""NDCC""")||
||IRAT|Int32||XmlEnum("""IRAT""")||
||IPRD|Int32||XmlEnum("""IPRD""")||
||IMER|Int32||XmlEnum("""IMER""")||
||ICRD|Int32||XmlEnum("""ICRD""")||
||DCCA|Int32||XmlEnum("""DCCA""")||
||ODCC|Int32||XmlEnum("""ODCC""")||

---

## Value ISO20022.Caaa025001.CurrencyDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Dcml|Decimal||XmlElement()||
|+|NmrcCd|String||XmlElement()||
|+|AlphaCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NmrcCd""",NmrcCd,"""[0-9]{3)"""),validPattern("""AlphaCd""",AlphaCd,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Caaa025001.CurrencyDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Dcml|Decimal||XmlElement()||
|+|NmrcCd|String||XmlElement()||
|+|AlphaCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NmrcCd""",NmrcCd,"""[0-9]{3)"""),validPattern("""AlphaCd""",AlphaCd,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Caaa025001.CustomerDevice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prvdr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.CustomerOrder1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|AccsdBy|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|CurAmt|Decimal||XmlElement()||
|+|FrcstdAmt|Decimal||XmlElement()||
|+|Unit|String||XmlElement()||
|+|EndDt|DateTime||XmlElement()||
|+|StartDt|DateTime||XmlElement()||
|+|OpnOrdrStat|String||XmlElement()||
|+|SaleRefId|String||XmlElement()||
|+|CstmrOrdrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Caaa025001.DateAndPlaceOfBirth1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfBirth|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2)"""))|

---

## Value ISO20022.Caaa025001.DetailedAmount15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Srchrg|global::System.Collections.Generic.List<ISO20022.Caaa025001.DetailedAmount4>||XmlElement()||
|+|ValAddedTax|global::System.Collections.Generic.List<ISO20022.Caaa025001.DetailedAmount4>||XmlElement()||
|+|Rbt|global::System.Collections.Generic.List<ISO20022.Caaa025001.DetailedAmount4>||XmlElement()||
|+|Fees|global::System.Collections.Generic.List<ISO20022.Caaa025001.DetailedAmount4>||XmlElement()||
|+|Grtty|Decimal||XmlElement()||
|+|CshBck|Decimal||XmlElement()||
|+|AmtGoodsAndSvcs|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Srchrg""",Srchrg),validElement(Srchrg),validList("""ValAddedTax""",ValAddedTax),validElement(ValAddedTax),validList("""Rbt""",Rbt),validElement(Rbt),validList("""Fees""",Fees),validElement(Fees))|

---

## Value ISO20022.Caaa025001.DetailedAmount21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|ICCRltdData|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.DetailedAmount4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Labl|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.DigestedData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dgst|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caaa025001.EncapsulatedContent3||XmlElement()||
|+|DgstAlgo|ISO20022.Caaa025001.AlgorithmIdentification36||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(DgstAlgo))|

---

## Value ISO20022.Caaa025001.DirectDebitContext1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MndtRltdInf|ISO20022.Caaa025001.MandateRelatedInformation17||XmlElement()||
|+|PrtctdCdtrAcct|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|CdtrAcct|ISO20022.Caaa025001.CashAccount40||XmlElement()||
|+|Cdtr|ISO20022.Caaa025001.PartyIdentification272||XmlElement()||
|+|PrtctdDbtrAcct|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|DbtrAcct|ISO20022.Caaa025001.CashAccount40||XmlElement()||
|+|Dbtr|ISO20022.Caaa025001.PartyIdentification272||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MndtRltdInf),validElement(PrtctdCdtrAcct),validElement(CdtrAcct),validElement(Cdtr),validElement(PrtctdDbtrAcct),validElement(DbtrAcct),validElement(Dbtr))|

---

## Value ISO20022.Caaa025001.DisplayCapabilities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LineWidth|Decimal||XmlElement()||
|+|NbOfLines|Decimal||XmlElement()||
|+|AvlblFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Dstn|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Dstn""",Dstn))|

---

## Type ISO20022.Caaa025001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AccptrTxLgRptRspn|ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AccptrTxLgRptRspn))|

---

## Enum ISO20022.Caaa025001.DocumentType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VCHR|Int32||XmlEnum("""VCHR""")||
||RPIN|Int32||XmlEnum("""RPIN""")||
||SRCP|Int32||XmlEnum("""SRCP""")||
||HRCP|Int32||XmlEnum("""HRCP""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||JNRL|Int32||XmlEnum("""JNRL""")||

---

## Value ISO20022.Caaa025001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.EncryptedContent7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Caaa025001.AlgorithmIdentification32||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Caaa025001.EncryptionFormat2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||I238|Int32||XmlEnum("""I238""")||
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Caaa025001.EnvelopedData11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Caaa025001.EncryptedContent7||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caaa025001.Recipient15Choice>||XmlElement()||
|+|OrgtrInf|ISO20022.Caaa025001.OriginatorInformation1||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt),validElement(OrgtrInf))|

---

## Enum ISO20022.Caaa025001.Exemption1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TMBE|Int32||XmlEnum("""TMBE""")||
||PKGE|Int32||XmlEnum("""PKGE""")||
||TRAE|Int32||XmlEnum("""TRAE""")||
||SCAD|Int32||XmlEnum("""SCAD""")||
||SCPE|Int32||XmlEnum("""SCPE""")||
||RECP|Int32||XmlEnum("""RECP""")||
||MINT|Int32||XmlEnum("""MINT""")||
||LOWA|Int32||XmlEnum("""LOWA""")||

---

## Value ISO20022.Caaa025001.ExternallyDefinedData5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|PrtctdVal|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|Val|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdVal))|

---

## Enum ISO20022.Caaa025001.Frequency3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEND|Int32||XmlEnum("""TEND""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MIAN|Int32||XmlEnum("""MIAN""")||
||QURT|Int32||XmlEnum("""QURT""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Caaa025001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Caaa025001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Caaa025001.GenericIdentification176


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caaa025001.GenericIdentification177


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Glctn|ISO20022.Caaa025001.Geolocation1||XmlElement()||
|+|RmotAccs|ISO20022.Caaa025001.NetworkParameters7||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Glctn),validElement(RmotAccs),validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caaa025001.GenericIdentification186


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Caaa025001.GenericIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GenericIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GenericIdentification48


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GenericIdentification90


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caaa025001.GenericInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GenericOrganisationIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Caaa025001.OrganisationIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Caaa025001.GenericPersonIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Caaa025001.PersonIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Caaa025001.Geolocation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Caaa025001.GeolocationUTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Caaa025001.GeolocationGeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints))|

---

## Value ISO20022.Caaa025001.GeolocationGeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GeolocationUTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|String||XmlElement()||
|+|UTMEstwrd|String||XmlElement()||
|+|UTMZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.GracePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrUnitTp|String||XmlElement()||
|+|UnitTp|String||XmlElement()||
|+|Tm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Tm""",Tm,"""[0-9]{1,3)"""))|

---

## Enum ISO20022.Caaa025001.GracePeriodUnitType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DAYS|Int32||XmlEnum("""DAYS""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||PMTS|Int32||XmlEnum("""PMTS""")||
||WEKS|Int32||XmlEnum("""WEKS""")||

---

## Value ISO20022.Caaa025001.Header70


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Caaa025001.Traceability8>||XmlElement()||
|+|RcptPty|ISO20022.Caaa025001.GenericIdentification177||XmlElement()||
|+|InitgPty|ISO20022.Caaa025001.GenericIdentification176||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|Decimal||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validElement(RcptPty),validElement(InitgPty),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3)"""))|

---

## Enum ISO20022.Caaa025001.InformationQualify1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VCHR|Int32||XmlEnum("""VCHR""")||
||STAT|Int32||XmlEnum("""STAT""")||
||SOND|Int32||XmlEnum("""SOND""")||
||RCPT|Int32||XmlEnum("""RCPT""")||
||POIR|Int32||XmlEnum("""POIR""")||
||INPT|Int32||XmlEnum("""INPT""")||
||ERRO|Int32||XmlEnum("""ERRO""")||
||DOCT|Int32||XmlEnum("""DOCT""")||
||DISP|Int32||XmlEnum("""DISP""")||
||CUSA|Int32||XmlEnum("""CUSA""")||

---

## Value ISO20022.Caaa025001.Instalment5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PlanNtce|global::System.Collections.Generic.List<ISO20022.Caaa025001.ActionMessage11>||XmlElement()||
|+|GracePrd|global::System.Collections.Generic.List<ISO20022.Caaa025001.GracePeriod1>||XmlElement()||
|+|IntrstRate|global::System.Collections.Generic.List<ISO20022.Caaa025001.InterestRateDetails1>||XmlElement()||
|+|DtldChrgs|global::System.Collections.Generic.List<ISO20022.Caaa025001.InstalmentAmountDetails1>||XmlElement()||
|+|Chrgs|Decimal||XmlElement()||
|+|LastAmt|Decimal||XmlElement()||
|+|SbsqntAmt|Decimal||XmlElement()||
|+|FrstAmt|Decimal||XmlElement()||
|+|TtlAmt|ISO20022.Caaa025001.ActiveCurrencyAndAmount||XmlElement()||
|+|FrstPmtDt|DateTime||XmlElement()||
|+|TtlNbOfPmts|Decimal||XmlElement()||
|+|InstlmtPrd|Decimal||XmlElement()||
|+|PrdUnit|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|PlanOwnr|String||XmlElement()||
|+|PlanId|String||XmlElement()||
|+|InstlmtPlan|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PlanNtce""",PlanNtce),validElement(PlanNtce),validList("""GracePrd""",GracePrd),validElement(GracePrd),validList("""IntrstRate""",IntrstRate),validElement(IntrstRate),validList("""DtldChrgs""",DtldChrgs),validElement(DtldChrgs),validElement(TtlAmt))|

---

## Value ISO20022.Caaa025001.InstalmentAmountDetails1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pctg|Decimal||XmlElement()||
|+|Amt|ISO20022.Caaa025001.Amount5||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Enum ISO20022.Caaa025001.InstalmentAmountDetailsType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AFCO|Int32||XmlEnum("""AFCO""")||
||EXPN|Int32||XmlEnum("""EXPN""")||
||FEES|Int32||XmlEnum("""FEES""")||
||FUNA|Int32||XmlEnum("""FUNA""")||
||INSU|Int32||XmlEnum("""INSU""")||
||OTHC|Int32||XmlEnum("""OTHC""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||RQST|Int32||XmlEnum("""RQST""")||
||TAXX|Int32||XmlEnum("""TAXX""")||

---

## Enum ISO20022.Caaa025001.InstalmentPeriod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANNU|Int32||XmlEnum("""ANNU""")||
||MNTH|Int32||XmlEnum("""MNTH""")||

---

## Enum ISO20022.Caaa025001.InstalmentPlan1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFRI|Int32||XmlEnum("""DFRI""")||
||NQPM|Int32||XmlEnum("""NQPM""")||
||EQPM|Int32||XmlEnum("""EQPM""")||

---

## Enum ISO20022.Caaa025001.InterestRate1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NTRT|Int32||XmlEnum("""NTRT""")||
||GSRT|Int32||XmlEnum("""GSRT""")||

---

## Value ISO20022.Caaa025001.InterestRateDetails1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Prd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.IssuerAndSerialNumber2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Caaa025001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Caaa025001.KEK9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caaa025001.AlgorithmIdentification32||XmlElement()||
|+|KEKId|ISO20022.Caaa025001.KEKIdentifier7||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Caaa025001.KEKIdentifier7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.KeyTransport10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caaa025001.AlgorithmIdentification35||XmlElement()||
|+|RcptId|ISO20022.Caaa025001.Recipient13Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Caaa025001.KeyUsage1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||KEYD|Int32||XmlEnum("""KEYD""")||
||KEYX|Int32||XmlEnum("""KEYX""")||
||KEYI|Int32||XmlEnum("""KEYI""")||
||KEYG|Int32||XmlEnum("""KEYG""")||
||PINV|Int32||XmlEnum("""PINV""")||
||PIND|Int32||XmlEnum("""PIND""")||
||PINE|Int32||XmlEnum("""PINE""")||
||SUGV|Int32||XmlEnum("""SUGV""")||
||SIGG|Int32||XmlEnum("""SIGG""")||
||MACV|Int32||XmlEnum("""MACV""")||
||MACG|Int32||XmlEnum("""MACG""")||
||TRNX|Int32||XmlEnum("""TRNX""")||
||TRNI|Int32||XmlEnum("""TRNI""")||
||DDEC|Int32||XmlEnum("""DDEC""")||
||DENC|Int32||XmlEnum("""DENC""")||
||DCPT|Int32||XmlEnum("""DCPT""")||
||ENCR|Int32||XmlEnum("""ENCR""")||

---

## Value ISO20022.Caaa025001.LocalInstrument2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Caaa025001.LocationCategory3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VNDG|Int32||XmlEnum("""VNDG""")||
||SSLE|Int32||XmlEnum("""SSLE""")||
||MSLE|Int32||XmlEnum("""MSLE""")||
||MPMP|Int32||XmlEnum("""MPMP""")||
||MPOI|Int32||XmlEnum("""MPOI""")||
||IPMP|Int32||XmlEnum("""IPMP""")||
||INDR|Int32||XmlEnum("""INDR""")||

---

## Enum ISO20022.Caaa025001.LocationCategory4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VIRT|Int32||XmlEnum("""VIRT""")||
||FIXD|Int32||XmlEnum("""FIXD""")||
||NMDC|Int32||XmlEnum("""NMDC""")||
||ABRD|Int32||XmlEnum("""ABRD""")||

---

## Value ISO20022.Caaa025001.LoyaltyAccount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bal|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Unit|String||XmlElement()||
|+|OwnrNm|String||XmlElement()||
|+|Prvdr|String||XmlElement()||
|+|Brnd|String||XmlElement()||
|+|IdTp|String||XmlElement()||
|+|NtryMd|String||XmlElement()||
|+|LltyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Caaa025001.LoyaltyAmount1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Unit|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.LoyaltyHandling1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REQU|Int32||XmlEnum("""REQU""")||
||PROP|Int32||XmlEnum("""PROP""")||
||PRCS|Int32||XmlEnum("""PRCS""")||
||DENY|Int32||XmlEnum("""DENY""")||
||ALLO|Int32||XmlEnum("""ALLO""")||

---

## Value ISO20022.Caaa025001.LoyaltyRebates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SaleItmRbt|global::System.Collections.Generic.List<ISO20022.Caaa025001.SaleItemRebate1>||XmlElement()||
|+|RbtLabl|String||XmlElement()||
|+|TtlRbt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SaleItmRbt""",SaleItmRbt),validElement(SaleItmRbt))|

---

## Value ISO20022.Caaa025001.LoyaltyResponse3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rslt|global::System.Collections.Generic.List<ISO20022.Caaa025001.LoyaltyResult3>||XmlElement()||
|+|POIRcncltnId|String||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rslt""",Rslt),validElement(Rslt),validElement(POITxId),validElement(SaleTxId))|

---

## Value ISO20022.Caaa025001.LoyaltyResult3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rbts|ISO20022.Caaa025001.LoyaltyRebates1||XmlElement()||
|+|SvrData|ISO20022.Caaa025001.LoyaltyServerData1||XmlElement()||
|+|Amt|ISO20022.Caaa025001.LoyaltyAmount1||XmlElement()||
|+|Acct|ISO20022.Caaa025001.LoyaltyAccount3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rbts),validElement(SvrData),validElement(Amt),validElement(Acct))|

---

## Value ISO20022.Caaa025001.LoyaltyServerData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstRcncltnId|String||XmlElement()||
|+|LltyTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|ApprvlCd|String||XmlElement()||
|+|LltySvrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LltyTxId))|

---

## Value ISO20022.Caaa025001.LoyaltyTransactionTotals1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldAmt|ISO20022.Caaa025001.DetailedAmount15||XmlElement()||
|+|CmltvAmt|Decimal||XmlElement()||
|+|TtlNb|Decimal||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|CardPdctPrfl|String||XmlElement()||
|+|LltyUnit|String||XmlElement()||
|+|POIGrpId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtldAmt),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.LoyaltyTypeTransactionTotals1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REDR|Int32||XmlEnum("""REDR""")||
||REBR|Int32||XmlEnum("""REBR""")||
||AWRR|Int32||XmlEnum("""AWRR""")||
||REDE|Int32||XmlEnum("""REDE""")||
||REBA|Int32||XmlEnum("""REBA""")||
||AWRD|Int32||XmlEnum("""AWRD""")||

---

## Value ISO20022.Caaa025001.MandateRelatedInformation17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctdMndtImg|ISO20022.Caaa025001.ContentInformationType39||XmlElement()||
|+|MndtImg|String||XmlElement()||
|+|DtOfSgntr|DateTime||XmlElement()||
|+|MndtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdMndtImg))|

---

## Value ISO20022.Caaa025001.MemoryCharacteristics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Unit|String||XmlElement()||
|+|FreeSz|Decimal||XmlElement()||
|+|TtlSz|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.MemoryUnit1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TERA|Int32||XmlEnum("""TERA""")||
||PETA|Int32||XmlEnum("""PETA""")||
||MEGA|Int32||XmlEnum("""MEGA""")||
||KILO|Int32||XmlEnum("""KILO""")||
||GIGA|Int32||XmlEnum("""GIGA""")||
||EXAB|Int32||XmlEnum("""EXAB""")||
||BYTE|Int32||XmlEnum("""BYTE""")||

---

## Value ISO20022.Caaa025001.MerchantToken2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TknInittdInd|String||XmlElement()||
|+|TknAssrncMtd|String||XmlElement()||
|+|TknAssrncData|String||XmlElement()||
|+|TknAssrncLvl|Decimal||XmlElement()||
|+|TknRqstr|ISO20022.Caaa025001.PaymentTokenIdentifiers1||XmlElement()||
|+|TknChrtc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TknXpryDt|String||XmlElement()||
|+|Tkn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TknAssrncMtd""",TknAssrncMtd,"""[0-9]{1,2)"""),validElement(TknRqstr))|

---

## Enum ISO20022.Caaa025001.MessageFunction46Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DCRP|Int32||XmlEnum("""DCRP""")||
||DCRQ|Int32||XmlEnum("""DCRQ""")||
||TRPP|Int32||XmlEnum("""TRPP""")||
||TRPQ|Int32||XmlEnum("""TRPQ""")||
||NFRP|Int32||XmlEnum("""NFRP""")||
||NFRQ|Int32||XmlEnum("""NFRQ""")||
||TRNA|Int32||XmlEnum("""TRNA""")||
||TRNR|Int32||XmlEnum("""TRNR""")||
||CDDP|Int32||XmlEnum("""CDDP""")||
||CDDR|Int32||XmlEnum("""CDDR""")||
||CDDK|Int32||XmlEnum("""CDDK""")||
||CDDQ|Int32||XmlEnum("""CDDQ""")||
||RVRR|Int32||XmlEnum("""RVRR""")||
||RVRA|Int32||XmlEnum("""RVRA""")||
||RCLP|Int32||XmlEnum("""RCLP""")||
||RCLQ|Int32||XmlEnum("""RCLQ""")||
||FRVR|Int32||XmlEnum("""FRVR""")||
||FRVA|Int32||XmlEnum("""FRVA""")||
||FCMK|Int32||XmlEnum("""FCMK""")||
||FCMV|Int32||XmlEnum("""FCMV""")||
||FAUP|Int32||XmlEnum("""FAUP""")||
||FAUQ|Int32||XmlEnum("""FAUQ""")||
||DGNQ|Int32||XmlEnum("""DGNQ""")||
||DGNP|Int32||XmlEnum("""DGNP""")||
||DCCP|Int32||XmlEnum("""DCCP""")||
||DCCQ|Int32||XmlEnum("""DCCQ""")||
||DCRR|Int32||XmlEnum("""DCRR""")||
||DCAV|Int32||XmlEnum("""DCAV""")||
||CMPK|Int32||XmlEnum("""CMPK""")||
||CMPV|Int32||XmlEnum("""CMPV""")||
||CCAP|Int32||XmlEnum("""CCAP""")||
||CCAQ|Int32||XmlEnum("""CCAQ""")||
||CCAK|Int32||XmlEnum("""CCAK""")||
||CCAV|Int32||XmlEnum("""CCAV""")||
||AUTP|Int32||XmlEnum("""AUTP""")||
||AUTQ|Int32||XmlEnum("""AUTQ""")||

---

## Value ISO20022.Caaa025001.MobileData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctdMobData|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
|+|SnstvMobData|ISO20022.Caaa025001.SensitiveMobileData1||XmlElement()||
|+|Glctn|ISO20022.Caaa025001.Geolocation1||XmlElement()||
|+|MobMskdMSISDN|String||XmlElement()||
|+|MobNtwkCd|String||XmlElement()||
|+|MobCtryCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdMobData),validElement(SnstvMobData),validElement(Glctn),validPattern("""MobNtwkCd""",MobNtwkCd,"""[0-9]{2,3)"""),validPattern("""MobCtryCd""",MobCtryCd,"""[a-zA-Z]{2,3)"""))|

---

## Enum ISO20022.Caaa025001.NamePrefix2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MIKS|Int32||XmlEnum("""MIKS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MADM|Int32||XmlEnum("""MADM""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Caaa025001.NetworkParameters7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyPrfl|String||XmlElement()||
|+|ClntCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvrCertIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvrCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AccsCd|String||XmlElement()||
|+|UsrNm|String||XmlElement()||
|+|Adr|global::System.Collections.Generic.List<ISO20022.Caaa025001.NetworkParameters9>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Adr""",Adr),validList("""Adr""",Adr),validElement(Adr))|

---

## Value ISO20022.Caaa025001.NetworkParameters9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrVal|String||XmlElement()||
|+|NtwkTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.NetworkType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PSTN|Int32||XmlEnum("""PSTN""")||
||IPNW|Int32||XmlEnum("""IPNW""")||

---

## Enum ISO20022.Caaa025001.OnLineCapability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SMON|Int32||XmlEnum("""SMON""")||
||ONLN|Int32||XmlEnum("""ONLN""")||
||OFLN|Int32||XmlEnum("""OFLN""")||

---

## Value ISO20022.Caaa025001.OnLinePIN11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInpt|String||XmlElement()||
|+|PINFrmt|String||XmlElement()||
|+|NcrptdPINBlck|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdPINBlck))|

---

## Enum ISO20022.Caaa025001.OnLineReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFPR|Int32||XmlEnum("""IFPR""")||
||CRCY|Int32||XmlEnum("""CRCY""")||
||FLOW|Int32||XmlEnum("""FLOW""")||
||CPAN|Int32||XmlEnum("""CPAN""")||
||UBIN|Int32||XmlEnum("""UBIN""")||
||CBIN|Int32||XmlEnum("""CBIN""")||
||TAMT|Int32||XmlEnum("""TAMT""")||
||EXFL|Int32||XmlEnum("""EXFL""")||
||FRLT|Int32||XmlEnum("""FRLT""")||
||ISSF|Int32||XmlEnum("""ISSF""")||
||TRMF|Int32||XmlEnum("""TRMF""")||
||MERF|Int32||XmlEnum("""MERF""")||
||ICCF|Int32||XmlEnum("""ICCF""")||
||RNDM|Int32||XmlEnum("""RNDM""")||

---

## Value ISO20022.Caaa025001.Organisation26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegdIdr|String||XmlElement()||
|+|MrchntCtgyCd|String||XmlElement()||
|+|CtryCd|String||XmlElement()||
|+|Adr|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryCd""",CtryCd,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Caaa025001.Organisation41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeData|String||XmlElement()||
|+|LctnAndCtct|ISO20022.Caaa025001.CommunicationAddress9||XmlElement()||
|+|LctnCtgy|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
|+|Id|ISO20022.Caaa025001.GenericIdentification32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LctnAndCtct),validElement(Id))|

---

## Value ISO20022.Caaa025001.OrganisationIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericOrganisationIdentification3>||XmlElement()||
|+|LEI|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Caaa025001.OrganisationIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.OriginalAmountDetails1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MaxAmt|Decimal||XmlElement()||
|+|MinAmt|Decimal||XmlElement()||
|+|ActlAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.OriginatorInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.OtherContact1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|ChanlTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.OutputBarcode2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QRCdErrCrrctn|String||XmlElement()||
|+|QRCdNcodgMd|String||XmlElement()||
|+|QRCdVrsn|String||XmlElement()||
|+|QRCdBinryVal|String||XmlElement()||
|+|BrcdVal|String||XmlElement()||
|+|BrcdTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.OutputFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Enum ISO20022.Caaa025001.OutputFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||SREF|Int32||XmlEnum("""SREF""")||
||MREF|Int32||XmlEnum("""MREF""")||
||MENT|Int32||XmlEnum("""MENT""")||
||BARC|Int32||XmlEnum("""BARC""")||

---

## Enum ISO20022.Caaa025001.PINFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ISO5|Int32||XmlEnum("""ISO5""")||
||ISO4|Int32||XmlEnum("""ISO4""")||
||ISO3|Int32||XmlEnum("""ISO3""")||
||ISO2|Int32||XmlEnum("""ISO2""")||
||ISO1|Int32||XmlEnum("""ISO1""")||
||ISO0|Int32||XmlEnum("""ISO0""")||

---

## Enum ISO20022.Caaa025001.POICommunicationType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WT5G|Int32||XmlEnum("""WT5G""")||
||WT4G|Int32||XmlEnum("""WT4G""")||
||WT3G|Int32||XmlEnum("""WT3G""")||
||WT2G|Int32||XmlEnum("""WT2G""")||
||WIFI|Int32||XmlEnum("""WIFI""")||
||USBH|Int32||XmlEnum("""USBH""")||
||USBD|Int32||XmlEnum("""USBD""")||
||RS23|Int32||XmlEnum("""RS23""")||
||PSTN|Int32||XmlEnum("""PSTN""")||
||GSMF|Int32||XmlEnum("""GSMF""")||
||GPRS|Int32||XmlEnum("""GPRS""")||
||ETHR|Int32||XmlEnum("""ETHR""")||
||BLTH|Int32||XmlEnum("""BLTH""")||

---

## Enum ISO20022.Caaa025001.POIComponentAssessment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EVAL|Int32||XmlEnum("""EVAL""")||
||CERT|Int32||XmlEnum("""CERT""")||
||APPL|Int32||XmlEnum("""APPL""")||

---

## Enum ISO20022.Caaa025001.POIComponentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DACT|Int32||XmlEnum("""DACT""")||
||OPER|Int32||XmlEnum("""OPER""")||
||OUTD|Int32||XmlEnum("""OUTD""")||
||WAIT|Int32||XmlEnum("""WAIT""")||

---

## Enum ISO20022.Caaa025001.POIComponentType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROB|Int32||XmlEnum("""PROB""")||
||RPFL|Int32||XmlEnum("""RPFL""")||
||CONF|Int32||XmlEnum("""CONF""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||MDFL|Int32||XmlEnum("""MDFL""")||
||LOGF|Int32||XmlEnum("""LOGF""")||
||SAPR|Int32||XmlEnum("""SAPR""")||
||SACP|Int32||XmlEnum("""SACP""")||
||TMSP|Int32||XmlEnum("""TMSP""")||
||CRTF|Int32||XmlEnum("""CRTF""")||
||MRPR|Int32||XmlEnum("""MRPR""")||
||OPST|Int32||XmlEnum("""OPST""")||
||DRVR|Int32||XmlEnum("""DRVR""")||
||MDWR|Int32||XmlEnum("""MDWR""")||
||EMVO|Int32||XmlEnum("""EMVO""")||
||EMVK|Int32||XmlEnum("""EMVK""")||
||APLI|Int32||XmlEnum("""APLI""")||
||SECM|Int32||XmlEnum("""SECM""")||
||DVCE|Int32||XmlEnum("""DVCE""")||
||TERM|Int32||XmlEnum("""TERM""")||
||SERV|Int32||XmlEnum("""SERV""")||
||SCPR|Int32||XmlEnum("""SCPR""")||
||TLPR|Int32||XmlEnum("""TLPR""")||
||APPR|Int32||XmlEnum("""APPR""")||
||AQPP|Int32||XmlEnum("""AQPP""")||

---

## Value ISO20022.Caaa025001.PackageType5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PackgBlck|global::System.Collections.Generic.List<ISO20022.Caaa025001.ExternallyDefinedData5>||XmlElement()||
|+|OffsetEnd|Decimal||XmlElement()||
|+|OffsetStart|Decimal||XmlElement()||
|+|PackgLngth|Decimal||XmlElement()||
|+|PackgId|ISO20022.Caaa025001.GenericIdentification176||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PackgBlck""",PackgBlck),validElement(PackgBlck),validElement(PackgId))|

---

## Value ISO20022.Caaa025001.Parameter12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Parameter16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OIDCrvNm|String||XmlElement()||
|+|TrlrFld|Decimal||XmlElement()||
|+|SaltLngth|Decimal||XmlElement()||
|+|MskGnrtrAlgo|ISO20022.Caaa025001.AlgorithmIdentification34||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Caaa025001.Parameter17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Caaa025001.AlgorithmIdentification34||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Caaa025001.Parameter18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Party52Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrvtId|ISO20022.Caaa025001.PersonIdentification18||XmlElement()||
|+|OrgId|ISO20022.Caaa025001.OrganisationIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## Value ISO20022.Caaa025001.PartyIdentification272


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtctDtls|ISO20022.Caaa025001.Contact13||XmlElement()||
|+|CtryOfRes|String||XmlElement()||
|+|Id|ISO20022.Caaa025001.Party52Choice||XmlElement()||
|+|PstlAdr|ISO20022.Caaa025001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validPattern("""CtryOfRes""",CtryOfRes,"""[A-Z]{2,2)"""),validElement(Id),validElement(PstlAdr))|

---

## Enum ISO20022.Caaa025001.PartyType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICCA|Int32||XmlEnum("""ICCA""")||
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OPOI|Int32||XmlEnum("""OPOI""")||

---

## Enum ISO20022.Caaa025001.PartyType33Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TMGT|Int32||XmlEnum("""TMGT""")||
||TAXH|Int32||XmlEnum("""TAXH""")||
||MTMG|Int32||XmlEnum("""MTMG""")||
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OPOI|Int32||XmlEnum("""OPOI""")||

---

## Enum ISO20022.Caaa025001.PartyType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLIS|Int32||XmlEnum("""DLIS""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OPOI|Int32||XmlEnum("""OPOI""")||

---

## Enum ISO20022.Caaa025001.PartyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAXH|Int32||XmlEnum("""TAXH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Enum ISO20022.Caaa025001.PartyType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SALE|Int32||XmlEnum("""SALE""")||
||TMGT|Int32||XmlEnum("""TMGT""")||
||PCPT|Int32||XmlEnum("""PCPT""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Caaa025001.PaymentAccount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PmtAcqrrData|ISO20022.Caaa025001.Acquirer10||XmlElement()||
|+|CurBal|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PmtAcqrrData),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Caaa025001.PaymentCard35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlCardData|String||XmlElement()||
|+|SvcOptn|String||XmlElement()||
|+|AllwdPdct|global::System.Collections.Generic.List<String>||XmlElement()||
|+|IntrnlCard|String||XmlElement()||
|+|CardPdctSubTp|String||XmlElement()||
|+|CardPdctTp|String||XmlElement()||
|+|CardBrnd|String||XmlElement()||
|+|CardPdctPrfl|String||XmlElement()||
|+|CardCcyCd|String||XmlElement()||
|+|CardCtryCd|String||XmlElement()||
|+|IssrBIN|String||XmlElement()||
|+|MskdPAN|String||XmlElement()||
|+|PmtAcctRef|String||XmlElement()||
|+|PlainCardData|ISO20022.Caaa025001.PlainCardData22||XmlElement()||
|+|PrvtCardData|String||XmlElement()||
|+|PrtctdCardData|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CardCcyCd""",CardCcyCd,"""[a-zA-Z0-9]{3)"""),validPattern("""IssrBIN""",IssrBIN,"""[0-9]{1,15)"""),validElement(PlainCardData),validElement(PrtctdCardData))|

---

## Value ISO20022.Caaa025001.PaymentContext29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SpprtdOptn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|FllbckInd|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
|+|AttndntLang|String||XmlElement()||
|+|AttndntMsgCpbl|String||XmlElement()||
|+|BizArea|String||XmlElement()||
|+|TxChanl|String||XmlElement()||
|+|TxEnvt|String||XmlElement()||
|+|AttndncCntxt|String||XmlElement()||
|+|OnLineCntxt|String||XmlElement()||
|+|CrdhldrPres|String||XmlElement()||
|+|CardPres|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.PaymentContext30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DrctDbtCntxt|ISO20022.Caaa025001.DirectDebitContext1||XmlElement()||
|+|CdtTrfCntxt|ISO20022.Caaa025001.CreditTransferContext1||XmlElement()||
|+|SaleCntxt|ISO20022.Caaa025001.SaleContext4||XmlElement()||
|+|PmtCntxt|ISO20022.Caaa025001.PaymentContext29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DrctDbtCntxt),validElement(CdtTrfCntxt),validElement(SaleCntxt),validElement(PmtCntxt))|

---

## Enum ISO20022.Caaa025001.PaymentInstrumentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VCHR|Int32||XmlEnum("""VCHR""")||
||CRTF|Int32||XmlEnum("""CRTF""")||
||DRDT|Int32||XmlEnum("""DRDT""")||
||SVAC|Int32||XmlEnum("""SVAC""")||
||LOYT|Int32||XmlEnum("""LOYT""")||
||CHCK|Int32||XmlEnum("""CHCK""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CARD|Int32||XmlEnum("""CARD""")||

---

## Value ISO20022.Caaa025001.PaymentReceipt6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OutptCntt|ISO20022.Caaa025001.ActionMessage11||XmlElement()||
|+|ReqrdSgntrFlg|String||XmlElement()||
|+|IntgrtdPrtFlg|String||XmlElement()||
|+|DocQlfr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OutptCntt))|

---

## Value ISO20022.Caaa025001.PaymentResponse7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrOrdr|global::System.Collections.Generic.List<ISO20022.Caaa025001.CustomerOrder1>||XmlElement()||
|+|LltyRslt|global::System.Collections.Generic.List<ISO20022.Caaa025001.LoyaltyResult3>||XmlElement()||
|+|PmtRct|global::System.Collections.Generic.List<ISO20022.Caaa025001.PaymentReceipt6>||XmlElement()||
|+|RtlrPmtRslt|ISO20022.Caaa025001.RetailerPaymentResult7||XmlElement()||
|+|IssrRefData|String||XmlElement()||
|+|POIRcncltnId|String||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleRefId|String||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CstmrOrdr""",CstmrOrdr),validElement(CstmrOrdr),validList("""LltyRslt""",LltyRslt),validElement(LltyRslt),validList("""PmtRct""",PmtRct),validElement(PmtRct),validElement(RtlrPmtRslt),validElement(POITxId),validElement(SaleTxId))|

---

## Value ISO20022.Caaa025001.PaymentTokenIdentifiers1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RqstrId|String||XmlElement()||
|+|PrvdrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.PaymentTransaction165


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlTxData|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SaleToIssrData|String||XmlElement()||
|+|SaleToAcqrrData|String||XmlElement()||
|+|SaleToPOIData|String||XmlElement()||
|+|CardPrgrmmApld|String||XmlElement()||
|+|CardPrgrmmPropsd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CstmrCnsnt|String||XmlElement()||
|+|CstmrTkn|ISO20022.Caaa025001.CardPaymentToken5||XmlElement()||
|+|CstmrOrdr|ISO20022.Caaa025001.CustomerOrder1||XmlElement()||
|+|MrchntRefData|String||XmlElement()||
|+|AuthstnRslt|ISO20022.Caaa025001.AuthorisationResult18||XmlElement()||
|+|TxDtls|ISO20022.Caaa025001.CardPaymentTransactionDetails53||XmlElement()||
|+|MrchntCITId|String||XmlElement()||
|+|IssrCITId|String||XmlElement()||
|+|IssrRefData|String||XmlElement()||
|+|RcncltnId|String||XmlElement()||
|+|OrgnlTx|ISO20022.Caaa025001.CardPaymentTransaction131||XmlElement()||
|+|TxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleRefId|String||XmlElement()||
|+|MrchntCtgyCd|String||XmlElement()||
|+|LastTxFlg|String||XmlElement()||
|+|SvcAttr|String||XmlElement()||
|+|AddtlSvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|PmtTpInf|ISO20022.Caaa025001.PaymentTypeInformation26||XmlElement()||
|+|PmtInstrm|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxCaptr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CstmrTkn),validElement(CstmrOrdr),validElement(AuthstnRslt),validElement(TxDtls),validElement(OrgnlTx),validElement(TxId),validElement(PmtTpInf))|

---

## Value ISO20022.Caaa025001.PaymentTypeInformation26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtgyPurp|ISO20022.Caaa025001.CategoryPurpose1Choice||XmlElement()||
|+|LclInstrm|ISO20022.Caaa025001.LocalInstrument2Choice||XmlElement()||
|+|SvcLvl|global::System.Collections.Generic.List<ISO20022.Caaa025001.ServiceLevel8Choice>||XmlElement()||
|+|InstrPrty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtgyPurp),validElement(LclInstrm),validList("""SvcLvl""",SvcLvl),validElement(SvcLvl))|

---

## Value ISO20022.Caaa025001.PerformedTransaction7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RvsdAmt|Decimal||XmlElement()||
|+|LltyRslt|global::System.Collections.Generic.List<ISO20022.Caaa025001.LoyaltyResult3>||XmlElement()||
|+|PmtRslt|ISO20022.Caaa025001.RetailerPaymentResult7||XmlElement()||
|+|POIRcncltnId|String||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|Rspn|ISO20022.Caaa025001.ResponseType11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LltyRslt""",LltyRslt),validElement(LltyRslt),validElement(PmtRslt),validElement(POITxId),validElement(SaleTxId),validElement(Rspn))|

---

## Value ISO20022.Caaa025001.PersonIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericIdentification4>||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Caaa025001.DateAndPlaceOfBirth1||XmlElement()||
|+|EmailAdr|String||XmlElement()||
|+|Dept|String||XmlElement()||
|+|JobNb|String||XmlElement()||
|+|MplyeeIdNb|String||XmlElement()||
|+|MplyrIdNb|String||XmlElement()||
|+|IdntyCardNb|String||XmlElement()||
|+|TaxIdNb|String||XmlElement()||
|+|PsptNb|String||XmlElement()||
|+|AlnRegnNb|String||XmlElement()||
|+|SclSctyNb|String||XmlElement()||
|+|CstmrNb|String||XmlElement()||
|+|DrvrId|String||XmlElement()||
|+|DrvrLicNm|String||XmlElement()||
|+|DrvrLicLctn|String||XmlElement()||
|+|DrvrLicNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validElement(DtAndPlcOfBirth))|

---

## Value ISO20022.Caaa025001.PersonIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericPersonIdentification2>||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Caaa025001.DateAndPlaceOfBirth1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validElement(DtAndPlcOfBirth))|

---

## Value ISO20022.Caaa025001.PersonIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.PhysicalInterfaceParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlParams|String||XmlElement()||
|+|SctyPrfl|String||XmlElement()||
|+|AccsCd|String||XmlElement()||
|+|UsrNm|String||XmlElement()||
|+|IntrfcTp|String||XmlElement()||
|+|IntrfcNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.PlainCardData17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NtryMd|String||XmlElement()||
|+|AddtlCardData|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Trck3|String||XmlElement()||
|+|Trck2|String||XmlElement()||
|+|Trck1|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PAN""",PAN,"""[0-9]{8,28)"""))|

---

## Value ISO20022.Caaa025001.PlainCardData22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CrdhldrNm|String||XmlElement()||
|+|Trck3|String||XmlElement()||
|+|Trck2|String||XmlElement()||
|+|Trck1|String||XmlElement()||
|+|SvcCd|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SvcCd""",SvcCd,"""[0-9]{3)"""),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3)"""),validPattern("""PAN""",PAN,"""[0-9]{8,28)"""))|

---

## Enum ISO20022.Caaa025001.PlanOwner1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Value ISO20022.Caaa025001.PointOfInteraction15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmpnt|global::System.Collections.Generic.List<ISO20022.Caaa025001.PointOfInteractionComponent17>||XmlElement()||
|+|TermnlIntgtn|String||XmlElement()||
|+|TmZone|String||XmlElement()||
|+|Cpblties|ISO20022.Caaa025001.PointOfInteractionCapabilities9||XmlElement()||
|+|GrpId|String||XmlElement()||
|+|SysNm|String||XmlElement()||
|+|Id|ISO20022.Caaa025001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmpnt""",Cmpnt),validElement(Cmpnt),validElement(Cpblties),validElement(Id))|

---

## Value ISO20022.Caaa025001.PointOfInteractionCapabilities9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgCpblties|global::System.Collections.Generic.List<ISO20022.Caaa025001.DisplayCapabilities4>||XmlElement()||
|+|OnLineCpblties|String||XmlElement()||
|+|CardCaptrCpbl|String||XmlElement()||
|+|MxScrptLngth|Decimal||XmlElement()||
|+|ApprvlCdLngth|Decimal||XmlElement()||
|+|PINLngthCpblties|Decimal||XmlElement()||
|+|CrdhldrVrfctnCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CardRdngCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MsgCpblties""",MsgCpblties),validElement(MsgCpblties))|

---

## Value ISO20022.Caaa025001.PointOfInteractionComponent17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrbVal|String||XmlElement()||
|+|Packg|global::System.Collections.Generic.List<ISO20022.Caaa025001.PackageType5>||XmlElement()||
|+|Assmnt|global::System.Collections.Generic.List<ISO20022.Caaa025001.PointOfInteractionComponentAssessment1>||XmlElement()||
|+|Chrtcs|ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10||XmlElement()||
|+|StdCmplc|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericIdentification48>||XmlElement()||
|+|Sts|ISO20022.Caaa025001.PointOfInteractionComponentStatus3||XmlElement()||
|+|Id|ISO20022.Caaa025001.PointOfInteractionComponentIdentification2||XmlElement()||
|+|SubTpInf|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Packg""",Packg),validElement(Packg),validList("""Assmnt""",Assmnt),validElement(Assmnt),validElement(Chrtcs),validList("""StdCmplc""",StdCmplc),validElement(StdCmplc),validElement(Sts),validElement(Id))|

---

## Value ISO20022.Caaa025001.PointOfInteractionComponentAssessment1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|String||XmlElement()||
|+|XprtnDt|DateTime||XmlElement()||
|+|DlvryDt|DateTime||XmlElement()||
|+|Assgnr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Assgnr""",Assgnr))|

---

## Value ISO20022.Caaa025001.PointOfInteractionComponentCharacteristics10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyElmt|global::System.Collections.Generic.List<ISO20022.Caaa025001.CryptographicKey18>||XmlElement()||
|+|SbcbrIdntyMdls|Decimal||XmlElement()||
|+|SctyAccsMdls|Decimal||XmlElement()||
|+|Com|global::System.Collections.Generic.List<ISO20022.Caaa025001.CommunicationCharacteristics5>||XmlElement()||
|+|Mmry|global::System.Collections.Generic.List<ISO20022.Caaa025001.MemoryCharacteristics1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SctyElmt""",SctyElmt),validElement(SctyElmt),validList("""Com""",Com),validElement(Com),validList("""Mmry""",Mmry),validElement(Mmry))|

---

## Value ISO20022.Caaa025001.PointOfInteractionComponentIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|PrvdrId|String||XmlElement()||
|+|ItmNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.PointOfInteractionComponentStatus3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XpryDt|DateTime||XmlElement()||
|+|Sts|String||XmlElement()||
|+|VrsnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.PostalAddress22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryCd|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SubDept|String||XmlElement()||
|+|Dept|String||XmlElement()||
|+|AdrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryCd""",CtryCd,"""[a-zA-Z]{2,3)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Caaa025001.PostalAddress27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|DstrctNm|String||XmlElement()||
|+|TwnLctnNm|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|Room|String||XmlElement()||
|+|PstBx|String||XmlElement()||
|+|UnitNb|String||XmlElement()||
|+|Flr|String||XmlElement()||
|+|BldgNm|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|SubDept|String||XmlElement()||
|+|Dept|String||XmlElement()||
|+|CareOf|String||XmlElement()||
|+|AdrTp|ISO20022.Caaa025001.AddressType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AdrLine""",AdrLine,7),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(AdrTp))|

---

## Enum ISO20022.Caaa025001.PreferredContactMethod2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHON|Int32||XmlEnum("""PHON""")||
||ONLI|Int32||XmlEnum("""ONLI""")||
||CELL|Int32||XmlEnum("""CELL""")||
||LETT|Int32||XmlEnum("""LETT""")||
||FAXX|Int32||XmlEnum("""FAXX""")||
||MAIL|Int32||XmlEnum("""MAIL""")||

---

## Enum ISO20022.Caaa025001.Priority2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORM|Int32||XmlEnum("""NORM""")||
||HIGH|Int32||XmlEnum("""HIGH""")||

---

## Value ISO20022.Caaa025001.ProcessRetry3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfTm|String||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|Dely|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dely""",Dely,"""[0-9]{1,9)"""))|

---

## Value ISO20022.Caaa025001.ProcessTiming6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfTm|String||XmlElement()||
|+|Prd|String||XmlElement()||
|+|EndTm|DateTime||XmlElement()||
|+|StartTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prd""",Prd,"""[0-9]{1,9)"""))|

---

## Value ISO20022.Caaa025001.Product4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlPdctCd|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Product5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfMeasr|String||XmlElement()||
|+|QtyLmt|Decimal||XmlElement()||
|+|AmtLmt|Decimal||XmlElement()||
|+|AddtlPdctCd|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.Product6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlPdctDesc|String||XmlElement()||
|+|SaleChanl|String||XmlElement()||
|+|DlvrySvc|String||XmlElement()||
|+|DlvryLctn|String||XmlElement()||
|+|PdctDesc|String||XmlElement()||
|+|TaxTp|String||XmlElement()||
|+|ValAddedTax|Decimal||XmlElement()||
|+|PdctAmtSgn|String||XmlElement()||
|+|PdctAmt|Decimal||XmlElement()||
|+|UnitPricSgn|String||XmlElement()||
|+|UnitPric|Decimal||XmlElement()||
|+|PdctQty|Decimal||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
|+|AddtlPdctCd|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
|+|ItmId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.ProxyAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Caaa025001.ProxyAccountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Caaa025001.ProxyAccountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Caaa025001.QRCodeEncodingMode1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NUME|Int32||XmlEnum("""NUME""")||
||KANJ|Int32||XmlEnum("""KANJ""")||
||BINA|Int32||XmlEnum("""BINA""")||
||ALFA|Int32||XmlEnum("""ALFA""")||

---

## Enum ISO20022.Caaa025001.QRCodeErrorCorrection1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||L007|Int32||XmlEnum("""L007""")||
||H030|Int32||XmlEnum("""H030""")||
||Q025|Int32||XmlEnum("""Q025""")||
||M015|Int32||XmlEnum("""M015""")||

---

## Value ISO20022.Caaa025001.Recipient13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SbjtKeyIdr|String||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Caaa025001.IssuerAndSerialNumber2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IssrAndSrlNb),validChoice(SbjtKeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Caaa025001.Recipient15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caaa025001.KEKIdentifier7||XmlElement()||
|+|KEK|ISO20022.Caaa025001.KEK9||XmlElement()||
|+|KeyTrnsprt|ISO20022.Caaa025001.KeyTransport10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Caaa025001.RecurringTransaction6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PlanNtce|global::System.Collections.Generic.List<ISO20022.Caaa025001.ActionMessage11>||XmlElement()||
|+|GracePrd|global::System.Collections.Generic.List<ISO20022.Caaa025001.GracePeriod1>||XmlElement()||
|+|PrdUnit|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|PlanId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PlanNtce""",PlanNtce),validElement(PlanNtce),validList("""GracePrd""",GracePrd),validElement(GracePrd))|

---

## Value ISO20022.Caaa025001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.ReportGetTotalsResponse2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxTtlsSet|global::System.Collections.Generic.List<ISO20022.Caaa025001.TransactionTotalsSet2>||XmlElement()||
|+|POIRcncltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TxTtlsSet""",TxTtlsSet),validElement(TxTtlsSet))|

---

## Value ISO20022.Caaa025001.ReportResponse8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Caaa025001.SupplementaryData1>||XmlElement()||
|+|Rspn|ISO20022.Caaa025001.ResponseType11||XmlElement()||
|+|RptGetTtlsRspn|ISO20022.Caaa025001.ReportGetTotalsResponse2||XmlElement()||
|+|RptTxRspn|ISO20022.Caaa025001.ReportTransactionResponse7||XmlElement()||
|+|SvcCntt|String||XmlElement()||
|+|Cntxt|ISO20022.Caaa025001.PaymentContext30||XmlElement()||
|+|Envt|ISO20022.Caaa025001.CardPaymentEnvironment81||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Rspn),validElement(RptGetTtlsRspn),validElement(RptTxRspn),validElement(Cntxt),validElement(Envt))|

---

## Value ISO20022.Caaa025001.ReportTransactionResponse7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRpt|global::System.Collections.Generic.List<ISO20022.Caaa025001.ServiceResponse9>||XmlElement()||
|+|BlckStop|Decimal||XmlElement()||
|+|BlckStart|Decimal||XmlElement()||
|+|RptFullSz|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TxRpt""",TxRpt),validElement(TxRpt))|

---

## Enum ISO20022.Caaa025001.Response11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUCC|Int32||XmlEnum("""SUCC""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||WARN|Int32||XmlEnum("""WARN""")||

---

## Enum ISO20022.Caaa025001.Response9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TECH|Int32||XmlEnum("""TECH""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||PART|Int32||XmlEnum("""PART""")||
||DECL|Int32||XmlEnum("""DECL""")||
||APPR|Int32||XmlEnum("""APPR""")||

---

## Value ISO20022.Caaa025001.ResponseType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.ResponseType11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.RetailerPaymentResult7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OnlnFlg|String||XmlElement()||
|+|CstmrLang|String||XmlElement()||
|+|MrchntOvrrdFlg|String||XmlElement()||
|+|PrtctdCaptrdSgntr|ISO20022.Caaa025001.ContentInformationType40||XmlElement()||
|+|ImgCaptrdSgntr|ISO20022.Caaa025001.CapturedSignature1||XmlElement()||
|+|CstmrOrdr|global::System.Collections.Generic.List<ISO20022.Caaa025001.CustomerOrder1>||XmlElement()||
|+|TxRspn|ISO20022.Caaa025001.CardPaymentTransaction144||XmlElement()||
|+|ReqdTx|ISO20022.Caaa025001.PaymentTransaction165||XmlElement()||
|+|SvcAttr|String||XmlElement()||
|+|AddtlSvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|PmtTpInf|ISO20022.Caaa025001.PaymentTypeInformation26||XmlElement()||
|+|PmtInstrm|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdCaptrdSgntr),validElement(ImgCaptrdSgntr),validList("""CstmrOrdr""",CstmrOrdr),validElement(CstmrOrdr),validElement(TxRspn),validElement(ReqdTx),validElement(PmtTpInf))|

---

## Enum ISO20022.Caaa025001.RetailerResultDetail1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WIPG|Int32||XmlEnum("""WIPG""")||
||ICAR|Int32||XmlEnum("""ICAR""")||
||IVCA|Int32||XmlEnum("""IVCA""")||
||LOUT|Int32||XmlEnum("""LOUT""")||
||NALW|Int32||XmlEnum("""NALW""")||
||TNFD|Int32||XmlEnum("""TNFD""")||
||PAYR|Int32||XmlEnum("""PAYR""")||
||REFU|Int32||XmlEnum("""REFU""")||
||UNVD|Int32||XmlEnum("""UNVD""")||
||UNVS|Int32||XmlEnum("""UNVS""")||
||NHOS|Int32||XmlEnum("""NHOS""")||
||WPIN|Int32||XmlEnum("""WPIN""")||
||DEVO|Int32||XmlEnum("""DEVO""")||
||CANC|Int32||XmlEnum("""CANC""")||
||BUSY|Int32||XmlEnum("""BUSY""")||
||ABRT|Int32||XmlEnum("""ABRT""")||

---

## Value ISO20022.Caaa025001.RetailerReversalResult7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrOrdr|global::System.Collections.Generic.List<ISO20022.Caaa025001.CustomerOrder1>||XmlElement()||
|+|OrgnlPmtTx|ISO20022.Caaa025001.PaymentTransaction165||XmlElement()||
|+|POIRcncltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CstmrOrdr""",CstmrOrdr),validElement(CstmrOrdr),validElement(OrgnlPmtTx))|

---

## Value ISO20022.Caaa025001.RetailerSaleEnvironment2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LltyHdlg|String||XmlElement()||
|+|DbtPrefrdFlg|String||XmlElement()||
|+|MinSpltAmt|Decimal||XmlElement()||
|+|MaxCshBckAmt|Decimal||XmlElement()||
|+|MinAmtToDlvr|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|SaleCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.RetailerService3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FSCP|Int32||XmlEnum("""FSCP""")||
||FSAP|Int32||XmlEnum("""FSAP""")||
||FSEP|Int32||XmlEnum("""FSEP""")||
||FSVP|Int32||XmlEnum("""FSVP""")||
||FSLP|Int32||XmlEnum("""FSLP""")||
||FSBP|Int32||XmlEnum("""FSBP""")||
||FSIP|Int32||XmlEnum("""FSIP""")||
||FSRP|Int32||XmlEnum("""FSRP""")||
||FSPP|Int32||XmlEnum("""FSPP""")||

---

## Enum ISO20022.Caaa025001.RetailerService7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RPAP|Int32||XmlEnum("""RPAP""")||
||RPTP|Int32||XmlEnum("""RPTP""")||

---

## Value ISO20022.Caaa025001.ReversalResponse9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rct|global::System.Collections.Generic.List<ISO20022.Caaa025001.PaymentReceipt6>||XmlElement()||
|+|RvsdAmt|Decimal||XmlElement()||
|+|RvslTxRslt|ISO20022.Caaa025001.RetailerReversalResult7||XmlElement()||
|+|IssrRefData|String||XmlElement()||
|+|POIRcncltnId|String||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleRefId|String||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rct""",Rct),validElement(Rct),validElement(RvslTxRslt),validElement(POITxId),validElement(SaleTxId))|

---

## Enum ISO20022.Caaa025001.SaleCapabilities1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRVC|Int32||XmlEnum("""PRVC""")||
||PRRP|Int32||XmlEnum("""PRRP""")||
||PRDC|Int32||XmlEnum("""PRDC""")||
||POIR|Int32||XmlEnum("""POIR""")||
||CUIN|Int32||XmlEnum("""CUIN""")||
||CUER|Int32||XmlEnum("""CUER""")||
||CUAS|Int32||XmlEnum("""CUAS""")||
||CUDI|Int32||XmlEnum("""CUDI""")||
||CHST|Int32||XmlEnum("""CHST""")||
||CHIN|Int32||XmlEnum("""CHIN""")||
||CHER|Int32||XmlEnum("""CHER""")||
||CHDI|Int32||XmlEnum("""CHDI""")||

---

## Value ISO20022.Caaa025001.SaleContext4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSaleData|String||XmlElement()||
|+|SaleTknScp|String||XmlElement()||
|+|AllwdNtryMd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ReuseCardDataFlg|String||XmlElement()||
|+|ForceOnlnFlg|String||XmlElement()||
|+|RmngAmt|Decimal||XmlElement()||
|+|SpltPmt|String||XmlElement()||
|+|SpnsrdMrchnt|global::System.Collections.Generic.List<ISO20022.Caaa025001.Organisation26>||XmlElement()||
|+|DlvryNoteNb|String||XmlElement()||
|+|InvcNb|String||XmlElement()||
|+|PurchsOrdrNb|String||XmlElement()||
|+|CstmrOrdrReqFlg|String||XmlElement()||
|+|ShftNb|String||XmlElement()||
|+|CshrLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CshrId|String||XmlElement()||
|+|SaleRcncltnId|String||XmlElement()||
|+|SaleRefNb|String||XmlElement()||
|+|SaleId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SpnsrdMrchnt""",SpnsrdMrchnt),validElement(SpnsrdMrchnt),validPattern("""ShftNb""",ShftNb,"""[0-9]{1,2)"""))|

---

## Value ISO20022.Caaa025001.SaleItemRebate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RbtLabl|String||XmlElement()||
|+|SaleItm|ISO20022.Caaa025001.Product6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SaleItm))|

---

## Enum ISO20022.Caaa025001.SaleTokenScope1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SNGL|Int32||XmlEnum("""SNGL""")||
||MULT|Int32||XmlEnum("""MULT""")||

---

## Value ISO20022.Caaa025001.SensitiveMobileData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IMEI|String||XmlElement()||
|+|IMSI|String||XmlElement()||
|+|MSISDN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IMEI""",IMEI,"""[0-9]{1,35)"""),validPattern("""IMSI""",IMSI,"""[0-9]{1,35)"""),validPattern("""MSISDN""",MSISDN,"""[0-9]{1,35)"""))|

---

## Value ISO20022.Caaa025001.ServiceLevel8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Caaa025001.ServiceResponse9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Caaa025001.SupplementaryData1>||XmlElement()||
|+|Rspn|ISO20022.Caaa025001.ResponseType11||XmlElement()||
|+|CardAcqstnRspn|ISO20022.Caaa025001.CardAcquisitionResponse3||XmlElement()||
|+|BtchRspn|ISO20022.Caaa025001.BatchResponse7||XmlElement()||
|+|StordValRspn|ISO20022.Caaa025001.StoredValueResponse8||XmlElement()||
|+|LltyRspn|ISO20022.Caaa025001.LoyaltyResponse3||XmlElement()||
|+|BalNqryRspn|ISO20022.Caaa025001.BalanceInquiryResponse6||XmlElement()||
|+|RvslRspn|ISO20022.Caaa025001.ReversalResponse9||XmlElement()||
|+|PmtRspn|ISO20022.Caaa025001.PaymentResponse7||XmlElement()||
|+|SvcCntt|String||XmlElement()||
|+|Cntxt|ISO20022.Caaa025001.PaymentContext30||XmlElement()||
|+|Envt|ISO20022.Caaa025001.CardPaymentEnvironment81||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Rspn),validElement(CardAcqstnRspn),validElement(BtchRspn),validElement(StordValRspn),validElement(LltyRspn),validElement(BalNqryRspn),validElement(RvslRspn),validElement(PmtRspn),validElement(Cntxt),validElement(Envt))|

---

## Value ISO20022.Caaa025001.SignedData9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgnr|global::System.Collections.Generic.List<ISO20022.Caaa025001.Signer8>||XmlElement()||
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caaa025001.EncapsulatedContent3||XmlElement()||
|+|DgstAlgo|global::System.Collections.Generic.List<ISO20022.Caaa025001.AlgorithmIdentification36>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Sgnr""",Sgnr),validElement(Sgnr),validElement(NcpsltdCntt),validList("""DgstAlgo""",DgstAlgo),validElement(DgstAlgo))|

---

## Value ISO20022.Caaa025001.Signer8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgntr|String||XmlElement()||
|+|SgntrAlgo|ISO20022.Caaa025001.AlgorithmIdentification33||XmlElement()||
|+|SgndAttrbts|global::System.Collections.Generic.List<ISO20022.Caaa025001.GenericInformation1>||XmlElement()||
|+|DgstAlgo|ISO20022.Caaa025001.AlgorithmIdentification36||XmlElement()||
|+|SgnrId|ISO20022.Caaa025001.Recipient13Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgntrAlgo),validList("""SgndAttrbts""",SgndAttrbts),validElement(SgndAttrbts),validElement(DgstAlgo),validElement(SgnrId))|

---

## Value ISO20022.Caaa025001.StoredValueAccount2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bal|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|NtryMd|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|OwnrNm|String||XmlElement()||
|+|Prvdr|String||XmlElement()||
|+|Brnd|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|IdTp|String||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Caaa025001.StoredValueAccountType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRVL|Int32||XmlEnum("""TRVL""")||
||CARD|Int32||XmlEnum("""CARD""")||
||PHON|Int32||XmlEnum("""PHON""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||OLVC|Int32||XmlEnum("""OLVC""")||
||MLVC|Int32||XmlEnum("""MLVC""")||
||GCER|Int32||XmlEnum("""GCER""")||
||GIFT|Int32||XmlEnum("""GIFT""")||
||ELMY|Int32||XmlEnum("""ELMY""")||
||CPYA|Int32||XmlEnum("""CPYA""")||
||CWVC|Int32||XmlEnum("""CWVC""")||
||BNKA|Int32||XmlEnum("""BNKA""")||

---

## Value ISO20022.Caaa025001.StoredValueData8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|ItmAmt|Decimal||XmlElement()||
|+|EANUPC|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
|+|OrgnlPOITx|ISO20022.Caaa025001.PaymentTransaction165||XmlElement()||
|+|AcctId|ISO20022.Caaa025001.StoredValueAccount2||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|Prvdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(HstTxId),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""),validPattern("""EANUPC""",EANUPC,"""[0-9]{1,35)"""),validElement(OrgnlPOITx),validElement(AcctId))|

---

## Value ISO20022.Caaa025001.StoredValueResponse8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rct|global::System.Collections.Generic.List<ISO20022.Caaa025001.PaymentReceipt6>||XmlElement()||
|+|Rslt|global::System.Collections.Generic.List<ISO20022.Caaa025001.StoredValueData8>||XmlElement()||
|+|POITxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
|+|SaleTxId|ISO20022.Caaa025001.TransactionIdentifier1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rct""",Rct),validElement(Rct),validList("""Rslt""",Rslt),validElement(Rslt),validElement(POITxId),validElement(SaleTxId))|

---

## Enum ISO20022.Caaa025001.StoredValueTransactionType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BALC|Int32||XmlEnum("""BALC""")||
||OPEN|Int32||XmlEnum("""OPEN""")||
||DCTV|Int32||XmlEnum("""DCTV""")||
||CLOS|Int32||XmlEnum("""CLOS""")||
||ULOA|Int32||XmlEnum("""ULOA""")||
||REVS|Int32||XmlEnum("""REVS""")||
||RESV|Int32||XmlEnum("""RESV""")||
||LOAD|Int32||XmlEnum("""LOAD""")||
||DUPL|Int32||XmlEnum("""DUPL""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Value ISO20022.Caaa025001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Caaa025001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Caaa025001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.SupportedPaymentOption2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PINQ|Int32||XmlEnum("""PINQ""")||
||INSI|Int32||XmlEnum("""INSI""")||
||MSRV|Int32||XmlEnum("""MSRV""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Enum ISO20022.Caaa025001.TMSContactLevel1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DTIM|Int32||XmlEnum("""DTIM""")||
||ASAP|Int32||XmlEnum("""ASAP""")||
||CRIT|Int32||XmlEnum("""CRIT""")||

---

## Value ISO20022.Caaa025001.TMSTrigger1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TMSCtctDtTm|DateTime||XmlElement()||
|+|TMSId|String||XmlElement()||
|+|TMSCtctLvl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.TimeUnit1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||SECO|Int32||XmlEnum("""SECO""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||MINU|Int32||XmlEnum("""MINU""")||
||HOUR|Int32||XmlEnum("""HOUR""")||
||DAYC|Int32||XmlEnum("""DAYC""")||

---

## Value ISO20022.Caaa025001.Token1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TknInittdInd|String||XmlElement()||
|+|TknAssrncMtd|String||XmlElement()||
|+|TknAssrncData|String||XmlElement()||
|+|TknRqstrId|String||XmlElement()||
|+|TknXpryDt|String||XmlElement()||
|+|PmtTkn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TknAssrncMtd""",TknAssrncMtd,"""[0-9]{1,2)"""),validPattern("""TknRqstrId""",TknRqstrId,"""[0-9]{1,11)"""),validPattern("""TknXpryDt""",TknXpryDt,"""[0-9]{4)"""),validPattern("""PmtTkn""",PmtTkn,"""[0-9]{1,19)"""))|

---

## Value ISO20022.Caaa025001.Traceability8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|PrtcolNm|String||XmlElement()||
|+|RlayId|ISO20022.Caaa025001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Value ISO20022.Caaa025001.TrackData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrckVal|String||XmlElement()||
|+|TrckFrmt|String||XmlElement()||
|+|TrckNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.TrackFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||JIS2|Int32||XmlEnum("""JIS2""")||
||JIS1|Int32||XmlEnum("""JIS1""")||
||ISOF|Int32||XmlEnum("""ISOF""")||
||E13B|Int32||XmlEnum("""E13B""")||
||CMC7|Int32||XmlEnum("""CMC7""")||
||AAMV|Int32||XmlEnum("""AAMV""")||

---

## Enum ISO20022.Caaa025001.TransactionChannel5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MPOS|Int32||XmlEnum("""MPOS""")||
||MOBL|Int32||XmlEnum("""MOBL""")||
||SECM|Int32||XmlEnum("""SECM""")||
||TVPY|Int32||XmlEnum("""TVPY""")||
||ECOM|Int32||XmlEnum("""ECOM""")||
||TLPH|Int32||XmlEnum("""TLPH""")||
||MAIL|Int32||XmlEnum("""MAIL""")||

---

## Enum ISO20022.Caaa025001.TransactionEnvironment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Caaa025001.TransactionIdentifier1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRef|String||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caaa025001.TransactionTotals8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldAmt|ISO20022.Caaa025001.DetailedAmount15||XmlElement()||
|+|CmltvAmt|Decimal||XmlElement()||
|+|TtlNb|Decimal||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|CardPdctPrfl|String||XmlElement()||
|+|POIGrpId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtldAmt),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Caaa025001.TransactionTotalsSet2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LltyTxTtl|global::System.Collections.Generic.List<ISO20022.Caaa025001.LoyaltyTransactionTotals1>||XmlElement()||
|+|TxTtl|ISO20022.Caaa025001.TransactionTotals8||XmlElement()||
|+|SpnsrdMrchnt|global::System.Collections.Generic.List<ISO20022.Caaa025001.Organisation26>||XmlElement()||
|+|ShftNb|String||XmlElement()||
|+|CshrId|String||XmlElement()||
|+|SaleId|String||XmlElement()||
|+|POIId|String||XmlElement()||
|+|Brnd|String||XmlElement()||
|+|SaleRcncltnId|String||XmlElement()||
|+|RcncltnId|String||XmlElement()||
|+|AcqrrId|String||XmlElement()||
|+|PmtInstrmTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LltyTxTtl""",LltyTxTtl),validElement(LltyTxTtl),validElement(TxTtl),validList("""SpnsrdMrchnt""",SpnsrdMrchnt),validElement(SpnsrdMrchnt),validPattern("""ShftNb""",ShftNb,"""[0-9]{1,2)"""))|

---

## Value ISO20022.Caaa025001.TransactionVerificationResult4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|VrfctnNtty|String||XmlElement()||
|+|Mtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.TypeOfAmount8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RESD|Int32||XmlEnum("""RESD""")||
||DECR|Int32||XmlEnum("""DECR""")||
||INCR|Int32||XmlEnum("""INCR""")||
||RPLT|Int32||XmlEnum("""RPLT""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||MAXI|Int32||XmlEnum("""MAXI""")||
||ESTM|Int32||XmlEnum("""ESTM""")||
||ACTL|Int32||XmlEnum("""ACTL""")||

---

## Enum ISO20022.Caaa025001.TypeTransactionTotals3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RESV|Int32||XmlEnum("""RESV""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||DECL|Int32||XmlEnum("""DECL""")||
||DBTR|Int32||XmlEnum("""DBTR""")||
||DEBT|Int32||XmlEnum("""DEBT""")||
||CRDR|Int32||XmlEnum("""CRDR""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Enum ISO20022.Caaa025001.UnitOfMeasure6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GGEU|Int32||XmlEnum("""GGEU""")||
||DGEU|Int32||XmlEnum("""DGEU""")||
||KWHO|Int32||XmlEnum("""KWHO""")||
||ACRE|Int32||XmlEnum("""ACRE""")||
||SQIN|Int32||XmlEnum("""SQIN""")||
||SQFO|Int32||XmlEnum("""SQFO""")||
||SQYA|Int32||XmlEnum("""SQYA""")||
||SQMI|Int32||XmlEnum("""SQMI""")||
||SMIL|Int32||XmlEnum("""SMIL""")||
||SCMT|Int32||XmlEnum("""SCMT""")||
||SMET|Int32||XmlEnum("""SMET""")||
||ARES|Int32||XmlEnum("""ARES""")||
||HECT|Int32||XmlEnum("""HECT""")||
||SQKI|Int32||XmlEnum("""SQKI""")||
||YARD|Int32||XmlEnum("""YARD""")||
||KMET|Int32||XmlEnum("""KMET""")||
||MILE|Int32||XmlEnum("""MILE""")||
||USPI|Int32||XmlEnum("""USPI""")||
||GBPI|Int32||XmlEnum("""GBPI""")||
||USQA|Int32||XmlEnum("""USQA""")||
||GBQA|Int32||XmlEnum("""GBQA""")||
||USOU|Int32||XmlEnum("""USOU""")||
||GBOU|Int32||XmlEnum("""GBOU""")||
||MILI|Int32||XmlEnum("""MILI""")||
||CELI|Int32||XmlEnum("""CELI""")||
||LITR|Int32||XmlEnum("""LITR""")||
||MMET|Int32||XmlEnum("""MMET""")||
||CMET|Int32||XmlEnum("""CMET""")||
||METR|Int32||XmlEnum("""METR""")||
||PUND|Int32||XmlEnum("""PUND""")||
||KILO|Int32||XmlEnum("""KILO""")||
||INCH|Int32||XmlEnum("""INCH""")||
||GRAM|Int32||XmlEnum("""GRAM""")||
||USGA|Int32||XmlEnum("""USGA""")||
||GBGA|Int32||XmlEnum("""GBGA""")||
||FOOT|Int32||XmlEnum("""FOOT""")||
||TONS|Int32||XmlEnum("""TONS""")||
||PIEC|Int32||XmlEnum("""PIEC""")||

---

## Enum ISO20022.Caaa025001.UserInterface4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRDO|Int32||XmlEnum("""CRDO""")||
||MRCP|Int32||XmlEnum("""MRCP""")||
||MDSP|Int32||XmlEnum("""MDSP""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||CDSP|Int32||XmlEnum("""CDSP""")||

---

## Value ISO20022.Caaa025001.Vehicle1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlVhclData|global::System.Collections.Generic.List<ISO20022.Caaa025001.Vehicle2>||XmlElement()||
|+|DrvrOrVhclCard|ISO20022.Caaa025001.PlainCardData17||XmlElement()||
|+|MntncId|String||XmlElement()||
|+|RefrHrs|String||XmlElement()||
|+|TrlrHrs|String||XmlElement()||
|+|Hbmtr|Decimal||XmlElement()||
|+|Odmtr|Decimal||XmlElement()||
|+|RplcmntCar|String||XmlElement()||
|+|UnitNb|String||XmlElement()||
|+|VhclTagNtryMd|String||XmlElement()||
|+|VhclTag|String||XmlElement()||
|+|TrlrNb|String||XmlElement()||
|+|VhclNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlVhclData""",AddtlVhclData),validElement(AddtlVhclData),validElement(DrvrOrVhclCard),validPattern("""UnitNb""",UnitNb,"""[0-9]{1,35)"""),validPattern("""TrlrNb""",TrlrNb,"""[0-9]{1,35)"""),validPattern("""VhclNb""",VhclNb,"""[0-9]{1,35)"""))|

---

## Value ISO20022.Caaa025001.Vehicle2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Data|String||XmlElement()||
|+|NtryMd|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caaa025001.Verification1Code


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

