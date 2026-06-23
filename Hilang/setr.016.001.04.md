# setr.016.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr016001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr016001.AdditionalAmount1Choice {
        + RsltgCshOut  : ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
        + AddtlCshIn  : ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Setr016001.AdditionalAmount1Choice *-- ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Setr016001.AdditionalAmount1Choice *-- ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Setr016001.AdditionalReference8 {
        + MsgNm  : String
        + RefIssr  : ISO20022.Setr016001.PartyIdentification113
        + Ref  : String
    }
    ISO20022.Setr016001.AdditionalReference8 *-- ISO20022.Setr016001.PartyIdentification113
    class ISO20022.Setr016001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Setr016001.AlternateSecurityIdentification7 {
        + IdSrc  : ISO20022.Setr016001.IdentificationSource1Choice
        + Id  : String
    }
    ISO20022.Setr016001.AlternateSecurityIdentification7 *-- ISO20022.Setr016001.IdentificationSource1Choice
    class ISO20022.Setr016001.CancelledReason12Choice {
        + NoSpcfdRsn  : String
        + Prtry  : ISO20022.Setr016001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr016001.CancelledReason12Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.CancelledStatusReason16 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr016001.CancelledReason12Choice
    }
    ISO20022.Setr016001.CancelledStatusReason16 *-- ISO20022.Setr016001.CancelledReason12Choice
    class ISO20022.Setr016001.CancelledStatusReason2Code {
        CANO = 
        CXLR = 
        CANP = 
        CANH = 
    }
    class ISO20022.Setr016001.ChargeType5Choice {
        + Prtry  : ISO20022.Setr016001.GenericIdentification47
        + Cd  : String
    }
    ISO20022.Setr016001.ChargeType5Choice *-- ISO20022.Setr016001.GenericIdentification47
    class ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice {
        + RsnDtls  : global::System.Collections.Generic.List~ISO20022.Setr016001.ConditionallyAcceptedStatusReason3~
        + NoSpcfdRsn  : String
    }
    ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice *-- ISO20022.Setr016001.ConditionallyAcceptedStatusReason3
    class ISO20022.Setr016001.ConditionallyAcceptedStatusReason2Code {
        CRED = 
        DUPL = 
        AWSM = 
        AWRM = 
        DOCC = 
    }
    class ISO20022.Setr016001.ConditionallyAcceptedStatusReason3 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr016001.ConditionallyAcceptedStatusReason3Choice
    }
    ISO20022.Setr016001.ConditionallyAcceptedStatusReason3 *-- ISO20022.Setr016001.ConditionallyAcceptedStatusReason3Choice
    class ISO20022.Setr016001.ConditionallyAcceptedStatusReason3Choice {
        + Prtry  : ISO20022.Setr016001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr016001.ConditionallyAcceptedStatusReason3Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.DateAndDateTimeChoice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Setr016001.DateFormat42Choice {
        + YrMnthDay  : DateTime
        + YrMnth  : String
    }
    class ISO20022.Setr016001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Setr016001.DistributionPolicy1Code {
        ACCU = 
        DIST = 
    }
    class ISO20022.Setr016001.ExpectedExecutionDetails2 {
        + XpctdCshSttlmDt  : DateTime
        + XpctdTradDtTm  : ISO20022.Setr016001.DateAndDateTimeChoice
    }
    ISO20022.Setr016001.ExpectedExecutionDetails2 *-- ISO20022.Setr016001.DateAndDateTimeChoice
    class ISO20022.Setr016001.ExpectedExecutionDetails4 {
        + XpctdCshSttlmDt  : DateTime
        + XpctdTradDtTm  : ISO20022.Setr016001.DateAndDateTimeChoice
    }
    ISO20022.Setr016001.ExpectedExecutionDetails4 *-- ISO20022.Setr016001.DateAndDateTimeChoice
    class ISO20022.Setr016001.Extension1 {
        + Txt  : String
        + PlcAndNm  : String
    }
    class ISO20022.Setr016001.Fee3 {
        + NewComrclAgrmtRefInd  : String
        + ComrclAgrmtRef  : String
        + RprdReqdRate  : Decimal
        + RprdReqdAmt  : ISO20022.Setr016001.ActiveCurrencyAndAmount
        + RprdDscntRate  : Decimal
        + RprdDscntAmt  : ISO20022.Setr016001.ActiveCurrencyAndAmount
        + RprdStdRate  : Decimal
        + RprdStdAmt  : ISO20022.Setr016001.ActiveCurrencyAndAmount
        + Tp  : ISO20022.Setr016001.ChargeType5Choice
    }
    ISO20022.Setr016001.Fee3 *-- ISO20022.Setr016001.ActiveCurrencyAndAmount
    ISO20022.Setr016001.Fee3 *-- ISO20022.Setr016001.ActiveCurrencyAndAmount
    ISO20022.Setr016001.Fee3 *-- ISO20022.Setr016001.ActiveCurrencyAndAmount
    ISO20022.Setr016001.Fee3 *-- ISO20022.Setr016001.ChargeType5Choice
    class ISO20022.Setr016001.FinancialInstrument57 {
        + SrsId  : ISO20022.Setr016001.Series1
        + PdctGrp  : String
        + DstrbtnPlcy  : String
        + SctiesForm  : String
        + ClssTp  : String
        + SplmtryId  : String
        + ShrtNm  : String
        + Nm  : String
        + Id  : ISO20022.Setr016001.SecurityIdentification25Choice
    }
    ISO20022.Setr016001.FinancialInstrument57 *-- ISO20022.Setr016001.Series1
    ISO20022.Setr016001.FinancialInstrument57 *-- ISO20022.Setr016001.SecurityIdentification25Choice
    class ISO20022.Setr016001.FormOfSecurity1Code {
        REGD = 
        BEAR = 
    }
    class ISO20022.Setr016001.FundOrderData5 {
        + QtdCcy  : String
        + UnitCcy  : String
        + SttlmAmt  : ISO20022.Setr016001.ActiveCurrencyAndAmount
        + HldgsRedRate  : Decimal
        + GrssAmt  : ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
        + NetAmt  : ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
        + UnitsNb  : Decimal
        + FinInstrmDtls  : ISO20022.Setr016001.FinancialInstrument57
        + InvstmtAcctDtls  : ISO20022.Setr016001.InvestmentAccount58
    }
    ISO20022.Setr016001.FundOrderData5 *-- ISO20022.Setr016001.ActiveCurrencyAndAmount
    ISO20022.Setr016001.FundOrderData5 *-- ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Setr016001.FundOrderData5 *-- ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Setr016001.FundOrderData5 *-- ISO20022.Setr016001.FinancialInstrument57
    ISO20022.Setr016001.FundOrderData5 *-- ISO20022.Setr016001.InvestmentAccount58
    class ISO20022.Setr016001.FundOrderData6 {
        + QtdCcy  : String
        + UnitCcy  : String
        + AddtlAmt  : ISO20022.Setr016001.AdditionalAmount1Choice
        + SttlmMtd  : String
        + SttlmAmt  : ISO20022.Setr016001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr016001.FundOrderData6 *-- ISO20022.Setr016001.AdditionalAmount1Choice
    ISO20022.Setr016001.FundOrderData6 *-- ISO20022.Setr016001.ActiveCurrencyAndAmount
    class ISO20022.Setr016001.GateHoldBack1Code {
        HOLD = 
        GATE = 
    }
    class ISO20022.Setr016001.GenericIdentification1 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Setr016001.GenericIdentification47 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr016001.HoldBackInformation3 {
        + RedCmpltn  : String
        + FinInstrmNm  : String
        + FinInstrmId  : ISO20022.Setr016001.SecurityIdentification25Choice
        + XpctdRlsDt  : DateTime
        + Amt  : ISO20022.Setr016001.ActiveCurrencyAndAmount
        + Tp  : String
    }
    ISO20022.Setr016001.HoldBackInformation3 *-- ISO20022.Setr016001.SecurityIdentification25Choice
    ISO20022.Setr016001.HoldBackInformation3 *-- ISO20022.Setr016001.ActiveCurrencyAndAmount
    class ISO20022.Setr016001.IdentificationSource1Choice {
        + Prtry  : String
        + Dmst  : String
    }
    class ISO20022.Setr016001.InRepairStatusReason1Code {
        COMA = 
    }
    class ISO20022.Setr016001.InRepairStatusReason4 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr016001.InRepairStatusReason5Choice
    }
    ISO20022.Setr016001.InRepairStatusReason4 *-- ISO20022.Setr016001.InRepairStatusReason5Choice
    class ISO20022.Setr016001.InRepairStatusReason4Choice {
        + RsnDtls  : global::System.Collections.Generic.List~ISO20022.Setr016001.InRepairStatusReason4~
        + NoSpcfdRsn  : String
    }
    ISO20022.Setr016001.InRepairStatusReason4Choice *-- ISO20022.Setr016001.InRepairStatusReason4
    class ISO20022.Setr016001.InRepairStatusReason5Choice {
        + Prtry  : ISO20022.Setr016001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr016001.InRepairStatusReason5Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.IndividualOrderStatusAndReason7 {
        + GtgOrHldBckDtls  : ISO20022.Setr016001.HoldBackInformation3
        + NewDtls  : ISO20022.Setr016001.ExpectedExecutionDetails4
        + OrdrData  : ISO20022.Setr016001.FundOrderData5
        + StsInitr  : ISO20022.Setr016001.PartyIdentification113
        + RprdFee  : global::System.Collections.Generic.List~ISO20022.Setr016001.Fee3~
        + OrdrSts  : ISO20022.Setr016001.OrderStatus5Choice
        + CxlRef  : String
        + DealRef  : String
        + ClntRef  : String
        + OrdrRef  : String
        + MstrRef  : String
    }
    ISO20022.Setr016001.IndividualOrderStatusAndReason7 *-- ISO20022.Setr016001.HoldBackInformation3
    ISO20022.Setr016001.IndividualOrderStatusAndReason7 *-- ISO20022.Setr016001.ExpectedExecutionDetails4
    ISO20022.Setr016001.IndividualOrderStatusAndReason7 *-- ISO20022.Setr016001.FundOrderData5
    ISO20022.Setr016001.IndividualOrderStatusAndReason7 *-- ISO20022.Setr016001.PartyIdentification113
    ISO20022.Setr016001.IndividualOrderStatusAndReason7 *-- ISO20022.Setr016001.Fee3
    ISO20022.Setr016001.IndividualOrderStatusAndReason7 *-- ISO20022.Setr016001.OrderStatus5Choice
    class ISO20022.Setr016001.InvestmentAccount58 {
        + SubAcctDtls  : ISO20022.Setr016001.SubAccount6
        + OrdrOrgtrElgblty  : String
        + AcctSvcr  : ISO20022.Setr016001.PartyIdentification113
        + OwnrId  : global::System.Collections.Generic.List~ISO20022.Setr016001.PartyIdentification113~
        + AcctDsgnt  : String
        + AcctNm  : String
        + AcctId  : String
    }
    ISO20022.Setr016001.InvestmentAccount58 *-- ISO20022.Setr016001.SubAccount6
    ISO20022.Setr016001.InvestmentAccount58 *-- ISO20022.Setr016001.PartyIdentification113
    ISO20022.Setr016001.InvestmentAccount58 *-- ISO20022.Setr016001.PartyIdentification113
    class ISO20022.Setr016001.InvestmentFundFee1Code {
        PENA = 
        REGF = 
        UCIC = 
        SWIT = 
        SHIP = 
        CHAR = 
        PREM = 
        POST = 
        ADDF = 
        INIT = 
        FEND = 
        DLEV = 
        CBCH = 
        CDSC = 
        CDPL = 
        COMM = 
        BRKF = 
        BEND = 
    }
    class ISO20022.Setr016001.LegIdentification1Choice {
        + SbcptLegId  : String
        + RedLegId  : String
    }
    class ISO20022.Setr016001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Setr016001.NameAndAddress5 {
        + Adr  : ISO20022.Setr016001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Setr016001.NameAndAddress5 *-- ISO20022.Setr016001.PostalAddress1
    class ISO20022.Setr016001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Setr016001.OrderInstructionStatusReportV04 {
        # MsgId  : ISO20022.Setr016001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Setr016001.Extension1~
        + StsRpt  : ISO20022.Setr016001.Status24Choice
        + Ref  : ISO20022.Setr016001.References61Choice
    }
    ISO20022.Setr016001.OrderInstructionStatusReportV04 *-- ISO20022.Setr016001.MessageIdentification1
    ISO20022.Setr016001.OrderInstructionStatusReportV04 *-- ISO20022.Setr016001.Extension1
    ISO20022.Setr016001.OrderInstructionStatusReportV04 *-- ISO20022.Setr016001.Status24Choice
    ISO20022.Setr016001.OrderInstructionStatusReportV04 *-- ISO20022.Setr016001.References61Choice
    class ISO20022.Setr016001.OrderOriginatorEligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Setr016001.OrderStatus3Choice {
        + PrtlySttld  : ISO20022.Setr016001.PartiallySettledStatus10
        + Sspd  : ISO20022.Setr016001.SuspendedStatusReason4Choice
        + Rjctd  : global::System.Collections.Generic.List~ISO20022.Setr016001.RejectedStatus9~
        + CondlyAccptd  : ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice
        + Canc  : ISO20022.Setr016001.CancelledStatusReason16
        + Sts  : String
    }
    ISO20022.Setr016001.OrderStatus3Choice *-- ISO20022.Setr016001.PartiallySettledStatus10
    ISO20022.Setr016001.OrderStatus3Choice *-- ISO20022.Setr016001.SuspendedStatusReason4Choice
    ISO20022.Setr016001.OrderStatus3Choice *-- ISO20022.Setr016001.RejectedStatus9
    ISO20022.Setr016001.OrderStatus3Choice *-- ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice
    ISO20022.Setr016001.OrderStatus3Choice *-- ISO20022.Setr016001.CancelledStatusReason16
    class ISO20022.Setr016001.OrderStatus4Choice {
        + PrtlySttld  : ISO20022.Setr016001.PartiallySettledStatus10
        + InRpr  : ISO20022.Setr016001.InRepairStatusReason4Choice
        + Sspd  : ISO20022.Setr016001.SuspendedStatusReason4Choice
        + Rjctd  : global::System.Collections.Generic.List~ISO20022.Setr016001.RejectedStatus9~
        + CondlyAccptd  : ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice
        + Canc  : ISO20022.Setr016001.CancelledStatusReason16
        + Sts  : String
    }
    ISO20022.Setr016001.OrderStatus4Choice *-- ISO20022.Setr016001.PartiallySettledStatus10
    ISO20022.Setr016001.OrderStatus4Choice *-- ISO20022.Setr016001.InRepairStatusReason4Choice
    ISO20022.Setr016001.OrderStatus4Choice *-- ISO20022.Setr016001.SuspendedStatusReason4Choice
    ISO20022.Setr016001.OrderStatus4Choice *-- ISO20022.Setr016001.RejectedStatus9
    ISO20022.Setr016001.OrderStatus4Choice *-- ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice
    ISO20022.Setr016001.OrderStatus4Choice *-- ISO20022.Setr016001.CancelledStatusReason16
    class ISO20022.Setr016001.OrderStatus4Code {
        IACO = 
        OPOD = 
        DONF = 
        DONE = 
        CNFC = 
        CPNP = 
        SETT = 
        RECE = 
        STNP = 
        COSE = 
        PACK = 
    }
    class ISO20022.Setr016001.OrderStatus5Choice {
        + PrtlySttld  : ISO20022.Setr016001.PartiallySettledStatus10
        + InRpr  : ISO20022.Setr016001.InRepairStatusReason4Choice
        + Sspd  : ISO20022.Setr016001.SuspendedStatusReason4Choice
        + Rjctd  : global::System.Collections.Generic.List~ISO20022.Setr016001.RejectedStatus9~
        + CondlyAccptd  : ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice
        + Canc  : ISO20022.Setr016001.CancelledStatusReason16
        + Sts  : String
    }
    ISO20022.Setr016001.OrderStatus5Choice *-- ISO20022.Setr016001.PartiallySettledStatus10
    ISO20022.Setr016001.OrderStatus5Choice *-- ISO20022.Setr016001.InRepairStatusReason4Choice
    ISO20022.Setr016001.OrderStatus5Choice *-- ISO20022.Setr016001.SuspendedStatusReason4Choice
    ISO20022.Setr016001.OrderStatus5Choice *-- ISO20022.Setr016001.RejectedStatus9
    ISO20022.Setr016001.OrderStatus5Choice *-- ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice
    ISO20022.Setr016001.OrderStatus5Choice *-- ISO20022.Setr016001.CancelledStatusReason16
    class ISO20022.Setr016001.OrderStatusAndReason10 {
        + StsInitr  : ISO20022.Setr016001.PartyIdentification113
        + OrdrSts  : ISO20022.Setr016001.OrderStatus3Choice
        + MstrRef  : String
    }
    ISO20022.Setr016001.OrderStatusAndReason10 *-- ISO20022.Setr016001.PartyIdentification113
    ISO20022.Setr016001.OrderStatusAndReason10 *-- ISO20022.Setr016001.OrderStatus3Choice
    class ISO20022.Setr016001.PartiallySettled21Choice {
        + Prtry  : ISO20022.Setr016001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr016001.PartiallySettled21Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.PartiallySettledStatus10 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr016001.PartiallySettled21Choice
    }
    ISO20022.Setr016001.PartiallySettledStatus10 *-- ISO20022.Setr016001.PartiallySettled21Choice
    class ISO20022.Setr016001.PartyIdentification113 {
        + LEI  : String
        + Pty  : ISO20022.Setr016001.PartyIdentification90Choice
    }
    ISO20022.Setr016001.PartyIdentification113 *-- ISO20022.Setr016001.PartyIdentification90Choice
    class ISO20022.Setr016001.PartyIdentification90Choice {
        + NmAndAdr  : ISO20022.Setr016001.NameAndAddress5
        + PrtryId  : ISO20022.Setr016001.GenericIdentification1
        + AnyBIC  : String
    }
    ISO20022.Setr016001.PartyIdentification90Choice *-- ISO20022.Setr016001.NameAndAddress5
    ISO20022.Setr016001.PartyIdentification90Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Setr016001.RedemptionCompletion1Code {
        RED1 = 
        RED0 = 
    }
    class ISO20022.Setr016001.References61Choice {
        + OthrRef  : global::System.Collections.Generic.List~ISO20022.Setr016001.AdditionalReference8~
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Setr016001.AdditionalReference8~
    }
    ISO20022.Setr016001.References61Choice *-- ISO20022.Setr016001.AdditionalReference8
    ISO20022.Setr016001.References61Choice *-- ISO20022.Setr016001.AdditionalReference8
    class ISO20022.Setr016001.RejectedReason20Choice {
        + Prtry  : ISO20022.Setr016001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr016001.RejectedReason20Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.RejectedStatus9 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr016001.RejectedReason20Choice
    }
    ISO20022.Setr016001.RejectedStatus9 *-- ISO20022.Setr016001.RejectedReason20Choice
    class ISO20022.Setr016001.RejectedStatusReason11Code {
        POIN = 
        UNSC = 
        ULNK = 
        URSC = 
        UPAY = 
        UNAV = 
        UDCY = 
        UWAI = 
        DTRD = 
        SLOW = 
        LATE = 
        SHIG = 
        IEXE = 
        SETR = 
        DEPT = 
        DDAT = 
        NCRR = 
        ISAF = 
        RTGS = 
        IVAG = 
        PLCE = 
        PHYS = 
        DLVY = 
        PRCT = 
        IPAY = 
        SECU = 
        MONY = 
        NSLA = 
        NRGM = 
        LOCK = 
        SAFE = 
        DMON = 
        DFOR = 
        IOTP = 
        ICTR = 
        CASH = 
        INTE = 
        INSU = 
        IPAC = 
        CLOS = 
        DQUA = 
        IDNA = 
        DSEC = 
        FEEE = 
        ORRF = 
        IDDB = 
        ICAG = 
        CUTO = 
        BMRV = 
        BMRA = 
        BMIN = 
        ILLI = 
        ADEA = 
        DOCC = 
        BLTR = 
        BLCA = 
    }
    class ISO20022.Setr016001.SecurityIdentification25Choice {
        + OthrPrtryId  : ISO20022.Setr016001.AlternateSecurityIdentification7
        + Cmon  : String
        + Belgn  : String
        + SCVM  : String
        + Vlrn  : String
        + Dtch  : String
        + Wrtppr  : String
        + QUICK  : String
        + CTA  : String
        + Blmbrg  : String
        + TckrSymb  : String
        + RIC  : String
        + CUSIP  : String
        + SEDOL  : String
        + ISIN  : String
    }
    ISO20022.Setr016001.SecurityIdentification25Choice *-- ISO20022.Setr016001.AlternateSecurityIdentification7
    class ISO20022.Setr016001.Series1 {
        + SrsNm  : String
        + SrsDt  : ISO20022.Setr016001.DateFormat42Choice
    }
    ISO20022.Setr016001.Series1 *-- ISO20022.Setr016001.DateFormat42Choice
    class ISO20022.Setr016001.SettledStatusReason2Code {
        UPST = 
        UCPS = 
        GAT1 = 
        GATM = 
        CPST = 
    }
    class ISO20022.Setr016001.Status24Choice {
        + SwtchOrdrDtlsRpt  : global::System.Collections.Generic.List~ISO20022.Setr016001.SwitchOrderStatusAndReason2~
        + IndvOrdrDtlsRpt  : global::System.Collections.Generic.List~ISO20022.Setr016001.IndividualOrderStatusAndReason7~
        + OrdrDtlsRpt  : ISO20022.Setr016001.OrderStatusAndReason10
    }
    ISO20022.Setr016001.Status24Choice *-- ISO20022.Setr016001.SwitchOrderStatusAndReason2
    ISO20022.Setr016001.Status24Choice *-- ISO20022.Setr016001.IndividualOrderStatusAndReason7
    ISO20022.Setr016001.Status24Choice *-- ISO20022.Setr016001.OrderStatusAndReason10
    class ISO20022.Setr016001.SubAccount6 {
        + AcctDsgnt  : String
        + Chrtc  : String
        + Nm  : String
        + Id  : String
    }
    class ISO20022.Setr016001.SuspendedStatusReason3Code {
        FLOW = 
        PRIC = 
    }
    class ISO20022.Setr016001.SuspendedStatusReason4 {
        + AddtlInf  : String
        + Rsn  : ISO20022.Setr016001.SuspendedStatusReason5Choice
    }
    ISO20022.Setr016001.SuspendedStatusReason4 *-- ISO20022.Setr016001.SuspendedStatusReason5Choice
    class ISO20022.Setr016001.SuspendedStatusReason4Choice {
        + RsnDtls  : global::System.Collections.Generic.List~ISO20022.Setr016001.SuspendedStatusReason4~
        + NoSpcfdRsn  : String
    }
    ISO20022.Setr016001.SuspendedStatusReason4Choice *-- ISO20022.Setr016001.SuspendedStatusReason4
    class ISO20022.Setr016001.SuspendedStatusReason5Choice {
        + Prtry  : ISO20022.Setr016001.GenericIdentification1
        + Cd  : String
    }
    ISO20022.Setr016001.SuspendedStatusReason5Choice *-- ISO20022.Setr016001.GenericIdentification1
    class ISO20022.Setr016001.SwitchLegReferences2 {
        + FinInstrmDtls  : ISO20022.Setr016001.FinancialInstrument57
        + InvstmtAcctDtls  : ISO20022.Setr016001.InvestmentAccount58
        + RprdFee  : global::System.Collections.Generic.List~ISO20022.Setr016001.Fee3~
        + LegRjctnRsn  : String
        + LegId  : ISO20022.Setr016001.LegIdentification1Choice
    }
    ISO20022.Setr016001.SwitchLegReferences2 *-- ISO20022.Setr016001.FinancialInstrument57
    ISO20022.Setr016001.SwitchLegReferences2 *-- ISO20022.Setr016001.InvestmentAccount58
    ISO20022.Setr016001.SwitchLegReferences2 *-- ISO20022.Setr016001.Fee3
    ISO20022.Setr016001.SwitchLegReferences2 *-- ISO20022.Setr016001.LegIdentification1Choice
    class ISO20022.Setr016001.SwitchOrderStatusAndReason2 {
        + NewDtls  : ISO20022.Setr016001.ExpectedExecutionDetails2
        + OrdrData  : ISO20022.Setr016001.FundOrderData6
        + StsInitr  : ISO20022.Setr016001.PartyIdentification113
        + LegInf  : global::System.Collections.Generic.List~ISO20022.Setr016001.SwitchLegReferences2~
        + OrdrSts  : ISO20022.Setr016001.OrderStatus4Choice
        + CxlRef  : String
        + DealRef  : String
        + ClntRef  : String
        + OrdrRef  : String
        + MstrRef  : String
    }
    ISO20022.Setr016001.SwitchOrderStatusAndReason2 *-- ISO20022.Setr016001.ExpectedExecutionDetails2
    ISO20022.Setr016001.SwitchOrderStatusAndReason2 *-- ISO20022.Setr016001.FundOrderData6
    ISO20022.Setr016001.SwitchOrderStatusAndReason2 *-- ISO20022.Setr016001.PartyIdentification113
    ISO20022.Setr016001.SwitchOrderStatusAndReason2 *-- ISO20022.Setr016001.SwitchLegReferences2
    ISO20022.Setr016001.SwitchOrderStatusAndReason2 *-- ISO20022.Setr016001.OrderStatus4Choice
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

## Value ISO20022.Setr016001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr016001.AdditionalAmount1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgCshOut|ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|AddtlCshIn|ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgCshOut),validElement(AddtlCshIn),validChoice(RsltgCshOut,AddtlCshIn))|

---

## Value ISO20022.Setr016001.AdditionalReference8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MsgNm|String||XmlElement()||
|+|RefIssr|ISO20022.Setr016001.PartyIdentification113||XmlElement()||
|+|Ref|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RefIssr))|

---

## Enum ISO20022.Setr016001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Setr016001.AlternateSecurityIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdSrc|ISO20022.Setr016001.IdentificationSource1Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdSrc))|

---

## Value ISO20022.Setr016001.CancelledReason12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|Prtry|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(NoSpcfdRsn,Prtry,Cd))|

---

## Value ISO20022.Setr016001.CancelledStatusReason16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr016001.CancelledReason12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Enum ISO20022.Setr016001.CancelledStatusReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CANO|Int32||XmlEnum("""CANO""")||
||CXLR|Int32||XmlEnum("""CXLR""")||
||CANP|Int32||XmlEnum("""CANP""")||
||CANH|Int32||XmlEnum("""CANH""")||

---

## Value ISO20022.Setr016001.ChargeType5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr016001.GenericIdentification47||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnDtls|global::System.Collections.Generic.List<ISO20022.Setr016001.ConditionallyAcceptedStatusReason3>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RsnDtls""",RsnDtls),validList("""RsnDtls""",RsnDtls),validListMax("""RsnDtls""",RsnDtls,5),validElement(RsnDtls),validChoice(RsnDtls,NoSpcfdRsn))|

---

## Enum ISO20022.Setr016001.ConditionallyAcceptedStatusReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CRED|Int32||XmlEnum("""CRED""")||
||DUPL|Int32||XmlEnum("""DUPL""")||
||AWSM|Int32||XmlEnum("""AWSM""")||
||AWRM|Int32||XmlEnum("""AWRM""")||
||DOCC|Int32||XmlEnum("""DOCC""")||

---

## Value ISO20022.Setr016001.ConditionallyAcceptedStatusReason3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr016001.ConditionallyAcceptedStatusReason3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Setr016001.ConditionallyAcceptedStatusReason3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr016001.DateAndDateTimeChoice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Setr016001.DateFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|YrMnthDay|DateTime||XmlElement()||
|+|YrMnth|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(YrMnthDay,YrMnth))|

