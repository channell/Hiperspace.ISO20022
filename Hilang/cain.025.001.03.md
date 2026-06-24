# cain.025.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cain025001.AddendumData6 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData2~
        + TempSvcs  : global::System.Collections.Generic.List~ISO20022.Cain025001.TemporaryServices3~
        + TelecomSvcs  : ISO20022.Cain025001.TelecomServices3
        + ShppgData  : ISO20022.Cain025001.ShippingData3
        + Ldgg  : global::System.Collections.Generic.List~ISO20022.Cain025001.Lodging4~
        + VhclRntl  : global::System.Collections.Generic.List~ISO20022.Cain025001.VehicleRentalService3~
        + PssngrTrnsprt  : ISO20022.Cain025001.PassengerTransport3
        + TrvlAgcy  : global::System.Collections.Generic.List~ISO20022.Cain025001.TravelAgency4~
        + Invc  : ISO20022.Cain025001.Invoice3
        + Fleet  : ISO20022.Cain025001.FleetData6
        + Sale  : ISO20022.Cain025001.Sale3
    }
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.AdditionalData2
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.TemporaryServices3
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.TelecomServices3
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.ShippingData3
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.Lodging4
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.VehicleRentalService3
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.PassengerTransport3
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.TravelAgency4
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.Invoice3
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.FleetData6
    ISO20022.Cain025001.AddendumData6 *-- ISO20022.Cain025001.Sale3
    class ISO20022.Cain025001.AddendumInitiationV03 {
        # SctyTrlr  : ISO20022.Cain025001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain025001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain025001.ProtectedData2~
        # AdddmData  : ISO20022.Cain025001.AddendumData6
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData2~
        # Rcncltn  : ISO20022.Cain025001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cain025001.SettlementService6
        # Jursdctn  : ISO20022.Cain025001.Jurisdiction2
        # Cstmr  : ISO20022.Cain025001.Customer4
        # Accptr  : ISO20022.Cain025001.PartyIdentification288
        # OrgnlDataElmts  : ISO20022.Cain025001.OriginalDataElements3
        # Tkn  : ISO20022.Cain025001.Token2
        # TxId  : ISO20022.Cain025001.TransactionIdentification53
        # Prgrmm  : global::System.Collections.Generic.List~ISO20022.Cain025001.ProgrammeMode5~
        # Dstn  : ISO20022.Cain025001.PartyIdentification286
        # Issr  : ISO20022.Cain025001.PartyIdentification286
        # Rcvr  : ISO20022.Cain025001.PartyIdentification286
        # Card  : ISO20022.Cain025001.CardData14
        # Sndr  : ISO20022.Cain025001.PartyIdentification286
        # Acqrr  : ISO20022.Cain025001.PartyIdentification286
        # Orgtr  : ISO20022.Cain025001.PartyIdentification286
        # TxDesc  : String
        # DataSrc  : String
        # Hdr  : ISO20022.Cain025001.Header71
    }
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.ContentInformationType41
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.SupplementaryData1
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.ProtectedData2
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.AddendumData6
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.AdditionalData2
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.Reconciliation4
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.AdditionalFee3
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.SettlementService6
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.Jurisdiction2
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.Customer4
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification288
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.OriginalDataElements3
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.Token2
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.TransactionIdentification53
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.ProgrammeMode5
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification286
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification286
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification286
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.CardData14
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification286
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification286
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.PartyIdentification286
    ISO20022.Cain025001.AddendumInitiationV03 *-- ISO20022.Cain025001.Header71
    class ISO20022.Cain025001.AddendumTaxType3Code {
        DPTX = 
        TNRT = 
        WITH = 
        WITL = 
        WITF = 
        WESV = 
        WTAX = 
        VATB = 
        VATA = 
        UUTX = 
        UNSP = 
        TRAN = 
        TRAX = 
        THTX = 
        TELT = 
        TDDT = 
        CTAX = 
        SUTX = 
        STEX = 
        STSL = 
        STAT = 
        SSTX = 
        SRTX = 
        SPTG = 
        SPFT = 
        SPTS = 
        STPT = 
        SETX = 
        SLTX = 
        SLST = 
        STAM = 
        STTA = 
        SPTX = 
        SCTX = 
        SAUT = 
        ROVI = 
        RVAT = 
        ROTX = 
        RCSD = 
        RCSB = 
        ROCI = 
        QUST = 
        PHET = 
        PROV = 
        PPTX = 
        PSTX = 
        PRTX = 
        POTX = 
        LEVY = 
        OTTX = 
        OTHP = 
        OTHN = 
        OTHR = 
        OPTX = 
        OCTX = 
        NATI = 
        COUN = 
        MUDE = 
        MUTX = 
        MITX = 
        METX = 
        MATX = 
        LUTX = 
        LOCL = 
        LSTX = 
        LOCO = 
        LITX = 
        FLST = 
        LTTX = 
        INPO = 
        INHT = 
        HWTX = 
        HSTX = 
        HATX = 
        HVAT = 
        GRTX = 
        GCAT = 
        GIFT = 
        FUVT = 
        FSFT = 
        FSTX = 
        FRTX = 
        FICA = 
        FSST = 
        FIMT = 
        FVTS = 
        FVAT = 
        FETX = 
        FNST = 
        FEXT = 
        EXEC = 
        EUTR = 
        EQTX = 
        EQUL = 
        ENVT = 
        ESET = 
        ENTX = 
        EMRT = 
        EMST = 
        EMET = 
        EMUT = 
        EMIT = 
        DUTY = 
        DLTX = 
        CUST = 
        COTX = 
        CORT = 
        CPST = 
        COAX = 
        CITX = 
        CSTX = 
        CRTX = 
        NKAP = 
        KAPA = 
        BPTX = 
        ASNT = 
        ALMI = 
        TOTL = 
    }
    class ISO20022.Cain025001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Cain025001.AdditionalData2 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.AdditionalFee3 {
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
    class ISO20022.Cain025001.AdditionalInformation31 {
        + AddtlData  : String
        + AlphaNmrc  : String
        + Nmrc  : String
    }
    class ISO20022.Cain025001.Address2 {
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
    class ISO20022.Cain025001.Adjustment13 {
        + TaxOnOrgnlAmt  : String
        + Amt  : Decimal
        + Pctg  : Decimal
        + PrmtnCd  : String
        + Rsn  : String
        + Desc  : String
        + AddtlTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Adjustment14 {
        + TaxOnOrgnlAmt  : String
        + Amt  : Decimal
        + Pctg  : Decimal
        + UnitPric  : Decimal
        + Qty  : Decimal
        + PrmtnCpnNb  : String
        + PrmtnCd  : String
        + PrmtnElgblty  : String
        + Rsn  : String
        + Desc  : String
        + AddtlTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Cain025001.Algorithm20Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cain025001.Algorithm23Code {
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
    class ISO20022.Cain025001.Algorithm5Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cain025001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Cain025001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Cain025001.AlgorithmIdentification25 {
        + Param  : ISO20022.Cain025001.Parameter7
        + Algo  : String
    }
    ISO20022.Cain025001.AlgorithmIdentification25 *-- ISO20022.Cain025001.Parameter7
    class ISO20022.Cain025001.AlgorithmIdentification26 {
        + Param  : String
        + Algo  : String
    }
    class ISO20022.Cain025001.AlgorithmIdentification27 {
        + Param  : ISO20022.Cain025001.Parameter13
        + Algo  : String
    }
    ISO20022.Cain025001.AlgorithmIdentification27 *-- ISO20022.Cain025001.Parameter13
    class ISO20022.Cain025001.AlgorithmIdentification28 {
        + Param  : ISO20022.Cain025001.Parameter14
        + Algo  : String
    }
    ISO20022.Cain025001.AlgorithmIdentification28 *-- ISO20022.Cain025001.Parameter14
    class ISO20022.Cain025001.Amount12 {
        + Hrs  : String
        + Rate  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Amount13 {
        + Amt  : Decimal
        + Desc  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Amount21 {
        + CstmrNtfd  : String
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Amount22 {
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + CdtDbt  : String
        + Amt  : Decimal
        + Desc  : String
    }
    ISO20022.Cain025001.Amount22 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.Amount23 {
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.AmountDetails3 {
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain025001.AmountDetails3 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.AncillaryPurchase3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + Fee  : Decimal
        + CdtDbt  : String
        + Amt  : Decimal
        + SummryCmmdtyId  : String
        + CdtRsnCd  : String
        + SvcPrvdrSvcTp  : String
        + SvcSubCtgyCd  : String
        + SvcCtgyCd  : String
        + RltdDocNb  : String
        + DocNb  : String
    }
    ISO20022.Cain025001.AncillaryPurchase3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.AncillaryPurchase3 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Cain025001.AuthorisedAmount2 {
        + Desc  : String
        + Amt  : Decimal
        + Tm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Cain025001.Authority1 {
        + Nm  : String
        + CtrySubDvsnMnrNm  : String
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnr  : String
        + CtrySubDvsnMjr  : String
        + Ctry  : String
    }
    class ISO20022.Cain025001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Cain025001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Cain025001.CarRentalActivity1Code {
        OTHR = 
        OTHN = 
        OTHP = 
        PETP = 
        INDV = 
        GLBL = 
        CARS = 
    }
    class ISO20022.Cain025001.CarRentalServiceType2Code {
        TOWI = 
        TOLL = 
        SMOK = 
        REGD = 
        PHON = 
        PFIN = 
        PRIN = 
        PARK = 
        OTHP = 
        OTHN = 
        ONEW = 
        NOSH = 
        NAVI = 
        MISC = 
        LDIN = 
        LIIN = 
        LATE = 
        INSU = 
        GPSY = 
        GARA = 
        FUEL = 
        FINE = 
        EXHR = 
        EXDI = 
        EXDY = 
        EXTC = 
        ENTE = 
        DPOF = 
        DLVR = 
        DMGS = 
        CLEA = 
        BAST = 
        AUTH = 
        ADJM = 
    }
    class ISO20022.Cain025001.CardData14 {
        + PrtflIdr  : String
        + PmtAcctRef  : String
        + CardSeqNb  : String
        + PAN  : String
    }
    class ISO20022.Cain025001.CardDataReading5Code {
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
    class ISO20022.Cain025001.CardholderName3 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain025001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Cain025001.RelativeDistinguishedName1~
    }
    ISO20022.Cain025001.CertificateIssuer1 *-- ISO20022.Cain025001.RelativeDistinguishedName1
    class ISO20022.Cain025001.CompanyAssigner2Code {
        OTHN = 
        OTHP = 
        TRAG = 
        LEII = 
        CPNY = 
        AUTH = 
        ASSO = 
    }
    class ISO20022.Cain025001.ContactBusiness1 {
        + Lang  : String
        + URL  : String
        + Fax  : String
        + Email  : String
        + TollFreePhne  : String
        + PrprtyPhne  : String
        + Phne  : String
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain025001.ContactPersonal1 {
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
    class ISO20022.Cain025001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Cain025001.MACData1
    }
    ISO20022.Cain025001.ContentInformationType41 *-- ISO20022.Cain025001.MACData1
    class ISO20022.Cain025001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Cain025001.ContentType3Code {
        IFSE = 
        EVLP = 
    }
    class ISO20022.Cain025001.CorporateTaxType1Code {
        CORP = 
        OTHR = 
        SMBS = 
    }
    class ISO20022.Cain025001.Credentials3 {
        + Assgnr  : ISO20022.Cain025001.Authority1
        + XpryDt  : String
        + Val  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain025001.Credentials3 *-- ISO20022.Cain025001.Authority1
    class ISO20022.Cain025001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Cain025001.Customer4 {
        + CstmrRltsh  : String
        + VIPInd  : String
        + AuthrsdCtctPhneNb  : String
        + AuthrsdCtctNm  : String
        + AuthrsdCtctCpny  : String
        + TaxRegnId  : global::System.Collections.Generic.List~String~
        + RefNb  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Customer9 {
        + Ctct  : ISO20022.Cain025001.ContactPersonal1
        + Adr  : ISO20022.Cain025001.Address2
        + Age  : String
        + CstmrFileRefNb  : String
        + Id  : ISO20022.Cain025001.Credentials3
        + Nm  : String
    }
    ISO20022.Cain025001.Customer9 *-- ISO20022.Cain025001.ContactPersonal1
    ISO20022.Cain025001.Customer9 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.Customer9 *-- ISO20022.Cain025001.Credentials3
    class ISO20022.Cain025001.CustomerAssigner1Code {
        TRAY = 
        OTHR = 
        ONFL = 
        CUST = 
        CRCY = 
        AUTH = 
    }
    class ISO20022.Cain025001.CustomerReference1 {
        + Dtl  : String
        + Id  : String
    }
    class ISO20022.Cain025001.CustomerType2Code {
        CPNY = 
        CSMR = 
    }
    class ISO20022.Cain025001.DateTime2 {
        + Tm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Cain025001.DepartureOrArrival1 {
        + Tm  : DateTime
        + Dt  : DateTime
        + Desc  : String
        + Lctn  : String
    }
    class ISO20022.Cain025001.DepartureOrArrival2 {
        + Tm  : DateTime
        + Dt  : DateTime
        + RouteNb  : String
        + CrrierCd  : String
    }
    class ISO20022.Cain025001.Discount3 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Distance1 {
        + Rate  : Decimal
        + FreeDstnc  : String
        + TtlDstnc  : String
        + OdmtrRtr  : String
        + OdmtrStart  : String
        + UnitOfMeasr  : String
    }
    class ISO20022.Cain025001.DocumentReference1 {
        + Ref  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Driver3 {
        + AddtlData  : ISO20022.Cain025001.AdditionalData1
        + DtOfBirth  : DateTime
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain025001.TravelDocument2~
        + DeptNb  : String
        + MplyeeId  : String
        + Mplyr  : String
        + LicOthrAuthrty  : String
        + LicCtrySubDvsnMnr  : String
        + LicCtrySubDvsnMjr  : String
        + LicCtry  : String
        + LicXprtnDt  : DateTime
        + LicIssncDt  : DateTime
        + LicAssgnr  : String
        + LicId  : String
        + LicForm  : String
        + LicTp  : String
        + Id  : String
        + Nm  : String
    }
    ISO20022.Cain025001.Driver3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.Driver3 *-- ISO20022.Cain025001.TravelDocument2
    class ISO20022.Cain025001.DriverInParty3 {
        + LicOthrAuthrty  : String
        + LicCtrySubDvsnMnr  : String
        + LicCtrySubDvsnMjr  : String
        + LicCtry  : String
        + LicXprtnDt  : DateTime
        + LicIssncDt  : DateTime
        + LicAssgnr  : String
        + LicId  : String
        + LicForm  : String
        + LicTp  : String
        + DrvrCrdntl  : global::System.Collections.Generic.List~ISO20022.Cain025001.TravelDocument2~
        + Age  : String
        + DtOfBirth  : DateTime
        + Ctct  : ISO20022.Cain025001.ContactPersonal1
        + Adr  : ISO20022.Cain025001.Address2
        + Nm  : String
    }
    ISO20022.Cain025001.DriverInParty3 *-- ISO20022.Cain025001.TravelDocument2
    ISO20022.Cain025001.DriverInParty3 *-- ISO20022.Cain025001.ContactPersonal1
    ISO20022.Cain025001.DriverInParty3 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.EncryptedContent8 {
        + NcrptdDataElmt  : global::System.Collections.Generic.List~ISO20022.Cain025001.EncryptedDataElement2~
        + CnttNcrptnAlgo  : ISO20022.Cain025001.AlgorithmIdentification25
        + CnttTp  : String
    }
    ISO20022.Cain025001.EncryptedContent8 *-- ISO20022.Cain025001.EncryptedDataElement2
    ISO20022.Cain025001.EncryptedContent8 *-- ISO20022.Cain025001.AlgorithmIdentification25
    class ISO20022.Cain025001.EncryptedData2 {
        + NcrptdElmt  : global::System.Collections.Generic.List~ISO20022.Cain025001.EncryptedDataElement2~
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
    ISO20022.Cain025001.EncryptedData2 *-- ISO20022.Cain025001.EncryptedDataElement2
    class ISO20022.Cain025001.EncryptedData2Choice {
        + HexBinry  : String
        + Binry  : String
    }
    class ISO20022.Cain025001.EncryptedDataElement2 {
        + OthrClearTxtFrmt  : String
        + ClearTxtFrmt  : String
        + Data  : ISO20022.Cain025001.EncryptedData2Choice
        + Id  : String
    }
    ISO20022.Cain025001.EncryptedDataElement2 *-- ISO20022.Cain025001.EncryptedData2Choice
    class ISO20022.Cain025001.EncryptedDataFormat1Code {
        OTHP = 
        OTHN = 
        HEXF = 
        EBCD = 
        BINF = 
        ASCI = 
    }
    class ISO20022.Cain025001.EncryptionFormat3Code {
        CBCE = 
        CTCE = 
        TR31 = 
        TR34 = 
    }
    class ISO20022.Cain025001.EnvelopedData12 {
        + NcrptdCntt  : ISO20022.Cain025001.EncryptedContent8
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Recipient7Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Cain025001.EnvelopedData12 *-- ISO20022.Cain025001.EncryptedContent8
    ISO20022.Cain025001.EnvelopedData12 *-- ISO20022.Cain025001.Recipient7Choice
    class ISO20022.Cain025001.FleetData6 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain025001.FleetLineItem5~
        + AddtlNtrdData  : ISO20022.Cain025001.AdditionalInformation31
        + TxRltdData  : global::System.Collections.Generic.List~ISO20022.Cain025001.FleetTransactionDetail1~
        + LclAmnty  : global::System.Collections.Generic.List~ISO20022.Cain025001.LocalAmenity1~
        + TripDlvryTcktNb  : String
        + TripCtrlNb  : String
        + TripBllgId  : String
        + TripInvcNb  : String
        + TripWorkOrdr  : String
        + TripJobNb  : String
        + TripNb  : String
        + AgtFuelPrmptCd  : String
        + CardFuelPrmptCd  : Decimal
        + DrvrOrVhclCard  : ISO20022.Cain025001.PlainCardData23
        + Vhcl  : ISO20022.Cain025001.Vehicle6
        + Drvr  : ISO20022.Cain025001.Driver3
    }
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.FleetLineItem5
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.AdditionalInformation31
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.FleetTransactionDetail1
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.LocalAmenity1
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.PlainCardData23
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.Vehicle6
    ISO20022.Cain025001.FleetData6 *-- ISO20022.Cain025001.Driver3
    class ISO20022.Cain025001.FleetLineItem5 {
        + TtlAmtInclgTax  : Decimal
        + TtlAmtExclgTax  : Decimal
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + NonTaxbl  : String
        + DscntAmt  : Decimal
        + PdctQty  : Decimal
        + OthrUnitOfMeasr  : String
        + UnitOfMeasr  : String
        + UnitPric  : Decimal
        + UnitPricTax  : String
        + PdctCdAssgnr  : String
        + PdctQlfr  : String
        + PdctCtgy  : String
        + PdctCd  : String
        + FuelBrndCd  : String
        + SvcTp  : String
        + Fuel  : String
    }
    ISO20022.Cain025001.FleetLineItem5 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.FleetPurchaseType1Code {
        FANF = 
        NONF = 
        FUEL = 
    }
    class ISO20022.Cain025001.FleetServiceType1Code {
        FLSV = 
        HSDI = 
        SLSV = 
    }
    class ISO20022.Cain025001.FleetTransactionDetail1 {
        + TaxTtl  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + TtlAmt  : Decimal
        + DscntTtlNonFuelAmt  : Decimal
        + DscntTtlFuelAmt  : Decimal
        + DscntTtlAmt  : Decimal
        + SummryCmmdtyId  : String
        + PurchsTp  : String
    }
    ISO20022.Cain025001.FleetTransactionDetail1 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cain025001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + RcptPty  : ISO20022.Cain025001.GenericIdentification183
        + InitgPty  : ISO20022.Cain025001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Cain025001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Cain025001.Header71 *-- ISO20022.Cain025001.Traceability10
    ISO20022.Cain025001.Header71 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.Header71 *-- ISO20022.Cain025001.GenericIdentification183
    ISO20022.Cain025001.Header71 *-- ISO20022.Cain025001.GenericIdentification183
    ISO20022.Cain025001.Header71 *-- ISO20022.Cain025001.BatchManagementInformation1
    class ISO20022.Cain025001.HiredVehicle3 {
        + DstnAdr  : ISO20022.Cain025001.Address2
        + DstnNmAndLctn  : String
        + DrvrTaxId  : String
        + DrvrId  : String
        + VhclId  : String
        + TpOfVhcl  : String
        + CpnyNm  : String
        + CpnyTp  : String
    }
    ISO20022.Cain025001.HiredVehicle3 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.Invoice3 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain025001.InvoiceLineItem3~
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + TaxRclmMtd  : String
        + TaxTtl  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + FrghtAmt  : Decimal
        + BuyrAddtlInf  : String
        + BuyrTaxRegnId  : String
        + BuyrCtct  : ISO20022.Cain025001.ContactBusiness1
        + BuyrAdr  : ISO20022.Cain025001.Address2
        + BuyrId  : ISO20022.Cain025001.PartyIdentification285
        + BuyrNm  : String
        + SellrAddtlInf  : String
        + SellrTaxRegnId  : String
        + SellrCtct  : ISO20022.Cain025001.ContactBusiness1
        + SellrAdr  : ISO20022.Cain025001.Address2
        + SellrId  : ISO20022.Cain025001.PartyIdentification285
        + SellrNm  : String
        + SummryCmmdtyId  : String
        + CreDtTm  : DateTime
        + Dt  : DateTime
        + Nb  : String
    }
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.InvoiceLineItem3
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.PartyIdentification285
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.Invoice3 *-- ISO20022.Cain025001.PartyIdentification285
    class ISO20022.Cain025001.InvoiceLineItem3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + ZeroCostToCstmr  : String
        + CdtDbt  : String
        + TtlAmt  : Decimal
        + VATInvcRef  : String
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + AdjstmntRsn  : String
        + AdjstmntCdtDbt  : String
        + AdjstmntAmt  : Decimal
        + PdctQty  : Decimal
        + UnitPric  : Decimal
        + OthrUnitOfMeasr  : String
        + UnitOfMeasr  : String
        + TpOfSpply  : String
        + Desc  : String
        + PdctQlfr  : String
        + PdctCd  : String
        + ShipToIndstryCd  : String
        + MdclSvcs  : String
        + Rbllg  : String
        + ShppgDt  : DateTime
        + CtrctNb  : String
        + OrdrDt  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Cain025001.InvoiceLineItem3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.InvoiceLineItem3 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Cain025001.CertificateIssuer1
    }
    ISO20022.Cain025001.IssuerAndSerialNumber1 *-- ISO20022.Cain025001.CertificateIssuer1
    class ISO20022.Cain025001.JourneyType1Code {
        VESS = 
        TRAN = 
        OTHR = 
        ONTM = 
        LATE = 
        FLGT = 
        EARL = 
        COAC = 
    }
    class ISO20022.Cain025001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Cain025001.KEK6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cain025001.AlgorithmIdentification28
        + KEKId  : ISO20022.Cain025001.KEKIdentifier6
        + Vrsn  : Decimal
    }
    ISO20022.Cain025001.KEK6 *-- ISO20022.Cain025001.AlgorithmIdentification28
    ISO20022.Cain025001.KEK6 *-- ISO20022.Cain025001.KEKIdentifier6
    class ISO20022.Cain025001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cain025001.KEKIdentifier6 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cain025001.KeyTransport6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cain025001.AlgorithmIdentification27
        + RcptId  : ISO20022.Cain025001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Cain025001.KeyTransport6 *-- ISO20022.Cain025001.AlgorithmIdentification27
    ISO20022.Cain025001.KeyTransport6 *-- ISO20022.Cain025001.Recipient5Choice
    class ISO20022.Cain025001.LegalStructure1Code {
        NATI = 
        CNTY = 
        MUNI = 
        PVIN = 
        STAE = 
    }
    class ISO20022.Cain025001.LifeCycleSupport1Code {
        FINC = 
        AUTH = 
    }
    class ISO20022.Cain025001.LocalAddress1 {
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnrNm  : String
        + TwnNm  : String
        + PstlCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine2  : String
        + AdrLine1  : String
    }
    class ISO20022.Cain025001.LocalAmenity1 {
        + AvlblInd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.LocalData11 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + AddtlCtct  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain025001.LocalAddress1
        + NmAndLctn  : String
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain025001.LocalData11 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.LocalData11 *-- ISO20022.Cain025001.LocalAddress1
    class ISO20022.Cain025001.LocalData12 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain025001.LocalAddress1
        + LglCorpNm  : String
        + CmonNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain025001.LocalData12 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.LocalData12 *-- ISO20022.Cain025001.LocalAddress1
    class ISO20022.Cain025001.LocalData14 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain025001.LocalData14 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.Location6 {
        + LclCcy  : String
        + LclTmZone  : String
        + Adr  : ISO20022.Cain025001.Address2
        + Desc  : String
        + Nm  : String
        + Cd  : String
    }
    ISO20022.Cain025001.Location6 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.LocationAmenity1Code {
        VMRA = 
        VHPA = 
        VSWA = 
        TFHA = 
        TSSA = 
        TSRA = 
        TSHA = 
        PAPA = 
        OTHP = 
        OTHN = 
        MRLA = 
        EWAA = 
        DISA = 
        CVSA = 
        CRWA = 
        AVLA = 
        AFLA = 
        AADA = 
    }
    class ISO20022.Cain025001.Lodging4 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain025001.LodgingLineItem3~
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LltyPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain025001.LoyaltyProgramme4~
        + SummryCmmdtyId  : String
        + AuthrsdAmt  : global::System.Collections.Generic.List~ISO20022.Cain025001.AuthorisedAmount2~
        + TtlAmt  : Decimal
        + TtlTax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + NoShow  : String
        + Dprture  : ISO20022.Cain025001.DepartureOrArrival1
        + Arrvl  : ISO20022.Cain025001.DepartureOrArrival2
        + Drtn  : String
        + Room  : global::System.Collections.Generic.List~ISO20022.Cain025001.LodgingRoom2~
        + NbOfRooms  : String
        + CstmrCtct  : ISO20022.Cain025001.ContactPersonal1
        + CstmrAdr  : ISO20022.Cain025001.Address2
        + CstmrAge  : String
        + CstmrFileRefNb  : String
        + CstmrId  : ISO20022.Cain025001.Credentials3
        + CstmrNm  : String
        + PrprtyFireSftyAct  : String
        + PrprtyCtry  : String
        + PrprtyCtct  : ISO20022.Cain025001.ContactBusiness1
        + PrprtyAssgnr  : String
        + PrprtyLctn  : ISO20022.Cain025001.Location6
        + PrprtyId  : ISO20022.Cain025001.PartyIdentification285
        + PrprtyNm  : String
        + PrstgsPrprty  : String
        + PrprtyOthrTp  : String
        + PrprtyTp  : String
        + FolioNb  : String
    }
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.LodgingLineItem3
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.LoyaltyProgramme4
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.AuthorisedAmount2
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.DepartureOrArrival1
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.DepartureOrArrival2
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.LodgingRoom2
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.ContactPersonal1
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.Credentials3
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.Location6
    ISO20022.Cain025001.Lodging4 *-- ISO20022.Cain025001.PartyIdentification285
    class ISO20022.Cain025001.LodgingActivity1Code {
        TOSH = 
        ROAB = 
        RESO = 
        OTHP = 
        OTHN = 
        MOTL = 
        LODG = 
        HOTL = 
        HOST = 
        HOME = 
        CRUI = 
        COTT = 
        BEBR = 
        APTM = 
    }
    class ISO20022.Cain025001.LodgingLineItem3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + SubTtlAmt  : Decimal
        + Drtn  : String
        + UnitAmt  : Decimal
        + CdtDbt  : String
        + PstChckOut  : String
        + OthrTp  : String
        + Tp  : String
        + Tm  : DateTime
        + Dt  : DateTime
    }
    ISO20022.Cain025001.LodgingLineItem3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.LodgingLineItem3 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.LodgingRoom2 {
        + DalyRate  : Decimal
        + Chldrn  : String
        + Adlts  : String
        + Gsts  : String
        + BedTp  : String
        + Lctn  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.LodgingService1Code {
        VODS = 
        TRAN = 
        THRD = 
        SPAS = 
        RMSE = 
        REST = 
        PHON = 
        PARK = 
        OTHR = 
        NOSH = 
        MINI = 
        LONG = 
        LAUN = 
        INTE = 
        HEAL = 
        GIFT = 
        GARA = 
        GAME = 
        FCAA = 
        ENTR = 
        EARD = 
        EARA = 
        CONC = 
        BUSS = 
        BREK = 
        BANQ = 
        AUDI = 
        ACCO = 
    }
    class ISO20022.Cain025001.LoyaltyProgramme4 {
        + PtcptId  : String
        + Id  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.LoyaltyProgramme5 {
        + Bal  : String
        + ValToDbt  : String
        + ValToCdt  : String
        + OthrValTp  : String
        + ValTp  : String
        + Val  : String
        + XprtnDt  : DateTime
        + MmbSts  : String
        + MmbId  : String
        + MmbAdr  : ISO20022.Cain025001.Address2
        + MmbNm  : ISO20022.Cain025001.CardholderName3
        + Issr  : String
        + Elgblty  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Cain025001.LoyaltyProgramme5 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.LoyaltyProgramme5 *-- ISO20022.Cain025001.CardholderName3
    class ISO20022.Cain025001.LoyaltyValueType1Code {
        PRIV = 
        POIN = 
        OTHR = 
        MONE = 
        MILE = 
    }
    class ISO20022.Cain025001.MACData1 {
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
    class ISO20022.Cain025001.MessageClass1Code {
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
    class ISO20022.Cain025001.MessageFunction16Code {
        REQU = 
        CANO = 
        CAAD = 
        NOTI = 
        ADVC = 
    }
    class ISO20022.Cain025001.OfficialDocumentType1Code {
        REFU = 
        PERM = 
        VISA = 
        PASS = 
        OTHP = 
        OTHN = 
        LZPR = 
        INPO = 
        INTE = 
        IDEN = 
        EURO = 
        DVLC = 
        DIPL = 
        AUTH = 
        ARNU = 
    }
    class ISO20022.Cain025001.OnBoardDiagnostics1 {
        + HardAcclrtn  : String
        + HardBrakg  : String
        + BttryVltg  : String
        + CoolntTmprtr  : Decimal
        + RfrgrtnTmprtr  : Decimal
        + RfrgrtnHrs  : Decimal
        + FuelEcnmy  : Decimal
        + FuelGaugeLvl  : String
        + FuelTankLvlStart  : String
        + ChckNgnWrngSts  : String
        + NgnOilLifeRmng  : String
        + NgnOilPrssr  : String
        + NgnOilTmprtr  : Decimal
        + NgnRPM  : String
        + NgnLd  : String
        + NgnTtlTm  : Decimal
        + NgnHrs  : Decimal
        + NgnTtlIdleTm  : Decimal
        + NgnIdleTm  : Decimal
    }
    class ISO20022.Cain025001.OriginalDataElements3 {
        + ApprvlCd  : String
        + RspnCd  : String
        + AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalFee3~
        + TxAmts  : ISO20022.Cain025001.OriginalTransactionAmounts3
        + ConvsDtTm  : ISO20022.Cain025001.DateTime2
        + TxId  : ISO20022.Cain025001.OriginalTransactionIdentification1
        + TxTp  : String
        + SndrId  : String
        + AcqrrId  : String
        + MsgFctn  : String
        + MsgClss  : String
    }
    ISO20022.Cain025001.OriginalDataElements3 *-- ISO20022.Cain025001.AdditionalFee3
    ISO20022.Cain025001.OriginalDataElements3 *-- ISO20022.Cain025001.OriginalTransactionAmounts3
    ISO20022.Cain025001.OriginalDataElements3 *-- ISO20022.Cain025001.DateTime2
    ISO20022.Cain025001.OriginalDataElements3 *-- ISO20022.Cain025001.OriginalTransactionIdentification1
    class ISO20022.Cain025001.OriginalTransactionAmounts3 {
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
    class ISO20022.Cain025001.OriginalTransactionIdentification1 {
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
    class ISO20022.Cain025001.Parameter13 {
        + MskGnrtrAlgo  : ISO20022.Cain025001.AlgorithmIdentification26
        + DgstAlgo  : String
    }
    ISO20022.Cain025001.Parameter13 *-- ISO20022.Cain025001.AlgorithmIdentification26
    class ISO20022.Cain025001.Parameter14 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Cain025001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Cain025001.PartyIdentification285 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain025001.LocalData14~
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain025001.PartyIdentification285 *-- ISO20022.Cain025001.LocalData14
    ISO20022.Cain025001.PartyIdentification285 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.PartyIdentification286 {
        + LclData  : ISO20022.Cain025001.LocalData14
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain025001.PartyIdentification286 *-- ISO20022.Cain025001.LocalData14
    ISO20022.Cain025001.PartyIdentification286 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.PartyIdentification288 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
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
        + AddtlTxRefNb  : String
        + SpnsrdMrchnt  : global::System.Collections.Generic.List~ISO20022.Cain025001.SponsoredMerchant3~
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain025001.LocalData11~
        + TaxRegnId  : String
        + AddtlCtct  : String
        + CstmrSvc  : String
        + Phne  : String
        + URL  : String
        + Email  : String
        + GeogcLctn  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain025001.Address2
        + NmAndLctn  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain025001.PartyIdentification288 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.PartyIdentification288 *-- ISO20022.Cain025001.SponsoredMerchant3
    ISO20022.Cain025001.PartyIdentification288 *-- ISO20022.Cain025001.LocalData11
    ISO20022.Cain025001.PartyIdentification288 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.PartyIdentification288 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain025001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Cain025001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Cain025001.PassengerTransport3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + HirdVhclDtls  : global::System.Collections.Generic.List~ISO20022.Cain025001.HiredVehicle3~
        + AncllryPurchs  : global::System.Collections.Generic.List~ISO20022.Cain025001.AncillaryPurchase3~
        + TripLeg  : global::System.Collections.Generic.List~ISO20022.Cain025001.TripLeg3~
        + LltyPrgrmm  : ISO20022.Cain025001.LoyaltyProgramme4
        + SummryCmmdtyId  : String
        + TtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain025001.AmountDetails3~
        + Insrnc  : String
        + Drtn  : String
        + Dprture  : ISO20022.Cain025001.DepartureOrArrival1
        + Pssngr  : global::System.Collections.Generic.List~ISO20022.Cain025001.Customer9~
        + CstmrRef  : global::System.Collections.Generic.List~ISO20022.Cain025001.CustomerReference1~
        + OpnTckt  : String
        + TcktIssr  : String
        + TrvlAuthstnCd  : String
        + OrgnlRsvatnNb  : String
        + OrgnlRsvatnSys  : String
        + RsvatnNb  : String
        + RsvatnSys  : String
        + DocNb  : String
    }
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.HiredVehicle3
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.AncillaryPurchase3
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.TripLeg3
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.LoyaltyProgramme4
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.AmountDetails3
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.DepartureOrArrival1
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.Customer9
    ISO20022.Cain025001.PassengerTransport3 *-- ISO20022.Cain025001.CustomerReference1
    class ISO20022.Cain025001.PeriodUnit2Code {
        OTHR = 
        MINU = 
        YEAR = 
        MNTH = 
        WEEK = 
        DAYS = 
        HFDA = 
        HOUR = 
    }
    class ISO20022.Cain025001.PeriodUnit3Code {
        EXDY = 
        DAYS = 
        YEAR = 
        WEEK = 
        MNTH = 
        OTHN = 
        OTHP = 
    }
    class ISO20022.Cain025001.PeriodUnit4Code {
        OTHR = 
        HOUR = 
        HFDA = 
        MINU = 
        EXDY = 
        DAYS = 
        YEAR = 
        WEEK = 
        MNTH = 
        OTHN = 
        OTHP = 
    }
    class ISO20022.Cain025001.PlainCardData23 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Id  : String
    }
    ISO20022.Cain025001.PlainCardData23 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.PresentationMedium2Code {
        BOTH = 
        PAPR = 
        ELEC = 
        BIOM = 
    }
    class ISO20022.Cain025001.Product8 {
        + SummryCmmdtyId  : String
        + Cd  : String
    }
    class ISO20022.Cain025001.ProductCodeType1Code {
        UPCE = 
        UPCA = 
        RS14 = 
        PLUP = 
        OTHR = 
        GTIN = 
        EAN8 = 
        EA13 = 
    }
    class ISO20022.Cain025001.ProgrammeMode5 {
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + ApldId  : String
    }
    ISO20022.Cain025001.ProgrammeMode5 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.ProtectedData2 {
        + NcrptdData  : ISO20022.Cain025001.EncryptedData2
        + EnvlpdData  : ISO20022.Cain025001.EnvelopedData12
        + CnttTp  : String
    }
    ISO20022.Cain025001.ProtectedData2 *-- ISO20022.Cain025001.EncryptedData2
    ISO20022.Cain025001.ProtectedData2 *-- ISO20022.Cain025001.EnvelopedData12
    class ISO20022.Cain025001.ProtectionMethod1Code {
        TEEN = 
        SOFT = 
        SNCL = 
        SELM = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain025001.PurchaseIdentifierType2Code {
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
    class ISO20022.Cain025001.Recipient5Choice {
        + KeyIdr  : ISO20022.Cain025001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Cain025001.IssuerAndSerialNumber1
    }
    ISO20022.Cain025001.Recipient5Choice *-- ISO20022.Cain025001.KEKIdentifier2
    ISO20022.Cain025001.Recipient5Choice *-- ISO20022.Cain025001.IssuerAndSerialNumber1
    class ISO20022.Cain025001.Recipient7Choice {
        + KeyIdr  : ISO20022.Cain025001.KEKIdentifier6
        + KEK  : ISO20022.Cain025001.KEK6
        + KeyTrnsprt  : ISO20022.Cain025001.KeyTransport6
    }
    ISO20022.Cain025001.Recipient7Choice *-- ISO20022.Cain025001.KEKIdentifier6
    ISO20022.Cain025001.Recipient7Choice *-- ISO20022.Cain025001.KEK6
    ISO20022.Cain025001.Recipient7Choice *-- ISO20022.Cain025001.KeyTransport6
    class ISO20022.Cain025001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Cain025001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Cain025001.RentalDetails3 {
        + Ccy  : String
        + TmPrdRate  : Decimal
        + TmPrdUnit  : String
        + TmPrd  : global::System.Collections.Generic.List~String~
        + Rtr  : ISO20022.Cain025001.ServiceStartEnd3
        + Start  : ISO20022.Cain025001.ServiceStartEnd3
        + DtTm  : DateTime
        + Id  : String
    }
    ISO20022.Cain025001.RentalDetails3 *-- ISO20022.Cain025001.ServiceStartEnd3
    ISO20022.Cain025001.RentalDetails3 *-- ISO20022.Cain025001.ServiceStartEnd3
    class ISO20022.Cain025001.RentalRate1 {
        + PrdCnt  : String
        + Rate  : Decimal
        + OthrPrd  : String
        + Prd  : String
    }
    class ISO20022.Cain025001.RentalRate2 {
        + PrdCnt  : String
        + Rate  : Decimal
        + OthrPrd  : String
        + Prd  : String
    }
    class ISO20022.Cain025001.Sale3 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain025001.SaleItem4~
        + Adjstmnt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Adjustment13~
        + LltyPrgrmm  : ISO20022.Cain025001.LoyaltyProgramme4
        + SummryCmmdtyId  : String
    }
    ISO20022.Cain025001.Sale3 *-- ISO20022.Cain025001.SaleItem4
    ISO20022.Cain025001.Sale3 *-- ISO20022.Cain025001.Adjustment13
    ISO20022.Cain025001.Sale3 *-- ISO20022.Cain025001.LoyaltyProgramme4
    class ISO20022.Cain025001.SaleItem4 {
        + TtlAmt  : Decimal
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + InsrncAmt  : Decimal
        + InsrncInd  : String
        + AdjstdAmt  : Decimal
        + Adjstmnt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Adjustment14~
        + NonAdjstdTtlAmt  : Decimal
        + NonAdjstdUnitPric  : Decimal
        + PdctQty  : Decimal
        + OthrUnitOfMeasr  : String
        + UnitOfMeasr  : String
        + PdctDesc  : String
        + PdctCdModfr  : Decimal
        + AddtlPdctCdTp  : String
        + AddtlPdctCd  : String
        + PdctCdTp  : String
        + PdctCd  : String
        + PdctTp  : String
    }
    ISO20022.Cain025001.SaleItem4 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.SaleItem4 *-- ISO20022.Cain025001.Adjustment14
    class ISO20022.Cain025001.ServiceStartEnd3 {
        + JrnyDtAndTm  : DateTime
        + JrnyData  : String
        + JrnyTp  : String
        + TmSgmt  : String
        + DtAndTm  : DateTime
        + Ctct  : ISO20022.Cain025001.ContactBusiness1
        + Adr  : ISO20022.Cain025001.Address2
        + LctnCd  : String
        + Lctn  : String
    }
    ISO20022.Cain025001.ServiceStartEnd3 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.ServiceStartEnd3 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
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
    ISO20022.Cain025001.SettlementService6 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.ShippingData3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Packg  : global::System.Collections.Generic.List~ISO20022.Cain025001.ShippingPackage3~
        + NbOfPackgs  : String
        + SummryCmmdtyId  : String
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + NetAmt  : Decimal
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + MiscExpnss  : Decimal
        + IncntivAmt  : Decimal
        + SvcDscrptrCd  : String
        + InvcCreDtTm  : DateTime
        + InvcNb  : String
    }
    ISO20022.Cain025001.ShippingData3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.ShippingData3 *-- ISO20022.Cain025001.ShippingPackage3
    ISO20022.Cain025001.ShippingData3 *-- ISO20022.Cain025001.Tax41
    class ISO20022.Cain025001.ShippingPackage3 {
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + Pdct  : global::System.Collections.Generic.List~ISO20022.Cain025001.Product8~
        + NbOfUnits  : Decimal
        + OthrWghtUnit  : String
        + WghtUnit  : String
        + DlvryTm  : DateTime
        + DlvryDt  : DateTime
        + DlvryInstrs  : String
        + DlvryCtct  : ISO20022.Cain025001.ContactPersonal1
        + DlvryAdr  : ISO20022.Cain025001.Address2
        + DlvryNoteNb  : String
        + PckpTm  : DateTime
        + PckpDt  : DateTime
        + SpplrInstrs  : String
        + SpplrCtct  : ISO20022.Cain025001.ContactBusiness1
        + SpplrAdr  : ISO20022.Cain025001.Address2
        + SpplrId  : ISO20022.Cain025001.PartyIdentification285
        + SpplrNm  : String
        + TrckgNb  : String
    }
    ISO20022.Cain025001.ShippingPackage3 *-- ISO20022.Cain025001.Product8
    ISO20022.Cain025001.ShippingPackage3 *-- ISO20022.Cain025001.ContactPersonal1
    ISO20022.Cain025001.ShippingPackage3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.ShippingPackage3 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.ShippingPackage3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.ShippingPackage3 *-- ISO20022.Cain025001.PartyIdentification285
    class ISO20022.Cain025001.SponsoredMerchant3 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain025001.LocalData12~
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + GeogcLctn  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain025001.Address2
        + LglCorpNm  : String
        + CmonNm  : String
        + Frgn  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain025001.SponsoredMerchant3 *-- ISO20022.Cain025001.LocalData12
    ISO20022.Cain025001.SponsoredMerchant3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.SponsoredMerchant3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.SponsoredMerchant3 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.StorageLocation1Code {
        TPWL = 
        OTHP = 
        OTHN = 
        ONFL = 
        ISWL = 
        DVCE = 
        CAWL = 
    }
    class ISO20022.Cain025001.SupplementaryData1 {
        + Envlp  : ISO20022.Cain025001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Cain025001.SupplementaryData1 *-- ISO20022.Cain025001.SupplementaryDataEnvelope1
    class ISO20022.Cain025001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Cain025001.Tax41 {
        + CdtDbt  : String
        + InclInTtl  : String
        + Rate  : Decimal
        + Amt  : Decimal
        + XmptRsn  : String
        + Xmptn  : String
        + Desc  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.TaxReclaimMethod1Code {
        OTHR = 
        INSU = 
        INPS = 
        INPP = 
    }
    class ISO20022.Cain025001.TelecomServices3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain025001.TelecomServicesLineItem3~
        + TtlTax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + BllgEvt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Amount22~
        + BllgEnd  : DateTime
        + BllgStart  : DateTime
        + CstmrPhne  : String
        + CstmrNm  : String
        + CstmrAcctNb  : String
    }
    ISO20022.Cain025001.TelecomServices3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.TelecomServices3 *-- ISO20022.Cain025001.TelecomServicesLineItem3
    ISO20022.Cain025001.TelecomServices3 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.TelecomServices3 *-- ISO20022.Cain025001.Amount22
    class ISO20022.Cain025001.TelecomServicesLineItem3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Desc  : String
        + TtlAmt  : Decimal
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + Chrg  : global::System.Collections.Generic.List~ISO20022.Cain025001.Amount23~
        + CallToCtry  : String
        + CallToCtrySubDvsnMnr  : String
        + CallToCtrySubDvsnMjr  : String
        + CallToCity  : String
        + CallToPhne  : String
        + CallToOthrTp  : String
        + CallToTp  : String
        + CallFrCtry  : String
        + CallFrCtrySubDvsnMnr  : String
        + CallFrCtrySubDvsnMjr  : String
        + CallFrCity  : String
        + CallFrPhne  : String
        + CallFrOthrTp  : String
        + CallFrTp  : String
        + Drtn  : DateTime
        + TmPrd  : String
        + StartDtTm  : DateTime
    }
    ISO20022.Cain025001.TelecomServicesLineItem3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.TelecomServicesLineItem3 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.TelecomServicesLineItem3 *-- ISO20022.Cain025001.Amount23
    class ISO20022.Cain025001.TelephonyCallType1Code {
        ICPC = 
        OTCL = 
        OTHN = 
        OTHP = 
        OGPC = 
        PAGE = 
        TFPC = 
        VCML = 
    }
    class ISO20022.Cain025001.TemporaryServices3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + SbttlAmt  : Decimal
        + MiscExpnss  : global::System.Collections.Generic.List~ISO20022.Cain025001.Amount13~
        + Chrg  : global::System.Collections.Generic.List~ISO20022.Cain025001.Amount12~
        + WkEndg  : DateTime
        + TmSheet  : String
        + SummryCmmdtyId  : String
        + DscntAmt  : Decimal
        + FlatRateInd  : String
        + JobEndDt  : DateTime
        + JobDrtn  : String
        + JobStartDt  : DateTime
        + JobDesc  : String
        + JobCd  : String
        + MplyeePrfssnlLvl  : String
        + MplyeeNm  : String
        + MplyeeId  : String
        + MplyeePrsnlId  : String
        + CpnySprvsr  : String
        + CpnyId  : ISO20022.Cain025001.PartyIdentification285
        + CpnyDept  : String
        + CpnyNm  : String
    }
    ISO20022.Cain025001.TemporaryServices3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.TemporaryServices3 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.TemporaryServices3 *-- ISO20022.Cain025001.Amount13
    ISO20022.Cain025001.TemporaryServices3 *-- ISO20022.Cain025001.Amount12
    ISO20022.Cain025001.TemporaryServices3 *-- ISO20022.Cain025001.PartyIdentification285
    class ISO20022.Cain025001.TemporaryServicesCharge1Code {
        HAZD = 
        HOLI = 
        NITE = 
        ONCL = 
        OTHN = 
        OTHP = 
        OVRT = 
        REGL = 
        WKND = 
    }
    class ISO20022.Cain025001.TimeSegment1Code {
        PMAN = 
        AMBN = 
    }
    class ISO20022.Cain025001.Token2 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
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
    ISO20022.Cain025001.Token2 *-- ISO20022.Cain025001.AdditionalData1
    class ISO20022.Cain025001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cain025001.TransactionIdentification53 {
        + AssoctdDataRef  : String
        + IssrRefData  : String
        + AcqrrRefNb  : String
        + AcqrrRefData  : String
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
    }
    class ISO20022.Cain025001.TransportType1Code {
        SHIP = 
        RAIL = 
        OTHP = 
        OTHN = 
        BUSS = 
        AIRR = 
    }
    class ISO20022.Cain025001.TravelAgency4 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + TrvlPackg  : global::System.Collections.Generic.List~ISO20022.Cain025001.TravelAgencyPackage2~
        + Ctct  : ISO20022.Cain025001.ContactBusiness1
        + Adr  : ISO20022.Cain025001.Address2
        + ShrtNm  : String
        + Nm  : String
        + IATACd  : String
        + Assgnr  : String
        + Cd  : String
    }
    ISO20022.Cain025001.TravelAgency4 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.TravelAgency4 *-- ISO20022.Cain025001.TravelAgencyPackage2
    ISO20022.Cain025001.TravelAgency4 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.TravelAgency4 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.TravelAgencyPackage2 {
        + Fee  : Decimal
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + CdtCardSlipNb  : String
        + DlvryOrdrNb  : String
        + DataSrc  : String
        + CstmrRef  : global::System.Collections.Generic.List~ISO20022.Cain025001.CustomerReference1~
        + NbInPty  : String
        + Tp  : String
        + RsvatnNb  : String
    }
    ISO20022.Cain025001.TravelAgencyPackage2 *-- ISO20022.Cain025001.CustomerReference1
    class ISO20022.Cain025001.TravelDocument2 {
        + Ctry  : String
        + XprtnDt  : DateTime
        + IssncDt  : DateTime
        + Assgnr  : String
        + Id  : String
        + Form  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.TripLeg3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + LltyPrgrmm  : ISO20022.Cain025001.LoyaltyProgramme4
        + PrcdrId  : String
        + CdtRsnCd  : String
        + Amt  : global::System.Collections.Generic.List~ISO20022.Cain025001.AmountDetails3~
        + Insrnc  : String
        + FairBsisCd  : String
        + NonDrctRouteCd  : String
        + StopOver  : String
        + Drtn  : String
        + Arrvl  : ISO20022.Cain025001.DepartureOrArrival1
        + Dprture  : ISO20022.Cain025001.DepartureOrArrival1
        + SvcClss  : String
        + RouteNb  : String
        + IATACd  : String
        + CrrierCd  : String
        + CrrierNm  : String
        + CmmdtyCd  : String
        + OthrTrnsprtTp  : String
        + TrnsprtTp  : String
        + Doc  : global::System.Collections.Generic.List~ISO20022.Cain025001.DocumentReference1~
        + OrgnlRsvatnNb  : String
        + OrgnlRsvatnSys  : String
        + RsvatnNb  : String
        + RsvatnSys  : String
        + RcrdLctrNb  : String
        + XchgdTcktNb  : String
        + XchgdTckt  : String
        + TcktRstrctns  : String
        + OpnTckt  : String
        + RstrctdTckt  : String
        + CnjnctnTcktNb  : String
        + TcktIsseLctn  : String
        + TcktIsseDt  : DateTime
        + TcktIssr  : String
        + TcktNb  : String
        + SeqNb  : String
    }
    ISO20022.Cain025001.TripLeg3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.TripLeg3 *-- ISO20022.Cain025001.LoyaltyProgramme4
    ISO20022.Cain025001.TripLeg3 *-- ISO20022.Cain025001.AmountDetails3
    ISO20022.Cain025001.TripLeg3 *-- ISO20022.Cain025001.DepartureOrArrival1
    ISO20022.Cain025001.TripLeg3 *-- ISO20022.Cain025001.DepartureOrArrival1
    ISO20022.Cain025001.TripLeg3 *-- ISO20022.Cain025001.DocumentReference1
    class ISO20022.Cain025001.TypeOfAmount19Code {
        USGE = 
        OTHP = 
        OTHN = 
        MISC = 
        LNDS = 
        INSU = 
        CONN = 
    }
    class ISO20022.Cain025001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
    }
    class ISO20022.Cain025001.TypeOfAmount22Code {
        RESD = 
        PRXY = 
        MAXI = 
        ESTM = 
        DPST = 
        DFLT = 
        ACTL = 
    }
    class ISO20022.Cain025001.TypeTypeOfAmount23Code {
        FEES = 
        TKDL = 
        UPGD = 
        TOUR = 
        TOTL = 
        PRPY = 
        PHNE = 
        PETC = 
        OTHP = 
        OTHN = 
        MISC = 
        INSU = 
        FDBV = 
        FARE = 
        EXTR = 
        EXTF = 
        EXTK = 
        DUTY = 
        CLUB = 
        CHTC = 
        CARG = 
        BAGG = 
        AMTH = 
    }
    class ISO20022.Cain025001.UnitOfMeasure10Code {
        MILE = 
        KMET = 
    }
    class ISO20022.Cain025001.UnitOfMeasure1Code {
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
    class ISO20022.Cain025001.Vehicle2 {
        + Data  : String
        + NtryMd  : String
        + Tp  : String
    }
    class ISO20022.Cain025001.Vehicle6 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.Vehicle2~
        + OnBrdDgnstcs  : ISO20022.Cain025001.OnBoardDiagnostics1
        + MntncId  : String
        + Hbmtr  : Decimal
        + Odmtr  : Decimal
        + Rplcmnt  : String
        + TagNtryMd  : String
        + Tag  : String
        + TrlrNb  : String
        + UnitNb  : String
        + SubFleetNb  : String
        + FleetNb  : String
        + IdNb  : String
        + Nb  : String
    }
    ISO20022.Cain025001.Vehicle6 *-- ISO20022.Cain025001.Vehicle2
    ISO20022.Cain025001.Vehicle6 *-- ISO20022.Cain025001.OnBoardDiagnostics1
    class ISO20022.Cain025001.VehicleRentalAgreement3 {
        + LltyPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain025001.LoyaltyProgramme5~
        + DscntPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain025001.Discount3~
        + EstmtdTax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Amount21~
        + Insrnc  : String
        + RntlDtls  : ISO20022.Cain025001.RentalDetails3
        + RntlRate  : global::System.Collections.Generic.List~ISO20022.Cain025001.RentalRate2~
        + TrvlDstnc  : ISO20022.Cain025001.Distance1
        + RegnNb  : String
        + Mdl  : String
        + Make  : String
        + Clss  : String
        + Drtn  : String
        + ChckInTm  : DateTime
        + ChckInDt  : DateTime
        + RtrLctn  : ISO20022.Cain025001.Address2
        + ChckOutTm  : DateTime
        + ChckOutDt  : DateTime
        + PckpLctn  : global::System.Collections.Generic.List~ISO20022.Cain025001.Address2~
        + RntlLctn  : ISO20022.Cain025001.Address2
        + Adjstd  : String
        + Nb  : String
    }
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.LoyaltyProgramme5
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Discount3
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Amount21
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.RentalDetails3
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.RentalRate2
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Distance1
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.VehicleRentalAgreement3 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.VehicleRentalInvoice3 {
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain025001.Tax41~
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain025001.Amount21~
        + Insrnc  : String
        + SummryCmmdtyId  : String
        + Chrg  : global::System.Collections.Generic.List~ISO20022.Cain025001.RentalRate1~
        + DstncRate  : Decimal
        + FreeDstnc  : String
        + TtlDstnc  : String
        + OdmtrRtr  : String
        + OdmtrStart  : String
        + DstncUnit  : String
        + RegnNbPrvdd  : String
        + MdlPrvdd  : String
        + MakePrvdd  : String
        + ClssPrvdd  : String
        + RegnNbInvcd  : String
        + MdlInvcd  : String
        + MakeInvcd  : String
        + ClssInvcd  : String
        + Drtn  : String
        + ChckInTm  : DateTime
        + ChckInDt  : DateTime
        + ChckOutTm  : DateTime
        + ChckOutDt  : DateTime
        + RtrLctn  : ISO20022.Cain025001.Address2
        + Adjstd  : String
        + NoShow  : String
    }
    ISO20022.Cain025001.VehicleRentalInvoice3 *-- ISO20022.Cain025001.Tax41
    ISO20022.Cain025001.VehicleRentalInvoice3 *-- ISO20022.Cain025001.Amount21
    ISO20022.Cain025001.VehicleRentalInvoice3 *-- ISO20022.Cain025001.RentalRate1
    ISO20022.Cain025001.VehicleRentalInvoice3 *-- ISO20022.Cain025001.Address2
    class ISO20022.Cain025001.VehicleRentalService3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain025001.AdditionalData1~
        + RntlInvc  : ISO20022.Cain025001.VehicleRentalInvoice3
        + RntlAgrmt  : ISO20022.Cain025001.VehicleRentalAgreement3
        + SummryCmmdtyId  : String
        + LltyPrgrmm  : ISO20022.Cain025001.LoyaltyProgramme4
        + AddtlDrvr  : global::System.Collections.Generic.List~ISO20022.Cain025001.DriverInParty3~
        + PmryDrvr  : ISO20022.Cain025001.DriverInParty3
        + RntrCorpIdrAssgnr  : String
        + RntrCorpIdr  : String
        + RntrCorpNm  : String
        + RntrNm  : String
        + CpnyOthrTp  : String
        + CpnyTp  : String
        + CpnyCtct  : ISO20022.Cain025001.ContactBusiness1
        + CpnyAdr  : ISO20022.Cain025001.Address2
        + CpnyId  : ISO20022.Cain025001.PartyIdentification285
        + CpnyNm  : String
    }
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.AdditionalData1
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.VehicleRentalInvoice3
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.VehicleRentalAgreement3
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.LoyaltyProgramme4
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.DriverInParty3
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.DriverInParty3
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.ContactBusiness1
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.Address2
    ISO20022.Cain025001.VehicleRentalService3 *-- ISO20022.Cain025001.PartyIdentification285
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

## Value ISO20022.Cain025001.AddendumData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData2>||XmlElement()||
|+|TempSvcs|global::System.Collections.Generic.List<ISO20022.Cain025001.TemporaryServices3>||XmlElement()||
|+|TelecomSvcs|ISO20022.Cain025001.TelecomServices3||XmlElement()||
|+|ShppgData|ISO20022.Cain025001.ShippingData3||XmlElement()||
|+|Ldgg|global::System.Collections.Generic.List<ISO20022.Cain025001.Lodging4>||XmlElement()||
|+|VhclRntl|global::System.Collections.Generic.List<ISO20022.Cain025001.VehicleRentalService3>||XmlElement()||
|+|PssngrTrnsprt|ISO20022.Cain025001.PassengerTransport3||XmlElement()||
|+|TrvlAgcy|global::System.Collections.Generic.List<ISO20022.Cain025001.TravelAgency4>||XmlElement()||
|+|Invc|ISO20022.Cain025001.Invoice3||XmlElement()||
|+|Fleet|ISO20022.Cain025001.FleetData6||XmlElement()||
|+|Sale|ISO20022.Cain025001.Sale3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""TempSvcs""",TempSvcs),validElement(TempSvcs),validElement(TelecomSvcs),validElement(ShppgData),validList("""Ldgg""",Ldgg),validElement(Ldgg),validList("""VhclRntl""",VhclRntl),validElement(VhclRntl),validElement(PssngrTrnsprt),validList("""TrvlAgcy""",TrvlAgcy),validElement(TrvlAgcy),validElement(Invc),validElement(Fleet),validElement(Sale))|

---

## Entity ISO20022.Cain025001.AddendumInitiationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain025001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain025001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain025001.ProtectedData2>||XmlElement()||
|#|AdddmData|ISO20022.Cain025001.AddendumData6||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData2>||XmlElement()||
|#|Rcncltn|ISO20022.Cain025001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cain025001.SettlementService6||XmlElement()||
|#|Jursdctn|ISO20022.Cain025001.Jurisdiction2||XmlElement()||
|#|Cstmr|ISO20022.Cain025001.Customer4||XmlElement()||
|#|Accptr|ISO20022.Cain025001.PartyIdentification288||XmlElement()||
|#|OrgnlDataElmts|ISO20022.Cain025001.OriginalDataElements3||XmlElement()||
|#|Tkn|ISO20022.Cain025001.Token2||XmlElement()||
|#|TxId|ISO20022.Cain025001.TransactionIdentification53||XmlElement()||
|#|Prgrmm|global::System.Collections.Generic.List<ISO20022.Cain025001.ProgrammeMode5>||XmlElement()||
|#|Dstn|ISO20022.Cain025001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cain025001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain025001.PartyIdentification286||XmlElement()||
|#|Card|ISO20022.Cain025001.CardData14||XmlElement()||
|#|Sndr|ISO20022.Cain025001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cain025001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain025001.PartyIdentification286||XmlElement()||
|#|TxDesc|String||XmlElement()||
|#|DataSrc|String||XmlElement()||
|#|Hdr|ISO20022.Cain025001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validElement(AdddmData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validElement(Cstmr),validElement(Accptr),validElement(OrgnlDataElmts),validElement(Tkn),validElement(TxId),validList("""Prgrmm""",Prgrmm),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(Hdr))|

---

## Enum ISO20022.Cain025001.AddendumTaxType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DPTX|Int32||XmlEnum("""DPTX""")||
||TNRT|Int32||XmlEnum("""TNRT""")||
||WITH|Int32||XmlEnum("""WITH""")||
||WITL|Int32||XmlEnum("""WITL""")||
||WITF|Int32||XmlEnum("""WITF""")||
||WESV|Int32||XmlEnum("""WESV""")||
||WTAX|Int32||XmlEnum("""WTAX""")||
||VATB|Int32||XmlEnum("""VATB""")||
||VATA|Int32||XmlEnum("""VATA""")||
||UUTX|Int32||XmlEnum("""UUTX""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||TRAX|Int32||XmlEnum("""TRAX""")||
||THTX|Int32||XmlEnum("""THTX""")||
||TELT|Int32||XmlEnum("""TELT""")||
||TDDT|Int32||XmlEnum("""TDDT""")||
||CTAX|Int32||XmlEnum("""CTAX""")||
||SUTX|Int32||XmlEnum("""SUTX""")||
||STEX|Int32||XmlEnum("""STEX""")||
||STSL|Int32||XmlEnum("""STSL""")||
||STAT|Int32||XmlEnum("""STAT""")||
||SSTX|Int32||XmlEnum("""SSTX""")||
||SRTX|Int32||XmlEnum("""SRTX""")||
||SPTG|Int32||XmlEnum("""SPTG""")||
||SPFT|Int32||XmlEnum("""SPFT""")||
||SPTS|Int32||XmlEnum("""SPTS""")||
||STPT|Int32||XmlEnum("""STPT""")||
||SETX|Int32||XmlEnum("""SETX""")||
||SLTX|Int32||XmlEnum("""SLTX""")||
||SLST|Int32||XmlEnum("""SLST""")||
||STAM|Int32||XmlEnum("""STAM""")||
||STTA|Int32||XmlEnum("""STTA""")||
||SPTX|Int32||XmlEnum("""SPTX""")||
||SCTX|Int32||XmlEnum("""SCTX""")||
||SAUT|Int32||XmlEnum("""SAUT""")||
||ROVI|Int32||XmlEnum("""ROVI""")||
||RVAT|Int32||XmlEnum("""RVAT""")||
||ROTX|Int32||XmlEnum("""ROTX""")||
||RCSD|Int32||XmlEnum("""RCSD""")||
||RCSB|Int32||XmlEnum("""RCSB""")||
||ROCI|Int32||XmlEnum("""ROCI""")||
||QUST|Int32||XmlEnum("""QUST""")||
||PHET|Int32||XmlEnum("""PHET""")||
||PROV|Int32||XmlEnum("""PROV""")||
||PPTX|Int32||XmlEnum("""PPTX""")||
||PSTX|Int32||XmlEnum("""PSTX""")||
||PRTX|Int32||XmlEnum("""PRTX""")||
||POTX|Int32||XmlEnum("""POTX""")||
||LEVY|Int32||XmlEnum("""LEVY""")||
||OTTX|Int32||XmlEnum("""OTTX""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OPTX|Int32||XmlEnum("""OPTX""")||
||OCTX|Int32||XmlEnum("""OCTX""")||
||NATI|Int32||XmlEnum("""NATI""")||
||COUN|Int32||XmlEnum("""COUN""")||
||MUDE|Int32||XmlEnum("""MUDE""")||
||MUTX|Int32||XmlEnum("""MUTX""")||
||MITX|Int32||XmlEnum("""MITX""")||
||METX|Int32||XmlEnum("""METX""")||
||MATX|Int32||XmlEnum("""MATX""")||
||LUTX|Int32||XmlEnum("""LUTX""")||
||LOCL|Int32||XmlEnum("""LOCL""")||
||LSTX|Int32||XmlEnum("""LSTX""")||
||LOCO|Int32||XmlEnum("""LOCO""")||
||LITX|Int32||XmlEnum("""LITX""")||
||FLST|Int32||XmlEnum("""FLST""")||
||LTTX|Int32||XmlEnum("""LTTX""")||
||INPO|Int32||XmlEnum("""INPO""")||
||INHT|Int32||XmlEnum("""INHT""")||
||HWTX|Int32||XmlEnum("""HWTX""")||
||HSTX|Int32||XmlEnum("""HSTX""")||
||HATX|Int32||XmlEnum("""HATX""")||
||HVAT|Int32||XmlEnum("""HVAT""")||
||GRTX|Int32||XmlEnum("""GRTX""")||
||GCAT|Int32||XmlEnum("""GCAT""")||
||GIFT|Int32||XmlEnum("""GIFT""")||
||FUVT|Int32||XmlEnum("""FUVT""")||
||FSFT|Int32||XmlEnum("""FSFT""")||
||FSTX|Int32||XmlEnum("""FSTX""")||
||FRTX|Int32||XmlEnum("""FRTX""")||
||FICA|Int32||XmlEnum("""FICA""")||
||FSST|Int32||XmlEnum("""FSST""")||
||FIMT|Int32||XmlEnum("""FIMT""")||
||FVTS|Int32||XmlEnum("""FVTS""")||
||FVAT|Int32||XmlEnum("""FVAT""")||
||FETX|Int32||XmlEnum("""FETX""")||
||FNST|Int32||XmlEnum("""FNST""")||
||FEXT|Int32||XmlEnum("""FEXT""")||
||EXEC|Int32||XmlEnum("""EXEC""")||
||EUTR|Int32||XmlEnum("""EUTR""")||
||EQTX|Int32||XmlEnum("""EQTX""")||
||EQUL|Int32||XmlEnum("""EQUL""")||
||ENVT|Int32||XmlEnum("""ENVT""")||
||ESET|Int32||XmlEnum("""ESET""")||
||ENTX|Int32||XmlEnum("""ENTX""")||
||EMRT|Int32||XmlEnum("""EMRT""")||
||EMST|Int32||XmlEnum("""EMST""")||
||EMET|Int32||XmlEnum("""EMET""")||
||EMUT|Int32||XmlEnum("""EMUT""")||
||EMIT|Int32||XmlEnum("""EMIT""")||
||DUTY|Int32||XmlEnum("""DUTY""")||
||DLTX|Int32||XmlEnum("""DLTX""")||
||CUST|Int32||XmlEnum("""CUST""")||
||COTX|Int32||XmlEnum("""COTX""")||
||CORT|Int32||XmlEnum("""CORT""")||
||CPST|Int32||XmlEnum("""CPST""")||
||COAX|Int32||XmlEnum("""COAX""")||
||CITX|Int32||XmlEnum("""CITX""")||
||CSTX|Int32||XmlEnum("""CSTX""")||
||CRTX|Int32||XmlEnum("""CRTX""")||
||NKAP|Int32||XmlEnum("""NKAP""")||
||KAPA|Int32||XmlEnum("""KAPA""")||
||BPTX|Int32||XmlEnum("""BPTX""")||
||ASNT|Int32||XmlEnum("""ASNT""")||
||ALMI|Int32||XmlEnum("""ALMI""")||
||TOTL|Int32||XmlEnum("""TOTL""")||

---

## Value ISO20022.Cain025001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Cain025001.AdditionalFee3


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RcncltnCcy""",RcncltnCcy,"""[0-9]{3,3)"""),validPattern("""Ccy""",Ccy,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain025001.AdditionalInformation31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|String||XmlElement()||
|+|AlphaNmrc|String||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nmrc""",Nmrc,"""[0-9]{1,35)"""))|

---

## Value ISO20022.Cain025001.Address2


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3)"""),validPattern("""CtrySubDvsnMjr""",CtrySubDvsnMjr,"""[A-Z]{2,3)"""),validPattern("""CtrySubDvsnMnr""",CtrySubDvsnMnr,"""[A-Z]{2,3)"""))|

---

## Value ISO20022.Cain025001.Adjustment13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxOnOrgnlAmt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Pctg|Decimal||XmlElement()||
|+|PrmtnCd|String||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|AddtlTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Adjustment14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxOnOrgnlAmt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Pctg|Decimal||XmlElement()||
|+|UnitPric|Decimal||XmlElement()||
|+|Qty|Decimal||XmlElement()||
|+|PrmtnCpnNb|String||XmlElement()||
|+|PrmtnCd|String||XmlElement()||
|+|PrmtnElgblty|String||XmlElement()||
|+|Rsn|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|AddtlTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain025001.Algorithm13Code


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

## Enum ISO20022.Cain025001.Algorithm20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cain025001.Algorithm23Code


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

## Enum ISO20022.Cain025001.Algorithm5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cain025001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Cain025001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Cain025001.AlgorithmIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain025001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain025001.AlgorithmIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.AlgorithmIdentification27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain025001.Parameter13||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain025001.AlgorithmIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain025001.Parameter14||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain025001.Amount12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Hrs|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Hrs""",Hrs,"""[0-9]{1,6)"""))|

---

## Value ISO20022.Cain025001.Amount13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|Decimal||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Amount21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrNtfd|String||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Amount22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Desc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax))|

---

## Value ISO20022.Cain025001.Amount23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.AmountDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax))|

---

## Value ISO20022.Cain025001.AncillaryPurchase3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|Fee|Decimal||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|CdtRsnCd|String||XmlElement()||
|+|SvcPrvdrSvcTp|String||XmlElement()||
|+|SvcSubCtgyCd|String||XmlElement()||
|+|SvcCtgyCd|String||XmlElement()||
|+|RltdDocNb|String||XmlElement()||
|+|DocNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Tax""",Tax),validElement(Tax))|

---

## Enum ISO20022.Cain025001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Cain025001.AuthorisedAmount2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Authority1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|CtrySubDvsnMnrNm|String||XmlElement()||
|+|CtrySubDvsnMjrNm|String||XmlElement()||
|+|CtrySubDvsnMnr|String||XmlElement()||
|+|CtrySubDvsnMjr|String||XmlElement()||
|+|Ctry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CtrySubDvsnMnr""",CtrySubDvsnMnr,"""[A-Z]{2,3)"""),validPattern("""CtrySubDvsnMjr""",CtrySubDvsnMjr,"""[A-Z]{2,3)"""),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain025001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15)"""))|

---

## Enum ISO20022.Cain025001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Enum ISO20022.Cain025001.CarRentalActivity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||PETP|Int32||XmlEnum("""PETP""")||
||INDV|Int32||XmlEnum("""INDV""")||
||GLBL|Int32||XmlEnum("""GLBL""")||
||CARS|Int32||XmlEnum("""CARS""")||

---

## Enum ISO20022.Cain025001.CarRentalServiceType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TOWI|Int32||XmlEnum("""TOWI""")||
||TOLL|Int32||XmlEnum("""TOLL""")||
||SMOK|Int32||XmlEnum("""SMOK""")||
||REGD|Int32||XmlEnum("""REGD""")||
||PHON|Int32||XmlEnum("""PHON""")||
||PFIN|Int32||XmlEnum("""PFIN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||
||PARK|Int32||XmlEnum("""PARK""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ONEW|Int32||XmlEnum("""ONEW""")||
||NOSH|Int32||XmlEnum("""NOSH""")||
||NAVI|Int32||XmlEnum("""NAVI""")||
||MISC|Int32||XmlEnum("""MISC""")||
||LDIN|Int32||XmlEnum("""LDIN""")||
||LIIN|Int32||XmlEnum("""LIIN""")||
||LATE|Int32||XmlEnum("""LATE""")||
||INSU|Int32||XmlEnum("""INSU""")||
||GPSY|Int32||XmlEnum("""GPSY""")||
||GARA|Int32||XmlEnum("""GARA""")||
||FUEL|Int32||XmlEnum("""FUEL""")||
||FINE|Int32||XmlEnum("""FINE""")||
||EXHR|Int32||XmlEnum("""EXHR""")||
||EXDI|Int32||XmlEnum("""EXDI""")||
||EXDY|Int32||XmlEnum("""EXDY""")||
||EXTC|Int32||XmlEnum("""EXTC""")||
||ENTE|Int32||XmlEnum("""ENTE""")||
||DPOF|Int32||XmlEnum("""DPOF""")||
||DLVR|Int32||XmlEnum("""DLVR""")||
||DMGS|Int32||XmlEnum("""DMGS""")||
||CLEA|Int32||XmlEnum("""CLEA""")||
||BAST|Int32||XmlEnum("""BAST""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||ADJM|Int32||XmlEnum("""ADJM""")||

---

## Value ISO20022.Cain025001.CardData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtflIdr|String||XmlElement()||
|+|PmtAcctRef|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3)"""),validPattern("""PAN""",PAN,"""[0-9]{1,19)"""))|

---

## Enum ISO20022.Cain025001.CardDataReading5Code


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

## Value ISO20022.Cain025001.CardholderName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Cain025001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Enum ISO20022.Cain025001.CompanyAssigner2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||TRAG|Int32||XmlEnum("""TRAG""")||
||LEII|Int32||XmlEnum("""LEII""")||
||CPNY|Int32||XmlEnum("""CPNY""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||ASSO|Int32||XmlEnum("""ASSO""")||

---

## Value ISO20022.Cain025001.ContactBusiness1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Lang|String||XmlElement()||
|+|URL|String||XmlElement()||
|+|Fax|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|TollFreePhne|String||XmlElement()||
|+|PrprtyPhne|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,2)"""),validPattern("""Fax""",Fax,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""TollFreePhne""",TollFreePhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""PrprtyPhne""",PrprtyPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""Phne""",Phne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Cain025001.ContactPersonal1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,2)"""),validPattern("""BizFax""",BizFax,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""HomeFax""",HomeFax,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""OthrPhne""",OthrPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""MobPhne""",MobPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""BizPhne""",BizPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""HomePhne""",HomePhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Cain025001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Cain025001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8)"""),validElement(MACData))|

---

## Enum ISO20022.Cain025001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Cain025001.ContentType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFSE|Int32||XmlEnum("""IFSE""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Enum ISO20022.Cain025001.CorporateTaxType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CORP|Int32||XmlEnum("""CORP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMBS|Int32||XmlEnum("""SMBS""")||

---

## Value ISO20022.Cain025001.Credentials3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|ISO20022.Cain025001.Authority1||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|Val|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Assgnr))|

---

## Enum ISO20022.Cain025001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Cain025001.Customer4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrRltsh|String||XmlElement()||
|+|VIPInd|String||XmlElement()||
|+|AuthrsdCtctPhneNb|String||XmlElement()||
|+|AuthrsdCtctNm|String||XmlElement()||
|+|AuthrsdCtctCpny|String||XmlElement()||
|+|TaxRegnId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|RefNb|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AuthrsdCtctPhneNb""",AuthrsdCtctPhneNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Cain025001.Customer9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctct|ISO20022.Cain025001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|Age|String||XmlElement()||
|+|CstmrFileRefNb|String||XmlElement()||
|+|Id|ISO20022.Cain025001.Credentials3||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ctct),validElement(Adr),validPattern("""Age""",Age,"""[0-9]{1,2)"""),validElement(Id))|

---

## Enum ISO20022.Cain025001.CustomerAssigner1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAY|Int32||XmlEnum("""TRAY""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ONFL|Int32||XmlEnum("""ONFL""")||
||CUST|Int32||XmlEnum("""CUST""")||
||CRCY|Int32||XmlEnum("""CRCY""")||
||AUTH|Int32||XmlEnum("""AUTH""")||

---

## Value ISO20022.Cain025001.CustomerReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtl|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain025001.CustomerType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CPNY|Int32||XmlEnum("""CPNY""")||
||CSMR|Int32||XmlEnum("""CSMR""")||

---

## Value ISO20022.Cain025001.DateTime2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.DepartureOrArrival1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Lctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.DepartureOrArrival2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|RouteNb|String||XmlElement()||
|+|CrrierCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RouteNb""",RouteNb,"""[0-9]{1,35)"""))|

---

## Value ISO20022.Cain025001.Discount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Distance1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|FreeDstnc|String||XmlElement()||
|+|TtlDstnc|String||XmlElement()||
|+|OdmtrRtr|String||XmlElement()||
|+|OdmtrStart|String||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FreeDstnc""",FreeDstnc,"""[0-9]{1,10)"""),validPattern("""TtlDstnc""",TtlDstnc,"""[0-9]{1,10)"""),validPattern("""OdmtrRtr""",OdmtrRtr,"""[0-9]{1,10)"""),validPattern("""OdmtrStart""",OdmtrStart,"""[0-9]{1,10)"""))|

---

## Type ISO20022.Cain025001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AdddmInitn|ISO20022.Cain025001.AddendumInitiationV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AdddmInitn))|

---

## Value ISO20022.Cain025001.DocumentReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Driver3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|ISO20022.Cain025001.AdditionalData1||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain025001.TravelDocument2>||XmlElement()||
|+|DeptNb|String||XmlElement()||
|+|MplyeeId|String||XmlElement()||
|+|Mplyr|String||XmlElement()||
|+|LicOthrAuthrty|String||XmlElement()||
|+|LicCtrySubDvsnMnr|String||XmlElement()||
|+|LicCtrySubDvsnMjr|String||XmlElement()||
|+|LicCtry|String||XmlElement()||
|+|LicXprtnDt|DateTime||XmlElement()||
|+|LicIssncDt|DateTime||XmlElement()||
|+|LicAssgnr|String||XmlElement()||
|+|LicId|String||XmlElement()||
|+|LicForm|String||XmlElement()||
|+|LicTp|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""LicCtrySubDvsnMnr""",LicCtrySubDvsnMnr,"""[A-Z]{2,3)"""),validPattern("""LicCtrySubDvsnMjr""",LicCtrySubDvsnMjr,"""[A-Z]{2,3)"""),validPattern("""LicCtry""",LicCtry,"""[A-Z]{2,3)"""))|

---

## Value ISO20022.Cain025001.DriverInParty3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LicOthrAuthrty|String||XmlElement()||
|+|LicCtrySubDvsnMnr|String||XmlElement()||
|+|LicCtrySubDvsnMjr|String||XmlElement()||
|+|LicCtry|String||XmlElement()||
|+|LicXprtnDt|DateTime||XmlElement()||
|+|LicIssncDt|DateTime||XmlElement()||
|+|LicAssgnr|String||XmlElement()||
|+|LicId|String||XmlElement()||
|+|LicForm|String||XmlElement()||
|+|LicTp|String||XmlElement()||
|+|DrvrCrdntl|global::System.Collections.Generic.List<ISO20022.Cain025001.TravelDocument2>||XmlElement()||
|+|Age|String||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|Ctct|ISO20022.Cain025001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LicCtrySubDvsnMnr""",LicCtrySubDvsnMnr,"""[A-Z]{2,3)"""),validPattern("""LicCtrySubDvsnMjr""",LicCtrySubDvsnMjr,"""[A-Z]{2,3)"""),validPattern("""LicCtry""",LicCtry,"""[A-Z]{2,3)"""),validList("""DrvrCrdntl""",DrvrCrdntl),validElement(DrvrCrdntl),validPattern("""Age""",Age,"""[0-9]{1,2)"""),validElement(Ctct),validElement(Adr))|

---

## Value ISO20022.Cain025001.EncryptedContent8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdDataElmt|global::System.Collections.Generic.List<ISO20022.Cain025001.EncryptedDataElement2>||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Cain025001.AlgorithmIdentification25||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdDataElmt""",NcrptdDataElmt),validList("""NcrptdDataElmt""",NcrptdDataElmt),validElement(NcrptdDataElmt),validElement(CnttNcrptnAlgo))|

---

## Value ISO20022.Cain025001.EncryptedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdElmt|global::System.Collections.Generic.List<ISO20022.Cain025001.EncryptedDataElement2>||XmlElement()||
|+|NcrptdFrmt|String||XmlElement()||
|+|PddgMtd|String||XmlElement()||
|+|KeyIndx|String||XmlElement()||
|+|KeyPrtcn|String||XmlElement()||
|+|KeyLngth|String||XmlElement()||
|+|Algo|String||XmlElement()||
|+|DrvdInf|String||XmlElement()||
|+|KeySetIdr|String||XmlElement()||
|+|Ctrl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdElmt""",NcrptdElmt),validList("""NcrptdElmt""",NcrptdElmt),validElement(NcrptdElmt),validPattern("""NcrptdFrmt""",NcrptdFrmt,"""[0-9]{1,2)"""),validPattern("""PddgMtd""",PddgMtd,"""[0-9]{1,2)"""),validPattern("""KeyIndx""",KeyIndx,"""[0-9]{1,5)"""),validPattern("""KeyPrtcn""",KeyPrtcn,"""[0-9]{1,2)"""),validPattern("""KeyLngth""",KeyLngth,"""[0-9]{1,4)"""),validPattern("""Algo""",Algo,"""[0-9]{1,2)"""),validPattern("""DrvdInf""",DrvdInf,"""([0-9A-F][0-9A-F]){1,32)"""),validPattern("""KeySetIdr""",KeySetIdr,"""[0-9]{1,8)"""),validPattern("""Ctrl""",Ctrl,"""([0-9A-F][0-9A-F]){1)"""))|

---

## Value ISO20022.Cain025001.EncryptedData2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinry|String||XmlElement()||
|+|Binry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinry""",HexBinry,"""([0-9A-F][0-9A-F]){1,9999)"""),validChoice(HexBinry,Binry))|

---

## Value ISO20022.Cain025001.EncryptedDataElement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClearTxtFrmt|String||XmlElement()||
|+|ClearTxtFrmt|String||XmlElement()||
|+|Data|ISO20022.Cain025001.EncryptedData2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Data))|

