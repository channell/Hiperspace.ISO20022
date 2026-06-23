# caam.010.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caam010001.ATMCassette3 {
        + CssttSts  : String
        + MdiaCntrs  : global::System.Collections.Generic.List~ISO20022.Caam010001.ATMCassetteCounters6~
        + MdiaTp  : String
        + SubTp  : global::System.Collections.Generic.List~String~
        + Tp  : String
        + SrlNb  : String
        + LogclId  : String
        + PhysId  : String
    }
    ISO20022.Caam010001.ATMCassette3 *-- ISO20022.Caam010001.ATMCassetteCounters6
    class ISO20022.Caam010001.ATMCassetteCounters5 {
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
    class ISO20022.Caam010001.ATMCassetteCounters6 {
        + FlowTtls  : global::System.Collections.Generic.List~ISO20022.Caam010001.ATMCassetteCounters5~
        + CurAmt  : Decimal
        + CurNb  : Decimal
        + InitlCnt  : Decimal
        + MdiaCtgy  : String
        + Ccy  : String
        + UnitVal  : Decimal
    }
    ISO20022.Caam010001.ATMCassetteCounters6 *-- ISO20022.Caam010001.ATMCassetteCounters5
    class ISO20022.Caam010001.ATMCassetteStatus1Code {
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
    class ISO20022.Caam010001.ATMCassetteType1Code {
        RTRC = 
        RPLT = 
        RJCT = 
        RCYC = 
        DISP = 
        DPST = 
    }
    class ISO20022.Caam010001.ATMCommand4Code {
        RPTC = 
        SNDM = 
        DISC = 
        CCNT = 
        CFGT = 
        ASTS = 
        ABAL = 
    }
    class ISO20022.Caam010001.ATMCommand7 {
        + CmdParams  : ISO20022.Caam010001.ATMCommandParameters1Choice
        + CmdId  : ISO20022.Caam010001.ATMCommandIdentification1
        + DtTm  : DateTime
        + Urgcy  : String
        + Tp  : String
    }
    ISO20022.Caam010001.ATMCommand7 *-- ISO20022.Caam010001.ATMCommandParameters1Choice
    ISO20022.Caam010001.ATMCommand7 *-- ISO20022.Caam010001.ATMCommandIdentification1
    class ISO20022.Caam010001.ATMCommandIdentification1 {
        + Prcr  : String
        + Ref  : String
        + Orgn  : String
    }
    class ISO20022.Caam010001.ATMCommandParameters1Choice {
        + ReqrdCfgtnParam  : ISO20022.Caam010001.ATMConfigurationParameter1
        + XpctdMsgFctn  : String
        + ATMReqrdGblSts  : String
    }
    ISO20022.Caam010001.ATMCommandParameters1Choice *-- ISO20022.Caam010001.ATMConfigurationParameter1
    class ISO20022.Caam010001.ATMConfigurationParameter1 {
        + Vrsn  : String
        + Tp  : String
    }
    class ISO20022.Caam010001.ATMCounterType3Code {
        SLRP = 
        OPER = 
        PRTN = 
        BDAY = 
        CTOF = 
        CTXN = 
        INQU = 
    }
    class ISO20022.Caam010001.ATMMediaType3Code {
        UNRG = 
        UNFT = 
        SPCT = 
        FITU = 
        FITN = 
        CNTR = 
    }
    class ISO20022.Caam010001.ATMMediaType4Code {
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
    class ISO20022.Caam010001.ATMMessageFunction2 {
        + HstSvcCd  : String
        + ATMSvcCd  : String
        + Fctn  : String
    }
    class ISO20022.Caam010001.ATMNoteType1Code {
        UNFT = 
        SCNT = 
        IDVD = 
        CNTR = 
        ALLT = 
    }
    class ISO20022.Caam010001.ATMOperation2Code {
        SWAP = 
        RCUP = 
        UNLD = 
        REMV = 
        LOAD = 
        INSR = 
        ADJU = 
    }
    class ISO20022.Caam010001.ATMReconciliationAcknowledgement3 {
        + Tx  : ISO20022.Caam010001.ATMTransaction52
        + ATM  : ISO20022.Caam010001.AutomatedTellerMachine3
    }
    ISO20022.Caam010001.ATMReconciliationAcknowledgement3 *-- ISO20022.Caam010001.ATMTransaction52
    ISO20022.Caam010001.ATMReconciliationAcknowledgement3 *-- ISO20022.Caam010001.AutomatedTellerMachine3
    class ISO20022.Caam010001.ATMReconciliationAcknowledgementV03 {
        # SctyTrlr  : ISO20022.Caam010001.ContentInformationType15
        # ATMRcncltnAck  : ISO20022.Caam010001.ATMReconciliationAcknowledgement3
        # PrtctdATMRcncltnAck  : ISO20022.Caam010001.ContentInformationType10
        # Hdr  : ISO20022.Caam010001.Header32
    }
    ISO20022.Caam010001.ATMReconciliationAcknowledgementV03 *-- ISO20022.Caam010001.ContentInformationType15
    ISO20022.Caam010001.ATMReconciliationAcknowledgementV03 *-- ISO20022.Caam010001.ATMReconciliationAcknowledgement3
    ISO20022.Caam010001.ATMReconciliationAcknowledgementV03 *-- ISO20022.Caam010001.ContentInformationType10
    ISO20022.Caam010001.ATMReconciliationAcknowledgementV03 *-- ISO20022.Caam010001.Header32
    class ISO20022.Caam010001.ATMStatus1Code {
        OUTS = 
        INSV = 
    }
    class ISO20022.Caam010001.ATMTotals4 {
        + ATMCurNb  : Decimal
        + ATMBalNb  : Decimal
        + ATMCur  : Decimal
        + ATMBal  : Decimal
        + Ccy  : String
        + MdiaTp  : String
    }
    class ISO20022.Caam010001.ATMTransaction52 {
        + Cmd  : global::System.Collections.Generic.List~ISO20022.Caam010001.ATMCommand7~
        + Csstt  : global::System.Collections.Generic.List~ISO20022.Caam010001.ATMCassette3~
        + ATMTtls  : global::System.Collections.Generic.List~ISO20022.Caam010001.ATMTotals4~
        + TxRspn  : ISO20022.Caam010001.ResponseType12
        + RcncltnId  : String
        + TxId  : ISO20022.Caam010001.TransactionIdentifier3
        + TpOfOpr  : String
    }
    ISO20022.Caam010001.ATMTransaction52 *-- ISO20022.Caam010001.ATMCommand7
    ISO20022.Caam010001.ATMTransaction52 *-- ISO20022.Caam010001.ATMCassette3
    ISO20022.Caam010001.ATMTransaction52 *-- ISO20022.Caam010001.ATMTotals4
    ISO20022.Caam010001.ATMTransaction52 *-- ISO20022.Caam010001.ResponseType12
    ISO20022.Caam010001.ATMTransaction52 *-- ISO20022.Caam010001.TransactionIdentifier3
    class ISO20022.Caam010001.Algorithm11Code {
        HS01 = 
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Caam010001.Algorithm12Code {
        CMA5 = 
        CMA9 = 
        MCC1 = 
        CMA1 = 
        MCCS = 
        MACC = 
    }
    class ISO20022.Caam010001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam010001.Algorithm15Code {
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Caam010001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Caam010001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Caam010001.AlgorithmIdentification11 {
        + Param  : ISO20022.Caam010001.Parameter4
        + Algo  : String
    }
    ISO20022.Caam010001.AlgorithmIdentification11 *-- ISO20022.Caam010001.Parameter4
    class ISO20022.Caam010001.AlgorithmIdentification12 {
        + Param  : ISO20022.Caam010001.Parameter5
        + Algo  : String
    }
    ISO20022.Caam010001.AlgorithmIdentification12 *-- ISO20022.Caam010001.Parameter5
    class ISO20022.Caam010001.AlgorithmIdentification13 {
        + Param  : ISO20022.Caam010001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam010001.AlgorithmIdentification13 *-- ISO20022.Caam010001.Parameter6
    class ISO20022.Caam010001.AlgorithmIdentification14 {
        + Param  : ISO20022.Caam010001.Parameter6
        + Algo  : String
    }
    ISO20022.Caam010001.AlgorithmIdentification14 *-- ISO20022.Caam010001.Parameter6
    class ISO20022.Caam010001.AlgorithmIdentification15 {
        + Param  : ISO20022.Caam010001.Parameter7
        + Algo  : String
    }
    ISO20022.Caam010001.AlgorithmIdentification15 *-- ISO20022.Caam010001.Parameter7
    class ISO20022.Caam010001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Caam010001.AuthenticatedData4 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Caam010001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Caam010001.AlgorithmIdentification15
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam010001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam010001.AuthenticatedData4 *-- ISO20022.Caam010001.EncapsulatedContent3
    ISO20022.Caam010001.AuthenticatedData4 *-- ISO20022.Caam010001.AlgorithmIdentification15
    ISO20022.Caam010001.AuthenticatedData4 *-- ISO20022.Caam010001.Recipient4Choice
    class ISO20022.Caam010001.AutomatedTellerMachine3 {
        + Lctn  : ISO20022.Caam010001.PostalAddress17
        + SeqNb  : String
        + AddtlId  : String
        + Id  : String
    }
    ISO20022.Caam010001.AutomatedTellerMachine3 *-- ISO20022.Caam010001.PostalAddress17
    class ISO20022.Caam010001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Caam010001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Caam010001.RelativeDistinguishedName1~
    }
    ISO20022.Caam010001.CertificateIssuer1 *-- ISO20022.Caam010001.RelativeDistinguishedName1
    class ISO20022.Caam010001.ContentInformationType10 {
        + EnvlpdData  : ISO20022.Caam010001.EnvelopedData4
        + CnttTp  : String
    }
    ISO20022.Caam010001.ContentInformationType10 *-- ISO20022.Caam010001.EnvelopedData4
    class ISO20022.Caam010001.ContentInformationType15 {
        + AuthntcdData  : ISO20022.Caam010001.AuthenticatedData4
        + CnttTp  : String
    }
    ISO20022.Caam010001.ContentInformationType15 *-- ISO20022.Caam010001.AuthenticatedData4
    class ISO20022.Caam010001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Caam010001.DataSetCategory7Code {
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
    class ISO20022.Caam010001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Caam010001.EncryptedContent3 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Caam010001.AlgorithmIdentification14
        + CnttTp  : String
    }
    ISO20022.Caam010001.EncryptedContent3 *-- ISO20022.Caam010001.AlgorithmIdentification14
    class ISO20022.Caam010001.EncryptionFormat1Code {
        TR34 = 
        TR31 = 
    }
    class ISO20022.Caam010001.EnvelopedData4 {
        + NcrptdCntt  : ISO20022.Caam010001.EncryptedContent3
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Caam010001.Recipient4Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Caam010001.EnvelopedData4 *-- ISO20022.Caam010001.EncryptedContent3
    ISO20022.Caam010001.EnvelopedData4 *-- ISO20022.Caam010001.Recipient4Choice
    class ISO20022.Caam010001.GenericIdentification77 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Caam010001.GeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Caam010001.GeographicLocation1Choice {
        + UTMCordints  : ISO20022.Caam010001.UTMCoordinates1
        + GeogcCordints  : ISO20022.Caam010001.GeographicCoordinates1
    }
    ISO20022.Caam010001.GeographicLocation1Choice *-- ISO20022.Caam010001.UTMCoordinates1
    ISO20022.Caam010001.GeographicLocation1Choice *-- ISO20022.Caam010001.GeographicCoordinates1
    class ISO20022.Caam010001.Header32 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Caam010001.Traceability4~
        + PrcStat  : String
        + RcptPty  : String
        + InitgPty  : String
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : Decimal
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : ISO20022.Caam010001.ATMMessageFunction2
    }
    ISO20022.Caam010001.Header32 *-- ISO20022.Caam010001.Traceability4
    ISO20022.Caam010001.Header32 *-- ISO20022.Caam010001.ATMMessageFunction2
    class ISO20022.Caam010001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Caam010001.CertificateIssuer1
    }
    ISO20022.Caam010001.IssuerAndSerialNumber1 *-- ISO20022.Caam010001.CertificateIssuer1
    class ISO20022.Caam010001.KEK4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam010001.AlgorithmIdentification13
        + KEKId  : ISO20022.Caam010001.KEKIdentifier2
        + Vrsn  : Decimal
    }
    ISO20022.Caam010001.KEK4 *-- ISO20022.Caam010001.AlgorithmIdentification13
    ISO20022.Caam010001.KEK4 *-- ISO20022.Caam010001.KEKIdentifier2
    class ISO20022.Caam010001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Caam010001.KeyTransport4 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Caam010001.AlgorithmIdentification11
        + RcptId  : ISO20022.Caam010001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Caam010001.KeyTransport4 *-- ISO20022.Caam010001.AlgorithmIdentification11
    ISO20022.Caam010001.KeyTransport4 *-- ISO20022.Caam010001.Recipient5Choice
    class ISO20022.Caam010001.MessageFunction11Code {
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
    class ISO20022.Caam010001.MessageFunction8Code {
        SSTS = 
        KEYQ = 
        INQC = 
        DSEC = 
        GSTS = 
        BALN = 
    }
    class ISO20022.Caam010001.Parameter4 {
        + MskGnrtrAlgo  : ISO20022.Caam010001.AlgorithmIdentification12
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Caam010001.Parameter4 *-- ISO20022.Caam010001.AlgorithmIdentification12
    class ISO20022.Caam010001.Parameter5 {
        + DgstAlgo  : String
    }
    class ISO20022.Caam010001.Parameter6 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Caam010001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Caam010001.PartyType12Code {
        OATM = 
        ITAG = 
        HSTG = 
        DLIS = 
        CISP = 
        ATMG = 
        ACQR = 
    }
    class ISO20022.Caam010001.PostalAddress17 {
        + GLctn  : ISO20022.Caam010001.GeographicLocation1Choice
        + Ctry  : String
        + CtrySubDvsn  : global::System.Collections.Generic.List~String~
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Caam010001.PostalAddress17 *-- ISO20022.Caam010001.GeographicLocation1Choice
    class ISO20022.Caam010001.Recipient4Choice {
        + KeyIdr  : ISO20022.Caam010001.KEKIdentifier2
        + KEK  : ISO20022.Caam010001.KEK4
        + KeyTrnsprt  : ISO20022.Caam010001.KeyTransport4
    }
    ISO20022.Caam010001.Recipient4Choice *-- ISO20022.Caam010001.KEKIdentifier2
    ISO20022.Caam010001.Recipient4Choice *-- ISO20022.Caam010001.KEK4
    ISO20022.Caam010001.Recipient4Choice *-- ISO20022.Caam010001.KeyTransport4
    class ISO20022.Caam010001.Recipient5Choice {
        + KeyIdr  : ISO20022.Caam010001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Caam010001.IssuerAndSerialNumber1
    }
    ISO20022.Caam010001.Recipient5Choice *-- ISO20022.Caam010001.KEKIdentifier2
    ISO20022.Caam010001.Recipient5Choice *-- ISO20022.Caam010001.IssuerAndSerialNumber1
    class ISO20022.Caam010001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Caam010001.Response12Code {
        ASUP = 
        PART = 
        DECL = 
        APPR = 
    }
    class ISO20022.Caam010001.ResponseType12 {
        + AddtlRspnInf  : String
        + RspnRsn  : String
        + Rspn  : String
    }
    class ISO20022.Caam010001.ResultDetail5Code {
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
    class ISO20022.Caam010001.TMSContactLevel2Code {
        ENCS = 
        DTIM = 
        CRIT = 
        ASAP = 
    }
    class ISO20022.Caam010001.Traceability4 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + SeqNb  : String
        + RlayId  : ISO20022.Caam010001.GenericIdentification77
    }
    ISO20022.Caam010001.Traceability4 *-- ISO20022.Caam010001.GenericIdentification77
    class ISO20022.Caam010001.TransactionIdentifier3 {
        + TxRef  : String
        + HstTxDtTm  : DateTime
        + TxDtTm  : DateTime
    }
    class ISO20022.Caam010001.UTMCoordinates1 {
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

## Value ISO20022.Caam010001.ATMCassette3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CssttSts|String||XmlElement()||
|+|MdiaCntrs|global::System.Collections.Generic.List<ISO20022.Caam010001.ATMCassetteCounters6>||XmlElement()||
|+|MdiaTp|String||XmlElement()||
|+|SubTp|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Tp|String||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|LogclId|String||XmlElement()||
|+|PhysId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MdiaCntrs""",MdiaCntrs),validElement(MdiaCntrs))|

---

## Value ISO20022.Caam010001.ATMCassetteCounters5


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

## Value ISO20022.Caam010001.ATMCassetteCounters6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FlowTtls|global::System.Collections.Generic.List<ISO20022.Caam010001.ATMCassetteCounters5>||XmlElement()||
|+|CurAmt|Decimal||XmlElement()||
|+|CurNb|Decimal||XmlElement()||
|+|InitlCnt|Decimal||XmlElement()||
|+|MdiaCtgy|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|UnitVal|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FlowTtls""",FlowTtls),validElement(FlowTtls),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Caam010001.ATMCassetteStatus1Code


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

## Enum ISO20022.Caam010001.ATMCassetteType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RTRC|Int32||XmlEnum("""RTRC""")||
||RPLT|Int32||XmlEnum("""RPLT""")||
||RJCT|Int32||XmlEnum("""RJCT""")||
||RCYC|Int32||XmlEnum("""RCYC""")||
||DISP|Int32||XmlEnum("""DISP""")||
||DPST|Int32||XmlEnum("""DPST""")||

---

## Enum ISO20022.Caam010001.ATMCommand4Code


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

## Value ISO20022.Caam010001.ATMCommand7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CmdParams|ISO20022.Caam010001.ATMCommandParameters1Choice||XmlElement()||
|+|CmdId|ISO20022.Caam010001.ATMCommandIdentification1||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Urgcy|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmdParams),validElement(CmdId))|

---

## Value ISO20022.Caam010001.ATMCommandIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prcr|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Orgn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.ATMCommandParameters1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqrdCfgtnParam|ISO20022.Caam010001.ATMConfigurationParameter1||XmlElement()||
|+|XpctdMsgFctn|String||XmlElement()||
|+|ATMReqrdGblSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqrdCfgtnParam),validChoice(ReqrdCfgtnParam,XpctdMsgFctn,ATMReqrdGblSts))|

---

## Value ISO20022.Caam010001.ATMConfigurationParameter1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam010001.ATMCounterType3Code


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

## Enum ISO20022.Caam010001.ATMMediaType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNRG|Int32||XmlEnum("""UNRG""")||
||UNFT|Int32||XmlEnum("""UNFT""")||
||SPCT|Int32||XmlEnum("""SPCT""")||
||FITU|Int32||XmlEnum("""FITU""")||
||FITN|Int32||XmlEnum("""FITN""")||
||CNTR|Int32||XmlEnum("""CNTR""")||

---

## Enum ISO20022.Caam010001.ATMMediaType4Code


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

## Value ISO20022.Caam010001.ATMMessageFunction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HstSvcCd|String||XmlElement()||
|+|ATMSvcCd|String||XmlElement()||
|+|Fctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam010001.ATMNoteType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNFT|Int32||XmlEnum("""UNFT""")||
||SCNT|Int32||XmlEnum("""SCNT""")||
||IDVD|Int32||XmlEnum("""IDVD""")||
||CNTR|Int32||XmlEnum("""CNTR""")||
||ALLT|Int32||XmlEnum("""ALLT""")||

---

## Enum ISO20022.Caam010001.ATMOperation2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SWAP|Int32||XmlEnum("""SWAP""")||
||RCUP|Int32||XmlEnum("""RCUP""")||
||UNLD|Int32||XmlEnum("""UNLD""")||
||REMV|Int32||XmlEnum("""REMV""")||
||LOAD|Int32||XmlEnum("""LOAD""")||
||INSR|Int32||XmlEnum("""INSR""")||
||ADJU|Int32||XmlEnum("""ADJU""")||

---

## Value ISO20022.Caam010001.ATMReconciliationAcknowledgement3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tx|ISO20022.Caam010001.ATMTransaction52||XmlElement()||
|+|ATM|ISO20022.Caam010001.AutomatedTellerMachine3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tx),validElement(ATM))|