---

## Enum ISO20022.Setr016001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Enum ISO20022.Setr016001.DistributionPolicy1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACCU|Int32||XmlEnum("""ACCU""")||
||DIST|Int32||XmlEnum("""DIST""")||

---

## Type ISO20022.Setr016001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrdrInstrStsRpt|ISO20022.Setr016001.OrderInstructionStatusReportV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrdrInstrStsRpt))|

---

## Value ISO20022.Setr016001.ExpectedExecutionDetails2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XpctdCshSttlmDt|DateTime||XmlElement()||
|+|XpctdTradDtTm|ISO20022.Setr016001.DateAndDateTimeChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(XpctdTradDtTm))|

---

## Value ISO20022.Setr016001.ExpectedExecutionDetails4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XpctdCshSttlmDt|DateTime||XmlElement()||
|+|XpctdTradDtTm|ISO20022.Setr016001.DateAndDateTimeChoice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(XpctdTradDtTm))|

---

## Value ISO20022.Setr016001.Extension1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Txt|String||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr016001.Fee3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NewComrclAgrmtRefInd|String||XmlElement()||
|+|ComrclAgrmtRef|String||XmlElement()||
|+|RprdReqdRate|Decimal||XmlElement()||
|+|RprdReqdAmt|ISO20022.Setr016001.ActiveCurrencyAndAmount||XmlElement()||
|+|RprdDscntRate|Decimal||XmlElement()||
|+|RprdDscntAmt|ISO20022.Setr016001.ActiveCurrencyAndAmount||XmlElement()||
|+|RprdStdRate|Decimal||XmlElement()||
|+|RprdStdAmt|ISO20022.Setr016001.ActiveCurrencyAndAmount||XmlElement()||
|+|Tp|ISO20022.Setr016001.ChargeType5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RprdReqdAmt),validElement(RprdDscntAmt),validElement(RprdStdAmt),validElement(Tp))|