---

## Enum ISO20022.Cain025001.EncryptedDataFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||HEXF|Int32||XmlEnum("""HEXF""")||
||EBCD|Int32||XmlEnum("""EBCD""")||
||BINF|Int32||XmlEnum("""BINF""")||
||ASCI|Int32||XmlEnum("""ASCI""")||

---

## Enum ISO20022.Cain025001.EncryptionFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBCE|Int32||XmlEnum("""CBCE""")||
||CTCE|Int32||XmlEnum("""CTCE""")||
||TR31|Int32||XmlEnum("""TR31""")||
||TR34|Int32||XmlEnum("""TR34""")||

---

## Value ISO20022.Cain025001.EnvelopedData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Cain025001.EncryptedContent8||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Cain025001.Recipient7Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Cain025001.FleetData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain025001.FleetLineItem5>||XmlElement()||
|+|AddtlNtrdData|ISO20022.Cain025001.AdditionalInformation31||XmlElement()||
|+|TxRltdData|global::System.Collections.Generic.List<ISO20022.Cain025001.FleetTransactionDetail1>||XmlElement()||
|+|LclAmnty|global::System.Collections.Generic.List<ISO20022.Cain025001.LocalAmenity1>||XmlElement()||
|+|TripDlvryTcktNb|String||XmlElement()||
|+|TripCtrlNb|String||XmlElement()||
|+|TripBllgId|String||XmlElement()||
|+|TripInvcNb|String||XmlElement()||
|+|TripWorkOrdr|String||XmlElement()||
|+|TripJobNb|String||XmlElement()||
|+|TripNb|String||XmlElement()||
|+|AgtFuelPrmptCd|String||XmlElement()||
|+|CardFuelPrmptCd|Decimal||XmlElement()||
|+|DrvrOrVhclCard|ISO20022.Cain025001.PlainCardData23||XmlElement()||
|+|Vhcl|ISO20022.Cain025001.Vehicle6||XmlElement()||
|+|Drvr|ISO20022.Cain025001.Driver3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validElement(AddtlNtrdData),validList("""TxRltdData""",TxRltdData),validElement(TxRltdData),validList("""LclAmnty""",LclAmnty),validElement(LclAmnty),validElement(DrvrOrVhclCard),validElement(Vhcl),validElement(Drvr))|