---

## Entity ISO20022.Caam010001.ATMReconciliationAcknowledgementV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caam010001.ContentInformationType15||XmlElement()||
|#|ATMRcncltnAck|ISO20022.Caam010001.ATMReconciliationAcknowledgement3||XmlElement()||
|#|PrtctdATMRcncltnAck|ISO20022.Caam010001.ContentInformationType10||XmlElement()||
|#|Hdr|ISO20022.Caam010001.Header32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(ATMRcncltnAck),validElement(PrtctdATMRcncltnAck),validElement(Hdr))|

---

## Enum ISO20022.Caam010001.ATMStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OUTS|Int32||XmlEnum("""OUTS""")||
||INSV|Int32||XmlEnum("""INSV""")||

---

## Value ISO20022.Caam010001.ATMTotals4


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

## Value ISO20022.Caam010001.ATMTransaction52


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmd|global::System.Collections.Generic.List<ISO20022.Caam010001.ATMCommand7>||XmlElement()||
|+|Csstt|global::System.Collections.Generic.List<ISO20022.Caam010001.ATMCassette3>||XmlElement()||
|+|ATMTtls|global::System.Collections.Generic.List<ISO20022.Caam010001.ATMTotals4>||XmlElement()||
|+|TxRspn|ISO20022.Caam010001.ResponseType12||XmlElement()||
|+|RcncltnId|String||XmlElement()||
|+|TxId|ISO20022.Caam010001.TransactionIdentifier3||XmlElement()||
|+|TpOfOpr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmd""",Cmd),validElement(Cmd),validList("""Csstt""",Csstt),validElement(Csstt),validList("""ATMTtls""",ATMTtls),validElement(ATMTtls),validElement(TxRspn),validElement(TxId))|

---

## Enum ISO20022.Caam010001.Algorithm11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS01|Int32||XmlEnum("""HS01""")||
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Caam010001.Algorithm12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CMA5|Int32||XmlEnum("""CMA5""")||
||CMA9|Int32||XmlEnum("""CMA9""")||
||MCC1|Int32||XmlEnum("""MCC1""")||
||CMA1|Int32||XmlEnum("""CMA1""")||
||MCCS|Int32||XmlEnum("""MCCS""")||
||MACC|Int32||XmlEnum("""MACC""")||

---

## Enum ISO20022.Caam010001.Algorithm13Code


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

## Enum ISO20022.Caam010001.Algorithm15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Caam010001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Caam010001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Caam010001.AlgorithmIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam010001.Parameter4||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam010001.AlgorithmIdentification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam010001.Parameter5||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam010001.AlgorithmIdentification13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam010001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam010001.AlgorithmIdentification14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam010001.Parameter6||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Caam010001.AlgorithmIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Caam010001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Caam010001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Caam010001.AuthenticatedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Caam010001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Caam010001.AlgorithmIdentification15||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam010001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam010001.AutomatedTellerMachine3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lctn|ISO20022.Caam010001.PostalAddress17||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|AddtlId|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Lctn))|

---

## Enum ISO20022.Caam010001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Caam010001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Caam010001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Caam010001.ContentInformationType10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Caam010001.EnvelopedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Value ISO20022.Caam010001.ContentInformationType15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcdData|ISO20022.Caam010001.AuthenticatedData4||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcdData))|

---

## Enum ISO20022.Caam010001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Caam010001.DataSetCategory7Code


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

## Type ISO20022.Caam010001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ATMRcncltnAck|ISO20022.Caam010001.ATMReconciliationAcknowledgementV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMRcncltnAck))|

---

## Value ISO20022.Caam010001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.EncryptedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Caam010001.AlgorithmIdentification14||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Caam010001.EncryptionFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Caam010001.EnvelopedData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Caam010001.EncryptedContent3||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Caam010001.Recipient4Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Caam010001.GenericIdentification77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3)"""))|

