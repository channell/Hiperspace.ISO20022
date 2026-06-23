# catm.005.001.11
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Catm005001.AcceptorConfigurationContent14 {
        + TermnlPackg  : global::System.Collections.Generic.List~ISO20022.Catm005001.TerminalPackageType5~
        + SaleToPOIParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.SaleToPOIProtocolParameter3~
        + SctyParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.SecurityParameters16~
        + HstComParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.HostCommunicationParameter7~
        + ApplParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.ApplicationParameters13~
        + TermnlParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.PaymentTerminalParameters8~
        + MrchntParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.MerchantConfigurationParameters6~
        + SvcPrvdrParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.ServiceProviderParameters4~
        + AcqrrPrtcolParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.AcquirerProtocolParameters17~
        + TMSPrtcolParams  : global::System.Collections.Generic.List~ISO20022.Catm005001.TMSProtocolParameters7~
        + RplcCfgtn  : String
    }
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.TerminalPackageType5
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.SaleToPOIProtocolParameter3
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.SecurityParameters16
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.HostCommunicationParameter7
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.ApplicationParameters13
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.PaymentTerminalParameters8
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.MerchantConfigurationParameters6
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.ServiceProviderParameters4
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.AcquirerProtocolParameters17
    ISO20022.Catm005001.AcceptorConfigurationContent14 *-- ISO20022.Catm005001.TMSProtocolParameters7
    class ISO20022.Catm005001.AcceptorConfigurationDataSet6 {
        + Cntt  : ISO20022.Catm005001.AcceptorConfigurationContent14
        + CfgtnScp  : String
        + POIId  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericIdentification176~
        + LastSeq  : String
        + SeqCntr  : String
        + Id  : ISO20022.Catm005001.DataSetIdentification11
    }
    ISO20022.Catm005001.AcceptorConfigurationDataSet6 *-- ISO20022.Catm005001.AcceptorConfigurationContent14
    ISO20022.Catm005001.AcceptorConfigurationDataSet6 *-- ISO20022.Catm005001.GenericIdentification176
    ISO20022.Catm005001.AcceptorConfigurationDataSet6 *-- ISO20022.Catm005001.DataSetIdentification11
    class ISO20022.Catm005001.AccountIdentification4Choice {
        + Othr  : ISO20022.Catm005001.GenericAccountIdentification1
        + IBAN  : String
    }
    ISO20022.Catm005001.AccountIdentification4Choice *-- ISO20022.Catm005001.GenericAccountIdentification1
    class ISO20022.Catm005001.AccountSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Catm005001.Acquirer10 {
        + ParamsVrsn  : String
        + Id  : ISO20022.Catm005001.GenericIdentification177
    }
    ISO20022.Catm005001.Acquirer10 *-- ISO20022.Catm005001.GenericIdentification177
    class ISO20022.Catm005001.AcquirerHostConfiguration10 {
        + XtrnlyTpSpprtd  : global::System.Collections.Generic.List~String~
        + PrtcolVrsn  : String
        + MsgToSnd  : global::System.Collections.Generic.List~String~
        + HstId  : String
    }
    class ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2 {
        + CxlXchg  : String
        + CmpltnXchg  : ISO20022.Catm005001.ExchangeConfiguration10
        + BtchTrf  : ISO20022.Catm005001.ExchangeConfiguration9
        + FinCaptr  : String
    }
    ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2 *-- ISO20022.Catm005001.ExchangeConfiguration10
    ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2 *-- ISO20022.Catm005001.ExchangeConfiguration9
    class ISO20022.Catm005001.AcquirerProtocolParameters17 {
        + MndtrySctyTrlr  : String
        + PrvtCardData  : String
        + PrtctCardData  : String
        + MsgItm  : global::System.Collections.Generic.List~ISO20022.Catm005001.MessageItemCondition2~
        + BtchDgtlSgntr  : String
        + FileTrfBtch  : String
        + BtchTrfCntt  : global::System.Collections.Generic.List~String~
        + NtfyOffLineCxl  : String
        + CardDataVrfctn  : String
        + RcncltnErr  : String
        + AmtQlfrForRsvatn  : global::System.Collections.Generic.List~String~
        + CmpltnAdvcMndtd  : String
        + SpltTtlCrit  : global::System.Collections.Generic.List~String~
        + SpltTtls  : String
        + TtlsPerCcy  : String
        + RcncltnByAcqrr  : String
        + RcncltnXchg  : ISO20022.Catm005001.ExchangeConfiguration9
        + OffLineTx  : ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2
        + OnLineTx  : ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2
        + Hst  : global::System.Collections.Generic.List~ISO20022.Catm005001.AcquirerHostConfiguration10~
        + ApplId  : global::System.Collections.Generic.List~String~
        + Vrsn  : String
        + AcqrrId  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericIdentification176~
        + ActnTp  : String
    }
    ISO20022.Catm005001.AcquirerProtocolParameters17 *-- ISO20022.Catm005001.MessageItemCondition2
    ISO20022.Catm005001.AcquirerProtocolParameters17 *-- ISO20022.Catm005001.ExchangeConfiguration9
    ISO20022.Catm005001.AcquirerProtocolParameters17 *-- ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2
    ISO20022.Catm005001.AcquirerProtocolParameters17 *-- ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2
    ISO20022.Catm005001.AcquirerProtocolParameters17 *-- ISO20022.Catm005001.AcquirerHostConfiguration10
    ISO20022.Catm005001.AcquirerProtocolParameters17 *-- ISO20022.Catm005001.GenericIdentification176
    class ISO20022.Catm005001.ActionMessage11 {
        + MinDispTm  : Decimal
        + RspnReqrdFlg  : String
        + OutptBrcd  : ISO20022.Catm005001.OutputBarcode2
        + MsgCnttSgntr  : ISO20022.Catm005001.ContentInformationType38
        + MsgCntt  : String
        + Frmt  : String
        + InfQlfr  : String
        + MsgDstn  : String
    }
    ISO20022.Catm005001.ActionMessage11 *-- ISO20022.Catm005001.OutputBarcode2
    ISO20022.Catm005001.ActionMessage11 *-- ISO20022.Catm005001.ContentInformationType38
    class ISO20022.Catm005001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Catm005001.AddressType3Choice {
        + Prtry  : ISO20022.Catm005001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Catm005001.AddressType3Choice *-- ISO20022.Catm005001.GenericIdentification30
    class ISO20022.Catm005001.AddressVerification1 {
        + PstlCdDgts  : String
        + AdrDgts  : String
    }
    class ISO20022.Catm005001.Algorithm26Code {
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
    class ISO20022.Catm005001.Algorithm27Code {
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
    class ISO20022.Catm005001.Algorithm28Code {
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
    class ISO20022.Catm005001.Algorithm29Code {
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
    class ISO20022.Catm005001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Catm005001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Catm005001.AlgorithmIdentification31 {
        + Param  : ISO20022.Catm005001.Parameter7
        + Algo  : String
    }
    ISO20022.Catm005001.AlgorithmIdentification31 *-- ISO20022.Catm005001.Parameter7
    class ISO20022.Catm005001.AlgorithmIdentification32 {
        + Param  : ISO20022.Catm005001.Parameter12
        + Algo  : String
    }
    ISO20022.Catm005001.AlgorithmIdentification32 *-- ISO20022.Catm005001.Parameter12
    class ISO20022.Catm005001.AlgorithmIdentification33 {
        + Param  : ISO20022.Catm005001.Parameter16
        + Algo  : String
    }
    ISO20022.Catm005001.AlgorithmIdentification33 *-- ISO20022.Catm005001.Parameter16
    class ISO20022.Catm005001.AlgorithmIdentification34 {
        + Param  : ISO20022.Catm005001.Parameter18
        + Algo  : String
    }
    ISO20022.Catm005001.AlgorithmIdentification34 *-- ISO20022.Catm005001.Parameter18
    class ISO20022.Catm005001.AlgorithmIdentification35 {
        + Param  : ISO20022.Catm005001.Parameter17
        + Algo  : String
    }
    ISO20022.Catm005001.AlgorithmIdentification35 *-- ISO20022.Catm005001.Parameter17
    class ISO20022.Catm005001.AlgorithmIdentification36 {
        + Algo  : String
    }
    class ISO20022.Catm005001.AmountUnit1Code {
        POIN = 
        MONE = 
    }
    class ISO20022.Catm005001.ApplicationParameters13 {
        + NcrptdParams  : ISO20022.Catm005001.ContentInformationType40
        + Params  : global::System.Collections.Generic.List~String~
        + OffsetEnd  : Decimal
        + OffsetStart  : Decimal
        + ParamsLngth  : Decimal
        + ParamFrmtIdr  : String
        + Vrsn  : String
        + ApplId  : String
        + ActnTp  : String
    }
    ISO20022.Catm005001.ApplicationParameters13 *-- ISO20022.Catm005001.ContentInformationType40
    class ISO20022.Catm005001.AttendanceContext1Code {
        UATT = 
        SATT = 
        ATTD = 
    }
    class ISO20022.Catm005001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Catm005001.AuthenticatedData10 {
        + MAC  : String
        + NcpsltdCntt  : ISO20022.Catm005001.EncapsulatedContent3
        + MACAlgo  : ISO20022.Catm005001.AlgorithmIdentification31
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catm005001.Recipient15Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.AuthenticatedData10 *-- ISO20022.Catm005001.EncapsulatedContent3
    ISO20022.Catm005001.AuthenticatedData10 *-- ISO20022.Catm005001.AlgorithmIdentification31
    ISO20022.Catm005001.AuthenticatedData10 *-- ISO20022.Catm005001.Recipient15Choice
    class ISO20022.Catm005001.AuthenticationEntity2Code {
        TRML = 
        ISSR = 
        ACQR = 
        MERC = 
        AGNT = 
        ICCD = 
    }
    class ISO20022.Catm005001.AuthenticationMethod6Code {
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
    class ISO20022.Catm005001.AuthenticationMethod8Code {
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
    class ISO20022.Catm005001.AuthenticationResult1Code {
        UCRP = 
        CRPT = 
        AUTH = 
        CARD = 
        MRCH = 
        DENY = 
    }
    class ISO20022.Catm005001.BarcodeType1Code {
        UPCA = 
        P417 = 
        EAN8 = 
        EA13 = 
        C039 = 
        C025 = 
        C128 = 
        COQR = 
    }
    class ISO20022.Catm005001.BatchTransactionType1Code {
        DCLN = 
        FAIL = 
        CNCL = 
        DTCT = 
    }
    class ISO20022.Catm005001.BusinessArea2Code {
        TOPT = 
        EOPT = 
        TKNF = 
        PPAY = 
        AIBD = 
    }
    class ISO20022.Catm005001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Catm005001.CAPEEncodingMode1Code {
        JSON = 
        XMLE = 
    }
    class ISO20022.Catm005001.CAPEExchangeMode1Code {
        MSGE = 
        APIE = 
    }
    class ISO20022.Catm005001.CancellationProcess2Code {
        APPL = 
        REQU = 
        NALW = 
        ADVC = 
    }
    class ISO20022.Catm005001.CardDataReading5Code {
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
    class ISO20022.Catm005001.CardDataReading8Code {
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
    class ISO20022.Catm005001.CardFallback1Code {
        NFLB = 
        SFLB = 
        FFLB = 
    }
    class ISO20022.Catm005001.CardIdentificationType1Code {
        UUID = 
        PRIV = 
        CPAN = 
        PHON = 
        ISO2 = 
        BARC = 
        ACCT = 
    }
    class ISO20022.Catm005001.CardPaymentEnvironment81 {
        + SaleEnvt  : ISO20022.Catm005001.RetailerSaleEnvironment2
        + PrtctdCrdhldrData  : ISO20022.Catm005001.ContentInformationType40
        + Crdhldr  : ISO20022.Catm005001.Cardholder21
        + MrchntTkn  : ISO20022.Catm005001.MerchantToken2
        + PmtTkn  : ISO20022.Catm005001.Token1
        + Wllt  : ISO20022.Catm005001.CustomerDevice3
        + CstmrDvc  : ISO20022.Catm005001.CustomerDevice3
        + LltyAcct  : global::System.Collections.Generic.List~ISO20022.Catm005001.LoyaltyAccount3~
        + StordValAcct  : global::System.Collections.Generic.List~ISO20022.Catm005001.StoredValueAccount2~
        + Chck  : ISO20022.Catm005001.Check1
        + Card  : ISO20022.Catm005001.PaymentCard35
        + POI  : ISO20022.Catm005001.PointOfInteraction15
        + Mrchnt  : ISO20022.Catm005001.Organisation41
        + SvcPrvdr  : ISO20022.Catm005001.Acquirer10
        + Acqrr  : ISO20022.Catm005001.Acquirer10
    }
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.RetailerSaleEnvironment2
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.ContentInformationType40
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.Cardholder21
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.MerchantToken2
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.Token1
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.CustomerDevice3
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.CustomerDevice3
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.LoyaltyAccount3
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.StoredValueAccount2
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.Check1
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.PaymentCard35
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.PointOfInteraction15
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.Organisation41
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.Acquirer10
    ISO20022.Catm005001.CardPaymentEnvironment81 *-- ISO20022.Catm005001.Acquirer10
    class ISO20022.Catm005001.CardProductType1Code {
        CONS = 
        COMM = 
    }
    class ISO20022.Catm005001.Cardholder21 {
        + MobData  : global::System.Collections.Generic.List~ISO20022.Catm005001.MobileData6~
        + PrsnlData  : String
        + TxVrfctnRslt  : global::System.Collections.Generic.List~ISO20022.Catm005001.TransactionVerificationResult4~
        + Authntcn  : global::System.Collections.Generic.List~ISO20022.Catm005001.CardholderAuthentication17~
        + Vhcl  : ISO20022.Catm005001.Vehicle1
        + TripNb  : String
        + ShppgAdr  : ISO20022.Catm005001.PostalAddress22
        + BllgAdr  : ISO20022.Catm005001.PostalAddress22
        + Lang  : String
        + Nm  : String
        + Id  : ISO20022.Catm005001.PersonIdentification15
    }
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.MobileData6
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.TransactionVerificationResult4
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.CardholderAuthentication17
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.Vehicle1
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.PostalAddress22
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.PostalAddress22
    ISO20022.Catm005001.Cardholder21 *-- ISO20022.Catm005001.PersonIdentification15
    class ISO20022.Catm005001.CardholderAuthentication17 {
        + AuthntcnAddtlInf  : ISO20022.Catm005001.ExternallyDefinedData5
        + AuthntcnRslt  : String
        + AuthntcnLvl  : String
        + AuthntcnTp  : String
        + AdrVrfctn  : ISO20022.Catm005001.AddressVerification1
        + CrdhldrId  : ISO20022.Catm005001.PersonIdentification15
        + CrdhldrOnLinePIN  : ISO20022.Catm005001.OnLinePIN11
        + PrtctdAuthntcnVal  : ISO20022.Catm005001.ContentInformationType40
        + AuthntcnVal  : String
        + AuthntcnXmptn  : String
        + AuthntcnMtd  : String
    }
    ISO20022.Catm005001.CardholderAuthentication17 *-- ISO20022.Catm005001.ExternallyDefinedData5
    ISO20022.Catm005001.CardholderAuthentication17 *-- ISO20022.Catm005001.AddressVerification1
    ISO20022.Catm005001.CardholderAuthentication17 *-- ISO20022.Catm005001.PersonIdentification15
    ISO20022.Catm005001.CardholderAuthentication17 *-- ISO20022.Catm005001.OnLinePIN11
    ISO20022.Catm005001.CardholderAuthentication17 *-- ISO20022.Catm005001.ContentInformationType40
    class ISO20022.Catm005001.CardholderVerificationCapability4Code {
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
    class ISO20022.Catm005001.CashAccount40 {
        + Prxy  : ISO20022.Catm005001.ProxyAccountIdentification1
        + Nm  : String
        + Ccy  : String
        + Tp  : ISO20022.Catm005001.CashAccountType2Choice
        + Id  : ISO20022.Catm005001.AccountIdentification4Choice
    }
    ISO20022.Catm005001.CashAccount40 *-- ISO20022.Catm005001.ProxyAccountIdentification1
    ISO20022.Catm005001.CashAccount40 *-- ISO20022.Catm005001.CashAccountType2Choice
    ISO20022.Catm005001.CashAccount40 *-- ISO20022.Catm005001.AccountIdentification4Choice
    class ISO20022.Catm005001.CashAccountType2Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Catm005001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Catm005001.RelativeDistinguishedName1~
    }
    ISO20022.Catm005001.CertificateIssuer1 *-- ISO20022.Catm005001.RelativeDistinguishedName1
    class ISO20022.Catm005001.Check1 {
        + Ctry  : String
        + ChckTp  : String
        + ChckTrckData2  : ISO20022.Catm005001.TrackData2
        + ChckCardNb  : String
        + ChckNb  : String
        + AcctNb  : String
        + BkId  : String
    }
    ISO20022.Catm005001.Check1 *-- ISO20022.Catm005001.TrackData2
    class ISO20022.Catm005001.CheckType1Code {
        PERS = 
        PAYR = 
        GOVC = 
        BUSI = 
        BANK = 
    }
    class ISO20022.Catm005001.ClockSynchronisation3 {
        + Dely  : DateTime
        + SynctnSvr  : global::System.Collections.Generic.List~ISO20022.Catm005001.NetworkParameters7~
        + POITmZone  : String
    }
    ISO20022.Catm005001.ClockSynchronisation3 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.CommunicationAddress9 {
        + AddtlCtctInf  : String
        + CstmrSvc  : String
        + Phne  : String
        + URLAdr  : String
        + Email  : String
        + PstlAdr  : ISO20022.Catm005001.PostalAddress22
    }
    ISO20022.Catm005001.CommunicationAddress9 *-- ISO20022.Catm005001.PostalAddress22
    class ISO20022.Catm005001.CommunicationCharacteristics5 {
        + PhysIntrfc  : ISO20022.Catm005001.PhysicalInterfaceParameter1
        + Params  : ISO20022.Catm005001.NetworkParameters7
        + Actv  : String
        + RmotPty  : global::System.Collections.Generic.List~String~
        + ComTp  : String
    }
    ISO20022.Catm005001.CommunicationCharacteristics5 *-- ISO20022.Catm005001.PhysicalInterfaceParameter1
    ISO20022.Catm005001.CommunicationCharacteristics5 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.Contact13 {
        + PrefrdMtd  : String
        + Othr  : global::System.Collections.Generic.List~ISO20022.Catm005001.OtherContact1~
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
    ISO20022.Catm005001.Contact13 *-- ISO20022.Catm005001.OtherContact1
    class ISO20022.Catm005001.ContentInformationType38 {
        + SgndData  : ISO20022.Catm005001.SignedData9
        + AuthntcdData  : ISO20022.Catm005001.AuthenticatedData10
        + CnttTp  : String
    }
    ISO20022.Catm005001.ContentInformationType38 *-- ISO20022.Catm005001.SignedData9
    ISO20022.Catm005001.ContentInformationType38 *-- ISO20022.Catm005001.AuthenticatedData10
    class ISO20022.Catm005001.ContentInformationType39 {
        + DgstdData  : ISO20022.Catm005001.DigestedData6
        + SgndData  : ISO20022.Catm005001.SignedData9
        + AuthntcdData  : ISO20022.Catm005001.AuthenticatedData10
        + EnvlpdData  : ISO20022.Catm005001.EnvelopedData11
        + CnttTp  : String
    }
    ISO20022.Catm005001.ContentInformationType39 *-- ISO20022.Catm005001.DigestedData6
    ISO20022.Catm005001.ContentInformationType39 *-- ISO20022.Catm005001.SignedData9
    ISO20022.Catm005001.ContentInformationType39 *-- ISO20022.Catm005001.AuthenticatedData10
    ISO20022.Catm005001.ContentInformationType39 *-- ISO20022.Catm005001.EnvelopedData11
    class ISO20022.Catm005001.ContentInformationType40 {
        + EnvlpdData  : ISO20022.Catm005001.EnvelopedData11
        + CnttTp  : String
    }
    ISO20022.Catm005001.ContentInformationType40 *-- ISO20022.Catm005001.EnvelopedData11
    class ISO20022.Catm005001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Catm005001.CreditTransferContext1 {
        + PrtctdCdtrAcct  : ISO20022.Catm005001.ContentInformationType39
        + CdtrAcct  : ISO20022.Catm005001.CashAccount40
        + Cdtr  : ISO20022.Catm005001.PartyIdentification272
        + PrtctdDbtrAcct  : ISO20022.Catm005001.ContentInformationType39
        + DbtrAcct  : ISO20022.Catm005001.CashAccount40
        + Dbtr  : ISO20022.Catm005001.PartyIdentification272
        + SysToNtfy  : String
        + WaitForNtfctnBfrEndg  : String
        + AutomtcNtfctnOfCshMvmnt  : String
    }
    ISO20022.Catm005001.CreditTransferContext1 *-- ISO20022.Catm005001.ContentInformationType39
    ISO20022.Catm005001.CreditTransferContext1 *-- ISO20022.Catm005001.CashAccount40
    ISO20022.Catm005001.CreditTransferContext1 *-- ISO20022.Catm005001.PartyIdentification272
    ISO20022.Catm005001.CreditTransferContext1 *-- ISO20022.Catm005001.ContentInformationType39
    ISO20022.Catm005001.CreditTransferContext1 *-- ISO20022.Catm005001.CashAccount40
    ISO20022.Catm005001.CreditTransferContext1 *-- ISO20022.Catm005001.PartyIdentification272
    class ISO20022.Catm005001.CryptographicKey18 {
        + AddtlMgmtInf  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericInformation1~
        + KeyChckVal  : String
        + PrtctdCmpntWthAuthrsdAccs  : global::System.Collections.Generic.List~ISO20022.Catm005001.ContentInformationType39~
        + CmpntWthAuthrsdAccs  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericIdentification186~
        + KeyVal  : ISO20022.Catm005001.ContentInformationType39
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
    ISO20022.Catm005001.CryptographicKey18 *-- ISO20022.Catm005001.GenericInformation1
    ISO20022.Catm005001.CryptographicKey18 *-- ISO20022.Catm005001.ContentInformationType39
    ISO20022.Catm005001.CryptographicKey18 *-- ISO20022.Catm005001.GenericIdentification186
    ISO20022.Catm005001.CryptographicKey18 *-- ISO20022.Catm005001.ContentInformationType39
    class ISO20022.Catm005001.CryptographicKeyType3Code {
        EDE4 = 
        AES5 = 
        AES9 = 
        DKP9 = 
        EDE3 = 
        AES2 = 
    }
    class ISO20022.Catm005001.CustomerDevice3 {
        + Prvdr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catm005001.DataSetCategory10Code {
        TMSP = 
        CRTF = 
        TRPR = 
        SWPK = 
        SCPR = 
        MTOR = 
        MRPR = 
        MTMG = 
        APPR = 
        AQPR = 
    }
    class ISO20022.Catm005001.DataSetCategory19Code {
        TPKG = 
        SPRP = 
        CONF = 
        RPFL = 
        LOGF = 
        SAPR = 
        SACP = 
        CRTF = 
        TRPR = 
        MRPR = 
        TMSP = 
        SWPK = 
        RPRT = 
        KMGT = 
        KDWL = 
        APSB = 
        APPR = 
        ACQP = 
    }
    class ISO20022.Catm005001.DataSetCategory20Code {
        PROB = 
        SPRP = 
        SAPR = 
        RPFL = 
        CONF = 
        MDFL = 
        CMRQ = 
        LOGF = 
        CRTF = 
        TMSP = 
        PARA = 
        VDPR = 
        TRPR = 
        STRP = 
        SWPK = 
        SCPR = 
        MRPR = 
        MGTP = 
        DLGT = 
        AKCP = 
        TXCP = 
        APPR = 
        AQPR = 
    }
    class ISO20022.Catm005001.DataSetIdentification11 {
        + CreDtTm  : DateTime
        + Vrsn  : String
        + Tp  : String
        + Nm  : String
    }
    class ISO20022.Catm005001.DateAndPlaceOfBirth1 {
        + CtryOfBirth  : String
        + CityOfBirth  : String
        + PrvcOfBirth  : String
        + BirthDt  : DateTime
    }
    class ISO20022.Catm005001.DeviceDisplayRequest6 {
        + DispOutpt  : global::System.Collections.Generic.List~ISO20022.Catm005001.ActionMessage11~
    }
    ISO20022.Catm005001.DeviceDisplayRequest6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.DeviceInitialisationCardReaderRequest6 {
        + DispOutpt  : ISO20022.Catm005001.ActionMessage11
        + MaxWtgTm  : Decimal
        + LeavCardFlg  : String
        + ForceNtryMd  : global::System.Collections.Generic.List~String~
        + WarmRstFlg  : String
    }
    ISO20022.Catm005001.DeviceInitialisationCardReaderRequest6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.DeviceInputNotification6 {
        + OutptCntt  : ISO20022.Catm005001.ActionMessage11
        + XchgId  : String
    }
    ISO20022.Catm005001.DeviceInputNotification6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.DeviceInputRequest6 {
        + InptData  : ISO20022.Catm005001.InputData6
        + DispOutpt  : ISO20022.Catm005001.ActionMessage11
    }
    ISO20022.Catm005001.DeviceInputRequest6 *-- ISO20022.Catm005001.InputData6
    ISO20022.Catm005001.DeviceInputRequest6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.DevicePlayResourceRequest1 {
        + TmgSlot  : String
        + Rsrc  : ISO20022.Catm005001.ResourceContent1
        + DispRsltn  : String
        + SoundVol  : Decimal
        + RsrcActn  : String
        + RspnMd  : String
    }
    ISO20022.Catm005001.DevicePlayResourceRequest1 *-- ISO20022.Catm005001.ResourceContent1
    class ISO20022.Catm005001.DevicePoweroffCardReaderRequest6 {
        + DispOutpt  : ISO20022.Catm005001.ActionMessage11
        + PwrOffMaxWtgTm  : Decimal
    }
    ISO20022.Catm005001.DevicePoweroffCardReaderRequest6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.DevicePrintRequest6 {
        + OutptCntt  : ISO20022.Catm005001.ActionMessage11
        + ReqrdSgntrFlg  : String
        + IntgrtdPrtFlg  : String
        + RspnMd  : String
        + DocQlfr  : String
    }
    ISO20022.Catm005001.DevicePrintRequest6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.DeviceRequest8 {
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Catm005001.SupplementaryData1~
        + InptNtfctn  : ISO20022.Catm005001.DeviceInputNotification6
        + TrnsmssnReq  : ISO20022.Catm005001.DeviceTransmitMessageRequest2
        + PwrOffCardRdrReq  : ISO20022.Catm005001.DevicePoweroffCardReaderRequest6
        + CardRdrAPDUReq  : ISO20022.Catm005001.DeviceSendApplicationProtocolDataUnitCardReaderRequest1
        + InitlstnCardRdrReq  : ISO20022.Catm005001.DeviceInitialisationCardReaderRequest6
        + ScrInptReq  : ISO20022.Catm005001.DeviceSecureInputRequest6
        + PlayRsrcReq  : ISO20022.Catm005001.DevicePlayResourceRequest1
        + PrtReq  : ISO20022.Catm005001.DevicePrintRequest6
        + InptReq  : ISO20022.Catm005001.DeviceInputRequest6
        + DispReq  : ISO20022.Catm005001.DeviceDisplayRequest6
        + SvcCntt  : String
        + Cntxt  : ISO20022.Catm005001.PaymentContext30
        + Envt  : ISO20022.Catm005001.CardPaymentEnvironment81
    }
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.SupplementaryData1
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceInputNotification6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceTransmitMessageRequest2
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DevicePoweroffCardReaderRequest6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceSendApplicationProtocolDataUnitCardReaderRequest1
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceInitialisationCardReaderRequest6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceSecureInputRequest6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DevicePlayResourceRequest1
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DevicePrintRequest6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceInputRequest6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.DeviceDisplayRequest6
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.PaymentContext30
    ISO20022.Catm005001.DeviceRequest8 *-- ISO20022.Catm005001.CardPaymentEnvironment81
    class ISO20022.Catm005001.DeviceSecureInputRequest6 {
        + CrdhldrPIN  : ISO20022.Catm005001.OnLinePIN11
        + BeepKeyFlg  : String
        + MaxWtgTm  : Decimal
        + PINVrfctnMtd  : String
        + PINReqTp  : String
    }
    ISO20022.Catm005001.DeviceSecureInputRequest6 *-- ISO20022.Catm005001.OnLinePIN11
    class ISO20022.Catm005001.DeviceSendApplicationProtocolDataUnitCardReaderRequest1 {
        + XpctdLngth  : String
        + Data  : String
        + Param2  : String
        + Param1  : String
        + Instr  : String
        + Clss  : String
    }
    class ISO20022.Catm005001.DeviceTransmitMessageRequest2 {
        + MsgToSnd  : String
        + MaxWtgTm  : Decimal
        + MaxTrnsmssnTm  : Decimal
        + DstnAdr  : ISO20022.Catm005001.NetworkParameters7
    }
    ISO20022.Catm005001.DeviceTransmitMessageRequest2 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.DigestedData6 {
        + Dgst  : String
        + NcpsltdCntt  : ISO20022.Catm005001.EncapsulatedContent3
        + DgstAlgo  : ISO20022.Catm005001.AlgorithmIdentification36
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.DigestedData6 *-- ISO20022.Catm005001.EncapsulatedContent3
    ISO20022.Catm005001.DigestedData6 *-- ISO20022.Catm005001.AlgorithmIdentification36
    class ISO20022.Catm005001.DirectDebitContext1 {
        + MndtRltdInf  : ISO20022.Catm005001.MandateRelatedInformation17
        + PrtctdCdtrAcct  : ISO20022.Catm005001.ContentInformationType39
        + CdtrAcct  : ISO20022.Catm005001.CashAccount40
        + Cdtr  : ISO20022.Catm005001.PartyIdentification272
        + PrtctdDbtrAcct  : ISO20022.Catm005001.ContentInformationType39
        + DbtrAcct  : ISO20022.Catm005001.CashAccount40
        + Dbtr  : ISO20022.Catm005001.PartyIdentification272
    }
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.MandateRelatedInformation17
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.ContentInformationType39
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.CashAccount40
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.PartyIdentification272
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.ContentInformationType39
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.CashAccount40
    ISO20022.Catm005001.DirectDebitContext1 *-- ISO20022.Catm005001.PartyIdentification272
    class ISO20022.Catm005001.DisplayCapabilities4 {
        + AvlblLang  : global::System.Collections.Generic.List~String~
        + LineWidth  : Decimal
        + NbOfLines  : Decimal
        + AvlblFrmt  : global::System.Collections.Generic.List~String~
        + Dstn  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Catm005001.DocumentType7Code {
        VCHR = 
        RPIN = 
        SRCP = 
        HRCP = 
        CRCP = 
        JNRL = 
    }
    class ISO20022.Catm005001.EncapsulatedContent3 {
        + Cntt  : String
        + CnttTp  : String
    }
    class ISO20022.Catm005001.EncryptedContent7 {
        + NcrptdData  : String
        + CnttNcrptnAlgo  : ISO20022.Catm005001.AlgorithmIdentification32
        + CnttTp  : String
    }
    ISO20022.Catm005001.EncryptedContent7 *-- ISO20022.Catm005001.AlgorithmIdentification32
    class ISO20022.Catm005001.EncryptionFormat2Code {
        I238 = 
        TR34 = 
        TR31 = 
    }
    class ISO20022.Catm005001.EnvelopedData11 {
        + NcrptdCntt  : ISO20022.Catm005001.EncryptedContent7
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Catm005001.Recipient15Choice~
        + OrgtrInf  : ISO20022.Catm005001.OriginatorInformation1
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.EnvelopedData11 *-- ISO20022.Catm005001.EncryptedContent7
    ISO20022.Catm005001.EnvelopedData11 *-- ISO20022.Catm005001.Recipient15Choice
    ISO20022.Catm005001.EnvelopedData11 *-- ISO20022.Catm005001.OriginatorInformation1
    class ISO20022.Catm005001.ErrorAction5 {
        + ActnToPrc  : String
        + ActnRslt  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Catm005001.ExchangeConfiguration10 {
        + XchgDclnd  : String
        + XchgFaild  : String
        + TmCond  : ISO20022.Catm005001.ProcessTiming6
        + ReTry  : ISO20022.Catm005001.ProcessRetry3
        + MaxAmt  : Decimal
        + MaxNb  : Decimal
        + XchgPlcy  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catm005001.ExchangeConfiguration10 *-- ISO20022.Catm005001.ProcessTiming6
    ISO20022.Catm005001.ExchangeConfiguration10 *-- ISO20022.Catm005001.ProcessRetry3
    class ISO20022.Catm005001.ExchangeConfiguration9 {
        + TmCond  : ISO20022.Catm005001.ProcessTiming6
        + ReTry  : ISO20022.Catm005001.ProcessRetry3
        + MaxAmt  : Decimal
        + MaxNb  : Decimal
        + XchgPlcy  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catm005001.ExchangeConfiguration9 *-- ISO20022.Catm005001.ProcessTiming6
    ISO20022.Catm005001.ExchangeConfiguration9 *-- ISO20022.Catm005001.ProcessRetry3
    class ISO20022.Catm005001.ExchangePolicy2Code {
        BLCK = 
        NONE = 
        CYCL = 
        TTLT = 
        NBLT = 
        AGRP = 
        ASAP = 
        IMMD = 
        ONDM = 
    }
    class ISO20022.Catm005001.Exemption1Code {
        TMBE = 
        PKGE = 
        TRAE = 
        SCAD = 
        SCPE = 
        RECP = 
        MINT = 
        LOWA = 
    }
    class ISO20022.Catm005001.ExternallyDefinedData5 {
        + Tp  : String
        + PrtctdVal  : ISO20022.Catm005001.ContentInformationType39
        + Val  : String
        + Id  : String
    }
    ISO20022.Catm005001.ExternallyDefinedData5 *-- ISO20022.Catm005001.ContentInformationType39
    class ISO20022.Catm005001.FinancialCapture1Code {
        BTCH = 
        COMP = 
        AUTH = 
    }
    class ISO20022.Catm005001.GenericAccountIdentification1 {
        + Issr  : String
        + SchmeNm  : ISO20022.Catm005001.AccountSchemeName1Choice
        + Id  : String
    }
    ISO20022.Catm005001.GenericAccountIdentification1 *-- ISO20022.Catm005001.AccountSchemeName1Choice
    class ISO20022.Catm005001.GenericIdentification176 {
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catm005001.GenericIdentification177 {
        + Glctn  : ISO20022.Catm005001.Geolocation1
        + RmotAccs  : ISO20022.Catm005001.NetworkParameters7
        + ShrtNm  : String
        + Ctry  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    ISO20022.Catm005001.GenericIdentification177 *-- ISO20022.Catm005001.Geolocation1
    ISO20022.Catm005001.GenericIdentification177 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.GenericIdentification186 {
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catm005001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Catm005001.GenericIdentification32 {
        + ShrtNm  : String
        + Issr  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Catm005001.GenericIdentification4 {
        + IdTp  : String
        + Id  : String
    }
    class ISO20022.Catm005001.GenericIdentification48 {
        + Issr  : String
        + Vrsn  : String
        + Id  : String
    }
    class ISO20022.Catm005001.GenericInformation1 {
        + Val  : String
        + Nm  : String
    }
    class ISO20022.Catm005001.GenericOrganisationIdentification3 {
        + Issr  : String
        + SchmeNm  : ISO20022.Catm005001.OrganisationIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Catm005001.GenericOrganisationIdentification3 *-- ISO20022.Catm005001.OrganisationIdentificationSchemeName1Choice
    class ISO20022.Catm005001.GenericPersonIdentification2 {
        + Issr  : String
        + SchmeNm  : ISO20022.Catm005001.PersonIdentificationSchemeName1Choice
        + Id  : String
    }
    ISO20022.Catm005001.GenericPersonIdentification2 *-- ISO20022.Catm005001.PersonIdentificationSchemeName1Choice
    class ISO20022.Catm005001.Geolocation1 {
        + UTMCordints  : ISO20022.Catm005001.GeolocationUTMCoordinates1
        + GeogcCordints  : ISO20022.Catm005001.GeolocationGeographicCoordinates1
    }
    ISO20022.Catm005001.Geolocation1 *-- ISO20022.Catm005001.GeolocationUTMCoordinates1
    ISO20022.Catm005001.Geolocation1 *-- ISO20022.Catm005001.GeolocationGeographicCoordinates1
    class ISO20022.Catm005001.GeolocationGeographicCoordinates1 {
        + Long  : String
        + Lat  : String
    }
    class ISO20022.Catm005001.GeolocationUTMCoordinates1 {
        + UTMNrthwrd  : String
        + UTMEstwrd  : String
        + UTMZone  : String
    }
    class ISO20022.Catm005001.HostCommunicationParameter7 {
        + NcodgMd  : String
        + XchgMd  : String
        + PhysIntrfc  : ISO20022.Catm005001.PhysicalInterfaceParameter1
        + NtwkSvcPrvdr  : ISO20022.Catm005001.NetworkParameters7
        + Key  : global::System.Collections.Generic.List~ISO20022.Catm005001.KEKIdentifier5~
        + Adr  : ISO20022.Catm005001.NetworkParameters7
        + HstId  : String
        + ActnTp  : String
    }
    ISO20022.Catm005001.HostCommunicationParameter7 *-- ISO20022.Catm005001.PhysicalInterfaceParameter1
    ISO20022.Catm005001.HostCommunicationParameter7 *-- ISO20022.Catm005001.NetworkParameters7
    ISO20022.Catm005001.HostCommunicationParameter7 *-- ISO20022.Catm005001.KEKIdentifier5
    ISO20022.Catm005001.HostCommunicationParameter7 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.InformationQualify1Code {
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
    class ISO20022.Catm005001.InputCommand1Code {
        SIGN = 
        HTML = 
        TXSG = 
        SITE = 
        PSWD = 
        GMNE = 
        GFKY = 
        GCNF = 
        GAKY = 
        DGSG = 
        DCSG = 
    }
    class ISO20022.Catm005001.InputData6 {
        + MenuBckFlg  : String
        + DsblVldFlg  : String
        + DsblCrrctFlg  : String
        + DsblCclFlg  : String
        + GblCrrctnFlg  : String
        + BeepKeyFlg  : String
        + WaitUsrVldtnFlg  : String
        + ImdtRspnFlg  : String
        + InptTxt  : ISO20022.Catm005001.ActionMessage11
        + MaxInptTm  : Decimal
        + NtfyCardInptFlg  : String
        + InptCmd  : String
        + InfQlfr  : String
        + DvcTp  : String
    }
    ISO20022.Catm005001.InputData6 *-- ISO20022.Catm005001.ActionMessage11
    class ISO20022.Catm005001.IssuerAndSerialNumber2 {
        + SrlNb  : String
        + Issr  : ISO20022.Catm005001.CertificateIssuer1
    }
    ISO20022.Catm005001.IssuerAndSerialNumber2 *-- ISO20022.Catm005001.CertificateIssuer1
    class ISO20022.Catm005001.KEK9 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catm005001.AlgorithmIdentification32
        + KEKId  : ISO20022.Catm005001.KEKIdentifier7
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.KEK9 *-- ISO20022.Catm005001.AlgorithmIdentification32
    ISO20022.Catm005001.KEK9 *-- ISO20022.Catm005001.KEKIdentifier7
    class ISO20022.Catm005001.KEKIdentifier5 {
        + Fctn  : global::System.Collections.Generic.List~String~
        + Tp  : String
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Catm005001.KEKIdentifier7 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Catm005001.KeyTransport10 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Catm005001.AlgorithmIdentification35
        + RcptId  : ISO20022.Catm005001.Recipient13Choice
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.KeyTransport10 *-- ISO20022.Catm005001.AlgorithmIdentification35
    ISO20022.Catm005001.KeyTransport10 *-- ISO20022.Catm005001.Recipient13Choice
    class ISO20022.Catm005001.KeyUsage1Code {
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
    class ISO20022.Catm005001.LocalDateTime1 {
        + UTCOffset  : Decimal
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Catm005001.LocationCategory3Code {
        VNDG = 
        SSLE = 
        MSLE = 
        MPMP = 
        MPOI = 
        IPMP = 
        INDR = 
    }
    class ISO20022.Catm005001.LocationCategory4Code {
        VIRT = 
        FIXD = 
        NMDC = 
        ABRD = 
    }
    class ISO20022.Catm005001.LoyaltyAccount3 {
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
    class ISO20022.Catm005001.LoyaltyHandling1Code {
        REQU = 
        PROP = 
        PRCS = 
        DENY = 
        ALLO = 
    }
    class ISO20022.Catm005001.MaintenanceDelegateAction10 {
        + Actn  : global::System.Collections.Generic.List~ISO20022.Catm005001.TMSAction13~
        + AddtlInf  : global::System.Collections.Generic.List~String~
        + ReTry  : ISO20022.Catm005001.ProcessRetry3
        + DataSetId  : ISO20022.Catm005001.DataSetIdentification11
        + TMSPrtcolVrsn  : String
        + TMSPrtcol  : String
        + TMRmotAccs  : ISO20022.Catm005001.NetworkParameters7
        + PrdcActn  : String
    }
    ISO20022.Catm005001.MaintenanceDelegateAction10 *-- ISO20022.Catm005001.TMSAction13
    ISO20022.Catm005001.MaintenanceDelegateAction10 *-- ISO20022.Catm005001.ProcessRetry3
    ISO20022.Catm005001.MaintenanceDelegateAction10 *-- ISO20022.Catm005001.DataSetIdentification11
    ISO20022.Catm005001.MaintenanceDelegateAction10 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.MaintenanceDelegation19 {
        + ParamDataSet  : ISO20022.Catm005001.AcceptorConfigurationDataSet6
        + SmmtrcKey  : global::System.Collections.Generic.List~ISO20022.Catm005001.KEKIdentifier5~
        + POIIdAssoctn  : global::System.Collections.Generic.List~ISO20022.Catm005001.MaintenanceIdentificationAssociation1~
        + Cert  : global::System.Collections.Generic.List~String~
        + DlgtnScpDef  : String
        + DlgtnScpId  : String
        + DlgtdActn  : ISO20022.Catm005001.MaintenanceDelegateAction10
        + POISubset  : global::System.Collections.Generic.List~String~
        + PrtlDlgtn  : String
        + MntncSvc  : global::System.Collections.Generic.List~String~
        + DlgtnTp  : String
    }
    ISO20022.Catm005001.MaintenanceDelegation19 *-- ISO20022.Catm005001.AcceptorConfigurationDataSet6
    ISO20022.Catm005001.MaintenanceDelegation19 *-- ISO20022.Catm005001.KEKIdentifier5
    ISO20022.Catm005001.MaintenanceDelegation19 *-- ISO20022.Catm005001.MaintenanceIdentificationAssociation1
    ISO20022.Catm005001.MaintenanceDelegation19 *-- ISO20022.Catm005001.MaintenanceDelegateAction10
    class ISO20022.Catm005001.MaintenanceDelegationRequest11 {
        + ReqdDlgtn  : global::System.Collections.Generic.List~ISO20022.Catm005001.MaintenanceDelegation19~
        + TMChllngVal  : String
        + TMDtTm  : DateTime
        + MstrTMId  : ISO20022.Catm005001.GenericIdentification176
        + TMId  : ISO20022.Catm005001.GenericIdentification176
    }
    ISO20022.Catm005001.MaintenanceDelegationRequest11 *-- ISO20022.Catm005001.MaintenanceDelegation19
    ISO20022.Catm005001.MaintenanceDelegationRequest11 *-- ISO20022.Catm005001.GenericIdentification176
    ISO20022.Catm005001.MaintenanceDelegationRequest11 *-- ISO20022.Catm005001.GenericIdentification176
    class ISO20022.Catm005001.MaintenanceDelegationRequestV11 {
        # SctyTrlr  : ISO20022.Catm005001.ContentInformationType38
        # MntncDlgtnReq  : ISO20022.Catm005001.MaintenanceDelegationRequest11
        # Hdr  : ISO20022.Catm005001.TMSHeader1
    }
    ISO20022.Catm005001.MaintenanceDelegationRequestV11 *-- ISO20022.Catm005001.ContentInformationType38
    ISO20022.Catm005001.MaintenanceDelegationRequestV11 *-- ISO20022.Catm005001.MaintenanceDelegationRequest11
    ISO20022.Catm005001.MaintenanceDelegationRequestV11 *-- ISO20022.Catm005001.TMSHeader1
    class ISO20022.Catm005001.MaintenanceIdentificationAssociation1 {
        + TMId  : String
        + MstrTMId  : String
    }
    class ISO20022.Catm005001.MandateRelatedInformation17 {
        + PrtctdMndtImg  : ISO20022.Catm005001.ContentInformationType39
        + MndtImg  : String
        + DtOfSgntr  : DateTime
        + MndtId  : String
    }
    ISO20022.Catm005001.MandateRelatedInformation17 *-- ISO20022.Catm005001.ContentInformationType39
    class ISO20022.Catm005001.MemoryCharacteristics1 {
        + Unit  : String
        + FreeSz  : Decimal
        + TtlSz  : Decimal
        + Id  : String
    }
    class ISO20022.Catm005001.MemoryUnit1Code {
        TERA = 
        PETA = 
        MEGA = 
        KILO = 
        GIGA = 
        EXAB = 
        BYTE = 
    }
    class ISO20022.Catm005001.MerchantConfigurationParameters6 {
        + OthrParams  : String
        + OffsetEnd  : Decimal
        + OffsetStart  : Decimal
        + OthrParamsLngth  : Decimal
        + Prxy  : ISO20022.Catm005001.NetworkParameters8
        + ParamFrmtIdr  : String
        + Vrsn  : String
        + MrchntId  : String
        + ActnTp  : String
    }
    ISO20022.Catm005001.MerchantConfigurationParameters6 *-- ISO20022.Catm005001.NetworkParameters8
    class ISO20022.Catm005001.MerchantToken2 {
        + TknInittdInd  : String
        + TknAssrncMtd  : String
        + TknAssrncData  : String
        + TknAssrncLvl  : Decimal
        + TknRqstr  : ISO20022.Catm005001.PaymentTokenIdentifiers1
        + TknChrtc  : global::System.Collections.Generic.List~String~
        + TknXpryDt  : String
        + Tkn  : String
    }
    ISO20022.Catm005001.MerchantToken2 *-- ISO20022.Catm005001.PaymentTokenIdentifiers1
    class ISO20022.Catm005001.MessageFunction47Code {
        ATAF = 
        TRPQ = 
        NFRQ = 
        TRNA = 
        DCAV = 
        RVRA = 
        DCCQ = 
        FCMV = 
        AUTQ = 
        FRVA = 
        BTCH = 
        CCAV = 
        RCLQ = 
        DGNP = 
        CMPV = 
        CCAQ = 
        FAUQ = 
    }
    class ISO20022.Catm005001.MessageItemCondition2 {
        + Val  : global::System.Collections.Generic.List~String~
        + Cond  : String
        + ItmId  : String
    }
    class ISO20022.Catm005001.MessageItemCondition2Code {
        LMNV = 
        UNSP = 
        COPY = 
        IFAV = 
        ALWV = 
        DFLT = 
        CFVL = 
        MNDT = 
    }
    class ISO20022.Catm005001.MobileData6 {
        + PrtctdMobData  : ISO20022.Catm005001.ContentInformationType40
        + SnstvMobData  : ISO20022.Catm005001.SensitiveMobileData1
        + Glctn  : ISO20022.Catm005001.Geolocation1
        + MobMskdMSISDN  : String
        + MobNtwkCd  : String
        + MobCtryCd  : String
    }
    ISO20022.Catm005001.MobileData6 *-- ISO20022.Catm005001.ContentInformationType40
    ISO20022.Catm005001.MobileData6 *-- ISO20022.Catm005001.SensitiveMobileData1
    ISO20022.Catm005001.MobileData6 *-- ISO20022.Catm005001.Geolocation1
    class ISO20022.Catm005001.NamePrefix2Code {
        MIKS = 
        MIST = 
        MISS = 
        MADM = 
        DOCT = 
    }
    class ISO20022.Catm005001.NetworkParameters7 {
        + SctyPrfl  : String
        + ClntCert  : global::System.Collections.Generic.List~String~
        + SvrCertIdr  : global::System.Collections.Generic.List~String~
        + SvrCert  : global::System.Collections.Generic.List~String~
        + AccsCd  : String
        + UsrNm  : String
        + Adr  : global::System.Collections.Generic.List~ISO20022.Catm005001.NetworkParameters9~
    }
    ISO20022.Catm005001.NetworkParameters7 *-- ISO20022.Catm005001.NetworkParameters9
    class ISO20022.Catm005001.NetworkParameters8 {
        + Accs  : ISO20022.Catm005001.NetworkParameters7
        + Tp  : String
    }
    ISO20022.Catm005001.NetworkParameters8 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.NetworkParameters9 {
        + AdrVal  : String
        + NtwkTp  : String
    }
    class ISO20022.Catm005001.NetworkType1Code {
        PSTN = 
        IPNW = 
    }
    class ISO20022.Catm005001.NetworkType2Code {
        HTTP = 
        SCK4 = 
        SCK5 = 
    }
    class ISO20022.Catm005001.NonFinancialRequestType2Code {
        INSM = 
        ADDR = 
        TOKN = 
        RISK = 
        PARQ = 
        ACQR = 
    }
    class ISO20022.Catm005001.OnLineCapability1Code {
        SMON = 
        ONLN = 
        OFLN = 
    }
    class ISO20022.Catm005001.OnLinePIN11 {
        + AddtlInpt  : String
        + PINFrmt  : String
        + NcrptdPINBlck  : ISO20022.Catm005001.ContentInformationType40
    }
    ISO20022.Catm005001.OnLinePIN11 *-- ISO20022.Catm005001.ContentInformationType40
    class ISO20022.Catm005001.Organisation26 {
        + RegdIdr  : String
        + MrchntCtgyCd  : String
        + CtryCd  : String
        + Adr  : String
        + CmonNm  : String
    }
    class ISO20022.Catm005001.Organisation41 {
        + SchmeData  : String
        + LctnAndCtct  : ISO20022.Catm005001.CommunicationAddress9
        + LctnCtgy  : String
        + CmonNm  : String
        + Id  : ISO20022.Catm005001.GenericIdentification32
    }
    ISO20022.Catm005001.Organisation41 *-- ISO20022.Catm005001.CommunicationAddress9
    ISO20022.Catm005001.Organisation41 *-- ISO20022.Catm005001.GenericIdentification32
    class ISO20022.Catm005001.OrganisationIdentification39 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericOrganisationIdentification3~
        + LEI  : String
        + AnyBIC  : String
    }
    ISO20022.Catm005001.OrganisationIdentification39 *-- ISO20022.Catm005001.GenericOrganisationIdentification3
    class ISO20022.Catm005001.OrganisationIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Catm005001.OriginatorInformation1 {
        + Cert  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Catm005001.OtherContact1 {
        + Id  : String
        + ChanlTp  : String
    }
    class ISO20022.Catm005001.OutputBarcode2 {
        + QRCdErrCrrctn  : String
        + QRCdNcodgMd  : String
        + QRCdVrsn  : String
        + QRCdBinryVal  : String
        + BrcdVal  : String
        + BrcdTp  : String
    }
    class ISO20022.Catm005001.OutputFormat1Code {
        HTML = 
        TEXT = 
        MREF = 
    }
    class ISO20022.Catm005001.OutputFormat3Code {
        HTML = 
        TEXT = 
        SREF = 
        MREF = 
        MENT = 
        BARC = 
    }
    class ISO20022.Catm005001.PINFormat3Code {
        ISO5 = 
        ISO4 = 
        ISO3 = 
        ISO2 = 
        ISO1 = 
        ISO0 = 
    }
    class ISO20022.Catm005001.PINRequestType1Code {
        PIVO = 
        PIAV = 
        PIAE = 
    }
    class ISO20022.Catm005001.POICommunicationType2Code {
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
    class ISO20022.Catm005001.POIComponentAssessment1Code {
        EVAL = 
        CERT = 
        APPL = 
    }
    class ISO20022.Catm005001.POIComponentStatus1Code {
        DACT = 
        OPER = 
        OUTD = 
        WAIT = 
    }
    class ISO20022.Catm005001.POIComponentType7Code {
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
    class ISO20022.Catm005001.PackageType5 {
        + PackgBlck  : global::System.Collections.Generic.List~ISO20022.Catm005001.ExternallyDefinedData5~
        + OffsetEnd  : Decimal
        + OffsetStart  : Decimal
        + PackgLngth  : Decimal
        + PackgId  : ISO20022.Catm005001.GenericIdentification176
    }
    ISO20022.Catm005001.PackageType5 *-- ISO20022.Catm005001.ExternallyDefinedData5
    ISO20022.Catm005001.PackageType5 *-- ISO20022.Catm005001.GenericIdentification176
    class ISO20022.Catm005001.Parameter12 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Catm005001.Parameter16 {
        + OIDCrvNm  : String
        + TrlrFld  : Decimal
        + SaltLngth  : Decimal
        + MskGnrtrAlgo  : ISO20022.Catm005001.AlgorithmIdentification34
        + DgstAlgo  : String
    }
    ISO20022.Catm005001.Parameter16 *-- ISO20022.Catm005001.AlgorithmIdentification34
    class ISO20022.Catm005001.Parameter17 {
        + MskGnrtrAlgo  : ISO20022.Catm005001.AlgorithmIdentification34
        + DgstAlgo  : String
        + NcrptnFrmt  : String
    }
    ISO20022.Catm005001.Parameter17 *-- ISO20022.Catm005001.AlgorithmIdentification34
    class ISO20022.Catm005001.Parameter18 {
        + DgstAlgo  : String
    }
    class ISO20022.Catm005001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Catm005001.Party52Choice {
        + PrvtId  : ISO20022.Catm005001.PersonIdentification18
        + OrgId  : ISO20022.Catm005001.OrganisationIdentification39
    }
    ISO20022.Catm005001.Party52Choice *-- ISO20022.Catm005001.PersonIdentification18
    ISO20022.Catm005001.Party52Choice *-- ISO20022.Catm005001.OrganisationIdentification39
    class ISO20022.Catm005001.PartyIdentification272 {
        + CtctDtls  : ISO20022.Catm005001.Contact13
        + CtryOfRes  : String
        + Id  : ISO20022.Catm005001.Party52Choice
        + PstlAdr  : ISO20022.Catm005001.PostalAddress27
        + Nm  : String
    }
    ISO20022.Catm005001.PartyIdentification272 *-- ISO20022.Catm005001.Contact13
    ISO20022.Catm005001.PartyIdentification272 *-- ISO20022.Catm005001.Party52Choice
    ISO20022.Catm005001.PartyIdentification272 *-- ISO20022.Catm005001.PostalAddress27
    class ISO20022.Catm005001.PartyType15Code {
        PSNG = 
        PSYS = 
        PGRP = 
    }
    class ISO20022.Catm005001.PartyType33Code {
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
    class ISO20022.Catm005001.PartyType3Code {
        DLIS = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
        OPOI = 
    }
    class ISO20022.Catm005001.PartyType4Code {
        TAXH = 
        CISS = 
        ACQR = 
        ITAG = 
        ACCP = 
        MERC = 
    }
    class ISO20022.Catm005001.PartyType7Code {
        SALE = 
        TMGT = 
        PCPT = 
        ITAG = 
        ACQR = 
    }
    class ISO20022.Catm005001.PaymentCard35 {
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
        + PlainCardData  : ISO20022.Catm005001.PlainCardData22
        + PrvtCardData  : String
        + PrtctdCardData  : ISO20022.Catm005001.ContentInformationType40
    }
    ISO20022.Catm005001.PaymentCard35 *-- ISO20022.Catm005001.PlainCardData22
    ISO20022.Catm005001.PaymentCard35 *-- ISO20022.Catm005001.ContentInformationType40
    class ISO20022.Catm005001.PaymentContext29 {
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
    class ISO20022.Catm005001.PaymentContext30 {
        + DrctDbtCntxt  : ISO20022.Catm005001.DirectDebitContext1
        + CdtTrfCntxt  : ISO20022.Catm005001.CreditTransferContext1
        + SaleCntxt  : ISO20022.Catm005001.SaleContext4
        + PmtCntxt  : ISO20022.Catm005001.PaymentContext29
    }
    ISO20022.Catm005001.PaymentContext30 *-- ISO20022.Catm005001.DirectDebitContext1
    ISO20022.Catm005001.PaymentContext30 *-- ISO20022.Catm005001.CreditTransferContext1
    ISO20022.Catm005001.PaymentContext30 *-- ISO20022.Catm005001.SaleContext4
    ISO20022.Catm005001.PaymentContext30 *-- ISO20022.Catm005001.PaymentContext29
    class ISO20022.Catm005001.PaymentTerminalParameters8 {
        + OthrParams  : String
        + OffsetEnd  : Decimal
        + OffsetStart  : Decimal
        + OthrParamsLngth  : Decimal
        + LclDtTm  : global::System.Collections.Generic.List~ISO20022.Catm005001.LocalDateTime1~
        + TmZoneLine  : global::System.Collections.Generic.List~String~
        + ClckSynctn  : ISO20022.Catm005001.ClockSynchronisation3
        + ParamFrmtIdr  : String
        + Vrsn  : String
        + VndrId  : String
        + ActnTp  : String
    }
    ISO20022.Catm005001.PaymentTerminalParameters8 *-- ISO20022.Catm005001.LocalDateTime1
    ISO20022.Catm005001.PaymentTerminalParameters8 *-- ISO20022.Catm005001.ClockSynchronisation3
    class ISO20022.Catm005001.PaymentTokenIdentifiers1 {
        + RqstrId  : String
        + PrvdrId  : String
    }
    class ISO20022.Catm005001.PersonIdentification15 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericIdentification4~
        + DtAndPlcOfBirth  : ISO20022.Catm005001.DateAndPlaceOfBirth1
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
    ISO20022.Catm005001.PersonIdentification15 *-- ISO20022.Catm005001.GenericIdentification4
    ISO20022.Catm005001.PersonIdentification15 *-- ISO20022.Catm005001.DateAndPlaceOfBirth1
    class ISO20022.Catm005001.PersonIdentification18 {
        + Othr  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericPersonIdentification2~
        + DtAndPlcOfBirth  : ISO20022.Catm005001.DateAndPlaceOfBirth1
    }
    ISO20022.Catm005001.PersonIdentification18 *-- ISO20022.Catm005001.GenericPersonIdentification2
    ISO20022.Catm005001.PersonIdentification18 *-- ISO20022.Catm005001.DateAndPlaceOfBirth1
    class ISO20022.Catm005001.PersonIdentificationSchemeName1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Catm005001.PhysicalInterfaceParameter1 {
        + AddtlParams  : String
        + SctyPrfl  : String
        + AccsCd  : String
        + UsrNm  : String
        + IntrfcTp  : String
        + IntrfcNm  : String
    }
    class ISO20022.Catm005001.PlainCardData17 {
        + NtryMd  : String
        + AddtlCardData  : global::System.Collections.Generic.List~String~
        + Trck3  : String
        + Trck2  : String
        + Trck1  : String
        + PAN  : String
    }
    class ISO20022.Catm005001.PlainCardData22 {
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
    class ISO20022.Catm005001.PointOfInteraction15 {
        + Cmpnt  : global::System.Collections.Generic.List~ISO20022.Catm005001.PointOfInteractionComponent17~
        + TermnlIntgtn  : String
        + TmZone  : String
        + Cpblties  : ISO20022.Catm005001.PointOfInteractionCapabilities9
        + GrpId  : String
        + SysNm  : String
        + Id  : ISO20022.Catm005001.GenericIdentification177
    }
    ISO20022.Catm005001.PointOfInteraction15 *-- ISO20022.Catm005001.PointOfInteractionComponent17
    ISO20022.Catm005001.PointOfInteraction15 *-- ISO20022.Catm005001.PointOfInteractionCapabilities9
    ISO20022.Catm005001.PointOfInteraction15 *-- ISO20022.Catm005001.GenericIdentification177
    class ISO20022.Catm005001.PointOfInteractionCapabilities9 {
        + MsgCpblties  : global::System.Collections.Generic.List~ISO20022.Catm005001.DisplayCapabilities4~
        + OnLineCpblties  : String
        + CardCaptrCpbl  : String
        + MxScrptLngth  : Decimal
        + ApprvlCdLngth  : Decimal
        + PINLngthCpblties  : Decimal
        + CrdhldrVrfctnCpblties  : global::System.Collections.Generic.List~String~
        + CardRdngCpblties  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Catm005001.PointOfInteractionCapabilities9 *-- ISO20022.Catm005001.DisplayCapabilities4
    class ISO20022.Catm005001.PointOfInteractionComponent17 {
        + PrbVal  : String
        + Packg  : global::System.Collections.Generic.List~ISO20022.Catm005001.PackageType5~
        + Assmnt  : global::System.Collections.Generic.List~ISO20022.Catm005001.PointOfInteractionComponentAssessment1~
        + Chrtcs  : ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10
        + StdCmplc  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericIdentification48~
        + Sts  : ISO20022.Catm005001.PointOfInteractionComponentStatus3
        + Id  : ISO20022.Catm005001.PointOfInteractionComponentIdentification2
        + SubTpInf  : String
        + Tp  : String
    }
    ISO20022.Catm005001.PointOfInteractionComponent17 *-- ISO20022.Catm005001.PackageType5
    ISO20022.Catm005001.PointOfInteractionComponent17 *-- ISO20022.Catm005001.PointOfInteractionComponentAssessment1
    ISO20022.Catm005001.PointOfInteractionComponent17 *-- ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10
    ISO20022.Catm005001.PointOfInteractionComponent17 *-- ISO20022.Catm005001.GenericIdentification48
    ISO20022.Catm005001.PointOfInteractionComponent17 *-- ISO20022.Catm005001.PointOfInteractionComponentStatus3
    ISO20022.Catm005001.PointOfInteractionComponent17 *-- ISO20022.Catm005001.PointOfInteractionComponentIdentification2
    class ISO20022.Catm005001.PointOfInteractionComponentAssessment1 {
        + Nb  : String
        + XprtnDt  : DateTime
        + DlvryDt  : DateTime
        + Assgnr  : global::System.Collections.Generic.List~String~
        + Tp  : String
    }
    class ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10 {
        + SctyElmt  : global::System.Collections.Generic.List~ISO20022.Catm005001.CryptographicKey18~
        + SbcbrIdntyMdls  : Decimal
        + SctyAccsMdls  : Decimal
        + Com  : global::System.Collections.Generic.List~ISO20022.Catm005001.CommunicationCharacteristics5~
        + Mmry  : global::System.Collections.Generic.List~ISO20022.Catm005001.MemoryCharacteristics1~
    }
    ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10 *-- ISO20022.Catm005001.CryptographicKey18
    ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10 *-- ISO20022.Catm005001.CommunicationCharacteristics5
    ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10 *-- ISO20022.Catm005001.MemoryCharacteristics1
    class ISO20022.Catm005001.PointOfInteractionComponentIdentification2 {
        + SrlNb  : String
        + Id  : String
        + PrvdrId  : String
        + ItmNb  : String
    }
    class ISO20022.Catm005001.PointOfInteractionComponentStatus3 {
        + XpryDt  : DateTime
        + Sts  : String
        + VrsnNb  : String
    }
    class ISO20022.Catm005001.PostalAddress22 {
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
    class ISO20022.Catm005001.PostalAddress27 {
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
        + AdrTp  : ISO20022.Catm005001.AddressType3Choice
    }
    ISO20022.Catm005001.PostalAddress27 *-- ISO20022.Catm005001.AddressType3Choice
    class ISO20022.Catm005001.PreferredContactMethod2Code {
        PHON = 
        ONLI = 
        CELL = 
        LETT = 
        FAXX = 
        MAIL = 
    }
    class ISO20022.Catm005001.ProcessRetry3 {
        + UnitOfTm  : String
        + MaxNb  : Decimal
        + Dely  : String
    }
    class ISO20022.Catm005001.ProcessTiming5 {
        + UnitOfTm  : String
        + MaxNb  : Decimal
        + Prd  : String
        + EndTm  : DateTime
        + StartTm  : DateTime
        + WtgTm  : String
    }
    class ISO20022.Catm005001.ProcessTiming6 {
        + UnitOfTm  : String
        + Prd  : String
        + EndTm  : DateTime
        + StartTm  : DateTime
    }
    class ISO20022.Catm005001.ProcessingPosition2Code {
        INFO = 
        BEFO = 
        WITH = 
        AFTE = 
    }
    class ISO20022.Catm005001.ProxyAccountIdentification1 {
        + Id  : String
        + Tp  : ISO20022.Catm005001.ProxyAccountType1Choice
    }
    ISO20022.Catm005001.ProxyAccountIdentification1 *-- ISO20022.Catm005001.ProxyAccountType1Choice
    class ISO20022.Catm005001.ProxyAccountType1Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Catm005001.QRCodeEncodingMode1Code {
        NUME = 
        KANJ = 
        BINA = 
        ALFA = 
    }
    class ISO20022.Catm005001.QRCodeErrorCorrection1Code {
        L007 = 
        H030 = 
        Q025 = 
        M015 = 
    }
    class ISO20022.Catm005001.Recipient13Choice {
        + SbjtKeyIdr  : String
        + IssrAndSrlNb  : ISO20022.Catm005001.IssuerAndSerialNumber2
    }
    ISO20022.Catm005001.Recipient13Choice *-- ISO20022.Catm005001.IssuerAndSerialNumber2
    class ISO20022.Catm005001.Recipient15Choice {
        + KeyIdr  : ISO20022.Catm005001.KEKIdentifier7
        + KEK  : ISO20022.Catm005001.KEK9
        + KeyTrnsprt  : ISO20022.Catm005001.KeyTransport10
    }
    ISO20022.Catm005001.Recipient15Choice *-- ISO20022.Catm005001.KEKIdentifier7
    ISO20022.Catm005001.Recipient15Choice *-- ISO20022.Catm005001.KEK9
    ISO20022.Catm005001.Recipient15Choice *-- ISO20022.Catm005001.KeyTransport10
    class ISO20022.Catm005001.ReconciliationCriteria1Code {
        GRUP = 
        PROF = 
        BRND = 
    }
    class ISO20022.Catm005001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Catm005001.ResourceAction1Code {
        STOS = 
        DVOL = 
        RESU = 
        LOOP = 
        STAS = 
        PAUS = 
    }
    class ISO20022.Catm005001.ResourceContent1 {
        + RsrcRef  : String
        + Lang  : String
        + RsrcFrmt  : String
        + RsrcTp  : String
    }
    class ISO20022.Catm005001.ResourceType1Code {
        URLI = 
        TEXT = 
    }
    class ISO20022.Catm005001.ResponseMode2Code {
        PEND = 
        NREQ = 
        IMMD = 
        SEND = 
    }
    class ISO20022.Catm005001.RetailerMessage1Code {
        SASP = 
        SASQ = 
        SFSP = 
        SFSQ = 
        SFRQ = 
        SFRP = 
        SARP = 
        SARQ = 
        SSRJ = 
        SSMR = 
        SSMQ = 
        SSEN = 
        SDDP = 
        SDDR = 
        SAAP = 
        SAAQ = 
        SSAB = 
    }
    class ISO20022.Catm005001.RetailerSaleEnvironment2 {
        + LltyHdlg  : String
        + DbtPrefrdFlg  : String
        + MinSpltAmt  : Decimal
        + MaxCshBckAmt  : Decimal
        + MinAmtToDlvr  : Decimal
        + Ccy  : String
        + SaleCpblties  : global::System.Collections.Generic.List~String~
    }
    class ISO20022.Catm005001.RetailerService2Code {
        FSCQ = 
        FSAQ = 
        FSEQ = 
        FSVQ = 
        FSLQ = 
        FSBQ = 
        FSIQ = 
        FSRQ = 
        FSPQ = 
    }
    class ISO20022.Catm005001.RetailerService8Code {
        DINO = 
        DCOQ = 
        DCPQ = 
        DCAQ = 
        DCIQ = 
        DSIQ = 
        DSOQ = 
        DPRQ = 
        DINQ = 
        DDYQ = 
    }
    class ISO20022.Catm005001.SaleCapabilities1Code {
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
    class ISO20022.Catm005001.SaleCapabilities2Code {
        CUIN = 
        CHIN = 
    }
    class ISO20022.Catm005001.SaleContext4 {
        + AddtlSaleData  : String
        + SaleTknScp  : String
        + AllwdNtryMd  : global::System.Collections.Generic.List~String~
        + ReuseCardDataFlg  : String
        + ForceOnlnFlg  : String
        + RmngAmt  : Decimal
        + SpltPmt  : String
        + SpnsrdMrchnt  : global::System.Collections.Generic.List~ISO20022.Catm005001.Organisation26~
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
    ISO20022.Catm005001.SaleContext4 *-- ISO20022.Catm005001.Organisation26
    class ISO20022.Catm005001.SaleToPOIProtocolParameter3 {
        + XtrnlyTpSpprtd  : global::System.Collections.Generic.List~String~
        + AllwdSaleDvc  : global::System.Collections.Generic.List~String~
        + AllwdPOISvc  : global::System.Collections.Generic.List~String~
        + AllwdPOIMsg  : global::System.Collections.Generic.List~String~
        + AllwdSaleMsg  : global::System.Collections.Generic.List~String~
        + SaleId  : String
        + MrchntPOIId  : String
        + HstId  : String
        + Vrsn  : String
        + MrchntId  : ISO20022.Catm005001.Organisation26
        + ActnTp  : String
    }
    ISO20022.Catm005001.SaleToPOIProtocolParameter3 *-- ISO20022.Catm005001.Organisation26
    class ISO20022.Catm005001.SaleTokenScope1Code {
        SNGL = 
        MULT = 
    }
    class ISO20022.Catm005001.SecurityParameters16 {
        + SctyElmt  : global::System.Collections.Generic.List~ISO20022.Catm005001.CryptographicKey18~
        + TMChllng  : String
        + POIChllng  : String
        + Vrsn  : String
        + ActnTp  : String
    }
    ISO20022.Catm005001.SecurityParameters16 *-- ISO20022.Catm005001.CryptographicKey18
    class ISO20022.Catm005001.SensitiveMobileData1 {
        + IMEI  : String
        + IMSI  : String
        + MSISDN  : String
    }
    class ISO20022.Catm005001.ServiceProviderParameters4 {
        + NonFinActnSpprtd  : global::System.Collections.Generic.List~String~
        + Hst  : global::System.Collections.Generic.List~ISO20022.Catm005001.AcquirerHostConfiguration10~
        + ApplId  : global::System.Collections.Generic.List~String~
        + Vrsn  : String
        + SvcPrvdrId  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericIdentification176~
        + ActnTp  : String
    }
    ISO20022.Catm005001.ServiceProviderParameters4 *-- ISO20022.Catm005001.AcquirerHostConfiguration10
    ISO20022.Catm005001.ServiceProviderParameters4 *-- ISO20022.Catm005001.GenericIdentification176
    class ISO20022.Catm005001.SignedData9 {
        + Sgnr  : global::System.Collections.Generic.List~ISO20022.Catm005001.Signer8~
        + Cert  : global::System.Collections.Generic.List~String~
        + NcpsltdCntt  : ISO20022.Catm005001.EncapsulatedContent3
        + DgstAlgo  : global::System.Collections.Generic.List~ISO20022.Catm005001.AlgorithmIdentification36~
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.SignedData9 *-- ISO20022.Catm005001.Signer8
    ISO20022.Catm005001.SignedData9 *-- ISO20022.Catm005001.EncapsulatedContent3
    ISO20022.Catm005001.SignedData9 *-- ISO20022.Catm005001.AlgorithmIdentification36
    class ISO20022.Catm005001.Signer8 {
        + Sgntr  : String
        + SgntrAlgo  : ISO20022.Catm005001.AlgorithmIdentification33
        + SgndAttrbts  : global::System.Collections.Generic.List~ISO20022.Catm005001.GenericInformation1~
        + DgstAlgo  : ISO20022.Catm005001.AlgorithmIdentification36
        + SgnrId  : ISO20022.Catm005001.Recipient13Choice
        + Vrsn  : Decimal
    }
    ISO20022.Catm005001.Signer8 *-- ISO20022.Catm005001.AlgorithmIdentification33
    ISO20022.Catm005001.Signer8 *-- ISO20022.Catm005001.GenericInformation1
    ISO20022.Catm005001.Signer8 *-- ISO20022.Catm005001.AlgorithmIdentification36
    ISO20022.Catm005001.Signer8 *-- ISO20022.Catm005001.Recipient13Choice
    class ISO20022.Catm005001.SoundFormat1Code {
        TEXT = 
        SNDR = 
        MSGR = 
    }
    class ISO20022.Catm005001.StoredValueAccount2 {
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
    class ISO20022.Catm005001.StoredValueAccountType1Code {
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
    class ISO20022.Catm005001.SupplementaryData1 {
        + Envlp  : ISO20022.Catm005001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Catm005001.SupplementaryData1 *-- ISO20022.Catm005001.SupplementaryDataEnvelope1
    class ISO20022.Catm005001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Catm005001.SupportedPaymentOption2Code {
        PINQ = 
        INSI = 
        MSRV = 
        PART = 
    }
    class ISO20022.Catm005001.TMSAction13 {
        + DvcReq  : ISO20022.Catm005001.DeviceRequest8
        + MsgItm  : global::System.Collections.Generic.List~ISO20022.Catm005001.MessageItemCondition2~
        + AddtlInf  : global::System.Collections.Generic.List~String~
        + ErrActn  : global::System.Collections.Generic.List~ISO20022.Catm005001.ErrorAction5~
        + KeyNcphrmntCert  : global::System.Collections.Generic.List~String~
        + TMChllng  : String
        + TmCond  : ISO20022.Catm005001.ProcessTiming5
        + ReTry  : ISO20022.Catm005001.ProcessRetry3
        + AddtlPrc  : global::System.Collections.Generic.List~String~
        + Trggr  : String
        + PrtctdDlgtnProof  : ISO20022.Catm005001.ContentInformationType39
        + DlgtnProof  : String
        + DlgtnScpDef  : String
        + DlgtnScpId  : String
        + CmpntTp  : global::System.Collections.Generic.List~String~
        + DataSetId  : ISO20022.Catm005001.DataSetIdentification11
        + TMSPrtcolVrsn  : String
        + TMSPrtcol  : String
        + TermnlMgrId  : ISO20022.Catm005001.GenericIdentification176
        + Key  : global::System.Collections.Generic.List~ISO20022.Catm005001.KEKIdentifier5~
        + RmotAccs  : ISO20022.Catm005001.NetworkParameters7
        + Tp  : String
    }
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.DeviceRequest8
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.MessageItemCondition2
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.ErrorAction5
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.ProcessTiming5
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.ProcessRetry3
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.ContentInformationType39
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.DataSetIdentification11
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.GenericIdentification176
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.KEKIdentifier5
    ISO20022.Catm005001.TMSAction13 *-- ISO20022.Catm005001.NetworkParameters7
    class ISO20022.Catm005001.TMSHeader1 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Catm005001.Traceability8~
        + RcptPty  : ISO20022.Catm005001.GenericIdentification177
        + InitgPty  : ISO20022.Catm005001.GenericIdentification176
        + CreDtTm  : DateTime
        + XchgId  : Decimal
        + FrmtVrsn  : String
        + DwnldTrf  : String
    }
    ISO20022.Catm005001.TMSHeader1 *-- ISO20022.Catm005001.Traceability8
    ISO20022.Catm005001.TMSHeader1 *-- ISO20022.Catm005001.GenericIdentification177
    ISO20022.Catm005001.TMSHeader1 *-- ISO20022.Catm005001.GenericIdentification176
    class ISO20022.Catm005001.TMSProtocolParameters7 {
        + XtrnlyTpSpprtd  : global::System.Collections.Generic.List~String~
        + MsgItm  : global::System.Collections.Generic.List~ISO20022.Catm005001.MessageItemCondition2~
        + FileTrf  : String
        + RcptPtyId  : String
        + InitgPtyId  : String
        + POIId  : String
        + HstId  : String
        + ApplId  : global::System.Collections.Generic.List~String~
        + Vrsn  : String
        + MntncSvc  : global::System.Collections.Generic.List~String~
        + PrtcolVrsn  : String
        + TermnlMgrId  : ISO20022.Catm005001.GenericIdentification176
        + ActnTp  : String
    }
    ISO20022.Catm005001.TMSProtocolParameters7 *-- ISO20022.Catm005001.MessageItemCondition2
    ISO20022.Catm005001.TMSProtocolParameters7 *-- ISO20022.Catm005001.GenericIdentification176
    class ISO20022.Catm005001.TerminalManagementAction3Code {
        UPDT = 
        DELT = 
        CREA = 
    }
    class ISO20022.Catm005001.TerminalManagementAction5Code {
        DEVR = 
        ACTV = 
        UBND = 
        RBND = 
        BIND = 
        UPDT = 
        UPLD = 
        RSTR = 
        INST = 
        DWNL = 
        DELT = 
        DCTV = 
    }
    class ISO20022.Catm005001.TerminalManagementActionResult5Code {
        SUCC = 
        ULER = 
        CMER = 
        AERR = 
        DPRU = 
        IDMP = 
        INDP = 
        UKRF = 
        UKDT = 
        TIMO = 
        SYNE = 
        WARN = 
        SIGE = 
        NSUP = 
        MISS = 
        OVER = 
        LENE = 
        INVC = 
        FMTE = 
        CNTE = 
        ACCD = 
    }
    class ISO20022.Catm005001.TerminalManagementActionTrigger1Code {
        SALE = 
        MANU = 
        HOST = 
        DATE = 
    }
    class ISO20022.Catm005001.TerminalManagementAdditionalProcess1Code {
        RSRT = 
        RCNC = 
        MANC = 
    }
    class ISO20022.Catm005001.TerminalManagementErrorAction2Code {
        STOP = 
        SDSR = 
    }
    class ISO20022.Catm005001.TerminalPackageType5 {
        + Packg  : global::System.Collections.Generic.List~ISO20022.Catm005001.PackageType5~
        + POICmpntId  : global::System.Collections.Generic.List~ISO20022.Catm005001.PointOfInteractionComponentIdentification2~
    }
    ISO20022.Catm005001.TerminalPackageType5 *-- ISO20022.Catm005001.PackageType5
    ISO20022.Catm005001.TerminalPackageType5 *-- ISO20022.Catm005001.PointOfInteractionComponentIdentification2
    class ISO20022.Catm005001.TimeUnit1Code {
        YEAR = 
        WEEK = 
        SECO = 
        MNTH = 
        MINU = 
        HOUR = 
        DAYC = 
    }
    class ISO20022.Catm005001.Token1 {
        + TknInittdInd  : String
        + TknAssrncMtd  : String
        + TknAssrncData  : String
        + TknRqstrId  : String
        + TknXpryDt  : String
        + PmtTkn  : String
    }
    class ISO20022.Catm005001.Traceability8 {
        + TracDtTmOut  : DateTime
        + TracDtTmIn  : DateTime
        + PrtcolVrsn  : String
        + PrtcolNm  : String
        + RlayId  : ISO20022.Catm005001.GenericIdentification177
    }
    ISO20022.Catm005001.Traceability8 *-- ISO20022.Catm005001.GenericIdentification177
    class ISO20022.Catm005001.TrackData2 {
        + TrckVal  : String
        + TrckFrmt  : String
        + TrckNb  : Decimal
    }
    class ISO20022.Catm005001.TrackFormat1Code {
        JIS2 = 
        JIS1 = 
        ISOF = 
        E13B = 
        CMC7 = 
        AAMV = 
    }
    class ISO20022.Catm005001.TransactionChannel5Code {
        MPOS = 
        MOBL = 
        SECM = 
        TVPY = 
        ECOM = 
        TLPH = 
        MAIL = 
    }
    class ISO20022.Catm005001.TransactionEnvironment1Code {
        PUBL = 
        PRIV = 
        MERC = 
    }
    class ISO20022.Catm005001.TransactionVerificationResult4 {
        + AddtlRslt  : String
        + Rslt  : String
        + VrfctnNtty  : String
        + Mtd  : String
    }
    class ISO20022.Catm005001.TypeOfAmount8Code {
        RESD = 
        DECR = 
        INCR = 
        RPLT = 
        DFLT = 
        MAXI = 
        ESTM = 
        ACTL = 
    }
    class ISO20022.Catm005001.UserInterface4Code {
        CRDO = 
        MRCP = 
        MDSP = 
        CRCP = 
        CDSP = 
    }
    class ISO20022.Catm005001.Vehicle1 {
        + AddtlVhclData  : global::System.Collections.Generic.List~ISO20022.Catm005001.Vehicle2~
        + DrvrOrVhclCard  : ISO20022.Catm005001.PlainCardData17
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
    ISO20022.Catm005001.Vehicle1 *-- ISO20022.Catm005001.Vehicle2
    ISO20022.Catm005001.Vehicle1 *-- ISO20022.Catm005001.PlainCardData17
    class ISO20022.Catm005001.Vehicle2 {
        + Data  : String
        + NtryMd  : String
        + Tp  : String
    }
    class ISO20022.Catm005001.Verification1Code {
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

## Value ISO20022.Catm005001.AcceptorConfigurationContent14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TermnlPackg|global::System.Collections.Generic.List<ISO20022.Catm005001.TerminalPackageType5>||XmlElement()||
|+|SaleToPOIParams|global::System.Collections.Generic.List<ISO20022.Catm005001.SaleToPOIProtocolParameter3>||XmlElement()||
|+|SctyParams|global::System.Collections.Generic.List<ISO20022.Catm005001.SecurityParameters16>||XmlElement()||
|+|HstComParams|global::System.Collections.Generic.List<ISO20022.Catm005001.HostCommunicationParameter7>||XmlElement()||
|+|ApplParams|global::System.Collections.Generic.List<ISO20022.Catm005001.ApplicationParameters13>||XmlElement()||
|+|TermnlParams|global::System.Collections.Generic.List<ISO20022.Catm005001.PaymentTerminalParameters8>||XmlElement()||
|+|MrchntParams|global::System.Collections.Generic.List<ISO20022.Catm005001.MerchantConfigurationParameters6>||XmlElement()||
|+|SvcPrvdrParams|global::System.Collections.Generic.List<ISO20022.Catm005001.ServiceProviderParameters4>||XmlElement()||
|+|AcqrrPrtcolParams|global::System.Collections.Generic.List<ISO20022.Catm005001.AcquirerProtocolParameters17>||XmlElement()||
|+|TMSPrtcolParams|global::System.Collections.Generic.List<ISO20022.Catm005001.TMSProtocolParameters7>||XmlElement()||
|+|RplcCfgtn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TermnlPackg""",TermnlPackg),validElement(TermnlPackg),validList("""SaleToPOIParams""",SaleToPOIParams),validElement(SaleToPOIParams),validList("""SctyParams""",SctyParams),validElement(SctyParams),validList("""HstComParams""",HstComParams),validElement(HstComParams),validList("""ApplParams""",ApplParams),validElement(ApplParams),validList("""TermnlParams""",TermnlParams),validElement(TermnlParams),validList("""MrchntParams""",MrchntParams),validElement(MrchntParams),validList("""SvcPrvdrParams""",SvcPrvdrParams),validElement(SvcPrvdrParams),validList("""AcqrrPrtcolParams""",AcqrrPrtcolParams),validElement(AcqrrPrtcolParams),validList("""TMSPrtcolParams""",TMSPrtcolParams),validElement(TMSPrtcolParams))|

---

## Value ISO20022.Catm005001.AcceptorConfigurationDataSet6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|ISO20022.Catm005001.AcceptorConfigurationContent14||XmlElement()||
|+|CfgtnScp|String||XmlElement()||
|+|POIId|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericIdentification176>||XmlElement()||
|+|LastSeq|String||XmlElement()||
|+|SeqCntr|String||XmlElement()||
|+|Id|ISO20022.Catm005001.DataSetIdentification11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cntt),validList("""POIId""",POIId),validElement(POIId),validPattern("""SeqCntr""",SeqCntr,"""[0-9]{1,9}"""),validElement(Id))|

---

## Value ISO20022.Catm005001.AccountIdentification4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|ISO20022.Catm005001.GenericAccountIdentification1||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Othr),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Othr,IBAN))|

---

## Value ISO20022.Catm005001.AccountSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Catm005001.Acquirer10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ParamsVrsn|String||XmlElement()||
|+|Id|ISO20022.Catm005001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Catm005001.AcquirerHostConfiguration10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XtrnlyTpSpprtd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgToSnd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|HstId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CxlXchg|String||XmlElement()||
|+|CmpltnXchg|ISO20022.Catm005001.ExchangeConfiguration10||XmlElement()||
|+|BtchTrf|ISO20022.Catm005001.ExchangeConfiguration9||XmlElement()||
|+|FinCaptr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CmpltnXchg),validElement(BtchTrf))|

---

## Value ISO20022.Catm005001.AcquirerProtocolParameters17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MndtrySctyTrlr|String||XmlElement()||
|+|PrvtCardData|String||XmlElement()||
|+|PrtctCardData|String||XmlElement()||
|+|MsgItm|global::System.Collections.Generic.List<ISO20022.Catm005001.MessageItemCondition2>||XmlElement()||
|+|BtchDgtlSgntr|String||XmlElement()||
|+|FileTrfBtch|String||XmlElement()||
|+|BtchTrfCntt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|NtfyOffLineCxl|String||XmlElement()||
|+|CardDataVrfctn|String||XmlElement()||
|+|RcncltnErr|String||XmlElement()||
|+|AmtQlfrForRsvatn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CmpltnAdvcMndtd|String||XmlElement()||
|+|SpltTtlCrit|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SpltTtls|String||XmlElement()||
|+|TtlsPerCcy|String||XmlElement()||
|+|RcncltnByAcqrr|String||XmlElement()||
|+|RcncltnXchg|ISO20022.Catm005001.ExchangeConfiguration9||XmlElement()||
|+|OffLineTx|ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2||XmlElement()||
|+|OnLineTx|ISO20022.Catm005001.AcquirerProtocolExchangeBehavior2||XmlElement()||
|+|Hst|global::System.Collections.Generic.List<ISO20022.Catm005001.AcquirerHostConfiguration10>||XmlElement()||
|+|ApplId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|AcqrrId|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericIdentification176>||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MsgItm""",MsgItm),validElement(MsgItm),validElement(RcncltnXchg),validElement(OffLineTx),validElement(OnLineTx),validList("""Hst""",Hst),validElement(Hst),validRequired("""AcqrrId""",AcqrrId),validList("""AcqrrId""",AcqrrId),validElement(AcqrrId))|

---

## Value ISO20022.Catm005001.ActionMessage11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MinDispTm|Decimal||XmlElement()||
|+|RspnReqrdFlg|String||XmlElement()||
|+|OutptBrcd|ISO20022.Catm005001.OutputBarcode2||XmlElement()||
|+|MsgCnttSgntr|ISO20022.Catm005001.ContentInformationType38||XmlElement()||
|+|MsgCntt|String||XmlElement()||
|+|Frmt|String||XmlElement()||
|+|InfQlfr|String||XmlElement()||
|+|MsgDstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OutptBrcd),validElement(MsgCnttSgntr))|

---

## Enum ISO20022.Catm005001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Catm005001.AddressType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Catm005001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Catm005001.AddressVerification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlCdDgts|String||XmlElement()||
|+|AdrDgts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PstlCdDgts""",PstlCdDgts,"""[0-9]{1,5}"""),validPattern("""AdrDgts""",AdrDgts,"""[0-9]{1,5}"""))|

---

## Enum ISO20022.Catm005001.Algorithm26Code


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

## Enum ISO20022.Catm005001.Algorithm27Code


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

## Enum ISO20022.Catm005001.Algorithm28Code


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

## Enum ISO20022.Catm005001.Algorithm29Code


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

## Enum ISO20022.Catm005001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Catm005001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Catm005001.AlgorithmIdentification31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catm005001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catm005001.AlgorithmIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catm005001.Parameter12||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catm005001.AlgorithmIdentification33


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catm005001.Parameter16||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catm005001.AlgorithmIdentification34


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catm005001.Parameter18||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catm005001.AlgorithmIdentification35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Catm005001.Parameter17||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Catm005001.AlgorithmIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.AmountUnit1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POIN|Int32||XmlEnum("""POIN""")||
||MONE|Int32||XmlEnum("""MONE""")||

---

## Value ISO20022.Catm005001.ApplicationParameters13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdParams|ISO20022.Catm005001.ContentInformationType40||XmlElement()||
|+|Params|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OffsetEnd|Decimal||XmlElement()||
|+|OffsetStart|Decimal||XmlElement()||
|+|ParamsLngth|Decimal||XmlElement()||
|+|ParamFrmtIdr|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|ApplId|String||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdParams))|

---

## Enum ISO20022.Catm005001.AttendanceContext1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UATT|Int32||XmlEnum("""UATT""")||
||SATT|Int32||XmlEnum("""SATT""")||
||ATTD|Int32||XmlEnum("""ATTD""")||

---

## Enum ISO20022.Catm005001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Catm005001.AuthenticatedData10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Catm005001.EncapsulatedContent3||XmlElement()||
|+|MACAlgo|ISO20022.Catm005001.AlgorithmIdentification31||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catm005001.Recipient15Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(MACAlgo),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Enum ISO20022.Catm005001.AuthenticationEntity2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRML|Int32||XmlEnum("""TRML""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||MERC|Int32||XmlEnum("""MERC""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ICCD|Int32||XmlEnum("""ICCD""")||

---

## Enum ISO20022.Catm005001.AuthenticationMethod6Code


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

## Enum ISO20022.Catm005001.AuthenticationMethod8Code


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

## Enum ISO20022.Catm005001.AuthenticationResult1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UCRP|Int32||XmlEnum("""UCRP""")||
||CRPT|Int32||XmlEnum("""CRPT""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||CARD|Int32||XmlEnum("""CARD""")||
||MRCH|Int32||XmlEnum("""MRCH""")||
||DENY|Int32||XmlEnum("""DENY""")||

---

## Enum ISO20022.Catm005001.BarcodeType1Code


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

## Enum ISO20022.Catm005001.BatchTransactionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DCLN|Int32||XmlEnum("""DCLN""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||CNCL|Int32||XmlEnum("""CNCL""")||
||DTCT|Int32||XmlEnum("""DTCT""")||

---

## Enum ISO20022.Catm005001.BusinessArea2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TOPT|Int32||XmlEnum("""TOPT""")||
||EOPT|Int32||XmlEnum("""EOPT""")||
||TKNF|Int32||XmlEnum("""TKNF""")||
||PPAY|Int32||XmlEnum("""PPAY""")||
||AIBD|Int32||XmlEnum("""AIBD""")||

---

## Enum ISO20022.Catm005001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Enum ISO20022.Catm005001.CAPEEncodingMode1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||JSON|Int32||XmlEnum("""JSON""")||
||XMLE|Int32||XmlEnum("""XMLE""")||

---

## Enum ISO20022.Catm005001.CAPEExchangeMode1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MSGE|Int32||XmlEnum("""MSGE""")||
||APIE|Int32||XmlEnum("""APIE""")||

---

## Enum ISO20022.Catm005001.CancellationProcess2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APPL|Int32||XmlEnum("""APPL""")||
||REQU|Int32||XmlEnum("""REQU""")||
||NALW|Int32||XmlEnum("""NALW""")||
||ADVC|Int32||XmlEnum("""ADVC""")||

---

## Enum ISO20022.Catm005001.CardDataReading5Code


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

## Enum ISO20022.Catm005001.CardDataReading8Code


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

## Enum ISO20022.Catm005001.CardFallback1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NFLB|Int32||XmlEnum("""NFLB""")||
||SFLB|Int32||XmlEnum("""SFLB""")||
||FFLB|Int32||XmlEnum("""FFLB""")||

---

## Enum ISO20022.Catm005001.CardIdentificationType1Code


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

## Value ISO20022.Catm005001.CardPaymentEnvironment81


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SaleEnvt|ISO20022.Catm005001.RetailerSaleEnvironment2||XmlElement()||
|+|PrtctdCrdhldrData|ISO20022.Catm005001.ContentInformationType40||XmlElement()||
|+|Crdhldr|ISO20022.Catm005001.Cardholder21||XmlElement()||
|+|MrchntTkn|ISO20022.Catm005001.MerchantToken2||XmlElement()||
|+|PmtTkn|ISO20022.Catm005001.Token1||XmlElement()||
|+|Wllt|ISO20022.Catm005001.CustomerDevice3||XmlElement()||
|+|CstmrDvc|ISO20022.Catm005001.CustomerDevice3||XmlElement()||
|+|LltyAcct|global::System.Collections.Generic.List<ISO20022.Catm005001.LoyaltyAccount3>||XmlElement()||
|+|StordValAcct|global::System.Collections.Generic.List<ISO20022.Catm005001.StoredValueAccount2>||XmlElement()||
|+|Chck|ISO20022.Catm005001.Check1||XmlElement()||
|+|Card|ISO20022.Catm005001.PaymentCard35||XmlElement()||
|+|POI|ISO20022.Catm005001.PointOfInteraction15||XmlElement()||
|+|Mrchnt|ISO20022.Catm005001.Organisation41||XmlElement()||
|+|SvcPrvdr|ISO20022.Catm005001.Acquirer10||XmlElement()||
|+|Acqrr|ISO20022.Catm005001.Acquirer10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SaleEnvt),validElement(PrtctdCrdhldrData),validElement(Crdhldr),validElement(MrchntTkn),validElement(PmtTkn),validElement(Wllt),validElement(CstmrDvc),validList("""LltyAcct""",LltyAcct),validElement(LltyAcct),validList("""StordValAcct""",StordValAcct),validElement(StordValAcct),validElement(Chck),validElement(Card),validElement(POI),validElement(Mrchnt),validElement(SvcPrvdr),validElement(Acqrr))|

---

## Enum ISO20022.Catm005001.CardProductType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CONS|Int32||XmlEnum("""CONS""")||
||COMM|Int32||XmlEnum("""COMM""")||

---

## Value ISO20022.Catm005001.Cardholder21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MobData|global::System.Collections.Generic.List<ISO20022.Catm005001.MobileData6>||XmlElement()||
|+|PrsnlData|String||XmlElement()||
|+|TxVrfctnRslt|global::System.Collections.Generic.List<ISO20022.Catm005001.TransactionVerificationResult4>||XmlElement()||
|+|Authntcn|global::System.Collections.Generic.List<ISO20022.Catm005001.CardholderAuthentication17>||XmlElement()||
|+|Vhcl|ISO20022.Catm005001.Vehicle1||XmlElement()||
|+|TripNb|String||XmlElement()||
|+|ShppgAdr|ISO20022.Catm005001.PostalAddress22||XmlElement()||
|+|BllgAdr|ISO20022.Catm005001.PostalAddress22||XmlElement()||
|+|Lang|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Catm005001.PersonIdentification15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MobData""",MobData),validElement(MobData),validList("""TxVrfctnRslt""",TxVrfctnRslt),validElement(TxVrfctnRslt),validList("""Authntcn""",Authntcn),validElement(Authntcn),validElement(Vhcl),validElement(ShppgAdr),validElement(BllgAdr),validElement(Id))|

---

## Value ISO20022.Catm005001.CardholderAuthentication17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AuthntcnAddtlInf|ISO20022.Catm005001.ExternallyDefinedData5||XmlElement()||
|+|AuthntcnRslt|String||XmlElement()||
|+|AuthntcnLvl|String||XmlElement()||
|+|AuthntcnTp|String||XmlElement()||
|+|AdrVrfctn|ISO20022.Catm005001.AddressVerification1||XmlElement()||
|+|CrdhldrId|ISO20022.Catm005001.PersonIdentification15||XmlElement()||
|+|CrdhldrOnLinePIN|ISO20022.Catm005001.OnLinePIN11||XmlElement()||
|+|PrtctdAuthntcnVal|ISO20022.Catm005001.ContentInformationType40||XmlElement()||
|+|AuthntcnVal|String||XmlElement()||
|+|AuthntcnXmptn|String||XmlElement()||
|+|AuthntcnMtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthntcnAddtlInf),validElement(AdrVrfctn),validElement(CrdhldrId),validElement(CrdhldrOnLinePIN),validElement(PrtctdAuthntcnVal))|

---

## Enum ISO20022.Catm005001.CardholderVerificationCapability4Code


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

## Value ISO20022.Catm005001.CashAccount40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prxy|ISO20022.Catm005001.ProxyAccountIdentification1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|Tp|ISO20022.Catm005001.CashAccountType2Choice||XmlElement()||
|+|Id|ISO20022.Catm005001.AccountIdentification4Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## Value ISO20022.Catm005001.CashAccountType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Catm005001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Catm005001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Value ISO20022.Catm005001.Check1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|ChckTp|String||XmlElement()||
|+|ChckTrckData2|ISO20022.Catm005001.TrackData2||XmlElement()||
|+|ChckCardNb|String||XmlElement()||
|+|ChckNb|String||XmlElement()||
|+|AcctNb|String||XmlElement()||
|+|BkId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ChckTrckData2))|

---

## Enum ISO20022.Catm005001.CheckType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERS|Int32||XmlEnum("""PERS""")||
||PAYR|Int32||XmlEnum("""PAYR""")||
||GOVC|Int32||XmlEnum("""GOVC""")||
||BUSI|Int32||XmlEnum("""BUSI""")||
||BANK|Int32||XmlEnum("""BANK""")||

---

## Value ISO20022.Catm005001.ClockSynchronisation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dely|DateTime||XmlElement()||
|+|SynctnSvr|global::System.Collections.Generic.List<ISO20022.Catm005001.NetworkParameters7>||XmlElement()||
|+|POITmZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SynctnSvr""",SynctnSvr),validElement(SynctnSvr))|

---

## Value ISO20022.Catm005001.CommunicationAddress9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlCtctInf|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|PstlAdr|ISO20022.Catm005001.PostalAddress22||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CstmrSvc""",CstmrSvc,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""Phne""",Phne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validElement(PstlAdr))|

---

## Value ISO20022.Catm005001.CommunicationCharacteristics5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PhysIntrfc|ISO20022.Catm005001.PhysicalInterfaceParameter1||XmlElement()||
|+|Params|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|Actv|String||XmlElement()||
|+|RmotPty|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ComTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PhysIntrfc),validElement(Params),validRequired("""RmotPty""",RmotPty))|

---

## Value ISO20022.Catm005001.Contact13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrefrdMtd|String||XmlElement()||
|+|Othr|global::System.Collections.Generic.List<ISO20022.Catm005001.OtherContact1>||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""MobNb""",MobNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""))|

---

## Value ISO20022.Catm005001.ContentInformationType38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SgndData|ISO20022.Catm005001.SignedData9||XmlElement()||
|+|AuthntcdData|ISO20022.Catm005001.AuthenticatedData10||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgndData),validElement(AuthntcdData))|

---

## Value ISO20022.Catm005001.ContentInformationType39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstdData|ISO20022.Catm005001.DigestedData6||XmlElement()||
|+|SgndData|ISO20022.Catm005001.SignedData9||XmlElement()||
|+|AuthntcdData|ISO20022.Catm005001.AuthenticatedData10||XmlElement()||
|+|EnvlpdData|ISO20022.Catm005001.EnvelopedData11||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DgstdData),validElement(SgndData),validElement(AuthntcdData),validElement(EnvlpdData))|

---

## Value ISO20022.Catm005001.ContentInformationType40


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EnvlpdData|ISO20022.Catm005001.EnvelopedData11||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EnvlpdData))|

---

## Enum ISO20022.Catm005001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Value ISO20022.Catm005001.CreditTransferContext1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctdCdtrAcct|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|CdtrAcct|ISO20022.Catm005001.CashAccount40||XmlElement()||
|+|Cdtr|ISO20022.Catm005001.PartyIdentification272||XmlElement()||
|+|PrtctdDbtrAcct|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|DbtrAcct|ISO20022.Catm005001.CashAccount40||XmlElement()||
|+|Dbtr|ISO20022.Catm005001.PartyIdentification272||XmlElement()||
|+|SysToNtfy|String||XmlElement()||
|+|WaitForNtfctnBfrEndg|String||XmlElement()||
|+|AutomtcNtfctnOfCshMvmnt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdCdtrAcct),validElement(CdtrAcct),validElement(Cdtr),validElement(PrtctdDbtrAcct),validElement(DbtrAcct),validElement(Dbtr))|

---

## Value ISO20022.Catm005001.CryptographicKey18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlMgmtInf|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericInformation1>||XmlElement()||
|+|KeyChckVal|String||XmlElement()||
|+|PrtctdCmpntWthAuthrsdAccs|global::System.Collections.Generic.List<ISO20022.Catm005001.ContentInformationType39>||XmlElement()||
|+|CmpntWthAuthrsdAccs|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericIdentification186>||XmlElement()||
|+|KeyVal|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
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

## Enum ISO20022.Catm005001.CryptographicKeyType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EDE4|Int32||XmlEnum("""EDE4""")||
||AES5|Int32||XmlEnum("""AES5""")||
||AES9|Int32||XmlEnum("""AES9""")||
||DKP9|Int32||XmlEnum("""DKP9""")||
||EDE3|Int32||XmlEnum("""EDE3""")||
||AES2|Int32||XmlEnum("""AES2""")||

---

## Value ISO20022.Catm005001.CustomerDevice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prvdr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.DataSetCategory10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TMSP|Int32||XmlEnum("""TMSP""")||
||CRTF|Int32||XmlEnum("""CRTF""")||
||TRPR|Int32||XmlEnum("""TRPR""")||
||SWPK|Int32||XmlEnum("""SWPK""")||
||SCPR|Int32||XmlEnum("""SCPR""")||
||MTOR|Int32||XmlEnum("""MTOR""")||
||MRPR|Int32||XmlEnum("""MRPR""")||
||MTMG|Int32||XmlEnum("""MTMG""")||
||APPR|Int32||XmlEnum("""APPR""")||
||AQPR|Int32||XmlEnum("""AQPR""")||

---

## Enum ISO20022.Catm005001.DataSetCategory19Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TPKG|Int32||XmlEnum("""TPKG""")||
||SPRP|Int32||XmlEnum("""SPRP""")||
||CONF|Int32||XmlEnum("""CONF""")||
||RPFL|Int32||XmlEnum("""RPFL""")||
||LOGF|Int32||XmlEnum("""LOGF""")||
||SAPR|Int32||XmlEnum("""SAPR""")||
||SACP|Int32||XmlEnum("""SACP""")||
||CRTF|Int32||XmlEnum("""CRTF""")||
||TRPR|Int32||XmlEnum("""TRPR""")||
||MRPR|Int32||XmlEnum("""MRPR""")||
||TMSP|Int32||XmlEnum("""TMSP""")||
||SWPK|Int32||XmlEnum("""SWPK""")||
||RPRT|Int32||XmlEnum("""RPRT""")||
||KMGT|Int32||XmlEnum("""KMGT""")||
||KDWL|Int32||XmlEnum("""KDWL""")||
||APSB|Int32||XmlEnum("""APSB""")||
||APPR|Int32||XmlEnum("""APPR""")||
||ACQP|Int32||XmlEnum("""ACQP""")||

---

## Enum ISO20022.Catm005001.DataSetCategory20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROB|Int32||XmlEnum("""PROB""")||
||SPRP|Int32||XmlEnum("""SPRP""")||
||SAPR|Int32||XmlEnum("""SAPR""")||
||RPFL|Int32||XmlEnum("""RPFL""")||
||CONF|Int32||XmlEnum("""CONF""")||
||MDFL|Int32||XmlEnum("""MDFL""")||
||CMRQ|Int32||XmlEnum("""CMRQ""")||
||LOGF|Int32||XmlEnum("""LOGF""")||
||CRTF|Int32||XmlEnum("""CRTF""")||
||TMSP|Int32||XmlEnum("""TMSP""")||
||PARA|Int32||XmlEnum("""PARA""")||
||VDPR|Int32||XmlEnum("""VDPR""")||
||TRPR|Int32||XmlEnum("""TRPR""")||
||STRP|Int32||XmlEnum("""STRP""")||
||SWPK|Int32||XmlEnum("""SWPK""")||
||SCPR|Int32||XmlEnum("""SCPR""")||
||MRPR|Int32||XmlEnum("""MRPR""")||
||MGTP|Int32||XmlEnum("""MGTP""")||
||DLGT|Int32||XmlEnum("""DLGT""")||
||AKCP|Int32||XmlEnum("""AKCP""")||
||TXCP|Int32||XmlEnum("""TXCP""")||
||APPR|Int32||XmlEnum("""APPR""")||
||AQPR|Int32||XmlEnum("""AQPR""")||

---

## Value ISO20022.Catm005001.DataSetIdentification11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.DateAndPlaceOfBirth1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtryOfBirth|String||XmlElement()||
|+|CityOfBirth|String||XmlElement()||
|+|PrvcOfBirth|String||XmlElement()||
|+|BirthDt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Catm005001.DeviceDisplayRequest6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DispOutpt|global::System.Collections.Generic.List<ISO20022.Catm005001.ActionMessage11>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""DispOutpt""",DispOutpt),validList("""DispOutpt""",DispOutpt),validElement(DispOutpt))|

---

## Value ISO20022.Catm005001.DeviceInitialisationCardReaderRequest6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DispOutpt|ISO20022.Catm005001.ActionMessage11||XmlElement()||
|+|MaxWtgTm|Decimal||XmlElement()||
|+|LeavCardFlg|String||XmlElement()||
|+|ForceNtryMd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|WarmRstFlg|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DispOutpt))|

---

## Value ISO20022.Catm005001.DeviceInputNotification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OutptCntt|ISO20022.Catm005001.ActionMessage11||XmlElement()||
|+|XchgId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OutptCntt))|

---

## Value ISO20022.Catm005001.DeviceInputRequest6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InptData|ISO20022.Catm005001.InputData6||XmlElement()||
|+|DispOutpt|ISO20022.Catm005001.ActionMessage11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InptData),validElement(DispOutpt))|

---

## Value ISO20022.Catm005001.DevicePlayResourceRequest1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TmgSlot|String||XmlElement()||
|+|Rsrc|ISO20022.Catm005001.ResourceContent1||XmlElement()||
|+|DispRsltn|String||XmlElement()||
|+|SoundVol|Decimal||XmlElement()||
|+|RsrcActn|String||XmlElement()||
|+|RspnMd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsrc))|

---

## Value ISO20022.Catm005001.DevicePoweroffCardReaderRequest6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DispOutpt|ISO20022.Catm005001.ActionMessage11||XmlElement()||
|+|PwrOffMaxWtgTm|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DispOutpt))|

---

## Value ISO20022.Catm005001.DevicePrintRequest6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OutptCntt|ISO20022.Catm005001.ActionMessage11||XmlElement()||
|+|ReqrdSgntrFlg|String||XmlElement()||
|+|IntgrtdPrtFlg|String||XmlElement()||
|+|RspnMd|String||XmlElement()||
|+|DocQlfr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OutptCntt))|

---

## Value ISO20022.Catm005001.DeviceRequest8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Catm005001.SupplementaryData1>||XmlElement()||
|+|InptNtfctn|ISO20022.Catm005001.DeviceInputNotification6||XmlElement()||
|+|TrnsmssnReq|ISO20022.Catm005001.DeviceTransmitMessageRequest2||XmlElement()||
|+|PwrOffCardRdrReq|ISO20022.Catm005001.DevicePoweroffCardReaderRequest6||XmlElement()||
|+|CardRdrAPDUReq|ISO20022.Catm005001.DeviceSendApplicationProtocolDataUnitCardReaderRequest1||XmlElement()||
|+|InitlstnCardRdrReq|ISO20022.Catm005001.DeviceInitialisationCardReaderRequest6||XmlElement()||
|+|ScrInptReq|ISO20022.Catm005001.DeviceSecureInputRequest6||XmlElement()||
|+|PlayRsrcReq|ISO20022.Catm005001.DevicePlayResourceRequest1||XmlElement()||
|+|PrtReq|ISO20022.Catm005001.DevicePrintRequest6||XmlElement()||
|+|InptReq|ISO20022.Catm005001.DeviceInputRequest6||XmlElement()||
|+|DispReq|ISO20022.Catm005001.DeviceDisplayRequest6||XmlElement()||
|+|SvcCntt|String||XmlElement()||
|+|Cntxt|ISO20022.Catm005001.PaymentContext30||XmlElement()||
|+|Envt|ISO20022.Catm005001.CardPaymentEnvironment81||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(InptNtfctn),validElement(TrnsmssnReq),validElement(PwrOffCardRdrReq),validElement(CardRdrAPDUReq),validElement(InitlstnCardRdrReq),validElement(ScrInptReq),validElement(PlayRsrcReq),validElement(PrtReq),validElement(InptReq),validElement(DispReq),validElement(Cntxt),validElement(Envt))|

---

## Value ISO20022.Catm005001.DeviceSecureInputRequest6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CrdhldrPIN|ISO20022.Catm005001.OnLinePIN11||XmlElement()||
|+|BeepKeyFlg|String||XmlElement()||
|+|MaxWtgTm|Decimal||XmlElement()||
|+|PINVrfctnMtd|String||XmlElement()||
|+|PINReqTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CrdhldrPIN))|

---

## Value ISO20022.Catm005001.DeviceSendApplicationProtocolDataUnitCardReaderRequest1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XpctdLngth|String||XmlElement()||
|+|Data|String||XmlElement()||
|+|Param2|String||XmlElement()||
|+|Param1|String||XmlElement()||
|+|Instr|String||XmlElement()||
|+|Clss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.DeviceTransmitMessageRequest2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgToSnd|String||XmlElement()||
|+|MaxWtgTm|Decimal||XmlElement()||
|+|MaxTrnsmssnTm|Decimal||XmlElement()||
|+|DstnAdr|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DstnAdr))|

---

## Value ISO20022.Catm005001.DigestedData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dgst|String||XmlElement()||
|+|NcpsltdCntt|ISO20022.Catm005001.EncapsulatedContent3||XmlElement()||
|+|DgstAlgo|ISO20022.Catm005001.AlgorithmIdentification36||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcpsltdCntt),validElement(DgstAlgo))|

---

## Value ISO20022.Catm005001.DirectDebitContext1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MndtRltdInf|ISO20022.Catm005001.MandateRelatedInformation17||XmlElement()||
|+|PrtctdCdtrAcct|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|CdtrAcct|ISO20022.Catm005001.CashAccount40||XmlElement()||
|+|Cdtr|ISO20022.Catm005001.PartyIdentification272||XmlElement()||
|+|PrtctdDbtrAcct|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|DbtrAcct|ISO20022.Catm005001.CashAccount40||XmlElement()||
|+|Dbtr|ISO20022.Catm005001.PartyIdentification272||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MndtRltdInf),validElement(PrtctdCdtrAcct),validElement(CdtrAcct),validElement(Cdtr),validElement(PrtctdDbtrAcct),validElement(DbtrAcct),validElement(Dbtr))|

---

## Value ISO20022.Catm005001.DisplayCapabilities4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LineWidth|Decimal||XmlElement()||
|+|NbOfLines|Decimal||XmlElement()||
|+|AvlblFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Dstn|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Dstn""",Dstn))|

---

## Type ISO20022.Catm005001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MntncDlgtnReq|ISO20022.Catm005001.MaintenanceDelegationRequestV11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MntncDlgtnReq))|

---

## Enum ISO20022.Catm005001.DocumentType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VCHR|Int32||XmlEnum("""VCHR""")||
||RPIN|Int32||XmlEnum("""RPIN""")||
||SRCP|Int32||XmlEnum("""SRCP""")||
||HRCP|Int32||XmlEnum("""HRCP""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||JNRL|Int32||XmlEnum("""JNRL""")||

---

## Value ISO20022.Catm005001.EncapsulatedContent3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cntt|String||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.EncryptedContent7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|String||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Catm005001.AlgorithmIdentification32||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CnttNcrptnAlgo))|

---

## Enum ISO20022.Catm005001.EncryptionFormat2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||I238|Int32||XmlEnum("""I238""")||
||TR34|Int32||XmlEnum("""TR34""")||
||TR31|Int32||XmlEnum("""TR31""")||

---

## Value ISO20022.Catm005001.EnvelopedData11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Catm005001.EncryptedContent7||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Catm005001.Recipient15Choice>||XmlElement()||
|+|OrgtrInf|ISO20022.Catm005001.OriginatorInformation1||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt),validElement(OrgtrInf))|

---

## Value ISO20022.Catm005001.ErrorAction5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ActnToPrc|String||XmlElement()||
|+|ActnRslt|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""ActnRslt""",ActnRslt))|

---

## Value ISO20022.Catm005001.ExchangeConfiguration10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XchgDclnd|String||XmlElement()||
|+|XchgFaild|String||XmlElement()||
|+|TmCond|ISO20022.Catm005001.ProcessTiming6||XmlElement()||
|+|ReTry|ISO20022.Catm005001.ProcessRetry3||XmlElement()||
|+|MaxAmt|Decimal||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|XchgPlcy|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TmCond),validElement(ReTry),validRequired("""XchgPlcy""",XchgPlcy))|

---

## Value ISO20022.Catm005001.ExchangeConfiguration9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TmCond|ISO20022.Catm005001.ProcessTiming6||XmlElement()||
|+|ReTry|ISO20022.Catm005001.ProcessRetry3||XmlElement()||
|+|MaxAmt|Decimal||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|XchgPlcy|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TmCond),validElement(ReTry),validRequired("""XchgPlcy""",XchgPlcy))|

---

## Enum ISO20022.Catm005001.ExchangePolicy2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BLCK|Int32||XmlEnum("""BLCK""")||
||NONE|Int32||XmlEnum("""NONE""")||
||CYCL|Int32||XmlEnum("""CYCL""")||
||TTLT|Int32||XmlEnum("""TTLT""")||
||NBLT|Int32||XmlEnum("""NBLT""")||
||AGRP|Int32||XmlEnum("""AGRP""")||
||ASAP|Int32||XmlEnum("""ASAP""")||
||IMMD|Int32||XmlEnum("""IMMD""")||
||ONDM|Int32||XmlEnum("""ONDM""")||

---

## Enum ISO20022.Catm005001.Exemption1Code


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

## Value ISO20022.Catm005001.ExternallyDefinedData5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|PrtctdVal|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|Val|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdVal))|

---

## Enum ISO20022.Catm005001.FinancialCapture1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BTCH|Int32||XmlEnum("""BTCH""")||
||COMP|Int32||XmlEnum("""COMP""")||
||AUTH|Int32||XmlEnum("""AUTH""")||

---

## Value ISO20022.Catm005001.GenericAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Catm005001.AccountSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Catm005001.GenericIdentification176


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3}"""))|

---

## Value ISO20022.Catm005001.GenericIdentification177


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Glctn|ISO20022.Catm005001.Geolocation1||XmlElement()||
|+|RmotAccs|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Glctn),validElement(RmotAccs),validPattern("""Ctry""",Ctry,"""[a-zA-Z]{2,3}"""))|

---

## Value ISO20022.Catm005001.GenericIdentification186


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Catm005001.GenericIdentification32


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ShrtNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.GenericIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.GenericIdentification48


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.GenericInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.GenericOrganisationIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Catm005001.OrganisationIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Catm005001.GenericPersonIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|ISO20022.Catm005001.PersonIdentificationSchemeName1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SchmeNm))|

---

## Value ISO20022.Catm005001.Geolocation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMCordints|ISO20022.Catm005001.GeolocationUTMCoordinates1||XmlElement()||
|+|GeogcCordints|ISO20022.Catm005001.GeolocationGeographicCoordinates1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UTMCordints),validElement(GeogcCordints))|

---

## Value ISO20022.Catm005001.GeolocationGeographicCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Long|String||XmlElement()||
|+|Lat|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.GeolocationUTMCoordinates1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTMNrthwrd|String||XmlElement()||
|+|UTMEstwrd|String||XmlElement()||
|+|UTMZone|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.HostCommunicationParameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcodgMd|String||XmlElement()||
|+|XchgMd|String||XmlElement()||
|+|PhysIntrfc|ISO20022.Catm005001.PhysicalInterfaceParameter1||XmlElement()||
|+|NtwkSvcPrvdr|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|Key|global::System.Collections.Generic.List<ISO20022.Catm005001.KEKIdentifier5>||XmlElement()||
|+|Adr|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|HstId|String||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PhysIntrfc),validElement(NtwkSvcPrvdr),validList("""Key""",Key),validElement(Key),validElement(Adr))|