---

## Value ISO20022.Cain025001.FleetLineItem5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmtInclgTax|Decimal||XmlElement()||
|+|TtlAmtExclgTax|Decimal||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|NonTaxbl|String||XmlElement()||
|+|DscntAmt|Decimal||XmlElement()||
|+|PdctQty|Decimal||XmlElement()||
|+|OthrUnitOfMeasr|String||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
|+|UnitPric|Decimal||XmlElement()||
|+|UnitPricTax|String||XmlElement()||
|+|PdctCdAssgnr|String||XmlElement()||
|+|PdctQlfr|String||XmlElement()||
|+|PdctCtgy|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
|+|FuelBrndCd|String||XmlElement()||
|+|SvcTp|String||XmlElement()||
|+|Fuel|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax))|

---

## Enum ISO20022.Cain025001.FleetPurchaseType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FANF|Int32||XmlEnum("""FANF""")||
||NONF|Int32||XmlEnum("""NONF""")||
||FUEL|Int32||XmlEnum("""FUEL""")||

---

## Enum ISO20022.Cain025001.FleetServiceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLSV|Int32||XmlEnum("""FLSV""")||
||HSDI|Int32||XmlEnum("""HSDI""")||
||SLSV|Int32||XmlEnum("""SLSV""")||

---

## Value ISO20022.Cain025001.FleetTransactionDetail1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxTtl|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|DscntTtlNonFuelAmt|Decimal||XmlElement()||
|+|DscntTtlFuelAmt|Decimal||XmlElement()||
|+|DscntTtlAmt|Decimal||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|PurchsTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TaxTtl""",TaxTtl),validElement(TaxTtl))|

---

## Value ISO20022.Cain025001.GenericIdentification183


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

## Value ISO20022.Cain025001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Cain025001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Cain025001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Cain025001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Cain025001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Cain025001.HiredVehicle3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DstnAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|DstnNmAndLctn|String||XmlElement()||
|+|DrvrTaxId|String||XmlElement()||
|+|DrvrId|String||XmlElement()||
|+|VhclId|String||XmlElement()||
|+|TpOfVhcl|String||XmlElement()||
|+|CpnyNm|String||XmlElement()||
|+|CpnyTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DstnAdr))|

---

## Value ISO20022.Cain025001.Invoice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain025001.InvoiceLineItem3>||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|TaxRclmMtd|String||XmlElement()||
|+|TaxTtl|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|FrghtAmt|Decimal||XmlElement()||
|+|BuyrAddtlInf|String||XmlElement()||
|+|BuyrTaxRegnId|String||XmlElement()||
|+|BuyrCtct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|BuyrAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|BuyrId|ISO20022.Cain025001.PartyIdentification285||XmlElement()||
|+|BuyrNm|String||XmlElement()||
|+|SellrAddtlInf|String||XmlElement()||
|+|SellrTaxRegnId|String||XmlElement()||
|+|SellrCtct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|SellrAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|SellrId|ISO20022.Cain025001.PartyIdentification285||XmlElement()||
|+|SellrNm|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""TaxTtl""",TaxTtl),validElement(TaxTtl),validElement(BuyrCtct),validElement(BuyrAdr),validElement(BuyrId),validElement(SellrCtct),validElement(SellrAdr),validElement(SellrId))|