---

## Value ISO20022.Setr016001.FinancialInstrument57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrsId|ISO20022.Setr016001.Series1||XmlElement()||
|+|PdctGrp|String||XmlElement()||
|+|DstrbtnPlcy|String||XmlElement()||
|+|SctiesForm|String||XmlElement()||
|+|ClssTp|String||XmlElement()||
|+|SplmtryId|String||XmlElement()||
|+|ShrtNm|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Setr016001.SecurityIdentification25Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SrsId),validElement(Id))|

---

## Enum ISO20022.Setr016001.FormOfSecurity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REGD|Int32||XmlEnum("""REGD""")||
||BEAR|Int32||XmlEnum("""BEAR""")||

---

## Value ISO20022.Setr016001.FundOrderData5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
|+|SttlmAmt|ISO20022.Setr016001.ActiveCurrencyAndAmount||XmlElement()||
|+|HldgsRedRate|Decimal||XmlElement()||
|+|GrssAmt|ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|NetAmt|ISO20022.Setr016001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|UnitsNb|Decimal||XmlElement()||
|+|FinInstrmDtls|ISO20022.Setr016001.FinancialInstrument57||XmlElement()||
|+|InvstmtAcctDtls|ISO20022.Setr016001.InvestmentAccount58||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""),validElement(SttlmAmt),validElement(GrssAmt),validElement(NetAmt),validElement(FinInstrmDtls),validElement(InvstmtAcctDtls))|

