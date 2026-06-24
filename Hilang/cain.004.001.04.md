# cain.004.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cain004001.AccountBalance3 {
        + Bal  : global::System.Collections.Generic.List~ISO20022.Cain004001.Balance29~
        + AcctTp  : String
    }
    ISO20022.Cain004001.AccountBalance3 *-- ISO20022.Cain004001.Balance29
    class ISO20022.Cain004001.AccountDetails4 {
        + Id  : String
        + Tp  : String
        + Nm  : String
    }
    class ISO20022.Cain004001.Action16 {
        + CertId  : String
        + Sgntr  : String
        + Lang  : String
        + Cntt  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + OthrFrmt  : String
        + Frmt  : String
        + Ctct  : ISO20022.Cain004001.ContactPersonal1
        + DstnAdr  : String
        + OthrDstnTp  : String
        + DstnTp  : String
        + OthrDstn  : String
        + Dstn  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain004001.Action16 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.Action16 *-- ISO20022.Cain004001.ContactPersonal1
    class ISO20022.Cain004001.ActionDestination1Code {
        POFS = 
        PECR = 
        OTHP = 
        OTHN = 
        MOBL = 
        FILE = 
    }
    class ISO20022.Cain004001.ActionType14Code {
        SNDM = 
        PRNT = 
        FUPD = 
        DISP = 
        DEAC = 
        ACTV = 
        SIGN = 
        OTHP = 
        OTHN = 
        TRXR = 
        TRCK = 
        VIPM = 
        CHDV = 
        CPTR = 
        CNAS = 
        CNTA = 
        CNIS = 
        CNTI = 
    }
    class ISO20022.Cain004001.ActionType8Code {
        STUA = 
        OTHP = 
        OTHN = 
        RFRL = 
        NDCL = 
        RQID = 
        DCLN = 
        CPTR = 
        BLCK = 
        APPV = 
    }
    class ISO20022.Cain004001.AddendumData7 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData2~
        + FleetLineItm  : global::System.Collections.Generic.List~ISO20022.Cain004001.FleetLineItem6~
    }
    ISO20022.Cain004001.AddendumData7 *-- ISO20022.Cain004001.AdditionalData2
    ISO20022.Cain004001.AddendumData7 *-- ISO20022.Cain004001.FleetLineItem6
    class ISO20022.Cain004001.AdditionalAmounts4 {
        + Desc  : String
        + CdtDbt  : String
        + Ccy  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Cain004001.AdditionalData2 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.AdditionalFee3 {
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
    class ISO20022.Cain004001.AdditionalRiskData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.AdditionalService2 {
        + SvcDtl  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + OthrRslt  : String
        + Rslt  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain004001.AdditionalService2 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.AdditionalServiceResult1Code {
        PERF = 
        OTHP = 
        OTHN = 
        NOSP = 
        NOPF = 
    }
    class ISO20022.Cain004001.AdditionalServiceType2Code {
        BALC = 
        PRST = 
        OTHP = 
        OTHN = 
        LOYT = 
        INTT = 
        INTP = 
        DCCV = 
        CSHB = 
        CACT = 
    }
    class ISO20022.Cain004001.Address2 {
        + Ctry  : String
        + CtrySubDvsnMnrNm  : String
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMjr  : String
        + CtrySubDvsnMnr  : String
        + TwnNm  : String
        + PstlCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine2  : String
        + AdrLine1  : String
    }
    class ISO20022.Cain004001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Cain004001.Algorithm20Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cain004001.Algorithm23Code {
        SD5C = 
        E36R = 
        E36C = 
        E3DR = 
        EA5R = 
        EA9R = 
        EA2R = 
        EA5C = 
        EA9C = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Cain004001.Algorithm5Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cain004001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Cain004001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Cain004001.AlgorithmIdentification25 {
        + Param  : ISO20022.Cain004001.Parameter7
        + Algo  : String
    }
    ISO20022.Cain004001.AlgorithmIdentification25 *-- ISO20022.Cain004001.Parameter7
    class ISO20022.Cain004001.AlgorithmIdentification26 {
        + Param  : String
        + Algo  : String
    }
    class ISO20022.Cain004001.AlgorithmIdentification27 {
        + Param  : ISO20022.Cain004001.Parameter13
        + Algo  : String
    }
    ISO20022.Cain004001.AlgorithmIdentification27 *-- ISO20022.Cain004001.Parameter13
    class ISO20022.Cain004001.AlgorithmIdentification28 {
        + Param  : ISO20022.Cain004001.Parameter14
        + Algo  : String
    }
    ISO20022.Cain004001.AlgorithmIdentification28 *-- ISO20022.Cain004001.Parameter14
    class ISO20022.Cain004001.AttestationValue1Code {
        NHON = 
        NCLA = 
        HONO = 
        CLAI = 
    }
    class ISO20022.Cain004001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Cain004001.Authority1 {
        + Nm  : String
        + CtrySubDvsnMnrNm  : String
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnr  : String
        + CtrySubDvsnMjr  : String
        + Ctry  : String
    }
    class ISO20022.Cain004001.Balance29 {
        + BalDt  : DateTime
        + CrdhldrCcy  : String
        + CdtDbt  : String
        + Ccy  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.BalanceType15Code {
        PNTS = 
        LDGR = 
        CLRI = 
        AVLB = 
        OTHP = 
        OTHN = 
        CRDL = 
        AMTD = 
        AMTO = 
        AMOH = 
    }
    class ISO20022.Cain004001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Cain004001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Cain004001.CardData12 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + PrtflIdr  : String
        + PdctSubTp  : String
        + PdctTp  : String
        + Ccy  : String
        + Ctry  : String
        + PANFourLastDgts  : String
        + PANAcctRg  : String
        + PmtAcctRef  : String
        + Trck3  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PrtctdPAN  : String
        + PAN  : String
    }
    ISO20022.Cain004001.CardData12 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.CardDataReading10Code {
        DFLE = 
        KEEN = 
        OTHP = 
        UNSP = 
        RFID = 
        OTHN = 
        OPTC = 
        MSIP = 
        OCRR = 
        MLEY = 
        MICR = 
        ICCY = 
        MGST = 
        ICPY = 
    }
    class ISO20022.Cain004001.CardDataReading9Code {
        ICCY = 
        TOKN = 
        MBNK = 
        CDFL = 
        OPTC = 
        ICPY = 
        KEEN = 
        CAMR = 
        OTHP = 
        OTHN = 
        UNKW = 
    }
    class ISO20022.Cain004001.Cardholder22 {
        + LclData  : ISO20022.Cain004001.LocalData13
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + HghVal  : String
        + DtOfBirth  : DateTime
        + CtctInf  : ISO20022.Cain004001.ContactPersonal1
        + Adr  : ISO20022.Cain004001.Address2
        + Id  : global::System.Collections.Generic.List~ISO20022.Cain004001.Credentials3~
        + Nm  : ISO20022.Cain004001.CardholderName3
    }
    ISO20022.Cain004001.Cardholder22 *-- ISO20022.Cain004001.LocalData13
    ISO20022.Cain004001.Cardholder22 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.Cardholder22 *-- ISO20022.Cain004001.ContactPersonal1
    ISO20022.Cain004001.Cardholder22 *-- ISO20022.Cain004001.Address2
    ISO20022.Cain004001.Cardholder22 *-- ISO20022.Cain004001.Credentials3
    ISO20022.Cain004001.Cardholder22 *-- ISO20022.Cain004001.CardholderName3
    class ISO20022.Cain004001.CardholderName2 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain004001.CardholderName3 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain004001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Cain004001.RelativeDistinguishedName1~
    }
    ISO20022.Cain004001.CertificateIssuer1 *-- ISO20022.Cain004001.RelativeDistinguishedName1
    class ISO20022.Cain004001.ContactPersonal1 {
        + Lang  : String
        + URL  : String
        + BizFax  : String
        + HomeFax  : String
        + OthrEmail  : String
        + BizEmail  : String
        + PrsnlEmail  : String
        + OthrPhne  : String
        + MobPhne  : String
        + BizPhne  : String
        + HomePhne  : String
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain004001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Cain004001.MACData1
    }
    ISO20022.Cain004001.ContentInformationType41 *-- ISO20022.Cain004001.MACData1
    class ISO20022.Cain004001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Cain004001.ContentType3Code {
        IFSE = 
        EVLP = 
    }
    class ISO20022.Cain004001.Context20 {
        + PmtCrdntlMrchntRltsh  : String
        + StorgLctn  : String
        + TempScrCardDataReusd  : String
        + OthrSctyChrtcs  : String
        + SctyChrtcs  : global::System.Collections.Generic.List~String~
        + PrtlApprvlSpprtd  : String
        + PrtlShipmnt  : String
        + ReSubmissn  : String
        + Reauthstn  : String
        + NoShow  : String
        + DelydChrgs  : String
        + DelydAuthstn  : String
        + TxInitr  : String
        + MOTOCd  : String
        + EComrcData  : global::System.Collections.Generic.List~ISO20022.Cain004001.ECommerceData1~
        + EComrcIndApld  : String
        + EComrcIndPropsd  : String
        + EComrc  : String
        + UattnddLvlCtgy  : String
        + Attndd  : String
        + Trnst  : String
        + TrnspndrInittd  : String
        + CrdhldrActvtd  : String
        + CrdhldrPres  : String
        + CardPres  : String
        + OthrMrchntCtgy  : String
        + MrchntCtgySpcfcData  : String
        + MrchntCtgyCd  : String
        + OthrQRCdPresntmntMd  : String
        + QRCdPresntmntMd  : String
        + OthrCardDataNtryMd  : String
        + CardDataNtryMd  : String
    }
    ISO20022.Cain004001.Context20 *-- ISO20022.Cain004001.ECommerceData1
    class ISO20022.Cain004001.Credentials3 {
        + Assgnr  : ISO20022.Cain004001.Authority1
        + XpryDt  : String
        + Val  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain004001.Credentials3 *-- ISO20022.Cain004001.Authority1
    class ISO20022.Cain004001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Cain004001.DateTime2 {
        + Tm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Cain004001.DetailedAmount22 {
        + Desc  : String
        + RcncltnAmt  : Decimal
        + CrdhldrBllgAmt  : Decimal
        + Amt  : Decimal
        + CdtDbt  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.DisputeData4 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + ChrgbckElgblty  : String
        + RjctRsn  : global::System.Collections.Generic.List~String~
        + DcmnttnSts  : String
        + Ref  : global::System.Collections.Generic.List~ISO20022.Cain004001.DisputeReference1~
        + Prtl  : String
        + Sts  : String
        + Cond  : String
        + Cycl  : String
    }
    ISO20022.Cain004001.DisputeData4 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.DisputeData4 *-- ISO20022.Cain004001.DisputeReference1
    class ISO20022.Cain004001.DisputeDocumentation1 {
        + Val  : String
        + Tp  : String
        + OthrFrmt  : String
        + Frmt  : String
    }
    class ISO20022.Cain004001.DisputeIdentification1 {
        + Id  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.DisputeReference1 {
        + DsptId  : global::System.Collections.Generic.List~ISO20022.Cain004001.DisputeIdentification1~
        + OthrAssgnrNtty  : String
        + AssgnrNtty  : String
    }
    ISO20022.Cain004001.DisputeReference1 *-- ISO20022.Cain004001.DisputeIdentification1
    class ISO20022.Cain004001.ECommerceData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.EncryptedContent8 {
        + NcrptdDataElmt  : global::System.Collections.Generic.List~ISO20022.Cain004001.EncryptedDataElement2~
        + CnttNcrptnAlgo  : ISO20022.Cain004001.AlgorithmIdentification25
        + CnttTp  : String
    }
    ISO20022.Cain004001.EncryptedContent8 *-- ISO20022.Cain004001.EncryptedDataElement2
    ISO20022.Cain004001.EncryptedContent8 *-- ISO20022.Cain004001.AlgorithmIdentification25
    class ISO20022.Cain004001.EncryptedData2 {
        + NcrptdElmt  : global::System.Collections.Generic.List~ISO20022.Cain004001.EncryptedDataElement2~
        + NcrptdFrmt  : String
        + PddgMtd  : String
        + KeyIndx  : String
        + KeyPrtcn  : String
        + KeyLngth  : String
        + Algo  : String
        + DrvdInf  : String
        + KeySetIdr  : String
        + Ctrl  : String
    }
    ISO20022.Cain004001.EncryptedData2 *-- ISO20022.Cain004001.EncryptedDataElement2
    class ISO20022.Cain004001.EncryptedData2Choice {
        + HexBinry  : String
        + Binry  : String
    }
    class ISO20022.Cain004001.EncryptedDataElement2 {
        + OthrClearTxtFrmt  : String
        + ClearTxtFrmt  : String
        + Data  : ISO20022.Cain004001.EncryptedData2Choice
        + Id  : String
    }
    ISO20022.Cain004001.EncryptedDataElement2 *-- ISO20022.Cain004001.EncryptedData2Choice
    class ISO20022.Cain004001.EncryptedDataFormat1Code {
        OTHP = 
        OTHN = 
        HEXF = 
        EBCD = 
        BINF = 
        ASCI = 
    }
    class ISO20022.Cain004001.EncryptionFormat3Code {
        CBCE = 
        CTCE = 
        TR31 = 
        TR34 = 
    }
    class ISO20022.Cain004001.EnvelopedData12 {
        + NcrptdCntt  : ISO20022.Cain004001.EncryptedContent8
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Cain004001.Recipient7Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Cain004001.EnvelopedData12 *-- ISO20022.Cain004001.EncryptedContent8
    ISO20022.Cain004001.EnvelopedData12 *-- ISO20022.Cain004001.Recipient7Choice
    class ISO20022.Cain004001.ErrorDetails3 {
        + DataElmtInErr  : global::System.Collections.Generic.List~String~
        + Desc  : String
        + Cd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.Exemption2 {
        + RsnNotHnrd  : global::System.Collections.Generic.List~String~
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.Exemption2Code {
        TRSP = 
        PAAC = 
        CTLS = 
        TRAE = 
        SCPE = 
        LOWA = 
        RECP = 
        TMBE = 
        PKGE = 
    }
    class ISO20022.Cain004001.FinancialResponseV04 {
        # SctyTrlr  : ISO20022.Cain004001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain004001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain004001.ProtectedData2~
        # StrngCstmrAuthntcn  : ISO20022.Cain004001.StrongCustomerAuthentication2
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData2~
        # AdddmData  : ISO20022.Cain004001.AddendumData7
        # PrcgRslt  : ISO20022.Cain004001.ProcessingResult22
        # Dcmnttn  : global::System.Collections.Generic.List~ISO20022.Cain004001.DisputeDocumentation1~
        # DsptData  : global::System.Collections.Generic.List~ISO20022.Cain004001.DisputeData4~
        # Rcncltn  : ISO20022.Cain004001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cain004001.SettlementService6
        # Jursdctn  : ISO20022.Cain004001.Jurisdiction2
        # AcctBal  : global::System.Collections.Generic.List~ISO20022.Cain004001.AccountBalance3~
        # AddtlSvc  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalService2~
        # Instlmt  : ISO20022.Cain004001.Instalment6
        # SpclPrgrmmQlfctn  : global::System.Collections.Generic.List~ISO20022.Cain004001.SpecialProgrammeQualification2~
        # Rsk  : global::System.Collections.Generic.List~ISO20022.Cain004001.RiskContext3~
        # Vrfctn  : global::System.Collections.Generic.List~ISO20022.Cain004001.Verification7~
        # Crdhldr  : ISO20022.Cain004001.Cardholder22
        # Wllt  : ISO20022.Cain004001.Wallet3
        # Tkn  : ISO20022.Cain004001.Token2
        # ICCRltdData  : String
        # Cntxt  : ISO20022.Cain004001.Context20
        # Termnl  : ISO20022.Cain004001.Terminal8
        # Accptr  : ISO20022.Cain004001.PartyIdentification285
        # OrgnlDataElmts  : ISO20022.Cain004001.OriginalDataElements3
        # AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalAmounts4~
        # TxAmts  : ISO20022.Cain004001.TransactionAmounts3
        # ConvsDtTm  : ISO20022.Cain004001.DateTime2
        # TxId  : ISO20022.Cain004001.TransactionIdentification57
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Cain004001.ProgrammeMode5~
        # Dstn  : ISO20022.Cain004001.PartyIdentification286
        # Issr  : ISO20022.Cain004001.PartyIdentification286
        # Rcvr  : ISO20022.Cain004001.PartyIdentification286
        # AcctTo  : ISO20022.Cain004001.AccountDetails4
        # AcctFr  : ISO20022.Cain004001.AccountDetails4
        # Card  : ISO20022.Cain004001.CardData12
        # Sndr  : ISO20022.Cain004001.PartyIdentification286
        # Acqrr  : ISO20022.Cain004001.PartyIdentification286
        # Orgtr  : ISO20022.Cain004001.PartyIdentification286
        # TxChrtcs  : ISO20022.Cain004001.TransactionCharacteristics1
        # Hdr  : ISO20022.Cain004001.Header71
    }
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ContentInformationType41
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.SupplementaryData1
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ProtectedData2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.StrongCustomerAuthentication2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalData2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AddendumData7
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ProcessingResult22
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.DisputeDocumentation1
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.DisputeData4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Reconciliation4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalFee3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.SettlementService6
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Jurisdiction2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AccountBalance3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalService2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Instalment6
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.SpecialProgrammeQualification2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.RiskContext3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Verification7
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Cardholder22
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Wallet3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Token2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Context20
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Terminal8
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification285
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.OriginalDataElements3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AdditionalAmounts4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.TransactionAmounts3
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.DateTime2
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.TransactionIdentification57
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.ProgrammeMode5
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AccountDetails4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.AccountDetails4
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.CardData12
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.PartyIdentification286
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.TransactionCharacteristics1
    ISO20022.Cain004001.FinancialResponseV04 *-- ISO20022.Cain004001.Header71
    class ISO20022.Cain004001.FleetLineItem6 {
        + TtlAmtInclgTax  : Decimal
        + TtlAmtExclgTax  : Decimal
        + PdctQty  : Decimal
        + UnitOfMeasr  : String
        + PdctCd  : String
        + PdctCtgy  : String
        + SvcTp  : String
        + Fuel  : String
        + AllwdItm  : String
    }
    class ISO20022.Cain004001.FleetServiceType1Code {
        FLSV = 
        HSDI = 
        SLSV = 
    }
    class ISO20022.Cain004001.Frequency12Code {
        WEEK = 
        TEND = 
        MIAN = 
        QURT = 
        MNTH = 
        FRTN = 
        DAIL = 
        YEAR = 
    }
    class ISO20022.Cain004001.Frequency18Code {
        TWWK = 
        WEEK = 
        TEND = 
        MIAN = 
        QURT = 
        MNTH = 
        FRTN = 
        DAIL = 
        YEAR = 
    }
    class ISO20022.Cain004001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cain004001.GracePeriodUnitType1Code {
        DAYS = 
        MNTH = 
        OTHN = 
        OTHP = 
        PMTS = 
        WEKS = 
    }
    class ISO20022.Cain004001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Cain004001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + RcptPty  : ISO20022.Cain004001.GenericIdentification183
        + InitgPty  : ISO20022.Cain004001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Cain004001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Cain004001.Header71 *-- ISO20022.Cain004001.Traceability10
    ISO20022.Cain004001.Header71 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.Header71 *-- ISO20022.Cain004001.GenericIdentification183
    ISO20022.Cain004001.Header71 *-- ISO20022.Cain004001.GenericIdentification183
    ISO20022.Cain004001.Header71 *-- ISO20022.Cain004001.BatchManagementInformation1
    class ISO20022.Cain004001.Instalment6 {
        + Plan  : global::System.Collections.Generic.List~ISO20022.Cain004001.Plan3~
        + PmtSeqNb  : Decimal
    }
    ISO20022.Cain004001.Instalment6 *-- ISO20022.Cain004001.Plan3
    class ISO20022.Cain004001.InstalmentAmountDetails3 {
        + Pctg  : Decimal
        + CdtDbt  : String
        + Amt  : Decimal
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.InstalmentAmountDetailsType3Code {
        DCNT = 
        TAXX = 
        RQST = 
        PRNC = 
        OTHP = 
        OTHN = 
        OTHC = 
        INTR = 
        INSU = 
        FUNA = 
        FEES = 
        EXPN = 
        AFCO = 
    }
    class ISO20022.Cain004001.InstalmentPeriod1Code {
        ANNU = 
        MNTH = 
    }
    class ISO20022.Cain004001.InterestRate1Code {
        OTHP = 
        OTHN = 
        NTRT = 
        GSRT = 
    }
    class ISO20022.Cain004001.InterestRateDetails2 {
        + Rate  : Decimal
        + Prd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain004001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Cain004001.CertificateIssuer1
    }
    ISO20022.Cain004001.IssuerAndSerialNumber1 *-- ISO20022.Cain004001.CertificateIssuer1
    class ISO20022.Cain004001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Cain004001.KEK6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cain004001.AlgorithmIdentification28
        + KEKId  : ISO20022.Cain004001.KEKIdentifier6
        + Vrsn  : Decimal
    }
    ISO20022.Cain004001.KEK6 *-- ISO20022.Cain004001.AlgorithmIdentification28
    ISO20022.Cain004001.KEK6 *-- ISO20022.Cain004001.KEKIdentifier6
    class ISO20022.Cain004001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cain004001.KEKIdentifier6 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cain004001.KeyTransport6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cain004001.AlgorithmIdentification27
        + RcptId  : ISO20022.Cain004001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Cain004001.KeyTransport6 *-- ISO20022.Cain004001.AlgorithmIdentification27
    ISO20022.Cain004001.KeyTransport6 *-- ISO20022.Cain004001.Recipient5Choice
    class ISO20022.Cain004001.LifeCycleSupport1Code {
        FINC = 
        AUTH = 
    }
    class ISO20022.Cain004001.LocalAddress1 {
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnrNm  : String
        + TwnNm  : String
        + PstlCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine2  : String
        + AdrLine1  : String
    }
    class ISO20022.Cain004001.LocalData13 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + Adr  : ISO20022.Cain004001.LocalAddress1
        + Nm  : ISO20022.Cain004001.CardholderName2
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain004001.LocalData13 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.LocalData13 *-- ISO20022.Cain004001.LocalAddress1
    ISO20022.Cain004001.LocalData13 *-- ISO20022.Cain004001.CardholderName2
    class ISO20022.Cain004001.LocalData14 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain004001.LocalData14 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.MACData1 {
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
    class ISO20022.Cain004001.MOTO2Code {
        TPOR = 
        MOTO = 
        MAOR = 
    }
    class ISO20022.Cain004001.MessageClass1Code {
        VERI = 
        INQY = 
        FINL = 
        FEEC = 
        CBCK = 
        CMGT = 
        AUTH = 
        AMDT = 
        ADDE = 
    }
    class ISO20022.Cain004001.MessageError1Code {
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
    class ISO20022.Cain004001.MessageFunction16Code {
        REQU = 
        CANO = 
        CAAD = 
        NOTI = 
        ADVC = 
    }
    class ISO20022.Cain004001.OriginalDataElements3 {
        + ApprvlCd  : String
        + RspnCd  : String
        + AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalFee3~
        + TxAmts  : ISO20022.Cain004001.OriginalTransactionAmounts3
        + ConvsDtTm  : ISO20022.Cain004001.DateTime2
        + TxId  : ISO20022.Cain004001.OriginalTransactionIdentification1
        + TxTp  : String
        + SndrId  : String
        + AcqrrId  : String
        + MsgFctn  : String
        + MsgClss  : String
    }
    ISO20022.Cain004001.OriginalDataElements3 *-- ISO20022.Cain004001.AdditionalFee3
    ISO20022.Cain004001.OriginalDataElements3 *-- ISO20022.Cain004001.OriginalTransactionAmounts3
    ISO20022.Cain004001.OriginalDataElements3 *-- ISO20022.Cain004001.DateTime2
    ISO20022.Cain004001.OriginalDataElements3 *-- ISO20022.Cain004001.OriginalTransactionIdentification1
    class ISO20022.Cain004001.OriginalTransactionAmounts3 {
        + RcncltnFctvXchgRate  : Decimal
        + RcncltnCcy  : String
        + RcncltnAmt  : Decimal
        + CrdhldrBllgFctvXchgRate  : Decimal
        + CrdhldrBllgCcy  : String
        + CrdhldrBllgAmt  : Decimal
        + Ccy  : String
        + Amt  : Decimal
        + AmtQlfr  : String
    }
    class ISO20022.Cain004001.OriginalTransactionIdentification1 {
        + IssrRefData  : String
        + AcqrrRefNb  : String
        + AcqrrRefData  : String
        + LifeCyclIdMssng  : String
        + AuthntcnTkn  : String
        + PresntmntSeqCnt  : String
        + PresntmntSeqNb  : String
        + AuthstnSeqNb  : String
        + LifeCyclId  : String
        + LifeCyclSpprt  : String
        + RtrvlRefNb  : String
        + SysTracAudtNb  : String
        + TrnsmssnDtTm  : DateTime
        + PurchsIdr  : String
        + OthrPurchsIdrTp  : String
        + PurchsIdrTp  : String
        + TmZone  : String
        + LclTm  : DateTime
        + LclDt  : DateTime
    }
    class ISO20022.Cain004001.OutputFormat4Code {
        HTML = 
        URLI = 
        TEXT = 
        SMSI = 
        OTHP = 
        OTHN = 
        MREF = 
        FLNM = 
    }
    class ISO20022.Cain004001.Parameter13 {
        + MskGnrtrAlgo  : ISO20022.Cain004001.AlgorithmIdentification26
        + DgstAlgo  : String
    }
    ISO20022.Cain004001.Parameter13 *-- ISO20022.Cain004001.AlgorithmIdentification26
    class ISO20022.Cain004001.Parameter14 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Cain004001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Cain004001.PartyIdentification285 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain004001.LocalData14~
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain004001.PartyIdentification285 *-- ISO20022.Cain004001.LocalData14
    ISO20022.Cain004001.PartyIdentification285 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.PartyIdentification286 {
        + LclData  : ISO20022.Cain004001.LocalData14
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain004001.PartyIdentification286 *-- ISO20022.Cain004001.LocalData14
    ISO20022.Cain004001.PartyIdentification286 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain004001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Cain004001.PartyType26Code {
        OTHP = 
        OTHN = 
        AGNT = 
        DLIS = 
        CISS = 
        ICCA = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain004001.PartyType28Code {
        ISUR = 
        WLPR = 
        OTHP = 
        OTHN = 
        AGNT = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain004001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Cain004001.PartyType34Code {
        OTHP = 
        OTHN = 
        AGNT = 
        CISS = 
        CRDH = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain004001.PartyType9Code {
        SCHP = 
        CSCH = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
    }
    class ISO20022.Cain004001.Plan3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + GrdTtlAmt  : Decimal
        + AmtDtls  : global::System.Collections.Generic.List~ISO20022.Cain004001.InstalmentAmountDetails3~
        + CstmrSelctdGracePrd  : String
        + NbOfGracePrdUnits  : String
        + OthrGracePrdUnitTp  : String
        + GracePrdUnitTp  : String
        + Ccy  : String
        + TtlNbOfPmts  : Decimal
        + NrmlPmtAmt  : Decimal
        + FrstAmt  : Decimal
        + FrstPmtDt  : DateTime
        + IntrstRate  : global::System.Collections.Generic.List~ISO20022.Cain004001.InterestRateDetails2~
        + DfrrdPrds  : Decimal
        + NbOfPrds  : Decimal
        + PrdUnit  : String
        + Dfrrd  : String
        + PmtTp  : String
        + RegnSysId  : String
        + OwnrNm  : String
        + OthrOwnr  : String
        + Ownr  : String
        + Id  : String
    }
    ISO20022.Cain004001.Plan3 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.Plan3 *-- ISO20022.Cain004001.InstalmentAmountDetails3
    ISO20022.Cain004001.Plan3 *-- ISO20022.Cain004001.InterestRateDetails2
    class ISO20022.Cain004001.PlanOwner1Code {
        OTHP = 
        OTHN = 
        ISSR = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain004001.ProcessingResult22 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + ErrDtl  : global::System.Collections.Generic.List~ISO20022.Cain004001.ErrorDetails3~
        + Actn  : global::System.Collections.Generic.List~ISO20022.Cain004001.Action16~
        + ActnReqrd  : String
        + TempScrCardDataReusePrtd  : String
        + ApprvlCd  : String
        + RspnCd  : String
        + RspnSrcShrtNm  : String
        + RspnSrcCtry  : String
        + RspnSrcAssgnr  : String
        + RspnSrcOthrTp  : String
        + RspnSrcTp  : String
        + RspnSrcId  : String
    }
    ISO20022.Cain004001.ProcessingResult22 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.ProcessingResult22 *-- ISO20022.Cain004001.ErrorDetails3
    ISO20022.Cain004001.ProcessingResult22 *-- ISO20022.Cain004001.Action16
    class ISO20022.Cain004001.ProgrammeMode5 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + ApldId  : String
    }
    ISO20022.Cain004001.ProgrammeMode5 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.ProtectedData2 {
        + NcrptdData  : ISO20022.Cain004001.EncryptedData2
        + EnvlpdData  : ISO20022.Cain004001.EnvelopedData12
        + CnttTp  : String
    }
    ISO20022.Cain004001.ProtectedData2 *-- ISO20022.Cain004001.EncryptedData2
    ISO20022.Cain004001.ProtectedData2 *-- ISO20022.Cain004001.EnvelopedData12
    class ISO20022.Cain004001.ProtectionMethod1Code {
        TEEN = 
        SOFT = 
        SNCL = 
        SELM = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain004001.PurchaseIdentifierType2Code {
        TREF = 
        TRNU = 
        REAG = 
        CUPO = 
        CUOR = 
        ORNU = 
        PRNU = 
        FONU = 
        CONU = 
        SUOR = 
        TINU = 
        RSNU = 
        RENU = 
        PUID = 
        INNU = 
        RELO = 
        SUIN = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain004001.QRCodePresentmentMode1Code {
        MPMD = 
        OTHP = 
        OTHN = 
        CPMD = 
    }
    class ISO20022.Cain004001.Recipient5Choice {
        + KeyIdr  : ISO20022.Cain004001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Cain004001.IssuerAndSerialNumber1
    }
    ISO20022.Cain004001.Recipient5Choice *-- ISO20022.Cain004001.KEKIdentifier2
    ISO20022.Cain004001.Recipient5Choice *-- ISO20022.Cain004001.IssuerAndSerialNumber1
    class ISO20022.Cain004001.Recipient7Choice {
        + KeyIdr  : ISO20022.Cain004001.KEKIdentifier6
        + KEK  : ISO20022.Cain004001.KEK6
        + KeyTrnsprt  : ISO20022.Cain004001.KeyTransport6
    }
    ISO20022.Cain004001.Recipient7Choice *-- ISO20022.Cain004001.KEKIdentifier6
    ISO20022.Cain004001.Recipient7Choice *-- ISO20022.Cain004001.KEK6
    ISO20022.Cain004001.Recipient7Choice *-- ISO20022.Cain004001.KeyTransport6
    class ISO20022.Cain004001.RecommendationAction1 {
        + Dtls  : global::System.Collections.Generic.List~String~
        + OthrActn  : String
        + Actn  : String
    }
    class ISO20022.Cain004001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Cain004001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Cain004001.RiskAssessment1Code {
        DONT = 
        APPU = 
        APPH = 
        APPC = 
    }
    class ISO20022.Cain004001.RiskAssessment3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalRiskData1~
        + Rcmmndtn  : global::System.Collections.Generic.List~ISO20022.Cain004001.RecommendationAction1~
        + Cond  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + Rslt  : String
        + Rsn  : global::System.Collections.Generic.List~String~
        + HghRskTx  : String
        + Tp  : String
        + NttyShrtNm  : String
        + NttyCtry  : String
        + NttyAssgnr  : String
        + OthrNttyTp  : String
        + NttyTp  : String
        + NttyId  : String
    }
    ISO20022.Cain004001.RiskAssessment3 *-- ISO20022.Cain004001.AdditionalRiskData1
    ISO20022.Cain004001.RiskAssessment3 *-- ISO20022.Cain004001.RecommendationAction1
    ISO20022.Cain004001.RiskAssessment3 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.RiskContext3 {
        + Assmnt  : global::System.Collections.Generic.List~ISO20022.Cain004001.RiskAssessment3~
        + InptData  : global::System.Collections.Generic.List~ISO20022.Cain004001.RiskInputData2~
    }
    ISO20022.Cain004001.RiskContext3 *-- ISO20022.Cain004001.RiskAssessment3
    ISO20022.Cain004001.RiskContext3 *-- ISO20022.Cain004001.RiskInputData2
    class ISO20022.Cain004001.RiskInputData2 {
        + Val  : String
        + Tp  : String
        + OthrNttyTp  : String
        + NttyTp  : String
    }
    class ISO20022.Cain004001.SecurityCharacteristics1Code {
        OTHP = 
        OTHN = 
        AETE = 
        APTE = 
        STAM = 
        PRVN = 
        PRAM = 
        PRAE = 
        PKIE = 
        PMAC = 
        OPNN = 
        MPTE = 
        METE = 
        ETEE = 
        CMAC = 
        CENC = 
        CPTE = 
        CETE = 
    }
    class ISO20022.Cain004001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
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
    ISO20022.Cain004001.SettlementService6 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.SpecialProgrammeDetails2 {
        + Val  : String
        + Nm  : String
    }
    class ISO20022.Cain004001.SpecialProgrammeQualification2 {
        + Dtl  : global::System.Collections.Generic.List~ISO20022.Cain004001.SpecialProgrammeDetails2~
        + Prgrmm  : String
    }
    ISO20022.Cain004001.SpecialProgrammeQualification2 *-- ISO20022.Cain004001.SpecialProgrammeDetails2
    class ISO20022.Cain004001.StorageLocation1Code {
        TPWL = 
        OTHP = 
        OTHN = 
        ONFL = 
        ISWL = 
        DVCE = 
        CAWL = 
    }
    class ISO20022.Cain004001.StrongCustomerAuthentication2 {
        + RsnAuthntcnNotPrfrmd  : String
        + Wvr  : String
        + DlgtdAuthrty  : String
        + Xmptn  : global::System.Collections.Generic.List~ISO20022.Cain004001.Exemption2~
        + SbjtToSCA  : String
    }
    ISO20022.Cain004001.StrongCustomerAuthentication2 *-- ISO20022.Cain004001.Exemption2
    class ISO20022.Cain004001.SupplementaryData1 {
        + Envlp  : ISO20022.Cain004001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Cain004001.SupplementaryData1 *-- ISO20022.Cain004001.SupplementaryDataEnvelope1
    class ISO20022.Cain004001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Cain004001.Terminal8 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + Id  : String
    }
    ISO20022.Cain004001.Terminal8 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.Token2 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + OthrPrtcnMtd  : String
        + PrtcnMtd  : String
        + OthrStorgLctn  : String
        + StorgLctn  : String
        + TknInittdInd  : String
        + TknAssrncMtd  : String
        + TknAssrncData  : String
        + TknRqstrId  : String
        + TknXpryDt  : String
        + PmtTkn  : String
    }
    ISO20022.Cain004001.Token2 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cain004001.TransactionAmounts3 {
        + DtldAmt  : global::System.Collections.Generic.List~ISO20022.Cain004001.DetailedAmount22~
        + RcncltnFctvXchgRate  : Decimal
        + RcncltnCcy  : String
        + RcncltnAmt  : Decimal
        + CrdhldrBllgFctvXchgRate  : Decimal
        + CrdhldrBllgCcy  : String
        + CrdhldrBllgAmt  : Decimal
        + Ccy  : String
        + Amt  : Decimal
        + AmtQlfr  : String
    }
    ISO20022.Cain004001.TransactionAmounts3 *-- ISO20022.Cain004001.DetailedAmount22
    class ISO20022.Cain004001.TransactionAttribute2Code {
        UCOF = 
        TPUP = 
        SUBR = 
        RCPT = 
        PPYT = 
        PACP = 
        PAUT = 
        OTHP = 
        OTHN = 
        INST = 
        FRCP = 
        INCR = 
        DFRD = 
        DBRP = 
        DBRC = 
        CPLT = 
        CADB = 
        AGGR = 
    }
    class ISO20022.Cain004001.TransactionCharacteristics1 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + TxDesc  : String
        + PreAuthstnTmLmt  : String
        + AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        + MsgRsn  : global::System.Collections.Generic.List~String~
        + Cxl  : String
        + OthrTxAttr  : global::System.Collections.Generic.List~String~
        + TxAttr  : global::System.Collections.Generic.List~String~
        + TxSubTp  : String
        + TxTp  : String
    }
    ISO20022.Cain004001.TransactionCharacteristics1 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.TransactionIdentification57 {
        + AssoctdDataDstn  : String
        + AssoctdDataRef  : String
        + AssoctdData  : String
        + IssrRefData  : String
        + AcqrrRefNb  : String
        + AcqrrRefData  : String
        + LifeCyclIdMssng  : String
        + AuthntcnTkn  : String
        + PresntmntSeqCnt  : String
        + PresntmntSeqNb  : String
        + AuthstnSeqNb  : String
        + LifeCyclId  : String
        + LifeCyclSpprt  : String
        + RtrvlRefNb  : String
        + SysTracAudtNb  : String
        + TrnsmssnDtTm  : DateTime
        + PurchsIdr  : String
        + OthrPurchsIdrTp  : String
        + PurchsIdrTp  : String
        + TmZone  : String
        + LclTm  : DateTime
        + LclDt  : DateTime
    }
    class ISO20022.Cain004001.TransactionInitiator1Code {
        CUST = 
        MERC = 
    }
    class ISO20022.Cain004001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
    }
    class ISO20022.Cain004001.TypeOfAmount22Code {
        RESD = 
        PRXY = 
        MAXI = 
        ESTM = 
        DPST = 
        DFLT = 
        ACTL = 
    }
    class ISO20022.Cain004001.UnitOfMeasure1Code {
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
    class ISO20022.Cain004001.Verification3Code {
        ERRR = 
        SUCC = 
        PART = 
        OTHP = 
        OTHN = 
        NOVF = 
        NOSP = 
        MISS = 
        FUTA = 
        FAIL = 
    }
    class ISO20022.Cain004001.Verification7 {
        + AddtlInf  : String
        + RsltDtls  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + OthrRslt  : String
        + Rslt  : String
        + OthrNtty  : String
        + Ntty  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain004001.Verification7 *-- ISO20022.Cain004001.AdditionalData1
    class ISO20022.Cain004001.VerificationEntity2Code {
        ICCA = 
        CDAD = 
        OTHP = 
        OTHN = 
        ISSR = 
        AGNT = 
        ACQR = 
        MERC = 
    }
    class ISO20022.Cain004001.Wallet3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain004001.AdditionalData1~
        + PrvdrAcctScore  : Decimal
        + PrvdrDvcScore  : Decimal
        + PrvdrPhneScore  : Decimal
        + PrvdrRskAssmntMdlVrsn  : String
        + PrvdrRskAssmnt  : String
        + AcctEmailAge  : Decimal
        + OthrCardDataNtryMd  : String
        + CardDataNtryMd  : String
        + AcctCtry  : String
        + SspdCrds  : Decimal
        + LastWlltChng  : Decimal
        + ActvtyIntrvl  : String
        + Actvty  : Decimal
        + DaysSncLastActvty  : Decimal
        + AcctAge  : Decimal
        + UsrAcctAge  : Decimal
        + PANAge  : Decimal
        + Prvdr  : ISO20022.Cain004001.PartyIdentification285
    }
    ISO20022.Cain004001.Wallet3 *-- ISO20022.Cain004001.AdditionalData1
    ISO20022.Cain004001.Wallet3 *-- ISO20022.Cain004001.PartyIdentification285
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

## Value ISO20022.Cain004001.AccountBalance3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bal|global::System.Collections.Generic.List<ISO20022.Cain004001.Balance29>||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Bal""",Bal),validList("""Bal""",Bal),validElement(Bal),validPattern("""AcctTp""",AcctTp,"""[0-9A-Z]{2,2}"""))|

---

## Value ISO20022.Cain004001.AccountDetails4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Tp""",Tp,"""[0-9A-Z]{2,2}"""))|

---

## Value ISO20022.Cain004001.Action16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertId|String||XmlElement()||
|+|Sgntr|String||XmlElement()||
|+|Lang|String||XmlElement()||
|+|Cntt|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|OthrFrmt|String||XmlElement()||
|+|Frmt|String||XmlElement()||
|+|Ctct|ISO20022.Cain004001.ContactPersonal1||XmlElement()||
|+|DstnAdr|String||XmlElement()||
|+|OthrDstnTp|String||XmlElement()||
|+|DstnTp|String||XmlElement()||
|+|OthrDstn|String||XmlElement()||
|+|Dstn|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,3}"""),validList("""Cntt""",Cntt),validElement(Cntt),validElement(Ctct))|

---

## Enum ISO20022.Cain004001.ActionDestination1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POFS|Int32||XmlEnum("""POFS""")||
||PECR|Int32||XmlEnum("""PECR""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MOBL|Int32||XmlEnum("""MOBL""")||
||FILE|Int32||XmlEnum("""FILE""")||

---

## Enum ISO20022.Cain004001.ActionType14Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SNDM|Int32||XmlEnum("""SNDM""")||
||PRNT|Int32||XmlEnum("""PRNT""")||
||FUPD|Int32||XmlEnum("""FUPD""")||
||DISP|Int32||XmlEnum("""DISP""")||
||DEAC|Int32||XmlEnum("""DEAC""")||
||ACTV|Int32||XmlEnum("""ACTV""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||TRXR|Int32||XmlEnum("""TRXR""")||
||TRCK|Int32||XmlEnum("""TRCK""")||
||VIPM|Int32||XmlEnum("""VIPM""")||
||CHDV|Int32||XmlEnum("""CHDV""")||
||CPTR|Int32||XmlEnum("""CPTR""")||
||CNAS|Int32||XmlEnum("""CNAS""")||
||CNTA|Int32||XmlEnum("""CNTA""")||
||CNIS|Int32||XmlEnum("""CNIS""")||
||CNTI|Int32||XmlEnum("""CNTI""")||

---

## Enum ISO20022.Cain004001.ActionType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STUA|Int32||XmlEnum("""STUA""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||RFRL|Int32||XmlEnum("""RFRL""")||
||NDCL|Int32||XmlEnum("""NDCL""")||
||RQID|Int32||XmlEnum("""RQID""")||
||DCLN|Int32||XmlEnum("""DCLN""")||
||CPTR|Int32||XmlEnum("""CPTR""")||
||BLCK|Int32||XmlEnum("""BLCK""")||
||APPV|Int32||XmlEnum("""APPV""")||

---

## Value ISO20022.Cain004001.AddendumData7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData2>||XmlElement()||
|+|FleetLineItm|global::System.Collections.Generic.List<ISO20022.Cain004001.FleetLineItem6>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""FleetLineItm""",FleetLineItm),validElement(FleetLineItm))|

---

## Value ISO20022.Cain004001.AdditionalAmounts4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[0-9]{3,3}"""),validPattern("""Tp""",Tp,"""[0-9A-Z]{2,2}"""))|

---

## Value ISO20022.Cain004001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Cain004001.AdditionalFee3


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

## Value ISO20022.Cain004001.AdditionalRiskData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.AdditionalService2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SvcDtl|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|OthrRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SvcDtl""",SvcDtl),validElement(SvcDtl))|

---

## Enum ISO20022.Cain004001.AdditionalServiceResult1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERF|Int32||XmlEnum("""PERF""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NOSP|Int32||XmlEnum("""NOSP""")||
||NOPF|Int32||XmlEnum("""NOPF""")||

---

## Enum ISO20022.Cain004001.AdditionalServiceType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BALC|Int32||XmlEnum("""BALC""")||
||PRST|Int32||XmlEnum("""PRST""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||LOYT|Int32||XmlEnum("""LOYT""")||
||INTT|Int32||XmlEnum("""INTT""")||
||INTP|Int32||XmlEnum("""INTP""")||
||DCCV|Int32||XmlEnum("""DCCV""")||
||CSHB|Int32||XmlEnum("""CSHB""")||
||CACT|Int32||XmlEnum("""CACT""")||

---

## Value ISO20022.Cain004001.Address2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsnMnrNm|String||XmlElement()||
|+|CtrySubDvsnMjrNm|String||XmlElement()||
|+|CtrySubDvsnMjr|String||XmlElement()||
|+|CtrySubDvsnMnr|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstlCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine2|String||XmlElement()||
|+|AdrLine1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3}"""),validPattern("""CtrySubDvsnMjr""",CtrySubDvsnMjr,"""[A-Z]{2,3}"""),validPattern("""CtrySubDvsnMnr""",CtrySubDvsnMnr,"""[A-Z]{2,3}"""))|

---

## Enum ISO20022.Cain004001.Algorithm13Code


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

## Enum ISO20022.Cain004001.Algorithm20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cain004001.Algorithm23Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SD5C|Int32||XmlEnum("""SD5C""")||
||E36R|Int32||XmlEnum("""E36R""")||
||E36C|Int32||XmlEnum("""E36C""")||
||E3DR|Int32||XmlEnum("""E3DR""")||
||EA5R|Int32||XmlEnum("""EA5R""")||
||EA9R|Int32||XmlEnum("""EA9R""")||
||EA2R|Int32||XmlEnum("""EA2R""")||
||EA5C|Int32||XmlEnum("""EA5C""")||
||EA9C|Int32||XmlEnum("""EA9C""")||
||E3DC|Int32||XmlEnum("""E3DC""")||
||EA2C|Int32||XmlEnum("""EA2C""")||

---

## Enum ISO20022.Cain004001.Algorithm5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cain004001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Cain004001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Cain004001.AlgorithmIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain004001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain004001.AlgorithmIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.AlgorithmIdentification27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain004001.Parameter13||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain004001.AlgorithmIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain004001.Parameter14||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Cain004001.AttestationValue1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NHON|Int32||XmlEnum("""NHON""")||
||NCLA|Int32||XmlEnum("""NCLA""")||
||HONO|Int32||XmlEnum("""HONO""")||
||CLAI|Int32||XmlEnum("""CLAI""")||

---

## Enum ISO20022.Cain004001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Cain004001.Authority1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|CtrySubDvsnMnrNm|String||XmlElement()||
|+|CtrySubDvsnMjrNm|String||XmlElement()||
|+|CtrySubDvsnMnr|String||XmlElement()||
|+|CtrySubDvsnMjr|String||XmlElement()||
|+|Ctry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtrySubDvsnMnr""",CtrySubDvsnMnr,"""[A-Z]{2,3}"""),validPattern("""CtrySubDvsnMjr""",CtrySubDvsnMjr,"""[A-Z]{2,3}"""),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""))|

---

## Value ISO20022.Cain004001.Balance29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BalDt|DateTime||XmlElement()||
|+|CrdhldrCcy|String||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[0-9]{3,3}"""))|

---

## Enum ISO20022.Cain004001.BalanceType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PNTS|Int32||XmlEnum("""PNTS""")||
||LDGR|Int32||XmlEnum("""LDGR""")||
||CLRI|Int32||XmlEnum("""CLRI""")||
||AVLB|Int32||XmlEnum("""AVLB""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||CRDL|Int32||XmlEnum("""CRDL""")||
||AMTD|Int32||XmlEnum("""AMTD""")||
||AMTO|Int32||XmlEnum("""AMTO""")||
||AMOH|Int32||XmlEnum("""AMOH""")||

---

## Value ISO20022.Cain004001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15}"""))|

---

## Enum ISO20022.Cain004001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Cain004001.CardData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|PrtflIdr|String||XmlElement()||
|+|PdctSubTp|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|PANFourLastDgts|String||XmlElement()||
|+|PANAcctRg|String||XmlElement()||
|+|PmtAcctRef|String||XmlElement()||
|+|Trck3|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PrtctdPAN|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Ccy""",Ccy,"""[0-9]{3,3}"""),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""),validPattern("""PANFourLastDgts""",PANFourLastDgts,"""[0-9]{1,4}"""),validPattern("""PANAcctRg""",PANAcctRg,"""[0-9]{1,19}"""),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3}"""),validPattern("""PAN""",PAN,"""[0-9]{1,19}"""))|

---

## Enum ISO20022.Cain004001.CardDataReading10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DFLE|Int32||XmlEnum("""DFLE""")||
||KEEN|Int32||XmlEnum("""KEEN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||RFID|Int32||XmlEnum("""RFID""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OPTC|Int32||XmlEnum("""OPTC""")||
||MSIP|Int32||XmlEnum("""MSIP""")||
||OCRR|Int32||XmlEnum("""OCRR""")||
||MLEY|Int32||XmlEnum("""MLEY""")||
||MICR|Int32||XmlEnum("""MICR""")||
||ICCY|Int32||XmlEnum("""ICCY""")||
||MGST|Int32||XmlEnum("""MGST""")||
||ICPY|Int32||XmlEnum("""ICPY""")||

---

## Enum ISO20022.Cain004001.CardDataReading9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICCY|Int32||XmlEnum("""ICCY""")||
||TOKN|Int32||XmlEnum("""TOKN""")||
||MBNK|Int32||XmlEnum("""MBNK""")||
||CDFL|Int32||XmlEnum("""CDFL""")||
||OPTC|Int32||XmlEnum("""OPTC""")||
||ICPY|Int32||XmlEnum("""ICPY""")||
||KEEN|Int32||XmlEnum("""KEEN""")||
||CAMR|Int32||XmlEnum("""CAMR""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||UNKW|Int32||XmlEnum("""UNKW""")||

---

## Value ISO20022.Cain004001.Cardholder22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain004001.LocalData13||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|HghVal|String||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|CtctInf|ISO20022.Cain004001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain004001.Address2||XmlElement()||
|+|Id|global::System.Collections.Generic.List<ISO20022.Cain004001.Credentials3>||XmlElement()||
|+|Nm|ISO20022.Cain004001.CardholderName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(CtctInf),validElement(Adr),validList("""Id""",Id),validElement(Id),validElement(Nm))|

---

## Value ISO20022.Cain004001.CardholderName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.CardholderName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Cain004001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Cain004001.ContactPersonal1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lang|String||XmlElement()||
|+|URL|String||XmlElement()||
|+|BizFax|String||XmlElement()||
|+|HomeFax|String||XmlElement()||
|+|OthrEmail|String||XmlElement()||
|+|BizEmail|String||XmlElement()||
|+|PrsnlEmail|String||XmlElement()||
|+|OthrPhne|String||XmlElement()||
|+|MobPhne|String||XmlElement()||
|+|BizPhne|String||XmlElement()||
|+|HomePhne|String||XmlElement()||
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,2}"""),validPattern("""BizFax""",BizFax,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""HomeFax""",HomeFax,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""OthrPhne""",OthrPhne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""MobPhne""",MobPhne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""BizPhne""",BizPhne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""HomePhne""",HomePhne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""))|

---

## Value ISO20022.Cain004001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Cain004001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8}"""),validElement(MACData))|

---

## Enum ISO20022.Cain004001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Cain004001.ContentType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFSE|Int32||XmlEnum("""IFSE""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Value ISO20022.Cain004001.Context20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PmtCrdntlMrchntRltsh|String||XmlElement()||
|+|StorgLctn|String||XmlElement()||
|+|TempScrCardDataReusd|String||XmlElement()||
|+|OthrSctyChrtcs|String||XmlElement()||
|+|SctyChrtcs|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PrtlApprvlSpprtd|String||XmlElement()||
|+|PrtlShipmnt|String||XmlElement()||
|+|ReSubmissn|String||XmlElement()||
|+|Reauthstn|String||XmlElement()||
|+|NoShow|String||XmlElement()||
|+|DelydChrgs|String||XmlElement()||
|+|DelydAuthstn|String||XmlElement()||
|+|TxInitr|String||XmlElement()||
|+|MOTOCd|String||XmlElement()||
|+|EComrcData|global::System.Collections.Generic.List<ISO20022.Cain004001.ECommerceData1>||XmlElement()||
|+|EComrcIndApld|String||XmlElement()||
|+|EComrcIndPropsd|String||XmlElement()||
|+|EComrc|String||XmlElement()||
|+|UattnddLvlCtgy|String||XmlElement()||
|+|Attndd|String||XmlElement()||
|+|Trnst|String||XmlElement()||
|+|TrnspndrInittd|String||XmlElement()||
|+|CrdhldrActvtd|String||XmlElement()||
|+|CrdhldrPres|String||XmlElement()||
|+|CardPres|String||XmlElement()||
|+|OthrMrchntCtgy|String||XmlElement()||
|+|MrchntCtgySpcfcData|String||XmlElement()||
|+|MrchntCtgyCd|String||XmlElement()||
|+|OthrQRCdPresntmntMd|String||XmlElement()||
|+|QRCdPresntmntMd|String||XmlElement()||
|+|OthrCardDataNtryMd|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""EComrcData""",EComrcData),validElement(EComrcData),validPattern("""UattnddLvlCtgy""",UattnddLvlCtgy,"""[0-9]{1,35}"""),validPattern("""MrchntCtgyCd""",MrchntCtgyCd,"""[0-9]{4,4}"""))|

---

## Value ISO20022.Cain004001.Credentials3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|ISO20022.Cain004001.Authority1||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|Val|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Assgnr))|

---

## Enum ISO20022.Cain004001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Cain004001.DateTime2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.DetailedAmount22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|RcncltnAmt|Decimal||XmlElement()||
|+|CrdhldrBllgAmt|Decimal||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Tp""",Tp,"""[0-9A-Z]{2,2}"""))|

---

## Value ISO20022.Cain004001.DisputeData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|ChrgbckElgblty|String||XmlElement()||
|+|RjctRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DcmnttnSts|String||XmlElement()||
|+|Ref|global::System.Collections.Generic.List<ISO20022.Cain004001.DisputeReference1>||XmlElement()||
|+|Prtl|String||XmlElement()||
|+|Sts|String||XmlElement()||
|+|Cond|String||XmlElement()||
|+|Cycl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Ref""",Ref),validElement(Ref),validPattern("""Cycl""",Cycl,"""[0-9]"""))|

---

## Value ISO20022.Cain004001.DisputeDocumentation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|OthrFrmt|String||XmlElement()||
|+|Frmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.DisputeIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.DisputeReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DsptId|global::System.Collections.Generic.List<ISO20022.Cain004001.DisputeIdentification1>||XmlElement()||
|+|OthrAssgnrNtty|String||XmlElement()||
|+|AssgnrNtty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""DsptId""",DsptId),validList("""DsptId""",DsptId),validElement(DsptId))|