---

## Value ISO20022.Cain025001.InvoiceLineItem3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|ZeroCostToCstmr|String||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|VATInvcRef|String||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|AdjstmntRsn|String||XmlElement()||
|+|AdjstmntCdtDbt|String||XmlElement()||
|+|AdjstmntAmt|Decimal||XmlElement()||
|+|PdctQty|Decimal||XmlElement()||
|+|UnitPric|Decimal||XmlElement()||
|+|OthrUnitOfMeasr|String||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
|+|TpOfSpply|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|PdctQlfr|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
|+|ShipToIndstryCd|String||XmlElement()||
|+|MdclSvcs|String||XmlElement()||
|+|Rbllg|String||XmlElement()||
|+|ShppgDt|DateTime||XmlElement()||
|+|CtrctNb|String||XmlElement()||
|+|OrdrDt|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Tax""",Tax),validElement(Tax))|

---

## Value ISO20022.Cain025001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Cain025001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Enum ISO20022.Cain025001.JourneyType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VESS|Int32||XmlEnum("""VESS""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ONTM|Int32||XmlEnum("""ONTM""")||
||LATE|Int32||XmlEnum("""LATE""")||
||FLGT|Int32||XmlEnum("""FLGT""")||
||EARL|Int32||XmlEnum("""EARL""")||
||COAC|Int32||XmlEnum("""COAC""")||

