# casr.001.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Casr001001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Casr001001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Casr001001.AdditionalData2 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.AdditionalFee3 {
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
    class ISO20022.Casr001001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Casr001001.Algorithm20Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Casr001001.Algorithm23Code {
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
    class ISO20022.Casr001001.Algorithm5Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Casr001001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Casr001001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Casr001001.AlgorithmIdentification25 {
        + Param  : ISO20022.Casr001001.Parameter7
        + Algo  : String
    }
    ISO20022.Casr001001.AlgorithmIdentification25 *-- ISO20022.Casr001001.Parameter7
    class ISO20022.Casr001001.AlgorithmIdentification26 {
        + Param  : String
        + Algo  : String
    }
    class ISO20022.Casr001001.AlgorithmIdentification27 {
        + Param  : ISO20022.Casr001001.Parameter13
        + Algo  : String
    }
    ISO20022.Casr001001.AlgorithmIdentification27 *-- ISO20022.Casr001001.Parameter13
    class ISO20022.Casr001001.AlgorithmIdentification28 {
        + Param  : ISO20022.Casr001001.Parameter14
        + Algo  : String
    }
    ISO20022.Casr001001.AlgorithmIdentification28 *-- ISO20022.Casr001001.Parameter14
    class ISO20022.Casr001001.Amount17 {
        + CdtDbt  : String
        + Ccy  : String
        + Amt  : Decimal
    }
    class ISO20022.Casr001001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Casr001001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Casr001001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Casr001001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Casr001001.RelativeDistinguishedName1~
    }
    ISO20022.Casr001001.CertificateIssuer1 *-- ISO20022.Casr001001.RelativeDistinguishedName1
    class ISO20022.Casr001001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Casr001001.MACData1
    }
    ISO20022.Casr001001.ContentInformationType41 *-- ISO20022.Casr001001.MACData1
    class ISO20022.Casr001001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Casr001001.ContentType3Code {
        IFSE = 
        EVLP = 
    }
    class ISO20022.Casr001001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Casr001001.EncryptedContent8 {
        + NcrptdDataElmt  : global::System.Collections.Generic.List~ISO20022.Casr001001.EncryptedDataElement2~
        + CnttNcrptnAlgo  : ISO20022.Casr001001.AlgorithmIdentification25
        + CnttTp  : String
    }
    ISO20022.Casr001001.EncryptedContent8 *-- ISO20022.Casr001001.EncryptedDataElement2
    ISO20022.Casr001001.EncryptedContent8 *-- ISO20022.Casr001001.AlgorithmIdentification25
    class ISO20022.Casr001001.EncryptedData2 {
        + NcrptdElmt  : global::System.Collections.Generic.List~ISO20022.Casr001001.EncryptedDataElement2~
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
    ISO20022.Casr001001.EncryptedData2 *-- ISO20022.Casr001001.EncryptedDataElement2
    class ISO20022.Casr001001.EncryptedData2Choice {
        + HexBinry  : String
        + Binry  : String
    }
    class ISO20022.Casr001001.EncryptedDataElement2 {
        + OthrClearTxtFrmt  : String
        + ClearTxtFrmt  : String
        + Data  : ISO20022.Casr001001.EncryptedData2Choice
        + Id  : String
    }
    ISO20022.Casr001001.EncryptedDataElement2 *-- ISO20022.Casr001001.EncryptedData2Choice
    class ISO20022.Casr001001.EncryptedDataFormat1Code {
        OTHP = 
        OTHN = 
        HEXF = 
        EBCD = 
        BINF = 
        ASCI = 
    }
    class ISO20022.Casr001001.EncryptionFormat3Code {
        CBCE = 
        CTCE = 
        TR31 = 
        TR34 = 
    }
    class ISO20022.Casr001001.EnvelopedData12 {
        + NcrptdCntt  : ISO20022.Casr001001.EncryptedContent8
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Casr001001.Recipient7Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Casr001001.EnvelopedData12 *-- ISO20022.Casr001001.EncryptedContent8
    ISO20022.Casr001001.EnvelopedData12 *-- ISO20022.Casr001001.Recipient7Choice
    class ISO20022.Casr001001.FinancialInstitution9 {
        + LclData  : ISO20022.Casr001001.LocalData14
        + AcctNb  : String
        + AddtlId  : ISO20022.Casr001001.AdditionalData1
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Casr001001.FinancialInstitution9 *-- ISO20022.Casr001001.LocalData14
    ISO20022.Casr001001.FinancialInstitution9 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Casr001001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Casr001001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
        + RcptPty  : ISO20022.Casr001001.GenericIdentification183
        + InitgPty  : ISO20022.Casr001001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Casr001001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Casr001001.Header71 *-- ISO20022.Casr001001.Traceability10
    ISO20022.Casr001001.Header71 *-- ISO20022.Casr001001.AdditionalData1
    ISO20022.Casr001001.Header71 *-- ISO20022.Casr001001.GenericIdentification183
    ISO20022.Casr001001.Header71 *-- ISO20022.Casr001001.GenericIdentification183
    ISO20022.Casr001001.Header71 *-- ISO20022.Casr001001.BatchManagementInformation1
    class ISO20022.Casr001001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Casr001001.CertificateIssuer1
    }
    ISO20022.Casr001001.IssuerAndSerialNumber1 *-- ISO20022.Casr001001.CertificateIssuer1
    class ISO20022.Casr001001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Casr001001.KEK6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Casr001001.AlgorithmIdentification28
        + KEKId  : ISO20022.Casr001001.KEKIdentifier6
        + Vrsn  : Decimal
    }
    ISO20022.Casr001001.KEK6 *-- ISO20022.Casr001001.AlgorithmIdentification28
    ISO20022.Casr001001.KEK6 *-- ISO20022.Casr001001.KEKIdentifier6
    class ISO20022.Casr001001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Casr001001.KEKIdentifier6 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Casr001001.KeyTransport6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Casr001001.AlgorithmIdentification27
        + RcptId  : ISO20022.Casr001001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Casr001001.KeyTransport6 *-- ISO20022.Casr001001.AlgorithmIdentification27
    ISO20022.Casr001001.KeyTransport6 *-- ISO20022.Casr001001.Recipient5Choice
    class ISO20022.Casr001001.LocalData14 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Casr001001.LocalData14 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.MACData1 {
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
    class ISO20022.Casr001001.Parameter13 {
        + MskGnrtrAlgo  : ISO20022.Casr001001.AlgorithmIdentification26
        + DgstAlgo  : String
    }
    ISO20022.Casr001001.Parameter13 *-- ISO20022.Casr001001.AlgorithmIdentification26
    class ISO20022.Casr001001.Parameter14 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Casr001001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Casr001001.PartyIdentification285 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Casr001001.LocalData14~
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Casr001001.PartyIdentification285 *-- ISO20022.Casr001001.LocalData14
    ISO20022.Casr001001.PartyIdentification285 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.PartyIdentification286 {
        + LclData  : ISO20022.Casr001001.LocalData14
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Casr001001.PartyIdentification286 *-- ISO20022.Casr001001.LocalData14
    ISO20022.Casr001001.PartyIdentification286 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Casr001001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Casr001001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Casr001001.ProgrammeMode5 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
        + ApldId  : String
    }
    ISO20022.Casr001001.ProgrammeMode5 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.ProtectedData2 {
        + NcrptdData  : ISO20022.Casr001001.EncryptedData2
        + EnvlpdData  : ISO20022.Casr001001.EnvelopedData12
        + CnttTp  : String
    }
    ISO20022.Casr001001.ProtectedData2 *-- ISO20022.Casr001001.EncryptedData2
    ISO20022.Casr001001.ProtectedData2 *-- ISO20022.Casr001001.EnvelopedData12
    class ISO20022.Casr001001.Recipient5Choice {
        + KeyIdr  : ISO20022.Casr001001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Casr001001.IssuerAndSerialNumber1
    }
    ISO20022.Casr001001.Recipient5Choice *-- ISO20022.Casr001001.KEKIdentifier2
    ISO20022.Casr001001.Recipient5Choice *-- ISO20022.Casr001001.IssuerAndSerialNumber1
    class ISO20022.Casr001001.Recipient7Choice {
        + KeyIdr  : ISO20022.Casr001001.KEKIdentifier6
        + KEK  : ISO20022.Casr001001.KEK6
        + KeyTrnsprt  : ISO20022.Casr001001.KeyTransport6
    }
    ISO20022.Casr001001.Recipient7Choice *-- ISO20022.Casr001001.KEKIdentifier6
    ISO20022.Casr001001.Recipient7Choice *-- ISO20022.Casr001001.KEK6
    ISO20022.Casr001001.Recipient7Choice *-- ISO20022.Casr001001.KeyTransport6
    class ISO20022.Casr001001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Casr001001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Casr001001.SettlementCategoryTotal2 {
        + PrcgFee  : ISO20022.Casr001001.Amount17
        + IntrchngFee  : ISO20022.Casr001001.Amount17
        + Amt  : ISO20022.Casr001001.Amount17
        + Cnt  : Decimal
    }
    ISO20022.Casr001001.SettlementCategoryTotal2 *-- ISO20022.Casr001001.Amount17
    ISO20022.Casr001001.SettlementCategoryTotal2 *-- ISO20022.Casr001001.Amount17
    ISO20022.Casr001001.SettlementCategoryTotal2 *-- ISO20022.Casr001001.Amount17
    class ISO20022.Casr001001.SettlementCategoryTotal3 {
        + PrcgFeeCdtDbt  : String
        + PrcgFeeCcy  : String
        + PrcgFeeAmt  : Decimal
        + IntrchngFeeCdtDbt  : String
        + IntrchngFeeCcy  : String
        + IntrchngFeeAmt  : Decimal
        + CdtDbt  : String
        + Ccy  : String
        + Amt  : Decimal
        + Cnt  : Decimal
    }
    class ISO20022.Casr001001.SettlementReportType1Code {
        INPO = 
        OTHP = 
        OTHN = 
        FIPO = 
    }
    class ISO20022.Casr001001.SettlementReportingInitiationV03 {
        # SctyTrlr  : ISO20022.Casr001001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Casr001001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Casr001001.ProtectedData2~
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData2~
        # TxDesc  : String
        # Rcncltn  : ISO20022.Casr001001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Casr001001.SettlementService6
        # Jursdctn  : ISO20022.Casr001001.Jurisdiction2
        # FndsTrfAmt  : ISO20022.Casr001001.Amount17
        # TtlSttlmAmt  : ISO20022.Casr001001.SettlementCategoryTotal2
        # OthrSttlmTtls  : ISO20022.Casr001001.SettlementCategoryTotal3
        # IssrSttlmTtls  : ISO20022.Casr001001.SettlementCategoryTotal3
        # AcqrrSttlmTtls  : ISO20022.Casr001001.SettlementCategoryTotal3
        # AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        # MsgRsn  : global::System.Collections.Generic.List~String~
        # OthrSttlmRptTp  : String
        # SttlmRptTp  : String
        # LifeCyclId  : String
        # RtrvlRefNb  : String
        # TrnsmssnDtTm  : DateTime
        # SysTracAudtNb  : String
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Casr001001.ProgrammeMode5~
        # OthrInstn  : ISO20022.Casr001001.PartyIdentification285
        # FI  : ISO20022.Casr001001.FinancialInstitution9
        # Dstn  : ISO20022.Casr001001.PartyIdentification286
        # Rcvr  : ISO20022.Casr001001.PartyIdentification286
        # Sndr  : ISO20022.Casr001001.PartyIdentification286
        # Orgtr  : ISO20022.Casr001001.PartyIdentification286
        # SttlmInstn  : ISO20022.Casr001001.PartyIdentification286
        # Hdr  : ISO20022.Casr001001.Header71
    }
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.ContentInformationType41
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SupplementaryData1
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.ProtectedData2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.AdditionalData2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Reconciliation4
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.AdditionalFee3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementService6
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Jurisdiction2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Amount17
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal2
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.SettlementCategoryTotal3
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- String
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- String
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.ProgrammeMode5
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification285
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.FinancialInstitution9
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.PartyIdentification286
    ISO20022.Casr001001.SettlementReportingInitiationV03 *-- ISO20022.Casr001001.Header71
    class ISO20022.Casr001001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Casr001001.AdditionalData1~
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
    ISO20022.Casr001001.SettlementService6 *-- ISO20022.Casr001001.AdditionalData1
    class ISO20022.Casr001001.SupplementaryData1 {
        + Envlp  : ISO20022.Casr001001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Casr001001.SupplementaryData1 *-- ISO20022.Casr001001.SupplementaryDataEnvelope1
    class ISO20022.Casr001001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Casr001001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Casr001001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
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

## Value ISO20022.Casr001001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Casr001001.AdditionalFee3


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

## Enum ISO20022.Casr001001.Algorithm13Code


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

## Enum ISO20022.Casr001001.Algorithm20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Casr001001.Algorithm23Code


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

## Enum ISO20022.Casr001001.Algorithm5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Casr001001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Casr001001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Casr001001.AlgorithmIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Casr001001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Casr001001.AlgorithmIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.AlgorithmIdentification27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Casr001001.Parameter13||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Casr001001.AlgorithmIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Casr001001.Parameter14||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Casr001001.Amount17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbt|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[0-9]{3,3}"""))|

---

## Enum ISO20022.Casr001001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Casr001001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15}"""))|

---

## Enum ISO20022.Casr001001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Value ISO20022.Casr001001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Casr001001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Casr001001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Casr001001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8}"""),validElement(MACData))|

---

## Enum ISO20022.Casr001001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Casr001001.ContentType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFSE|Int32||XmlEnum("""IFSE""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Enum ISO20022.Casr001001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Type ISO20022.Casr001001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SttlmRptgInitn|ISO20022.Casr001001.SettlementReportingInitiationV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmRptgInitn))|

---

## Value ISO20022.Casr001001.EncryptedContent8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdDataElmt|global::System.Collections.Generic.List<ISO20022.Casr001001.EncryptedDataElement2>||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Casr001001.AlgorithmIdentification25||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdDataElmt""",NcrptdDataElmt),validList("""NcrptdDataElmt""",NcrptdDataElmt),validElement(NcrptdDataElmt),validElement(CnttNcrptnAlgo))|

---

## Value ISO20022.Casr001001.EncryptedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdElmt|global::System.Collections.Generic.List<ISO20022.Casr001001.EncryptedDataElement2>||XmlElement()||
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

## Value ISO20022.Casr001001.EncryptedData2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinry|String||XmlElement()||
|+|Binry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinry""",HexBinry,"""([0-9A-F][0-9A-F]){1,9999}"""),validChoice(HexBinry,Binry))|

---

## Value ISO20022.Casr001001.EncryptedDataElement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClearTxtFrmt|String||XmlElement()||
|+|ClearTxtFrmt|String||XmlElement()||
|+|Data|ISO20022.Casr001001.EncryptedData2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Data))|

---

## Enum ISO20022.Casr001001.EncryptedDataFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||HEXF|Int32||XmlEnum("""HEXF""")||
||EBCD|Int32||XmlEnum("""EBCD""")||
||BINF|Int32||XmlEnum("""BINF""")||
||ASCI|Int32||XmlEnum("""ASCI""")||

---

## Enum ISO20022.Casr001001.EncryptionFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBCE|Int32||XmlEnum("""CBCE""")||
||CTCE|Int32||XmlEnum("""CTCE""")||
||TR31|Int32||XmlEnum("""TR31""")||
||TR34|Int32||XmlEnum("""TR34""")||

---

## Value ISO20022.Casr001001.EnvelopedData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Casr001001.EncryptedContent8||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Casr001001.Recipient7Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Casr001001.FinancialInstitution9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Casr001001.LocalData14||XmlElement()||
|+|AcctNb|String||XmlElement()||
|+|AddtlId|ISO20022.Casr001001.AdditionalData1||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""))|

---

## Value ISO20022.Casr001001.GenericIdentification183


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3}"""))|

---

## Value ISO20022.Casr001001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Casr001001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Casr001001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Casr001001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Casr001001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3}"""))|

---

## Value ISO20022.Casr001001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Casr001001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Casr001001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.KEK6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Casr001001.AlgorithmIdentification28||XmlElement()||
|+|KEKId|ISO20022.Casr001001.KEKIdentifier6||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Casr001001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.KEKIdentifier6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.KeyTransport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Casr001001.AlgorithmIdentification27||XmlElement()||
|+|RcptId|ISO20022.Casr001001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Value ISO20022.Casr001001.LocalData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Lang""",Lang,"""[a-z]{2,3}"""))|

---

## Value ISO20022.Casr001001.MACData1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""InitlstnVctr""",InitlstnVctr,"""([0-9A-F][0-9A-F]){1,32}"""),validPattern("""PddgMtd""",PddgMtd,"""[0-9]{1,2}"""),validPattern("""KeyIndx""",KeyIndx,"""[0-9]{1,5}"""),validPattern("""KeyPrtcn""",KeyPrtcn,"""[0-9]{1,2}"""),validPattern("""KeyLngth""",KeyLngth,"""[0-9]{1,4}"""),validPattern("""Algo""",Algo,"""[0-9]{1,2}"""),validPattern("""DrvdInf""",DrvdInf,"""([0-9A-F][0-9A-F]){1,32}"""),validPattern("""KeySetIdr""",KeySetIdr,"""[0-9]{1,8}"""),validPattern("""Ctrl""",Ctrl,"""([0-9A-F][0-9A-F]){1}"""))|