---

## Type ISO20022.Cain004001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinRspn|ISO20022.Cain004001.FinancialResponseV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinRspn))|

---

## Value ISO20022.Cain004001.ECommerceData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.EncryptedContent8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdDataElmt|global::System.Collections.Generic.List<ISO20022.Cain004001.EncryptedDataElement2>||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Cain004001.AlgorithmIdentification25||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdDataElmt""",NcrptdDataElmt),validList("""NcrptdDataElmt""",NcrptdDataElmt),validElement(NcrptdDataElmt),validElement(CnttNcrptnAlgo))|

---

## Value ISO20022.Cain004001.EncryptedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdElmt|global::System.Collections.Generic.List<ISO20022.Cain004001.EncryptedDataElement2>||XmlElement()||
|+|NcrptdFrmt|String||XmlElement()||
|+|PddgMtd|String||XmlElement()||
|+|KeyIndx|String||XmlElement()||
|+|KeyPrtcn|String||XmlElement()||
|+|KeyLngth|String||XmlElement()||
|+|Algo|String||XmlElement()||
|+|DrvdInf|String||XmlElement()||
|+|KeySetIdr|String||XmlElement()||
|+|Ctrl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdElmt""",NcrptdElmt),validList("""NcrptdElmt""",NcrptdElmt),validElement(NcrptdElmt),validPattern("""NcrptdFrmt""",NcrptdFrmt,"""[0-9]{1,2}"""),validPattern("""PddgMtd""",PddgMtd,"""[0-9]{1,2}"""),validPattern("""KeyIndx""",KeyIndx,"""[0-9]{1,5}"""),validPattern("""KeyPrtcn""",KeyPrtcn,"""[0-9]{1,2}"""),validPattern("""KeyLngth""",KeyLngth,"""[0-9]{1,4}"""),validPattern("""Algo""",Algo,"""[0-9]{1,2}"""),validPattern("""DrvdInf""",DrvdInf,"""([0-9A-F][0-9A-F]){1,32}"""),validPattern("""KeySetIdr""",KeySetIdr,"""[0-9]{1,8}"""),validPattern("""Ctrl""",Ctrl,"""([0-9A-F][0-9A-F]){1}"""))|

---

## Value ISO20022.Cain004001.EncryptedData2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinry|String||XmlElement()||
|+|Binry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinry""",HexBinry,"""([0-9A-F][0-9A-F]){1,9999}"""),validChoice(HexBinry,Binry))|

