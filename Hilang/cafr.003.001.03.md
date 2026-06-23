# cafr.003.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cafr003001.ActionTaken1Code {
        WARN = 
        RJCT = 
        OTHP = 
        OTHN = 
        ACCP = 
    }
    class ISO20022.Cafr003001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cafr003001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Cafr003001.AdditionalData2 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.AdditionalFee3 {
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
    class ISO20022.Cafr003001.AdditionalInformation30 {
        + Val  : String
        + Lang  : String
        + Tp  : String
        + Frmt  : String
        + Trgt  : global::System.Collections.Generic.List~String~
        + Rcpt  : String
    }
    class ISO20022.Cafr003001.Address2 {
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
    class ISO20022.Cafr003001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Cafr003001.Algorithm20Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cafr003001.Algorithm23Code {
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
    class ISO20022.Cafr003001.Algorithm5Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cafr003001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Cafr003001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Cafr003001.AlgorithmIdentification25 {
        + Param  : ISO20022.Cafr003001.Parameter7
        + Algo  : String
    }
    ISO20022.Cafr003001.AlgorithmIdentification25 *-- ISO20022.Cafr003001.Parameter7
    class ISO20022.Cafr003001.AlgorithmIdentification26 {
        + Param  : String
        + Algo  : String
    }
    class ISO20022.Cafr003001.AlgorithmIdentification27 {
        + Param  : ISO20022.Cafr003001.Parameter13
        + Algo  : String
    }
    ISO20022.Cafr003001.AlgorithmIdentification27 *-- ISO20022.Cafr003001.Parameter13
    class ISO20022.Cafr003001.AlgorithmIdentification28 {
        + Param  : ISO20022.Cafr003001.Parameter14
        + Algo  : String
    }
    ISO20022.Cafr003001.AlgorithmIdentification28 *-- ISO20022.Cafr003001.Parameter14
    class ISO20022.Cafr003001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Cafr003001.Authority1 {
        + Nm  : String
        + CtrySubDvsnMnrNm  : String
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnr  : String
        + CtrySubDvsnMjr  : String
        + Ctry  : String
    }
    class ISO20022.Cafr003001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Cafr003001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Cafr003001.CardData15 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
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
    ISO20022.Cafr003001.CardData15 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.Cardholder22 {
        + LclData  : ISO20022.Cafr003001.LocalData13
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + HghVal  : String
        + DtOfBirth  : DateTime
        + CtctInf  : ISO20022.Cafr003001.ContactPersonal1
        + Adr  : ISO20022.Cafr003001.Address2
        + Id  : global::System.Collections.Generic.List~ISO20022.Cafr003001.Credentials3~
        + Nm  : ISO20022.Cafr003001.CardholderName3
    }
    ISO20022.Cafr003001.Cardholder22 *-- ISO20022.Cafr003001.LocalData13
    ISO20022.Cafr003001.Cardholder22 *-- ISO20022.Cafr003001.AdditionalData1
    ISO20022.Cafr003001.Cardholder22 *-- ISO20022.Cafr003001.ContactPersonal1
    ISO20022.Cafr003001.Cardholder22 *-- ISO20022.Cafr003001.Address2
    ISO20022.Cafr003001.Cardholder22 *-- ISO20022.Cafr003001.Credentials3
    ISO20022.Cafr003001.Cardholder22 *-- ISO20022.Cafr003001.CardholderName3
    class ISO20022.Cafr003001.CardholderName2 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cafr003001.CardholderName3 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cafr003001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Cafr003001.RelativeDistinguishedName1~
    }
    ISO20022.Cafr003001.CertificateIssuer1 *-- ISO20022.Cafr003001.RelativeDistinguishedName1
    class ISO20022.Cafr003001.ContactPersonal1 {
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
    class ISO20022.Cafr003001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Cafr003001.MACData1
    }
    ISO20022.Cafr003001.ContentInformationType41 *-- ISO20022.Cafr003001.MACData1
    class ISO20022.Cafr003001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Cafr003001.ContentType3Code {
        IFSE = 
        EVLP = 
    }
    class ISO20022.Cafr003001.Credentials3 {
        + Assgnr  : ISO20022.Cafr003001.Authority1
        + XpryDt  : String
        + Val  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cafr003001.Credentials3 *-- ISO20022.Cafr003001.Authority1
    class ISO20022.Cafr003001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Cafr003001.EncryptedContent8 {
        + NcrptdDataElmt  : global::System.Collections.Generic.List~ISO20022.Cafr003001.EncryptedDataElement2~
        + CnttNcrptnAlgo  : ISO20022.Cafr003001.AlgorithmIdentification25
        + CnttTp  : String
    }
    ISO20022.Cafr003001.EncryptedContent8 *-- ISO20022.Cafr003001.EncryptedDataElement2
    ISO20022.Cafr003001.EncryptedContent8 *-- ISO20022.Cafr003001.AlgorithmIdentification25
    class ISO20022.Cafr003001.EncryptedData2 {
        + NcrptdElmt  : global::System.Collections.Generic.List~ISO20022.Cafr003001.EncryptedDataElement2~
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
    ISO20022.Cafr003001.EncryptedData2 *-- ISO20022.Cafr003001.EncryptedDataElement2
    class ISO20022.Cafr003001.EncryptedData2Choice {
        + HexBinry  : String
        + Binry  : String
    }
    class ISO20022.Cafr003001.EncryptedDataElement2 {
        + OthrClearTxtFrmt  : String
        + ClearTxtFrmt  : String
        + Data  : ISO20022.Cafr003001.EncryptedData2Choice
        + Id  : String
    }
    ISO20022.Cafr003001.EncryptedDataElement2 *-- ISO20022.Cafr003001.EncryptedData2Choice
    class ISO20022.Cafr003001.EncryptedDataFormat1Code {
        OTHP = 
        OTHN = 
        HEXF = 
        EBCD = 
        BINF = 
        ASCI = 
    }
    class ISO20022.Cafr003001.EncryptionFormat3Code {
        CBCE = 
        CTCE = 
        TR31 = 
        TR34 = 
    }
    class ISO20022.Cafr003001.EnvelopedData12 {
        + NcrptdCntt  : ISO20022.Cafr003001.EncryptedContent8
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Cafr003001.Recipient7Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Cafr003001.EnvelopedData12 *-- ISO20022.Cafr003001.EncryptedContent8
    ISO20022.Cafr003001.EnvelopedData12 *-- ISO20022.Cafr003001.Recipient7Choice
    class ISO20022.Cafr003001.FraudDispositionInitiationV03 {
        # SctyTrlr  : ISO20022.Cafr003001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.ProtectedData2~
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData2~
        # Rcncltn  : ISO20022.Cafr003001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cafr003001.SettlementService6
        # Jursdctn  : ISO20022.Cafr003001.Jurisdiction2
        # Crdhldr  : ISO20022.Cafr003001.Cardholder22
        # Tkn  : ISO20022.Cafr003001.Token2
        # AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalInformation30~
        # Prgrmm  : ISO20022.Cafr003001.ProgrammeMode5
        # Dstn  : ISO20022.Cafr003001.PartyIdentification286
        # Issr  : ISO20022.Cafr003001.PartyIdentification286
        # Rcvr  : ISO20022.Cafr003001.PartyIdentification286
        # FrdTxId  : String
        # Card  : ISO20022.Cafr003001.CardData15
        # Sndr  : ISO20022.Cafr003001.PartyIdentification286
        # Acqrr  : ISO20022.Cafr003001.PartyIdentification286
        # Orgtr  : ISO20022.Cafr003001.PartyIdentification286
        # FrdDspstnSts  : ISO20022.Cafr003001.FraudDispositionStatus2
        # RptdFrd  : ISO20022.Cafr003001.ReportedFraud5
        # Hdr  : ISO20022.Cafr003001.Header71
    }
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.ContentInformationType41
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.SupplementaryData1
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.ProtectedData2
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.AdditionalData2
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.Reconciliation4
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.AdditionalFee3
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.SettlementService6
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.Jurisdiction2
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.Cardholder22
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.Token2
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.AdditionalInformation30
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.ProgrammeMode5
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.PartyIdentification286
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.PartyIdentification286
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.PartyIdentification286
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.CardData15
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.PartyIdentification286
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.PartyIdentification286
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.PartyIdentification286
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.FraudDispositionStatus2
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.ReportedFraud5
    ISO20022.Cafr003001.FraudDispositionInitiationV03 *-- ISO20022.Cafr003001.Header71
    class ISO20022.Cafr003001.FraudDispositionStatus2 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalInformation30~
        + WrngData  : global::System.Collections.Generic.List~String~
        + ErrData  : global::System.Collections.Generic.List~String~
        + OthrActnTaken  : String
        + ActnTaken  : String
    }
    ISO20022.Cafr003001.FraudDispositionStatus2 *-- ISO20022.Cafr003001.AdditionalInformation30
    class ISO20022.Cafr003001.FraudReportingAction1Code {
        UPDT = 
        REOP = 
        OTHP = 
        OTHN = 
        NEWF = 
        CLSE = 
        DUPL = 
    }
    class ISO20022.Cafr003001.FraudType1Code {
        COSN = 
        MUFD = 
        CNPA = 
        CRDS = 
        OTHP = 
        OTHN = 
        MISC = 
        CRDL = 
        CWKA = 
        FRAP = 
        FRAC = 
        CRNT = 
        CWUI = 
        ACTO = 
    }
    class ISO20022.Cafr003001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cafr003001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Cafr003001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + RcptPty  : ISO20022.Cafr003001.GenericIdentification183
        + InitgPty  : ISO20022.Cafr003001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Cafr003001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Cafr003001.Header71 *-- ISO20022.Cafr003001.Traceability10
    ISO20022.Cafr003001.Header71 *-- ISO20022.Cafr003001.AdditionalData1
    ISO20022.Cafr003001.Header71 *-- ISO20022.Cafr003001.GenericIdentification183
    ISO20022.Cafr003001.Header71 *-- ISO20022.Cafr003001.GenericIdentification183
    ISO20022.Cafr003001.Header71 *-- ISO20022.Cafr003001.BatchManagementInformation1
    class ISO20022.Cafr003001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Cafr003001.CertificateIssuer1
    }
    ISO20022.Cafr003001.IssuerAndSerialNumber1 *-- ISO20022.Cafr003001.CertificateIssuer1
    class ISO20022.Cafr003001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Cafr003001.KEK6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cafr003001.AlgorithmIdentification28
        + KEKId  : ISO20022.Cafr003001.KEKIdentifier6
        + Vrsn  : Decimal
    }
    ISO20022.Cafr003001.KEK6 *-- ISO20022.Cafr003001.AlgorithmIdentification28
    ISO20022.Cafr003001.KEK6 *-- ISO20022.Cafr003001.KEKIdentifier6
    class ISO20022.Cafr003001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cafr003001.KEKIdentifier6 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cafr003001.KeyTransport6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cafr003001.AlgorithmIdentification27
        + RcptId  : ISO20022.Cafr003001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Cafr003001.KeyTransport6 *-- ISO20022.Cafr003001.AlgorithmIdentification27
    ISO20022.Cafr003001.KeyTransport6 *-- ISO20022.Cafr003001.Recipient5Choice
    class ISO20022.Cafr003001.LocalAddress1 {
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnrNm  : String
        + TwnNm  : String
        + PstlCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine2  : String
        + AdrLine1  : String
    }
    class ISO20022.Cafr003001.LocalData13 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + Adr  : ISO20022.Cafr003001.LocalAddress1
        + Nm  : ISO20022.Cafr003001.CardholderName2
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafr003001.LocalData13 *-- ISO20022.Cafr003001.AdditionalData1
    ISO20022.Cafr003001.LocalData13 *-- ISO20022.Cafr003001.LocalAddress1
    ISO20022.Cafr003001.LocalData13 *-- ISO20022.Cafr003001.CardholderName2
    class ISO20022.Cafr003001.LocalData14 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cafr003001.LocalData14 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.MACData1 {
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
    class ISO20022.Cafr003001.OutputFormat4Code {
        HTML = 
        URLI = 
        TEXT = 
        SMSI = 
        OTHP = 
        OTHN = 
        MREF = 
        FLNM = 
    }
    class ISO20022.Cafr003001.Parameter13 {
        + MskGnrtrAlgo  : ISO20022.Cafr003001.AlgorithmIdentification26
        + DgstAlgo  : String
    }
    ISO20022.Cafr003001.Parameter13 *-- ISO20022.Cafr003001.AlgorithmIdentification26
    class ISO20022.Cafr003001.Parameter14 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Cafr003001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Cafr003001.PartyIdentification286 {
        + LclData  : ISO20022.Cafr003001.LocalData14
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cafr003001.PartyIdentification286 *-- ISO20022.Cafr003001.LocalData14
    ISO20022.Cafr003001.PartyIdentification286 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cafr003001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Cafr003001.PartyType19Code {
        OTHP = 
        OTHN = 
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cafr003001.PartyType26Code {
        OTHP = 
        OTHN = 
        AGNT = 
        DLIS = 
        CISS = 
        ICCA = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cafr003001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Cafr003001.ProgrammeMode5 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
        + ApldId  : String
    }
    ISO20022.Cafr003001.ProgrammeMode5 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.ProtectedData2 {
        + NcrptdData  : ISO20022.Cafr003001.EncryptedData2
        + EnvlpdData  : ISO20022.Cafr003001.EnvelopedData12
        + CnttTp  : String
    }
    ISO20022.Cafr003001.ProtectedData2 *-- ISO20022.Cafr003001.EncryptedData2
    ISO20022.Cafr003001.ProtectedData2 *-- ISO20022.Cafr003001.EnvelopedData12
    class ISO20022.Cafr003001.ProtectionMethod1Code {
        TEEN = 
        SOFT = 
        SNCL = 
        SELM = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cafr003001.Recipient5Choice {
        + KeyIdr  : ISO20022.Cafr003001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Cafr003001.IssuerAndSerialNumber1
    }
    ISO20022.Cafr003001.Recipient5Choice *-- ISO20022.Cafr003001.KEKIdentifier2
    ISO20022.Cafr003001.Recipient5Choice *-- ISO20022.Cafr003001.IssuerAndSerialNumber1
    class ISO20022.Cafr003001.Recipient7Choice {
        + KeyIdr  : ISO20022.Cafr003001.KEKIdentifier6
        + KEK  : ISO20022.Cafr003001.KEK6
        + KeyTrnsprt  : ISO20022.Cafr003001.KeyTransport6
    }
    ISO20022.Cafr003001.Recipient7Choice *-- ISO20022.Cafr003001.KEKIdentifier6
    ISO20022.Cafr003001.Recipient7Choice *-- ISO20022.Cafr003001.KEK6
    ISO20022.Cafr003001.Recipient7Choice *-- ISO20022.Cafr003001.KeyTransport6
    class ISO20022.Cafr003001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Cafr003001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Cafr003001.ReportedFraud5 {
        + CaseRef  : String
        + SubmitrCaseRef  : String
        + OthrRptgNtty  : String
        + RptgNtty  : String
        + OthrActn  : String
        + Actn  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cafr003001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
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
    ISO20022.Cafr003001.SettlementService6 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.StorageLocation1Code {
        TPWL = 
        OTHP = 
        OTHN = 
        ONFL = 
        ISWL = 
        DVCE = 
        CAWL = 
    }
    class ISO20022.Cafr003001.SupplementaryData1 {
        + Envlp  : ISO20022.Cafr003001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Cafr003001.SupplementaryData1 *-- ISO20022.Cafr003001.SupplementaryDataEnvelope1
    class ISO20022.Cafr003001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Cafr003001.Token2 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cafr003001.AdditionalData1~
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
    ISO20022.Cafr003001.Token2 *-- ISO20022.Cafr003001.AdditionalData1
    class ISO20022.Cafr003001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cafr003001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
    }
    class ISO20022.Cafr003001.UserInterface8Code {
        OTHN = 
        OTHP = 
        LOGF = 
        FILE = 
        DSPU = 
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

## Enum ISO20022.Cafr003001.ActionTaken1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WARN|Int32||XmlEnum("""WARN""")||
||RJCT|Int32||XmlEnum("""RJCT""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Value ISO20022.Cafr003001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Cafr003001.AdditionalFee3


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

## Value ISO20022.Cafr003001.AdditionalInformation30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Lang|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Frmt|String||XmlElement()||
|+|Trgt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Rcpt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,3}"""))|

---

## Value ISO20022.Cafr003001.Address2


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

## Enum ISO20022.Cafr003001.Algorithm13Code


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

## Enum ISO20022.Cafr003001.Algorithm20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cafr003001.Algorithm23Code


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

## Enum ISO20022.Cafr003001.Algorithm5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cafr003001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Cafr003001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Cafr003001.AlgorithmIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cafr003001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cafr003001.AlgorithmIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.AlgorithmIdentification27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cafr003001.Parameter13||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cafr003001.AlgorithmIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cafr003001.Parameter14||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Enum ISO20022.Cafr003001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Cafr003001.Authority1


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

## Value ISO20022.Cafr003001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15}"""))|

---

## Enum ISO20022.Cafr003001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Cafr003001.CardData15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cafr003001.Cardholder22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cafr003001.LocalData13||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|HghVal|String||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|CtctInf|ISO20022.Cafr003001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cafr003001.Address2||XmlElement()||
|+|Id|global::System.Collections.Generic.List<ISO20022.Cafr003001.Credentials3>||XmlElement()||
|+|Nm|ISO20022.Cafr003001.CardholderName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(CtctInf),validElement(Adr),validList("""Id""",Id),validElement(Id),validElement(Nm))|

---

## Value ISO20022.Cafr003001.CardholderName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.CardholderName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Cafr003001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Cafr003001.ContactPersonal1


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

## Value ISO20022.Cafr003001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Cafr003001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8}"""),validElement(MACData))|

---

## Enum ISO20022.Cafr003001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Cafr003001.ContentType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFSE|Int32||XmlEnum("""IFSE""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Value ISO20022.Cafr003001.Credentials3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|ISO20022.Cafr003001.Authority1||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|Val|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Assgnr))|

---

## Enum ISO20022.Cafr003001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Type ISO20022.Cafr003001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FrdDspstnInitn|ISO20022.Cafr003001.FraudDispositionInitiationV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FrdDspstnInitn))|

---

## Value ISO20022.Cafr003001.EncryptedContent8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdDataElmt|global::System.Collections.Generic.List<ISO20022.Cafr003001.EncryptedDataElement2>||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Cafr003001.AlgorithmIdentification25||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdDataElmt""",NcrptdDataElmt),validList("""NcrptdDataElmt""",NcrptdDataElmt),validElement(NcrptdDataElmt),validElement(CnttNcrptnAlgo))|

---

## Value ISO20022.Cafr003001.EncryptedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdElmt|global::System.Collections.Generic.List<ISO20022.Cafr003001.EncryptedDataElement2>||XmlElement()||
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

## Value ISO20022.Cafr003001.EncryptedData2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinry|String||XmlElement()||
|+|Binry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinry""",HexBinry,"""([0-9A-F][0-9A-F]){1,9999}"""),validChoice(HexBinry,Binry))|

---

## Value ISO20022.Cafr003001.EncryptedDataElement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClearTxtFrmt|String||XmlElement()||
|+|ClearTxtFrmt|String||XmlElement()||
|+|Data|ISO20022.Cafr003001.EncryptedData2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Data))|

---

## Enum ISO20022.Cafr003001.EncryptedDataFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||HEXF|Int32||XmlEnum("""HEXF""")||
||EBCD|Int32||XmlEnum("""EBCD""")||
||BINF|Int32||XmlEnum("""BINF""")||
||ASCI|Int32||XmlEnum("""ASCI""")||

---

## Enum ISO20022.Cafr003001.EncryptionFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBCE|Int32||XmlEnum("""CBCE""")||
||CTCE|Int32||XmlEnum("""CTCE""")||
||TR31|Int32||XmlEnum("""TR31""")||
||TR34|Int32||XmlEnum("""TR34""")||

---

## Value ISO20022.Cafr003001.EnvelopedData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Cafr003001.EncryptedContent8||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Cafr003001.Recipient7Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Entity ISO20022.Cafr003001.FraudDispositionInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cafr003001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cafr003001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cafr003001.ProtectedData2>||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData2>||XmlElement()||
|#|Rcncltn|ISO20022.Cafr003001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cafr003001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cafr003001.Jurisdiction2||XmlElement()||
|#|Crdhldr|ISO20022.Cafr003001.Cardholder22||XmlElement()||
|#|Tkn|ISO20022.Cafr003001.Token2||XmlElement()||
|#|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalInformation30>||XmlElement()||
|#|Prgrmm|ISO20022.Cafr003001.ProgrammeMode5||XmlElement()||
|#|Dstn|ISO20022.Cafr003001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cafr003001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cafr003001.PartyIdentification286||XmlElement()||
|#|FrdTxId|String||XmlElement()||
|#|Card|ISO20022.Cafr003001.CardData15||XmlElement()||
|#|Sndr|ISO20022.Cafr003001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cafr003001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cafr003001.PartyIdentification286||XmlElement()||
|#|FrdDspstnSts|ISO20022.Cafr003001.FraudDispositionStatus2||XmlElement()||
|#|RptdFrd|ISO20022.Cafr003001.ReportedFraud5||XmlElement()||
|#|Hdr|ISO20022.Cafr003001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(Crdhldr),validElement(Tkn),validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(FrdDspstnSts),validElement(RptdFrd),validElement(Hdr))|

---

## Value ISO20022.Cafr003001.FraudDispositionStatus2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalInformation30>||XmlElement()||
|+|WrngData|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ErrData|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OthrActnTaken|String||XmlElement()||
|+|ActnTaken|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf))|

---

## Enum ISO20022.Cafr003001.FraudReportingAction1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPDT|Int32||XmlEnum("""UPDT""")||
||REOP|Int32||XmlEnum("""REOP""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NEWF|Int32||XmlEnum("""NEWF""")||
||CLSE|Int32||XmlEnum("""CLSE""")||
||DUPL|Int32||XmlEnum("""DUPL""")||

---

## Enum ISO20022.Cafr003001.FraudType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COSN|Int32||XmlEnum("""COSN""")||
||MUFD|Int32||XmlEnum("""MUFD""")||
||CNPA|Int32||XmlEnum("""CNPA""")||
||CRDS|Int32||XmlEnum("""CRDS""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MISC|Int32||XmlEnum("""MISC""")||
||CRDL|Int32||XmlEnum("""CRDL""")||
||CWKA|Int32||XmlEnum("""CWKA""")||
||FRAP|Int32||XmlEnum("""FRAP""")||
||FRAC|Int32||XmlEnum("""FRAC""")||
||CRNT|Int32||XmlEnum("""CRNT""")||
||CWUI|Int32||XmlEnum("""CWUI""")||
||ACTO|Int32||XmlEnum("""ACTO""")||

---

## Value ISO20022.Cafr003001.GenericIdentification183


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

## Value ISO20022.Cafr003001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Cafr003001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Cafr003001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Cafr003001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Cafr003001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Cafr003001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Cafr003001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Cafr003001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.KEK6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cafr003001.AlgorithmIdentification28||XmlElement()||
|+|KEKId|ISO20022.Cafr003001.KEKIdentifier6||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Cafr003001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.KEKIdentifier6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.KeyTransport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cafr003001.AlgorithmIdentification27||XmlElement()||
|+|RcptId|ISO20022.Cafr003001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Value ISO20022.Cafr003001.LocalAddress1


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

## Value ISO20022.Cafr003001.LocalData13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|Adr|ISO20022.Cafr003001.LocalAddress1||XmlElement()||
|+|Nm|ISO20022.Cafr003001.CardholderName2||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validElement(Nm),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafr003001.LocalData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cafr003001.MACData1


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

## Enum ISO20022.Cafr003001.OutputFormat4Code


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

## Value ISO20022.Cafr003001.Parameter13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Cafr003001.AlgorithmIdentification26||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Cafr003001.Parameter14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.PartyIdentification286


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cafr003001.LocalData14||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""),validPattern("""Id""",Id,"""[0-9]{1,11)"""))|

---

## Enum ISO20022.Cafr003001.PartyType17Code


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

## Enum ISO20022.Cafr003001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cafr003001.PartyType19Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||CISP|Int32||XmlEnum("""CISP""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQP|Int32||XmlEnum("""ACQP""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Enum ISO20022.Cafr003001.PartyType26Code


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

## Enum ISO20022.Cafr003001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Cafr003001.ProgrammeMode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cafr003001.ProtectedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|ISO20022.Cafr003001.EncryptedData2||XmlElement()||
|+|EnvlpdData|ISO20022.Cafr003001.EnvelopedData12||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdData),validElement(EnvlpdData))|

---

## Enum ISO20022.Cafr003001.ProtectionMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEEN|Int32||XmlEnum("""TEEN""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||SNCL|Int32||XmlEnum("""SNCL""")||
||SELM|Int32||XmlEnum("""SELM""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Value ISO20022.Cafr003001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cafr003001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Cafr003001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Cafr003001.Recipient7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cafr003001.KEKIdentifier6||XmlElement()||
|+|KEK|ISO20022.Cafr003001.KEK6||XmlElement()||
|+|KeyTrnsprt|ISO20022.Cafr003001.KeyTransport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Cafr003001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.ReportedFraud5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CaseRef|String||XmlElement()||
|+|SubmitrCaseRef|String||XmlElement()||
|+|OthrRptgNtty|String||XmlElement()||
|+|RptgNtty|String||XmlElement()||
|+|OthrActn|String||XmlElement()||
|+|Actn|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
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

## Enum ISO20022.Cafr003001.StorageLocation1Code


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

## Value ISO20022.Cafr003001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Cafr003001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Cafr003001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cafr003001.Token2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cafr003001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cafr003001.Traceability10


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

## Enum ISO20022.Cafr003001.TypeOfAmount21Code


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

## Enum ISO20022.Cafr003001.UserInterface8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||LOGF|Int32||XmlEnum("""LOGF""")||
||FILE|Int32||XmlEnum("""FILE""")||
||DSPU|Int32||XmlEnum("""DSPU""")||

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

