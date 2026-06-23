# cafm.001.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cafm001001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cafm001001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Cafm001001.AdditionalData2 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.AdditionalFee3 {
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
    class ISO20022.Cafm001001.Address2 {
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
    class ISO20022.Cafm001001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Cafm001001.Algorithm20Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cafm001001.Algorithm23Code {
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
    class ISO20022.Cafm001001.Algorithm5Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cafm001001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Cafm001001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Cafm001001.AlgorithmIdentification25 {
        + Param  : ISO20022.Cafm001001.Parameter7
        + Algo  : String
    }
    ISO20022.Cafm001001.AlgorithmIdentification25 *-- ISO20022.Cafm001001.Parameter7
    class ISO20022.Cafm001001.AlgorithmIdentification26 {
        + Param  : String
        + Algo  : String
    }
    class ISO20022.Cafm001001.AlgorithmIdentification27 {
        + Param  : ISO20022.Cafm001001.Parameter13
        + Algo  : String
    }
    ISO20022.Cafm001001.AlgorithmIdentification27 *-- ISO20022.Cafm001001.Parameter13
    class ISO20022.Cafm001001.AlgorithmIdentification28 {
        + Param  : ISO20022.Cafm001001.Parameter14
        + Algo  : String
    }
    ISO20022.Cafm001001.AlgorithmIdentification28 *-- ISO20022.Cafm001001.Parameter14
    class ISO20022.Cafm001001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Cafm001001.Authority1 {
        + Nm  : String
        + CtrySubDvsnMnrNm  : String
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnr  : String
        + CtrySubDvsnMjr  : String
        + Ctry  : String
    }
    class ISO20022.Cafm001001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Cafm001001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Cafm001001.CardData15 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + PrtflIdr  : String
        + PdctSubTp  : String
        + PdctTp  : String
        + Ctry  : String
        + PANAcctRg  : String
        + PANRefIdr  : String
        + PmtAcctRef  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PrtctdPAN  : String
        + PAN  : String
    }
    ISO20022.Cafm001001.CardData15 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.CardDataReading10Code {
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
    class ISO20022.Cafm001001.CardDataReading9Code {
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
    class ISO20022.Cafm001001.CardDataWriting1Code {
        OTHP = 
        UNSP = 
        OTHN = 
        MSIP = 
        ICCY = 
        MGST = 
        ICPY = 
    }
    class ISO20022.Cafm001001.CardReadingCapabilities1 {
        + OthrCpblty  : String
        + Cpblty  : String
    }
    class ISO20022.Cafm001001.CardWritingCapabilities1 {
        + OthrCpblty  : String
        + Cpblty  : String
    }
    class ISO20022.Cafm001001.Cardholder22 {
        + LclData  : ISO20022.Cafm001001.LocalData13
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + HghVal  : String
        + DtOfBirth  : DateTime
        + CtctInf  : ISO20022.Cafm001001.ContactPersonal1
        + Adr  : ISO20022.Cafm001001.Address2
        + Id  : global::System.Collections.Generic.List~ISO20022.Cafm001001.Credentials3~
        + Nm  : ISO20022.Cafm001001.CardholderName3
    }
    ISO20022.Cafm001001.Cardholder22 *-- ISO20022.Cafm001001.LocalData13
    ISO20022.Cafm001001.Cardholder22 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.Cardholder22 *-- ISO20022.Cafm001001.ContactPersonal1
    ISO20022.Cafm001001.Cardholder22 *-- ISO20022.Cafm001001.Address2
    ISO20022.Cafm001001.Cardholder22 *-- ISO20022.Cafm001001.Credentials3
    ISO20022.Cafm001001.Cardholder22 *-- ISO20022.Cafm001001.CardholderName3
    class ISO20022.Cafm001001.CardholderName2 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cafm001001.CardholderName3 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cafm001001.CardholderVerificationCapabilities1 {
        + OthrCpblty  : String
        + Cpblty  : String
    }
    class ISO20022.Cafm001001.CardholderVerificationCapability5Code {
        NOOP = 
        NOPN = 
        PKIS = 
        VORN = 
        UNSP = 
        SIGN = 
        OTHP = 
        OTHN = 
        NPIN = 
        NBIO = 
        FEPN = 
        FCPN = 
        FDSG = 
        FBIO = 
        FBIG = 
        NOVF = 
        APKI = 
    }
    class ISO20022.Cafm001001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Cafm001001.RelativeDistinguishedName1~
    }
    ISO20022.Cafm001001.CertificateIssuer1 *-- ISO20022.Cafm001001.RelativeDistinguishedName1
    class ISO20022.Cafm001001.ContactPersonal1 {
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
    class ISO20022.Cafm001001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Cafm001001.MACData1
    }
    ISO20022.Cafm001001.ContentInformationType41 *-- ISO20022.Cafm001001.MACData1
    class ISO20022.Cafm001001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Cafm001001.ContentType3Code {
        IFSE = 
        EVLP = 
    }
    class ISO20022.Cafm001001.CorporateTaxType1Code {
        CORP = 
        OTHR = 
        SMBS = 
    }
    class ISO20022.Cafm001001.CorrectionIdentification1 {
        + Tm  : DateTime
        + Dt  : DateTime
        + Ind  : String
    }
    class ISO20022.Cafm001001.Credentials3 {
        + Assgnr  : ISO20022.Cafm001001.Authority1
        + XpryDt  : String
        + Val  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cafm001001.Credentials3 *-- ISO20022.Cafm001001.Authority1
    class ISO20022.Cafm001001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Cafm001001.CustomerDevice5 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + Prvdr  : String
        + OprgSysBld  : String
        + OprgSysVrsn  : String
        + OthrOprgSysTp  : String
        + OprgSysTp  : String
        + OprgSysId  : String
        + DvcId  : global::System.Collections.Generic.List~ISO20022.Cafm001001.DeviceIdentification1~
        + DvcNmNrmlzd  : String
        + DvcNm  : String
        + Email  : String
        + IPAdr  : String
        + LctnCtryCd  : String
        + GeogcLctn  : String
        + Phne  : String
        + Lang  : String
        + OthrTp  : String
        + Tp  : String
        + ManfctrMdlId  : String
        + Manfctr  : String
    }
    ISO20022.Cafm001001.CustomerDevice5 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.CustomerDevice5 *-- ISO20022.Cafm001001.DeviceIdentification1
    class ISO20022.Cafm001001.CustomerDeviceType2Code {
        UNKW = 
        STIC = 
        KFOB = 
        JEWL = 
        GAMB = 
        WATC = 
        WRBL = 
        VHCL = 
        EMBD = 
        SECR = 
        NSCR = 
        TBLT = 
        PECR = 
        OTHP = 
        OTHN = 
        MOBL = 
    }
    class ISO20022.Cafm001001.DataRecord1Choice {
        + Txt  : global::System.Collections.Generic.List~String~
        + Binry  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Cafm001001.DeviceIdentification1 {
        + Assgnr  : String
        + Id  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cafm001001.DeviceIdentificationType1Code {
        SENU = 
        SEID = 
        OTHP = 
        OTHN = 
        IMEI = 
    }
    class ISO20022.Cafm001001.DisplayCapabilities6 {
        + AvlblLang  : global::System.Collections.Generic.List~String~
        + LineWidth  : Decimal
        + NbOfLines  : Decimal
        + AvlblFrmt  : global::System.Collections.Generic.List~String~
        + Dstn  : String
    }
    class ISO20022.Cafm001001.EncryptedContent8 {
        + NcrptdDataElmt  : global::System.Collections.Generic.List~ISO20022.Cafm001001.EncryptedDataElement2~
        + CnttNcrptnAlgo  : ISO20022.Cafm001001.AlgorithmIdentification25
        + CnttTp  : String
    }
    ISO20022.Cafm001001.EncryptedContent8 *-- ISO20022.Cafm001001.EncryptedDataElement2
    ISO20022.Cafm001001.EncryptedContent8 *-- ISO20022.Cafm001001.AlgorithmIdentification25
    class ISO20022.Cafm001001.EncryptedData2 {
        + NcrptdElmt  : global::System.Collections.Generic.List~ISO20022.Cafm001001.EncryptedDataElement2~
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
    ISO20022.Cafm001001.EncryptedData2 *-- ISO20022.Cafm001001.EncryptedDataElement2
    class ISO20022.Cafm001001.EncryptedData2Choice {
        + HexBinry  : String
        + Binry  : String
    }
    class ISO20022.Cafm001001.EncryptedDataElement2 {
        + OthrClearTxtFrmt  : String
        + ClearTxtFrmt  : String
        + Data  : ISO20022.Cafm001001.EncryptedData2Choice
        + Id  : String
    }
    ISO20022.Cafm001001.EncryptedDataElement2 *-- ISO20022.Cafm001001.EncryptedData2Choice
    class ISO20022.Cafm001001.EncryptedDataFormat1Code {
        OTHP = 
        OTHN = 
        HEXF = 
        EBCD = 
        BINF = 
        ASCI = 
    }
    class ISO20022.Cafm001001.EncryptionFormat3Code {
        CBCE = 
        CTCE = 
        TR31 = 
        TR34 = 
    }
    class ISO20022.Cafm001001.EnvelopedData12 {
        + NcrptdCntt  : ISO20022.Cafm001001.EncryptedContent8
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Cafm001001.Recipient7Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Cafm001001.EnvelopedData12 *-- ISO20022.Cafm001001.EncryptedContent8
    ISO20022.Cafm001001.EnvelopedData12 *-- ISO20022.Cafm001001.Recipient7Choice
    class ISO20022.Cafm001001.FileActionInitiationV03 {
        # SctyTrlr  : ISO20022.Cafm001001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.ProtectedData2~
        # RspnCd  : String
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData2~
        # Rcncltn  : ISO20022.Cafm001001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cafm001001.SettlementService6
        # Jursdctn  : ISO20022.Cafm001001.Jurisdiction2
        # Crdhldr  : ISO20022.Cafm001001.Cardholder22
        # Wllt  : ISO20022.Cafm001001.Wallet3
        # CstmrDvc  : ISO20022.Cafm001001.CustomerDevice5
        # Tkn  : ISO20022.Cafm001001.Token2
        # Pyee  : ISO20022.Cafm001001.PartyIdentification287
        # Pyer  : ISO20022.Cafm001001.PartyIdentification287
        # POICmpnt  : global::System.Collections.Generic.List~ISO20022.Cafm001001.PointOfInteractionComponent16~
        # Termnl  : ISO20022.Cafm001001.Terminal7
        # Accptr  : ISO20022.Cafm001001.PartyIdentification284
        # Crrctn  : ISO20022.Cafm001001.CorrectionIdentification1
        # FileSctyCd  : String
        # ActnDt  : DateTime
        # DataRcrd  : ISO20022.Cafm001001.DataRecord1Choice
        # Frmt  : String
        # FileNm  : String
        # LifeCyclId  : String
        # RtrvlRefNb  : String
        # TrnsmssnDtTm  : DateTime
        # SysTracAudtNb  : String
        # Prgrmm  : ISO20022.Cafm001001.ProgrammeMode5
        # Dstn  : ISO20022.Cafm001001.PartyIdentification286
        # Issr  : ISO20022.Cafm001001.PartyIdentification286
        # Rcvr  : ISO20022.Cafm001001.PartyIdentification286
        # Card  : ISO20022.Cafm001001.CardData15
        # Sndr  : ISO20022.Cafm001001.PartyIdentification286
        # Acqrr  : ISO20022.Cafm001001.PartyIdentification286
        # Orgtr  : ISO20022.Cafm001001.PartyIdentification286
        # Conttn  : String
        # TxDesc  : String
        # OthrFileActnTp  : String
        # FileActnTp  : String
        # FileActnScp  : String
        # AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        # MsgRsn  : global::System.Collections.Generic.List~String~
        # Hdr  : ISO20022.Cafm001001.Header71
    }
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.ContentInformationType41
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.SupplementaryData1
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.ProtectedData2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.AdditionalData2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Reconciliation4
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.AdditionalFee3
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.SettlementService6
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Jurisdiction2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Cardholder22
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Wallet3
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.CustomerDevice5
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Token2
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification287
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification287
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PointOfInteractionComponent16
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Terminal7
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification284
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.CorrectionIdentification1
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.DataRecord1Choice
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.ProgrammeMode5
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.CardData15
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.PartyIdentification286
    ISO20022.Cafm001001.FileActionInitiationV03 *-- String
    ISO20022.Cafm001001.FileActionInitiationV03 *-- String
    ISO20022.Cafm001001.FileActionInitiationV03 *-- ISO20022.Cafm001001.Header71
    class ISO20022.Cafm001001.FileActionScope1Code {
        RECD = 
        FILE = 
    }
    class ISO20022.Cafm001001.FileActionType2Code {
        UPDT = 
        REQU = 
        REPL = 
        OTHP = 
        OTHN = 
        ENQR = 
        DLSP = 
        DELT = 
        BRPT = 
        ADDD = 
    }
    class ISO20022.Cafm001001.FinancialInstitution8 {
        + LclData  : ISO20022.Cafm001001.LocalData10
        + AddtlCtct  : String
        + CstmrSvc  : String
        + Phne  : String
        + URL  : String
        + Email  : String
        + Adr  : ISO20022.Cafm001001.Address2
        + Nm  : String
        + Id  : String
    }
    ISO20022.Cafm001001.FinancialInstitution8 *-- ISO20022.Cafm001001.LocalData10
    ISO20022.Cafm001001.FinancialInstitution8 *-- ISO20022.Cafm001001.Address2
    class ISO20022.Cafm001001.Frequency12Code {
        WEEK = 
        TEND = 
        MIAN = 
        QURT = 
        MNTH = 
        FRTN = 
        DAIL = 
        YEAR = 
    }
    class ISO20022.Cafm001001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cafm001001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Cafm001001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + RcptPty  : ISO20022.Cafm001001.GenericIdentification183
        + InitgPty  : ISO20022.Cafm001001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Cafm001001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Cafm001001.Header71 *-- ISO20022.Cafm001001.Traceability10
    ISO20022.Cafm001001.Header71 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.Header71 *-- ISO20022.Cafm001001.GenericIdentification183
    ISO20022.Cafm001001.Header71 *-- ISO20022.Cafm001001.GenericIdentification183
    ISO20022.Cafm001001.Header71 *-- ISO20022.Cafm001001.BatchManagementInformation1
    class ISO20022.Cafm001001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Cafm001001.CertificateIssuer1
    }
    ISO20022.Cafm001001.IssuerAndSerialNumber1 *-- ISO20022.Cafm001001.CertificateIssuer1
    class ISO20022.Cafm001001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Cafm001001.KEK6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cafm001001.AlgorithmIdentification28
        + KEKId  : ISO20022.Cafm001001.KEKIdentifier6
        + Vrsn  : Decimal
    }
    ISO20022.Cafm001001.KEK6 *-- ISO20022.Cafm001001.AlgorithmIdentification28
    ISO20022.Cafm001001.KEK6 *-- ISO20022.Cafm001001.KEKIdentifier6
    class ISO20022.Cafm001001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cafm001001.KEKIdentifier6 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cafm001001.KeyTransport6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cafm001001.AlgorithmIdentification27
        + RcptId  : ISO20022.Cafm001001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Cafm001001.KeyTransport6 *-- ISO20022.Cafm001001.AlgorithmIdentification27
    ISO20022.Cafm001001.KeyTransport6 *-- ISO20022.Cafm001001.Recipient5Choice
    class ISO20022.Cafm001001.LocalAddress1 {
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnrNm  : String
        + TwnNm  : String
        + PstlCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine2  : String
        + AdrLine1  : String
    }
    class ISO20022.Cafm001001.LocalData10 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + AddtlCtct  : String
        + Adr  : ISO20022.Cafm001001.LocalAddress1
        + Nm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafm001001.LocalData10 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.LocalData10 *-- ISO20022.Cafm001001.LocalAddress1
    class ISO20022.Cafm001001.LocalData11 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + AddtlCtct  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cafm001001.LocalAddress1
        + NmAndLctn  : String
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafm001001.LocalData11 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.LocalData11 *-- ISO20022.Cafm001001.LocalAddress1
    class ISO20022.Cafm001001.LocalData13 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + Adr  : ISO20022.Cafm001001.LocalAddress1
        + Nm  : ISO20022.Cafm001001.CardholderName2
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafm001001.LocalData13 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.LocalData13 *-- ISO20022.Cafm001001.LocalAddress1
    ISO20022.Cafm001001.LocalData13 *-- ISO20022.Cafm001001.CardholderName2
    class ISO20022.Cafm001001.LocalData14 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafm001001.LocalData14 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.LocalData15 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + Adr  : ISO20022.Cafm001001.LocalAddress1
        + Nm  : ISO20022.Cafm001001.CardholderName2
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafm001001.LocalData15 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.LocalData15 *-- ISO20022.Cafm001001.LocalAddress1
    ISO20022.Cafm001001.LocalData15 *-- ISO20022.Cafm001001.CardholderName2
    class ISO20022.Cafm001001.MACData1 {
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
    class ISO20022.Cafm001001.OnLineCapability2Code {
        BOTH = 
        ONLN = 
        OFLN = 
    }
    class ISO20022.Cafm001001.OutputFormat1Code {
        HTML = 
        TEXT = 
        MREF = 
    }
    class ISO20022.Cafm001001.OutputFormat5Code {
        SVGF = 
        PNGF = 
        PDFF = 
        JPEG = 
        CSVF = 
        EDIF = 
        XMLF = 
        JSON = 
        PLIN = 
        HTML = 
        URLI = 
        TEXT = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cafm001001.PINEntrySecurityCharacteristic1Code {
        SECH = 
        SECS = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cafm001001.POIComponentType5Code {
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
    class ISO20022.Cafm001001.Parameter13 {
        + MskGnrtrAlgo  : ISO20022.Cafm001001.AlgorithmIdentification26
        + DgstAlgo  : String
    }
    ISO20022.Cafm001001.Parameter13 *-- ISO20022.Cafm001001.AlgorithmIdentification26
    class ISO20022.Cafm001001.Parameter14 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Cafm001001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Cafm001001.PartyIdentification284 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + OwnrEthnctyTpPrvddBy  : String
        + OwnrEthnctyTp  : String
        + CertfctnTpPrvddBy  : String
        + CertfctnTp  : String
        + OwnrTpPrvddBy  : String
        + OwnrTp  : String
        + BizTpPrvddBy  : String
        + BizTp  : String
        + CorpTaxIdTp  : String
        + CorpTaxId  : String
        + LclData  : ISO20022.Cafm001001.LocalData11
        + TaxRegnId  : String
        + AddtlCtct  : String
        + CstmrSvc  : String
        + PhneNb  : String
        + URLAdr  : String
        + Email  : String
        + GeogcLctn  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cafm001001.Address2
        + NmAndLctn  : String
        + AddtlId  : ISO20022.Cafm001001.AdditionalData1
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cafm001001.PartyIdentification284 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.PartyIdentification284 *-- ISO20022.Cafm001001.LocalData11
    ISO20022.Cafm001001.PartyIdentification284 *-- ISO20022.Cafm001001.Address2
    ISO20022.Cafm001001.PartyIdentification284 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.PartyIdentification285 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.LocalData14~
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cafm001001.PartyIdentification285 *-- ISO20022.Cafm001001.LocalData14
    ISO20022.Cafm001001.PartyIdentification285 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.PartyIdentification286 {
        + LclData  : ISO20022.Cafm001001.LocalData14
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cafm001001.PartyIdentification286 *-- ISO20022.Cafm001001.LocalData14
    ISO20022.Cafm001001.PartyIdentification286 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.PartyIdentification287 {
        + LclData  : ISO20022.Cafm001001.LocalData15
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + DtOfBirth  : DateTime
        + CtryOfBirth  : String
        + Ntlty  : String
        + Ctct  : ISO20022.Cafm001001.ContactPersonal1
        + Adr  : ISO20022.Cafm001001.Address2
        + Nm  : ISO20022.Cafm001001.CardholderName3
        + Crdntls  : global::System.Collections.Generic.List~ISO20022.Cafm001001.Credentials3~
        + Dsgnt  : String
        + Id  : String
        + FI  : ISO20022.Cafm001001.FinancialInstitution8
    }
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.LocalData15
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.ContactPersonal1
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.Address2
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.CardholderName3
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.Credentials3
    ISO20022.Cafm001001.PartyIdentification287 *-- ISO20022.Cafm001001.FinancialInstitution8
    class ISO20022.Cafm001001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cafm001001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Cafm001001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Cafm001001.PointOfInteractionComponent16 {
        + SrlNb  : String
        + Id  : String
        + PrvdrId  : String
        + ItmNb  : String
        + Tp  : String
    }
    class ISO20022.Cafm001001.ProgrammeMode5 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + ApldId  : String
    }
    ISO20022.Cafm001001.ProgrammeMode5 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.ProtectedData2 {
        + NcrptdData  : ISO20022.Cafm001001.EncryptedData2
        + EnvlpdData  : ISO20022.Cafm001001.EnvelopedData12
        + CnttTp  : String
    }
    ISO20022.Cafm001001.ProtectedData2 *-- ISO20022.Cafm001001.EncryptedData2
    ISO20022.Cafm001001.ProtectedData2 *-- ISO20022.Cafm001001.EnvelopedData12
    class ISO20022.Cafm001001.ProtectionMethod1Code {
        TEEN = 
        SOFT = 
        SNCL = 
        SELM = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cafm001001.Recipient5Choice {
        + KeyIdr  : ISO20022.Cafm001001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Cafm001001.IssuerAndSerialNumber1
    }
    ISO20022.Cafm001001.Recipient5Choice *-- ISO20022.Cafm001001.KEKIdentifier2
    ISO20022.Cafm001001.Recipient5Choice *-- ISO20022.Cafm001001.IssuerAndSerialNumber1
    class ISO20022.Cafm001001.Recipient7Choice {
        + KeyIdr  : ISO20022.Cafm001001.KEKIdentifier6
        + KEK  : ISO20022.Cafm001001.KEK6
        + KeyTrnsprt  : ISO20022.Cafm001001.KeyTransport6
    }
    ISO20022.Cafm001001.Recipient7Choice *-- ISO20022.Cafm001001.KEKIdentifier6
    ISO20022.Cafm001001.Recipient7Choice *-- ISO20022.Cafm001001.KEK6
    ISO20022.Cafm001001.Recipient7Choice *-- ISO20022.Cafm001001.KeyTransport6
    class ISO20022.Cafm001001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Cafm001001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Cafm001001.RiskAssessment1Code {
        DONT = 
        APPU = 
        APPH = 
        APPC = 
    }
    class ISO20022.Cafm001001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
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
    ISO20022.Cafm001001.SettlementService6 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.Software1 {
        + Vrsn  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cafm001001.SoftwareType1Code {
        OTHN = 
        OTHP = 
        APSW = 
        MFSW = 
        MFFW = 
    }
    class ISO20022.Cafm001001.StorageLocation1Code {
        TPWL = 
        OTHP = 
        OTHN = 
        ONFL = 
        ISWL = 
        DVCE = 
        CAWL = 
    }
    class ISO20022.Cafm001001.SupplementaryData1 {
        + Envlp  : ISO20022.Cafm001001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Cafm001001.SupplementaryData1 *-- ISO20022.Cafm001001.SupplementaryDataEnvelope1
    class ISO20022.Cafm001001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Cafm001001.Terminal7 {
        + CertfctnId  : String
        + Sftwr  : global::System.Collections.Generic.List~ISO20022.Cafm001001.Software1~
        + SrlNb  : String
        + OnBrd  : String
        + OffPrmiss  : String
        + Outdr  : String
        + GeogcLctn  : String
        + IntgtnTp  : String
        + TempScrStorg  : String
        + CrdhldrVrfctnCpblty  : global::System.Collections.Generic.List~ISO20022.Cafm001001.CardholderVerificationCapabilities1~
        + MsgCpblty  : global::System.Collections.Generic.List~ISO20022.Cafm001001.DisplayCapabilities6~
        + OnLineCpblty  : String
        + CardCaptrCpbl  : String
        + MxScrptLngth  : Decimal
        + ApprvlCdLngth  : Decimal
        + OthrPINNtrySctyChrtc  : String
        + PINNtrySctyChrtc  : String
        + PINLngthCpblty  : Decimal
        + WrtgCpblty  : global::System.Collections.Generic.List~ISO20022.Cafm001001.CardWritingCapabilities1~
        + RdngCpblty  : global::System.Collections.Generic.List~ISO20022.Cafm001001.CardReadingCapabilities1~
        + OthrTp  : String
        + Tp  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
        + Id  : String
    }
    ISO20022.Cafm001001.Terminal7 *-- ISO20022.Cafm001001.Software1
    ISO20022.Cafm001001.Terminal7 *-- ISO20022.Cafm001001.CardholderVerificationCapabilities1
    ISO20022.Cafm001001.Terminal7 *-- ISO20022.Cafm001001.DisplayCapabilities6
    ISO20022.Cafm001001.Terminal7 *-- ISO20022.Cafm001001.CardWritingCapabilities1
    ISO20022.Cafm001001.Terminal7 *-- ISO20022.Cafm001001.CardReadingCapabilities1
    ISO20022.Cafm001001.Terminal7 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.TerminalIntegrationCategory1Code {
        SSLE = 
        MSLE = 
        MPOI = 
    }
    class ISO20022.Cafm001001.TerminalType1Code {
        POST = 
        OTHP = 
        OTHN = 
        MPOS = 
        ATMT = 
    }
    class ISO20022.Cafm001001.Token2 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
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
    ISO20022.Cafm001001.Token2 *-- ISO20022.Cafm001001.AdditionalData1
    class ISO20022.Cafm001001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cafm001001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
    }
    class ISO20022.Cafm001001.UserInterface1Code {
        MRCP = 
        MDSP = 
        CRCP = 
        CDSP = 
    }
    class ISO20022.Cafm001001.Wallet3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafm001001.AdditionalData1~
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
        + Prvdr  : ISO20022.Cafm001001.PartyIdentification285
    }
    ISO20022.Cafm001001.Wallet3 *-- ISO20022.Cafm001001.AdditionalData1
    ISO20022.Cafm001001.Wallet3 *-- ISO20022.Cafm001001.PartyIdentification285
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

## Value ISO20022.Cafm001001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Cafm001001.AdditionalFee3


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

## Value ISO20022.Cafm001001.Address2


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

## Enum ISO20022.Cafm001001.Algorithm13Code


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

## Enum ISO20022.Cafm001001.Algorithm20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cafm001001.Algorithm23Code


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

## Enum ISO20022.Cafm001001.Algorithm5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cafm001001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Cafm001001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Cafm001001.AlgorithmIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cafm001001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cafm001001.AlgorithmIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.AlgorithmIdentification27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cafm001001.Parameter13||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cafm001001.AlgorithmIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cafm001001.Parameter14||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Cafm001001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Cafm001001.Authority1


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

## Value ISO20022.Cafm001001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15}"""))|

---

## Enum ISO20022.Cafm001001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Cafm001001.CardData15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|PrtflIdr|String||XmlElement()||
|+|PdctSubTp|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|PANAcctRg|String||XmlElement()||
|+|PANRefIdr|String||XmlElement()||
|+|PmtAcctRef|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PrtctdPAN|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""),validPattern("""PANAcctRg""",PANAcctRg,"""[0-9]{1,19}"""),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3}"""),validPattern("""PAN""",PAN,"""[0-9]{1,19}"""))|

---

## Enum ISO20022.Cafm001001.CardDataReading10Code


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

## Enum ISO20022.Cafm001001.CardDataReading9Code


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

## Enum ISO20022.Cafm001001.CardDataWriting1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MSIP|Int32||XmlEnum("""MSIP""")||
||ICCY|Int32||XmlEnum("""ICCY""")||
||MGST|Int32||XmlEnum("""MGST""")||
||ICPY|Int32||XmlEnum("""ICPY""")||

---

## Value ISO20022.Cafm001001.CardReadingCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCpblty|String||XmlElement()||
|+|Cpblty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.CardWritingCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCpblty|String||XmlElement()||
|+|Cpblty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.Cardholder22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cafm001001.LocalData13||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|HghVal|String||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|CtctInf|ISO20022.Cafm001001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cafm001001.Address2||XmlElement()||
|+|Id|global::System.Collections.Generic.List<ISO20022.Cafm001001.Credentials3>||XmlElement()||
|+|Nm|ISO20022.Cafm001001.CardholderName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(CtctInf),validElement(Adr),validList("""Id""",Id),validElement(Id),validElement(Nm))|

---

## Value ISO20022.Cafm001001.CardholderName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.CardholderName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.CardholderVerificationCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCpblty|String||XmlElement()||
|+|Cpblty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cafm001001.CardholderVerificationCapability5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NOOP|Int32||XmlEnum("""NOOP""")||
||NOPN|Int32||XmlEnum("""NOPN""")||
||PKIS|Int32||XmlEnum("""PKIS""")||
||VORN|Int32||XmlEnum("""VORN""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NPIN|Int32||XmlEnum("""NPIN""")||
||NBIO|Int32||XmlEnum("""NBIO""")||
||FEPN|Int32||XmlEnum("""FEPN""")||
||FCPN|Int32||XmlEnum("""FCPN""")||
||FDSG|Int32||XmlEnum("""FDSG""")||
||FBIO|Int32||XmlEnum("""FBIO""")||
||FBIG|Int32||XmlEnum("""FBIG""")||
||NOVF|Int32||XmlEnum("""NOVF""")||
||APKI|Int32||XmlEnum("""APKI""")||

---

## Value ISO20022.Cafm001001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Cafm001001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Cafm001001.ContactPersonal1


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

## Value ISO20022.Cafm001001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Cafm001001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8}"""),validElement(MACData))|

---

## Enum ISO20022.Cafm001001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Cafm001001.ContentType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFSE|Int32||XmlEnum("""IFSE""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Enum ISO20022.Cafm001001.CorporateTaxType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CORP|Int32||XmlEnum("""CORP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMBS|Int32||XmlEnum("""SMBS""")||

---

## Value ISO20022.Cafm001001.CorrectionIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Ind|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.Credentials3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|ISO20022.Cafm001001.Authority1||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|Val|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Assgnr))|

---

## Enum ISO20022.Cafm001001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Cafm001001.CustomerDevice5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|Prvdr|String||XmlElement()||
|+|OprgSysBld|String||XmlElement()||
|+|OprgSysVrsn|String||XmlElement()||
|+|OthrOprgSysTp|String||XmlElement()||
|+|OprgSysTp|String||XmlElement()||
|+|OprgSysId|String||XmlElement()||
|+|DvcId|global::System.Collections.Generic.List<ISO20022.Cafm001001.DeviceIdentification1>||XmlElement()||
|+|DvcNmNrmlzd|String||XmlElement()||
|+|DvcNm|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|IPAdr|String||XmlElement()||
|+|LctnCtryCd|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|Lang|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|ManfctrMdlId|String||XmlElement()||
|+|Manfctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""DvcId""",DvcId),validElement(DvcId),validPattern("""LctnCtryCd""",LctnCtryCd,"""[0-9]{3,3}"""),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3}(\.[\d]{1,8})?/(\+\|-)?[\d]{1,3}(\.[\d]{1,8})?"""),validPattern("""Phne""",Phne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""Lang""",Lang,"""[a-z]{2,2}"""))|

---

## Enum ISO20022.Cafm001001.CustomerDeviceType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNKW|Int32||XmlEnum("""UNKW""")||
||STIC|Int32||XmlEnum("""STIC""")||
||KFOB|Int32||XmlEnum("""KFOB""")||
||JEWL|Int32||XmlEnum("""JEWL""")||
||GAMB|Int32||XmlEnum("""GAMB""")||
||WATC|Int32||XmlEnum("""WATC""")||
||WRBL|Int32||XmlEnum("""WRBL""")||
||VHCL|Int32||XmlEnum("""VHCL""")||
||EMBD|Int32||XmlEnum("""EMBD""")||
||SECR|Int32||XmlEnum("""SECR""")||
||NSCR|Int32||XmlEnum("""NSCR""")||
||TBLT|Int32||XmlEnum("""TBLT""")||
||PECR|Int32||XmlEnum("""PECR""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MOBL|Int32||XmlEnum("""MOBL""")||

---

## Value ISO20022.Cafm001001.DataRecord1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Binry|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Txt""",Txt),validRequired("""Binry""",Binry),validChoice(Txt,Binry))|

---

## Value ISO20022.Cafm001001.DeviceIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cafm001001.DeviceIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SENU|Int32||XmlEnum("""SENU""")||
||SEID|Int32||XmlEnum("""SEID""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||IMEI|Int32||XmlEnum("""IMEI""")||

---

## Value ISO20022.Cafm001001.DisplayCapabilities6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LineWidth|Decimal||XmlElement()||
|+|NbOfLines|Decimal||XmlElement()||
|+|AvlblFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Dstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Cafm001001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FileActnInitn|ISO20022.Cafm001001.FileActionInitiationV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FileActnInitn))|

---

## Value ISO20022.Cafm001001.EncryptedContent8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdDataElmt|global::System.Collections.Generic.List<ISO20022.Cafm001001.EncryptedDataElement2>||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Cafm001001.AlgorithmIdentification25||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdDataElmt""",NcrptdDataElmt),validList("""NcrptdDataElmt""",NcrptdDataElmt),validElement(NcrptdDataElmt),validElement(CnttNcrptnAlgo))|

---

## Value ISO20022.Cafm001001.EncryptedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdElmt|global::System.Collections.Generic.List<ISO20022.Cafm001001.EncryptedDataElement2>||XmlElement()||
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

## Value ISO20022.Cafm001001.EncryptedData2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinry|String||XmlElement()||
|+|Binry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinry""",HexBinry,"""([0-9A-F][0-9A-F]){1,9999}"""),validChoice(HexBinry,Binry))|

---

## Value ISO20022.Cafm001001.EncryptedDataElement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClearTxtFrmt|String||XmlElement()||
|+|ClearTxtFrmt|String||XmlElement()||
|+|Data|ISO20022.Cafm001001.EncryptedData2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Data))|

---

## Enum ISO20022.Cafm001001.EncryptedDataFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||HEXF|Int32||XmlEnum("""HEXF""")||
||EBCD|Int32||XmlEnum("""EBCD""")||
||BINF|Int32||XmlEnum("""BINF""")||
||ASCI|Int32||XmlEnum("""ASCI""")||

---

## Enum ISO20022.Cafm001001.EncryptionFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBCE|Int32||XmlEnum("""CBCE""")||
||CTCE|Int32||XmlEnum("""CTCE""")||
||TR31|Int32||XmlEnum("""TR31""")||
||TR34|Int32||XmlEnum("""TR34""")||

---

## Value ISO20022.Cafm001001.EnvelopedData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Cafm001001.EncryptedContent8||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Cafm001001.Recipient7Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Entity ISO20022.Cafm001001.FileActionInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cafm001001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cafm001001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cafm001001.ProtectedData2>||XmlElement()||
|#|RspnCd|String||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData2>||XmlElement()||
|#|Rcncltn|ISO20022.Cafm001001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cafm001001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cafm001001.Jurisdiction2||XmlElement()||
|#|Crdhldr|ISO20022.Cafm001001.Cardholder22||XmlElement()||
|#|Wllt|ISO20022.Cafm001001.Wallet3||XmlElement()||
|#|CstmrDvc|ISO20022.Cafm001001.CustomerDevice5||XmlElement()||
|#|Tkn|ISO20022.Cafm001001.Token2||XmlElement()||
|#|Pyee|ISO20022.Cafm001001.PartyIdentification287||XmlElement()||
|#|Pyer|ISO20022.Cafm001001.PartyIdentification287||XmlElement()||
|#|POICmpnt|global::System.Collections.Generic.List<ISO20022.Cafm001001.PointOfInteractionComponent16>||XmlElement()||
|#|Termnl|ISO20022.Cafm001001.Terminal7||XmlElement()||
|#|Accptr|ISO20022.Cafm001001.PartyIdentification284||XmlElement()||
|#|Crrctn|ISO20022.Cafm001001.CorrectionIdentification1||XmlElement()||
|#|FileSctyCd|String||XmlElement()||
|#|ActnDt|DateTime||XmlElement()||
|#|DataRcrd|ISO20022.Cafm001001.DataRecord1Choice||XmlElement()||
|#|Frmt|String||XmlElement()||
|#|FileNm|String||XmlElement()||
|#|LifeCyclId|String||XmlElement()||
|#|RtrvlRefNb|String||XmlElement()||
|#|TrnsmssnDtTm|DateTime||XmlElement()||
|#|SysTracAudtNb|String||XmlElement()||
|#|Prgrmm|ISO20022.Cafm001001.ProgrammeMode5||XmlElement()||
|#|Dstn|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Card|ISO20022.Cafm001001.CardData15||XmlElement()||
|#|Sndr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cafm001001.PartyIdentification286||XmlElement()||
|#|Conttn|String||XmlElement()||
|#|TxDesc|String||XmlElement()||
|#|OthrFileActnTp|String||XmlElement()||
|#|FileActnTp|String||XmlElement()||
|#|FileActnScp|String||XmlElement()||
|#|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|Hdr|ISO20022.Cafm001001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(Crdhldr),validElement(Wllt),validElement(CstmrDvc),validElement(Tkn),validElement(Pyee),validElement(Pyer),validList("""POICmpnt""",POICmpnt),validElement(POICmpnt),validElement(Termnl),validElement(Accptr),validElement(Crrctn),validElement(DataRcrd),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validElement(Hdr))|

---

## Enum ISO20022.Cafm001001.FileActionScope1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RECD|Int32||XmlEnum("""RECD""")||
||FILE|Int32||XmlEnum("""FILE""")||

---

## Enum ISO20022.Cafm001001.FileActionType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPDT|Int32||XmlEnum("""UPDT""")||
||REQU|Int32||XmlEnum("""REQU""")||
||REPL|Int32||XmlEnum("""REPL""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ENQR|Int32||XmlEnum("""ENQR""")||
||DLSP|Int32||XmlEnum("""DLSP""")||
||DELT|Int32||XmlEnum("""DELT""")||
||BRPT|Int32||XmlEnum("""BRPT""")||
||ADDD|Int32||XmlEnum("""ADDD""")||

---

## Value ISO20022.Cafm001001.FinancialInstitution8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cafm001001.LocalData10||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|URL|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|Adr|ISO20022.Cafm001001.Address2||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validElement(Adr))|

---

## Enum ISO20022.Cafm001001.Frequency12Code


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

## Value ISO20022.Cafm001001.GenericIdentification183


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

## Value ISO20022.Cafm001001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Cafm001001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Cafm001001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Cafm001001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Cafm001001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Cafm001001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Cafm001001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Cafm001001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.KEK6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cafm001001.AlgorithmIdentification28||XmlElement()||
|+|KEKId|ISO20022.Cafm001001.KEKIdentifier6||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Cafm001001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.KEKIdentifier6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.KeyTransport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cafm001001.AlgorithmIdentification27||XmlElement()||
|+|RcptId|ISO20022.Cafm001001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Value ISO20022.Cafm001001.LocalAddress1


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

## Value ISO20022.Cafm001001.LocalData10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|Adr|ISO20022.Cafm001001.LocalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafm001001.LocalData11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cafm001001.LocalAddress1||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafm001001.LocalData13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|Adr|ISO20022.Cafm001001.LocalAddress1||XmlElement()||
|+|Nm|ISO20022.Cafm001001.CardholderName2||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validElement(Nm),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafm001001.LocalData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafm001001.LocalData15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|Adr|ISO20022.Cafm001001.LocalAddress1||XmlElement()||
|+|Nm|ISO20022.Cafm001001.CardholderName2||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validElement(Nm),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafm001001.MACData1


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

## Enum ISO20022.Cafm001001.OnLineCapability2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOTH|Int32||XmlEnum("""BOTH""")||
||ONLN|Int32||XmlEnum("""ONLN""")||
||OFLN|Int32||XmlEnum("""OFLN""")||

---

## Enum ISO20022.Cafm001001.OutputFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Enum ISO20022.Cafm001001.OutputFormat5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SVGF|Int32||XmlEnum("""SVGF""")||
||PNGF|Int32||XmlEnum("""PNGF""")||
||PDFF|Int32||XmlEnum("""PDFF""")||
||JPEG|Int32||XmlEnum("""JPEG""")||
||CSVF|Int32||XmlEnum("""CSVF""")||
||EDIF|Int32||XmlEnum("""EDIF""")||
||XMLF|Int32||XmlEnum("""XMLF""")||
||JSON|Int32||XmlEnum("""JSON""")||
||PLIN|Int32||XmlEnum("""PLIN""")||
||HTML|Int32||XmlEnum("""HTML""")||
||URLI|Int32||XmlEnum("""URLI""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cafm001001.PINEntrySecurityCharacteristic1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECH|Int32||XmlEnum("""SECH""")||
||SECS|Int32||XmlEnum("""SECS""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cafm001001.POIComponentType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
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

## Value ISO20022.Cafm001001.Parameter13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Cafm001001.AlgorithmIdentification26||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Cafm001001.Parameter14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.PartyIdentification284


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|OwnrEthnctyTpPrvddBy|String||XmlElement()||
|+|OwnrEthnctyTp|String||XmlElement()||
|+|CertfctnTpPrvddBy|String||XmlElement()||
|+|CertfctnTp|String||XmlElement()||
|+|OwnrTpPrvddBy|String||XmlElement()||
|+|OwnrTp|String||XmlElement()||
|+|BizTpPrvddBy|String||XmlElement()||
|+|BizTp|String||XmlElement()||
|+|CorpTaxIdTp|String||XmlElement()||
|+|CorpTaxId|String||XmlElement()||
|+|LclData|ISO20022.Cafm001001.LocalData11||XmlElement()||
|+|TaxRegnId|String||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cafm001001.Address2||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|AddtlId|ISO20022.Cafm001001.AdditionalData1||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(LclData),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validElement(Adr),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cafm001001.PartyIdentification285


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cafm001001.LocalData14>||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cafm001001.PartyIdentification286


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cafm001001.LocalData14||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""),validPattern("""Id""",Id,"""[0-9]{1,11)"""))|

---

## Value ISO20022.Cafm001001.PartyIdentification287


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cafm001001.LocalData15||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|CtryOfBirth|String||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|Ctct|ISO20022.Cafm001001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cafm001001.Address2||XmlElement()||
|+|Nm|ISO20022.Cafm001001.CardholderName3||XmlElement()||
|+|Crdntls|global::System.Collections.Generic.List<ISO20022.Cafm001001.Credentials3>||XmlElement()||
|+|Dsgnt|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|FI|ISO20022.Cafm001001.FinancialInstitution8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,3)"""),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,3)"""),validElement(Ctct),validElement(Adr),validElement(Nm),validList("""Crdntls""",Crdntls),validElement(Crdntls),validPattern("""Dsgnt""",Dsgnt,"""[0-9]{1,2)"""),validElement(FI))|

---

## Enum ISO20022.Cafm001001.PartyType17Code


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

## Enum ISO20022.Cafm001001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cafm001001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Cafm001001.PointOfInteractionComponent16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|PrvdrId|String||XmlElement()||
|+|ItmNb|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.ProgrammeMode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cafm001001.ProtectedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|ISO20022.Cafm001001.EncryptedData2||XmlElement()||
|+|EnvlpdData|ISO20022.Cafm001001.EnvelopedData12||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdData),validElement(EnvlpdData))|