---

## Value ISO20022.Cain004001.EncryptedDataElement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClearTxtFrmt|String||XmlElement()||
|+|ClearTxtFrmt|String||XmlElement()||
|+|Data|ISO20022.Cain004001.EncryptedData2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Data))|

---

## Enum ISO20022.Cain004001.EncryptedDataFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||HEXF|Int32||XmlEnum("""HEXF""")||
||EBCD|Int32||XmlEnum("""EBCD""")||
||BINF|Int32||XmlEnum("""BINF""")||
||ASCI|Int32||XmlEnum("""ASCI""")||

---

## Enum ISO20022.Cain004001.EncryptionFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBCE|Int32||XmlEnum("""CBCE""")||
||CTCE|Int32||XmlEnum("""CTCE""")||
||TR31|Int32||XmlEnum("""TR31""")||
||TR34|Int32||XmlEnum("""TR34""")||

---

## Value ISO20022.Cain004001.EnvelopedData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Cain004001.EncryptedContent8||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Cain004001.Recipient7Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Cain004001.ErrorDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DataElmtInErr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Cd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.Exemption2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnNotHnrd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain004001.Exemption2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRSP|Int32||XmlEnum("""TRSP""")||
||PAAC|Int32||XmlEnum("""PAAC""")||
||CTLS|Int32||XmlEnum("""CTLS""")||
||TRAE|Int32||XmlEnum("""TRAE""")||
||SCPE|Int32||XmlEnum("""SCPE""")||
||LOWA|Int32||XmlEnum("""LOWA""")||
||RECP|Int32||XmlEnum("""RECP""")||
||TMBE|Int32||XmlEnum("""TMBE""")||
||PKGE|Int32||XmlEnum("""PKGE""")||