---

## Enum ISO20022.Catm005001.InformationQualify1Code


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

## Enum ISO20022.Catm005001.InputCommand1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SIGN|Int32||XmlEnum("""SIGN""")||
||HTML|Int32||XmlEnum("""HTML""")||
||TXSG|Int32||XmlEnum("""TXSG""")||
||SITE|Int32||XmlEnum("""SITE""")||
||PSWD|Int32||XmlEnum("""PSWD""")||
||GMNE|Int32||XmlEnum("""GMNE""")||
||GFKY|Int32||XmlEnum("""GFKY""")||
||GCNF|Int32||XmlEnum("""GCNF""")||
||GAKY|Int32||XmlEnum("""GAKY""")||
||DGSG|Int32||XmlEnum("""DGSG""")||
||DCSG|Int32||XmlEnum("""DCSG""")||

---

## Value ISO20022.Catm005001.InputData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MenuBckFlg|String||XmlElement()||
|+|DsblVldFlg|String||XmlElement()||
|+|DsblCrrctFlg|String||XmlElement()||
|+|DsblCclFlg|String||XmlElement()||
|+|GblCrrctnFlg|String||XmlElement()||
|+|BeepKeyFlg|String||XmlElement()||
|+|WaitUsrVldtnFlg|String||XmlElement()||
|+|ImdtRspnFlg|String||XmlElement()||
|+|InptTxt|ISO20022.Catm005001.ActionMessage11||XmlElement()||
|+|MaxInptTm|Decimal||XmlElement()||
|+|NtfyCardInptFlg|String||XmlElement()||
|+|InptCmd|String||XmlElement()||
|+|InfQlfr|String||XmlElement()||
|+|DvcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InptTxt))|