---

## Value ISO20022.Setr016001.FundOrderData6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
|+|AddtlAmt|ISO20022.Setr016001.AdditionalAmount1Choice||XmlElement()||
|+|SttlmMtd|String||XmlElement()||
|+|SttlmAmt|ISO20022.Setr016001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""),validElement(AddtlAmt),validElement(SttlmAmt))|

---

## Enum ISO20022.Setr016001.GateHoldBack1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||HOLD|Int32||XmlEnum("""HOLD""")||
||GATE|Int32||XmlEnum("""GATE""")||

---

## Value ISO20022.Setr016001.GenericIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr016001.GenericIdentification47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""SchmeNm""",SchmeNm,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Issr""",Issr,"""[a-zA-Z0-9]{1,4}"""),validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Setr016001.HoldBackInformation3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RedCmpltn|String||XmlElement()||
|+|FinInstrmNm|String||XmlElement()||
|+|FinInstrmId|ISO20022.Setr016001.SecurityIdentification25Choice||XmlElement()||
|+|XpctdRlsDt|DateTime||XmlElement()||
|+|Amt|ISO20022.Setr016001.ActiveCurrencyAndAmount||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmId),validElement(Amt))|

---

## Value ISO20022.Setr016001.IdentificationSource1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Dmst|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Dmst""",Dmst,"""[A-Z]{2,2}"""),validChoice(Prtry,Dmst))|

