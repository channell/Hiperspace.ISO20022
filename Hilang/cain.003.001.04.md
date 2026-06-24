# cain.003.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cain003001.AccountBalance3 {
        + Bal  : global::System.Collections.Generic.List~ISO20022.Cain003001.Balance29~
        + AcctTp  : String
    }
    ISO20022.Cain003001.AccountBalance3 *-- ISO20022.Cain003001.Balance29
    class ISO20022.Cain003001.AccountDetails4 {
        + Id  : String
        + Tp  : String
        + Nm  : String
    }
    class ISO20022.Cain003001.Action16 {
        + CertId  : String
        + Sgntr  : String
        + Lang  : String
        + Cntt  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + OthrFrmt  : String
        + Frmt  : String
        + Ctct  : ISO20022.Cain003001.ContactPersonal1
        + DstnAdr  : String
        + OthrDstnTp  : String
        + DstnTp  : String
        + OthrDstn  : String
        + Dstn  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain003001.Action16 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Action16 *-- ISO20022.Cain003001.ContactPersonal1
    class ISO20022.Cain003001.ActionDestination1Code {
        POFS = 
        PECR = 
        OTHP = 
        OTHN = 
        MOBL = 
        FILE = 
    }
    class ISO20022.Cain003001.ActionType14Code {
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
    class ISO20022.Cain003001.ActionType8Code {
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
    class ISO20022.Cain003001.AddendumData6 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData2~
        + TempSvcs  : global::System.Collections.Generic.List~ISO20022.Cain003001.TemporaryServices3~
        + TelecomSvcs  : ISO20022.Cain003001.TelecomServices3
        + ShppgData  : ISO20022.Cain003001.ShippingData3
        + Ldgg  : global::System.Collections.Generic.List~ISO20022.Cain003001.Lodging4~
        + VhclRntl  : global::System.Collections.Generic.List~ISO20022.Cain003001.VehicleRentalService3~
        + PssngrTrnsprt  : ISO20022.Cain003001.PassengerTransport3
        + TrvlAgcy  : global::System.Collections.Generic.List~ISO20022.Cain003001.TravelAgency4~
        + Invc  : ISO20022.Cain003001.Invoice3
        + Fleet  : ISO20022.Cain003001.FleetData6
        + Sale  : ISO20022.Cain003001.Sale3
    }
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.AdditionalData2
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.TemporaryServices3
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.TelecomServices3
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.ShippingData3
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.Lodging4
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.VehicleRentalService3
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.PassengerTransport3
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.TravelAgency4
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.Invoice3
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.FleetData6
    ISO20022.Cain003001.AddendumData6 *-- ISO20022.Cain003001.Sale3
    class ISO20022.Cain003001.AddendumTaxType3Code {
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
    class ISO20022.Cain003001.AdditionalAmounts4 {
        + Desc  : String
        + CdtDbt  : String
        + Ccy  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.AdditionalData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.AdditionalData2 {
        + Dtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Tp  : String
    }
    ISO20022.Cain003001.AdditionalData2 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.AdditionalFee3 {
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
    class ISO20022.Cain003001.AdditionalInformation31 {
        + AddtlData  : String
        + AlphaNmrc  : String
        + Nmrc  : String
    }
    class ISO20022.Cain003001.AdditionalRiskData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.AdditionalService2 {
        + SvcDtl  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + OthrRslt  : String
        + Rslt  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain003001.AdditionalService2 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.AdditionalServiceResult1Code {
        PERF = 
        OTHP = 
        OTHN = 
        NOSP = 
        NOPF = 
    }
    class ISO20022.Cain003001.AdditionalServiceType2Code {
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
    class ISO20022.Cain003001.Address2 {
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
    class ISO20022.Cain003001.Adjustment13 {
        + TaxOnOrgnlAmt  : String
        + Amt  : Decimal
        + Pctg  : Decimal
        + PrmtnCd  : String
        + Rsn  : String
        + Desc  : String
        + AddtlTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Adjustment14 {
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
    class ISO20022.Cain003001.Algorithm13Code {
        EA5C = 
        EA9C = 
        UKA1 = 
        UKPT = 
        DKP9 = 
        E3DC = 
        EA2C = 
    }
    class ISO20022.Cain003001.Algorithm20Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cain003001.Algorithm23Code {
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
    class ISO20022.Cain003001.Algorithm5Code {
        HS51 = 
        HS38 = 
        HS25 = 
    }
    class ISO20022.Cain003001.Algorithm7Code {
        RSAO = 
        ERSA = 
    }
    class ISO20022.Cain003001.Algorithm8Code {
        MGF1 = 
    }
    class ISO20022.Cain003001.AlgorithmIdentification25 {
        + Param  : ISO20022.Cain003001.Parameter7
        + Algo  : String
    }
    ISO20022.Cain003001.AlgorithmIdentification25 *-- ISO20022.Cain003001.Parameter7
    class ISO20022.Cain003001.AlgorithmIdentification26 {
        + Param  : String
        + Algo  : String
    }
    class ISO20022.Cain003001.AlgorithmIdentification27 {
        + Param  : ISO20022.Cain003001.Parameter13
        + Algo  : String
    }
    ISO20022.Cain003001.AlgorithmIdentification27 *-- ISO20022.Cain003001.Parameter13
    class ISO20022.Cain003001.AlgorithmIdentification28 {
        + Param  : ISO20022.Cain003001.Parameter14
        + Algo  : String
    }
    ISO20022.Cain003001.AlgorithmIdentification28 *-- ISO20022.Cain003001.Parameter14
    class ISO20022.Cain003001.Amount12 {
        + Hrs  : String
        + Rate  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Amount13 {
        + Amt  : Decimal
        + Desc  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Amount21 {
        + CstmrNtfd  : String
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Amount22 {
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + CdtDbt  : String
        + Amt  : Decimal
        + Desc  : String
    }
    ISO20022.Cain003001.Amount22 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.Amount23 {
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.AmountDetails3 {
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain003001.AmountDetails3 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.AncillaryPurchase3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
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
    ISO20022.Cain003001.AncillaryPurchase3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.AncillaryPurchase3 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.AttestationValue1Code {
        NHON = 
        NCLA = 
        HONO = 
        CLAI = 
    }
    class ISO20022.Cain003001.AttributeType1Code {
        CATT = 
        OUAT = 
        OATT = 
        LATT = 
        CNAT = 
    }
    class ISO20022.Cain003001.AuthorisedAmount2 {
        + Desc  : String
        + Amt  : Decimal
        + Tm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Cain003001.Authority1 {
        + Nm  : String
        + CtrySubDvsnMnrNm  : String
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnr  : String
        + CtrySubDvsnMjr  : String
        + Ctry  : String
    }
    class ISO20022.Cain003001.Balance29 {
        + BalDt  : DateTime
        + CrdhldrCcy  : String
        + CdtDbt  : String
        + Ccy  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.BalanceType15Code {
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
    class ISO20022.Cain003001.BatchManagementInformation1 {
        + MsgChcksmInptVal  : String
        + MsgSeqNb  : String
        + BtchId  : String
        + ColltnId  : String
    }
    class ISO20022.Cain003001.BytePadding1Code {
        RAND = 
        NULL = 
        NULG = 
        NUL8 = 
        LNGT = 
    }
    class ISO20022.Cain003001.CarRentalActivity1Code {
        OTHR = 
        OTHN = 
        OTHP = 
        PETP = 
        INDV = 
        GLBL = 
        CARS = 
    }
    class ISO20022.Cain003001.CarRentalServiceType2Code {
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
    class ISO20022.Cain003001.CardData11 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + PrtflIdr  : String
        + PdctSubTp  : String
        + PdctTp  : String
        + Ctry  : String
        + PANAcctRg  : String
        + PmtAcctRef  : String
        + Trck3  : String
        + Trck2  : ISO20022.Cain003001.Track2Data1Choice
        + Trck1  : String
        + SvcCd  : String
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PrtctdPAN  : String
        + PAN  : String
    }
    ISO20022.Cain003001.CardData11 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.CardData11 *-- ISO20022.Cain003001.Track2Data1Choice
    class ISO20022.Cain003001.CardData13 {
        + AddtlCardData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + PrtflIdr  : String
        + PdctSubTp  : String
        + PdctTp  : String
        + CtryCd  : String
        + PANAcctRg  : String
        + PmtAcctRef  : String
        + Trck2  : ISO20022.Cain003001.Track2Data1Choice
        + XpryDt  : String
        + FctvDt  : String
        + CardSeqNb  : String
        + PrtctdPAN  : String
        + PAN  : String
    }
    ISO20022.Cain003001.CardData13 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.CardData13 *-- ISO20022.Cain003001.Track2Data1Choice
    class ISO20022.Cain003001.CardDataReading10Code {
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
    class ISO20022.Cain003001.CardDataReading5Code {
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
    class ISO20022.Cain003001.CardDataReading9Code {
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
    class ISO20022.Cain003001.CardDataWriting1Code {
        OTHP = 
        UNSP = 
        OTHN = 
        MSIP = 
        ICCY = 
        MGST = 
        ICPY = 
    }
    class ISO20022.Cain003001.CardDepositType1Code {
        CASH = 
        CHEC = 
        ENVL = 
        OTHN = 
        OTHP = 
    }
    class ISO20022.Cain003001.CardReadingCapabilities1 {
        + OthrCpblty  : String
        + Cpblty  : String
    }
    class ISO20022.Cain003001.CardWritingCapabilities1 {
        + OthrCpblty  : String
        + Cpblty  : String
    }
    class ISO20022.Cain003001.Cardholder22 {
        + LclData  : ISO20022.Cain003001.LocalData13
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + HghVal  : String
        + DtOfBirth  : DateTime
        + CtctInf  : ISO20022.Cain003001.ContactPersonal1
        + Adr  : ISO20022.Cain003001.Address2
        + Id  : global::System.Collections.Generic.List~ISO20022.Cain003001.Credentials3~
        + Nm  : ISO20022.Cain003001.CardholderName3
    }
    ISO20022.Cain003001.Cardholder22 *-- ISO20022.Cain003001.LocalData13
    ISO20022.Cain003001.Cardholder22 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Cardholder22 *-- ISO20022.Cain003001.ContactPersonal1
    ISO20022.Cain003001.Cardholder22 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.Cardholder22 *-- ISO20022.Cain003001.Credentials3
    ISO20022.Cain003001.Cardholder22 *-- ISO20022.Cain003001.CardholderName3
    class ISO20022.Cain003001.CardholderName2 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain003001.CardholderName3 {
        + LastNm  : String
        + MddlNm  : String
        + GvnNm  : String
        + Nm  : String
    }
    class ISO20022.Cain003001.CardholderVerificationCapabilities1 {
        + OthrCpblty  : String
        + Cpblty  : String
    }
    class ISO20022.Cain003001.CardholderVerificationCapability5Code {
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
    class ISO20022.Cain003001.CertificateIssuer1 {
        + RltvDstngshdNm  : global::System.Collections.Generic.List~ISO20022.Cain003001.RelativeDistinguishedName1~
    }
    ISO20022.Cain003001.CertificateIssuer1 *-- ISO20022.Cain003001.RelativeDistinguishedName1
    class ISO20022.Cain003001.CompanyAssigner2Code {
        OTHN = 
        OTHP = 
        TRAG = 
        LEII = 
        CPNY = 
        AUTH = 
        ASSO = 
    }
    class ISO20022.Cain003001.ContactBusiness1 {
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
    class ISO20022.Cain003001.ContactPersonal1 {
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
    class ISO20022.Cain003001.ContentInformationType41 {
        + MAC  : String
        + MACData  : ISO20022.Cain003001.MACData1
    }
    ISO20022.Cain003001.ContentInformationType41 *-- ISO20022.Cain003001.MACData1
    class ISO20022.Cain003001.ContentType2Code {
        AUTH = 
        DGST = 
        EVLP = 
        SIGN = 
        DATA = 
    }
    class ISO20022.Cain003001.ContentType3Code {
        IFSE = 
        EVLP = 
    }
    class ISO20022.Cain003001.Context19 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + RctDstn  : String
        + RctTp  : global::System.Collections.Generic.List~String~
        + RctReq  : String
        + OthrGoodAndSvcDlvrySchdl  : String
        + GoodAndSvcDlvrySchdl  : String
        + OthrGoodAndSvcDlvryChanl  : String
        + GoodAndSvcDlvryChanl  : String
        + GoodAndSvcsOthrSubTp  : String
        + GoodAndSvcsSubTp  : String
        + GoodsAndSvcsTp  : String
        + SaleRefNb  : String
        + ECRId  : String
        + DtAntcptd  : DateTime
        + CaptrDt  : DateTime
        + AuthntcnOutg  : String
        + MgntcStrpFllbck  : String
        + OthrICCFllbckRsnCd  : String
        + ICCFllbckRsnCd  : String
        + ICCFllbck  : String
        + PINNtryBpss  : String
        + PINPadInprtv  : String
        + PmtCrdntlMrchntRltsh  : String
        + StorgLctn  : String
        + TempScrCardDataReusd  : String
        + OthrSctyChrtcs  : String
        + SctyChrtcs  : global::System.Collections.Generic.List~String~
        + PrtlApprvlSpprtd  : String
        + SpltPmt  : String
        + PrtlShipmnt  : String
        + DfrrdDlvry  : String
        + LatePresntmnt  : String
        + DelydAuthstn  : String
        + ReSubmissn  : String
        + Reauthstn  : String
        + NoShow  : String
        + DelydChrgs  : String
        + TxInitr  : String
        + CstmrCnsnt  : String
        + FnlAuthstn  : String
        + MOTOCd  : String
        + EComrcData  : global::System.Collections.Generic.List~ISO20022.Cain003001.ECommerceData1~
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
    ISO20022.Cain003001.Context19 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Context19 *-- ISO20022.Cain003001.ECommerceData1
    class ISO20022.Cain003001.CorporateTaxType1Code {
        CORP = 
        OTHR = 
        SMBS = 
    }
    class ISO20022.Cain003001.Credentials3 {
        + Assgnr  : ISO20022.Cain003001.Authority1
        + XpryDt  : String
        + Val  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain003001.Credentials3 *-- ISO20022.Cain003001.Authority1
    class ISO20022.Cain003001.CreditDebit3Code {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Cain003001.Customer4 {
        + CstmrRltsh  : String
        + VIPInd  : String
        + AuthrsdCtctPhneNb  : String
        + AuthrsdCtctNm  : String
        + AuthrsdCtctCpny  : String
        + TaxRegnId  : global::System.Collections.Generic.List~String~
        + RefNb  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Customer9 {
        + Ctct  : ISO20022.Cain003001.ContactPersonal1
        + Adr  : ISO20022.Cain003001.Address2
        + Age  : String
        + CstmrFileRefNb  : String
        + Id  : ISO20022.Cain003001.Credentials3
        + Nm  : String
    }
    ISO20022.Cain003001.Customer9 *-- ISO20022.Cain003001.ContactPersonal1
    ISO20022.Cain003001.Customer9 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.Customer9 *-- ISO20022.Cain003001.Credentials3
    class ISO20022.Cain003001.CustomerAssigner1Code {
        TRAY = 
        OTHR = 
        ONFL = 
        CUST = 
        CRCY = 
        AUTH = 
    }
    class ISO20022.Cain003001.CustomerDevice5 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Prvdr  : String
        + OprgSysBld  : String
        + OprgSysVrsn  : String
        + OthrOprgSysTp  : String
        + OprgSysTp  : String
        + OprgSysId  : String
        + DvcId  : global::System.Collections.Generic.List~ISO20022.Cain003001.DeviceIdentification1~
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
    ISO20022.Cain003001.CustomerDevice5 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.CustomerDevice5 *-- ISO20022.Cain003001.DeviceIdentification1
    class ISO20022.Cain003001.CustomerDeviceType2Code {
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
    class ISO20022.Cain003001.CustomerReference1 {
        + Dtl  : String
        + Id  : String
    }
    class ISO20022.Cain003001.CustomerType2Code {
        CPNY = 
        CSMR = 
    }
    class ISO20022.Cain003001.DateTime2 {
        + Tm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Cain003001.DepartureOrArrival1 {
        + Tm  : DateTime
        + Dt  : DateTime
        + Desc  : String
        + Lctn  : String
    }
    class ISO20022.Cain003001.DepartureOrArrival2 {
        + Tm  : DateTime
        + Dt  : DateTime
        + RouteNb  : String
        + CrrierCd  : String
    }
    class ISO20022.Cain003001.DepositDetails3 {
        + CdtDbt  : String
        + Amt  : Decimal
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.DetailedAmount22 {
        + Desc  : String
        + RcncltnAmt  : Decimal
        + CrdhldrBllgAmt  : Decimal
        + Amt  : Decimal
        + CdtDbt  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.DeviceIdentification1 {
        + Assgnr  : String
        + Id  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.DeviceIdentificationType1Code {
        SENU = 
        SEID = 
        OTHP = 
        OTHN = 
        IMEI = 
    }
    class ISO20022.Cain003001.Discount3 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.DisplayCapabilities6 {
        + AvlblLang  : global::System.Collections.Generic.List~String~
        + LineWidth  : Decimal
        + NbOfLines  : Decimal
        + AvlblFrmt  : global::System.Collections.Generic.List~String~
        + Dstn  : String
    }
    class ISO20022.Cain003001.DisputeData4 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + ChrgbckElgblty  : String
        + RjctRsn  : global::System.Collections.Generic.List~String~
        + DcmnttnSts  : String
        + Ref  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisputeReference1~
        + Prtl  : String
        + Sts  : String
        + Cond  : String
        + Cycl  : String
    }
    ISO20022.Cain003001.DisputeData4 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.DisputeData4 *-- ISO20022.Cain003001.DisputeReference1
    class ISO20022.Cain003001.DisputeDocumentation1 {
        + Val  : String
        + Tp  : String
        + OthrFrmt  : String
        + Frmt  : String
    }
    class ISO20022.Cain003001.DisputeIdentification1 {
        + Id  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.DisputeReference1 {
        + DsptId  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisputeIdentification1~
        + OthrAssgnrNtty  : String
        + AssgnrNtty  : String
    }
    ISO20022.Cain003001.DisputeReference1 *-- ISO20022.Cain003001.DisputeIdentification1
    class ISO20022.Cain003001.Distance1 {
        + Rate  : Decimal
        + FreeDstnc  : String
        + TtlDstnc  : String
        + OdmtrRtr  : String
        + OdmtrStart  : String
        + UnitOfMeasr  : String
    }
    class ISO20022.Cain003001.DocumentReference1 {
        + Ref  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Driver3 {
        + AddtlData  : ISO20022.Cain003001.AdditionalData1
        + DtOfBirth  : DateTime
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.TravelDocument2~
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
    ISO20022.Cain003001.Driver3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Driver3 *-- ISO20022.Cain003001.TravelDocument2
    class ISO20022.Cain003001.DriverInParty3 {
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
        + DrvrCrdntl  : global::System.Collections.Generic.List~ISO20022.Cain003001.TravelDocument2~
        + Age  : String
        + DtOfBirth  : DateTime
        + Ctct  : ISO20022.Cain003001.ContactPersonal1
        + Adr  : ISO20022.Cain003001.Address2
        + Nm  : String
    }
    ISO20022.Cain003001.DriverInParty3 *-- ISO20022.Cain003001.TravelDocument2
    ISO20022.Cain003001.DriverInParty3 *-- ISO20022.Cain003001.ContactPersonal1
    ISO20022.Cain003001.DriverInParty3 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.ECommerceData1 {
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.EncryptedContent8 {
        + NcrptdDataElmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.EncryptedDataElement2~
        + CnttNcrptnAlgo  : ISO20022.Cain003001.AlgorithmIdentification25
        + CnttTp  : String
    }
    ISO20022.Cain003001.EncryptedContent8 *-- ISO20022.Cain003001.EncryptedDataElement2
    ISO20022.Cain003001.EncryptedContent8 *-- ISO20022.Cain003001.AlgorithmIdentification25
    class ISO20022.Cain003001.EncryptedData2 {
        + NcrptdElmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.EncryptedDataElement2~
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
    ISO20022.Cain003001.EncryptedData2 *-- ISO20022.Cain003001.EncryptedDataElement2
    class ISO20022.Cain003001.EncryptedData2Choice {
        + HexBinry  : String
        + Binry  : String
    }
    class ISO20022.Cain003001.EncryptedDataElement2 {
        + OthrClearTxtFrmt  : String
        + ClearTxtFrmt  : String
        + Data  : ISO20022.Cain003001.EncryptedData2Choice
        + Id  : String
    }
    ISO20022.Cain003001.EncryptedDataElement2 *-- ISO20022.Cain003001.EncryptedData2Choice
    class ISO20022.Cain003001.EncryptedDataFormat1Code {
        OTHP = 
        OTHN = 
        HEXF = 
        EBCD = 
        BINF = 
        ASCI = 
    }
    class ISO20022.Cain003001.EncryptionFormat3Code {
        CBCE = 
        CTCE = 
        TR31 = 
        TR34 = 
    }
    class ISO20022.Cain003001.Endpoint1Code {
        OTHN = 
        OTHP = 
        ORIG = 
        DEST = 
    }
    class ISO20022.Cain003001.EnvelopedData12 {
        + NcrptdCntt  : ISO20022.Cain003001.EncryptedContent8
        + Rcpt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Recipient7Choice~
        + Vrsn  : Decimal
    }
    ISO20022.Cain003001.EnvelopedData12 *-- ISO20022.Cain003001.EncryptedContent8
    ISO20022.Cain003001.EnvelopedData12 *-- ISO20022.Cain003001.Recipient7Choice
    class ISO20022.Cain003001.ErrorDetails3 {
        + DataElmtInErr  : global::System.Collections.Generic.List~String~
        + Desc  : String
        + Cd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.ExchangeRateAgreementType1Code {
        SPOT = 
        OTHP = 
        OTHN = 
        NORM = 
        FWCT = 
    }
    class ISO20022.Cain003001.ExchangeRateInformation5 {
        + RateLckApld  : String
        + RateLckElgbl  : String
        + RateLckReqd  : String
        + OthrAgrmtTp  : String
        + AgrmtTp  : String
        + OthrRateTp  : String
        + RateTp  : String
        + Rate  : Decimal
        + BaseCcyCd  : String
        + CntrCcyCd  : String
        + OthrEndPt  : String
        + EndPt  : String
        + Tm  : DateTime
        + Dt  : DateTime
        + Id  : String
        + Prvdr  : String
    }
    class ISO20022.Cain003001.ExchangeRateType2Code {
        AGRD = 
        BUYR = 
        MIDL = 
        OTHN = 
        OTHP = 
        SELL = 
    }
    class ISO20022.Cain003001.Exemption2 {
        + RsnNotHnrd  : global::System.Collections.Generic.List~String~
        + Val  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Exemption2Code {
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
    class ISO20022.Cain003001.FinancialInitiationV04 {
        # SctyTrlr  : ISO20022.Cain003001.ContentInformationType41
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Cain003001.SupplementaryData1~
        # PrtctdData  : global::System.Collections.Generic.List~ISO20022.Cain003001.ProtectedData2~
        # StrngCstmrAuthntcn  : ISO20022.Cain003001.StrongCustomerAuthentication2
        # AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData2~
        # AdddmData  : ISO20022.Cain003001.AddendumData6
        # OrgnlTx  : ISO20022.Cain003001.OriginalTransaction3
        # PrcgRslt  : ISO20022.Cain003001.ProcessingResult27
        # Dcmnttn  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisputeDocumentation1~
        # DsptData  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisputeData4~
        # Rcncltn  : ISO20022.Cain003001.Reconciliation4
        # AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalFee3~
        # SttlmSvc  : ISO20022.Cain003001.SettlementService5
        # Jursdctn  : ISO20022.Cain003001.Jurisdiction2
        # DpstDtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.DepositDetails3~
        # FndsSvcs  : ISO20022.Cain003001.FundingService3
        # AddtlSvc  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalService2~
        # AcctBal  : global::System.Collections.Generic.List~ISO20022.Cain003001.AccountBalance3~
        # Instlmt  : ISO20022.Cain003001.Instalment6
        # SpclPrgrmmQlfctn  : global::System.Collections.Generic.List~ISO20022.Cain003001.SpecialProgrammeQualification2~
        # Rsk  : global::System.Collections.Generic.List~ISO20022.Cain003001.RiskContext3~
        # Vrfctn  : global::System.Collections.Generic.List~ISO20022.Cain003001.Verification6~
        # Cstmr  : ISO20022.Cain003001.Customer4
        # Crdhldr  : ISO20022.Cain003001.Cardholder22
        # Wllt  : ISO20022.Cain003001.Wallet3
        # CstmrDvc  : ISO20022.Cain003001.CustomerDevice5
        # Tkn  : ISO20022.Cain003001.Token2
        # Pyee  : ISO20022.Cain003001.PartyIdentification287
        # Pyer  : ISO20022.Cain003001.PartyIdentification287
        # ICCRltdData  : String
        # Cntxt  : ISO20022.Cain003001.Context19
        # POICmpnt  : global::System.Collections.Generic.List~ISO20022.Cain003001.PointOfInteractionComponent16~
        # Termnl  : ISO20022.Cain003001.Terminal7
        # Accptr  : ISO20022.Cain003001.PartyIdentification288
        # OrgnlDataElmts  : ISO20022.Cain003001.OriginalDataElements3
        # AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalAmounts4~
        # TxAmts  : ISO20022.Cain003001.TransactionAmounts3
        # XchgRate  : global::System.Collections.Generic.List~ISO20022.Cain003001.ExchangeRateInformation5~
        # ConvsDtTm  : ISO20022.Cain003001.DateTime2
        # TxId  : ISO20022.Cain003001.TransactionIdentification55
        # Prgrmm  : ISO20022.Cain003001.ProgrammeMode4
        # Dstn  : ISO20022.Cain003001.PartyIdentification286
        # Issr  : ISO20022.Cain003001.PartyIdentification286
        # Rcvr  : ISO20022.Cain003001.PartyIdentification286
        # AcctTo  : ISO20022.Cain003001.AccountDetails4
        # AcctFr  : ISO20022.Cain003001.AccountDetails4
        # Card  : ISO20022.Cain003001.CardData11
        # Sndr  : ISO20022.Cain003001.PartyIdentification286
        # Acqrr  : ISO20022.Cain003001.PartyIdentification286
        # Orgtr  : ISO20022.Cain003001.PartyIdentification286
        # TxChrtcs  : ISO20022.Cain003001.TransactionCharacteristics1
        # Hdr  : ISO20022.Cain003001.Header71
    }
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.ContentInformationType41
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.SupplementaryData1
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.ProtectedData2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.StrongCustomerAuthentication2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AdditionalData2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AddendumData6
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.OriginalTransaction3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.ProcessingResult27
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.DisputeDocumentation1
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.DisputeData4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Reconciliation4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AdditionalFee3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.SettlementService5
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Jurisdiction2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.DepositDetails3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.FundingService3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AdditionalService2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AccountBalance3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Instalment6
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.SpecialProgrammeQualification2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.RiskContext3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Verification6
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Customer4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Cardholder22
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Wallet3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.CustomerDevice5
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Token2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification287
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification287
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Context19
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PointOfInteractionComponent16
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Terminal7
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification288
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.OriginalDataElements3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AdditionalAmounts4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.TransactionAmounts3
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.ExchangeRateInformation5
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.DateTime2
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.TransactionIdentification55
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.ProgrammeMode4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AccountDetails4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.AccountDetails4
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.CardData11
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.TransactionCharacteristics1
    ISO20022.Cain003001.FinancialInitiationV04 *-- ISO20022.Cain003001.Header71
    class ISO20022.Cain003001.FinancialInstitution8 {
        + LclData  : ISO20022.Cain003001.LocalData10
        + AddtlCtct  : String
        + CstmrSvc  : String
        + Phne  : String
        + URL  : String
        + Email  : String
        + Adr  : ISO20022.Cain003001.Address2
        + Nm  : String
        + Id  : String
    }
    ISO20022.Cain003001.FinancialInstitution8 *-- ISO20022.Cain003001.LocalData10
    ISO20022.Cain003001.FinancialInstitution8 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.FleetData6 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain003001.FleetLineItem5~
        + AddtlNtrdData  : ISO20022.Cain003001.AdditionalInformation31
        + TxRltdData  : global::System.Collections.Generic.List~ISO20022.Cain003001.FleetTransactionDetail1~
        + LclAmnty  : global::System.Collections.Generic.List~ISO20022.Cain003001.LocalAmenity1~
        + TripDlvryTcktNb  : String
        + TripCtrlNb  : String
        + TripBllgId  : String
        + TripInvcNb  : String
        + TripWorkOrdr  : String
        + TripJobNb  : String
        + TripNb  : String
        + AgtFuelPrmptCd  : String
        + CardFuelPrmptCd  : Decimal
        + DrvrOrVhclCard  : ISO20022.Cain003001.PlainCardData23
        + Vhcl  : ISO20022.Cain003001.Vehicle6
        + Drvr  : ISO20022.Cain003001.Driver3
    }
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.FleetLineItem5
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.AdditionalInformation31
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.FleetTransactionDetail1
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.LocalAmenity1
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.PlainCardData23
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.Vehicle6
    ISO20022.Cain003001.FleetData6 *-- ISO20022.Cain003001.Driver3
    class ISO20022.Cain003001.FleetLineItem5 {
        + TtlAmtInclgTax  : Decimal
        + TtlAmtExclgTax  : Decimal
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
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
    ISO20022.Cain003001.FleetLineItem5 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.FleetPurchaseType1Code {
        FANF = 
        NONF = 
        FUEL = 
    }
    class ISO20022.Cain003001.FleetServiceType1Code {
        FLSV = 
        HSDI = 
        SLSV = 
    }
    class ISO20022.Cain003001.FleetTransactionDetail1 {
        + TaxTtl  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + TtlAmt  : Decimal
        + DscntTtlNonFuelAmt  : Decimal
        + DscntTtlFuelAmt  : Decimal
        + DscntTtlAmt  : Decimal
        + SummryCmmdtyId  : String
        + PurchsTp  : String
    }
    ISO20022.Cain003001.FleetTransactionDetail1 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.Frequency12Code {
        WEEK = 
        TEND = 
        MIAN = 
        QURT = 
        MNTH = 
        FRTN = 
        DAIL = 
        YEAR = 
    }
    class ISO20022.Cain003001.Frequency18Code {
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
    class ISO20022.Cain003001.FundingService3 {
        + ClmAssgnr  : String
        + ClmCrdntls  : String
        + FndgSrc  : global::System.Collections.Generic.List~ISO20022.Cain003001.FundingSource4~
        + Desc  : String
        + BizPurp  : String
        + Ref  : String
        + Nm  : String
        + Prvdr  : String
    }
    ISO20022.Cain003001.FundingService3 *-- ISO20022.Cain003001.FundingSource4
    class ISO20022.Cain003001.FundingSource4 {
        + Ref  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.FundingSourceType3Code {
        LOYT = 
        LCDT = 
        PRPD = 
        CHQE = 
        CURR = 
        DBAC = 
        EPRS = 
        CDBT = 
        CRDT = 
        CASH = 
        UVRL = 
        SVNG = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain003001.GenericIdentification183 {
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cain003001.GoodAndServiceDeliveryChannel1Code {
        SCSA = 
        SCBA = 
        OTHP = 
        OTHN = 
        NDEL = 
        PULC = 
        EDEL = 
    }
    class ISO20022.Cain003001.GoodAndServiceDeliverySchedule1Code {
        TDDL = 
        SDDL = 
        ONDL = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain003001.GoodsAndServices1Code {
        ELPH = 
        PHYS = 
        ELEC = 
    }
    class ISO20022.Cain003001.GoodsAndServicesSubType1Code {
        SECS = 
        OTHP = 
        OTHN = 
        FORX = 
        CRCU = 
    }
    class ISO20022.Cain003001.GracePeriodUnitType1Code {
        DAYS = 
        MNTH = 
        OTHN = 
        OTHP = 
        PMTS = 
        WEKS = 
    }
    class ISO20022.Cain003001.Header71 {
        + Tracblt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Traceability10~
        + TracData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + RcptPty  : ISO20022.Cain003001.GenericIdentification183
        + InitgPty  : ISO20022.Cain003001.GenericIdentification183
        + BtchMgmtInf  : ISO20022.Cain003001.BatchManagementInformation1
        + CreDtTm  : DateTime
        + ReTrnsmssnCntr  : String
        + XchgId  : String
        + PrtcolVrsn  : String
        + MsgFctn  : String
    }
    ISO20022.Cain003001.Header71 *-- ISO20022.Cain003001.Traceability10
    ISO20022.Cain003001.Header71 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Header71 *-- ISO20022.Cain003001.GenericIdentification183
    ISO20022.Cain003001.Header71 *-- ISO20022.Cain003001.GenericIdentification183
    ISO20022.Cain003001.Header71 *-- ISO20022.Cain003001.BatchManagementInformation1
    class ISO20022.Cain003001.HiredVehicle3 {
        + DstnAdr  : ISO20022.Cain003001.Address2
        + DstnNmAndLctn  : String
        + DrvrTaxId  : String
        + DrvrId  : String
        + VhclId  : String
        + TpOfVhcl  : String
        + CpnyNm  : String
        + CpnyTp  : String
    }
    ISO20022.Cain003001.HiredVehicle3 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.ICCFallbackReason1Code {
        TERI = 
        OTHP = 
        OTHN = 
        EDIP = 
        CIIA = 
    }
    class ISO20022.Cain003001.Instalment6 {
        + Plan  : global::System.Collections.Generic.List~ISO20022.Cain003001.Plan3~
        + PmtSeqNb  : Decimal
    }
    ISO20022.Cain003001.Instalment6 *-- ISO20022.Cain003001.Plan3
    class ISO20022.Cain003001.InstalmentAmountDetails3 {
        + Pctg  : Decimal
        + CdtDbt  : String
        + Amt  : Decimal
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.InstalmentAmountDetailsType3Code {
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
    class ISO20022.Cain003001.InstalmentPeriod1Code {
        ANNU = 
        MNTH = 
    }
    class ISO20022.Cain003001.InterestRate1Code {
        OTHP = 
        OTHN = 
        NTRT = 
        GSRT = 
    }
    class ISO20022.Cain003001.InterestRateDetails2 {
        + Rate  : Decimal
        + Prd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Invoice3 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain003001.InvoiceLineItem3~
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + TaxRclmMtd  : String
        + TaxTtl  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + FrghtAmt  : Decimal
        + BuyrAddtlInf  : String
        + BuyrTaxRegnId  : String
        + BuyrCtct  : ISO20022.Cain003001.ContactBusiness1
        + BuyrAdr  : ISO20022.Cain003001.Address2
        + BuyrId  : ISO20022.Cain003001.PartyIdentification285
        + BuyrNm  : String
        + SellrAddtlInf  : String
        + SellrTaxRegnId  : String
        + SellrCtct  : ISO20022.Cain003001.ContactBusiness1
        + SellrAdr  : ISO20022.Cain003001.Address2
        + SellrId  : ISO20022.Cain003001.PartyIdentification285
        + SellrNm  : String
        + SummryCmmdtyId  : String
        + CreDtTm  : DateTime
        + Dt  : DateTime
        + Nb  : String
    }
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.InvoiceLineItem3
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.PartyIdentification285
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.Invoice3 *-- ISO20022.Cain003001.PartyIdentification285
    class ISO20022.Cain003001.InvoiceLineItem3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + ZeroCostToCstmr  : String
        + CdtDbt  : String
        + TtlAmt  : Decimal
        + VATInvcRef  : String
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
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
    ISO20022.Cain003001.InvoiceLineItem3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.InvoiceLineItem3 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.IssuerAndSerialNumber1 {
        + SrlNb  : String
        + Issr  : ISO20022.Cain003001.CertificateIssuer1
    }
    ISO20022.Cain003001.IssuerAndSerialNumber1 *-- ISO20022.Cain003001.CertificateIssuer1
    class ISO20022.Cain003001.JourneyType1Code {
        VESS = 
        TRAN = 
        OTHR = 
        ONTM = 
        LATE = 
        FLGT = 
        EARL = 
        COAC = 
    }
    class ISO20022.Cain003001.Jurisdiction2 {
        + DmstQlfctn  : String
        + DmstInd  : String
    }
    class ISO20022.Cain003001.KEK6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cain003001.AlgorithmIdentification28
        + KEKId  : ISO20022.Cain003001.KEKIdentifier6
        + Vrsn  : Decimal
    }
    ISO20022.Cain003001.KEK6 *-- ISO20022.Cain003001.AlgorithmIdentification28
    ISO20022.Cain003001.KEK6 *-- ISO20022.Cain003001.KEKIdentifier6
    class ISO20022.Cain003001.KEKIdentifier2 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cain003001.KEKIdentifier6 {
        + DerivtnId  : String
        + SeqNb  : Decimal
        + KeyVrsn  : String
        + KeyId  : String
    }
    class ISO20022.Cain003001.KeyTransport6 {
        + NcrptdKey  : String
        + KeyNcrptnAlgo  : ISO20022.Cain003001.AlgorithmIdentification27
        + RcptId  : ISO20022.Cain003001.Recipient5Choice
        + Vrsn  : Decimal
    }
    ISO20022.Cain003001.KeyTransport6 *-- ISO20022.Cain003001.AlgorithmIdentification27
    ISO20022.Cain003001.KeyTransport6 *-- ISO20022.Cain003001.Recipient5Choice
    class ISO20022.Cain003001.LegalStructure1Code {
        NATI = 
        CNTY = 
        MUNI = 
        PVIN = 
        STAE = 
    }
    class ISO20022.Cain003001.LifeCycleSupport1Code {
        FINC = 
        AUTH = 
    }
    class ISO20022.Cain003001.LocalAddress1 {
        + CtrySubDvsnMjrNm  : String
        + CtrySubDvsnMnrNm  : String
        + TwnNm  : String
        + PstlCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine2  : String
        + AdrLine1  : String
    }
    class ISO20022.Cain003001.LocalAmenity1 {
        + AvlblInd  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.LocalData10 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + AddtlCtct  : String
        + Adr  : ISO20022.Cain003001.LocalAddress1
        + Nm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain003001.LocalData10 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.LocalData10 *-- ISO20022.Cain003001.LocalAddress1
    class ISO20022.Cain003001.LocalData11 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + AddtlCtct  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain003001.LocalAddress1
        + NmAndLctn  : String
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain003001.LocalData11 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.LocalData11 *-- ISO20022.Cain003001.LocalAddress1
    class ISO20022.Cain003001.LocalData12 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain003001.LocalAddress1
        + LglCorpNm  : String
        + CmonNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain003001.LocalData12 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.LocalData12 *-- ISO20022.Cain003001.LocalAddress1
    class ISO20022.Cain003001.LocalData13 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Adr  : ISO20022.Cain003001.LocalAddress1
        + Nm  : ISO20022.Cain003001.CardholderName2
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain003001.LocalData13 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.LocalData13 *-- ISO20022.Cain003001.LocalAddress1
    ISO20022.Cain003001.LocalData13 *-- ISO20022.Cain003001.CardholderName2
    class ISO20022.Cain003001.LocalData14 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain003001.LocalData14 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.LocalData15 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Adr  : ISO20022.Cain003001.LocalAddress1
        + Nm  : ISO20022.Cain003001.CardholderName2
        + NcodgFrmt  : String
        + Lang  : String
    }
    ISO20022.Cain003001.LocalData15 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.LocalData15 *-- ISO20022.Cain003001.LocalAddress1
    ISO20022.Cain003001.LocalData15 *-- ISO20022.Cain003001.CardholderName2
    class ISO20022.Cain003001.Location6 {
        + LclCcy  : String
        + LclTmZone  : String
        + Adr  : ISO20022.Cain003001.Address2
        + Desc  : String
        + Nm  : String
        + Cd  : String
    }
    ISO20022.Cain003001.Location6 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.LocationAmenity1Code {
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
    class ISO20022.Cain003001.Lodging4 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain003001.LodgingLineItem3~
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LltyPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain003001.LoyaltyProgramme4~
        + SummryCmmdtyId  : String
        + AuthrsdAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.AuthorisedAmount2~
        + TtlAmt  : Decimal
        + TtlTax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + NoShow  : String
        + Dprture  : ISO20022.Cain003001.DepartureOrArrival1
        + Arrvl  : ISO20022.Cain003001.DepartureOrArrival2
        + Drtn  : String
        + Room  : global::System.Collections.Generic.List~ISO20022.Cain003001.LodgingRoom2~
        + NbOfRooms  : String
        + CstmrCtct  : ISO20022.Cain003001.ContactPersonal1
        + CstmrAdr  : ISO20022.Cain003001.Address2
        + CstmrAge  : String
        + CstmrFileRefNb  : String
        + CstmrId  : ISO20022.Cain003001.Credentials3
        + CstmrNm  : String
        + PrprtyFireSftyAct  : String
        + PrprtyCtry  : String
        + PrprtyCtct  : ISO20022.Cain003001.ContactBusiness1
        + PrprtyAssgnr  : String
        + PrprtyLctn  : ISO20022.Cain003001.Location6
        + PrprtyId  : ISO20022.Cain003001.PartyIdentification285
        + PrprtyNm  : String
        + PrstgsPrprty  : String
        + PrprtyOthrTp  : String
        + PrprtyTp  : String
        + FolioNb  : String
    }
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.LodgingLineItem3
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.LoyaltyProgramme4
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.AuthorisedAmount2
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.DepartureOrArrival1
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.DepartureOrArrival2
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.LodgingRoom2
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.ContactPersonal1
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.Credentials3
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.Location6
    ISO20022.Cain003001.Lodging4 *-- ISO20022.Cain003001.PartyIdentification285
    class ISO20022.Cain003001.LodgingActivity1Code {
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
    class ISO20022.Cain003001.LodgingLineItem3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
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
    ISO20022.Cain003001.LodgingLineItem3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.LodgingLineItem3 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.LodgingRoom2 {
        + DalyRate  : Decimal
        + Chldrn  : String
        + Adlts  : String
        + Gsts  : String
        + BedTp  : String
        + Lctn  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.LodgingService1Code {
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
    class ISO20022.Cain003001.LoyaltyProgramme4 {
        + PtcptId  : String
        + Id  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.LoyaltyProgramme5 {
        + Bal  : String
        + ValToDbt  : String
        + ValToCdt  : String
        + OthrValTp  : String
        + ValTp  : String
        + Val  : String
        + XprtnDt  : DateTime
        + MmbSts  : String
        + MmbId  : String
        + MmbAdr  : ISO20022.Cain003001.Address2
        + MmbNm  : ISO20022.Cain003001.CardholderName3
        + Issr  : String
        + Elgblty  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Cain003001.LoyaltyProgramme5 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.LoyaltyProgramme5 *-- ISO20022.Cain003001.CardholderName3
    class ISO20022.Cain003001.LoyaltyValueType1Code {
        PRIV = 
        POIN = 
        OTHR = 
        MONE = 
        MILE = 
    }
    class ISO20022.Cain003001.MACData1 {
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
    class ISO20022.Cain003001.MOTO2Code {
        TPOR = 
        MOTO = 
        MAOR = 
    }
    class ISO20022.Cain003001.MessageClass1Code {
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
    class ISO20022.Cain003001.MessageError1Code {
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
    class ISO20022.Cain003001.MessageFunction16Code {
        REQU = 
        CANO = 
        CAAD = 
        NOTI = 
        ADVC = 
    }
    class ISO20022.Cain003001.OfficialDocumentType1Code {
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
    class ISO20022.Cain003001.OnBoardDiagnostics1 {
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
    class ISO20022.Cain003001.OnLineCapability2Code {
        BOTH = 
        ONLN = 
        OFLN = 
    }
    class ISO20022.Cain003001.OriginalDataElements3 {
        + ApprvlCd  : String
        + RspnCd  : String
        + AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalFee3~
        + TxAmts  : ISO20022.Cain003001.OriginalTransactionAmounts3
        + ConvsDtTm  : ISO20022.Cain003001.DateTime2
        + TxId  : ISO20022.Cain003001.OriginalTransactionIdentification1
        + TxTp  : String
        + SndrId  : String
        + AcqrrId  : String
        + MsgFctn  : String
        + MsgClss  : String
    }
    ISO20022.Cain003001.OriginalDataElements3 *-- ISO20022.Cain003001.AdditionalFee3
    ISO20022.Cain003001.OriginalDataElements3 *-- ISO20022.Cain003001.OriginalTransactionAmounts3
    ISO20022.Cain003001.OriginalDataElements3 *-- ISO20022.Cain003001.DateTime2
    ISO20022.Cain003001.OriginalDataElements3 *-- ISO20022.Cain003001.OriginalTransactionIdentification1
    class ISO20022.Cain003001.OriginalTransaction3 {
        + PrcgRslt  : ISO20022.Cain003001.ProcessingResult22
        + Dcmnttn  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisputeDocumentation1~
        + DsptData  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisputeData4~
        + Rcncltn  : ISO20022.Cain003001.Reconciliation4
        + AddtlFee  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalFee3~
        + SttlmSvc  : ISO20022.Cain003001.SettlementService6
        + Jursdctn  : ISO20022.Cain003001.Jurisdiction2
        + DpstDtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.DepositDetails3~
        + FndsSvcs  : ISO20022.Cain003001.FundingService3
        + AddtlSvc  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalService2~
        + SpclPrgrmmQlfctn  : global::System.Collections.Generic.List~ISO20022.Cain003001.SpecialProgrammeQualification2~
        + Rsk  : global::System.Collections.Generic.List~ISO20022.Cain003001.RiskContext3~
        + Vrfctn  : global::System.Collections.Generic.List~ISO20022.Cain003001.Verification7~
        + Crdhldr  : ISO20022.Cain003001.Cardholder22
        + Wllt  : ISO20022.Cain003001.Wallet3
        + CstmrDvc  : ISO20022.Cain003001.CustomerDevice5
        + Tkn  : ISO20022.Cain003001.Token2
        + Pyee  : ISO20022.Cain003001.PartyIdentification287
        + Pyer  : ISO20022.Cain003001.PartyIdentification287
        + Cntxt  : ISO20022.Cain003001.Context19
        + POICmpnt  : global::System.Collections.Generic.List~ISO20022.Cain003001.PointOfInteractionComponent16~
        + Termnl  : ISO20022.Cain003001.Terminal9
        + Accptr  : ISO20022.Cain003001.PartyIdentification284
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalAmounts4~
        + TxAmts  : ISO20022.Cain003001.TransactionAmounts3
        + XchgRate  : global::System.Collections.Generic.List~ISO20022.Cain003001.ExchangeRateInformation5~
        + ConvsDtTm  : ISO20022.Cain003001.DateTime2
        + TxId  : ISO20022.Cain003001.TransactionIdentification54
        + Prgrmm  : ISO20022.Cain003001.ProgrammeMode4
        + Dstn  : ISO20022.Cain003001.PartyIdentification286
        + Issr  : ISO20022.Cain003001.PartyIdentification286
        + Rcvr  : ISO20022.Cain003001.PartyIdentification286
        + AcctTo  : ISO20022.Cain003001.AccountDetails4
        + AcctFr  : ISO20022.Cain003001.AccountDetails4
        + Card  : ISO20022.Cain003001.CardData13
        + Sndr  : ISO20022.Cain003001.PartyIdentification286
        + Acqrr  : ISO20022.Cain003001.PartyIdentification286
        + Orgtr  : ISO20022.Cain003001.PartyIdentification286
        + TxChrtcs  : ISO20022.Cain003001.OriginalTransactionCharacteristics1
    }
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.ProcessingResult22
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.DisputeDocumentation1
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.DisputeData4
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Reconciliation4
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.AdditionalFee3
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.SettlementService6
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Jurisdiction2
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.DepositDetails3
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.FundingService3
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.AdditionalService2
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.SpecialProgrammeQualification2
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.RiskContext3
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Verification7
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Cardholder22
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Wallet3
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.CustomerDevice5
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Token2
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification287
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification287
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Context19
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PointOfInteractionComponent16
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.Terminal9
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification284
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.AdditionalAmounts4
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.TransactionAmounts3
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.ExchangeRateInformation5
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.DateTime2
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.TransactionIdentification54
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.ProgrammeMode4
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.AccountDetails4
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.AccountDetails4
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.CardData13
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.PartyIdentification286
    ISO20022.Cain003001.OriginalTransaction3 *-- ISO20022.Cain003001.OriginalTransactionCharacteristics1
    class ISO20022.Cain003001.OriginalTransactionAmounts3 {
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
    class ISO20022.Cain003001.OriginalTransactionCharacteristics1 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + TxDesc  : String
        + PreAuthstnTmLmt  : String
        + AltrnMsgRsn  : global::System.Collections.Generic.List~String~
        + MsgRsn  : global::System.Collections.Generic.List~String~
        + OthrTxAttr  : String
        + TxAttr  : global::System.Collections.Generic.List~String~
        + TxSubTp  : String
        + TxTp  : String
    }
    ISO20022.Cain003001.OriginalTransactionCharacteristics1 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.OriginalTransactionIdentification1 {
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
    class ISO20022.Cain003001.OutputFormat1Code {
        HTML = 
        TEXT = 
        MREF = 
    }
    class ISO20022.Cain003001.OutputFormat4Code {
        HTML = 
        URLI = 
        TEXT = 
        SMSI = 
        OTHP = 
        OTHN = 
        MREF = 
        FLNM = 
    }
    class ISO20022.Cain003001.PINData1 {
        + NcrptdPINBlck  : String
        + PINBlckFrmt  : String
        + KeyIndx  : String
        + KeyPrtcn  : String
        + KeyLngth  : String
        + Algo  : String
        + DrvdInf  : String
        + KeySetIdr  : String
        + Ctrl  : String
    }
    class ISO20022.Cain003001.PINEntrySecurityCharacteristic1Code {
        SECH = 
        SECS = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain003001.POIComponentType5Code {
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
    class ISO20022.Cain003001.Parameter13 {
        + MskGnrtrAlgo  : ISO20022.Cain003001.AlgorithmIdentification26
        + DgstAlgo  : String
    }
    ISO20022.Cain003001.Parameter13 *-- ISO20022.Cain003001.AlgorithmIdentification26
    class ISO20022.Cain003001.Parameter14 {
        + BPddg  : String
        + InitlstnVctr  : String
        + NcrptnFrmt  : String
    }
    class ISO20022.Cain003001.Parameter7 {
        + BPddg  : String
        + InitlstnVctr  : String
    }
    class ISO20022.Cain003001.PartyIdentification284 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
        + LclData  : ISO20022.Cain003001.LocalData11
        + TaxRegnId  : String
        + AddtlCtct  : String
        + CstmrSvc  : String
        + PhneNb  : String
        + URLAdr  : String
        + Email  : String
        + GeogcLctn  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain003001.Address2
        + NmAndLctn  : String
        + AddtlId  : ISO20022.Cain003001.AdditionalData1
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain003001.PartyIdentification284 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.PartyIdentification284 *-- ISO20022.Cain003001.LocalData11
    ISO20022.Cain003001.PartyIdentification284 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.PartyIdentification284 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.PartyIdentification285 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain003001.LocalData14~
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain003001.PartyIdentification285 *-- ISO20022.Cain003001.LocalData14
    ISO20022.Cain003001.PartyIdentification285 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.PartyIdentification286 {
        + LclData  : ISO20022.Cain003001.LocalData14
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain003001.PartyIdentification286 *-- ISO20022.Cain003001.LocalData14
    ISO20022.Cain003001.PartyIdentification286 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.PartyIdentification287 {
        + LclData  : ISO20022.Cain003001.LocalData15
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + DtOfBirth  : DateTime
        + CtryOfBirth  : String
        + Ntlty  : String
        + Ctct  : ISO20022.Cain003001.ContactPersonal1
        + Adr  : ISO20022.Cain003001.Address2
        + Nm  : ISO20022.Cain003001.CardholderName3
        + Crdntls  : global::System.Collections.Generic.List~ISO20022.Cain003001.Credentials3~
        + Dsgnt  : String
        + Id  : String
        + FI  : ISO20022.Cain003001.FinancialInstitution8
    }
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.LocalData15
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.ContactPersonal1
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.CardholderName3
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.Credentials3
    ISO20022.Cain003001.PartyIdentification287 *-- ISO20022.Cain003001.FinancialInstitution8
    class ISO20022.Cain003001.PartyIdentification288 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
        + SpnsrdMrchnt  : global::System.Collections.Generic.List~ISO20022.Cain003001.SponsoredMerchant3~
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain003001.LocalData11~
        + TaxRegnId  : String
        + AddtlCtct  : String
        + CstmrSvc  : String
        + Phne  : String
        + URL  : String
        + Email  : String
        + GeogcLctn  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain003001.Address2
        + NmAndLctn  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LglCorpNm  : String
        + ShrtNm  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain003001.PartyIdentification288 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.PartyIdentification288 *-- ISO20022.Cain003001.SponsoredMerchant3
    ISO20022.Cain003001.PartyIdentification288 *-- ISO20022.Cain003001.LocalData11
    ISO20022.Cain003001.PartyIdentification288 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.PartyIdentification288 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.PartyType17Code {
        AGNT = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain003001.PartyType18Code {
        AGNT = 
        CSCH = 
        CISS = 
        ACQR = 
    }
    class ISO20022.Cain003001.PartyType20Code {
        AGNT = 
        CISS = 
        CRDH = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain003001.PartyType26Code {
        OTHP = 
        OTHN = 
        AGNT = 
        DLIS = 
        CISS = 
        ICCA = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain003001.PartyType28Code {
        ISUR = 
        WLPR = 
        OTHP = 
        OTHN = 
        AGNT = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain003001.PartyType32Code {
        OTHP = 
        OTHN = 
        ISUR = 
        AGNT = 
        ACQR = 
    }
    class ISO20022.Cain003001.PartyType34Code {
        OTHP = 
        OTHN = 
        AGNT = 
        CISS = 
        CRDH = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain003001.PartyType9Code {
        SCHP = 
        CSCH = 
        CISP = 
        CISS = 
        ACQP = 
        ACQR = 
    }
    class ISO20022.Cain003001.PassengerTransport3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + HirdVhclDtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.HiredVehicle3~
        + AncllryPurchs  : global::System.Collections.Generic.List~ISO20022.Cain003001.AncillaryPurchase3~
        + TripLeg  : global::System.Collections.Generic.List~ISO20022.Cain003001.TripLeg3~
        + LltyPrgrmm  : ISO20022.Cain003001.LoyaltyProgramme4
        + SummryCmmdtyId  : String
        + TtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.AmountDetails3~
        + Insrnc  : String
        + Drtn  : String
        + Dprture  : ISO20022.Cain003001.DepartureOrArrival1
        + Pssngr  : global::System.Collections.Generic.List~ISO20022.Cain003001.Customer9~
        + CstmrRef  : global::System.Collections.Generic.List~ISO20022.Cain003001.CustomerReference1~
        + OpnTckt  : String
        + TcktIssr  : String
        + TrvlAuthstnCd  : String
        + OrgnlRsvatnNb  : String
        + OrgnlRsvatnSys  : String
        + RsvatnNb  : String
        + RsvatnSys  : String
        + DocNb  : String
    }
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.HiredVehicle3
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.AncillaryPurchase3
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.TripLeg3
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.LoyaltyProgramme4
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.AmountDetails3
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.DepartureOrArrival1
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.Customer9
    ISO20022.Cain003001.PassengerTransport3 *-- ISO20022.Cain003001.CustomerReference1
    class ISO20022.Cain003001.PeriodUnit2Code {
        OTHR = 
        MINU = 
        YEAR = 
        MNTH = 
        WEEK = 
        DAYS = 
        HFDA = 
        HOUR = 
    }
    class ISO20022.Cain003001.PeriodUnit3Code {
        EXDY = 
        DAYS = 
        YEAR = 
        WEEK = 
        MNTH = 
        OTHN = 
        OTHP = 
    }
    class ISO20022.Cain003001.PeriodUnit4Code {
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
    class ISO20022.Cain003001.PlainCardData23 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Id  : String
    }
    ISO20022.Cain003001.PlainCardData23 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.Plan3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + GrdTtlAmt  : Decimal
        + AmtDtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.InstalmentAmountDetails3~
        + CstmrSelctdGracePrd  : String
        + NbOfGracePrdUnits  : String
        + OthrGracePrdUnitTp  : String
        + GracePrdUnitTp  : String
        + Ccy  : String
        + TtlNbOfPmts  : Decimal
        + NrmlPmtAmt  : Decimal
        + FrstAmt  : Decimal
        + FrstPmtDt  : DateTime
        + IntrstRate  : global::System.Collections.Generic.List~ISO20022.Cain003001.InterestRateDetails2~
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
    ISO20022.Cain003001.Plan3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Plan3 *-- ISO20022.Cain003001.InstalmentAmountDetails3
    ISO20022.Cain003001.Plan3 *-- ISO20022.Cain003001.InterestRateDetails2
    class ISO20022.Cain003001.PlanOwner1Code {
        OTHP = 
        OTHN = 
        ISSR = 
        ACQR = 
        ACCP = 
    }
    class ISO20022.Cain003001.PointOfInteractionComponent16 {
        + SrlNb  : String
        + Id  : String
        + PrvdrId  : String
        + ItmNb  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.PresentationMedium2Code {
        BOTH = 
        PAPR = 
        ELEC = 
        BIOM = 
    }
    class ISO20022.Cain003001.ProcessingResult22 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + ErrDtl  : global::System.Collections.Generic.List~ISO20022.Cain003001.ErrorDetails3~
        + Actn  : global::System.Collections.Generic.List~ISO20022.Cain003001.Action16~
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
    ISO20022.Cain003001.ProcessingResult22 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.ProcessingResult22 *-- ISO20022.Cain003001.ErrorDetails3
    ISO20022.Cain003001.ProcessingResult22 *-- ISO20022.Cain003001.Action16
    class ISO20022.Cain003001.ProcessingResult27 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Actn  : global::System.Collections.Generic.List~ISO20022.Cain003001.Action16~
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
    ISO20022.Cain003001.ProcessingResult27 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.ProcessingResult27 *-- ISO20022.Cain003001.Action16
    class ISO20022.Cain003001.Product8 {
        + SummryCmmdtyId  : String
        + Cd  : String
    }
    class ISO20022.Cain003001.ProductCodeType1Code {
        UPCE = 
        UPCA = 
        RS14 = 
        PLUP = 
        OTHR = 
        GTIN = 
        EAN8 = 
        EA13 = 
    }
    class ISO20022.Cain003001.ProgrammeMode4 {
        + IdSelctdBy  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + ApldId  : String
        + PropsdId  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Cain003001.ProgrammeMode4 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.ProtectedData2 {
        + NcrptdData  : ISO20022.Cain003001.EncryptedData2
        + EnvlpdData  : ISO20022.Cain003001.EnvelopedData12
        + CnttTp  : String
    }
    ISO20022.Cain003001.ProtectedData2 *-- ISO20022.Cain003001.EncryptedData2
    ISO20022.Cain003001.ProtectedData2 *-- ISO20022.Cain003001.EnvelopedData12
    class ISO20022.Cain003001.ProtectionMethod1Code {
        TEEN = 
        SOFT = 
        SNCL = 
        SELM = 
        OTHP = 
        OTHN = 
    }
    class ISO20022.Cain003001.PurchaseIdentifierType2Code {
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
    class ISO20022.Cain003001.QRCodePresentmentMode1Code {
        MPMD = 
        OTHP = 
        OTHN = 
        CPMD = 
    }
    class ISO20022.Cain003001.ReceiptType1Code {
        URID = 
        SMSM = 
        PAPR = 
        OTHR = 
        EMAL = 
    }
    class ISO20022.Cain003001.Recipient5Choice {
        + KeyIdr  : ISO20022.Cain003001.KEKIdentifier2
        + IssrAndSrlNb  : ISO20022.Cain003001.IssuerAndSerialNumber1
    }
    ISO20022.Cain003001.Recipient5Choice *-- ISO20022.Cain003001.KEKIdentifier2
    ISO20022.Cain003001.Recipient5Choice *-- ISO20022.Cain003001.IssuerAndSerialNumber1
    class ISO20022.Cain003001.Recipient7Choice {
        + KeyIdr  : ISO20022.Cain003001.KEKIdentifier6
        + KEK  : ISO20022.Cain003001.KEK6
        + KeyTrnsprt  : ISO20022.Cain003001.KeyTransport6
    }
    ISO20022.Cain003001.Recipient7Choice *-- ISO20022.Cain003001.KEKIdentifier6
    ISO20022.Cain003001.Recipient7Choice *-- ISO20022.Cain003001.KEK6
    ISO20022.Cain003001.Recipient7Choice *-- ISO20022.Cain003001.KeyTransport6
    class ISO20022.Cain003001.RecommendationAction1 {
        + Dtls  : global::System.Collections.Generic.List~String~
        + OthrActn  : String
        + Actn  : String
    }
    class ISO20022.Cain003001.Reconciliation4 {
        + ChckptRef  : String
        + Dt  : DateTime
        + Id  : String
    }
    class ISO20022.Cain003001.RelativeDistinguishedName1 {
        + AttrVal  : String
        + AttrTp  : String
    }
    class ISO20022.Cain003001.RentalDetails3 {
        + Ccy  : String
        + TmPrdRate  : Decimal
        + TmPrdUnit  : String
        + TmPrd  : global::System.Collections.Generic.List~String~
        + Rtr  : ISO20022.Cain003001.ServiceStartEnd3
        + Start  : ISO20022.Cain003001.ServiceStartEnd3
        + DtTm  : DateTime
        + Id  : String
    }
    ISO20022.Cain003001.RentalDetails3 *-- ISO20022.Cain003001.ServiceStartEnd3
    ISO20022.Cain003001.RentalDetails3 *-- ISO20022.Cain003001.ServiceStartEnd3
    class ISO20022.Cain003001.RentalRate1 {
        + PrdCnt  : String
        + Rate  : Decimal
        + OthrPrd  : String
        + Prd  : String
    }
    class ISO20022.Cain003001.RentalRate2 {
        + PrdCnt  : String
        + Rate  : Decimal
        + OthrPrd  : String
        + Prd  : String
    }
    class ISO20022.Cain003001.RiskAssessment1Code {
        DONT = 
        APPU = 
        APPH = 
        APPC = 
    }
    class ISO20022.Cain003001.RiskAssessment3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalRiskData1~
        + Rcmmndtn  : global::System.Collections.Generic.List~ISO20022.Cain003001.RecommendationAction1~
        + Cond  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
    ISO20022.Cain003001.RiskAssessment3 *-- ISO20022.Cain003001.AdditionalRiskData1
    ISO20022.Cain003001.RiskAssessment3 *-- ISO20022.Cain003001.RecommendationAction1
    ISO20022.Cain003001.RiskAssessment3 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.RiskContext3 {
        + Assmnt  : global::System.Collections.Generic.List~ISO20022.Cain003001.RiskAssessment3~
        + InptData  : global::System.Collections.Generic.List~ISO20022.Cain003001.RiskInputData2~
    }
    ISO20022.Cain003001.RiskContext3 *-- ISO20022.Cain003001.RiskAssessment3
    ISO20022.Cain003001.RiskContext3 *-- ISO20022.Cain003001.RiskInputData2
    class ISO20022.Cain003001.RiskInputData2 {
        + Val  : String
        + Tp  : String
        + OthrNttyTp  : String
        + NttyTp  : String
    }
    class ISO20022.Cain003001.Sale3 {
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain003001.SaleItem4~
        + Adjstmnt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Adjustment13~
        + LltyPrgrmm  : ISO20022.Cain003001.LoyaltyProgramme4
        + SummryCmmdtyId  : String
    }
    ISO20022.Cain003001.Sale3 *-- ISO20022.Cain003001.SaleItem4
    ISO20022.Cain003001.Sale3 *-- ISO20022.Cain003001.Adjustment13
    ISO20022.Cain003001.Sale3 *-- ISO20022.Cain003001.LoyaltyProgramme4
    class ISO20022.Cain003001.SaleItem4 {
        + TtlAmt  : Decimal
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + InsrncAmt  : Decimal
        + InsrncInd  : String
        + AdjstdAmt  : Decimal
        + Adjstmnt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Adjustment14~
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
    ISO20022.Cain003001.SaleItem4 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.SaleItem4 *-- ISO20022.Cain003001.Adjustment14
    class ISO20022.Cain003001.SecurityCharacteristics1Code {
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
    class ISO20022.Cain003001.ServiceStartEnd3 {
        + JrnyDtAndTm  : DateTime
        + JrnyData  : String
        + JrnyTp  : String
        + TmSgmt  : String
        + DtAndTm  : DateTime
        + Ctct  : ISO20022.Cain003001.ContactBusiness1
        + Adr  : ISO20022.Cain003001.Address2
        + LctnCd  : String
        + Lctn  : String
    }
    ISO20022.Cain003001.ServiceStartEnd3 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.ServiceStartEnd3 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.SettlementService5 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
        + PropsdId  : String
        + PropsdTp  : String
    }
    ISO20022.Cain003001.SettlementService5 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.SettlementService6 {
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
    ISO20022.Cain003001.SettlementService6 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.ShippingData3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Packg  : global::System.Collections.Generic.List~ISO20022.Cain003001.ShippingPackage3~
        + NbOfPackgs  : String
        + SummryCmmdtyId  : String
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + NetAmt  : Decimal
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + MiscExpnss  : Decimal
        + IncntivAmt  : Decimal
        + SvcDscrptrCd  : String
        + InvcCreDtTm  : DateTime
        + InvcNb  : String
    }
    ISO20022.Cain003001.ShippingData3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.ShippingData3 *-- ISO20022.Cain003001.ShippingPackage3
    ISO20022.Cain003001.ShippingData3 *-- ISO20022.Cain003001.Tax41
    class ISO20022.Cain003001.ShippingPackage3 {
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + Pdct  : global::System.Collections.Generic.List~ISO20022.Cain003001.Product8~
        + NbOfUnits  : Decimal
        + OthrWghtUnit  : String
        + WghtUnit  : String
        + DlvryTm  : DateTime
        + DlvryDt  : DateTime
        + DlvryInstrs  : String
        + DlvryCtct  : ISO20022.Cain003001.ContactPersonal1
        + DlvryAdr  : ISO20022.Cain003001.Address2
        + DlvryNoteNb  : String
        + PckpTm  : DateTime
        + PckpDt  : DateTime
        + SpplrInstrs  : String
        + SpplrCtct  : ISO20022.Cain003001.ContactBusiness1
        + SpplrAdr  : ISO20022.Cain003001.Address2
        + SpplrId  : ISO20022.Cain003001.PartyIdentification285
        + SpplrNm  : String
        + TrckgNb  : String
    }
    ISO20022.Cain003001.ShippingPackage3 *-- ISO20022.Cain003001.Product8
    ISO20022.Cain003001.ShippingPackage3 *-- ISO20022.Cain003001.ContactPersonal1
    ISO20022.Cain003001.ShippingPackage3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.ShippingPackage3 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.ShippingPackage3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.ShippingPackage3 *-- ISO20022.Cain003001.PartyIdentification285
    class ISO20022.Cain003001.Software1 {
        + Vrsn  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.SoftwareType1Code {
        OTHN = 
        OTHP = 
        APSW = 
        MFSW = 
        MFFW = 
    }
    class ISO20022.Cain003001.SpecialProgrammeDetails2 {
        + Val  : String
        + Nm  : String
    }
    class ISO20022.Cain003001.SpecialProgrammeQualification2 {
        + Dtl  : global::System.Collections.Generic.List~ISO20022.Cain003001.SpecialProgrammeDetails2~
        + Prgrmm  : String
    }
    ISO20022.Cain003001.SpecialProgrammeQualification2 *-- ISO20022.Cain003001.SpecialProgrammeDetails2
    class ISO20022.Cain003001.SponsoredMerchant3 {
        + LclData  : global::System.Collections.Generic.List~ISO20022.Cain003001.LocalData12~
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + GeogcLctn  : String
        + AddtlAdr  : String
        + Adr  : ISO20022.Cain003001.Address2
        + LglCorpNm  : String
        + CmonNm  : String
        + Frgn  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + Id  : String
    }
    ISO20022.Cain003001.SponsoredMerchant3 *-- ISO20022.Cain003001.LocalData12
    ISO20022.Cain003001.SponsoredMerchant3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.SponsoredMerchant3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.SponsoredMerchant3 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.StorageLocation1Code {
        TPWL = 
        OTHP = 
        OTHN = 
        ONFL = 
        ISWL = 
        DVCE = 
        CAWL = 
    }
    class ISO20022.Cain003001.StrongCustomerAuthentication2 {
        + RsnAuthntcnNotPrfrmd  : String
        + Wvr  : String
        + DlgtdAuthrty  : String
        + Xmptn  : global::System.Collections.Generic.List~ISO20022.Cain003001.Exemption2~
        + SbjtToSCA  : String
    }
    ISO20022.Cain003001.StrongCustomerAuthentication2 *-- ISO20022.Cain003001.Exemption2
    class ISO20022.Cain003001.SupplementaryData1 {
        + Envlp  : ISO20022.Cain003001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Cain003001.SupplementaryData1 *-- ISO20022.Cain003001.SupplementaryDataEnvelope1
    class ISO20022.Cain003001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Cain003001.Tax41 {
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
    class ISO20022.Cain003001.TaxReclaimMethod1Code {
        OTHR = 
        INSU = 
        INPS = 
        INPP = 
    }
    class ISO20022.Cain003001.TelecomServices3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LineItm  : global::System.Collections.Generic.List~ISO20022.Cain003001.TelecomServicesLineItem3~
        + TtlTax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + BllgEvt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Amount22~
        + BllgEnd  : DateTime
        + BllgStart  : DateTime
        + CstmrPhne  : String
        + CstmrNm  : String
        + CstmrAcctNb  : String
    }
    ISO20022.Cain003001.TelecomServices3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.TelecomServices3 *-- ISO20022.Cain003001.TelecomServicesLineItem3
    ISO20022.Cain003001.TelecomServices3 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.TelecomServices3 *-- ISO20022.Cain003001.Amount22
    class ISO20022.Cain003001.TelecomServicesLineItem3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Desc  : String
        + TtlAmt  : Decimal
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + Chrg  : global::System.Collections.Generic.List~ISO20022.Cain003001.Amount23~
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
    ISO20022.Cain003001.TelecomServicesLineItem3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.TelecomServicesLineItem3 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.TelecomServicesLineItem3 *-- ISO20022.Cain003001.Amount23
    class ISO20022.Cain003001.TelephonyCallType1Code {
        ICPC = 
        OTCL = 
        OTHN = 
        OTHP = 
        OGPC = 
        PAGE = 
        TFPC = 
        VCML = 
    }
    class ISO20022.Cain003001.TemporaryServices3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + SbttlAmt  : Decimal
        + MiscExpnss  : global::System.Collections.Generic.List~ISO20022.Cain003001.Amount13~
        + Chrg  : global::System.Collections.Generic.List~ISO20022.Cain003001.Amount12~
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
        + CpnyId  : ISO20022.Cain003001.PartyIdentification285
        + CpnyDept  : String
        + CpnyNm  : String
    }
    ISO20022.Cain003001.TemporaryServices3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.TemporaryServices3 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.TemporaryServices3 *-- ISO20022.Cain003001.Amount13
    ISO20022.Cain003001.TemporaryServices3 *-- ISO20022.Cain003001.Amount12
    ISO20022.Cain003001.TemporaryServices3 *-- ISO20022.Cain003001.PartyIdentification285
    class ISO20022.Cain003001.TemporaryServicesCharge1Code {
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
    class ISO20022.Cain003001.Terminal7 {
        + CertfctnId  : String
        + Sftwr  : global::System.Collections.Generic.List~ISO20022.Cain003001.Software1~
        + SrlNb  : String
        + OnBrd  : String
        + OffPrmiss  : String
        + Outdr  : String
        + GeogcLctn  : String
        + IntgtnTp  : String
        + TempScrStorg  : String
        + CrdhldrVrfctnCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.CardholderVerificationCapabilities1~
        + MsgCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisplayCapabilities6~
        + OnLineCpblty  : String
        + CardCaptrCpbl  : String
        + MxScrptLngth  : Decimal
        + ApprvlCdLngth  : Decimal
        + OthrPINNtrySctyChrtc  : String
        + PINNtrySctyChrtc  : String
        + PINLngthCpblty  : Decimal
        + WrtgCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.CardWritingCapabilities1~
        + RdngCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.CardReadingCapabilities1~
        + OthrTp  : String
        + Tp  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Id  : String
    }
    ISO20022.Cain003001.Terminal7 *-- ISO20022.Cain003001.Software1
    ISO20022.Cain003001.Terminal7 *-- ISO20022.Cain003001.CardholderVerificationCapabilities1
    ISO20022.Cain003001.Terminal7 *-- ISO20022.Cain003001.DisplayCapabilities6
    ISO20022.Cain003001.Terminal7 *-- ISO20022.Cain003001.CardWritingCapabilities1
    ISO20022.Cain003001.Terminal7 *-- ISO20022.Cain003001.CardReadingCapabilities1
    ISO20022.Cain003001.Terminal7 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.Terminal9 {
        + CertfctnId  : String
        + Sftwr  : global::System.Collections.Generic.List~ISO20022.Cain003001.Software1~
        + SrlNb  : String
        + OnBrd  : String
        + OffPrmiss  : String
        + Outdr  : String
        + GeogcLctn  : String
        + IntgtnTp  : String
        + TempScrStorg  : String
        + CrdhldrVrfctnCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.CardholderVerificationCapabilities1~
        + MsgCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.DisplayCapabilities6~
        + OnLineCpblty  : String
        + CardCaptrCpbl  : String
        + MxScrptLngth  : Decimal
        + ApprvlCdLngth  : Decimal
        + OthrPINNtrySctyChrtc  : String
        + PINNtrySctyChrtc  : String
        + PINLngthCpblty  : Decimal
        + WrtgCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.CardWritingCapabilities1~
        + RdngCpblty  : global::System.Collections.Generic.List~ISO20022.Cain003001.CardReadingCapabilities1~
        + OthrTp  : String
        + Tp  : String
        + AddtlId  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + Id  : String
    }
    ISO20022.Cain003001.Terminal9 *-- ISO20022.Cain003001.Software1
    ISO20022.Cain003001.Terminal9 *-- ISO20022.Cain003001.CardholderVerificationCapabilities1
    ISO20022.Cain003001.Terminal9 *-- ISO20022.Cain003001.DisplayCapabilities6
    ISO20022.Cain003001.Terminal9 *-- ISO20022.Cain003001.CardWritingCapabilities1
    ISO20022.Cain003001.Terminal9 *-- ISO20022.Cain003001.CardReadingCapabilities1
    ISO20022.Cain003001.Terminal9 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.TerminalIntegrationCategory1Code {
        SSLE = 
        MSLE = 
        MPOI = 
    }
    class ISO20022.Cain003001.TerminalType1Code {
        POST = 
        OTHP = 
        OTHN = 
        MPOS = 
        ATMT = 
    }
    class ISO20022.Cain003001.TimeSegment1Code {
        PMAN = 
        AMBN = 
    }
    class ISO20022.Cain003001.Token2 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
    ISO20022.Cain003001.Token2 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.Traceability10 {
        + DtTmOut  : DateTime
        + DtTmIn  : DateTime
        + ShrtNm  : String
        + Ctry  : String
        + Assgnr  : String
        + OthrTp  : String
        + Tp  : String
        + Id  : String
    }
    class ISO20022.Cain003001.Track2Data1Choice {
        + HexBinryVal  : String
        + TxtVal  : String
    }
    class ISO20022.Cain003001.TransactionAmounts3 {
        + DtldAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.DetailedAmount22~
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
    ISO20022.Cain003001.TransactionAmounts3 *-- ISO20022.Cain003001.DetailedAmount22
    class ISO20022.Cain003001.TransactionAttribute2Code {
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
    class ISO20022.Cain003001.TransactionCharacteristics1 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
    ISO20022.Cain003001.TransactionCharacteristics1 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.TransactionIdentification54 {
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
    class ISO20022.Cain003001.TransactionIdentification55 {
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
    class ISO20022.Cain003001.TransactionInitiator1Code {
        CUST = 
        MERC = 
    }
    class ISO20022.Cain003001.TransportType1Code {
        SHIP = 
        RAIL = 
        OTHP = 
        OTHN = 
        BUSS = 
        AIRR = 
    }
    class ISO20022.Cain003001.TravelAgency4 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + TrvlPackg  : global::System.Collections.Generic.List~ISO20022.Cain003001.TravelAgencyPackage2~
        + Ctct  : ISO20022.Cain003001.ContactBusiness1
        + Adr  : ISO20022.Cain003001.Address2
        + ShrtNm  : String
        + Nm  : String
        + IATACd  : String
        + Assgnr  : String
        + Cd  : String
    }
    ISO20022.Cain003001.TravelAgency4 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.TravelAgency4 *-- ISO20022.Cain003001.TravelAgencyPackage2
    ISO20022.Cain003001.TravelAgency4 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.TravelAgency4 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.TravelAgencyPackage2 {
        + Fee  : Decimal
        + InsrncAmt  : Decimal
        + Insrnc  : String
        + CdtCardSlipNb  : String
        + DlvryOrdrNb  : String
        + DataSrc  : String
        + CstmrRef  : global::System.Collections.Generic.List~ISO20022.Cain003001.CustomerReference1~
        + NbInPty  : String
        + Tp  : String
        + RsvatnNb  : String
    }
    ISO20022.Cain003001.TravelAgencyPackage2 *-- ISO20022.Cain003001.CustomerReference1
    class ISO20022.Cain003001.TravelDocument2 {
        + Ctry  : String
        + XprtnDt  : DateTime
        + IssncDt  : DateTime
        + Assgnr  : String
        + Id  : String
        + Form  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.TripLeg3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + LltyPrgrmm  : ISO20022.Cain003001.LoyaltyProgramme4
        + PrcdrId  : String
        + CdtRsnCd  : String
        + Amt  : global::System.Collections.Generic.List~ISO20022.Cain003001.AmountDetails3~
        + Insrnc  : String
        + FairBsisCd  : String
        + NonDrctRouteCd  : String
        + StopOver  : String
        + Drtn  : String
        + Arrvl  : ISO20022.Cain003001.DepartureOrArrival1
        + Dprture  : ISO20022.Cain003001.DepartureOrArrival1
        + SvcClss  : String
        + RouteNb  : String
        + IATACd  : String
        + CrrierCd  : String
        + CrrierNm  : String
        + CmmdtyCd  : String
        + OthrTrnsprtTp  : String
        + TrnsprtTp  : String
        + Doc  : global::System.Collections.Generic.List~ISO20022.Cain003001.DocumentReference1~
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
    ISO20022.Cain003001.TripLeg3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.TripLeg3 *-- ISO20022.Cain003001.LoyaltyProgramme4
    ISO20022.Cain003001.TripLeg3 *-- ISO20022.Cain003001.AmountDetails3
    ISO20022.Cain003001.TripLeg3 *-- ISO20022.Cain003001.DepartureOrArrival1
    ISO20022.Cain003001.TripLeg3 *-- ISO20022.Cain003001.DepartureOrArrival1
    ISO20022.Cain003001.TripLeg3 *-- ISO20022.Cain003001.DocumentReference1
    class ISO20022.Cain003001.TypeOfAmount19Code {
        USGE = 
        OTHP = 
        OTHN = 
        MISC = 
        LNDS = 
        INSU = 
        CONN = 
    }
    class ISO20022.Cain003001.TypeOfAmount21Code {
        MNIF = 
        MXIF = 
        CSIF = 
        FEEA = 
        OTHP = 
        OTHN = 
        FEEP = 
        INTC = 
    }
    class ISO20022.Cain003001.TypeOfAmount22Code {
        RESD = 
        PRXY = 
        MAXI = 
        ESTM = 
        DPST = 
        DFLT = 
        ACTL = 
    }
    class ISO20022.Cain003001.TypeTypeOfAmount23Code {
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
    class ISO20022.Cain003001.UnitOfMeasure10Code {
        MILE = 
        KMET = 
    }
    class ISO20022.Cain003001.UnitOfMeasure1Code {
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
    class ISO20022.Cain003001.UserInterface1Code {
        MRCP = 
        MDSP = 
        CRCP = 
        CDSP = 
    }
    class ISO20022.Cain003001.Vehicle2 {
        + Data  : String
        + NtryMd  : String
        + Tp  : String
    }
    class ISO20022.Cain003001.Vehicle6 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.Vehicle2~
        + OnBrdDgnstcs  : ISO20022.Cain003001.OnBoardDiagnostics1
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
    ISO20022.Cain003001.Vehicle6 *-- ISO20022.Cain003001.Vehicle2
    ISO20022.Cain003001.Vehicle6 *-- ISO20022.Cain003001.OnBoardDiagnostics1
    class ISO20022.Cain003001.VehicleRentalAgreement3 {
        + LltyPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain003001.LoyaltyProgramme5~
        + DscntPrgrmm  : global::System.Collections.Generic.List~ISO20022.Cain003001.Discount3~
        + EstmtdTax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Amount21~
        + Insrnc  : String
        + RntlDtls  : ISO20022.Cain003001.RentalDetails3
        + RntlRate  : global::System.Collections.Generic.List~ISO20022.Cain003001.RentalRate2~
        + TrvlDstnc  : ISO20022.Cain003001.Distance1
        + RegnNb  : String
        + Mdl  : String
        + Make  : String
        + Clss  : String
        + Drtn  : String
        + ChckInTm  : DateTime
        + ChckInDt  : DateTime
        + RtrLctn  : ISO20022.Cain003001.Address2
        + ChckOutTm  : DateTime
        + ChckOutDt  : DateTime
        + PckpLctn  : global::System.Collections.Generic.List~ISO20022.Cain003001.Address2~
        + RntlLctn  : ISO20022.Cain003001.Address2
        + Adjstd  : String
        + Nb  : String
    }
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.LoyaltyProgramme5
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Discount3
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Amount21
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.RentalDetails3
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.RentalRate2
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Distance1
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.VehicleRentalAgreement3 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.VehicleRentalInvoice3 {
        + Tax  : global::System.Collections.Generic.List~ISO20022.Cain003001.Tax41~
        + AddtlAmt  : global::System.Collections.Generic.List~ISO20022.Cain003001.Amount21~
        + Insrnc  : String
        + SummryCmmdtyId  : String
        + Chrg  : global::System.Collections.Generic.List~ISO20022.Cain003001.RentalRate1~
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
        + RtrLctn  : ISO20022.Cain003001.Address2
        + Adjstd  : String
        + NoShow  : String
    }
    ISO20022.Cain003001.VehicleRentalInvoice3 *-- ISO20022.Cain003001.Tax41
    ISO20022.Cain003001.VehicleRentalInvoice3 *-- ISO20022.Cain003001.Amount21
    ISO20022.Cain003001.VehicleRentalInvoice3 *-- ISO20022.Cain003001.RentalRate1
    ISO20022.Cain003001.VehicleRentalInvoice3 *-- ISO20022.Cain003001.Address2
    class ISO20022.Cain003001.VehicleRentalService3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + RntlInvc  : ISO20022.Cain003001.VehicleRentalInvoice3
        + RntlAgrmt  : ISO20022.Cain003001.VehicleRentalAgreement3
        + SummryCmmdtyId  : String
        + LltyPrgrmm  : ISO20022.Cain003001.LoyaltyProgramme4
        + AddtlDrvr  : global::System.Collections.Generic.List~ISO20022.Cain003001.DriverInParty3~
        + PmryDrvr  : ISO20022.Cain003001.DriverInParty3
        + RntrCorpIdrAssgnr  : String
        + RntrCorpIdr  : String
        + RntrCorpNm  : String
        + RntrNm  : String
        + CpnyOthrTp  : String
        + CpnyTp  : String
        + CpnyCtct  : ISO20022.Cain003001.ContactBusiness1
        + CpnyAdr  : ISO20022.Cain003001.Address2
        + CpnyId  : ISO20022.Cain003001.PartyIdentification285
        + CpnyNm  : String
    }
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.VehicleRentalInvoice3
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.VehicleRentalAgreement3
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.LoyaltyProgramme4
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.DriverInParty3
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.DriverInParty3
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.ContactBusiness1
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.Address2
    ISO20022.Cain003001.VehicleRentalService3 *-- ISO20022.Cain003001.PartyIdentification285
    class ISO20022.Cain003001.Verification3Code {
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
    class ISO20022.Cain003001.Verification6 {
        + RsltDtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + OthrRslt  : String
        + Rslt  : String
        + OthrNtty  : String
        + Ntty  : String
        + PINData  : ISO20022.Cain003001.PINData1
        + Data  : global::System.Collections.Generic.List~ISO20022.Cain003001.VerificationValue1~
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain003001.Verification6 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Verification6 *-- ISO20022.Cain003001.PINData1
    ISO20022.Cain003001.Verification6 *-- ISO20022.Cain003001.VerificationValue1
    class ISO20022.Cain003001.Verification7 {
        + AddtlInf  : String
        + RsltDtls  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
        + OthrRslt  : String
        + Rslt  : String
        + OthrNtty  : String
        + Ntty  : String
        + SubTp  : String
        + OthrTp  : String
        + Tp  : String
    }
    ISO20022.Cain003001.Verification7 *-- ISO20022.Cain003001.AdditionalData1
    class ISO20022.Cain003001.VerificationEntity2Code {
        ICCA = 
        CDAD = 
        OTHP = 
        OTHN = 
        ISSR = 
        AGNT = 
        ACQR = 
        MERC = 
    }
    class ISO20022.Cain003001.VerificationValue1 {
        + VldtyEndTm  : DateTime
        + VldtyEndDt  : DateTime
        + DtTm  : DateTime
        + HexBinryVal  : String
        + BinryVal  : String
        + TxtVal  : String
        + Nm  : String
    }
    class ISO20022.Cain003001.Wallet3 {
        + AddtlData  : global::System.Collections.Generic.List~ISO20022.Cain003001.AdditionalData1~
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
        + Prvdr  : ISO20022.Cain003001.PartyIdentification285
    }
    ISO20022.Cain003001.Wallet3 *-- ISO20022.Cain003001.AdditionalData1
    ISO20022.Cain003001.Wallet3 *-- ISO20022.Cain003001.PartyIdentification285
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

## Value ISO20022.Cain003001.AccountBalance3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Bal|global::System.Collections.Generic.List<ISO20022.Cain003001.Balance29>||XmlElement()||
|+|AcctTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Bal""",Bal),validList("""Bal""",Bal),validElement(Bal),validPattern("""AcctTp""",AcctTp,"""[0-9A-Z]{2,2}"""))|

---

## Value ISO20022.Cain003001.AccountDetails4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Tp""",Tp,"""[0-9A-Z]{2,2}"""))|

---

## Value ISO20022.Cain003001.Action16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertId|String||XmlElement()||
|+|Sgntr|String||XmlElement()||
|+|Lang|String||XmlElement()||
|+|Cntt|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|OthrFrmt|String||XmlElement()||
|+|Frmt|String||XmlElement()||
|+|Ctct|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|DstnAdr|String||XmlElement()||
|+|OthrDstnTp|String||XmlElement()||
|+|DstnTp|String||XmlElement()||
|+|OthrDstn|String||XmlElement()||
|+|Dstn|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,3}"""),validList("""Cntt""",Cntt),validElement(Cntt),validElement(Ctct))|

---

## Enum ISO20022.Cain003001.ActionDestination1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POFS|Int32||XmlEnum("""POFS""")||
||PECR|Int32||XmlEnum("""PECR""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MOBL|Int32||XmlEnum("""MOBL""")||
||FILE|Int32||XmlEnum("""FILE""")||

---

## Enum ISO20022.Cain003001.ActionType14Code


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

## Enum ISO20022.Cain003001.ActionType8Code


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

## Value ISO20022.Cain003001.AddendumData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData2>||XmlElement()||
|+|TempSvcs|global::System.Collections.Generic.List<ISO20022.Cain003001.TemporaryServices3>||XmlElement()||
|+|TelecomSvcs|ISO20022.Cain003001.TelecomServices3||XmlElement()||
|+|ShppgData|ISO20022.Cain003001.ShippingData3||XmlElement()||
|+|Ldgg|global::System.Collections.Generic.List<ISO20022.Cain003001.Lodging4>||XmlElement()||
|+|VhclRntl|global::System.Collections.Generic.List<ISO20022.Cain003001.VehicleRentalService3>||XmlElement()||
|+|PssngrTrnsprt|ISO20022.Cain003001.PassengerTransport3||XmlElement()||
|+|TrvlAgcy|global::System.Collections.Generic.List<ISO20022.Cain003001.TravelAgency4>||XmlElement()||
|+|Invc|ISO20022.Cain003001.Invoice3||XmlElement()||
|+|Fleet|ISO20022.Cain003001.FleetData6||XmlElement()||
|+|Sale|ISO20022.Cain003001.Sale3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""TempSvcs""",TempSvcs),validElement(TempSvcs),validElement(TelecomSvcs),validElement(ShppgData),validList("""Ldgg""",Ldgg),validElement(Ldgg),validList("""VhclRntl""",VhclRntl),validElement(VhclRntl),validElement(PssngrTrnsprt),validList("""TrvlAgcy""",TrvlAgcy),validElement(TrvlAgcy),validElement(Invc),validElement(Fleet),validElement(Sale))|

---

## Enum ISO20022.Cain003001.AddendumTaxType3Code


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

## Value ISO20022.Cain003001.AdditionalAmounts4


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

## Value ISO20022.Cain003001.AdditionalData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.AdditionalData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtls""",Dtls),validElement(Dtls))|

---

## Value ISO20022.Cain003001.AdditionalFee3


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

## Value ISO20022.Cain003001.AdditionalInformation31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|String||XmlElement()||
|+|AlphaNmrc|String||XmlElement()||
|+|Nmrc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Nmrc""",Nmrc,"""[0-9]{1,35}"""))|

---

## Value ISO20022.Cain003001.AdditionalRiskData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.AdditionalService2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SvcDtl|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|OthrRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SvcDtl""",SvcDtl),validElement(SvcDtl))|

---

## Enum ISO20022.Cain003001.AdditionalServiceResult1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERF|Int32||XmlEnum("""PERF""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NOSP|Int32||XmlEnum("""NOSP""")||
||NOPF|Int32||XmlEnum("""NOPF""")||

---

## Enum ISO20022.Cain003001.AdditionalServiceType2Code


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

## Value ISO20022.Cain003001.Address2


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

## Value ISO20022.Cain003001.Adjustment13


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

## Value ISO20022.Cain003001.Adjustment14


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

## Enum ISO20022.Cain003001.Algorithm13Code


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

## Enum ISO20022.Cain003001.Algorithm20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cain003001.Algorithm23Code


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

## Enum ISO20022.Cain003001.Algorithm5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HS51|Int32||XmlEnum("""HS51""")||
||HS38|Int32||XmlEnum("""HS38""")||
||HS25|Int32||XmlEnum("""HS25""")||

---

## Enum ISO20022.Cain003001.Algorithm7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RSAO|Int32||XmlEnum("""RSAO""")||
||ERSA|Int32||XmlEnum("""ERSA""")||

---

## Enum ISO20022.Cain003001.Algorithm8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MGF1|Int32||XmlEnum("""MGF1""")||

---

## Value ISO20022.Cain003001.AlgorithmIdentification25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain003001.Parameter7||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain003001.AlgorithmIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|String||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.AlgorithmIdentification27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain003001.Parameter13||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain003001.AlgorithmIdentification28


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Param|ISO20022.Cain003001.Parameter14||XmlElement()||
|+|Algo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Param))|

---

## Value ISO20022.Cain003001.Amount12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Hrs|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Hrs""",Hrs,"""[0-9]{1,6}"""))|

---

## Value ISO20022.Cain003001.Amount13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|Decimal||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Amount21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CstmrNtfd|String||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Amount22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Desc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax))|

---

## Value ISO20022.Cain003001.Amount23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.AmountDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax))|

---

## Value ISO20022.Cain003001.AncillaryPurchase3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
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

## Enum ISO20022.Cain003001.AttestationValue1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NHON|Int32||XmlEnum("""NHON""")||
||NCLA|Int32||XmlEnum("""NCLA""")||
||HONO|Int32||XmlEnum("""HONO""")||
||CLAI|Int32||XmlEnum("""CLAI""")||

---

## Enum ISO20022.Cain003001.AttributeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CATT|Int32||XmlEnum("""CATT""")||
||OUAT|Int32||XmlEnum("""OUAT""")||
||OATT|Int32||XmlEnum("""OATT""")||
||LATT|Int32||XmlEnum("""LATT""")||
||CNAT|Int32||XmlEnum("""CNAT""")||

---

## Value ISO20022.Cain003001.AuthorisedAmount2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Authority1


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

## Value ISO20022.Cain003001.Balance29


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

## Enum ISO20022.Cain003001.BalanceType15Code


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

## Value ISO20022.Cain003001.BatchManagementInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgChcksmInptVal|String||XmlElement()||
|+|MsgSeqNb|String||XmlElement()||
|+|BtchId|String||XmlElement()||
|+|ColltnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MsgSeqNb""",MsgSeqNb,"""[0-9]{1,15}"""))|

---

## Enum ISO20022.Cain003001.BytePadding1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RAND|Int32||XmlEnum("""RAND""")||
||NULL|Int32||XmlEnum("""NULL""")||
||NULG|Int32||XmlEnum("""NULG""")||
||NUL8|Int32||XmlEnum("""NUL8""")||
||LNGT|Int32||XmlEnum("""LNGT""")||

---

## Enum ISO20022.Cain003001.CarRentalActivity1Code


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

## Enum ISO20022.Cain003001.CarRentalServiceType2Code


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

## Value ISO20022.Cain003001.CardData11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|PrtflIdr|String||XmlElement()||
|+|PdctSubTp|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|PANAcctRg|String||XmlElement()||
|+|PmtAcctRef|String||XmlElement()||
|+|Trck3|String||XmlElement()||
|+|Trck2|ISO20022.Cain003001.Track2Data1Choice||XmlElement()||
|+|Trck1|String||XmlElement()||
|+|SvcCd|String||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PrtctdPAN|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Ctry""",Ctry,"""[0-9]{3,3}"""),validPattern("""PANAcctRg""",PANAcctRg,"""[0-9]{1,19}"""),validElement(Trck2),validPattern("""SvcCd""",SvcCd,"""[0-9]{3}"""),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3}"""),validPattern("""PAN""",PAN,"""[0-9]{1,19}"""))|

---

## Value ISO20022.Cain003001.CardData13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlCardData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|PrtflIdr|String||XmlElement()||
|+|PdctSubTp|String||XmlElement()||
|+|PdctTp|String||XmlElement()||
|+|CtryCd|String||XmlElement()||
|+|PANAcctRg|String||XmlElement()||
|+|PmtAcctRef|String||XmlElement()||
|+|Trck2|ISO20022.Cain003001.Track2Data1Choice||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|FctvDt|String||XmlElement()||
|+|CardSeqNb|String||XmlElement()||
|+|PrtctdPAN|String||XmlElement()||
|+|PAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlCardData""",AddtlCardData),validElement(AddtlCardData),validPattern("""CtryCd""",CtryCd,"""[0-9]{3,3}"""),validPattern("""PANAcctRg""",PANAcctRg,"""[0-9]{1,19}"""),validElement(Trck2),validPattern("""CardSeqNb""",CardSeqNb,"""[0-9]{2,3}"""),validPattern("""PAN""",PAN,"""[0-9]{1,19}"""))|

---

## Enum ISO20022.Cain003001.CardDataReading10Code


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

## Enum ISO20022.Cain003001.CardDataReading5Code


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

## Enum ISO20022.Cain003001.CardDataReading9Code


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

## Enum ISO20022.Cain003001.CardDataWriting1Code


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

## Enum ISO20022.Cain003001.CardDepositType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CASH|Int32||XmlEnum("""CASH""")||
||CHEC|Int32||XmlEnum("""CHEC""")||
||ENVL|Int32||XmlEnum("""ENVL""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||

---

## Value ISO20022.Cain003001.CardReadingCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCpblty|String||XmlElement()||
|+|Cpblty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.CardWritingCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCpblty|String||XmlElement()||
|+|Cpblty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Cardholder22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain003001.LocalData13||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|HghVal|String||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|CtctInf|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|Id|global::System.Collections.Generic.List<ISO20022.Cain003001.Credentials3>||XmlElement()||
|+|Nm|ISO20022.Cain003001.CardholderName3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(CtctInf),validElement(Adr),validList("""Id""",Id),validElement(Id),validElement(Nm))|

---

## Value ISO20022.Cain003001.CardholderName2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.CardholderName3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastNm|String||XmlElement()||
|+|MddlNm|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.CardholderVerificationCapabilities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrCpblty|String||XmlElement()||
|+|Cpblty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.CardholderVerificationCapability5Code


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

## Value ISO20022.Cain003001.CertificateIssuer1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RltvDstngshdNm|global::System.Collections.Generic.List<ISO20022.Cain003001.RelativeDistinguishedName1>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RltvDstngshdNm""",RltvDstngshdNm),validList("""RltvDstngshdNm""",RltvDstngshdNm),validElement(RltvDstngshdNm))|

---

## Enum ISO20022.Cain003001.CompanyAssigner2Code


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

## Value ISO20022.Cain003001.ContactBusiness1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,2}"""),validPattern("""Fax""",Fax,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""TollFreePhne""",TollFreePhne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""PrprtyPhne""",PrprtyPhne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""),validPattern("""Phne""",Phne,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""))|

---

## Value ISO20022.Cain003001.ContactPersonal1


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

## Value ISO20022.Cain003001.ContentInformationType41


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MAC|String||XmlElement()||
|+|MACData|ISO20022.Cain003001.MACData1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MAC""",MAC,"""([0-9A-F][0-9A-F]){1,8}"""),validElement(MACData))|

---

## Enum ISO20022.Cain003001.ContentType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AUTH|Int32||XmlEnum("""AUTH""")||
||DGST|Int32||XmlEnum("""DGST""")||
||EVLP|Int32||XmlEnum("""EVLP""")||
||SIGN|Int32||XmlEnum("""SIGN""")||
||DATA|Int32||XmlEnum("""DATA""")||

---

## Enum ISO20022.Cain003001.ContentType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IFSE|Int32||XmlEnum("""IFSE""")||
||EVLP|Int32||XmlEnum("""EVLP""")||

---

## Value ISO20022.Cain003001.Context19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|RctDstn|String||XmlElement()||
|+|RctTp|global::System.Collections.Generic.List<String>||XmlElement()||
|+|RctReq|String||XmlElement()||
|+|OthrGoodAndSvcDlvrySchdl|String||XmlElement()||
|+|GoodAndSvcDlvrySchdl|String||XmlElement()||
|+|OthrGoodAndSvcDlvryChanl|String||XmlElement()||
|+|GoodAndSvcDlvryChanl|String||XmlElement()||
|+|GoodAndSvcsOthrSubTp|String||XmlElement()||
|+|GoodAndSvcsSubTp|String||XmlElement()||
|+|GoodsAndSvcsTp|String||XmlElement()||
|+|SaleRefNb|String||XmlElement()||
|+|ECRId|String||XmlElement()||
|+|DtAntcptd|DateTime||XmlElement()||
|+|CaptrDt|DateTime||XmlElement()||
|+|AuthntcnOutg|String||XmlElement()||
|+|MgntcStrpFllbck|String||XmlElement()||
|+|OthrICCFllbckRsnCd|String||XmlElement()||
|+|ICCFllbckRsnCd|String||XmlElement()||
|+|ICCFllbck|String||XmlElement()||
|+|PINNtryBpss|String||XmlElement()||
|+|PINPadInprtv|String||XmlElement()||
|+|PmtCrdntlMrchntRltsh|String||XmlElement()||
|+|StorgLctn|String||XmlElement()||
|+|TempScrCardDataReusd|String||XmlElement()||
|+|OthrSctyChrtcs|String||XmlElement()||
|+|SctyChrtcs|global::System.Collections.Generic.List<String>||XmlElement()||
|+|PrtlApprvlSpprtd|String||XmlElement()||
|+|SpltPmt|String||XmlElement()||
|+|PrtlShipmnt|String||XmlElement()||
|+|DfrrdDlvry|String||XmlElement()||
|+|LatePresntmnt|String||XmlElement()||
|+|DelydAuthstn|String||XmlElement()||
|+|ReSubmissn|String||XmlElement()||
|+|Reauthstn|String||XmlElement()||
|+|NoShow|String||XmlElement()||
|+|DelydChrgs|String||XmlElement()||
|+|TxInitr|String||XmlElement()||
|+|CstmrCnsnt|String||XmlElement()||
|+|FnlAuthstn|String||XmlElement()||
|+|MOTOCd|String||XmlElement()||
|+|EComrcData|global::System.Collections.Generic.List<ISO20022.Cain003001.ECommerceData1>||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""EComrcData""",EComrcData),validElement(EComrcData),validPattern("""UattnddLvlCtgy""",UattnddLvlCtgy,"""[0-9]{1,35}"""),validPattern("""MrchntCtgyCd""",MrchntCtgyCd,"""[0-9]{4,4}"""))|

---

## Enum ISO20022.Cain003001.CorporateTaxType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CORP|Int32||XmlEnum("""CORP""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||SMBS|Int32||XmlEnum("""SMBS""")||

---

## Value ISO20022.Cain003001.Credentials3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|ISO20022.Cain003001.Authority1||XmlElement()||
|+|XpryDt|String||XmlElement()||
|+|Val|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Assgnr))|

---

## Enum ISO20022.Cain003001.CreditDebit3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Cain003001.Customer4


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AuthrsdCtctPhneNb""",AuthrsdCtctPhneNb,"""\+[0-9]{1,3}-[0-9()+\-]{1,30}"""))|

---

## Value ISO20022.Cain003001.Customer9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctct|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|Age|String||XmlElement()||
|+|CstmrFileRefNb|String||XmlElement()||
|+|Id|ISO20022.Cain003001.Credentials3||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ctct),validElement(Adr),validPattern("""Age""",Age,"""[0-9]{1,2}"""),validElement(Id))|

---

## Enum ISO20022.Cain003001.CustomerAssigner1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TRAY|Int32||XmlEnum("""TRAY""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ONFL|Int32||XmlEnum("""ONFL""")||
||CUST|Int32||XmlEnum("""CUST""")||
||CRCY|Int32||XmlEnum("""CRCY""")||
||AUTH|Int32||XmlEnum("""AUTH""")||

---

## Value ISO20022.Cain003001.CustomerDevice5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Prvdr|String||XmlElement()||
|+|OprgSysBld|String||XmlElement()||
|+|OprgSysVrsn|String||XmlElement()||
|+|OthrOprgSysTp|String||XmlElement()||
|+|OprgSysTp|String||XmlElement()||
|+|OprgSysId|String||XmlElement()||
|+|DvcId|global::System.Collections.Generic.List<ISO20022.Cain003001.DeviceIdentification1>||XmlElement()||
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

## Enum ISO20022.Cain003001.CustomerDeviceType2Code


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

## Value ISO20022.Cain003001.CustomerReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtl|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.CustomerType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CPNY|Int32||XmlEnum("""CPNY""")||
||CSMR|Int32||XmlEnum("""CSMR""")||

---

## Value ISO20022.Cain003001.DateTime2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DepartureOrArrival1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Lctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DepartureOrArrival2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|RouteNb|String||XmlElement()||
|+|CrrierCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""RouteNb""",RouteNb,"""[0-9]{1,35}"""))|

---

## Value ISO20022.Cain003001.DepositDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CdtDbt|String||XmlElement()||
|+|Amt|Decimal||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DetailedAmount22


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

## Value ISO20022.Cain003001.DeviceIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.DeviceIdentificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SENU|Int32||XmlEnum("""SENU""")||
||SEID|Int32||XmlEnum("""SEID""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||IMEI|Int32||XmlEnum("""IMEI""")||

---

## Value ISO20022.Cain003001.Discount3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DisplayCapabilities6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblLang|global::System.Collections.Generic.List<String>||XmlElement()||
|+|LineWidth|Decimal||XmlElement()||
|+|NbOfLines|Decimal||XmlElement()||
|+|AvlblFrmt|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Dstn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DisputeData4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|ChrgbckElgblty|String||XmlElement()||
|+|RjctRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|DcmnttnSts|String||XmlElement()||
|+|Ref|global::System.Collections.Generic.List<ISO20022.Cain003001.DisputeReference1>||XmlElement()||
|+|Prtl|String||XmlElement()||
|+|Sts|String||XmlElement()||
|+|Cond|String||XmlElement()||
|+|Cycl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Ref""",Ref),validElement(Ref),validPattern("""Cycl""",Cycl,"""[0-9]"""))|

---

## Value ISO20022.Cain003001.DisputeDocumentation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|OthrFrmt|String||XmlElement()||
|+|Frmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DisputeIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.DisputeReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DsptId|global::System.Collections.Generic.List<ISO20022.Cain003001.DisputeIdentification1>||XmlElement()||
|+|OthrAssgnrNtty|String||XmlElement()||
|+|AssgnrNtty|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""DsptId""",DsptId),validList("""DsptId""",DsptId),validElement(DsptId))|

---

## Value ISO20022.Cain003001.Distance1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|FreeDstnc|String||XmlElement()||
|+|TtlDstnc|String||XmlElement()||
|+|OdmtrRtr|String||XmlElement()||
|+|OdmtrStart|String||XmlElement()||
|+|UnitOfMeasr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FreeDstnc""",FreeDstnc,"""[0-9]{1,10}"""),validPattern("""TtlDstnc""",TtlDstnc,"""[0-9]{1,10}"""),validPattern("""OdmtrRtr""",OdmtrRtr,"""[0-9]{1,10}"""),validPattern("""OdmtrStart""",OdmtrStart,"""[0-9]{1,10}"""))|

---

## Type ISO20022.Cain003001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInitn|ISO20022.Cain003001.FinancialInitiationV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInitn))|

---

## Value ISO20022.Cain003001.DocumentReference1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Driver3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|ISO20022.Cain003001.AdditionalData1||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.TravelDocument2>||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""LicCtrySubDvsnMnr""",LicCtrySubDvsnMnr,"""[A-Z]{2,3}"""),validPattern("""LicCtrySubDvsnMjr""",LicCtrySubDvsnMjr,"""[A-Z]{2,3}"""),validPattern("""LicCtry""",LicCtry,"""[A-Z]{2,3}"""))|

---

## Value ISO20022.Cain003001.DriverInParty3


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
|+|DrvrCrdntl|global::System.Collections.Generic.List<ISO20022.Cain003001.TravelDocument2>||XmlElement()||
|+|Age|String||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|Ctct|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LicCtrySubDvsnMnr""",LicCtrySubDvsnMnr,"""[A-Z]{2,3}"""),validPattern("""LicCtrySubDvsnMjr""",LicCtrySubDvsnMjr,"""[A-Z]{2,3}"""),validPattern("""LicCtry""",LicCtry,"""[A-Z]{2,3}"""),validList("""DrvrCrdntl""",DrvrCrdntl),validElement(DrvrCrdntl),validPattern("""Age""",Age,"""[0-9]{1,2}"""),validElement(Ctct),validElement(Adr))|

---

## Value ISO20022.Cain003001.ECommerceData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.EncryptedContent8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdDataElmt|global::System.Collections.Generic.List<ISO20022.Cain003001.EncryptedDataElement2>||XmlElement()||
|+|CnttNcrptnAlgo|ISO20022.Cain003001.AlgorithmIdentification25||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""NcrptdDataElmt""",NcrptdDataElmt),validList("""NcrptdDataElmt""",NcrptdDataElmt),validElement(NcrptdDataElmt),validElement(CnttNcrptnAlgo))|

---

## Value ISO20022.Cain003001.EncryptedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdElmt|global::System.Collections.Generic.List<ISO20022.Cain003001.EncryptedDataElement2>||XmlElement()||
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

## Value ISO20022.Cain003001.EncryptedData2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinry|String||XmlElement()||
|+|Binry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinry""",HexBinry,"""([0-9A-F][0-9A-F]){1,9999}"""),validChoice(HexBinry,Binry))|

---

## Value ISO20022.Cain003001.EncryptedDataElement2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrClearTxtFrmt|String||XmlElement()||
|+|ClearTxtFrmt|String||XmlElement()||
|+|Data|ISO20022.Cain003001.EncryptedData2Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Data))|

---

## Enum ISO20022.Cain003001.EncryptedDataFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||HEXF|Int32||XmlEnum("""HEXF""")||
||EBCD|Int32||XmlEnum("""EBCD""")||
||BINF|Int32||XmlEnum("""BINF""")||
||ASCI|Int32||XmlEnum("""ASCI""")||

---

## Enum ISO20022.Cain003001.EncryptionFormat3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CBCE|Int32||XmlEnum("""CBCE""")||
||CTCE|Int32||XmlEnum("""CTCE""")||
||TR31|Int32||XmlEnum("""TR31""")||
||TR34|Int32||XmlEnum("""TR34""")||

---

## Enum ISO20022.Cain003001.Endpoint1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||ORIG|Int32||XmlEnum("""ORIG""")||
||DEST|Int32||XmlEnum("""DEST""")||

---

## Value ISO20022.Cain003001.EnvelopedData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdCntt|ISO20022.Cain003001.EncryptedContent8||XmlElement()||
|+|Rcpt|global::System.Collections.Generic.List<ISO20022.Cain003001.Recipient7Choice>||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdCntt),validRequired("""Rcpt""",Rcpt),validList("""Rcpt""",Rcpt),validElement(Rcpt))|

---

## Value ISO20022.Cain003001.ErrorDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DataElmtInErr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Cd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.ExchangeRateAgreementType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SPOT|Int32||XmlEnum("""SPOT""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NORM|Int32||XmlEnum("""NORM""")||
||FWCT|Int32||XmlEnum("""FWCT""")||

---

## Value ISO20022.Cain003001.ExchangeRateInformation5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateLckApld|String||XmlElement()||
|+|RateLckElgbl|String||XmlElement()||
|+|RateLckReqd|String||XmlElement()||
|+|OthrAgrmtTp|String||XmlElement()||
|+|AgrmtTp|String||XmlElement()||
|+|OthrRateTp|String||XmlElement()||
|+|RateTp|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|BaseCcyCd|String||XmlElement()||
|+|CntrCcyCd|String||XmlElement()||
|+|OthrEndPt|String||XmlElement()||
|+|EndPt|String||XmlElement()||
|+|Tm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
|+|Prvdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""BaseCcyCd""",BaseCcyCd,"""[0-9]{3,3}"""),validPattern("""CntrCcyCd""",CntrCcyCd,"""[0-9]{3,3}"""))|

---

## Enum ISO20022.Cain003001.ExchangeRateType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGRD|Int32||XmlEnum("""AGRD""")||
||BUYR|Int32||XmlEnum("""BUYR""")||
||MIDL|Int32||XmlEnum("""MIDL""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||SELL|Int32||XmlEnum("""SELL""")||

---

## Value ISO20022.Cain003001.Exemption2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnNotHnrd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.Exemption2Code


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

## Entity ISO20022.Cain003001.FinancialInitiationV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Cain003001.ContentInformationType41||XmlElement()||
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Cain003001.SupplementaryData1>||XmlElement()||
|#|PrtctdData|global::System.Collections.Generic.List<ISO20022.Cain003001.ProtectedData2>||XmlElement()||
|#|StrngCstmrAuthntcn|ISO20022.Cain003001.StrongCustomerAuthentication2||XmlElement()||
|#|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData2>||XmlElement()||
|#|AdddmData|ISO20022.Cain003001.AddendumData6||XmlElement()||
|#|OrgnlTx|ISO20022.Cain003001.OriginalTransaction3||XmlElement()||
|#|PrcgRslt|ISO20022.Cain003001.ProcessingResult27||XmlElement()||
|#|Dcmnttn|global::System.Collections.Generic.List<ISO20022.Cain003001.DisputeDocumentation1>||XmlElement()||
|#|DsptData|global::System.Collections.Generic.List<ISO20022.Cain003001.DisputeData4>||XmlElement()||
|#|Rcncltn|ISO20022.Cain003001.Reconciliation4||XmlElement()||
|#|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalFee3>||XmlElement()||
|#|SttlmSvc|ISO20022.Cain003001.SettlementService5||XmlElement()||
|#|Jursdctn|ISO20022.Cain003001.Jurisdiction2||XmlElement()||
|#|DpstDtls|global::System.Collections.Generic.List<ISO20022.Cain003001.DepositDetails3>||XmlElement()||
|#|FndsSvcs|ISO20022.Cain003001.FundingService3||XmlElement()||
|#|AddtlSvc|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalService2>||XmlElement()||
|#|AcctBal|global::System.Collections.Generic.List<ISO20022.Cain003001.AccountBalance3>||XmlElement()||
|#|Instlmt|ISO20022.Cain003001.Instalment6||XmlElement()||
|#|SpclPrgrmmQlfctn|global::System.Collections.Generic.List<ISO20022.Cain003001.SpecialProgrammeQualification2>||XmlElement()||
|#|Rsk|global::System.Collections.Generic.List<ISO20022.Cain003001.RiskContext3>||XmlElement()||
|#|Vrfctn|global::System.Collections.Generic.List<ISO20022.Cain003001.Verification6>||XmlElement()||
|#|Cstmr|ISO20022.Cain003001.Customer4||XmlElement()||
|#|Crdhldr|ISO20022.Cain003001.Cardholder22||XmlElement()||
|#|Wllt|ISO20022.Cain003001.Wallet3||XmlElement()||
|#|CstmrDvc|ISO20022.Cain003001.CustomerDevice5||XmlElement()||
|#|Tkn|ISO20022.Cain003001.Token2||XmlElement()||
|#|Pyee|ISO20022.Cain003001.PartyIdentification287||XmlElement()||
|#|Pyer|ISO20022.Cain003001.PartyIdentification287||XmlElement()||
|#|ICCRltdData|String||XmlElement()||
|#|Cntxt|ISO20022.Cain003001.Context19||XmlElement()||
|#|POICmpnt|global::System.Collections.Generic.List<ISO20022.Cain003001.PointOfInteractionComponent16>||XmlElement()||
|#|Termnl|ISO20022.Cain003001.Terminal7||XmlElement()||
|#|Accptr|ISO20022.Cain003001.PartyIdentification288||XmlElement()||
|#|OrgnlDataElmts|ISO20022.Cain003001.OriginalDataElements3||XmlElement()||
|#|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalAmounts4>||XmlElement()||
|#|TxAmts|ISO20022.Cain003001.TransactionAmounts3||XmlElement()||
|#|XchgRate|global::System.Collections.Generic.List<ISO20022.Cain003001.ExchangeRateInformation5>||XmlElement()||
|#|ConvsDtTm|ISO20022.Cain003001.DateTime2||XmlElement()||
|#|TxId|ISO20022.Cain003001.TransactionIdentification55||XmlElement()||
|#|Prgrmm|ISO20022.Cain003001.ProgrammeMode4||XmlElement()||
|#|Dstn|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|#|Issr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|#|Rcvr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|#|AcctTo|ISO20022.Cain003001.AccountDetails4||XmlElement()||
|#|AcctFr|ISO20022.Cain003001.AccountDetails4||XmlElement()||
|#|Card|ISO20022.Cain003001.CardData11||XmlElement()||
|#|Sndr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|#|Acqrr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|#|Orgtr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|#|TxChrtcs|ISO20022.Cain003001.TransactionCharacteristics1||XmlElement()||
|#|Hdr|ISO20022.Cain003001.Header71||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""PrtctdData""",PrtctdData),validElement(PrtctdData),validElement(StrngCstmrAuthntcn),validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(AdddmData),validElement(OrgnlTx),validElement(PrcgRslt),validList("""Dcmnttn""",Dcmnttn),validElement(Dcmnttn),validList("""DsptData""",DsptData),validElement(DsptData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""DpstDtls""",DpstDtls),validElement(DpstDtls),validElement(FndsSvcs),validList("""AddtlSvc""",AddtlSvc),validElement(AddtlSvc),validList("""AcctBal""",AcctBal),validElement(AcctBal),validElement(Instlmt),validList("""SpclPrgrmmQlfctn""",SpclPrgrmmQlfctn),validElement(SpclPrgrmmQlfctn),validList("""Rsk""",Rsk),validElement(Rsk),validList("""Vrfctn""",Vrfctn),validElement(Vrfctn),validElement(Cstmr),validElement(Crdhldr),validElement(Wllt),validElement(CstmrDvc),validElement(Tkn),validElement(Pyee),validElement(Pyer),validPattern("""ICCRltdData""",ICCRltdData,"""([0-9A-F][0-9A-F]){1,10000)  """),validElement(Cntxt),validList("""POICmpnt""",POICmpnt),validElement(POICmpnt),validElement(Termnl),validElement(Accptr),validElement(OrgnlDataElmts),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(TxAmts),validList("""XchgRate""",XchgRate),validElement(XchgRate),validElement(ConvsDtTm),validElement(TxId),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(AcctTo),validElement(AcctFr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(TxChrtcs),validElement(Hdr))|

---

## Value ISO20022.Cain003001.FinancialInstitution8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain003001.LocalData10||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|URL|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validElement(Adr))|

---

## Value ISO20022.Cain003001.FleetData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain003001.FleetLineItem5>||XmlElement()||
|+|AddtlNtrdData|ISO20022.Cain003001.AdditionalInformation31||XmlElement()||
|+|TxRltdData|global::System.Collections.Generic.List<ISO20022.Cain003001.FleetTransactionDetail1>||XmlElement()||
|+|LclAmnty|global::System.Collections.Generic.List<ISO20022.Cain003001.LocalAmenity1>||XmlElement()||
|+|TripDlvryTcktNb|String||XmlElement()||
|+|TripCtrlNb|String||XmlElement()||
|+|TripBllgId|String||XmlElement()||
|+|TripInvcNb|String||XmlElement()||
|+|TripWorkOrdr|String||XmlElement()||
|+|TripJobNb|String||XmlElement()||
|+|TripNb|String||XmlElement()||
|+|AgtFuelPrmptCd|String||XmlElement()||
|+|CardFuelPrmptCd|Decimal||XmlElement()||
|+|DrvrOrVhclCard|ISO20022.Cain003001.PlainCardData23||XmlElement()||
|+|Vhcl|ISO20022.Cain003001.Vehicle6||XmlElement()||
|+|Drvr|ISO20022.Cain003001.Driver3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validElement(AddtlNtrdData),validList("""TxRltdData""",TxRltdData),validElement(TxRltdData),validList("""LclAmnty""",LclAmnty),validElement(LclAmnty),validElement(DrvrOrVhclCard),validElement(Vhcl),validElement(Drvr))|

---

## Value ISO20022.Cain003001.FleetLineItem5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmtInclgTax|Decimal||XmlElement()||
|+|TtlAmtExclgTax|Decimal||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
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

## Enum ISO20022.Cain003001.FleetPurchaseType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FANF|Int32||XmlEnum("""FANF""")||
||NONF|Int32||XmlEnum("""NONF""")||
||FUEL|Int32||XmlEnum("""FUEL""")||

---

## Enum ISO20022.Cain003001.FleetServiceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLSV|Int32||XmlEnum("""FLSV""")||
||HSDI|Int32||XmlEnum("""HSDI""")||
||SLSV|Int32||XmlEnum("""SLSV""")||

---

## Value ISO20022.Cain003001.FleetTransactionDetail1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TaxTtl|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|DscntTtlNonFuelAmt|Decimal||XmlElement()||
|+|DscntTtlFuelAmt|Decimal||XmlElement()||
|+|DscntTtlAmt|Decimal||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|PurchsTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TaxTtl""",TaxTtl),validElement(TaxTtl))|

---

## Enum ISO20022.Cain003001.Frequency12Code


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

## Enum ISO20022.Cain003001.Frequency18Code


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

## Value ISO20022.Cain003001.FundingService3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClmAssgnr|String||XmlElement()||
|+|ClmCrdntls|String||XmlElement()||
|+|FndgSrc|global::System.Collections.Generic.List<ISO20022.Cain003001.FundingSource4>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|BizPurp|String||XmlElement()||
|+|Ref|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Prvdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FndgSrc""",FndgSrc),validElement(FndgSrc))|

---

## Value ISO20022.Cain003001.FundingSource4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.FundingSourceType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||LOYT|Int32||XmlEnum("""LOYT""")||
||LCDT|Int32||XmlEnum("""LCDT""")||
||PRPD|Int32||XmlEnum("""PRPD""")||
||CHQE|Int32||XmlEnum("""CHQE""")||
||CURR|Int32||XmlEnum("""CURR""")||
||DBAC|Int32||XmlEnum("""DBAC""")||
||EPRS|Int32||XmlEnum("""EPRS""")||
||CDBT|Int32||XmlEnum("""CDBT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||
||CASH|Int32||XmlEnum("""CASH""")||
||UVRL|Int32||XmlEnum("""UVRL""")||
||SVNG|Int32||XmlEnum("""SVNG""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Value ISO20022.Cain003001.GenericIdentification183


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

## Enum ISO20022.Cain003001.GoodAndServiceDeliveryChannel1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCSA|Int32||XmlEnum("""SCSA""")||
||SCBA|Int32||XmlEnum("""SCBA""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NDEL|Int32||XmlEnum("""NDEL""")||
||PULC|Int32||XmlEnum("""PULC""")||
||EDEL|Int32||XmlEnum("""EDEL""")||

---

## Enum ISO20022.Cain003001.GoodAndServiceDeliverySchedule1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TDDL|Int32||XmlEnum("""TDDL""")||
||SDDL|Int32||XmlEnum("""SDDL""")||
||ONDL|Int32||XmlEnum("""ONDL""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cain003001.GoodsAndServices1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ELPH|Int32||XmlEnum("""ELPH""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||ELEC|Int32||XmlEnum("""ELEC""")||

---

## Enum ISO20022.Cain003001.GoodsAndServicesSubType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECS|Int32||XmlEnum("""SECS""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||FORX|Int32||XmlEnum("""FORX""")||
||CRCU|Int32||XmlEnum("""CRCU""")||

---

## Enum ISO20022.Cain003001.GracePeriodUnitType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DAYS|Int32||XmlEnum("""DAYS""")||
||MNTH|Int32||XmlEnum("""MNTH""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||PMTS|Int32||XmlEnum("""PMTS""")||
||WEKS|Int32||XmlEnum("""WEKS""")||

---

## Value ISO20022.Cain003001.Header71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tracblt|global::System.Collections.Generic.List<ISO20022.Cain003001.Traceability10>||XmlElement()||
|+|TracData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|RcptPty|ISO20022.Cain003001.GenericIdentification183||XmlElement()||
|+|InitgPty|ISO20022.Cain003001.GenericIdentification183||XmlElement()||
|+|BtchMgmtInf|ISO20022.Cain003001.BatchManagementInformation1||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|ReTrnsmssnCntr|String||XmlElement()||
|+|XchgId|String||XmlElement()||
|+|PrtcolVrsn|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tracblt""",Tracblt),validElement(Tracblt),validList("""TracData""",TracData),validElement(TracData),validElement(RcptPty),validElement(InitgPty),validElement(BtchMgmtInf),validPattern("""ReTrnsmssnCntr""",ReTrnsmssnCntr,"""[0-9]{1,3)"""))|

---

## Value ISO20022.Cain003001.HiredVehicle3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DstnAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|DstnNmAndLctn|String||XmlElement()||
|+|DrvrTaxId|String||XmlElement()||
|+|DrvrId|String||XmlElement()||
|+|VhclId|String||XmlElement()||
|+|TpOfVhcl|String||XmlElement()||
|+|CpnyNm|String||XmlElement()||
|+|CpnyTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DstnAdr))|

---

## Enum ISO20022.Cain003001.ICCFallbackReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TERI|Int32||XmlEnum("""TERI""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||EDIP|Int32||XmlEnum("""EDIP""")||
||CIIA|Int32||XmlEnum("""CIIA""")||

---

## Value ISO20022.Cain003001.Instalment6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Plan|global::System.Collections.Generic.List<ISO20022.Cain003001.Plan3>||XmlElement()||
|+|PmtSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Plan""",Plan),validElement(Plan))|

---

## Value ISO20022.Cain003001.InstalmentAmountDetails3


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

## Enum ISO20022.Cain003001.InstalmentAmountDetailsType3Code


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

## Enum ISO20022.Cain003001.InstalmentPeriod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANNU|Int32||XmlEnum("""ANNU""")||
||MNTH|Int32||XmlEnum("""MNTH""")||

---

## Enum ISO20022.Cain003001.InterestRate1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||NTRT|Int32||XmlEnum("""NTRT""")||
||GSRT|Int32||XmlEnum("""GSRT""")||

---

## Value ISO20022.Cain003001.InterestRateDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Prd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Invoice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain003001.InvoiceLineItem3>||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|TaxRclmMtd|String||XmlElement()||
|+|TaxTtl|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|FrghtAmt|Decimal||XmlElement()||
|+|BuyrAddtlInf|String||XmlElement()||
|+|BuyrTaxRegnId|String||XmlElement()||
|+|BuyrCtct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|BuyrAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|BuyrId|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
|+|BuyrNm|String||XmlElement()||
|+|SellrAddtlInf|String||XmlElement()||
|+|SellrTaxRegnId|String||XmlElement()||
|+|SellrCtct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|SellrAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|SellrId|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
|+|SellrNm|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""TaxTtl""",TaxTtl),validElement(TaxTtl),validElement(BuyrCtct),validElement(BuyrAdr),validElement(BuyrId),validElement(SellrCtct),validElement(SellrAdr),validElement(SellrId))|

---

## Value ISO20022.Cain003001.InvoiceLineItem3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|ZeroCostToCstmr|String||XmlElement()||
|+|CdtDbt|String||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|VATInvcRef|String||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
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

## Value ISO20022.Cain003001.IssuerAndSerialNumber1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Issr|ISO20022.Cain003001.CertificateIssuer1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Issr))|

---

## Enum ISO20022.Cain003001.JourneyType1Code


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

## Value ISO20022.Cain003001.Jurisdiction2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DmstQlfctn|String||XmlElement()||
|+|DmstInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.KEK6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cain003001.AlgorithmIdentification28||XmlElement()||
|+|KEKId|ISO20022.Cain003001.KEKIdentifier6||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(KEKId))|

---

## Value ISO20022.Cain003001.KEKIdentifier2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.KEKIdentifier6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DerivtnId|String||XmlElement()||
|+|SeqNb|Decimal||XmlElement()||
|+|KeyVrsn|String||XmlElement()||
|+|KeyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.KeyTransport6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdKey|String||XmlElement()||
|+|KeyNcrptnAlgo|ISO20022.Cain003001.AlgorithmIdentification27||XmlElement()||
|+|RcptId|ISO20022.Cain003001.Recipient5Choice||XmlElement()||
|+|Vrsn|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyNcrptnAlgo),validElement(RcptId))|

---

## Enum ISO20022.Cain003001.LegalStructure1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NATI|Int32||XmlEnum("""NATI""")||
||CNTY|Int32||XmlEnum("""CNTY""")||
||MUNI|Int32||XmlEnum("""MUNI""")||
||PVIN|Int32||XmlEnum("""PVIN""")||
||STAE|Int32||XmlEnum("""STAE""")||

---

## Enum ISO20022.Cain003001.LifeCycleSupport1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FINC|Int32||XmlEnum("""FINC""")||
||AUTH|Int32||XmlEnum("""AUTH""")||

---

## Value ISO20022.Cain003001.LocalAddress1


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

## Value ISO20022.Cain003001.LocalAmenity1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AvlblInd|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.LocalData10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.LocalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain003001.LocalData11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.LocalAddress1||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain003001.LocalData12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.LocalAddress1||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain003001.LocalData13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Adr|ISO20022.Cain003001.LocalAddress1||XmlElement()||
|+|Nm|ISO20022.Cain003001.CardholderName2||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validElement(Nm),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain003001.LocalData14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain003001.LocalData15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Adr|ISO20022.Cain003001.LocalAddress1||XmlElement()||
|+|Nm|ISO20022.Cain003001.CardholderName2||XmlElement()||
|+|NcodgFrmt|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(Adr),validElement(Nm),validPattern("""Lang""",Lang,"""[a-z]{2,3)"""))|

---

## Value ISO20022.Cain003001.Location6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclCcy|String||XmlElement()||
|+|LclTmZone|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LclCcy""",LclCcy,"""[0-9]{3,3)"""),validElement(Adr))|

---

## Enum ISO20022.Cain003001.LocationAmenity1Code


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

## Value ISO20022.Cain003001.Lodging4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain003001.LodgingLineItem3>||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LltyPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain003001.LoyaltyProgramme4>||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|AuthrsdAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.AuthorisedAmount2>||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|TtlTax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|NoShow|String||XmlElement()||
|+|Dprture|ISO20022.Cain003001.DepartureOrArrival1||XmlElement()||
|+|Arrvl|ISO20022.Cain003001.DepartureOrArrival2||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|Room|global::System.Collections.Generic.List<ISO20022.Cain003001.LodgingRoom2>||XmlElement()||
|+|NbOfRooms|String||XmlElement()||
|+|CstmrCtct|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|CstmrAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|CstmrAge|String||XmlElement()||
|+|CstmrFileRefNb|String||XmlElement()||
|+|CstmrId|ISO20022.Cain003001.Credentials3||XmlElement()||
|+|CstmrNm|String||XmlElement()||
|+|PrprtyFireSftyAct|String||XmlElement()||
|+|PrprtyCtry|String||XmlElement()||
|+|PrprtyCtct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|PrprtyAssgnr|String||XmlElement()||
|+|PrprtyLctn|ISO20022.Cain003001.Location6||XmlElement()||
|+|PrprtyId|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
|+|PrprtyNm|String||XmlElement()||
|+|PrstgsPrprty|String||XmlElement()||
|+|PrprtyOthrTp|String||XmlElement()||
|+|PrprtyTp|String||XmlElement()||
|+|FolioNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""LltyPrgrmm""",LltyPrgrmm),validElement(LltyPrgrmm),validList("""AuthrsdAmt""",AuthrsdAmt),validElement(AuthrsdAmt),validList("""TtlTax""",TtlTax),validElement(TtlTax),validElement(Dprture),validElement(Arrvl),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validList("""Room""",Room),validElement(Room),validPattern("""NbOfRooms""",NbOfRooms,"""[0-9]{1,4)"""),validElement(CstmrCtct),validElement(CstmrAdr),validPattern("""CstmrAge""",CstmrAge,"""[0-9]{1,2)"""),validElement(CstmrId),validPattern("""PrprtyCtry""",PrprtyCtry,"""[A-Z]{2,3)"""),validElement(PrprtyCtct),validElement(PrprtyLctn),validElement(PrprtyId))|

---

## Enum ISO20022.Cain003001.LodgingActivity1Code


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

## Value ISO20022.Cain003001.LodgingLineItem3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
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

## Value ISO20022.Cain003001.LodgingRoom2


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

## Enum ISO20022.Cain003001.LodgingService1Code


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

## Value ISO20022.Cain003001.LoyaltyProgramme4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtcptId|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.LoyaltyProgramme5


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
|+|MmbAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|MmbNm|ISO20022.Cain003001.CardholderName3||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Elgblty|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Bal""",Bal,"""[0-9]{1,10)"""),validPattern("""ValToDbt""",ValToDbt,"""[0-9]{1,10)"""),validPattern("""ValToCdt""",ValToCdt,"""[0-9]{1,10)"""),validPattern("""Val""",Val,"""[0-9]{1,10)"""),validElement(MmbAdr),validElement(MmbNm))|

---

## Enum ISO20022.Cain003001.LoyaltyValueType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIV|Int32||XmlEnum("""PRIV""")||
||POIN|Int32||XmlEnum("""POIN""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||MONE|Int32||XmlEnum("""MONE""")||
||MILE|Int32||XmlEnum("""MILE""")||

---

## Value ISO20022.Cain003001.MACData1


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

## Enum ISO20022.Cain003001.MOTO2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TPOR|Int32||XmlEnum("""TPOR""")||
||MOTO|Int32||XmlEnum("""MOTO""")||
||MAOR|Int32||XmlEnum("""MAOR""")||

---

## Enum ISO20022.Cain003001.MessageClass1Code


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

## Enum ISO20022.Cain003001.MessageError1Code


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

## Enum ISO20022.Cain003001.MessageFunction16Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REQU|Int32||XmlEnum("""REQU""")||
||CANO|Int32||XmlEnum("""CANO""")||
||CAAD|Int32||XmlEnum("""CAAD""")||
||NOTI|Int32||XmlEnum("""NOTI""")||
||ADVC|Int32||XmlEnum("""ADVC""")||

---

## Enum ISO20022.Cain003001.OfficialDocumentType1Code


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

## Value ISO20022.Cain003001.OnBoardDiagnostics1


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

## Enum ISO20022.Cain003001.OnLineCapability2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOTH|Int32||XmlEnum("""BOTH""")||
||ONLN|Int32||XmlEnum("""ONLN""")||
||OFLN|Int32||XmlEnum("""OFLN""")||

---

## Value ISO20022.Cain003001.OriginalDataElements3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ApprvlCd|String||XmlElement()||
|+|RspnCd|String||XmlElement()||
|+|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalFee3>||XmlElement()||
|+|TxAmts|ISO20022.Cain003001.OriginalTransactionAmounts3||XmlElement()||
|+|ConvsDtTm|ISO20022.Cain003001.DateTime2||XmlElement()||
|+|TxId|ISO20022.Cain003001.OriginalTransactionIdentification1||XmlElement()||
|+|TxTp|String||XmlElement()||
|+|SndrId|String||XmlElement()||
|+|AcqrrId|String||XmlElement()||
|+|MsgFctn|String||XmlElement()||
|+|MsgClss|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""ApprvlCd""",ApprvlCd,"""[a-zA-Z0-9\s]{6)"""),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(TxAmts),validElement(ConvsDtTm),validElement(TxId),validPattern("""TxTp""",TxTp,"""[0-9A-Z]{2,2)"""),validPattern("""SndrId""",SndrId,"""[0-9]{1,11)"""),validPattern("""AcqrrId""",AcqrrId,"""[0-9]{1,11)"""))|

---

## Value ISO20022.Cain003001.OriginalTransaction3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgRslt|ISO20022.Cain003001.ProcessingResult22||XmlElement()||
|+|Dcmnttn|global::System.Collections.Generic.List<ISO20022.Cain003001.DisputeDocumentation1>||XmlElement()||
|+|DsptData|global::System.Collections.Generic.List<ISO20022.Cain003001.DisputeData4>||XmlElement()||
|+|Rcncltn|ISO20022.Cain003001.Reconciliation4||XmlElement()||
|+|AddtlFee|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalFee3>||XmlElement()||
|+|SttlmSvc|ISO20022.Cain003001.SettlementService6||XmlElement()||
|+|Jursdctn|ISO20022.Cain003001.Jurisdiction2||XmlElement()||
|+|DpstDtls|global::System.Collections.Generic.List<ISO20022.Cain003001.DepositDetails3>||XmlElement()||
|+|FndsSvcs|ISO20022.Cain003001.FundingService3||XmlElement()||
|+|AddtlSvc|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalService2>||XmlElement()||
|+|SpclPrgrmmQlfctn|global::System.Collections.Generic.List<ISO20022.Cain003001.SpecialProgrammeQualification2>||XmlElement()||
|+|Rsk|global::System.Collections.Generic.List<ISO20022.Cain003001.RiskContext3>||XmlElement()||
|+|Vrfctn|global::System.Collections.Generic.List<ISO20022.Cain003001.Verification7>||XmlElement()||
|+|Crdhldr|ISO20022.Cain003001.Cardholder22||XmlElement()||
|+|Wllt|ISO20022.Cain003001.Wallet3||XmlElement()||
|+|CstmrDvc|ISO20022.Cain003001.CustomerDevice5||XmlElement()||
|+|Tkn|ISO20022.Cain003001.Token2||XmlElement()||
|+|Pyee|ISO20022.Cain003001.PartyIdentification287||XmlElement()||
|+|Pyer|ISO20022.Cain003001.PartyIdentification287||XmlElement()||
|+|Cntxt|ISO20022.Cain003001.Context19||XmlElement()||
|+|POICmpnt|global::System.Collections.Generic.List<ISO20022.Cain003001.PointOfInteractionComponent16>||XmlElement()||
|+|Termnl|ISO20022.Cain003001.Terminal9||XmlElement()||
|+|Accptr|ISO20022.Cain003001.PartyIdentification284||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalAmounts4>||XmlElement()||
|+|TxAmts|ISO20022.Cain003001.TransactionAmounts3||XmlElement()||
|+|XchgRate|global::System.Collections.Generic.List<ISO20022.Cain003001.ExchangeRateInformation5>||XmlElement()||
|+|ConvsDtTm|ISO20022.Cain003001.DateTime2||XmlElement()||
|+|TxId|ISO20022.Cain003001.TransactionIdentification54||XmlElement()||
|+|Prgrmm|ISO20022.Cain003001.ProgrammeMode4||XmlElement()||
|+|Dstn|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|+|Issr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|+|Rcvr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|+|AcctTo|ISO20022.Cain003001.AccountDetails4||XmlElement()||
|+|AcctFr|ISO20022.Cain003001.AccountDetails4||XmlElement()||
|+|Card|ISO20022.Cain003001.CardData13||XmlElement()||
|+|Sndr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|+|Acqrr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|+|Orgtr|ISO20022.Cain003001.PartyIdentification286||XmlElement()||
|+|TxChrtcs|ISO20022.Cain003001.OriginalTransactionCharacteristics1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrcgRslt),validList("""Dcmnttn""",Dcmnttn),validElement(Dcmnttn),validList("""DsptData""",DsptData),validElement(DsptData),validElement(Rcncltn),validList("""AddtlFee""",AddtlFee),validElement(AddtlFee),validElement(SttlmSvc),validElement(Jursdctn),validList("""DpstDtls""",DpstDtls),validElement(DpstDtls),validElement(FndsSvcs),validList("""AddtlSvc""",AddtlSvc),validElement(AddtlSvc),validList("""SpclPrgrmmQlfctn""",SpclPrgrmmQlfctn),validElement(SpclPrgrmmQlfctn),validList("""Rsk""",Rsk),validElement(Rsk),validList("""Vrfctn""",Vrfctn),validElement(Vrfctn),validElement(Crdhldr),validElement(Wllt),validElement(CstmrDvc),validElement(Tkn),validElement(Pyee),validElement(Pyer),validElement(Cntxt),validList("""POICmpnt""",POICmpnt),validElement(POICmpnt),validElement(Termnl),validElement(Accptr),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(TxAmts),validList("""XchgRate""",XchgRate),validElement(XchgRate),validElement(ConvsDtTm),validElement(TxId),validElement(Prgrmm),validElement(Dstn),validElement(Issr),validElement(Rcvr),validElement(AcctTo),validElement(AcctFr),validElement(Card),validElement(Sndr),validElement(Acqrr),validElement(Orgtr),validElement(TxChrtcs))|

---

## Value ISO20022.Cain003001.OriginalTransactionAmounts3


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

## Value ISO20022.Cain003001.OriginalTransactionCharacteristics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|TxDesc|String||XmlElement()||
|+|PreAuthstnTmLmt|String||XmlElement()||
|+|AltrnMsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|MsgRsn|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OthrTxAttr|String||XmlElement()||
|+|TxAttr|global::System.Collections.Generic.List<String>||XmlElement()||
|+|TxSubTp|String||XmlElement()||
|+|TxTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""PreAuthstnTmLmt""",PreAuthstnTmLmt,"""[0-9]{1,6)"""),validPattern("""MsgRsn""",MsgRsn,"""[0-9]{4,4)"""),validPattern("""TxTp""",TxTp,"""[0-9A-Z]{2,2)"""))|

---

## Value ISO20022.Cain003001.OriginalTransactionIdentification1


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

## Enum ISO20022.Cain003001.OutputFormat1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HTML|Int32||XmlEnum("""HTML""")||
||TEXT|Int32||XmlEnum("""TEXT""")||
||MREF|Int32||XmlEnum("""MREF""")||

---

## Enum ISO20022.Cain003001.OutputFormat4Code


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

## Value ISO20022.Cain003001.PINData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdPINBlck|String||XmlElement()||
|+|PINBlckFrmt|String||XmlElement()||
|+|KeyIndx|String||XmlElement()||
|+|KeyPrtcn|String||XmlElement()||
|+|KeyLngth|String||XmlElement()||
|+|Algo|String||XmlElement()||
|+|DrvdInf|String||XmlElement()||
|+|KeySetIdr|String||XmlElement()||
|+|Ctrl|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""NcrptdPINBlck""",NcrptdPINBlck,"""([0-9A-F][0-9A-F]){1,16)"""),validPattern("""PINBlckFrmt""",PINBlckFrmt,"""[0-9]{1,2)"""),validPattern("""KeyIndx""",KeyIndx,"""[0-9]{1,5)"""),validPattern("""KeyPrtcn""",KeyPrtcn,"""[0-9]{1,2)"""),validPattern("""KeyLngth""",KeyLngth,"""[0-9]{1,4)"""),validPattern("""Algo""",Algo,"""[0-9]{1,2)"""),validPattern("""DrvdInf""",DrvdInf,"""([0-9A-F][0-9A-F]){1,32)"""),validPattern("""KeySetIdr""",KeySetIdr,"""[0-9]{1,8)"""),validPattern("""Ctrl""",Ctrl,"""([0-9A-F][0-9A-F]){1)"""))|

---

## Enum ISO20022.Cain003001.PINEntrySecurityCharacteristic1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SECH|Int32||XmlEnum("""SECH""")||
||SECS|Int32||XmlEnum("""SECS""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cain003001.POIComponentType5Code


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

## Value ISO20022.Cain003001.Parameter13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MskGnrtrAlgo|ISO20022.Cain003001.AlgorithmIdentification26||XmlElement()||
|+|DgstAlgo|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MskGnrtrAlgo))|

---

## Value ISO20022.Cain003001.Parameter14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
|+|NcrptnFrmt|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Parameter7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BPddg|String||XmlElement()||
|+|InitlstnVctr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.PartyIdentification284


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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
|+|LclData|ISO20022.Cain003001.LocalData11||XmlElement()||
|+|TaxRegnId|String||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|URLAdr|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|AddtlId|ISO20022.Cain003001.AdditionalData1||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(LclData),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validElement(Adr),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain003001.PartyIdentification285


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain003001.LocalData14>||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Value ISO20022.Cain003001.PartyIdentification286


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain003001.LocalData14||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""),validPattern("""Id""",Id,"""[0-9]{1,11)"""))|

---

## Value ISO20022.Cain003001.PartyIdentification287


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|ISO20022.Cain003001.LocalData15||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|DtOfBirth|DateTime||XmlElement()||
|+|CtryOfBirth|String||XmlElement()||
|+|Ntlty|String||XmlElement()||
|+|Ctct|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|Nm|ISO20022.Cain003001.CardholderName3||XmlElement()||
|+|Crdntls|global::System.Collections.Generic.List<ISO20022.Cain003001.Credentials3>||XmlElement()||
|+|Dsgnt|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|FI|ISO20022.Cain003001.FinancialInstitution8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""CtryOfBirth""",CtryOfBirth,"""[A-Z]{2,3)"""),validPattern("""Ntlty""",Ntlty,"""[A-Z]{2,3)"""),validElement(Ctct),validElement(Adr),validElement(Nm),validList("""Crdntls""",Crdntls),validElement(Crdntls),validPattern("""Dsgnt""",Dsgnt,"""[0-9]{1,2)"""),validElement(FI))|

---

## Value ISO20022.Cain003001.PartyIdentification288


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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
|+|SpnsrdMrchnt|global::System.Collections.Generic.List<ISO20022.Cain003001.SponsoredMerchant3>||XmlElement()||
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain003001.LocalData11>||XmlElement()||
|+|TaxRegnId|String||XmlElement()||
|+|AddtlCtct|String||XmlElement()||
|+|CstmrSvc|String||XmlElement()||
|+|Phne|String||XmlElement()||
|+|URL|String||XmlElement()||
|+|Email|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|NmAndLctn|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""SpnsrdMrchnt""",SpnsrdMrchnt),validElement(SpnsrdMrchnt),validList("""LclData""",LclData),validElement(LclData),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validElement(Adr),validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Enum ISO20022.Cain003001.PartyType17Code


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

## Enum ISO20022.Cain003001.PartyType18Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cain003001.PartyType20Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AGNT|Int32||XmlEnum("""AGNT""")||
||CISS|Int32||XmlEnum("""CISS""")||
||CRDH|Int32||XmlEnum("""CRDH""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Enum ISO20022.Cain003001.PartyType26Code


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

## Enum ISO20022.Cain003001.PartyType28Code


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

## Enum ISO20022.Cain003001.PartyType32Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISUR|Int32||XmlEnum("""ISUR""")||
||AGNT|Int32||XmlEnum("""AGNT""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Enum ISO20022.Cain003001.PartyType34Code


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

## Enum ISO20022.Cain003001.PartyType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SCHP|Int32||XmlEnum("""SCHP""")||
||CSCH|Int32||XmlEnum("""CSCH""")||
||CISP|Int32||XmlEnum("""CISP""")||
||CISS|Int32||XmlEnum("""CISS""")||
||ACQP|Int32||XmlEnum("""ACQP""")||
||ACQR|Int32||XmlEnum("""ACQR""")||

---

## Value ISO20022.Cain003001.PassengerTransport3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|HirdVhclDtls|global::System.Collections.Generic.List<ISO20022.Cain003001.HiredVehicle3>||XmlElement()||
|+|AncllryPurchs|global::System.Collections.Generic.List<ISO20022.Cain003001.AncillaryPurchase3>||XmlElement()||
|+|TripLeg|global::System.Collections.Generic.List<ISO20022.Cain003001.TripLeg3>||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain003001.LoyaltyProgramme4||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|TtlAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.AmountDetails3>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|Dprture|ISO20022.Cain003001.DepartureOrArrival1||XmlElement()||
|+|Pssngr|global::System.Collections.Generic.List<ISO20022.Cain003001.Customer9>||XmlElement()||
|+|CstmrRef|global::System.Collections.Generic.List<ISO20022.Cain003001.CustomerReference1>||XmlElement()||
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

## Enum ISO20022.Cain003001.PeriodUnit2Code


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

## Enum ISO20022.Cain003001.PeriodUnit3Code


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

## Enum ISO20022.Cain003001.PeriodUnit4Code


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

## Value ISO20022.Cain003001.PlainCardData23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData))|

---

## Value ISO20022.Cain003001.Plan3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|GrdTtlAmt|Decimal||XmlElement()||
|+|AmtDtls|global::System.Collections.Generic.List<ISO20022.Cain003001.InstalmentAmountDetails3>||XmlElement()||
|+|CstmrSelctdGracePrd|String||XmlElement()||
|+|NbOfGracePrdUnits|String||XmlElement()||
|+|OthrGracePrdUnitTp|String||XmlElement()||
|+|GracePrdUnitTp|String||XmlElement()||
|+|Ccy|String||XmlElement()||
|+|TtlNbOfPmts|Decimal||XmlElement()||
|+|NrmlPmtAmt|Decimal||XmlElement()||
|+|FrstAmt|Decimal||XmlElement()||
|+|FrstPmtDt|DateTime||XmlElement()||
|+|IntrstRate|global::System.Collections.Generic.List<ISO20022.Cain003001.InterestRateDetails2>||XmlElement()||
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

## Enum ISO20022.Cain003001.PlanOwner1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||ISSR|Int32||XmlEnum("""ISSR""")||
||ACQR|Int32||XmlEnum("""ACQR""")||
||ACCP|Int32||XmlEnum("""ACCP""")||

---

## Value ISO20022.Cain003001.PointOfInteractionComponent16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrlNb|String||XmlElement()||
|+|Id|String||XmlElement()||
|+|PrvdrId|String||XmlElement()||
|+|ItmNb|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.PresentationMedium2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOTH|Int32||XmlEnum("""BOTH""")||
||PAPR|Int32||XmlEnum("""PAPR""")||
||ELEC|Int32||XmlEnum("""ELEC""")||
||BIOM|Int32||XmlEnum("""BIOM""")||

---

## Value ISO20022.Cain003001.ProcessingResult22


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|ErrDtl|global::System.Collections.Generic.List<ISO20022.Cain003001.ErrorDetails3>||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Cain003001.Action16>||XmlElement()||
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

## Value ISO20022.Cain003001.ProcessingResult27


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Actn|global::System.Collections.Generic.List<ISO20022.Cain003001.Action16>||XmlElement()||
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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""Actn""",Actn),validElement(Actn),validPattern("""ApprvlCd""",ApprvlCd,"""[a-zA-Z0-9\s]{6)"""),validPattern("""RspnCd""",RspnCd,"""[0-9A-Z]{2,2)"""),validPattern("""RspnSrcCtry""",RspnSrcCtry,"""[A-Z]{2,3)"""))|

---

## Value ISO20022.Cain003001.Product8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SummryCmmdtyId|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.ProductCodeType1Code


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

## Value ISO20022.Cain003001.ProgrammeMode4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSelctdBy|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|ApldId|String||XmlElement()||
|+|PropsdId|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cain003001.ProtectedData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NcrptdData|ISO20022.Cain003001.EncryptedData2||XmlElement()||
|+|EnvlpdData|ISO20022.Cain003001.EnvelopedData12||XmlElement()||
|+|CnttTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NcrptdData),validElement(EnvlpdData))|

---

## Enum ISO20022.Cain003001.ProtectionMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TEEN|Int32||XmlEnum("""TEEN""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||SNCL|Int32||XmlEnum("""SNCL""")||
||SELM|Int32||XmlEnum("""SELM""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||

---

## Enum ISO20022.Cain003001.PurchaseIdentifierType2Code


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

## Enum ISO20022.Cain003001.QRCodePresentmentMode1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MPMD|Int32||XmlEnum("""MPMD""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||CPMD|Int32||XmlEnum("""CPMD""")||

---

## Enum ISO20022.Cain003001.ReceiptType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||URID|Int32||XmlEnum("""URID""")||
||SMSM|Int32||XmlEnum("""SMSM""")||
||PAPR|Int32||XmlEnum("""PAPR""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||EMAL|Int32||XmlEnum("""EMAL""")||

---

## Value ISO20022.Cain003001.Recipient5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cain003001.KEKIdentifier2||XmlElement()||
|+|IssrAndSrlNb|ISO20022.Cain003001.IssuerAndSerialNumber1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(IssrAndSrlNb),validChoice(KeyIdr,IssrAndSrlNb))|

---

## Value ISO20022.Cain003001.Recipient7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|KeyIdr|ISO20022.Cain003001.KEKIdentifier6||XmlElement()||
|+|KEK|ISO20022.Cain003001.KEK6||XmlElement()||
|+|KeyTrnsprt|ISO20022.Cain003001.KeyTransport6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(KeyIdr),validElement(KEK),validElement(KeyTrnsprt),validChoice(KeyIdr,KEK,KeyTrnsprt))|

---

## Value ISO20022.Cain003001.RecommendationAction1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtls|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OthrActn|String||XmlElement()||
|+|Actn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Reconciliation4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ChckptRef|String||XmlElement()||
|+|Dt|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.RelativeDistinguishedName1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AttrVal|String||XmlElement()||
|+|AttrTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.RentalDetails3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ccy|String||XmlElement()||
|+|TmPrdRate|Decimal||XmlElement()||
|+|TmPrdUnit|String||XmlElement()||
|+|TmPrd|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Rtr|ISO20022.Cain003001.ServiceStartEnd3||XmlElement()||
|+|Start|ISO20022.Cain003001.ServiceStartEnd3||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ccy""",Ccy,"""[0-9]{3,3)"""),validPattern("""TmPrdUnit""",TmPrdUnit,"""[0-9]{1,4)"""),validElement(Rtr),validElement(Start))|

---

## Value ISO20022.Cain003001.RentalRate1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrdCnt|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|OthrPrd|String||XmlElement()||
|+|Prd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrdCnt""",PrdCnt,"""[0-9]{1,4)"""))|

---

## Value ISO20022.Cain003001.RentalRate2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrdCnt|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
|+|OthrPrd|String||XmlElement()||
|+|Prd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PrdCnt""",PrdCnt,"""[0-9]{1,4)"""))|

---

## Enum ISO20022.Cain003001.RiskAssessment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DONT|Int32||XmlEnum("""DONT""")||
||APPU|Int32||XmlEnum("""APPU""")||
||APPH|Int32||XmlEnum("""APPH""")||
||APPC|Int32||XmlEnum("""APPC""")||

---

## Value ISO20022.Cain003001.RiskAssessment3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalRiskData1>||XmlElement()||
|+|Rcmmndtn|global::System.Collections.Generic.List<ISO20022.Cain003001.RecommendationAction1>||XmlElement()||
|+|Cond|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain003001.RiskContext3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Assmnt|global::System.Collections.Generic.List<ISO20022.Cain003001.RiskAssessment3>||XmlElement()||
|+|InptData|global::System.Collections.Generic.List<ISO20022.Cain003001.RiskInputData2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Assmnt""",Assmnt),validElement(Assmnt),validList("""InptData""",InptData),validElement(InptData))|

---

## Value ISO20022.Cain003001.RiskInputData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|OthrNttyTp|String||XmlElement()||
|+|NttyTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Sale3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain003001.SaleItem4>||XmlElement()||
|+|Adjstmnt|global::System.Collections.Generic.List<ISO20022.Cain003001.Adjustment13>||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain003001.LoyaltyProgramme4||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LineItm""",LineItm),validElement(LineItm),validList("""Adjstmnt""",Adjstmnt),validElement(Adjstmnt),validElement(LltyPrgrmm))|

---

## Value ISO20022.Cain003001.SaleItem4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmt|Decimal||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|InsrncInd|String||XmlElement()||
|+|AdjstdAmt|Decimal||XmlElement()||
|+|Adjstmnt|global::System.Collections.Generic.List<ISO20022.Cain003001.Adjustment14>||XmlElement()||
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

## Enum ISO20022.Cain003001.SecurityCharacteristics1Code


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

## Value ISO20022.Cain003001.ServiceStartEnd3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|JrnyDtAndTm|DateTime||XmlElement()||
|+|JrnyData|String||XmlElement()||
|+|JrnyTp|String||XmlElement()||
|+|TmSgmt|String||XmlElement()||
|+|DtAndTm|DateTime||XmlElement()||
|+|Ctct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|LctnCd|String||XmlElement()||
|+|Lctn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ctct),validElement(Adr))|

---

## Value ISO20022.Cain003001.SettlementService5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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
|+|PropsdId|String||XmlElement()||
|+|PropsdTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlInf""",AddtlInf),validElement(AddtlInf))|

---

## Value ISO20022.Cain003001.SettlementService6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain003001.ShippingData3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Packg|global::System.Collections.Generic.List<ISO20022.Cain003001.ShippingPackage3>||XmlElement()||
|+|NbOfPackgs|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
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

## Value ISO20022.Cain003001.ShippingPackage3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|Pdct|global::System.Collections.Generic.List<ISO20022.Cain003001.Product8>||XmlElement()||
|+|NbOfUnits|Decimal||XmlElement()||
|+|OthrWghtUnit|String||XmlElement()||
|+|WghtUnit|String||XmlElement()||
|+|DlvryTm|DateTime||XmlElement()||
|+|DlvryDt|DateTime||XmlElement()||
|+|DlvryInstrs|String||XmlElement()||
|+|DlvryCtct|ISO20022.Cain003001.ContactPersonal1||XmlElement()||
|+|DlvryAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|DlvryNoteNb|String||XmlElement()||
|+|PckpTm|DateTime||XmlElement()||
|+|PckpDt|DateTime||XmlElement()||
|+|SpplrInstrs|String||XmlElement()||
|+|SpplrCtct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|SpplrAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|SpplrId|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
|+|SpplrNm|String||XmlElement()||
|+|TrckgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Pdct""",Pdct),validElement(Pdct),validElement(DlvryCtct),validElement(DlvryAdr),validElement(SpplrCtct),validElement(SpplrAdr),validElement(SpplrId))|

---

## Value ISO20022.Cain003001.Software1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Cain003001.SoftwareType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHN|Int32||XmlEnum("""OTHN""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||APSW|Int32||XmlEnum("""APSW""")||
||MFSW|Int32||XmlEnum("""MFSW""")||
||MFFW|Int32||XmlEnum("""MFFW""")||

---

## Value ISO20022.Cain003001.SpecialProgrammeDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.SpecialProgrammeQualification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dtl|global::System.Collections.Generic.List<ISO20022.Cain003001.SpecialProgrammeDetails2>||XmlElement()||
|+|Prgrmm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Dtl""",Dtl),validElement(Dtl))|

---

## Value ISO20022.Cain003001.SponsoredMerchant3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LclData|global::System.Collections.Generic.List<ISO20022.Cain003001.LocalData12>||XmlElement()||
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|AddtlAdr|String||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|LglCorpNm|String||XmlElement()||
|+|CmonNm|String||XmlElement()||
|+|Frgn|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LclData""",LclData),validElement(LclData),validList("""AddtlData""",AddtlData),validElement(AddtlData),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validElement(Adr),validList("""AddtlId""",AddtlId),validElement(AddtlId),validPattern("""Ctry""",Ctry,"""[0-9]{3,3)"""))|

---

## Enum ISO20022.Cain003001.StorageLocation1Code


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

## Value ISO20022.Cain003001.StrongCustomerAuthentication2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnAuthntcnNotPrfrmd|String||XmlElement()||
|+|Wvr|String||XmlElement()||
|+|DlgtdAuthrty|String||XmlElement()||
|+|Xmptn|global::System.Collections.Generic.List<ISO20022.Cain003001.Exemption2>||XmlElement()||
|+|SbjtToSCA|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xmptn""",Xmptn),validElement(Xmptn))|

---

## Value ISO20022.Cain003001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Cain003001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Cain003001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Tax41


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

## Enum ISO20022.Cain003001.TaxReclaimMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OTHR|Int32||XmlEnum("""OTHR""")||
||INSU|Int32||XmlEnum("""INSU""")||
||INPS|Int32||XmlEnum("""INPS""")||
||INPP|Int32||XmlEnum("""INPP""")||

---

## Value ISO20022.Cain003001.TelecomServices3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LineItm|global::System.Collections.Generic.List<ISO20022.Cain003001.TelecomServicesLineItem3>||XmlElement()||
|+|TtlTax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|BllgEvt|global::System.Collections.Generic.List<ISO20022.Cain003001.Amount22>||XmlElement()||
|+|BllgEnd|DateTime||XmlElement()||
|+|BllgStart|DateTime||XmlElement()||
|+|CstmrPhne|String||XmlElement()||
|+|CstmrNm|String||XmlElement()||
|+|CstmrAcctNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""LineItm""",LineItm),validElement(LineItm),validList("""TtlTax""",TtlTax),validElement(TtlTax),validList("""BllgEvt""",BllgEvt),validElement(BllgEvt),validPattern("""CstmrPhne""",CstmrPhne,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Cain003001.TelecomServicesLineItem3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Desc|String||XmlElement()||
|+|TtlAmt|Decimal||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|Chrg|global::System.Collections.Generic.List<ISO20022.Cain003001.Amount23>||XmlElement()||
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

## Enum ISO20022.Cain003001.TelephonyCallType1Code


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

## Value ISO20022.Cain003001.TemporaryServices3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|SbttlAmt|Decimal||XmlElement()||
|+|MiscExpnss|global::System.Collections.Generic.List<ISO20022.Cain003001.Amount13>||XmlElement()||
|+|Chrg|global::System.Collections.Generic.List<ISO20022.Cain003001.Amount12>||XmlElement()||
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
|+|CpnyId|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
|+|CpnyDept|String||XmlElement()||
|+|CpnyNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""Tax""",Tax),validElement(Tax),validList("""MiscExpnss""",MiscExpnss),validElement(MiscExpnss),validList("""Chrg""",Chrg),validElement(Chrg),validPattern("""JobDrtn""",JobDrtn,"""[0-9]{1,5)"""),validPattern("""MplyeeId""",MplyeeId,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validElement(CpnyId))|

---

## Enum ISO20022.Cain003001.TemporaryServicesCharge1Code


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

## Value ISO20022.Cain003001.Terminal7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertfctnId|String||XmlElement()||
|+|Sftwr|global::System.Collections.Generic.List<ISO20022.Cain003001.Software1>||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|OnBrd|String||XmlElement()||
|+|OffPrmiss|String||XmlElement()||
|+|Outdr|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|IntgtnTp|String||XmlElement()||
|+|TempScrStorg|String||XmlElement()||
|+|CrdhldrVrfctnCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.CardholderVerificationCapabilities1>||XmlElement()||
|+|MsgCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.DisplayCapabilities6>||XmlElement()||
|+|OnLineCpblty|String||XmlElement()||
|+|CardCaptrCpbl|String||XmlElement()||
|+|MxScrptLngth|Decimal||XmlElement()||
|+|ApprvlCdLngth|Decimal||XmlElement()||
|+|OthrPINNtrySctyChrtc|String||XmlElement()||
|+|PINNtrySctyChrtc|String||XmlElement()||
|+|PINLngthCpblty|Decimal||XmlElement()||
|+|WrtgCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.CardWritingCapabilities1>||XmlElement()||
|+|RdngCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.CardReadingCapabilities1>||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Sftwr""",Sftwr),validElement(Sftwr),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validList("""CrdhldrVrfctnCpblty""",CrdhldrVrfctnCpblty),validElement(CrdhldrVrfctnCpblty),validList("""MsgCpblty""",MsgCpblty),validElement(MsgCpblty),validList("""WrtgCpblty""",WrtgCpblty),validElement(WrtgCpblty),validList("""RdngCpblty""",RdngCpblty),validElement(RdngCpblty),validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Value ISO20022.Cain003001.Terminal9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertfctnId|String||XmlElement()||
|+|Sftwr|global::System.Collections.Generic.List<ISO20022.Cain003001.Software1>||XmlElement()||
|+|SrlNb|String||XmlElement()||
|+|OnBrd|String||XmlElement()||
|+|OffPrmiss|String||XmlElement()||
|+|Outdr|String||XmlElement()||
|+|GeogcLctn|String||XmlElement()||
|+|IntgtnTp|String||XmlElement()||
|+|TempScrStorg|String||XmlElement()||
|+|CrdhldrVrfctnCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.CardholderVerificationCapabilities1>||XmlElement()||
|+|MsgCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.DisplayCapabilities6>||XmlElement()||
|+|OnLineCpblty|String||XmlElement()||
|+|CardCaptrCpbl|String||XmlElement()||
|+|MxScrptLngth|Decimal||XmlElement()||
|+|ApprvlCdLngth|Decimal||XmlElement()||
|+|OthrPINNtrySctyChrtc|String||XmlElement()||
|+|PINNtrySctyChrtc|String||XmlElement()||
|+|PINLngthCpblty|Decimal||XmlElement()||
|+|WrtgCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.CardWritingCapabilities1>||XmlElement()||
|+|RdngCpblty|global::System.Collections.Generic.List<ISO20022.Cain003001.CardReadingCapabilities1>||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|AddtlId|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Sftwr""",Sftwr),validElement(Sftwr),validPattern("""GeogcLctn""",GeogcLctn,"""(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?/(\+\|-)?[\d]{1,3)(\.[\d]{1,8))?"""),validList("""CrdhldrVrfctnCpblty""",CrdhldrVrfctnCpblty),validElement(CrdhldrVrfctnCpblty),validList("""MsgCpblty""",MsgCpblty),validElement(MsgCpblty),validList("""WrtgCpblty""",WrtgCpblty),validElement(WrtgCpblty),validList("""RdngCpblty""",RdngCpblty),validElement(RdngCpblty),validList("""AddtlId""",AddtlId),validElement(AddtlId))|

---

## Enum ISO20022.Cain003001.TerminalIntegrationCategory1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SSLE|Int32||XmlEnum("""SSLE""")||
||MSLE|Int32||XmlEnum("""MSLE""")||
||MPOI|Int32||XmlEnum("""MPOI""")||

---

## Enum ISO20022.Cain003001.TerminalType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POST|Int32||XmlEnum("""POST""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||MPOS|Int32||XmlEnum("""MPOS""")||
||ATMT|Int32||XmlEnum("""ATMT""")||

---

## Enum ISO20022.Cain003001.TimeSegment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PMAN|Int32||XmlEnum("""PMAN""")||
||AMBN|Int32||XmlEnum("""AMBN""")||

---

## Value ISO20022.Cain003001.Token2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain003001.Traceability10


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

## Value ISO20022.Cain003001.Track2Data1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HexBinryVal|String||XmlElement()||
|+|TxtVal|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinryVal""",HexBinryVal,"""([0-9A-F][0-9A-F]){1,19)"""),validChoice(HexBinryVal,TxtVal))|

---

## Value ISO20022.Cain003001.TransactionAmounts3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtldAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.DetailedAmount22>||XmlElement()||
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

## Enum ISO20022.Cain003001.TransactionAttribute2Code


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

## Value ISO20022.Cain003001.TransactionCharacteristics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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

## Value ISO20022.Cain003001.TransactionIdentification54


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

## Value ISO20022.Cain003001.TransactionIdentification55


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

## Enum ISO20022.Cain003001.TransactionInitiator1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CUST|Int32||XmlEnum("""CUST""")||
||MERC|Int32||XmlEnum("""MERC""")||

---

## Enum ISO20022.Cain003001.TransportType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHIP|Int32||XmlEnum("""SHIP""")||
||RAIL|Int32||XmlEnum("""RAIL""")||
||OTHP|Int32||XmlEnum("""OTHP""")||
||OTHN|Int32||XmlEnum("""OTHN""")||
||BUSS|Int32||XmlEnum("""BUSS""")||
||AIRR|Int32||XmlEnum("""AIRR""")||

---

## Value ISO20022.Cain003001.TravelAgency4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|TrvlPackg|global::System.Collections.Generic.List<ISO20022.Cain003001.TravelAgencyPackage2>||XmlElement()||
|+|Ctct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|Adr|ISO20022.Cain003001.Address2||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|IATACd|String||XmlElement()||
|+|Assgnr|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validList("""TrvlPackg""",TrvlPackg),validElement(TrvlPackg),validElement(Ctct),validElement(Adr))|

---

## Value ISO20022.Cain003001.TravelAgencyPackage2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Fee|Decimal||XmlElement()||
|+|InsrncAmt|Decimal||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|CdtCardSlipNb|String||XmlElement()||
|+|DlvryOrdrNb|String||XmlElement()||
|+|DataSrc|String||XmlElement()||
|+|CstmrRef|global::System.Collections.Generic.List<ISO20022.Cain003001.CustomerReference1>||XmlElement()||
|+|NbInPty|String||XmlElement()||
|+|Tp|String||XmlElement()||
|+|RsvatnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CstmrRef""",CstmrRef),validElement(CstmrRef),validPattern("""NbInPty""",NbInPty,"""[0-9]{1,10)"""))|

---

## Value ISO20022.Cain003001.TravelDocument2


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

## Value ISO20022.Cain003001.TripLeg3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain003001.LoyaltyProgramme4||XmlElement()||
|+|PrcdrId|String||XmlElement()||
|+|CdtRsnCd|String||XmlElement()||
|+|Amt|global::System.Collections.Generic.List<ISO20022.Cain003001.AmountDetails3>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|FairBsisCd|String||XmlElement()||
|+|NonDrctRouteCd|String||XmlElement()||
|+|StopOver|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|Arrvl|ISO20022.Cain003001.DepartureOrArrival1||XmlElement()||
|+|Dprture|ISO20022.Cain003001.DepartureOrArrival1||XmlElement()||
|+|SvcClss|String||XmlElement()||
|+|RouteNb|String||XmlElement()||
|+|IATACd|String||XmlElement()||
|+|CrrierCd|String||XmlElement()||
|+|CrrierNm|String||XmlElement()||
|+|CmmdtyCd|String||XmlElement()||
|+|OthrTrnsprtTp|String||XmlElement()||
|+|TrnsprtTp|String||XmlElement()||
|+|Doc|global::System.Collections.Generic.List<ISO20022.Cain003001.DocumentReference1>||XmlElement()||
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

## Enum ISO20022.Cain003001.TypeOfAmount19Code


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

## Enum ISO20022.Cain003001.TypeOfAmount21Code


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

## Enum ISO20022.Cain003001.TypeOfAmount22Code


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

## Enum ISO20022.Cain003001.TypeTypeOfAmount23Code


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

## Enum ISO20022.Cain003001.UnitOfMeasure10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MILE|Int32||XmlEnum("""MILE""")||
||KMET|Int32||XmlEnum("""KMET""")||

---

## Enum ISO20022.Cain003001.UnitOfMeasure1Code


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

## Enum ISO20022.Cain003001.UserInterface1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MRCP|Int32||XmlEnum("""MRCP""")||
||MDSP|Int32||XmlEnum("""MDSP""")||
||CRCP|Int32||XmlEnum("""CRCP""")||
||CDSP|Int32||XmlEnum("""CDSP""")||

---

## Value ISO20022.Cain003001.Vehicle2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Data|String||XmlElement()||
|+|NtryMd|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Cain003001.Vehicle6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.Vehicle2>||XmlElement()||
|+|OnBrdDgnstcs|ISO20022.Cain003001.OnBoardDiagnostics1||XmlElement()||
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

## Value ISO20022.Cain003001.VehicleRentalAgreement3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LltyPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain003001.LoyaltyProgramme5>||XmlElement()||
|+|DscntPrgrmm|global::System.Collections.Generic.List<ISO20022.Cain003001.Discount3>||XmlElement()||
|+|EstmtdTax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.Amount21>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|RntlDtls|ISO20022.Cain003001.RentalDetails3||XmlElement()||
|+|RntlRate|global::System.Collections.Generic.List<ISO20022.Cain003001.RentalRate2>||XmlElement()||
|+|TrvlDstnc|ISO20022.Cain003001.Distance1||XmlElement()||
|+|RegnNb|String||XmlElement()||
|+|Mdl|String||XmlElement()||
|+|Make|String||XmlElement()||
|+|Clss|String||XmlElement()||
|+|Drtn|String||XmlElement()||
|+|ChckInTm|DateTime||XmlElement()||
|+|ChckInDt|DateTime||XmlElement()||
|+|RtrLctn|ISO20022.Cain003001.Address2||XmlElement()||
|+|ChckOutTm|DateTime||XmlElement()||
|+|ChckOutDt|DateTime||XmlElement()||
|+|PckpLctn|global::System.Collections.Generic.List<ISO20022.Cain003001.Address2>||XmlElement()||
|+|RntlLctn|ISO20022.Cain003001.Address2||XmlElement()||
|+|Adjstd|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""LltyPrgrmm""",LltyPrgrmm),validElement(LltyPrgrmm),validList("""DscntPrgrmm""",DscntPrgrmm),validElement(DscntPrgrmm),validList("""EstmtdTax""",EstmtdTax),validElement(EstmtdTax),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validElement(RntlDtls),validList("""RntlRate""",RntlRate),validElement(RntlRate),validElement(TrvlDstnc),validPattern("""Mdl""",Mdl,"""[0-9]{1,35)"""),validPattern("""Make""",Make,"""[0-9]{1,35)"""),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validElement(RtrLctn),validList("""PckpLctn""",PckpLctn),validElement(PckpLctn),validElement(RntlLctn))|

---

## Value ISO20022.Cain003001.VehicleRentalInvoice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tax|global::System.Collections.Generic.List<ISO20022.Cain003001.Tax41>||XmlElement()||
|+|AddtlAmt|global::System.Collections.Generic.List<ISO20022.Cain003001.Amount21>||XmlElement()||
|+|Insrnc|String||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|Chrg|global::System.Collections.Generic.List<ISO20022.Cain003001.RentalRate1>||XmlElement()||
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
|+|RtrLctn|ISO20022.Cain003001.Address2||XmlElement()||
|+|Adjstd|String||XmlElement()||
|+|NoShow|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Tax""",Tax),validElement(Tax),validList("""AddtlAmt""",AddtlAmt),validElement(AddtlAmt),validList("""Chrg""",Chrg),validElement(Chrg),validPattern("""FreeDstnc""",FreeDstnc,"""[0-9]{1,10)"""),validPattern("""TtlDstnc""",TtlDstnc,"""[0-9]{1,10)"""),validPattern("""OdmtrRtr""",OdmtrRtr,"""[0-9]{1,10)"""),validPattern("""OdmtrStart""",OdmtrStart,"""[0-9]{1,10)"""),validPattern("""MdlPrvdd""",MdlPrvdd,"""[0-9]{1,35)"""),validPattern("""MakePrvdd""",MakePrvdd,"""[0-9]{1,35)"""),validPattern("""MdlInvcd""",MdlInvcd,"""[0-9]{1,35)"""),validPattern("""MakeInvcd""",MakeInvcd,"""[0-9]{1,35)"""),validPattern("""Drtn""",Drtn,"""[0-9]{1,4)"""),validElement(RtrLctn))|

---

## Value ISO20022.Cain003001.VehicleRentalService3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|RntlInvc|ISO20022.Cain003001.VehicleRentalInvoice3||XmlElement()||
|+|RntlAgrmt|ISO20022.Cain003001.VehicleRentalAgreement3||XmlElement()||
|+|SummryCmmdtyId|String||XmlElement()||
|+|LltyPrgrmm|ISO20022.Cain003001.LoyaltyProgramme4||XmlElement()||
|+|AddtlDrvr|global::System.Collections.Generic.List<ISO20022.Cain003001.DriverInParty3>||XmlElement()||
|+|PmryDrvr|ISO20022.Cain003001.DriverInParty3||XmlElement()||
|+|RntrCorpIdrAssgnr|String||XmlElement()||
|+|RntrCorpIdr|String||XmlElement()||
|+|RntrCorpNm|String||XmlElement()||
|+|RntrNm|String||XmlElement()||
|+|CpnyOthrTp|String||XmlElement()||
|+|CpnyTp|String||XmlElement()||
|+|CpnyCtct|ISO20022.Cain003001.ContactBusiness1||XmlElement()||
|+|CpnyAdr|ISO20022.Cain003001.Address2||XmlElement()||
|+|CpnyId|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
|+|CpnyNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AddtlData""",AddtlData),validElement(AddtlData),validElement(RntlInvc),validElement(RntlAgrmt),validElement(LltyPrgrmm),validList("""AddtlDrvr""",AddtlDrvr),validElement(AddtlDrvr),validElement(PmryDrvr),validElement(CpnyCtct),validElement(CpnyAdr),validElement(CpnyId))|

---

## Enum ISO20022.Cain003001.Verification3Code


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

## Value ISO20022.Cain003001.Verification6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltDtls|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|OthrRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|OthrNtty|String||XmlElement()||
|+|Ntty|String||XmlElement()||
|+|PINData|ISO20022.Cain003001.PINData1||XmlElement()||
|+|Data|global::System.Collections.Generic.List<ISO20022.Cain003001.VerificationValue1>||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RsltDtls""",RsltDtls),validElement(RsltDtls),validElement(PINData),validList("""Data""",Data),validElement(Data))|

---

## Value ISO20022.Cain003001.Verification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|RsltDtls|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
|+|OthrRslt|String||XmlElement()||
|+|Rslt|String||XmlElement()||
|+|OthrNtty|String||XmlElement()||
|+|Ntty|String||XmlElement()||
|+|SubTp|String||XmlElement()||
|+|OthrTp|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RsltDtls""",RsltDtls),validElement(RsltDtls))|

---

## Enum ISO20022.Cain003001.VerificationEntity2Code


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

## Value ISO20022.Cain003001.VerificationValue1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VldtyEndTm|DateTime||XmlElement()||
|+|VldtyEndDt|DateTime||XmlElement()||
|+|DtTm|DateTime||XmlElement()||
|+|HexBinryVal|String||XmlElement()||
|+|BinryVal|String||XmlElement()||
|+|TxtVal|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""HexBinryVal""",HexBinryVal,"""([0-9A-F][0-9A-F]){1,9999)"""))|

---

## Value ISO20022.Cain003001.Wallet3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlData|global::System.Collections.Generic.List<ISO20022.Cain003001.AdditionalData1>||XmlElement()||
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
|+|Prvdr|ISO20022.Cain003001.PartyIdentification285||XmlElement()||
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