---

## Value ISO20022.Casr001001.Parameter13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Casr001001.AlgorithmIdentification26||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Casr001001.Parameter14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.PartyIdentification285


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Casr001001.LocalData14>||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""))|

---

## Value ISO20022.Casr001001.PartyIdentification286


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Casr001001.LocalData14||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""),validPattern("""Id""",Id,"""[0-9]{1,11}"""))|

---

## Enum ISO20022.Casr001001.PartyType17Code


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

## Enum ISO20022.Casr001001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Casr001001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Casr001001.ProgrammeMode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Casr001001.ProtectedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|ISO20022.Casr001001.EncryptedData2||XmlElement()||
|+|EnvlpdData|ISO20022.Casr001001.EnvelopedData12||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdData),validElement(EnvlpdData))|

---

## Value ISO20022.Casr001001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Casr001001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Casr001001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Casr001001.Recipient7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Casr001001.KEKIdentifier6||XmlElement()||
|+|KEK|ISO20022.Casr001001.KEK6||XmlElement()||
|+|KeyTrnsprt|ISO20022.Casr001001.KeyTransport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Casr001001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.SettlementCategoryTotal2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgFee|ISO20022.Casr001001.Amount17||XmlElement()||
|+|IntrchngFee|ISO20022.Casr001001.Amount17||XmlElement()||
|+|Amt|ISO20022.Casr001001.Amount17||XmlElement()||
|+|Cnt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrcgFee),validElement(IntrchngFee),validElement(Amt))|