---

## Enum ISO20022.Setr016001.InRepairStatusReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||COMA|Int32||XmlEnum("""COMA""")||

---

## Value ISO20022.Setr016001.InRepairStatusReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr016001.InRepairStatusReason5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Setr016001.InRepairStatusReason4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnDtls|global::System.Collections.Generic.List<ISO20022.Setr016001.InRepairStatusReason4>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RsnDtls""",RsnDtls),validList("""RsnDtls""",RsnDtls),validListMax("""RsnDtls""",RsnDtls,5),validElement(RsnDtls),validChoice(RsnDtls,NoSpcfdRsn))|

---

## Value ISO20022.Setr016001.InRepairStatusReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr016001.IndividualOrderStatusAndReason7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GtgOrHldBckDtls|ISO20022.Setr016001.HoldBackInformation3||XmlElement()||
|+|NewDtls|ISO20022.Setr016001.ExpectedExecutionDetails4||XmlElement()||
|+|OrdrData|ISO20022.Setr016001.FundOrderData5||XmlElement()||
|+|StsInitr|ISO20022.Setr016001.PartyIdentification113||XmlElement()||
|+|RprdFee|global::System.Collections.Generic.List<ISO20022.Setr016001.Fee3>||XmlElement()||
|+|OrdrSts|ISO20022.Setr016001.OrderStatus5Choice||XmlElement()||
|+|CxlRef|String||XmlElement()||
|+|DealRef|String||XmlElement()||
|+|ClntRef|String||XmlElement()||
|+|OrdrRef|String||XmlElement()||
|+|MstrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GtgOrHldBckDtls),validElement(NewDtls),validElement(OrdrData),validElement(StsInitr),validList("""RprdFee""",RprdFee),validListMax("""RprdFee""",RprdFee,10),validElement(RprdFee),validElement(OrdrSts))|