---

## Enum ISO20022.Cafm001001.ProtectionMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEEN|Int32||XmlEnum("""TEEN""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||SNCL|Int32||XmlEnum("""SNCL""")||
||SELM|Int32||XmlEnum("""SELM""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Value ISO20022.Cafm001001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cafm001001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Cafm001001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Cafm001001.Recipient7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cafm001001.KEKIdentifier6||XmlElement()||
|+|KEK|ISO20022.Cafm001001.KEK6||XmlElement()||
|+|KeyTrnsprt|ISO20022.Cafm001001.KeyTransport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Cafm001001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cafm001001.RiskAssessment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DONT|Int32||XmlEnum("""DONT""")||
||APPU|Int32||XmlEnum("""APPU""")||
||APPH|Int32||XmlEnum("""APPH""")||
||APPC|Int32||XmlEnum("""APPC""")||

---

## Value ISO20022.Cafm001001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cafm001001.Software1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cafm001001.SoftwareType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||APSW|Int32||XmlEnum("""APSW""")||
||MFSW|Int32||XmlEnum("""MFSW""")||
||MFFW|Int32||XmlEnum("""MFFW""")||

---

## Enum ISO20022.Cafm001001.StorageLocation1Code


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

## Value ISO20022.Cafm001001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Cafm001001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Cafm001001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafm001001.Terminal7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertfctnId|String||XmlElement()||
|+|Sftwr|global::System.Collections.Generic.List<ISO20022.Cafm001001.Software1>||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|OnBrd|String||XmlElement()||
|+|OffPrmiss|String||XmlElement()||
|+|Outdr|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|IntgtnTp|String||XmlElement()||
|+|TempScrStorg|String||XmlElement()||
|+|CrdhldrVrfctnCpblty|global::System.Collections.Generic.List<ISO20022.Cafm001001.CardholderVerificationCapabilities1>||XmlElement()||
|+|MsgCpblty|global::System.Collections.Generic.List<ISO20022.Cafm001001.DisplayCapabilities6>||XmlElement()||
|+|OnLineCpblty|String||XmlElement()||
|+|CardCaptrCpbl|String||XmlElement()||
|+|MxScrptLngth|Decimal||XmlElement()||
|+|ApprvlCdLngth|Decimal||XmlElement()||
|+|OthrPINNtrySctyChrtc|String||XmlElement()||
|+|PINNtrySctyChrtc|String||XmlElement()||
|+|PINLngthCpblty|Decimal||XmlElement()||
|+|WrtgCpblty|global::System.Collections.Generic.List<ISO20022.Cafm001001.CardWritingCapabilities1>||XmlElement()||
|+|RdngCpblty|global::System.Collections.Generic.List<ISO20022.Cafm001001.CardReadingCapabilities1>||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Sftwr""",Sftwr),validElement(Sftwr),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validList("""CrdhldrVrfctnCpblty""",CrdhldrVrfctnCpblty),validElement(CrdhldrVrfctnCpblty),validList("""MsgCpblty""",MsgCpblty),validElement(MsgCpblty),validList("""WrtgCpblty""",WrtgCpblty),validElement(WrtgCpblty),validList("""RdngCpblty""",RdngCpblty),validElement(RdngCpblty),validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Enum ISO20022.Cafm001001.TerminalIntegrationCategory1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSLE|Int32||XmlEnum("""SSLE""")||
||MSLE|Int32||XmlEnum("""MSLE""")||
||MPOI|Int32||XmlEnum("""MPOI""")||

---

## Enum ISO20022.Cafm001001.TerminalType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POST|Int32||XmlEnum("""POST""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MPOS|Int32||XmlEnum("""MPOS""")||
||ATMT|Int32||XmlEnum("""ATMT""")||

---

## Value ISO20022.Cafm001001.Token2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cafm001001.Traceability10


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

## Enum ISO20022.Cafm001001.TypeOfAmount21Code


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

## Enum ISO20022.Cafm001001.UserInterface1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MRCP|Int32||XmlEnum("""MRCP""")||
||MDSP|Int32||XmlEnum("""MDSP""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||CDSP|Int32||XmlEnum("""CDSP""")||

---

## Value ISO20022.Cafm001001.Wallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafm001001.AdditionalData1>||XmlElement()||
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
|+|Prvdr|ISO20022.Cafm001001.PartyIdentification285||XmlElement()||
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