---

## Value ISO20022.Casr001001.SettlementCategoryTotal3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgFeeCdtDbt|String||XmlElement()||
|+|PrcgFeeCcy|String||XmlElement()||
|+|PrcgFeeAmt|Decimal||XmlElement()||
|+|IntrchngFeeCdtDbt|String||XmlElement()||
|+|IntrchngFeeCcy|String||XmlElement()||
|+|IntrchngFeeAmt|Decimal||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Cnt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrcgFeeCcy""",PrcgFeeCcy,"""[0-9]{3,3}"""),validPattern("""IntrchngFeeCcy""",IntrchngFeeCcy,"""[0-9]{3,3}"""),validPattern("""Ccy""",Ccy,"""[0-9]{3,3}"""))|

---

## Enum ISO20022.Casr001001.SettlementReportType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INPO|Int32||XmlEnum("""INPO""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||FIPO|Int32||XmlEnum("""FIPO""")||

---

## Entity ISO20022.Casr001001.SettlementReportingInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Casr001001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Casr001001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Casr001001.ProtectedData2>||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData2>||XmlElement()||
|#|TxDesc|String||XmlElement()||
|#|Rcncltn|ISO20022.Casr001001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Casr001001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Casr001001.Jurisdiction2||XmlElement()||
|#|FndsTrfAmt|ISO20022.Casr001001.Amount17||XmlElement()||
|#|TtlSttlmAmt|ISO20022.Casr001001.SettlementCategoryTotal2||XmlElement()||
|#|OthrSttlmTtls|ISO20022.Casr001001.SettlementCategoryTotal3||XmlElement()||
|#|IssrSttlmTtls|ISO20022.Casr001001.SettlementCategoryTotal3||XmlElement()||
|#|AcqrrSttlmTtls|ISO20022.Casr001001.SettlementCategoryTotal3||XmlElement()||
|#|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|#|OthrSttlmRptTp|String||XmlElement()||
|#|SttlmRptTp|String||XmlElement()||
|#|LifeCyclId|String||XmlElement()||
|#|RtrvlRefNb|String||XmlElement()||
|#|TrnsmssnDtTm|DateTime||XmlElement()||
|#|SysTracAudtNb|String||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Casr001001.ProgrammeMode5>||XmlElement()||
|#|OthrInstn|ISO20022.Casr001001.PartyIdentification285||XmlElement()||
|#|FI|ISO20022.Casr001001.FinancialInstitution9||XmlElement()||
|#|Dstn|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Sndr|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|SttlmInstn|ISO20022.Casr001001.PartyIdentification286||XmlElement()||
|#|Hdr|ISO20022.Casr001001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(FndsTrfAmt),validElement(TtlSttlmAmt),validElement(OthrSttlmTtls),validElement(IssrSttlmTtls),validElement(AcqrrSttlmTtls),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(OthrInstn),validElement(FI),validElement(Dstn),validElement(Rcvr),validElement(Sndr),validElement(Orgtr),validElement(SttlmInstn),validElement(Hdr))|

---

## Value ISO20022.Casr001001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Casr001001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Casr001001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Casr001001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Casr001001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Casr001001.Traceability10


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

## Enum ISO20022.Casr001001.TypeOfAmount21Code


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

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = this|
||Tos|Hiperspace.Edge|||To = this|