---

## Value ISO20022.Setr016001.InvestmentAccount58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SubAcctDtls|ISO20022.Setr016001.SubAccount6||XmlElement()||
|+|OrdrOrgtrElgblty|String||XmlElement()||
|+|AcctSvcr|ISO20022.Setr016001.PartyIdentification113||XmlElement()||
|+|OwnrId|global::System.Collections.Generic.List<ISO20022.Setr016001.PartyIdentification113>||XmlElement()||
|+|AcctDsgnt|String||XmlElement()||
|+|AcctNm|String||XmlElement()||
|+|AcctId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SubAcctDtls),validElement(AcctSvcr),validList("""OwnrId""",OwnrId),validElement(OwnrId))|

---

## Enum ISO20022.Setr016001.InvestmentFundFee1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PENA|Int32||XmlEnum("""PENA""")||
||REGF|Int32||XmlEnum("""REGF""")||
||UCIC|Int32||XmlEnum("""UCIC""")||
||SWIT|Int32||XmlEnum("""SWIT""")||
||SHIP|Int32||XmlEnum("""SHIP""")||
||CHAR|Int32||XmlEnum("""CHAR""")||
||PREM|Int32||XmlEnum("""PREM""")||
||POST|Int32||XmlEnum("""POST""")||
||ADDF|Int32||XmlEnum("""ADDF""")||
||INIT|Int32||XmlEnum("""INIT""")||
||FEND|Int32||XmlEnum("""FEND""")||
||DLEV|Int32||XmlEnum("""DLEV""")||
||CBCH|Int32||XmlEnum("""CBCH""")||
||CDSC|Int32||XmlEnum("""CDSC""")||
||CDPL|Int32||XmlEnum("""CDPL""")||
||COMM|Int32||XmlEnum("""COMM""")||
||BRKF|Int32||XmlEnum("""BRKF""")||
||BEND|Int32||XmlEnum("""BEND""")||

---

## Value ISO20022.Setr016001.LegIdentification1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SbcptLegId|String||XmlElement()||
|+|RedLegId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(SbcptLegId,RedLegId))|

---

## Value ISO20022.Setr016001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr016001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr016001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Setr016001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Entity ISO20022.Setr016001.OrderInstructionStatusReportV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Setr016001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Setr016001.Extension1>||XmlElement()||
|+|StsRpt|ISO20022.Setr016001.Status24Choice||XmlElement()||
|+|Ref|ISO20022.Setr016001.References61Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(StsRpt),validElement(Ref),validElement(MsgId))|

---

## Enum ISO20022.Setr016001.OrderOriginatorEligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Setr016001.OrderStatus3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtlySttld|ISO20022.Setr016001.PartiallySettledStatus10||XmlElement()||
|+|Sspd|ISO20022.Setr016001.SuspendedStatusReason4Choice||XmlElement()||
|+|Rjctd|global::System.Collections.Generic.List<ISO20022.Setr016001.RejectedStatus9>||XmlElement()||
|+|CondlyAccptd|ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice||XmlElement()||
|+|Canc|ISO20022.Setr016001.CancelledStatusReason16||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtlySttld),validElement(Sspd),validRequired("""Rjctd""",Rjctd),validList("""Rjctd""",Rjctd),validListMax("""Rjctd""",Rjctd,10),validElement(Rjctd),validElement(CondlyAccptd),validElement(Canc),validChoice(PrtlySttld,Sspd,Rjctd,CondlyAccptd,Canc,Sts))|