---

## Value ISO20022.Caam010001.GeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.GeographicLocation1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Caam010001.UTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Caam010001.GeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints),validChoice(UTMCordints,GeogcCordints))|

---

## Value ISO20022.Caam010001.Header32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Caam010001.Traceability4>||XmlElement()||
|+|PrcStat|String||XmlElement()||
|+|RcptPty|String||XmlElement()||
|+|InitgPty|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|Decimal||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|ISO20022.Caam010001.ATMMessageFunction2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validPattern("""XchgId""",XchgId,"""[0-9]{1,3)"""),validElement(MsgFctn))|

---

## Value ISO20022.Caam010001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Caam010001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Caam010001.KEK4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam010001.AlgorithmIdentification13||XmlElement()||
|+|KEKId|ISO20022.Caam010001.KEKIdentifier2||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Caam010001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.KeyTransport4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Caam010001.AlgorithmIdentification11||XmlElement()||
|+|RcptId|ISO20022.Caam010001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Caam010001.MessageFunction11Code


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

## Enum ISO20022.Caam010001.MessageFunction8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSTS|Int32||XmlEnum("""SSTS""")||
||KEYQ|Int32||XmlEnum("""KEYQ""")||
||INQC|Int32||XmlEnum("""INQC""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||GSTS|Int32||XmlEnum("""GSTS""")||
||BALN|Int32||XmlEnum("""BALN""")||

---

## Value ISO20022.Caam010001.Parameter4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Caam010001.AlgorithmIdentification12||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Caam010001.Parameter5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.Parameter6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam010001.PartyType12Code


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

## Value ISO20022.Caam010001.PostalAddress17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GLctn|ISO20022.Caam010001.GeographicLocation1Choice||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GLctn),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""CtrySubDvsn""",CtrySubDvsn,2),validListMax("""AdrLine""",AdrLine,2))|