---

## Entity ISO20022.Cain004001.FinancialResponseV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain004001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain004001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain004001.ProtectedData2>||XmlElement()||
|#|StrngCstmrAuthntcn|ISO20022.Cain004001.StrongCustomerAuthentication2||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData2>||XmlElement()||
|#|AdddmData|ISO20022.Cain004001.AddendumData7||XmlElement()||
|#|PrcgRslt|ISO20022.Cain004001.ProcessingResult22||XmlElement()||
|#|Dcmnttn|global::System.Collections.Generic.List<ISO20022.Cain004001.DisputeDocumentation1>||XmlElement()||
|#|DsptData|global::System.Collections.Generic.List<ISO20022.Cain004001.DisputeData4>||XmlElement()||
|#|Rcncltn|ISO20022.Cain004001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cain004001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cain004001.Jurisdiction2||XmlElement()||
|#|AcctBal|global::System.Collections.Generic.List<ISO20022.Cain004001.AccountBalance3>||XmlElement()||
|#|AddtlSvc|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalService2>||XmlElement()||
|#|Instlmt|ISO20022.Cain004001.Instalment6||XmlElement()||
|#|SpclPrgrmmQlfctn|global::System.Collections.Generic.List<ISO20022.Cain004001.SpecialProgrammeQualification2>||XmlElement()||
|#|Rsk|global::System.Collections.Generic.List<ISO20022.Cain004001.RiskContext3>||XmlElement()||
|#|Vrfctn|global::System.Collections.Generic.List<ISO20022.Cain004001.Verification7>||XmlElement()||
|#|Crdhldr|ISO20022.Cain004001.Cardholder22||XmlElement()||
|#|Wllt|ISO20022.Cain004001.Wallet3||XmlElement()||
|#|Tkn|ISO20022.Cain004001.Token2||XmlElement()||
|#|ICCRltdData|String||XmlElement()||
|#|Cntxt|ISO20022.Cain004001.Context20||XmlElement()||
|#|Termnl|ISO20022.Cain004001.Terminal8||XmlElement()||
|#|Accptr|ISO20022.Cain004001.PartyIdentification285||XmlElement()||
|#|OrgnlDataElmts|ISO20022.Cain004001.OriginalDataElements3||XmlElement()||
|#|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalAmounts4>||XmlElement()||
|#|TxAmts|ISO20022.Cain004001.TransactionAmounts3||XmlElement()||
|#|ConvsDtTm|ISO20022.Cain004001.DateTime2||XmlElement()||
|#|TxId|ISO20022.Cain004001.TransactionIdentification57||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Cain004001.ProgrammeMode5>||XmlElement()||
|#|Dstn|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|AcctTo|ISO20022.Cain004001.AccountDetails4||XmlElement()||
|#|AcctFr|ISO20022.Cain004001.AccountDetails4||XmlElement()||
|#|Card|ISO20022.Cain004001.CardData12||XmlElement()||
|#|Sndr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain004001.PartyIdentification286||XmlElement()||
|#|TxChrtcs|ISO20022.Cain004001.TransactionCharacteristics1||XmlElement()||
|#|Hdr|ISO20022.Cain004001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validElement(StrngCstmrAuthntcn),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(AdddmData),validElement(PrcgRslt),validList("""Dcmnttn""",Dcmnttn),validElement(Dcmnttn),validList("""DsptData""",DsptData),validElement(DsptData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""AcctBal""",AcctBal),validElement(AcctBal),validList("""AddtlSvc""",AddtlSvc),validElement(AddtlSvc),validElement(Instlmt),validList("""SpclPrgrmmQlfctn""",SpclPrgrmmQlfctn),validElement(SpclPrgrmmQlfctn),validList("""Rsk""",Rsk),validElement(Rsk),validList("""Vrfctn""",Vrfctn),validElement(Vrfctn),validElement(Crdhldr),validElement(Wllt),validElement(Tkn),validPattern("""ICCRltdData""",ICCRltdData,"""([0-9A-F][0-9A-F]){1,10000)  """),validElement(Cntxt),validElement(Termnl),validElement(Accptr),validElement(OrgnlDataElmts),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(TxAmts),validElement(ConvsDtTm),validElement(TxId),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(AcctTo),validElement(AcctFr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(TxChrtcs),validElement(Hdr))|