---

## Value ISO20022.Setr016001.OrderStatus4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtlySttld|ISO20022.Setr016001.PartiallySettledStatus10||XmlElement()||
|+|InRpr|ISO20022.Setr016001.InRepairStatusReason4Choice||XmlElement()||
|+|Sspd|ISO20022.Setr016001.SuspendedStatusReason4Choice||XmlElement()||
|+|Rjctd|global::System.Collections.Generic.List<ISO20022.Setr016001.RejectedStatus9>||XmlElement()||
|+|CondlyAccptd|ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice||XmlElement()||
|+|Canc|ISO20022.Setr016001.CancelledStatusReason16||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtlySttld),validElement(InRpr),validElement(Sspd),validRequired("""Rjctd""",Rjctd),validList("""Rjctd""",Rjctd),validListMax("""Rjctd""",Rjctd,10),validElement(Rjctd),validElement(CondlyAccptd),validElement(Canc),validChoice(PrtlySttld,InRpr,Sspd,Rjctd,CondlyAccptd,Canc,Sts))|

---

## Enum ISO20022.Setr016001.OrderStatus4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||IACO|Int32||XmlEnum("""IACO""")||
||OPOD|Int32||XmlEnum("""OPOD""")||
||DONF|Int32||XmlEnum("""DONF""")||
||DONE|Int32||XmlEnum("""DONE""")||
||CNFC|Int32||XmlEnum("""CNFC""")||
||CPNP|Int32||XmlEnum("""CPNP""")||
||SETT|Int32||XmlEnum("""SETT""")||
||RECE|Int32||XmlEnum("""RECE""")||
||STNP|Int32||XmlEnum("""STNP""")||
||COSE|Int32||XmlEnum("""COSE""")||
||PACK|Int32||XmlEnum("""PACK""")||

---

## Value ISO20022.Setr016001.OrderStatus5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtlySttld|ISO20022.Setr016001.PartiallySettledStatus10||XmlElement()||
|+|InRpr|ISO20022.Setr016001.InRepairStatusReason4Choice||XmlElement()||
|+|Sspd|ISO20022.Setr016001.SuspendedStatusReason4Choice||XmlElement()||
|+|Rjctd|global::System.Collections.Generic.List<ISO20022.Setr016001.RejectedStatus9>||XmlElement()||
|+|CondlyAccptd|ISO20022.Setr016001.ConditionallyAcceptedStatus3Choice||XmlElement()||
|+|Canc|ISO20022.Setr016001.CancelledStatusReason16||XmlElement()||
|+|Sts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtlySttld),validElement(InRpr),validElement(Sspd),validRequired("""Rjctd""",Rjctd),validList("""Rjctd""",Rjctd),validListMax("""Rjctd""",Rjctd,10),validElement(Rjctd),validElement(CondlyAccptd),validElement(Canc),validChoice(PrtlySttld,InRpr,Sspd,Rjctd,CondlyAccptd,Canc,Sts))|

---

## Value ISO20022.Setr016001.OrderStatusAndReason10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StsInitr|ISO20022.Setr016001.PartyIdentification113||XmlElement()||
|+|OrdrSts|ISO20022.Setr016001.OrderStatus3Choice||XmlElement()||
|+|MstrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsInitr),validElement(OrdrSts))|

---

## Value ISO20022.Setr016001.PartiallySettled21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr016001.PartiallySettledStatus10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr016001.PartiallySettled21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Setr016001.PartyIdentification113


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|Pty|ISO20022.Setr016001.PartyIdentification90Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validElement(Pty))|

---

## Value ISO20022.Setr016001.PartyIdentification90Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr016001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Setr016001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Enum ISO20022.Setr016001.RedemptionCompletion1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RED1|Int32||XmlEnum("""RED1""")||
||RED0|Int32||XmlEnum("""RED0""")||

---

## Value ISO20022.Setr016001.References61Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrRef|global::System.Collections.Generic.List<ISO20022.Setr016001.AdditionalReference8>||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Setr016001.AdditionalReference8>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""OthrRef""",OthrRef),validList("""OthrRef""",OthrRef),validListMax("""OthrRef""",OthrRef,2),validElement(OthrRef),validRequired("""RltdRef""",RltdRef),validList("""RltdRef""",RltdRef),validListMax("""RltdRef""",RltdRef,2),validElement(RltdRef),validChoice(OthrRef,RltdRef))|

---