---

## Value ISO20022.Cain025001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.KEK6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cain025001.AlgorithmIdentification28||XmlElement()||
|+|KEKId|ISO20022.Cain025001.KEKIdentifier6||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Cain025001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.KEKIdentifier6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.KeyTransport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cain025001.AlgorithmIdentification27||XmlElement()||
|+|RcptId|ISO20022.Cain025001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Cain025001.LegalStructure1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NATI|Int32||XmlEnum("""NATI""")||
||CNTY|Int32||XmlEnum("""CNTY""")||
||MUNI|Int32||XmlEnum("""MUNI""")||
||PVIN|Int32||XmlEnum("""PVIN""")||
||STAE|Int32||XmlEnum("""STAE""")||

---

## Enum ISO20022.Cain025001.LifeCycleSupport1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FINC|Int32||XmlEnum("""FINC""")||
||AUTH|Int32||XmlEnum("""AUTH""")||

---

## Value ISO20022.Cain025001.LocalAddress1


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

## Value ISO20022.Cain025001.LocalAmenity1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblInd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.LocalData11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain025001.LocalAddress1||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain025001.LocalData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain025001.LocalAddress1||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain025001.LocalData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain025001.Location6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclCcy|String||XmlElement()||
|+|LclTmZone|String||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LclCcy""",LclCcy,"""[0-9]{3,3)"""),validElement(Adr))|

---

## Enum ISO20022.Cain025001.LocationAmenity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VMRA|Int32||XmlEnum("""VMRA""")||
||VHPA|Int32||XmlEnum("""VHPA""")||
||VSWA|Int32||XmlEnum("""VSWA""")||
||TFHA|Int32||XmlEnum("""TFHA""")||
||TSSA|Int32||XmlEnum("""TSSA""")||
||TSRA|Int32||XmlEnum("""TSRA""")||
||TSHA|Int32||XmlEnum("""TSHA""")||
||PAPA|Int32||XmlEnum("""PAPA""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MRLA|Int32||XmlEnum("""MRLA""")||
||EWAA|Int32||XmlEnum("""EWAA""")||
||DISA|Int32||XmlEnum("""DISA""")||
||CVSA|Int32||XmlEnum("""CVSA""")||
||CRWA|Int32||XmlEnum("""CRWA""")||
||AVLA|Int32||XmlEnum("""AVLA""")||
||AFLA|Int32||XmlEnum("""AFLA""")||
||AADA|Int32||XmlEnum("""AADA""")||