---

## Value ISO20022.Cain004001.FleetLineItem6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmtInclgTax|Decimal||XmlElement()||
|+|TtlAmtExclgTax|Decimal||XmlElement()||
|+|PdctQty|Decimal||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
|+|PdctCtgy|String||XmlElement()||
|+|SvcTp|String||XmlElement()||
|+|Fuel|String||XmlElement()||
|+|AllwdItm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain004001.FleetServiceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLSV|Int32||XmlEnum("""FLSV""")||
||HSDI|Int32||XmlEnum("""HSDI""")||
||SLSV|Int32||XmlEnum("""SLSV""")||

---

## Enum ISO20022.Cain004001.Frequency12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WEEK|Int32||XmlEnum("""WEEK""")||
||TEND|Int32||XmlEnum("""TEND""")||
||MIAN|Int32||XmlEnum("""MIAN""")||
||QURT|Int32||XmlEnum("""QURT""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||FRTN|Int32||XmlEnum("""FRTN""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Enum ISO20022.Cain004001.Frequency18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TWWK|Int32||XmlEnum("""TWWK""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||TEND|Int32||XmlEnum("""TEND""")||
||MIAN|Int32||XmlEnum("""MIAN""")||
||QURT|Int32||XmlEnum("""QURT""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||FRTN|Int32||XmlEnum("""FRTN""")||
||DAIL|Int32||XmlEnum("""DAIL""")||
||YEAR|Int32||XmlEnum("""YEAR""")||

---

## Value ISO20022.Cain004001.GenericIdentification183


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3)"""))|

---

## Enum ISO20022.Cain004001.GracePeriodUnitType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DAYS|Int32||XmlEnum("""DAYS""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||PMTS|Int32||XmlEnum("""PMTS""")||
||WEKS|Int32||XmlEnum("""WEKS""")||

---

## Value ISO20022.Cain004001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Cain004001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Cain004001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Cain004001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Cain004001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Cain004001.Instalment6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Plan|global::System.Collections.Generic.List<ISO20022.Cain004001.Plan3>||XmlElement()||
|+|PmtSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Plan""",Plan),validElement(Plan))|

---

## Value ISO20022.Cain004001.InstalmentAmountDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pctg|Decimal||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain004001.InstalmentAmountDetailsType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DCNT|Int32||XmlEnum("""DCNT""")||
||TAXX|Int32||XmlEnum("""TAXX""")||
||RQST|Int32||XmlEnum("""RQST""")||
||PRNC|Int32||XmlEnum("""PRNC""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHC|Int32||XmlEnum("""OTHC""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INSU|Int32||XmlEnum("""INSU""")||
||FUNA|Int32||XmlEnum("""FUNA""")||
||FEES|Int32||XmlEnum("""FEES""")||
||EXPN|Int32||XmlEnum("""EXPN""")||
||AFCO|Int32||XmlEnum("""AFCO""")||

---

## Enum ISO20022.Cain004001.InstalmentPeriod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANNU|Int32||XmlEnum("""ANNU""")||
||MNTH|Int32||XmlEnum("""MNTH""")||

---

## Enum ISO20022.Cain004001.InterestRate1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NTRT|Int32||XmlEnum("""NTRT""")||
||GSRT|Int32||XmlEnum("""GSRT""")||

---

## Value ISO20022.Cain004001.InterestRateDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Prd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Cain004001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Cain004001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.KEK6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cain004001.AlgorithmIdentification28||XmlElement()||
|+|KEKId|ISO20022.Cain004001.KEKIdentifier6||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Cain004001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.KEKIdentifier6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.KeyTransport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cain004001.AlgorithmIdentification27||XmlElement()||
|+|RcptId|ISO20022.Cain004001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Cain004001.LifeCycleSupport1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FINC|Int32||XmlEnum("""FINC""")||
||AUTH|Int32||XmlEnum("""AUTH""")||

---

## Value ISO20022.Cain004001.LocalAddress1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtrySubDvsnMjrNm|String||XmlElement()||
|+|CtrySubDvsnMnrNm|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstlCd|String||XmlElement()||
|+|BldgNb|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
|+|AdrLine2|String||XmlElement()||
|+|AdrLine1|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.LocalData13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|Adr|ISO20022.Cain004001.LocalAddress1||XmlElement()||
|+|Nm|ISO20022.Cain004001.CardholderName2||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validElement(Nm),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain004001.LocalData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain004001.MACData1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""InitlstnVctr""",InitlstnVctr,"""([0-9A-F][0-9A-F]){1,32)"""),validPattern("""PddgMtd""",PddgMtd,"""[0-9]{1,2)"""),validPattern("""KeyIndx""",KeyIndx,"""[0-9]{1,5)"""),validPattern("""KeyPrtcn""",KeyPrtcn,"""[0-9]{1,2)"""),validPattern("""KeyLngth""",KeyLngth,"""[0-9]{1,4)"""),validPattern("""Algo""",Algo,"""[0-9]{1,2)"""),validPattern("""DrvdInf""",DrvdInf,"""([0-9A-F][0-9A-F]){1,32)"""),validPattern("""KeySetIdr""",KeySetIdr,"""[0-9]{1,8)"""),validPattern("""Ctrl""",Ctrl,"""([0-9A-F][0-9A-F]){1)"""))|