---

## Value ISO20022.Catm005001.IssuerAndSerialNumber2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Catm005001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Value ISO20022.Catm005001.KEK9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catm005001.AlgorithmIdentification32||XmlElement()||
|+|KEKId|ISO20022.Catm005001.KEKIdentifier7||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Catm005001.KEKIdentifier5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fctn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Tp|String||XmlElement()||
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.KEKIdentifier7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.KeyTransport10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Catm005001.AlgorithmIdentification35||XmlElement()||
|+|RcptId|ISO20022.Catm005001.Recipient13Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Catm005001.KeyUsage1Code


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

## Value ISO20022.Catm005001.LocalDateTime1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UTCOffset|Decimal||XmlElement()||
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.LocationCategory3Code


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

## Enum ISO20022.Catm005001.LocationCategory4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VIRT|Int32||XmlEnum("""VIRT""")||
||FIXD|Int32||XmlEnum("""FIXD""")||
||NMDC|Int32||XmlEnum("""NMDC""")||
||ABRD|Int32||XmlEnum("""ABRD""")||

---

## Value ISO20022.Catm005001.LoyaltyAccount3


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Catm005001.LoyaltyHandling1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REQU|Int32||XmlEnum("""REQU""")||
||PROP|Int32||XmlEnum("""PROP""")||
||PRCS|Int32||XmlEnum("""PRCS""")||
||DENY|Int32||XmlEnum("""DENY""")||
||ALLO|Int32||XmlEnum("""ALLO""")||