## Value ISO20022.Setr016001.RejectedReason20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr016001.RejectedStatus9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr016001.RejectedReason20Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Enum ISO20022.Setr016001.RejectedStatusReason11Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||POIN|Int32||XmlEnum("""POIN""")||
||UNSC|Int32||XmlEnum("""UNSC""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||URSC|Int32||XmlEnum("""URSC""")||
||UPAY|Int32||XmlEnum("""UPAY""")||
||UNAV|Int32||XmlEnum("""UNAV""")||
||UDCY|Int32||XmlEnum("""UDCY""")||
||UWAI|Int32||XmlEnum("""UWAI""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||SLOW|Int32||XmlEnum("""SLOW""")||
||LATE|Int32||XmlEnum("""LATE""")||
||SHIG|Int32||XmlEnum("""SHIG""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||SETR|Int32||XmlEnum("""SETR""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||ISAF|Int32||XmlEnum("""ISAF""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||IVAG|Int32||XmlEnum("""IVAG""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||DLVY|Int32||XmlEnum("""DLVY""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||IPAY|Int32||XmlEnum("""IPAY""")||
||SECU|Int32||XmlEnum("""SECU""")||
||MONY|Int32||XmlEnum("""MONY""")||
||NSLA|Int32||XmlEnum("""NSLA""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||LOCK|Int32||XmlEnum("""LOCK""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||DMON|Int32||XmlEnum("""DMON""")||
||DFOR|Int32||XmlEnum("""DFOR""")||
||IOTP|Int32||XmlEnum("""IOTP""")||
||ICTR|Int32||XmlEnum("""ICTR""")||
||CASH|Int32||XmlEnum("""CASH""")||
||INTE|Int32||XmlEnum("""INTE""")||
||INSU|Int32||XmlEnum("""INSU""")||
||IPAC|Int32||XmlEnum("""IPAC""")||
||CLOS|Int32||XmlEnum("""CLOS""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||IDNA|Int32||XmlEnum("""IDNA""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||FEEE|Int32||XmlEnum("""FEEE""")||
||ORRF|Int32||XmlEnum("""ORRF""")||
||IDDB|Int32||XmlEnum("""IDDB""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||CUTO|Int32||XmlEnum("""CUTO""")||
||BMRV|Int32||XmlEnum("""BMRV""")||
||BMRA|Int32||XmlEnum("""BMRA""")||
||BMIN|Int32||XmlEnum("""BMIN""")||
||ILLI|Int32||XmlEnum("""ILLI""")||
||ADEA|Int32||XmlEnum("""ADEA""")||
||DOCC|Int32||XmlEnum("""DOCC""")||
||BLTR|Int32||XmlEnum("""BLTR""")||
||BLCA|Int32||XmlEnum("""BLCA""")||

---

## Value ISO20022.Setr016001.SecurityIdentification25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrPrtryId|ISO20022.Setr016001.AlternateSecurityIdentification7||XmlElement()||
|+|Cmon|String||XmlElement()||
|+|Belgn|String||XmlElement()||
|+|SCVM|String||XmlElement()||
|+|Vlrn|String||XmlElement()||
|+|Dtch|String||XmlElement()||
|+|Wrtppr|String||XmlElement()||
|+|QUICK|String||XmlElement()||
|+|CTA|String||XmlElement()||
|+|Blmbrg|String||XmlElement()||
|+|TckrSymb|String||XmlElement()||
|+|RIC|String||XmlElement()||
|+|CUSIP|String||XmlElement()||
|+|SEDOL|String||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OthrPrtryId),validPattern("""Blmbrg""",Blmbrg,"""(BBG)[BCDFGHJKLMNPQRSTVWXYZ\d]{8}\d"""),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2}[A-Z0-9]{9,9}[0-9]{1,1}"""),validChoice(OthrPrtryId,Cmon,Belgn,SCVM,Vlrn,Dtch,Wrtppr,QUICK,CTA,Blmbrg,TckrSymb,RIC,CUSIP,SEDOL,ISIN))|

---

## Value ISO20022.Setr016001.Series1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SrsNm|String||XmlElement()||
|+|SrsDt|ISO20022.Setr016001.DateFormat42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SrsDt))|

---

## Enum ISO20022.Setr016001.SettledStatusReason2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UPST|Int32||XmlEnum("""UPST""")||
||UCPS|Int32||XmlEnum("""UCPS""")||
||GAT1|Int32||XmlEnum("""GAT1""")||
||GATM|Int32||XmlEnum("""GATM""")||
||CPST|Int32||XmlEnum("""CPST""")||

---

## Value ISO20022.Setr016001.Status24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SwtchOrdrDtlsRpt|global::System.Collections.Generic.List<ISO20022.Setr016001.SwitchOrderStatusAndReason2>||XmlElement()||
|+|IndvOrdrDtlsRpt|global::System.Collections.Generic.List<ISO20022.Setr016001.IndividualOrderStatusAndReason7>||XmlElement()||
|+|OrdrDtlsRpt|ISO20022.Setr016001.OrderStatusAndReason10||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""SwtchOrdrDtlsRpt""",SwtchOrdrDtlsRpt),validList("""SwtchOrdrDtlsRpt""",SwtchOrdrDtlsRpt),validElement(SwtchOrdrDtlsRpt),validRequired("""IndvOrdrDtlsRpt""",IndvOrdrDtlsRpt),validList("""IndvOrdrDtlsRpt""",IndvOrdrDtlsRpt),validElement(IndvOrdrDtlsRpt),validElement(OrdrDtlsRpt),validChoice(SwtchOrdrDtlsRpt,IndvOrdrDtlsRpt,OrdrDtlsRpt))|

---

## Value ISO20022.Setr016001.SubAccount6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctDsgnt|String||XmlElement()||
|+|Chrtc|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Setr016001.SuspendedStatusReason3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FLOW|Int32||XmlEnum("""FLOW""")||
||PRIC|Int32||XmlEnum("""PRIC""")||

---

## Value ISO20022.Setr016001.SuspendedStatusReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr016001.SuspendedStatusReason5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Setr016001.SuspendedStatusReason4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsnDtls|global::System.Collections.Generic.List<ISO20022.Setr016001.SuspendedStatusReason4>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RsnDtls""",RsnDtls),validList("""RsnDtls""",RsnDtls),validListMax("""RsnDtls""",RsnDtls,5),validElement(RsnDtls),validChoice(RsnDtls,NoSpcfdRsn))|

---

## Value ISO20022.Setr016001.SuspendedStatusReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr016001.GenericIdentification1||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr016001.SwitchLegReferences2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmDtls|ISO20022.Setr016001.FinancialInstrument57||XmlElement()||
|+|InvstmtAcctDtls|ISO20022.Setr016001.InvestmentAccount58||XmlElement()||
|+|RprdFee|global::System.Collections.Generic.List<ISO20022.Setr016001.Fee3>||XmlElement()||
|+|LegRjctnRsn|String||XmlElement()||
|+|LegId|ISO20022.Setr016001.LegIdentification1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmDtls),validElement(InvstmtAcctDtls),validList("""RprdFee""",RprdFee),validListMax("""RprdFee""",RprdFee,10),validElement(RprdFee),validElement(LegId))|

---

## Value ISO20022.Setr016001.SwitchOrderStatusAndReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NewDtls|ISO20022.Setr016001.ExpectedExecutionDetails2||XmlElement()||
|+|OrdrData|ISO20022.Setr016001.FundOrderData6||XmlElement()||
|+|StsInitr|ISO20022.Setr016001.PartyIdentification113||XmlElement()||
|+|LegInf|global::System.Collections.Generic.List<ISO20022.Setr016001.SwitchLegReferences2>||XmlElement()||
|+|OrdrSts|ISO20022.Setr016001.OrderStatus4Choice||XmlElement()||
|+|CxlRef|String||XmlElement()||
|+|DealRef|String||XmlElement()||
|+|ClntRef|String||XmlElement()||
|+|OrdrRef|String||XmlElement()||
|+|MstrRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NewDtls),validElement(OrdrData),validElement(StsInitr),validList("""LegInf""",LegInf),validElement(LegInf),validElement(OrdrSts))|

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