---

## Enum ISO20022.Cain004001.MOTO2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TPOR|Int32||XmlEnum("""TPOR""")||
||MOTO|Int32||XmlEnum("""MOTO""")||
||MAOR|Int32||XmlEnum("""MAOR""")||

---

## Enum ISO20022.Cain004001.MessageClass1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VERI|Int32||XmlEnum("""VERI""")||
||INQY|Int32||XmlEnum("""INQY""")||
||FINL|Int32||XmlEnum("""FINL""")||
||FEEC|Int32||XmlEnum("""FEEC""")||
||CBCK|Int32||XmlEnum("""CBCK""")||
||CMGT|Int32||XmlEnum("""CMGT""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||AMDT|Int32||XmlEnum("""AMDT""")||
||ADDE|Int32||XmlEnum("""ADDE""")||

---

## Enum ISO20022.Cain004001.MessageError1Code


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

## Enum ISO20022.Cain004001.MessageFunction16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REQU|Int32||XmlEnum("""REQU""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CAAD|Int32||XmlEnum("""CAAD""")||
||NOTI|Int32||XmlEnum("""NOTI""")||
||ADVC|Int32||XmlEnum("""ADVC""")||

---

## Value ISO20022.Cain004001.OriginalDataElements3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApprvlCd|String||XmlElement()||
|+|RspnCd|String||XmlElement()||
|+|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalFee3>||XmlElement()||
|+|TxAmts|ISO20022.Cain004001.OriginalTransactionAmounts3||XmlElement()||
|+|ConvsDtTm|ISO20022.Cain004001.DateTime2||XmlElement()||
|+|TxId|ISO20022.Cain004001.OriginalTransactionIdentification1||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|SndrId|String||XmlElement()||
|+|AcqrrId|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
|+|MsgClss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ApprvlCd""",ApprvlCd,"""[a-zA-Z0-9\s]{6)"""),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(TxAmts),validElement(ConvsDtTm),validElement(TxId),validPattern("""TxTp""",TxTp,"""[0-9A-Z]{2,2)"""),validPattern("""SndrId""",SndrId,"""[0-9]{1,11)"""),validPattern("""AcqrrId""",AcqrrId,"""[0-9]{1,11)"""))|

---

## Value ISO20022.Cain004001.OriginalTransactionAmounts3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RcncltnFctvXchgRate|Decimal||XmlElement()||
|+|RcncltnCcy|String||XmlElement()||
|+|RcncltnAmt|Decimal||XmlElement()||
|+|CrdhldrBllgFctvXchgRate|Decimal||XmlElement()||
|+|CrdhldrBllgCcy|String||XmlElement()||
|+|CrdhldrBllgAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|AmtQlfr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RcncltnCcy""",RcncltnCcy,"""[0-9]{3,3)"""),validPattern("""CrdhldrBllgCcy""",CrdhldrBllgCcy,"""[0-9]{3,3)"""),validPattern("""Ccy""",Ccy,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain004001.OriginalTransactionIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IssrRefData|String||XmlElement()||
|+|AcqrrRefNb|String||XmlElement()||
|+|AcqrrRefData|String||XmlElement()||
|+|LifeCyclIdMssng|String||XmlElement()||
|+|AuthntcnTkn|String||XmlElement()||
|+|PresntmntSeqCnt|String||XmlElement()||
|+|PresntmntSeqNb|String||XmlElement()||
|+|AuthstnSeqNb|String||XmlElement()||
|+|LifeCyclId|String||XmlElement()||
|+|LifeCyclSpprt|String||XmlElement()||
|+|RtrvlRefNb|String||XmlElement()||
|+|SysTracAudtNb|String||XmlElement()||
|+|TrnsmssnDtTm|DateTime||XmlElement()||
|+|PurchsIdr|String||XmlElement()||
|+|OthrPurchsIdrTp|String||XmlElement()||
|+|PurchsIdrTp|String||XmlElement()||
|+|TmZone|String||XmlElement()||
|+|LclTm|DateTime||XmlElement()||
|+|LclDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AcqrrRefNb""",AcqrrRefNb,"""[0-9]{1,23)"""),validPattern("""PresntmntSeqCnt""",PresntmntSeqCnt,"""[0-9]{2)"""),validPattern("""PresntmntSeqNb""",PresntmntSeqNb,"""[0-9]{2)"""),validPattern("""AuthstnSeqNb""",AuthstnSeqNb,"""[0-9]{2)"""),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""))|

---

## Enum ISO20022.Cain004001.OutputFormat4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||URLI|Int32||XmlEnum("""URLI""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||SMSI|Int32||XmlEnum("""SMSI""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MREF|Int32||XmlEnum("""MREF""")||
||FLNM|Int32||XmlEnum("""FLNM""")||

---

## Value ISO20022.Cain004001.Parameter13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Cain004001.AlgorithmIdentification26||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Cain004001.Parameter14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.PartyIdentification285


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain004001.LocalData14>||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain004001.PartyIdentification286


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain004001.LocalData14||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""),validPattern("""Id""",Id,"""[0-9]{1,11)"""))|

---

## Enum ISO20022.Cain004001.PartyType17Code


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

## Enum ISO20022.Cain004001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cain004001.PartyType26Code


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

## Enum ISO20022.Cain004001.PartyType28Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ISUR|Int32||XmlEnum("""ISUR""")||
||WLPR|Int32||XmlEnum("""WLPR""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Enum ISO20022.Cain004001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cain004001.PartyType34Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||CISS|Int32||XmlEnum("""CISS""")||
||CRDH|Int32||XmlEnum("""CRDH""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Enum ISO20022.Cain004001.PartyType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCHP|Int32||XmlEnum("""SCHP""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISP|Int32||XmlEnum("""CISP""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQP|Int32||XmlEnum("""ACQP""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Cain004001.Plan3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|GrdTtlAmt|Decimal||XmlElement()||
|+|AmtDtls|global::System.Collections.Generic.List<ISO20022.Cain004001.InstalmentAmountDetails3>||XmlElement()||
|+|CstmrSelctdGracePrd|String||XmlElement()||
|+|NbOfGracePrdUnits|String||XmlElement()||
|+|OthrGracePrdUnitTp|String||XmlElement()||
|+|GracePrdUnitTp|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|TtlNbOfPmts|Decimal||XmlElement()||
|+|NrmlPmtAmt|Decimal||XmlElement()||
|+|FrstAmt|Decimal||XmlElement()||
|+|FrstPmtDt|DateTime||XmlElement()||
|+|IntrstRate|global::System.Collections.Generic.List<ISO20022.Cain004001.InterestRateDetails2>||XmlElement()||
|+|DfrrdPrds|Decimal||XmlElement()||
|+|NbOfPrds|Decimal||XmlElement()||
|+|PrdUnit|String||XmlElement()||
|+|Dfrrd|String||XmlElement()||
|+|PmtTp|String||XmlElement()||
|+|RegnSysId|String||XmlElement()||
|+|OwnrNm|String||XmlElement()||
|+|OthrOwnr|String||XmlElement()||
|+|Ownr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""AmtDtls""",AmtDtls),validElement(AmtDtls),validPattern("""NbOfGracePrdUnits""",NbOfGracePrdUnits,"""[0-9]{1,3)"""),validPattern("""Ccy""",Ccy,"""[0-9]{3,3)"""),validList("""IntrstRate""",IntrstRate),validElement(IntrstRate))|

---

## Enum ISO20022.Cain004001.PlanOwner1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Value ISO20022.Cain004001.ProcessingResult22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|ErrDtl|global::System.Collections.Generic.List<ISO20022.Cain004001.ErrorDetails3>||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Cain004001.Action16>||XmlElement()||
|+|ActnReqrd|String||XmlElement()||
|+|TempScrCardDataReusePrtd|String||XmlElement()||
|+|ApprvlCd|String||XmlElement()||
|+|RspnCd|String||XmlElement()||
|+|RspnSrcShrtNm|String||XmlElement()||
|+|RspnSrcCtry|String||XmlElement()||
|+|RspnSrcAssgnr|String||XmlElement()||
|+|RspnSrcOthrTp|String||XmlElement()||
|+|RspnSrcTp|String||XmlElement()||
|+|RspnSrcId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""ErrDtl""",ErrDtl),validElement(ErrDtl),validList("""Actn""",Actn),validElement(Actn),validPattern("""ApprvlCd""",ApprvlCd,"""[a-zA-Z0-9\s]{6)"""),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validPattern("""RspnSrcCtry""",RspnSrcCtry,"""[A-Z]{2,3)"""))|

---

## Value ISO20022.Cain004001.ProgrammeMode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cain004001.ProtectedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|ISO20022.Cain004001.EncryptedData2||XmlElement()||
|+|EnvlpdData|ISO20022.Cain004001.EnvelopedData12||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdData),validElement(EnvlpdData))|