---

## Value ISO20022.Catm005001.MaintenanceDelegateAction10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Actn|global::System.Collections.Generic.List<ISO20022.Catm005001.TMSAction13>||XmlElement()||
|+|AddtlInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ReTry|ISO20022.Catm005001.ProcessRetry3||XmlElement()||
|+|DataSetId|ISO20022.Catm005001.DataSetIdentification11||XmlElement()||
|+|TMSPrtcolVrsn|String||XmlElement()||
|+|TMSPrtcol|String||XmlElement()||
|+|TMRmotAccs|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|PrdcActn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Actn""",Actn),validElement(Actn),validElement(ReTry),validElement(DataSetId),validElement(TMRmotAccs))|

---

## Value ISO20022.Catm005001.MaintenanceDelegation19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ParamDataSet|ISO20022.Catm005001.AcceptorConfigurationDataSet6||XmlElement()||
|+|SmmtrcKey|global::System.Collections.Generic.List<ISO20022.Catm005001.KEKIdentifier5>||XmlElement()||
|+|POIIdAssoctn|global::System.Collections.Generic.List<ISO20022.Catm005001.MaintenanceIdentificationAssociation1>||XmlElement()||
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DlgtnScpDef|String||XmlElement()||
|+|DlgtnScpId|String||XmlElement()||
|+|DlgtdActn|ISO20022.Catm005001.MaintenanceDelegateAction10||XmlElement()||
|+|POISubset|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PrtlDlgtn|String||XmlElement()||
|+|MntncSvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DlgtnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ParamDataSet),validList("""SmmtrcKey""",SmmtrcKey),validElement(SmmtrcKey),validList("""POIIdAssoctn""",POIIdAssoctn),validElement(POIIdAssoctn),validElement(DlgtdActn),validRequired("""MntncSvc""",MntncSvc))|

---

## Value ISO20022.Catm005001.MaintenanceDelegationRequest11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ReqdDlgtn|global::System.Collections.Generic.List<ISO20022.Catm005001.MaintenanceDelegation19>||XmlElement()||
|+|TMChllngVal|String||XmlElement()||
|+|TMDtTm|DateTime||XmlElement()||
|+|MstrTMId|ISO20022.Catm005001.GenericIdentification176||XmlElement()||
|+|TMId|ISO20022.Catm005001.GenericIdentification176||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""ReqdDlgtn""",ReqdDlgtn),validList("""ReqdDlgtn""",ReqdDlgtn),validElement(ReqdDlgtn),validElement(MstrTMId),validElement(TMId))|