---

## Value ISO20022.Cain025001.Lodging4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain025001.LodgingLineItem3>||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LltyPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain025001.LoyaltyProgramme4>||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|AuthrsdAmt|global::System.Collections.Generic.List<ISO20022.Cain025001.AuthorisedAmount2>||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|TtlTax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|NoShow|String||XmlElement()||
|+|Dprture|ISO20022.Cain025001.DepartureOrArrival1||XmlElement()||
|+|Arrvl|ISO20022.Cain025001.DepartureOrArrival2||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|Room|global::System.Collections.Generic.List<ISO20022.Cain025001.LodgingRoom2>||XmlElement()||
|+|NbOfRooms|String||XmlElement()||
|+|CstmrCtct|ISO20022.Cain025001.ContactPersonal1||XmlElement()||
|+|CstmrAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|CstmrAge|String||XmlElement()||
|+|CstmrFileRefNb|String||XmlElement()||
|+|CstmrId|ISO20022.Cain025001.Credentials3||XmlElement()||
|+|CstmrNm|String||XmlElement()||
|+|PrprtyFireSftyAct|String||XmlElement()||
|+|PrprtyCtry|String||XmlElement()||
|+|PrprtyCtct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|PrprtyAssgnr|String||XmlElement()||
|+|PrprtyLctn|ISO20022.Cain025001.Location6||XmlElement()||
|+|PrprtyId|ISO20022.Cain025001.PartyIdentification285||XmlElement()||
|+|PrprtyNm|String||XmlElement()||
|+|PrstgsPrprty|String||XmlElement()||
|+|PrprtyOthrTp|String||XmlElement()||
|+|PrprtyTp|String||XmlElement()||
|+|FolioNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""LltyPrgrmm""",LltyPrgrmm),validElement(LltyPrgrmm),validList("""AuthrsdAmt""",AuthrsdAmt),validElement(AuthrsdAmt),validList("""TtlTax""",TtlTax),validElement(TtlTax),validElement(Dprture),validElement(Arrvl),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validList("""Room""",Room),validElement(Room),validPattern("""NbOfRooms""",NbOfRooms,"""[0-9]{1,4)"""),validElement(CstmrCtct),validElement(CstmrAdr),validPattern("""CstmrAge""",CstmrAge,"""[0-9]{1,2)"""),validElement(CstmrId),validPattern("""PrprtyCtry""",PrprtyCtry,"""[A-Z]{2,3)"""),validElement(PrprtyCtct),validElement(PrprtyLctn),validElement(PrprtyId))|

---

## Enum ISO20022.Cain025001.LodgingActivity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TOSH|Int32||XmlEnum("""TOSH""")||
||ROAB|Int32||XmlEnum("""ROAB""")||
||RESO|Int32||XmlEnum("""RESO""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MOTL|Int32||XmlEnum("""MOTL""")||
||LODG|Int32||XmlEnum("""LODG""")||
||HOTL|Int32||XmlEnum("""HOTL""")||
||HOST|Int32||XmlEnum("""HOST""")||
||HOME|Int32||XmlEnum("""HOME""")||
||CRUI|Int32||XmlEnum("""CRUI""")||
||COTT|Int32||XmlEnum("""COTT""")||
||BEBR|Int32||XmlEnum("""BEBR""")||
||APTM|Int32||XmlEnum("""APTM""")||

---

## Value ISO20022.Cain025001.LodgingLineItem3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|SubTtlAmt|Decimal||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|UnitAmt|Decimal||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|PstChckOut|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Tax""",Tax),validElement(Tax),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""))|

---

## Value ISO20022.Cain025001.LodgingRoom2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DalyRate|Decimal||XmlElement()||
|+|Chldrn|String||XmlElement()||
|+|Adlts|String||XmlElement()||
|+|Gsts|String||XmlElement()||
|+|BedTp|String||XmlElement()||
|+|Lctn|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Chldrn""",Chldrn,"""[0-9]{1,3)"""),validPattern("""Adlts""",Adlts,"""[0-9]{1,3)"""),validPattern("""Gsts""",Gsts,"""[0-9]{1,3)"""))|

---

## Enum ISO20022.Cain025001.LodgingService1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VODS|Int32||XmlEnum("""VODS""")||
||TRAN|Int32||XmlEnum("""TRAN""")||
||THRD|Int32||XmlEnum("""THRD""")||
||SPAS|Int32||XmlEnum("""SPAS""")||
||RMSE|Int32||XmlEnum("""RMSE""")||
||REST|Int32||XmlEnum("""REST""")||
||PHON|Int32||XmlEnum("""PHON""")||
||PARK|Int32||XmlEnum("""PARK""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||NOSH|Int32||XmlEnum("""NOSH""")||
||MINI|Int32||XmlEnum("""MINI""")||
||LONG|Int32||XmlEnum("""LONG""")||
||LAUN|Int32||XmlEnum("""LAUN""")||
||INTE|Int32||XmlEnum("""INTE""")||
||HEAL|Int32||XmlEnum("""HEAL""")||
||GIFT|Int32||XmlEnum("""GIFT""")||
||GARA|Int32||XmlEnum("""GARA""")||
||GAME|Int32||XmlEnum("""GAME""")||
||FCAA|Int32||XmlEnum("""FCAA""")||
||ENTR|Int32||XmlEnum("""ENTR""")||
||EARD|Int32||XmlEnum("""EARD""")||
||EARA|Int32||XmlEnum("""EARA""")||
||CONC|Int32||XmlEnum("""CONC""")||
||BUSS|Int32||XmlEnum("""BUSS""")||
||BREK|Int32||XmlEnum("""BREK""")||
||BANQ|Int32||XmlEnum("""BANQ""")||
||AUDI|Int32||XmlEnum("""AUDI""")||
||ACCO|Int32||XmlEnum("""ACCO""")||

---

## Value ISO20022.Cain025001.LoyaltyProgramme4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtcptId|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.LoyaltyProgramme5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bal|String||XmlElement()||
|+|ValToDbt|String||XmlElement()||
|+|ValToCdt|String||XmlElement()||
|+|OthrValTp|String||XmlElement()||
|+|ValTp|String||XmlElement()||
|+|Val|String||XmlElement()||
|+|XprtnDt|DateTime||XmlElement()||
|+|MmbSts|String||XmlElement()||
|+|MmbId|String||XmlElement()||
|+|MmbAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|MmbNm|ISO20022.Cain025001.CardholderName3||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Elgblty|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Bal""",Bal,"""[0-9]{1,10)"""),validPattern("""ValToDbt""",ValToDbt,"""[0-9]{1,10)"""),validPattern("""ValToCdt""",ValToCdt,"""[0-9]{1,10)"""),validPattern("""Val""",Val,"""[0-9]{1,10)"""),validElement(MmbAdr),validElement(MmbNm))|

---

## Enum ISO20022.Cain025001.LoyaltyValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIV|Int32||XmlEnum("""PRIV""")||
||POIN|Int32||XmlEnum("""POIN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MONE|Int32||XmlEnum("""MONE""")||
||MILE|Int32||XmlEnum("""MILE""")||

---

## Value ISO20022.Cain025001.MACData1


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

## Enum ISO20022.Cain025001.MessageClass1Code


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

## Enum ISO20022.Cain025001.MessageFunction16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REQU|Int32||XmlEnum("""REQU""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CAAD|Int32||XmlEnum("""CAAD""")||
||NOTI|Int32||XmlEnum("""NOTI""")||
||ADVC|Int32||XmlEnum("""ADVC""")||

---