---

## Enum ISO20022.Cain004001.ProtectionMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEEN|Int32||XmlEnum("""TEEN""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||SNCL|Int32||XmlEnum("""SNCL""")||
||SELM|Int32||XmlEnum("""SELM""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cain004001.PurchaseIdentifierType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TREF|Int32||XmlEnum("""TREF""")||
||TRNU|Int32||XmlEnum("""TRNU""")||
||REAG|Int32||XmlEnum("""REAG""")||
||CUPO|Int32||XmlEnum("""CUPO""")||
||CUOR|Int32||XmlEnum("""CUOR""")||
||ORNU|Int32||XmlEnum("""ORNU""")||
||PRNU|Int32||XmlEnum("""PRNU""")||
||FONU|Int32||XmlEnum("""FONU""")||
||CONU|Int32||XmlEnum("""CONU""")||
||SUOR|Int32||XmlEnum("""SUOR""")||
||TINU|Int32||XmlEnum("""TINU""")||
||RSNU|Int32||XmlEnum("""RSNU""")||
||RENU|Int32||XmlEnum("""RENU""")||
||PUID|Int32||XmlEnum("""PUID""")||
||INNU|Int32||XmlEnum("""INNU""")||
||RELO|Int32||XmlEnum("""RELO""")||
||SUIN|Int32||XmlEnum("""SUIN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cain004001.QRCodePresentmentMode1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MPMD|Int32||XmlEnum("""MPMD""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||CPMD|Int32||XmlEnum("""CPMD""")||

---

## Value ISO20022.Cain004001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cain004001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Cain004001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Cain004001.Recipient7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cain004001.KEKIdentifier6||XmlElement()||
|+|KEK|ISO20022.Cain004001.KEK6||XmlElement()||
|+|KeyTrnsprt|ISO20022.Cain004001.KeyTransport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Cain004001.RecommendationAction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OthrActn|String||XmlElement()||
|+|Actn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain004001.RiskAssessment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DONT|Int32||XmlEnum("""DONT""")||
||APPU|Int32||XmlEnum("""APPU""")||
||APPH|Int32||XmlEnum("""APPH""")||
||APPC|Int32||XmlEnum("""APPC""")||

---

## Value ISO20022.Cain004001.RiskAssessment3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalRiskData1>||XmlElement()||
|+|Rcmmndtn|global::System.Collections.Generic.List<ISO20022.Cain004001.RecommendationAction1>||XmlElement()||
|+|Cond|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|HghRskTx|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|NttyShrtNm|String||XmlElement()||
|+|NttyCtry|String||XmlElement()||
|+|NttyAssgnr|String||XmlElement()||
|+|OthrNttyTp|String||XmlElement()||
|+|NttyTp|String||XmlElement()||
|+|NttyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Rcmmndtn""",Rcmmndtn),validElement(Rcmmndtn),validList("""Cond""",Cond),validElement(Cond),validPattern("""NttyCtry""",NttyCtry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain004001.RiskContext3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assmnt|global::System.Collections.Generic.List<ISO20022.Cain004001.RiskAssessment3>||XmlElement()||
|+|InptData|global::System.Collections.Generic.List<ISO20022.Cain004001.RiskInputData2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Assmnt""",Assmnt),validElement(Assmnt),validList("""InptData""",InptData),validElement(InptData))|

---

## Value ISO20022.Cain004001.RiskInputData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|OthrNttyTp|String||XmlElement()||
|+|NttyTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain004001.SecurityCharacteristics1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||AETE|Int32||XmlEnum("""AETE""")||
||APTE|Int32||XmlEnum("""APTE""")||
||STAM|Int32||XmlEnum("""STAM""")||
||PRVN|Int32||XmlEnum("""PRVN""")||
||PRAM|Int32||XmlEnum("""PRAM""")||
||PRAE|Int32||XmlEnum("""PRAE""")||
||PKIE|Int32||XmlEnum("""PKIE""")||
||PMAC|Int32||XmlEnum("""PMAC""")||
||OPNN|Int32||XmlEnum("""OPNN""")||
||MPTE|Int32||XmlEnum("""MPTE""")||
||METE|Int32||XmlEnum("""METE""")||
||ETEE|Int32||XmlEnum("""ETEE""")||
||CMAC|Int32||XmlEnum("""CMAC""")||
||CENC|Int32||XmlEnum("""CENC""")||
||CPTE|Int32||XmlEnum("""CPTE""")||
||CETE|Int32||XmlEnum("""CETE""")||

---

## Value ISO20022.Cain004001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain004001.SpecialProgrammeDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.SpecialProgrammeQualification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtl|global::System.Collections.Generic.List<ISO20022.Cain004001.SpecialProgrammeDetails2>||XmlElement()||
|+|Prgrmm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtl""",Dtl),validElement(Dtl))|