---

## Entity ISO20022.Catm005001.MaintenanceDelegationRequestV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catm005001.ContentInformationType38||XmlElement()||
|#|MntncDlgtnReq|ISO20022.Catm005001.MaintenanceDelegationRequest11||XmlElement()||
|#|Hdr|ISO20022.Catm005001.TMSHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(MntncDlgtnReq),validElement(Hdr))|

---

## Value ISO20022.Catm005001.MaintenanceIdentificationAssociation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TMId|String||XmlElement()||
|+|MstrTMId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.MandateRelatedInformation17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctdMndtImg|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|MndtImg|String||XmlElement()||
|+|DtOfSgntr|DateTime||XmlElement()||
|+|MndtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdMndtImg))|

---

## Value ISO20022.Catm005001.MemoryCharacteristics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Unit|String||XmlElement()||
|+|FreeSz|Decimal||XmlElement()||
|+|TtlSz|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.MemoryUnit1Code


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

## Value ISO20022.Catm005001.MerchantConfigurationParameters6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrParams|String||XmlElement()||
|+|OffsetEnd|Decimal||XmlElement()||
|+|OffsetStart|Decimal||XmlElement()||
|+|OthrParamsLngth|Decimal||XmlElement()||
|+|Prxy|ISO20022.Catm005001.NetworkParameters8||XmlElement()||
|+|ParamFrmtIdr|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|MrchntId|String||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy))|