## Enum ISO20022.Cain025001.OfficialDocumentType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REFU|Int32||XmlEnum("""REFU""")||
||PERM|Int32||XmlEnum("""PERM""")||
||VISA|Int32||XmlEnum("""VISA""")||
||PASS|Int32||XmlEnum("""PASS""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||LZPR|Int32||XmlEnum("""LZPR""")||
||INPO|Int32||XmlEnum("""INPO""")||
||INTE|Int32||XmlEnum("""INTE""")||
||IDEN|Int32||XmlEnum("""IDEN""")||
||EURO|Int32||XmlEnum("""EURO""")||
||DVLC|Int32||XmlEnum("""DVLC""")||
||DIPL|Int32||XmlEnum("""DIPL""")||
||AUTH|Int32||XmlEnum("""AUTH""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## Value ISO20022.Cain025001.OnBoardDiagnostics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HardAcclrtn|String||XmlElement()||
|+|HardBrakg|String||XmlElement()||
|+|BttryVltg|String||XmlElement()||
|+|CoolntTmprtr|Decimal||XmlElement()||
|+|RfrgrtnTmprtr|Decimal||XmlElement()||
|+|RfrgrtnHrs|Decimal||XmlElement()||
|+|FuelEcnmy|Decimal||XmlElement()||
|+|FuelGaugeLvl|String||XmlElement()||
|+|FuelTankLvlStart|String||XmlElement()||
|+|ChckNgnWrngSts|String||XmlElement()||
|+|NgnOilLifeRmng|String||XmlElement()||
|+|NgnOilPrssr|String||XmlElement()||
|+|NgnOilTmprtr|Decimal||XmlElement()||
|+|NgnRPM|String||XmlElement()||
|+|NgnLd|String||XmlElement()||
|+|NgnTtlTm|Decimal||XmlElement()||
|+|NgnHrs|Decimal||XmlElement()||
|+|NgnTtlIdleTm|Decimal||XmlElement()||
|+|NgnIdleTm|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HardAcclrtn""",HardAcclrtn,"""[0-9]{1,4)"""),validPattern("""HardBrakg""",HardBrakg,"""[0-9]{1,4)"""),validPattern("""BttryVltg""",BttryVltg,"""[0-9]{1,4)"""),validPattern("""FuelGaugeLvl""",FuelGaugeLvl,"""[0-9]{1,4)"""),validPattern("""FuelTankLvlStart""",FuelTankLvlStart,"""[0-9]{1,4)"""),validPattern("""NgnOilLifeRmng""",NgnOilLifeRmng,"""[0-9]{1,3)"""),validPattern("""NgnOilPrssr""",NgnOilPrssr,"""[0-9]{1,3)"""),validPattern("""NgnRPM""",NgnRPM,"""[0-9]{1,5)"""),validPattern("""NgnLd""",NgnLd,"""[0-9]{1,12)"""))|

---

## Value ISO20022.Cain025001.OriginalDataElements3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApprvlCd|String||XmlElement()||
|+|RspnCd|String||XmlElement()||
|+|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalFee3>||XmlElement()||
|+|TxAmts|ISO20022.Cain025001.OriginalTransactionAmounts3||XmlElement()||
|+|ConvsDtTm|ISO20022.Cain025001.DateTime2||XmlElement()||
|+|TxId|ISO20022.Cain025001.OriginalTransactionIdentification1||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|SndrId|String||XmlElement()||
|+|AcqrrId|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
|+|MsgClss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ApprvlCd""",ApprvlCd,"""[a-zA-Z0-9\s]{6)"""),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(TxAmts),validElement(ConvsDtTm),validElement(TxId),validPattern("""TxTp""",TxTp,"""[0-9A-Z]{2,2)"""),validPattern("""SndrId""",SndrId,"""[0-9]{1,11)"""),validPattern("""AcqrrId""",AcqrrId,"""[0-9]{1,11)"""))|

---

## Value ISO20022.Cain025001.OriginalTransactionAmounts3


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

## Value ISO20022.Cain025001.OriginalTransactionIdentification1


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

## Value ISO20022.Cain025001.Parameter13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Cain025001.AlgorithmIdentification26||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Cain025001.Parameter14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.PartyIdentification285


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain025001.LocalData14>||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain025001.PartyIdentification286


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain025001.LocalData14||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""),validPattern("""Id""",Id,"""[0-9]{1,11)"""))|

---

## Value ISO20022.Cain025001.PartyIdentification288


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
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
|+|AddtlTxRefNb|String||XmlElement()||
|+|SpnsrdMrchnt|global::System.Collections.Generic.List<ISO20022.Cain025001.SponsoredMerchant3>||XmlElement()||
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain025001.LocalData11>||XmlElement()||
|+|TaxRegnId|String||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|URL|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""SpnsrdMrchnt""",SpnsrdMrchnt),validElement(SpnsrdMrchnt),validList("""LclData""",LclData),validElement(LclData),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validElement(Adr),validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Enum ISO20022.Cain025001.PartyType17Code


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

## Enum ISO20022.Cain025001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cain025001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Cain025001.PassengerTransport3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|HirdVhclDtls|global::System.Collections.Generic.List<ISO20022.Cain025001.HiredVehicle3>||XmlElement()||
|+|AncllryPurchs|global::System.Collections.Generic.List<ISO20022.Cain025001.AncillaryPurchase3>||XmlElement()||
|+|TripLeg|global::System.Collections.Generic.List<ISO20022.Cain025001.TripLeg3>||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain025001.LoyaltyProgramme4||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|TtlAmt|global::System.Collections.Generic.List<ISO20022.Cain025001.AmountDetails3>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|Dprture|ISO20022.Cain025001.DepartureOrArrival1||XmlElement()||
|+|Pssngr|global::System.Collections.Generic.List<ISO20022.Cain025001.Customer9>||XmlElement()||
|+|CstmrRef|global::System.Collections.Generic.List<ISO20022.Cain025001.CustomerReference1>||XmlElement()||
|+|OpnTckt|String||XmlElement()||
|+|TcktIssr|String||XmlElement()||
|+|TrvlAuthstnCd|String||XmlElement()||
|+|OrgnlRsvatnNb|String||XmlElement()||
|+|OrgnlRsvatnSys|String||XmlElement()||
|+|RsvatnNb|String||XmlElement()||
|+|RsvatnSys|String||XmlElement()||
|+|DocNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""HirdVhclDtls""",HirdVhclDtls),validElement(HirdVhclDtls),validList("""AncllryPurchs""",AncllryPurchs),validElement(AncllryPurchs),validList("""TripLeg""",TripLeg),validElement(TripLeg),validElement(LltyPrgrmm),validList("""TtlAmt""",TtlAmt),validElement(TtlAmt),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validElement(Dprture),validList("""Pssngr""",Pssngr),validElement(Pssngr),validList("""CstmrRef""",CstmrRef),validElement(CstmrRef))|

---

## Enum ISO20022.Cain025001.PeriodUnit2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||MINU|Int32||XmlEnum("""MINU""")||
||YEAR|Int32||XmlEnum("""YEAR""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||DAYS|Int32||XmlEnum("""DAYS""")||
||HFDA|Int32||XmlEnum("""HFDA""")||
||HOUR|Int32||XmlEnum("""HOUR""")||

---

## Enum ISO20022.Cain025001.PeriodUnit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXDY|Int32||XmlEnum("""EXDY""")||
||DAYS|Int32||XmlEnum("""DAYS""")||
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||

---

## Enum ISO20022.Cain025001.PeriodUnit4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||HOUR|Int32||XmlEnum("""HOUR""")||
||HFDA|Int32||XmlEnum("""HFDA""")||
||MINU|Int32||XmlEnum("""MINU""")||
||EXDY|Int32||XmlEnum("""EXDY""")||
||DAYS|Int32||XmlEnum("""DAYS""")||
||YEAR|Int32||XmlEnum("""YEAR""")||
||WEEK|Int32||XmlEnum("""WEEK""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||

---

## Value ISO20022.Cain025001.PlainCardData23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData))|

---

## Enum ISO20022.Cain025001.PresentationMedium2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOTH|Int32||XmlEnum("""BOTH""")||
||PAPR|Int32||XmlEnum("""PAPR""")||
||ELEC|Int32||XmlEnum("""ELEC""")||
||BIOM|Int32||XmlEnum("""BIOM""")||

---

## Value ISO20022.Cain025001.Product8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SummryCmmdtyId|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain025001.ProductCodeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPCE|Int32||XmlEnum("""UPCE""")||
||UPCA|Int32||XmlEnum("""UPCA""")||
||RS14|Int32||XmlEnum("""RS14""")||
||PLUP|Int32||XmlEnum("""PLUP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||GTIN|Int32||XmlEnum("""GTIN""")||
||EAN8|Int32||XmlEnum("""EAN8""")||
||EA13|Int32||XmlEnum("""EA13""")||

---

## Value ISO20022.Cain025001.ProgrammeMode5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cain025001.ProtectedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|ISO20022.Cain025001.EncryptedData2||XmlElement()||
|+|EnvlpdData|ISO20022.Cain025001.EnvelopedData12||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdData),validElement(EnvlpdData))|

---

## Enum ISO20022.Cain025001.ProtectionMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEEN|Int32||XmlEnum("""TEEN""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||SNCL|Int32||XmlEnum("""SNCL""")||
||SELM|Int32||XmlEnum("""SELM""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cain025001.PurchaseIdentifierType2Code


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

## Value ISO20022.Cain025001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cain025001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Cain025001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Cain025001.Recipient7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cain025001.KEKIdentifier6||XmlElement()||
|+|KEK|ISO20022.Cain025001.KEK6||XmlElement()||
|+|KeyTrnsprt|ISO20022.Cain025001.KeyTransport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Cain025001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.RentalDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|TmPrdRate|Decimal||XmlElement()||
|+|TmPrdUnit|String||XmlElement()||
|+|TmPrd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Rtr|ISO20022.Cain025001.ServiceStartEnd3||XmlElement()||
|+|Start|ISO20022.Cain025001.ServiceStartEnd3||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[0-9]{3,3)"""),validPattern("""TmPrdUnit""",TmPrdUnit,"""[0-9]{1,4)"""),validElement(Rtr),validElement(Start))|

---

## Value ISO20022.Cain025001.RentalRate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrdCnt|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|OthrPrd|String||XmlElement()||
|+|Prd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrdCnt""",PrdCnt,"""[0-9]{1,4)"""))|

---

## Value ISO20022.Cain025001.RentalRate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrdCnt|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|OthrPrd|String||XmlElement()||
|+|Prd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrdCnt""",PrdCnt,"""[0-9]{1,4)"""))|

---

## Value ISO20022.Cain025001.Sale3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain025001.SaleItem4>||XmlElement()||
|+|Adjstmnt|global::System.Collections.Generic.List<ISO20022.Cain025001.Adjustment13>||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain025001.LoyaltyProgramme4||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validList("""Adjstmnt""",Adjstmnt),validElement(Adjstmnt),validElement(LltyPrgrmm))|

---

## Value ISO20022.Cain025001.SaleItem4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmt|Decimal||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|InsrncInd|String||XmlElement()||
|+|AdjstdAmt|Decimal||XmlElement()||
|+|Adjstmnt|global::System.Collections.Generic.List<ISO20022.Cain025001.Adjustment14>||XmlElement()||
|+|NonAdjstdTtlAmt|Decimal||XmlElement()||
|+|NonAdjstdUnitPric|Decimal||XmlElement()||
|+|PdctQty|Decimal||XmlElement()||
|+|OthrUnitOfMeasr|String||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
|+|PdctDesc|String||XmlElement()||
|+|PdctCdModfr|Decimal||XmlElement()||
|+|AddtlPdctCdTp|String||XmlElement()||
|+|AddtlPdctCd|String||XmlElement()||
|+|PdctCdTp|String||XmlElement()||
|+|PdctCd|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax),validList("""Adjstmnt""",Adjstmnt),validElement(Adjstmnt))|

---

## Value ISO20022.Cain025001.ServiceStartEnd3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|JrnyDtAndTm|DateTime||XmlElement()||
|+|JrnyData|String||XmlElement()||
|+|JrnyTp|String||XmlElement()||
|+|TmSgmt|String||XmlElement()||
|+|DtAndTm|DateTime||XmlElement()||
|+|Ctct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|LctnCd|String||XmlElement()||
|+|Lctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ctct),validElement(Adr))|

---

## Value ISO20022.Cain025001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain025001.ShippingData3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Packg|global::System.Collections.Generic.List<ISO20022.Cain025001.ShippingPackage3>||XmlElement()||
|+|NbOfPackgs|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|NetAmt|Decimal||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|MiscExpnss|Decimal||XmlElement()||
|+|IncntivAmt|Decimal||XmlElement()||
|+|SvcDscrptrCd|String||XmlElement()||
|+|InvcCreDtTm|DateTime||XmlElement()||
|+|InvcNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Packg""",Packg),validElement(Packg),validPattern("""NbOfPackgs""",NbOfPackgs,"""[0-9]{1,6)"""),validList("""Tax""",Tax),validElement(Tax))|

---

## Value ISO20022.Cain025001.ShippingPackage3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|Pdct|global::System.Collections.Generic.List<ISO20022.Cain025001.Product8>||XmlElement()||
|+|NbOfUnits|Decimal||XmlElement()||
|+|OthrWghtUnit|String||XmlElement()||
|+|WghtUnit|String||XmlElement()||
|+|DlvryTm|DateTime||XmlElement()||
|+|DlvryDt|DateTime||XmlElement()||
|+|DlvryInstrs|String||XmlElement()||
|+|DlvryCtct|ISO20022.Cain025001.ContactPersonal1||XmlElement()||
|+|DlvryAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|DlvryNoteNb|String||XmlElement()||
|+|PckpTm|DateTime||XmlElement()||
|+|PckpDt|DateTime||XmlElement()||
|+|SpplrInstrs|String||XmlElement()||
|+|SpplrCtct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|SpplrAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|SpplrId|ISO20022.Cain025001.PartyIdentification285||XmlElement()||
|+|SpplrNm|String||XmlElement()||
|+|TrckgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Pdct""",Pdct),validElement(Pdct),validElement(DlvryCtct),validElement(DlvryAdr),validElement(SpplrCtct),validElement(SpplrAdr),validElement(SpplrId))|

---

## Value ISO20022.Cain025001.SponsoredMerchant3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain025001.LocalData12>||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
|+|Frgn|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validElement(Adr),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Enum ISO20022.Cain025001.StorageLocation1Code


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

## Value ISO20022.Cain025001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Cain025001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Cain025001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Tax41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbt|String||XmlElement()||
|+|InclInTtl|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|XmptRsn|String||XmlElement()||
|+|Xmptn|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain025001.TaxReclaimMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||INSU|Int32||XmlEnum("""INSU""")||
||INPS|Int32||XmlEnum("""INPS""")||
||INPP|Int32||XmlEnum("""INPP""")||

---