---

## Enum ISO20022.Cain004001.StorageLocation1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TPWL|Int32||XmlEnum("""TPWL""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ONFL|Int32||XmlEnum("""ONFL""")||
||ISWL|Int32||XmlEnum("""ISWL""")||
||DVCE|Int32||XmlEnum("""DVCE""")||
||CAWL|Int32||XmlEnum("""CAWL""")||

---

## Value ISO20022.Cain004001.StrongCustomerAuthentication2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnAuthntcnNotPrfrmd|String||XmlElement()||
|+|Wvr|String||XmlElement()||
|+|DlgtdAuthrty|String||XmlElement()||
|+|Xmptn|global::System.Collections.Generic.List<ISO20022.Cain004001.Exemption2>||XmlElement()||
|+|SbjtToSCA|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xmptn""",Xmptn),validElement(Xmptn))|

---

## Value ISO20022.Cain004001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Cain004001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Cain004001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain004001.Terminal8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cain004001.Token2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|OthrPrtcnMtd|String||XmlElement()||
|+|PrtcnMtd|String||XmlElement()||
|+|OthrStorgLctn|String||XmlElement()||
|+|StorgLctn|String||XmlElement()||
|+|TknInittdInd|String||XmlElement()||
|+|TknAssrncMtd|String||XmlElement()||
|+|TknAssrncData|String||XmlElement()||
|+|TknRqstrId|String||XmlElement()||
|+|TknXpryDt|String||XmlElement()||
|+|PmtTkn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""TknAssrncMtd""",TknAssrncMtd,"""[0-9]{1,2)"""),validPattern("""TknRqstrId""",TknRqstrId,"""[0-9]{1,11)"""),validPattern("""PmtTkn""",PmtTkn,"""[0-9]{1,19)"""))|

---

## Value ISO20022.Cain004001.Traceability10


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

## Value ISO20022.Cain004001.TransactionAmounts3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldAmt|global::System.Collections.Generic.List<ISO20022.Cain004001.DetailedAmount22>||XmlElement()||
|+|RcncltnFctvXchgRate|Decimal||XmlElement()||
|+|RcncltnCcy|String||XmlElement()||
|+|RcncltnAmt|Decimal||XmlElement()||
|+|CrdhldrBllgFctvXchgRate|Decimal||XmlElement()||
|+|CrdhldrBllgCcy|String||XmlElement()||
|+|CrdhldrBllgAmt|Decimal||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|AmtQlfr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DtldAmt""",DtldAmt),validElement(DtldAmt),validPattern("""RcncltnCcy""",RcncltnCcy,"""[0-9]{3,3)"""),validPattern("""CrdhldrBllgCcy""",CrdhldrBllgCcy,"""[0-9]{3,3)"""),validPattern("""Ccy""",Ccy,"""[0-9]{3,3)"""))|

---

## Enum ISO20022.Cain004001.TransactionAttribute2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UCOF|Int32||XmlEnum("""UCOF""")||
||TPUP|Int32||XmlEnum("""TPUP""")||
||SUBR|Int32||XmlEnum("""SUBR""")||
||RCPT|Int32||XmlEnum("""RCPT""")||
||PPYT|Int32||XmlEnum("""PPYT""")||
||PACP|Int32||XmlEnum("""PACP""")||
||PAUT|Int32||XmlEnum("""PAUT""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||INST|Int32||XmlEnum("""INST""")||
||FRCP|Int32||XmlEnum("""FRCP""")||
||INCR|Int32||XmlEnum("""INCR""")||
||DFRD|Int32||XmlEnum("""DFRD""")||
||DBRP|Int32||XmlEnum("""DBRP""")||
||DBRC|Int32||XmlEnum("""DBRC""")||
||CPLT|Int32||XmlEnum("""CPLT""")||
||CADB|Int32||XmlEnum("""CADB""")||
||AGGR|Int32||XmlEnum("""AGGR""")||

---

## Value ISO20022.Cain004001.TransactionCharacteristics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|TxDesc|String||XmlElement()||
|+|PreAuthstnTmLmt|String||XmlElement()||
|+|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Cxl|String||XmlElement()||
|+|OthrTxAttr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxAttr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxSubTp|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""PreAuthstnTmLmt""",PreAuthstnTmLmt,"""[0-9]{1,6)"""),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validPattern("""TxTp""",TxTp,"""[0-9A-Z]{2,2)"""))|

---

## Value ISO20022.Cain004001.TransactionIdentification57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AssoctdDataDstn|String||XmlElement()||
|+|AssoctdDataRef|String||XmlElement()||
|+|AssoctdData|String||XmlElement()||
|+|IssrRefData|String||XmlElement()||
|+|AcqrrRefNb|String||XmlElement()||
|+|AcqrrRefData|String||XmlElement()||
|+|LifeCyclIdMssng|String||XmlElement()||
|+|AuthntcnTkn|String||XmlElement()||
|+|PresntmntSeqCnt|String||XmlElement()||
|+|PresntmntSeqNb|String||XmlElement()||
|+|AuthstnSeqNb|String||XmlElement()||
|+|LifeCyclId|String||XmlElement()||
|+|LifeCyclSpprt|String||XmlElement()||
|+|RtrvlRefNb|String||XmlElement()||
|+|SysTracAudtNb|String||XmlElement()||
|+|TrnsmssnDtTm|DateTime||XmlElement()||
|+|PurchsIdr|String||XmlElement()||
|+|OthrPurchsIdrTp|String||XmlElement()||
|+|PurchsIdrTp|String||XmlElement()||
|+|TmZone|String||XmlElement()||
|+|LclTm|DateTime||XmlElement()||
|+|LclDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AcqrrRefNb""",AcqrrRefNb,"""[0-9]{1,23)"""),validPattern("""PresntmntSeqCnt""",PresntmntSeqCnt,"""[0-9]{2)"""),validPattern("""PresntmntSeqNb""",PresntmntSeqNb,"""[0-9]{2)"""),validPattern("""AuthstnSeqNb""",AuthstnSeqNb,"""[0-9]{2)"""),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""))|

---

## Enum ISO20022.Cain004001.TransactionInitiator1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CUST|Int32||XmlEnum("""CUST""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Enum ISO20022.Cain004001.TypeOfAmount21Code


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

## Enum ISO20022.Cain004001.TypeOfAmount22Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RESD|Int32||XmlEnum("""RESD""")||
||PRXY|Int32||XmlEnum("""PRXY""")||
||MAXI|Int32||XmlEnum("""MAXI""")||
||ESTM|Int32||XmlEnum("""ESTM""")||
||DPST|Int32||XmlEnum("""DPST""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||ACTL|Int32||XmlEnum("""ACTL""")||

---

## Enum ISO20022.Cain004001.UnitOfMeasure1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Enum ISO20022.Cain004001.Verification3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ERRR|Int32||XmlEnum("""ERRR""")||
||SUCC|Int32||XmlEnum("""SUCC""")||
||PART|Int32||XmlEnum("""PART""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NOVF|Int32||XmlEnum("""NOVF""")||
||NOSP|Int32||XmlEnum("""NOSP""")||
||MISS|Int32||XmlEnum("""MISS""")||
||FUTA|Int32||XmlEnum("""FUTA""")||
||FAIL|Int32||XmlEnum("""FAIL""")||

---

## Value ISO20022.Cain004001.Verification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|RsltDtls|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|OthrRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|OthrNtty|String||XmlElement()||
|+|Ntty|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RsltDtls""",RsltDtls),validElement(RsltDtls))|

---

## Enum ISO20022.Cain004001.VerificationEntity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICCA|Int32||XmlEnum("""ICCA""")||
||CDAD|Int32||XmlEnum("""CDAD""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Cain004001.Wallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain004001.AdditionalData1>||XmlElement()||
|+|PrvdrAcctScore|Decimal||XmlElement()||
|+|PrvdrDvcScore|Decimal||XmlElement()||
|+|PrvdrPhneScore|Decimal||XmlElement()||
|+|PrvdrRskAssmntMdlVrsn|String||XmlElement()||
|+|PrvdrRskAssmnt|String||XmlElement()||
|+|AcctEmailAge|Decimal||XmlElement()||
|+|OthrCardDataNtryMd|String||XmlElement()||
|+|CardDataNtryMd|String||XmlElement()||
|+|AcctCtry|String||XmlElement()||
|+|SspdCrds|Decimal||XmlElement()||
|+|LastWlltChng|Decimal||XmlElement()||
|+|ActvtyIntrvl|String||XmlElement()||
|+|Actvty|Decimal||XmlElement()||
|+|DaysSncLastActvty|Decimal||XmlElement()||
|+|AcctAge|Decimal||XmlElement()||
|+|UsrAcctAge|Decimal||XmlElement()||
|+|PANAge|Decimal||XmlElement()||
|+|Prvdr|ISO20022.Cain004001.PartyIdentification285||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""AcctCtry""",AcctCtry,"""[A-Z]{2,3)"""),validElement(Prvdr))|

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