---

## Value ISO20022.Catm005001.MerchantToken2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TknInittdInd|String||XmlElement()||
|+|TknAssrncMtd|String||XmlElement()||
|+|TknAssrncData|String||XmlElement()||
|+|TknAssrncLvl|Decimal||XmlElement()||
|+|TknRqstr|ISO20022.Catm005001.PaymentTokenIdentifiers1||XmlElement()||
|+|TknChrtc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TknXpryDt|String||XmlElement()||
|+|Tkn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""TknAssrncMtd""",TknAssrncMtd,"""[0-9]{1,2)"""),validElement(TknRqstr))|

---

## Enum ISO20022.Catm005001.MessageFunction47Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ATAF|Int32||XmlEnum("""ATAF""")||
||TRPQ|Int32||XmlEnum("""TRPQ""")||
||NFRQ|Int32||XmlEnum("""NFRQ""")||
||TRNA|Int32||XmlEnum("""TRNA""")||
||DCAV|Int32||XmlEnum("""DCAV""")||
||RVRA|Int32||XmlEnum("""RVRA""")||
||DCCQ|Int32||XmlEnum("""DCCQ""")||
||FCMV|Int32||XmlEnum("""FCMV""")||
||AUTQ|Int32||XmlEnum("""AUTQ""")||
||FRVA|Int32||XmlEnum("""FRVA""")||
||BTCH|Int32||XmlEnum("""BTCH""")||
||CCAV|Int32||XmlEnum("""CCAV""")||
||RCLQ|Int32||XmlEnum("""RCLQ""")||
||DGNP|Int32||XmlEnum("""DGNP""")||
||CMPV|Int32||XmlEnum("""CMPV""")||
||CCAQ|Int32||XmlEnum("""CCAQ""")||
||FAUQ|Int32||XmlEnum("""FAUQ""")||

---

## Value ISO20022.Catm005001.MessageItemCondition2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Cond|String||XmlElement()||
|+|ItmId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.MessageItemCondition2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LMNV|Int32||XmlEnum("""LMNV""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||COPY|Int32||XmlEnum("""COPY""")||
||IFAV|Int32||XmlEnum("""IFAV""")||
||ALWV|Int32||XmlEnum("""ALWV""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||CFVL|Int32||XmlEnum("""CFVL""")||
||MNDT|Int32||XmlEnum("""MNDT""")||

---

## Value ISO20022.Catm005001.MobileData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtctdMobData|ISO20022.Catm005001.ContentInformationType40||XmlElement()||
|+|SnstvMobData|ISO20022.Catm005001.SensitiveMobileData1||XmlElement()||
|+|Glctn|ISO20022.Catm005001.Geolocation1||XmlElement()||
|+|MobMskdMSISDN|String||XmlElement()||
|+|MobNtwkCd|String||XmlElement()||
|+|MobCtryCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtctdMobData),validElement(SnstvMobData),validElement(Glctn),validPattern("""MobNtwkCd""",MobNtwkCd,"""[0-9]{2,3)"""),validPattern("""MobCtryCd""",MobCtryCd,"""[a-zA-Z]{2,3)"""))|

---

## Enum ISO20022.Catm005001.NamePrefix2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MIKS|Int32||XmlEnum("""MIKS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MADM|Int32||XmlEnum("""MADM""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Catm005001.NetworkParameters7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyPrfl|String||XmlElement()||
|+|ClntCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvrCertIdr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SvrCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AccsCd|String||XmlElement()||
|+|UsrNm|String||XmlElement()||
|+|Adr|global::System.Collections.Generic.List<ISO20022.Catm005001.NetworkParameters9>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Adr""",Adr),validList("""Adr""",Adr),validElement(Adr))|