## Value ISO20022.Cain025001.TelecomServices3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain025001.TelecomServicesLineItem3>||XmlElement()||
|+|TtlTax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|BllgEvt|global::System.Collections.Generic.List<ISO20022.Cain025001.Amount22>||XmlElement()||
|+|BllgEnd|DateTime||XmlElement()||
|+|BllgStart|DateTime||XmlElement()||
|+|CstmrPhne|String||XmlElement()||
|+|CstmrNm|String||XmlElement()||
|+|CstmrAcctNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""LineItm""",LineItm),validElement(LineItm),validList("""TtlTax""",TtlTax),validElement(TtlTax),validList("""BllgEvt""",BllgEvt),validElement(BllgEvt),validPattern("""CstmrPhne""",CstmrPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Cain025001.TelecomServicesLineItem3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|Chrg|global::System.Collections.Generic.List<ISO20022.Cain025001.Amount23>||XmlElement()||
|+|CallToCtry|String||XmlElement()||
|+|CallToCtrySubDvsnMnr|String||XmlElement()||
|+|CallToCtrySubDvsnMjr|String||XmlElement()||
|+|CallToCity|String||XmlElement()||
|+|CallToPhne|String||XmlElement()||
|+|CallToOthrTp|String||XmlElement()||
|+|CallToTp|String||XmlElement()||
|+|CallFrCtry|String||XmlElement()||
|+|CallFrCtrySubDvsnMnr|String||XmlElement()||
|+|CallFrCtrySubDvsnMjr|String||XmlElement()||
|+|CallFrCity|String||XmlElement()||
|+|CallFrPhne|String||XmlElement()||
|+|CallFrOthrTp|String||XmlElement()||
|+|CallFrTp|String||XmlElement()||
|+|Drtn|DateTime||XmlElement()||
|+|TmPrd|String||XmlElement()||
|+|StartDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Tax""",Tax),validElement(Tax),validList("""Chrg""",Chrg),validElement(Chrg),validPattern("""CallToCtry""",CallToCtry,"""[A-Z]{2,3)"""),validPattern("""CallToCtrySubDvsnMnr""",CallToCtrySubDvsnMnr,"""[A-Z]{2,3)"""),validPattern("""CallToCtrySubDvsnMjr""",CallToCtrySubDvsnMjr,"""[A-Z]{2,3)"""),validPattern("""CallToPhne""",CallToPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""CallFrCtry""",CallFrCtry,"""[A-Z]{2,3)"""),validPattern("""CallFrCtrySubDvsnMnr""",CallFrCtrySubDvsnMnr,"""[A-Z]{2,3)"""),validPattern("""CallFrCtrySubDvsnMjr""",CallFrCtrySubDvsnMjr,"""[A-Z]{2,3)"""),validPattern("""CallFrPhne""",CallFrPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Enum ISO20022.Cain025001.TelephonyCallType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICPC|Int32||XmlEnum("""ICPC""")||
||OTCL|Int32||XmlEnum("""OTCL""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OGPC|Int32||XmlEnum("""OGPC""")||
||PAGE|Int32||XmlEnum("""PAGE""")||
||TFPC|Int32||XmlEnum("""TFPC""")||
||VCML|Int32||XmlEnum("""VCML""")||

---

## Value ISO20022.Cain025001.TemporaryServices3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|SbttlAmt|Decimal||XmlElement()||
|+|MiscExpnss|global::System.Collections.Generic.List<ISO20022.Cain025001.Amount13>||XmlElement()||
|+|Chrg|global::System.Collections.Generic.List<ISO20022.Cain025001.Amount12>||XmlElement()||
|+|WkEndg|DateTime||XmlElement()||
|+|TmSheet|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|DscntAmt|Decimal||XmlElement()||
|+|FlatRateInd|String||XmlElement()||
|+|JobEndDt|DateTime||XmlElement()||
|+|JobDrtn|String||XmlElement()||
|+|JobStartDt|DateTime||XmlElement()||
|+|JobDesc|String||XmlElement()||
|+|JobCd|String||XmlElement()||
|+|MplyeePrfssnlLvl|String||XmlElement()||
|+|MplyeeNm|String||XmlElement()||
|+|MplyeeId|String||XmlElement()||
|+|MplyeePrsnlId|String||XmlElement()||
|+|CpnySprvsr|String||XmlElement()||
|+|CpnyId|ISO20022.Cain025001.PartyIdentification285||XmlElement()||
|+|CpnyDept|String||XmlElement()||
|+|CpnyNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Tax""",Tax),validElement(Tax),validList("""MiscExpnss""",MiscExpnss),validElement(MiscExpnss),validList("""Chrg""",Chrg),validElement(Chrg),validPattern("""JobDrtn""",JobDrtn,"""[0-9]{1,5)"""),validPattern("""MplyeeId""",MplyeeId,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validElement(CpnyId))|

---

## Enum ISO20022.Cain025001.TemporaryServicesCharge1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HAZD|Int32||XmlEnum("""HAZD""")||
||HOLI|Int32||XmlEnum("""HOLI""")||
||NITE|Int32||XmlEnum("""NITE""")||
||ONCL|Int32||XmlEnum("""ONCL""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OVRT|Int32||XmlEnum("""OVRT""")||
||REGL|Int32||XmlEnum("""REGL""")||
||WKND|Int32||XmlEnum("""WKND""")||

---

## Enum ISO20022.Cain025001.TimeSegment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PMAN|Int32||XmlEnum("""PMAN""")||
||AMBN|Int32||XmlEnum("""AMBN""")||

---

## Value ISO20022.Cain025001.Token2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain025001.Traceability10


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

## Value ISO20022.Cain025001.TransactionIdentification53


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AssoctdDataRef|String||XmlElement()||
|+|IssrRefData|String||XmlElement()||
|+|AcqrrRefNb|String||XmlElement()||
|+|AcqrrRefData|String||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AcqrrRefNb""",AcqrrRefNb,"""[0-9]{1,23)"""),validPattern("""PresntmntSeqCnt""",PresntmntSeqCnt,"""[0-9]{2)"""),validPattern("""PresntmntSeqNb""",PresntmntSeqNb,"""[0-9]{2)"""),validPattern("""AuthstnSeqNb""",AuthstnSeqNb,"""[0-9]{2)"""),validPattern("""SysTracAudtNb""",SysTracAudtNb,"""[0-9]{1,12)"""))|

---

## Enum ISO20022.Cain025001.TransportType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHIP|Int32||XmlEnum("""SHIP""")||
||RAIL|Int32||XmlEnum("""RAIL""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||BUSS|Int32||XmlEnum("""BUSS""")||
||AIRR|Int32||XmlEnum("""AIRR""")||

---

## Value ISO20022.Cain025001.TravelAgency4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|TrvlPackg|global::System.Collections.Generic.List<ISO20022.Cain025001.TravelAgencyPackage2>||XmlElement()||
|+|Ctct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|Adr|ISO20022.Cain025001.Address2||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|IATACd|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""TrvlPackg""",TrvlPackg),validElement(TrvlPackg),validElement(Ctct),validElement(Adr))|

---

## Value ISO20022.Cain025001.TravelAgencyPackage2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fee|Decimal||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|CdtCardSlipNb|String||XmlElement()||
|+|DlvryOrdrNb|String||XmlElement()||
|+|DataSrc|String||XmlElement()||
|+|CstmrRef|global::System.Collections.Generic.List<ISO20022.Cain025001.CustomerReference1>||XmlElement()||
|+|NbInPty|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|RsvatnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CstmrRef""",CstmrRef),validElement(CstmrRef),validPattern("""NbInPty""",NbInPty,"""[0-9]{1,10)"""))|

---

## Value ISO20022.Cain025001.TravelDocument2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|XprtnDt|DateTime||XmlElement()||
|+|IssncDt|DateTime||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|Form|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,3)"""))|

---

## Value ISO20022.Cain025001.TripLeg3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain025001.LoyaltyProgramme4||XmlElement()||
|+|PrcdrId|String||XmlElement()||
|+|CdtRsnCd|String||XmlElement()||
|+|Amt|global::System.Collections.Generic.List<ISO20022.Cain025001.AmountDetails3>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|FairBsisCd|String||XmlElement()||
|+|NonDrctRouteCd|String||XmlElement()||
|+|StopOver|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|Arrvl|ISO20022.Cain025001.DepartureOrArrival1||XmlElement()||
|+|Dprture|ISO20022.Cain025001.DepartureOrArrival1||XmlElement()||
|+|SvcClss|String||XmlElement()||
|+|RouteNb|String||XmlElement()||
|+|IATACd|String||XmlElement()||
|+|CrrierCd|String||XmlElement()||
|+|CrrierNm|String||XmlElement()||
|+|CmmdtyCd|String||XmlElement()||
|+|OthrTrnsprtTp|String||XmlElement()||
|+|TrnsprtTp|String||XmlElement()||
|+|Doc|global::System.Collections.Generic.List<ISO20022.Cain025001.DocumentReference1>||XmlElement()||
|+|OrgnlRsvatnNb|String||XmlElement()||
|+|OrgnlRsvatnSys|String||XmlElement()||
|+|RsvatnNb|String||XmlElement()||
|+|RsvatnSys|String||XmlElement()||
|+|RcrdLctrNb|String||XmlElement()||
|+|XchgdTcktNb|String||XmlElement()||
|+|XchgdTckt|String||XmlElement()||
|+|TcktRstrctns|String||XmlElement()||
|+|OpnTckt|String||XmlElement()||
|+|RstrctdTckt|String||XmlElement()||
|+|CnjnctnTcktNb|String||XmlElement()||
|+|TcktIsseLctn|String||XmlElement()||
|+|TcktIsseDt|DateTime||XmlElement()||
|+|TcktIssr|String||XmlElement()||
|+|TcktNb|String||XmlElement()||
|+|SeqNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(LltyPrgrmm),validList("""Amt""",Amt),validElement(Amt),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validElement(Arrvl),validElement(Dprture),validList("""Doc""",Doc),validElement(Doc),validPattern("""SeqNb""",SeqNb,"""[0-9]{1,35)"""))|

---

## Enum ISO20022.Cain025001.TypeOfAmount19Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USGE|Int32||XmlEnum("""USGE""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MISC|Int32||XmlEnum("""MISC""")||
||LNDS|Int32||XmlEnum("""LNDS""")||
||INSU|Int32||XmlEnum("""INSU""")||
||CONN|Int32||XmlEnum("""CONN""")||

---

## Enum ISO20022.Cain025001.TypeOfAmount21Code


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

## Enum ISO20022.Cain025001.TypeOfAmount22Code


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

## Enum ISO20022.Cain025001.TypeTypeOfAmount23Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FEES|Int32||XmlEnum("""FEES""")||
||TKDL|Int32||XmlEnum("""TKDL""")||
||UPGD|Int32||XmlEnum("""UPGD""")||
||TOUR|Int32||XmlEnum("""TOUR""")||
||TOTL|Int32||XmlEnum("""TOTL""")||
||PRPY|Int32||XmlEnum("""PRPY""")||
||PHNE|Int32||XmlEnum("""PHNE""")||
||PETC|Int32||XmlEnum("""PETC""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MISC|Int32||XmlEnum("""MISC""")||
||INSU|Int32||XmlEnum("""INSU""")||
||FDBV|Int32||XmlEnum("""FDBV""")||
||FARE|Int32||XmlEnum("""FARE""")||
||EXTR|Int32||XmlEnum("""EXTR""")||
||EXTF|Int32||XmlEnum("""EXTF""")||
||EXTK|Int32||XmlEnum("""EXTK""")||
||DUTY|Int32||XmlEnum("""DUTY""")||
||CLUB|Int32||XmlEnum("""CLUB""")||
||CHTC|Int32||XmlEnum("""CHTC""")||
||CARG|Int32||XmlEnum("""CARG""")||
||BAGG|Int32||XmlEnum("""BAGG""")||
||AMTH|Int32||XmlEnum("""AMTH""")||

---

## Enum ISO20022.Cain025001.UnitOfMeasure10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MILE|Int32||XmlEnum("""MILE""")||
||KMET|Int32||XmlEnum("""KMET""")||

---

## Enum ISO20022.Cain025001.UnitOfMeasure1Code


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

## Value ISO20022.Cain025001.Vehicle2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Data|String||XmlElement()||
|+|NtryMd|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain025001.Vehicle6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.Vehicle2>||XmlElement()||
|+|OnBrdDgnstcs|ISO20022.Cain025001.OnBoardDiagnostics1||XmlElement()||
|+|MntncId|String||XmlElement()||
|+|Hbmtr|Decimal||XmlElement()||
|+|Odmtr|Decimal||XmlElement()||
|+|Rplcmnt|String||XmlElement()||
|+|TagNtryMd|String||XmlElement()||
|+|Tag|String||XmlElement()||
|+|TrlrNb|String||XmlElement()||
|+|UnitNb|String||XmlElement()||
|+|SubFleetNb|String||XmlElement()||
|+|FleetNb|String||XmlElement()||
|+|IdNb|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(OnBrdDgnstcs),validPattern("""TrlrNb""",TrlrNb,"""[0-9]{1,35)"""),validPattern("""UnitNb""",UnitNb,"""[0-9]{1,35)"""),validPattern("""IdNb""",IdNb,"""[0-9]{1,35)"""),validPattern("""Nb""",Nb,"""[0-9]{1,35)"""))|

---

## Value ISO20022.Cain025001.VehicleRentalAgreement3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LltyPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain025001.LoyaltyProgramme5>||XmlElement()||
|+|DscntPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain025001.Discount3>||XmlElement()||
|+|EstmtdTax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain025001.Amount21>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|RntlDtls|ISO20022.Cain025001.RentalDetails3||XmlElement()||
|+|RntlRate|global::System.Collections.Generic.List<ISO20022.Cain025001.RentalRate2>||XmlElement()||
|+|TrvlDstnc|ISO20022.Cain025001.Distance1||XmlElement()||
|+|RegnNb|String||XmlElement()||
|+|Mdl|String||XmlElement()||
|+|Make|String||XmlElement()||
|+|Clss|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|ChckInTm|DateTime||XmlElement()||
|+|ChckInDt|DateTime||XmlElement()||
|+|RtrLctn|ISO20022.Cain025001.Address2||XmlElement()||
|+|ChckOutTm|DateTime||XmlElement()||
|+|ChckOutDt|DateTime||XmlElement()||
|+|PckpLctn|global::System.Collections.Generic.List<ISO20022.Cain025001.Address2>||XmlElement()||
|+|RntlLctn|ISO20022.Cain025001.Address2||XmlElement()||
|+|Adjstd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LltyPrgrmm""",LltyPrgrmm),validElement(LltyPrgrmm),validList("""DscntPrgrmm""",DscntPrgrmm),validElement(DscntPrgrmm),validList("""EstmtdTax""",EstmtdTax),validElement(EstmtdTax),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(RntlDtls),validList("""RntlRate""",RntlRate),validElement(RntlRate),validElement(TrvlDstnc),validPattern("""Mdl""",Mdl,"""[0-9]{1,35)"""),validPattern("""Make""",Make,"""[0-9]{1,35)"""),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validElement(RtrLctn),validList("""PckpLctn""",PckpLctn),validElement(PckpLctn),validElement(RntlLctn))|

---

## Value ISO20022.Cain025001.VehicleRentalInvoice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain025001.Tax41>||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain025001.Amount21>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|Chrg|global::System.Collections.Generic.List<ISO20022.Cain025001.RentalRate1>||XmlElement()||
|+|DstncRate|Decimal||XmlElement()||
|+|FreeDstnc|String||XmlElement()||
|+|TtlDstnc|String||XmlElement()||
|+|OdmtrRtr|String||XmlElement()||
|+|OdmtrStart|String||XmlElement()||
|+|DstncUnit|String||XmlElement()||
|+|RegnNbPrvdd|String||XmlElement()||
|+|MdlPrvdd|String||XmlElement()||
|+|MakePrvdd|String||XmlElement()||
|+|ClssPrvdd|String||XmlElement()||
|+|RegnNbInvcd|String||XmlElement()||
|+|MdlInvcd|String||XmlElement()||
|+|MakeInvcd|String||XmlElement()||
|+|ClssInvcd|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|ChckInTm|DateTime||XmlElement()||
|+|ChckInDt|DateTime||XmlElement()||
|+|ChckOutTm|DateTime||XmlElement()||
|+|ChckOutDt|DateTime||XmlElement()||
|+|RtrLctn|ISO20022.Cain025001.Address2||XmlElement()||
|+|Adjstd|String||XmlElement()||
|+|NoShow|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validList("""Chrg""",Chrg),validElement(Chrg),validPattern("""FreeDstnc""",FreeDstnc,"""[0-9]{1,10)"""),validPattern("""TtlDstnc""",TtlDstnc,"""[0-9]{1,10)"""),validPattern("""OdmtrRtr""",OdmtrRtr,"""[0-9]{1,10)"""),validPattern("""OdmtrStart""",OdmtrStart,"""[0-9]{1,10)"""),validPattern("""MdlPrvdd""",MdlPrvdd,"""[0-9]{1,35)"""),validPattern("""MakePrvdd""",MakePrvdd,"""[0-9]{1,35)"""),validPattern("""MdlInvcd""",MdlInvcd,"""[0-9]{1,35)"""),validPattern("""MakeInvcd""",MakeInvcd,"""[0-9]{1,35)"""),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validElement(RtrLctn))|

---

## Value ISO20022.Cain025001.VehicleRentalService3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain025001.AdditionalData1>||XmlElement()||
|+|RntlInvc|ISO20022.Cain025001.VehicleRentalInvoice3||XmlElement()||
|+|RntlAgrmt|ISO20022.Cain025001.VehicleRentalAgreement3||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain025001.LoyaltyProgramme4||XmlElement()||
|+|AddtlDrvr|global::System.Collections.Generic.List<ISO20022.Cain025001.DriverInParty3>||XmlElement()||
|+|PmryDrvr|ISO20022.Cain025001.DriverInParty3||XmlElement()||
|+|RntrCorpIdrAssgnr|String||XmlElement()||
|+|RntrCorpIdr|String||XmlElement()||
|+|RntrCorpNm|String||XmlElement()||
|+|RntrNm|String||XmlElement()||
|+|CpnyOthrTp|String||XmlElement()||
|+|CpnyTp|String||XmlElement()||
|+|CpnyCtct|ISO20022.Cain025001.ContactBusiness1||XmlElement()||
|+|CpnyAdr|ISO20022.Cain025001.Address2||XmlElement()||
|+|CpnyId|ISO20022.Cain025001.PartyIdentification285||XmlElement()||
|+|CpnyNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(RntlInvc),validElement(RntlAgrmt),validElement(LltyPrgrmm),validList("""AddtlDrvr""",AddtlDrvr),validElement(AddtlDrvr),validElement(PmryDrvr),validElement(CpnyCtct),validElement(CpnyAdr),validElement(CpnyId))|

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