---

## Value ISO20022.Caam010001.Recipient4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam010001.KEKIdentifier2||XmlElement()||
|+|KEK|ISO20022.Caam010001.KEK4||XmlElement()||
|+|KeyTrnsprt|ISO20022.Caam010001.KeyTransport4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Caam010001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Caam010001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Caam010001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Caam010001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam010001.Response12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ASUP|Int32||XmlEnum("""ASUP""")||
||PART|Int32||XmlEnum("""PART""")||
||DECL|Int32||XmlEnum("""DECL""")||
||APPR|Int32||XmlEnum("""APPR""")||

---

## Value ISO20022.Caam010001.ResponseType12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRspnInf|String||XmlElement()||
|+|RspnRsn|String||XmlElement()||
|+|Rspn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Caam010001.ResultDetail5Code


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

## Enum ISO20022.Caam010001.TMSContactLevel2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ENCS|Int32||XmlEnum("""ENCS""")||
||DTIM|Int32||XmlEnum("""DTIM""")||
||CRIT|Int32||XmlEnum("""CRIT""")||
||ASAP|Int32||XmlEnum("""ASAP""")||

---

## Value ISO20022.Caam010001.Traceability4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|SeqNb|String||XmlElement()||
|+|RlayId|ISO20022.Caam010001.GenericIdentification77||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Value ISO20022.Caam010001.TransactionIdentifier3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRef|String||XmlElement()||
|+|HstTxDtTm|DateTime||XmlElement()||
|+|TxDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Caam010001.UTMCoordinates1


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