---

## Value ISO20022.Catm005001.NetworkParameters8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Accs|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Accs))|

---

## Value ISO20022.Catm005001.NetworkParameters9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdrVal|String||XmlElement()||
|+|NtwkTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.NetworkType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PSTN|Int32||XmlEnum("""PSTN""")||
||IPNW|Int32||XmlEnum("""IPNW""")||

---

## Enum ISO20022.Catm005001.NetworkType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTTP|Int32||XmlEnum("""HTTP""")||
||SCK4|Int32||XmlEnum("""SCK4""")||
||SCK5|Int32||XmlEnum("""SCK5""")||

---

## Enum ISO20022.Catm005001.NonFinancialRequestType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INSM|Int32||XmlEnum("""INSM""")||
||ADDR|Int32||XmlEnum("""ADDR""")||
||TOKN|Int32||XmlEnum("""TOKN""")||
||RISK|Int32||XmlEnum("""RISK""")||
||PARQ|Int32||XmlEnum("""PARQ""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Catm005001.OnLineCapability1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SMON|Int32||XmlEnum("""SMON""")||
||ONLN|Int32||XmlEnum("""ONLN""")||
||OFLN|Int32||XmlEnum("""OFLN""")||

---

## Value ISO20022.Catm005001.OnLinePIN11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInpt|String||XmlElement()||
|+|PINFrmt|String||XmlElement()||
|+|NcrptdPINBlck|ISO20022.Catm005001.ContentInformationType40||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdPINBlck))|

---

## Value ISO20022.Catm005001.Organisation26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegdIdr|String||XmlElement()||
|+|MrchntCtgyCd|String||XmlElement()||
|+|CtryCd|String||XmlElement()||
|+|Adr|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtryCd""",CtryCd,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Catm005001.Organisation41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeData|String||XmlElement()||
|+|LctnAndCtct|ISO20022.Catm005001.CommunicationAddress9||XmlElement()||
|+|LctnCtgy|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
|+|Id|ISO20022.Catm005001.GenericIdentification32||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LctnAndCtct),validElement(Id))|

---

## Value ISO20022.Catm005001.OrganisationIdentification39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericOrganisationIdentification3>||XmlElement()||
|+|LEI|String||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Catm005001.OrganisationIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Catm005001.OriginatorInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.OtherContact1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|ChanlTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.OutputBarcode2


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

## Enum ISO20022.Catm005001.OutputFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Enum ISO20022.Catm005001.OutputFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||SREF|Int32||XmlEnum("""SREF""")||
||MREF|Int32||XmlEnum("""MREF""")||
||MENT|Int32||XmlEnum("""MENT""")||
||BARC|Int32||XmlEnum("""BARC""")||

---

## Enum ISO20022.Catm005001.PINFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ISO5|Int32||XmlEnum("""ISO5""")||
||ISO4|Int32||XmlEnum("""ISO4""")||
||ISO3|Int32||XmlEnum("""ISO3""")||
||ISO2|Int32||XmlEnum("""ISO2""")||
||ISO1|Int32||XmlEnum("""ISO1""")||
||ISO0|Int32||XmlEnum("""ISO0""")||

---

## Enum ISO20022.Catm005001.PINRequestType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PIVO|Int32||XmlEnum("""PIVO""")||
||PIAV|Int32||XmlEnum("""PIAV""")||
||PIAE|Int32||XmlEnum("""PIAE""")||

---

## Enum ISO20022.Catm005001.POICommunicationType2Code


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

## Enum ISO20022.Catm005001.POIComponentAssessment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EVAL|Int32||XmlEnum("""EVAL""")||
||CERT|Int32||XmlEnum("""CERT""")||
||APPL|Int32||XmlEnum("""APPL""")||

---

## Enum ISO20022.Catm005001.POIComponentStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DACT|Int32||XmlEnum("""DACT""")||
||OPER|Int32||XmlEnum("""OPER""")||
||OUTD|Int32||XmlEnum("""OUTD""")||
||WAIT|Int32||XmlEnum("""WAIT""")||

---

## Enum ISO20022.Catm005001.POIComponentType7Code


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

## Value ISO20022.Catm005001.PackageType5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PackgBlck|global::System.Collections.Generic.List<ISO20022.Catm005001.ExternallyDefinedData5>||XmlElement()||
|+|OffsetEnd|Decimal||XmlElement()||
|+|OffsetStart|Decimal||XmlElement()||
|+|PackgLngth|Decimal||XmlElement()||
|+|PackgId|ISO20022.Catm005001.GenericIdentification176||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PackgBlck""",PackgBlck),validElement(PackgBlck),validElement(PackgId))|

---

## Value ISO20022.Catm005001.Parameter12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.Parameter16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OIDCrvNm|String||XmlElement()||
|+|TrlrFld|Decimal||XmlElement()||
|+|SaltLngth|Decimal||XmlElement()||
|+|MskGnrtrAlgo|ISO20022.Catm005001.AlgorithmIdentification34||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Catm005001.Parameter17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Catm005001.AlgorithmIdentification34||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Catm005001.Parameter18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.Party52Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrvtId|ISO20022.Catm005001.PersonIdentification18||XmlElement()||
|+|OrgId|ISO20022.Catm005001.OrganisationIdentification39||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## Value ISO20022.Catm005001.PartyIdentification272


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtctDtls|ISO20022.Catm005001.Contact13||XmlElement()||
|+|CtryOfRes|String||XmlElement()||
|+|Id|ISO20022.Catm005001.Party52Choice||XmlElement()||
|+|PstlAdr|ISO20022.Catm005001.PostalAddress27||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctDtls),validPattern("""CtryOfRes""",CtryOfRes,"""[A-Z]{2,2)"""),validElement(Id),validElement(PstlAdr))|

---

## Enum ISO20022.Catm005001.PartyType15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PSNG|Int32||XmlEnum("""PSNG""")||
||PSYS|Int32||XmlEnum("""PSYS""")||
||PGRP|Int32||XmlEnum("""PGRP""")||

---

## Enum ISO20022.Catm005001.PartyType33Code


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

## Enum ISO20022.Catm005001.PartyType3Code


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

## Enum ISO20022.Catm005001.PartyType4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAXH|Int32||XmlEnum("""TAXH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACCP|Int32||XmlEnum("""ACCP""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Enum ISO20022.Catm005001.PartyType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SALE|Int32||XmlEnum("""SALE""")||
||TMGT|Int32||XmlEnum("""TMGT""")||
||PCPT|Int32||XmlEnum("""PCPT""")||
||ITAG|Int32||XmlEnum("""ITAG""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Catm005001.PaymentCard35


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
|+|PlainCardData|ISO20022.Catm005001.PlainCardData22||XmlElement()||
|+|PrvtCardData|String||XmlElement()||
|+|PrtctdCardData|ISO20022.Catm005001.ContentInformationType40||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CardCcyCd""",CardCcyCd,"""[a-zA-Z0-9]{3)"""),validPattern("""IssrBIN""",IssrBIN,"""[0-9]{1,15)"""),validElement(PlainCardData),validElement(PrtctdCardData))|

---

## Value ISO20022.Catm005001.PaymentContext29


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

## Value ISO20022.Catm005001.PaymentContext30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DrctDbtCntxt|ISO20022.Catm005001.DirectDebitContext1||XmlElement()||
|+|CdtTrfCntxt|ISO20022.Catm005001.CreditTransferContext1||XmlElement()||
|+|SaleCntxt|ISO20022.Catm005001.SaleContext4||XmlElement()||
|+|PmtCntxt|ISO20022.Catm005001.PaymentContext29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DrctDbtCntxt),validElement(CdtTrfCntxt),validElement(SaleCntxt),validElement(PmtCntxt))|

---

## Value ISO20022.Catm005001.PaymentTerminalParameters8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrParams|String||XmlElement()||
|+|OffsetEnd|Decimal||XmlElement()||
|+|OffsetStart|Decimal||XmlElement()||
|+|OthrParamsLngth|Decimal||XmlElement()||
|+|LclDtTm|global::System.Collections.Generic.List<ISO20022.Catm005001.LocalDateTime1>||XmlElement()||
|+|TmZoneLine|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ClckSynctn|ISO20022.Catm005001.ClockSynchronisation3||XmlElement()||
|+|ParamFrmtIdr|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|VndrId|String||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclDtTm""",LclDtTm),validElement(LclDtTm),validElement(ClckSynctn))|

---

## Value ISO20022.Catm005001.PaymentTokenIdentifiers1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RqstrId|String||XmlElement()||
|+|PrvdrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.PersonIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericIdentification4>||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Catm005001.DateAndPlaceOfBirth1||XmlElement()||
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

## Value ISO20022.Catm005001.PersonIdentification18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Othr|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericPersonIdentification2>||XmlElement()||
|+|DtAndPlcOfBirth|ISO20022.Catm005001.DateAndPlaceOfBirth1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Othr""",Othr),validElement(Othr),validElement(DtAndPlcOfBirth))|

---

## Value ISO20022.Catm005001.PersonIdentificationSchemeName1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Catm005001.PhysicalInterfaceParameter1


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

## Value ISO20022.Catm005001.PlainCardData17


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

## Value ISO20022.Catm005001.PlainCardData22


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

## Value ISO20022.Catm005001.PointOfInteraction15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cmpnt|global::System.Collections.Generic.List<ISO20022.Catm005001.PointOfInteractionComponent17>||XmlElement()||
|+|TermnlIntgtn|String||XmlElement()||
|+|TmZone|String||XmlElement()||
|+|Cpblties|ISO20022.Catm005001.PointOfInteractionCapabilities9||XmlElement()||
|+|GrpId|String||XmlElement()||
|+|SysNm|String||XmlElement()||
|+|Id|ISO20022.Catm005001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Cmpnt""",Cmpnt),validElement(Cmpnt),validElement(Cpblties),validElement(Id))|

---

## Value ISO20022.Catm005001.PointOfInteractionCapabilities9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgCpblties|global::System.Collections.Generic.List<ISO20022.Catm005001.DisplayCapabilities4>||XmlElement()||
|+|OnLineCpblties|String||XmlElement()||
|+|CardCaptrCpbl|String||XmlElement()||
|+|MxScrptLngth|Decimal||XmlElement()||
|+|ApprvlCdLngth|Decimal||XmlElement()||
|+|PINLngthCpblties|Decimal||XmlElement()||
|+|CrdhldrVrfctnCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
|+|CardRdngCpblties|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MsgCpblties""",MsgCpblties),validElement(MsgCpblties))|

---

## Value ISO20022.Catm005001.PointOfInteractionComponent17


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrbVal|String||XmlElement()||
|+|Packg|global::System.Collections.Generic.List<ISO20022.Catm005001.PackageType5>||XmlElement()||
|+|Assmnt|global::System.Collections.Generic.List<ISO20022.Catm005001.PointOfInteractionComponentAssessment1>||XmlElement()||
|+|Chrtcs|ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10||XmlElement()||
|+|StdCmplc|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericIdentification48>||XmlElement()||
|+|Sts|ISO20022.Catm005001.PointOfInteractionComponentStatus3||XmlElement()||
|+|Id|ISO20022.Catm005001.PointOfInteractionComponentIdentification2||XmlElement()||
|+|SubTpInf|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Packg""",Packg),validElement(Packg),validList("""Assmnt""",Assmnt),validElement(Assmnt),validElement(Chrtcs),validList("""StdCmplc""",StdCmplc),validElement(StdCmplc),validElement(Sts),validElement(Id))|

---

## Value ISO20022.Catm005001.PointOfInteractionComponentAssessment1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|String||XmlElement()||
|+|XprtnDt|DateTime||XmlElement()||
|+|DlvryDt|DateTime||XmlElement()||
|+|Assgnr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Assgnr""",Assgnr))|

---

## Value ISO20022.Catm005001.PointOfInteractionComponentCharacteristics10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyElmt|global::System.Collections.Generic.List<ISO20022.Catm005001.CryptographicKey18>||XmlElement()||
|+|SbcbrIdntyMdls|Decimal||XmlElement()||
|+|SctyAccsMdls|Decimal||XmlElement()||
|+|Com|global::System.Collections.Generic.List<ISO20022.Catm005001.CommunicationCharacteristics5>||XmlElement()||
|+|Mmry|global::System.Collections.Generic.List<ISO20022.Catm005001.MemoryCharacteristics1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SctyElmt""",SctyElmt),validElement(SctyElmt),validList("""Com""",Com),validElement(Com),validList("""Mmry""",Mmry),validElement(Mmry))|

---

## Value ISO20022.Catm005001.PointOfInteractionComponentIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|PrvdrId|String||XmlElement()||
|+|ItmNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.PointOfInteractionComponentStatus3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XpryDt|DateTime||XmlElement()||
|+|Sts|String||XmlElement()||
|+|VrsnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Catm005001.PostalAddress22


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

## Value ISO20022.Catm005001.PostalAddress27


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
|+|AdrTp|ISO20022.Catm005001.AddressType3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validListMax("""AdrLine""",AdrLine,7),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(AdrTp))|

---

## Enum ISO20022.Catm005001.PreferredContactMethod2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHON|Int32||XmlEnum("""PHON""")||
||ONLI|Int32||XmlEnum("""ONLI""")||
||CELL|Int32||XmlEnum("""CELL""")||
||LETT|Int32||XmlEnum("""LETT""")||
||FAXX|Int32||XmlEnum("""FAXX""")||
||MAIL|Int32||XmlEnum("""MAIL""")||

---

## Value ISO20022.Catm005001.ProcessRetry3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfTm|String||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|Dely|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dely""",Dely,"""[0-9]{1,9)"""))|

---

## Value ISO20022.Catm005001.ProcessTiming5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfTm|String||XmlElement()||
|+|MaxNb|Decimal||XmlElement()||
|+|Prd|String||XmlElement()||
|+|EndTm|DateTime||XmlElement()||
|+|StartTm|DateTime||XmlElement()||
|+|WtgTm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prd""",Prd,"""[0-9]{1,9)"""),validPattern("""WtgTm""",WtgTm,"""[0-9]{1,9)"""))|

---

## Value ISO20022.Catm005001.ProcessTiming6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnitOfTm|String||XmlElement()||
|+|Prd|String||XmlElement()||
|+|EndTm|DateTime||XmlElement()||
|+|StartTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Prd""",Prd,"""[0-9]{1,9)"""))|

---

## Enum ISO20022.Catm005001.ProcessingPosition2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFO|Int32||XmlEnum("""INFO""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||WITH|Int32||XmlEnum("""WITH""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Catm005001.ProxyAccountIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Catm005001.ProxyAccountType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Catm005001.ProxyAccountType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Enum ISO20022.Catm005001.QRCodeEncodingMode1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NUME|Int32||XmlEnum("""NUME""")||
||KANJ|Int32||XmlEnum("""KANJ""")||
||BINA|Int32||XmlEnum("""BINA""")||
||ALFA|Int32||XmlEnum("""ALFA""")||

---

## Enum ISO20022.Catm005001.QRCodeErrorCorrection1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||L007|Int32||XmlEnum("""L007""")||
||H030|Int32||XmlEnum("""H030""")||
||Q025|Int32||XmlEnum("""Q025""")||
||M015|Int32||XmlEnum("""M015""")||

---

## Value ISO20022.Catm005001.Recipient13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SbjtKeyIdr|String||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Catm005001.IssuerAndSerialNumber2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IssrAndSrlNb),validChoice(SbjtKeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Catm005001.Recipient15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Catm005001.KEKIdentifier7||XmlElement()||
|+|KEK|ISO20022.Catm005001.KEK9||XmlElement()||
|+|KeyTrnsprt|ISO20022.Catm005001.KeyTransport10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Enum ISO20022.Catm005001.ReconciliationCriteria1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||GRUP|Int32||XmlEnum("""GRUP""")||
||PROF|Int32||XmlEnum("""PROF""")||
||BRND|Int32||XmlEnum("""BRND""")||

---

## Value ISO20022.Catm005001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.ResourceAction1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STOS|Int32||XmlEnum("""STOS""")||
||DVOL|Int32||XmlEnum("""DVOL""")||
||RESU|Int32||XmlEnum("""RESU""")||
||LOOP|Int32||XmlEnum("""LOOP""")||
||STAS|Int32||XmlEnum("""STAS""")||
||PAUS|Int32||XmlEnum("""PAUS""")||

---

## Value ISO20022.Catm005001.ResourceContent1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsrcRef|String||XmlElement()||
|+|Lang|String||XmlElement()||
|+|RsrcFrmt|String||XmlElement()||
|+|RsrcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.ResourceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||URLI|Int32||XmlEnum("""URLI""")||
||TEXT|Int32||XmlEnum("""TEXT""")||

---

## Enum ISO20022.Catm005001.ResponseMode2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PEND|Int32||XmlEnum("""PEND""")||
||NREQ|Int32||XmlEnum("""NREQ""")||
||IMMD|Int32||XmlEnum("""IMMD""")||
||SEND|Int32||XmlEnum("""SEND""")||

---

## Enum ISO20022.Catm005001.RetailerMessage1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SASP|Int32||XmlEnum("""SASP""")||
||SASQ|Int32||XmlEnum("""SASQ""")||
||SFSP|Int32||XmlEnum("""SFSP""")||
||SFSQ|Int32||XmlEnum("""SFSQ""")||
||SFRQ|Int32||XmlEnum("""SFRQ""")||
||SFRP|Int32||XmlEnum("""SFRP""")||
||SARP|Int32||XmlEnum("""SARP""")||
||SARQ|Int32||XmlEnum("""SARQ""")||
||SSRJ|Int32||XmlEnum("""SSRJ""")||
||SSMR|Int32||XmlEnum("""SSMR""")||
||SSMQ|Int32||XmlEnum("""SSMQ""")||
||SSEN|Int32||XmlEnum("""SSEN""")||
||SDDP|Int32||XmlEnum("""SDDP""")||
||SDDR|Int32||XmlEnum("""SDDR""")||
||SAAP|Int32||XmlEnum("""SAAP""")||
||SAAQ|Int32||XmlEnum("""SAAQ""")||
||SSAB|Int32||XmlEnum("""SSAB""")||

---

## Value ISO20022.Catm005001.RetailerSaleEnvironment2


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

## Enum ISO20022.Catm005001.RetailerService2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FSCQ|Int32||XmlEnum("""FSCQ""")||
||FSAQ|Int32||XmlEnum("""FSAQ""")||
||FSEQ|Int32||XmlEnum("""FSEQ""")||
||FSVQ|Int32||XmlEnum("""FSVQ""")||
||FSLQ|Int32||XmlEnum("""FSLQ""")||
||FSBQ|Int32||XmlEnum("""FSBQ""")||
||FSIQ|Int32||XmlEnum("""FSIQ""")||
||FSRQ|Int32||XmlEnum("""FSRQ""")||
||FSPQ|Int32||XmlEnum("""FSPQ""")||

---

## Enum ISO20022.Catm005001.RetailerService8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DINO|Int32||XmlEnum("""DINO""")||
||DCOQ|Int32||XmlEnum("""DCOQ""")||
||DCPQ|Int32||XmlEnum("""DCPQ""")||
||DCAQ|Int32||XmlEnum("""DCAQ""")||
||DCIQ|Int32||XmlEnum("""DCIQ""")||
||DSIQ|Int32||XmlEnum("""DSIQ""")||
||DSOQ|Int32||XmlEnum("""DSOQ""")||
||DPRQ|Int32||XmlEnum("""DPRQ""")||
||DINQ|Int32||XmlEnum("""DINQ""")||
||DDYQ|Int32||XmlEnum("""DDYQ""")||

---

## Enum ISO20022.Catm005001.SaleCapabilities1Code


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

## Enum ISO20022.Catm005001.SaleCapabilities2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CUIN|Int32||XmlEnum("""CUIN""")||
||CHIN|Int32||XmlEnum("""CHIN""")||

---

## Value ISO20022.Catm005001.SaleContext4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlSaleData|String||XmlElement()||
|+|SaleTknScp|String||XmlElement()||
|+|AllwdNtryMd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ReuseCardDataFlg|String||XmlElement()||
|+|ForceOnlnFlg|String||XmlElement()||
|+|RmngAmt|Decimal||XmlElement()||
|+|SpltPmt|String||XmlElement()||
|+|SpnsrdMrchnt|global::System.Collections.Generic.List<ISO20022.Catm005001.Organisation26>||XmlElement()||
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

## Value ISO20022.Catm005001.SaleToPOIProtocolParameter3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XtrnlyTpSpprtd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AllwdSaleDvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AllwdPOISvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AllwdPOIMsg|global::System.Collections.Generic.List<String>||XmlElement()||
|+|AllwdSaleMsg|global::System.Collections.Generic.List<String>||XmlElement()||
|+|SaleId|String||XmlElement()||
|+|MrchntPOIId|String||XmlElement()||
|+|HstId|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|MrchntId|ISO20022.Catm005001.Organisation26||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MrchntId))|

---

## Enum ISO20022.Catm005001.SaleTokenScope1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SNGL|Int32||XmlEnum("""SNGL""")||
||MULT|Int32||XmlEnum("""MULT""")||

---

## Value ISO20022.Catm005001.SecurityParameters16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctyElmt|global::System.Collections.Generic.List<ISO20022.Catm005001.CryptographicKey18>||XmlElement()||
|+|TMChllng|String||XmlElement()||
|+|POIChllng|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SctyElmt""",SctyElmt),validElement(SctyElmt))|

---

## Value ISO20022.Catm005001.SensitiveMobileData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IMEI|String||XmlElement()||
|+|IMSI|String||XmlElement()||
|+|MSISDN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IMEI""",IMEI,"""[0-9]{1,35)"""),validPattern("""IMSI""",IMSI,"""[0-9]{1,35)"""),validPattern("""MSISDN""",MSISDN,"""[0-9]{1,35)"""))|

---

## Value ISO20022.Catm005001.ServiceProviderParameters4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NonFinActnSpprtd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Hst|global::System.Collections.Generic.List<ISO20022.Catm005001.AcquirerHostConfiguration10>||XmlElement()||
|+|ApplId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|SvcPrvdrId|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericIdentification176>||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Hst""",Hst),validElement(Hst),validRequired("""SvcPrvdrId""",SvcPrvdrId),validList("""SvcPrvdrId""",SvcPrvdrId),validElement(SvcPrvdrId))|

---

## Value ISO20022.Catm005001.SignedData9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgnr|global::System.Collections.Generic.List<ISO20022.Catm005001.Signer8>||XmlElement()||
|+|Cert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|NcpsltdCntt|ISO20022.Catm005001.EncapsulatedContent3||XmlElement()||
|+|DgstAlgo|global::System.Collections.Generic.List<ISO20022.Catm005001.AlgorithmIdentification36>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Sgnr""",Sgnr),validElement(Sgnr),validElement(NcpsltdCntt),validList("""DgstAlgo""",DgstAlgo),validElement(DgstAlgo))|

---

## Value ISO20022.Catm005001.Signer8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sgntr|String||XmlElement()||
|+|SgntrAlgo|ISO20022.Catm005001.AlgorithmIdentification33||XmlElement()||
|+|SgndAttrbts|global::System.Collections.Generic.List<ISO20022.Catm005001.GenericInformation1>||XmlElement()||
|+|DgstAlgo|ISO20022.Catm005001.AlgorithmIdentification36||XmlElement()||
|+|SgnrId|ISO20022.Catm005001.Recipient13Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SgntrAlgo),validList("""SgndAttrbts""",SgndAttrbts),validElement(SgndAttrbts),validElement(DgstAlgo),validElement(SgnrId))|

---

## Enum ISO20022.Catm005001.SoundFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEXT|Int32||XmlEnum("""TEXT""")||
||SNDR|Int32||XmlEnum("""SNDR""")||
||MSGR|Int32||XmlEnum("""MSGR""")||

---

## Value ISO20022.Catm005001.StoredValueAccount2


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

## Enum ISO20022.Catm005001.StoredValueAccountType1Code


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

## Value ISO20022.Catm005001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Catm005001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Catm005001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.SupportedPaymentOption2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PINQ|Int32||XmlEnum("""PINQ""")||
||INSI|Int32||XmlEnum("""INSI""")||
||MSRV|Int32||XmlEnum("""MSRV""")||
||PART|Int32||XmlEnum("""PART""")||

---

## Value ISO20022.Catm005001.TMSAction13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DvcReq|ISO20022.Catm005001.DeviceRequest8||XmlElement()||
|+|MsgItm|global::System.Collections.Generic.List<ISO20022.Catm005001.MessageItemCondition2>||XmlElement()||
|+|AddtlInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ErrActn|global::System.Collections.Generic.List<ISO20022.Catm005001.ErrorAction5>||XmlElement()||
|+|KeyNcphrmntCert|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TMChllng|String||XmlElement()||
|+|TmCond|ISO20022.Catm005001.ProcessTiming5||XmlElement()||
|+|ReTry|ISO20022.Catm005001.ProcessRetry3||XmlElement()||
|+|AddtlPrc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Trggr|String||XmlElement()||
|+|PrtctdDlgtnProof|ISO20022.Catm005001.ContentInformationType39||XmlElement()||
|+|DlgtnProof|String||XmlElement()||
|+|DlgtnScpDef|String||XmlElement()||
|+|DlgtnScpId|String||XmlElement()||
|+|CmpntTp|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DataSetId|ISO20022.Catm005001.DataSetIdentification11||XmlElement()||
|+|TMSPrtcolVrsn|String||XmlElement()||
|+|TMSPrtcol|String||XmlElement()||
|+|TermnlMgrId|ISO20022.Catm005001.GenericIdentification176||XmlElement()||
|+|Key|global::System.Collections.Generic.List<ISO20022.Catm005001.KEKIdentifier5>||XmlElement()||
|+|RmotAccs|ISO20022.Catm005001.NetworkParameters7||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DvcReq),validList("""MsgItm""",MsgItm),validElement(MsgItm),validList("""ErrActn""",ErrActn),validElement(ErrActn),validElement(TmCond),validElement(ReTry),validElement(PrtctdDlgtnProof),validElement(DataSetId),validElement(TermnlMgrId),validList("""Key""",Key),validElement(Key),validElement(RmotAccs))|

---

## Value ISO20022.Catm005001.TMSHeader1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Catm005001.Traceability8>||XmlElement()||
|+|RcptPty|ISO20022.Catm005001.GenericIdentification177||XmlElement()||
|+|InitgPty|ISO20022.Catm005001.GenericIdentification176||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|XchgId|Decimal||XmlElement()||
|+|FrmtVrsn|String||XmlElement()||
|+|DwnldTrf|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validElement(RcptPty),validElement(InitgPty))|

---

## Value ISO20022.Catm005001.TMSProtocolParameters7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XtrnlyTpSpprtd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MsgItm|global::System.Collections.Generic.List<ISO20022.Catm005001.MessageItemCondition2>||XmlElement()||
|+|FileTrf|String||XmlElement()||
|+|RcptPtyId|String||XmlElement()||
|+|InitgPtyId|String||XmlElement()||
|+|POIId|String||XmlElement()||
|+|HstId|String||XmlElement()||
|+|ApplId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|MntncSvc|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|TermnlMgrId|ISO20022.Catm005001.GenericIdentification176||XmlElement()||
|+|ActnTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MsgItm""",MsgItm),validElement(MsgItm),validRequired("""MntncSvc""",MntncSvc),validElement(TermnlMgrId))|

---

## Enum ISO20022.Catm005001.TerminalManagementAction3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPDT|Int32||XmlEnum("""UPDT""")||
||DELT|Int32||XmlEnum("""DELT""")||
||CREA|Int32||XmlEnum("""CREA""")||

---

## Enum ISO20022.Catm005001.TerminalManagementAction5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DEVR|Int32||XmlEnum("""DEVR""")||
||ACTV|Int32||XmlEnum("""ACTV""")||
||UBND|Int32||XmlEnum("""UBND""")||
||RBND|Int32||XmlEnum("""RBND""")||
||BIND|Int32||XmlEnum("""BIND""")||
||UPDT|Int32||XmlEnum("""UPDT""")||
||UPLD|Int32||XmlEnum("""UPLD""")||
||RSTR|Int32||XmlEnum("""RSTR""")||
||INST|Int32||XmlEnum("""INST""")||
||DWNL|Int32||XmlEnum("""DWNL""")||
||DELT|Int32||XmlEnum("""DELT""")||
||DCTV|Int32||XmlEnum("""DCTV""")||

---

## Enum ISO20022.Catm005001.TerminalManagementActionResult5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUCC|Int32||XmlEnum("""SUCC""")||
||ULER|Int32||XmlEnum("""ULER""")||
||CMER|Int32||XmlEnum("""CMER""")||
||AERR|Int32||XmlEnum("""AERR""")||
||DPRU|Int32||XmlEnum("""DPRU""")||
||IDMP|Int32||XmlEnum("""IDMP""")||
||INDP|Int32||XmlEnum("""INDP""")||
||UKRF|Int32||XmlEnum("""UKRF""")||
||UKDT|Int32||XmlEnum("""UKDT""")||
||TIMO|Int32||XmlEnum("""TIMO""")||
||SYNE|Int32||XmlEnum("""SYNE""")||
||WARN|Int32||XmlEnum("""WARN""")||
||SIGE|Int32||XmlEnum("""SIGE""")||
||NSUP|Int32||XmlEnum("""NSUP""")||
||MISS|Int32||XmlEnum("""MISS""")||
||OVER|Int32||XmlEnum("""OVER""")||
||LENE|Int32||XmlEnum("""LENE""")||
||INVC|Int32||XmlEnum("""INVC""")||
||FMTE|Int32||XmlEnum("""FMTE""")||
||CNTE|Int32||XmlEnum("""CNTE""")||
||ACCD|Int32||XmlEnum("""ACCD""")||

---

## Enum ISO20022.Catm005001.TerminalManagementActionTrigger1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SALE|Int32||XmlEnum("""SALE""")||
||MANU|Int32||XmlEnum("""MANU""")||
||HOST|Int32||XmlEnum("""HOST""")||
||DATE|Int32||XmlEnum("""DATE""")||

---

## Enum ISO20022.Catm005001.TerminalManagementAdditionalProcess1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSRT|Int32||XmlEnum("""RSRT""")||
||RCNC|Int32||XmlEnum("""RCNC""")||
||MANC|Int32||XmlEnum("""MANC""")||

---

## Enum ISO20022.Catm005001.TerminalManagementErrorAction2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STOP|Int32||XmlEnum("""STOP""")||
||SDSR|Int32||XmlEnum("""SDSR""")||

---

## Value ISO20022.Catm005001.TerminalPackageType5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Packg|global::System.Collections.Generic.List<ISO20022.Catm005001.PackageType5>||XmlElement()||
|+|POICmpntId|global::System.Collections.Generic.List<ISO20022.Catm005001.PointOfInteractionComponentIdentification2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Packg""",Packg),validList("""Packg""",Packg),validElement(Packg),validList("""POICmpntId""",POICmpntId),validElement(POICmpntId))|

---

## Enum ISO20022.Catm005001.TimeUnit1Code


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

## Value ISO20022.Catm005001.Token1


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

## Value ISO20022.Catm005001.Traceability8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TracDtTmOut|DateTime||XmlElement()||
|+|TracDtTmIn|DateTime||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|PrtcolNm|String||XmlElement()||
|+|RlayId|ISO20022.Catm005001.GenericIdentification177||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RlayId))|

---

## Value ISO20022.Catm005001.TrackData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrckVal|String||XmlElement()||
|+|TrckFrmt|String||XmlElement()||
|+|TrckNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.TrackFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||JIS2|Int32||XmlEnum("""JIS2""")||
||JIS1|Int32||XmlEnum("""JIS1""")||
||ISOF|Int32||XmlEnum("""ISOF""")||
||E13B|Int32||XmlEnum("""E13B""")||
||CMC7|Int32||XmlEnum("""CMC7""")||
||AAMV|Int32||XmlEnum("""AAMV""")||

---

## Enum ISO20022.Catm005001.TransactionChannel5Code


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

## Enum ISO20022.Catm005001.TransactionEnvironment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PUBL|Int32||XmlEnum("""PUBL""")||
||PRIV|Int32||XmlEnum("""PRIV""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Value ISO20022.Catm005001.TransactionVerificationResult4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|VrfctnNtty|String||XmlElement()||
|+|Mtd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.TypeOfAmount8Code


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

## Enum ISO20022.Catm005001.UserInterface4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRDO|Int32||XmlEnum("""CRDO""")||
||MRCP|Int32||XmlEnum("""MRCP""")||
||MDSP|Int32||XmlEnum("""MDSP""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||CDSP|Int32||XmlEnum("""CDSP""")||

---

## Value ISO20022.Catm005001.Vehicle1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlVhclData|global::System.Collections.Generic.List<ISO20022.Catm005001.Vehicle2>||XmlElement()||
|+|DrvrOrVhclCard|ISO20022.Catm005001.PlainCardData17||XmlElement()||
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

## Value ISO20022.Catm005001.Vehicle2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Data|String||XmlElement()||
|+|NtryMd|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Catm005001.Verification1Code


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

