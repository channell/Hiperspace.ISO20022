# setr.044.001.04
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr044001.AccountIdentification55Choice {
        + PrtryAcct  : ISO20022.Setr044001.SimpleIdentificationInformation2
        + UPIC  : String
        + BBAN  : String
        + IBAN  : String
    }
    ISO20022.Setr044001.AccountIdentification55Choice *-- ISO20022.Setr044001.SimpleIdentificationInformation2
    class ISO20022.Setr044001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr044001.ActiveOrHistoricCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Setr044001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Setr044001.AffirmationReason2 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.UnaffirmedReason3Choice
    }
    ISO20022.Setr044001.AffirmationReason2 *-- ISO20022.Setr044001.UnaffirmedReason3Choice
    class ISO20022.Setr044001.AffirmationReason2Choice {
        + NoSpcfdRsn  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.AffirmationReason2~
    }
    ISO20022.Setr044001.AffirmationReason2Choice *-- ISO20022.Setr044001.AffirmationReason2
    class ISO20022.Setr044001.AffirmationStatus11Choice {
        + PrtrySts  : ISO20022.Setr044001.ProprietaryStatusAndReason6
        + Uaffrmd  : ISO20022.Setr044001.AffirmationReason2Choice
        + Affrmd  : ISO20022.Setr044001.ProprietaryReason4
    }
    ISO20022.Setr044001.AffirmationStatus11Choice *-- ISO20022.Setr044001.ProprietaryStatusAndReason6
    ISO20022.Setr044001.AffirmationStatus11Choice *-- ISO20022.Setr044001.AffirmationReason2Choice
    ISO20022.Setr044001.AffirmationStatus11Choice *-- ISO20022.Setr044001.ProprietaryReason4
    class ISO20022.Setr044001.AllegementMatchingReason2 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.AllegementReason2Choice
    }
    ISO20022.Setr044001.AllegementMatchingReason2 *-- ISO20022.Setr044001.AllegementReason2Choice
    class ISO20022.Setr044001.AllegementReason1Code {
        ALG1 = 
    }
    class ISO20022.Setr044001.AllegementReason2Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.AllegementReason2Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.AlternatePartyIdentification8 {
        + AltrnId  : String
        + Ctry  : String
        + IdTp  : ISO20022.Setr044001.IdentificationType43Choice
    }
    ISO20022.Setr044001.AlternatePartyIdentification8 *-- ISO20022.Setr044001.IdentificationType43Choice
    class ISO20022.Setr044001.AmountAndDirection29 {
        + FXDtls  : ISO20022.Setr044001.ForeignExchangeTerms18
        + OrgnlCcyAndOrdrdAmt  : ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount
        + CdtDbtInd  : String
        + Amt  : ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount
    }
    ISO20022.Setr044001.AmountAndDirection29 *-- ISO20022.Setr044001.ForeignExchangeTerms18
    ISO20022.Setr044001.AmountAndDirection29 *-- ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount
    ISO20022.Setr044001.AmountAndDirection29 *-- ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount
    class ISO20022.Setr044001.AmountOrRate2Choice {
        + Rate  : Decimal
        + Amt  : ISO20022.Setr044001.ActiveCurrencyAndAmount
    }
    ISO20022.Setr044001.AmountOrRate2Choice *-- ISO20022.Setr044001.ActiveCurrencyAndAmount
    class ISO20022.Setr044001.AwaitingAffirmationReason1Code {
        WAFF = 
    }
    class ISO20022.Setr044001.AwaitingAffirmationReason2 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.AwaitingAffirmationReason2Choice
    }
    ISO20022.Setr044001.AwaitingAffirmationReason2 *-- ISO20022.Setr044001.AwaitingAffirmationReason2Choice
    class ISO20022.Setr044001.AwaitingAffirmationReason2Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.AwaitingAffirmationReason2Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.AwaitingCancellationReason1Code {
        WCAN = 
    }
    class ISO20022.Setr044001.AwaitingCancellationReason2 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.AwaitingCancellationReason2Choice
    }
    ISO20022.Setr044001.AwaitingCancellationReason2 *-- ISO20022.Setr044001.AwaitingCancellationReason2Choice
    class ISO20022.Setr044001.AwaitingCancellationReason2Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.AwaitingCancellationReason2Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.BusinessProcessType1Code {
        DPLX = 
        IDEL = 
        THRU = 
        PROP = 
        RSAL = 
        PRAC = 
        NISP = 
        ISUP = 
    }
    class ISO20022.Setr044001.BusinessProcessType2Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.BusinessProcessType2Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.CalculationType1Code {
        WRST = 
        TRYL = 
        TTDT = 
        TXQV = 
        SPLL = 
        SHLF = 
        SEMI = 
        PRYL = 
        PRCL = 
        NXPT = 
        PNAV = 
        NXRF = 
        YTMA = 
        MARK = 
        LGAL = 
        LSYR = 
        LSQR = 
        LSMT = 
        LSCL = 
        NVFL = 
        FLAS = 
        GVEQ = 
        TRGR = 
        CUYI = 
        CMPD = 
        CLOS = 
        CHCL = 
        YTNC = 
        BOOK = 
        AVMA = 
        ISSU = 
        ANNU = 
        AFTX = 
    }
    class ISO20022.Setr044001.CallIn1Code {
        CFCC = 
        CFST = 
        CFAV = 
    }
    class ISO20022.Setr044001.CancellationProcessingStatus10Choice {
        + PrtrySts  : ISO20022.Setr044001.ProprietaryStatusAndReason6
        + CxlCmpltd  : ISO20022.Setr044001.ProprietaryReason4
        + CxlReqd  : ISO20022.Setr044001.ProprietaryReason4
        + CxlPdg  : ISO20022.Setr044001.CancellationReason39Choice
    }
    ISO20022.Setr044001.CancellationProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryStatusAndReason6
    ISO20022.Setr044001.CancellationProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.CancellationProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.CancellationProcessingStatus10Choice *-- ISO20022.Setr044001.CancellationReason39Choice
    class ISO20022.Setr044001.CancellationReason39Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.AwaitingCancellationReason2~
        + NoSpcfdRsn  : String
    }
    ISO20022.Setr044001.CancellationReason39Choice *-- ISO20022.Setr044001.AwaitingCancellationReason2
    class ISO20022.Setr044001.CashAccountIdentification5Choice {
        + Prtry  : String
        + IBAN  : String
    }
    class ISO20022.Setr044001.CashMarginOrder1Code {
        MRGC = 
        MRGO = 
        CASH = 
    }
    class ISO20022.Setr044001.ChargeTaxBasis1Code {
        PERU = 
        FLAT = 
    }
    class ISO20022.Setr044001.ChargeTaxBasisType2Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.ChargeTaxBasisType2Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.Commission25 {
        + VATRate  : Decimal
        + TtlVATAmt  : ISO20022.Setr044001.ActiveCurrencyAndAmount
        + TtlComssn  : ISO20022.Setr044001.AmountAndDirection29
        + ClctnDt  : DateTime
        + RcptId  : ISO20022.Setr044001.PartyIdentification267
        + Comssn  : ISO20022.Setr044001.AmountOrRate2Choice
        + Tp  : ISO20022.Setr044001.CommissionType6Choice
    }
    ISO20022.Setr044001.Commission25 *-- ISO20022.Setr044001.ActiveCurrencyAndAmount
    ISO20022.Setr044001.Commission25 *-- ISO20022.Setr044001.AmountAndDirection29
    ISO20022.Setr044001.Commission25 *-- ISO20022.Setr044001.PartyIdentification267
    ISO20022.Setr044001.Commission25 *-- ISO20022.Setr044001.AmountOrRate2Choice
    ISO20022.Setr044001.Commission25 *-- ISO20022.Setr044001.CommissionType6Choice
    class ISO20022.Setr044001.CommissionType6Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.CommissionType6Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.CommissionType9Code {
        PBOC = 
        DFDP = 
        BRKR = 
        PWEU = 
        PWCD = 
        PERU = 
        FLAT = 
        PERN = 
        SOFT = 
        STEP = 
        CLDI = 
    }
    class ISO20022.Setr044001.ConfirmationParties9 {
        + TradBnfcryPty  : ISO20022.Setr044001.ConfirmationPartyDetails14
        + AffrmgPty  : ISO20022.Setr044001.ConfirmationPartyDetails14
        + ExctgBrkr  : ISO20022.Setr044001.ConfirmationPartyDetails16
        + ClrFirm  : ISO20022.Setr044001.ConfirmationPartyDetails16
        + StepOutFirm  : ISO20022.Setr044001.ConfirmationPartyDetails11
        + StepInFirm  : ISO20022.Setr044001.ConfirmationPartyDetails11
        + IntrdcgFirm  : ISO20022.Setr044001.ConfirmationPartyDetails14
        + BrkrOfCdt  : ISO20022.Setr044001.ConfirmationPartyDetails14
        + Lndr  : ISO20022.Setr044001.ConfirmationPartyDetails12
        + Sellr  : ISO20022.Setr044001.ConfirmationPartyDetails12
        + Brrwr  : ISO20022.Setr044001.ConfirmationPartyDetails12
        + Buyr  : ISO20022.Setr044001.ConfirmationPartyDetails12
        + Invstr  : global::System.Collections.Generic.List~ISO20022.Setr044001.PartyIdentificationAndAccount220~
    }
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails14
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails14
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails16
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails16
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails11
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails11
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails14
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails14
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails12
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails12
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails12
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.ConfirmationPartyDetails12
    ISO20022.Setr044001.ConfirmationParties9 *-- ISO20022.Setr044001.PartyIdentificationAndAccount220
    class ISO20022.Setr044001.ConfirmationPartyDetails11 {
        + AddtlInf  : ISO20022.Setr044001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + Id  : ISO20022.Setr044001.PartyIdentification240Choice
    }
    ISO20022.Setr044001.ConfirmationPartyDetails11 *-- ISO20022.Setr044001.PartyTextInformation5
    ISO20022.Setr044001.ConfirmationPartyDetails11 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.ConfirmationPartyDetails11 *-- ISO20022.Setr044001.PartyIdentification240Choice
    class ISO20022.Setr044001.ConfirmationPartyDetails12 {
        + TradgPtyCpcty  : ISO20022.Setr044001.TradingPartyCapacity4Choice
        + InvstrCpcty  : ISO20022.Setr044001.InvestorCapacity4Choice
        + AddtlInf  : ISO20022.Setr044001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + Id  : ISO20022.Setr044001.PartyIdentification240Choice
    }
    ISO20022.Setr044001.ConfirmationPartyDetails12 *-- ISO20022.Setr044001.TradingPartyCapacity4Choice
    ISO20022.Setr044001.ConfirmationPartyDetails12 *-- ISO20022.Setr044001.InvestorCapacity4Choice
    ISO20022.Setr044001.ConfirmationPartyDetails12 *-- ISO20022.Setr044001.PartyTextInformation5
    ISO20022.Setr044001.ConfirmationPartyDetails12 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.ConfirmationPartyDetails12 *-- ISO20022.Setr044001.PartyIdentification240Choice
    class ISO20022.Setr044001.ConfirmationPartyDetails14 {
        + PtyCpcty  : ISO20022.Setr044001.TradingPartyCapacity3Choice
        + AddtlInf  : ISO20022.Setr044001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + CshDtls  : ISO20022.Setr044001.AccountIdentification55Choice
        + SfkpgAcct  : ISO20022.Setr044001.SecuritiesAccount35
        + Id  : ISO20022.Setr044001.PartyIdentification240Choice
    }
    ISO20022.Setr044001.ConfirmationPartyDetails14 *-- ISO20022.Setr044001.TradingPartyCapacity3Choice
    ISO20022.Setr044001.ConfirmationPartyDetails14 *-- ISO20022.Setr044001.PartyTextInformation5
    ISO20022.Setr044001.ConfirmationPartyDetails14 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.ConfirmationPartyDetails14 *-- ISO20022.Setr044001.AccountIdentification55Choice
    ISO20022.Setr044001.ConfirmationPartyDetails14 *-- ISO20022.Setr044001.SecuritiesAccount35
    ISO20022.Setr044001.ConfirmationPartyDetails14 *-- ISO20022.Setr044001.PartyIdentification240Choice
    class ISO20022.Setr044001.ConfirmationPartyDetails16 {
        + InvstrPrtcnAssoctnMmbsh  : String
        + PtyCpcty  : ISO20022.Setr044001.TradingPartyCapacity3Choice
        + AddtlInf  : ISO20022.Setr044001.PartyTextInformation5
        + PrcgId  : String
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + CshDtls  : ISO20022.Setr044001.AccountIdentification55Choice
        + SfkpgAcct  : ISO20022.Setr044001.SecuritiesAccount35
        + Id  : ISO20022.Setr044001.PartyIdentification240Choice
    }
    ISO20022.Setr044001.ConfirmationPartyDetails16 *-- ISO20022.Setr044001.TradingPartyCapacity3Choice
    ISO20022.Setr044001.ConfirmationPartyDetails16 *-- ISO20022.Setr044001.PartyTextInformation5
    ISO20022.Setr044001.ConfirmationPartyDetails16 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.ConfirmationPartyDetails16 *-- ISO20022.Setr044001.AccountIdentification55Choice
    ISO20022.Setr044001.ConfirmationPartyDetails16 *-- ISO20022.Setr044001.SecuritiesAccount35
    ISO20022.Setr044001.ConfirmationPartyDetails16 *-- ISO20022.Setr044001.PartyIdentification240Choice
    class ISO20022.Setr044001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Setr044001.CurrencyToBuyOrSell1Choice {
        + CcyToSell  : String
        + CcyToBuy  : String
    }
    class ISO20022.Setr044001.DateAndDateTime1Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Setr044001.DateTimePeriod1 {
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    class ISO20022.Setr044001.DateTimePeriod1Choice {
        + DtTmRg  : ISO20022.Setr044001.DateTimePeriod1
        + ToDtTm  : DateTime
        + FrDtTm  : DateTime
    }
    ISO20022.Setr044001.DateTimePeriod1Choice *-- ISO20022.Setr044001.DateTimePeriod1
    class ISO20022.Setr044001.DeliveryReceiptType2Code {
        APMT = 
        FREE = 
    }
    class ISO20022.Setr044001.DocumentNumber17Choice {
        + PrtryNb  : ISO20022.Setr044001.GenericIdentification30
        + LngNb  : String
        + ShrtNb  : String
    }
    ISO20022.Setr044001.DocumentNumber17Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.EUCapitalGain2Code {
        UKWN = 
        EUSO = 
        EUSI = 
    }
    class ISO20022.Setr044001.EUCapitalGainType3Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + EUCptlGn  : String
    }
    ISO20022.Setr044001.EUCapitalGainType3Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.Eligibility1Code {
        PROF = 
        RETL = 
        ELIG = 
    }
    class ISO20022.Setr044001.FinancialInstrumentQuantity1Choice {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Setr044001.ForeignExchangeTerms18 {
        + ConvtdAmt  : ISO20022.Setr044001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Setr044001.ForeignExchangeTerms18 *-- ISO20022.Setr044001.ActiveCurrencyAndAmount
    class ISO20022.Setr044001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr044001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr044001.GenericIdentification37 {
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Setr044001.IdentificationReference16Choice {
        + UnqTxIdr  : String
        + CollTxId  : String
        + CxlReqId  : String
        + CmplcId  : String
        + CmonId  : String
        + IndxId  : String
        + ScndryAllcnId  : String
        + IndvAllcnId  : String
        + AllcnId  : String
        + BlckId  : String
        + PoolId  : String
        + ClntOrdrLkId  : String
        + MktInfrstrctrTxId  : String
        + ExctgPtyTxId  : String
        + InstgPtyTxId  : String
    }
    class ISO20022.Setr044001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Setr044001.IdentificationType43Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Setr044001.IdentificationType43Choice *-- ISO20022.Setr044001.GenericIdentification36
    class ISO20022.Setr044001.InstructionProcessingReason3Choice {
        + NoSpcfdRsn  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.RejectionReason67~
    }
    ISO20022.Setr044001.InstructionProcessingReason3Choice *-- ISO20022.Setr044001.RejectionReason67
    class ISO20022.Setr044001.InstructionProcessingReason4Choice {
        + NoSpcfdRsn  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.RepairReason14~
    }
    ISO20022.Setr044001.InstructionProcessingReason4Choice *-- ISO20022.Setr044001.RepairReason14
    class ISO20022.Setr044001.InterestType2Code {
        XINT = 
        CINT = 
    }
    class ISO20022.Setr044001.InvestorCapacity4Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.InvestorCapacity4Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.Linkages77 {
        + Ref  : ISO20022.Setr044001.IdentificationReference16Choice
        + MsgNb  : ISO20022.Setr044001.DocumentNumber17Choice
    }
    ISO20022.Setr044001.Linkages77 *-- ISO20022.Setr044001.IdentificationReference16Choice
    ISO20022.Setr044001.Linkages77 *-- ISO20022.Setr044001.DocumentNumber17Choice
    class ISO20022.Setr044001.MarketIdentification3Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Setr044001.MarketIdentification93 {
        + Tp  : ISO20022.Setr044001.MarketType18Choice
        + Id  : ISO20022.Setr044001.MarketIdentification3Choice
    }
    ISO20022.Setr044001.MarketIdentification93 *-- ISO20022.Setr044001.MarketType18Choice
    ISO20022.Setr044001.MarketIdentification93 *-- ISO20022.Setr044001.MarketIdentification3Choice
    class ISO20022.Setr044001.MarketIdentification97 {
        + Tp  : ISO20022.Setr044001.MarketType8Choice
        + Id  : ISO20022.Setr044001.MarketIdentification3Choice
    }
    ISO20022.Setr044001.MarketIdentification97 *-- ISO20022.Setr044001.MarketType8Choice
    ISO20022.Setr044001.MarketIdentification97 *-- ISO20022.Setr044001.MarketIdentification3Choice
    class ISO20022.Setr044001.MarketType18Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.MarketType18Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.MarketType2Code {
        EXCH = 
        VARI = 
        OTCO = 
        SECM = 
        PRIM = 
    }
    class ISO20022.Setr044001.MarketType6Code {
        EXCH = 
        VARI = 
        OTCO = 
    }
    class ISO20022.Setr044001.MarketType8Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.MarketType8Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.MatchingReason5Choice {
        + NoSpcfdRsn  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.AllegementMatchingReason2~
    }
    ISO20022.Setr044001.MatchingReason5Choice *-- ISO20022.Setr044001.AllegementMatchingReason2
    class ISO20022.Setr044001.MatchingReason6Choice {
        + NoSpcfdRsn  : String
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.UnmatchedReason23~
    }
    ISO20022.Setr044001.MatchingReason6Choice *-- ISO20022.Setr044001.UnmatchedReason23
    class ISO20022.Setr044001.MatchingStatus1Code {
        NMAT = 
        MACH = 
    }
    class ISO20022.Setr044001.MatchingStatus27Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.MatchingStatus27Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.MatchingStatus35Choice {
        + PrtrySts  : ISO20022.Setr044001.ProprietaryStatusAndReason6
        + Umtchd  : ISO20022.Setr044001.MatchingReason6Choice
        + MtchgAllgd  : ISO20022.Setr044001.MatchingReason5Choice
        + MtchdWthTlrnce  : ISO20022.Setr044001.ProprietaryReason4
        + Mtchd  : ISO20022.Setr044001.ProprietaryReason4
    }
    ISO20022.Setr044001.MatchingStatus35Choice *-- ISO20022.Setr044001.ProprietaryStatusAndReason6
    ISO20022.Setr044001.MatchingStatus35Choice *-- ISO20022.Setr044001.MatchingReason6Choice
    ISO20022.Setr044001.MatchingStatus35Choice *-- ISO20022.Setr044001.MatchingReason5Choice
    ISO20022.Setr044001.MatchingStatus35Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.MatchingStatus35Choice *-- ISO20022.Setr044001.ProprietaryReason4
    class ISO20022.Setr044001.NameAndAddress13 {
        + Adr  : ISO20022.Setr044001.PostalAddress8
        + Nm  : String
    }
    ISO20022.Setr044001.NameAndAddress13 *-- ISO20022.Setr044001.PostalAddress8
    class ISO20022.Setr044001.NoReasonCode {
        NORE = 
    }
    class ISO20022.Setr044001.Order23 {
        + AcrdIntrstAmt  : ISO20022.Setr044001.AmountAndDirection29
        + AddtlTradInstrPrcgInf  : String
        + AddtlPhysOrRegnDtls  : ISO20022.Setr044001.RegistrationParameters3
        + Rptg  : global::System.Collections.Generic.List~ISO20022.Setr044001.Reporting6Choice~
        + YldTp  : ISO20022.Setr044001.YieldCalculation7
        + CallInTp  : String
        + MtchSts  : ISO20022.Setr044001.MatchingStatus27Choice
        + CptlGnTp  : ISO20022.Setr044001.EUCapitalGainType3Choice
        + ChrgTaxBsisTp  : ISO20022.Setr044001.ChargeTaxBasisType2Choice
        + DerivCvrd  : String
        + PosFct  : String
        + OrdrOrgtrElgblty  : String
        + CcyToBuyOrSell  : ISO20022.Setr044001.CurrencyToBuyOrSell1Choice
        + TradRgltryCondsTp  : String
        + AcrdIntrstPctg  : Decimal
        + IntrstTp  : String
        + GvUpNbOfDays  : Decimal
        + NbOfDaysAcrd  : Decimal
        + Comssn  : ISO20022.Setr044001.Commission25
        + CshMrgn  : String
        + TpOfPric  : ISO20022.Setr044001.TypeOfPrice47Choice
        + DealPric  : ISO20022.Setr044001.Price14
        + GrssTradAmt  : ISO20022.Setr044001.AmountAndDirection29
        + QtyBrkdwn  : global::System.Collections.Generic.List~ISO20022.Setr044001.QuantityBreakdown76~
        + ConfQty  : ISO20022.Setr044001.Quantity6Choice
        + PrtlFillDtls  : global::System.Collections.Generic.List~ISO20022.Setr044001.PartialFill4~
        + NAVDt  : ISO20022.Setr044001.DateAndDateTime1Choice
        + SttlmDt  : ISO20022.Setr044001.SettlementDate16Choice
        + PrcgDt  : ISO20022.Setr044001.TradeDate7Choice
        + TradDt  : ISO20022.Setr044001.TradeDate7Choice
        + TradOrgtnDt  : DateTime
        + OrdrBookgDt  : DateTime
        + PlcOfTrad  : ISO20022.Setr044001.MarketIdentification93
        + PreAdvc  : String
        + TradTxCond  : global::System.Collections.Generic.List~ISO20022.Setr044001.TradeTransactionCondition9Choice~
        + TradTxTp  : ISO20022.Setr044001.TradeType4Choice
        + Pmt  : String
        + Sd  : String
        + FinInstrmId  : ISO20022.Setr044001.SecurityIdentification19
        + ListId  : global::System.Collections.Generic.List~String~
        + ScndryClntOrdrId  : global::System.Collections.Generic.List~String~
        + ClntOrdrId  : global::System.Collections.Generic.List~String~
        + OrdrId  : global::System.Collections.Generic.List~String~
        + BizPrcTp  : ISO20022.Setr044001.BusinessProcessType2Choice
    }
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.AmountAndDirection29
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.RegistrationParameters3
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.Reporting6Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.YieldCalculation7
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.MatchingStatus27Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.EUCapitalGainType3Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.ChargeTaxBasisType2Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.CurrencyToBuyOrSell1Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.Commission25
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.TypeOfPrice47Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.Price14
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.AmountAndDirection29
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.QuantityBreakdown76
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.Quantity6Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.PartialFill4
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.DateAndDateTime1Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.SettlementDate16Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.TradeDate7Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.TradeDate7Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.MarketIdentification93
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.TradeTransactionCondition9Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.TradeType4Choice
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.SecurityIdentification19
    ISO20022.Setr044001.Order23 *-- ISO20022.Setr044001.BusinessProcessType2Choice
    class ISO20022.Setr044001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Setr044001.OtherIdentification1 {
        + Tp  : ISO20022.Setr044001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Setr044001.OtherIdentification1 *-- ISO20022.Setr044001.IdentificationSource3Choice
    class ISO20022.Setr044001.PartialFill4 {
        + MtchIncrmtQty  : ISO20022.Setr044001.QuantityOrAmount2Choice
        + RmngQty  : ISO20022.Setr044001.QuantityOrAmount2Choice
        + PrevslyExctdQty  : ISO20022.Setr044001.QuantityOrAmount2Choice
        + OrgnlOrdrdQty  : ISO20022.Setr044001.QuantityOrAmount2Choice
        + PlcOfTrad  : ISO20022.Setr044001.MarketIdentification97
        + TradDt  : ISO20022.Setr044001.TradeDate7Choice
        + DealPric  : ISO20022.Setr044001.Price14
        + ConfQty  : ISO20022.Setr044001.Quantity6Choice
    }
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.QuantityOrAmount2Choice
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.QuantityOrAmount2Choice
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.QuantityOrAmount2Choice
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.QuantityOrAmount2Choice
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.MarketIdentification97
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.TradeDate7Choice
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.Price14
    ISO20022.Setr044001.PartialFill4 *-- ISO20022.Setr044001.Quantity6Choice
    class ISO20022.Setr044001.PartyIdentification240Choice {
        + NmAndAdr  : ISO20022.Setr044001.NameAndAddress13
        + PrtryId  : ISO20022.Setr044001.GenericIdentification36
        + BIC  : String
    }
    ISO20022.Setr044001.PartyIdentification240Choice *-- ISO20022.Setr044001.NameAndAddress13
    ISO20022.Setr044001.PartyIdentification240Choice *-- ISO20022.Setr044001.GenericIdentification36
    class ISO20022.Setr044001.PartyIdentification244Choice {
        + Ctry  : String
        + NmAndAdr  : ISO20022.Setr044001.NameAndAddress13
        + BIC  : String
    }
    ISO20022.Setr044001.PartyIdentification244Choice *-- ISO20022.Setr044001.NameAndAddress13
    class ISO20022.Setr044001.PartyIdentification267 {
        + NmAndAdr  : ISO20022.Setr044001.NameAndAddress13
        + PrtryId  : ISO20022.Setr044001.GenericIdentification36
        + BIC  : String
    }
    ISO20022.Setr044001.PartyIdentification267 *-- ISO20022.Setr044001.NameAndAddress13
    ISO20022.Setr044001.PartyIdentification267 *-- ISO20022.Setr044001.GenericIdentification36
    class ISO20022.Setr044001.PartyIdentification268 {
        + AddtlInf  : ISO20022.Setr044001.PartyTextInformation1
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + Id  : ISO20022.Setr044001.PartyIdentification244Choice
    }
    ISO20022.Setr044001.PartyIdentification268 *-- ISO20022.Setr044001.PartyTextInformation1
    ISO20022.Setr044001.PartyIdentification268 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.PartyIdentification268 *-- ISO20022.Setr044001.PartyIdentification244Choice
    class ISO20022.Setr044001.PartyIdentificationAndAccount218 {
        + SfkpgAcct  : String
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + AddtlInf  : String
        + Id  : ISO20022.Setr044001.PartyIdentification240Choice
    }
    ISO20022.Setr044001.PartyIdentificationAndAccount218 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.PartyIdentificationAndAccount218 *-- ISO20022.Setr044001.PartyIdentification240Choice
    class ISO20022.Setr044001.PartyIdentificationAndAccount220 {
        + AltrnId  : ISO20022.Setr044001.AlternatePartyIdentification8
        + AddtlInf  : ISO20022.Setr044001.PartyTextInformation1
        + CtryOfRes  : String
        + PrcgId  : String
        + CshAcct  : ISO20022.Setr044001.CashAccountIdentification5Choice
        + SfkpgAcct  : String
        + Id  : ISO20022.Setr044001.PartyIdentification240Choice
    }
    ISO20022.Setr044001.PartyIdentificationAndAccount220 *-- ISO20022.Setr044001.AlternatePartyIdentification8
    ISO20022.Setr044001.PartyIdentificationAndAccount220 *-- ISO20022.Setr044001.PartyTextInformation1
    ISO20022.Setr044001.PartyIdentificationAndAccount220 *-- ISO20022.Setr044001.CashAccountIdentification5Choice
    ISO20022.Setr044001.PartyIdentificationAndAccount220 *-- ISO20022.Setr044001.PartyIdentification240Choice
    class ISO20022.Setr044001.PartyTextInformation1 {
        + RegnDtls  : String
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Setr044001.PartyTextInformation5 {
        + PtyCtctDtls  : String
        + DclrtnDtls  : String
    }
    class ISO20022.Setr044001.PendingProcessing2Choice {
        + Rsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.AwaitingAffirmationReason2~
        + NoSpcfdRsn  : String
    }
    ISO20022.Setr044001.PendingProcessing2Choice *-- ISO20022.Setr044001.AwaitingAffirmationReason2
    class ISO20022.Setr044001.PositionEffect2Code {
        CLOA = 
        FIFO = 
        ROLL = 
        CLOS = 
        OPEN = 
    }
    class ISO20022.Setr044001.PostalAddress8 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Setr044001.Price14 {
        + Tp  : String
        + Val  : ISO20022.Setr044001.PriceRateOrAmount3Choice
    }
    ISO20022.Setr044001.Price14 *-- ISO20022.Setr044001.PriceRateOrAmount3Choice
    class ISO20022.Setr044001.PriceRateOrAmount3Choice {
        + Amt  : ISO20022.Setr044001.ActiveOrHistoricCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Setr044001.PriceRateOrAmount3Choice *-- ISO20022.Setr044001.ActiveOrHistoricCurrencyAnd13DecimalAmount
    class ISO20022.Setr044001.PriceValueType7Code {
        ACTU = 
        PRCT = 
        VACT = 
        FICT = 
        TEDY = 
        TEDP = 
        ABSO = 
        PEUN = 
        SPRE = 
        YIEL = 
        PARV = 
        PREM = 
        DISC = 
    }
    class ISO20022.Setr044001.ProcessingStatus98Choice {
        + PrtrySts  : ISO20022.Setr044001.ProprietaryStatusAndReason6
        + Trtd  : ISO20022.Setr044001.ProprietaryReason4
        + TradgSspdByStockXchg  : ISO20022.Setr044001.ProprietaryReason4
        + StgInstr  : ISO20022.Setr044001.ProprietaryReason4
        + SttlmInstrSnt  : ISO20022.Setr044001.ProprietaryReason4
        + Rjctd  : ISO20022.Setr044001.InstructionProcessingReason3Choice
        + RcvdAtIntrmy  : ISO20022.Setr044001.ProprietaryReason4
        + PdgPrcg  : ISO20022.Setr044001.PendingProcessing2Choice
        + OpnOrdr  : ISO20022.Setr044001.ProprietaryReason4
        + NoInstr  : ISO20022.Setr044001.ProprietaryReason4
        + InRpr  : ISO20022.Setr044001.InstructionProcessingReason4Choice
        + Gnrtd  : ISO20022.Setr044001.ProprietaryReason4
        + Futr  : ISO20022.Setr044001.ProprietaryReason4
        + FullyExctdConfSnt  : ISO20022.Setr044001.ProprietaryReason4
        + ForcdRjctn  : ISO20022.Setr044001.ProprietaryReason4
        + Done  : ISO20022.Setr044001.ProprietaryReason4
        + DfltActn  : ISO20022.Setr044001.ProprietaryReason4
        + AlrdyMtchdAndAffrmd  : ISO20022.Setr044001.ProprietaryReason4
        + AckdAccptd  : ISO20022.Setr044001.ProprietaryReason4
    }
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryStatusAndReason6
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.InstructionProcessingReason3Choice
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.PendingProcessing2Choice
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.InstructionProcessingReason4Choice
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProcessingStatus98Choice *-- ISO20022.Setr044001.ProprietaryReason4
    class ISO20022.Setr044001.ProprietaryReason4 {
        + AddtlRsnInf  : String
        + Rsn  : ISO20022.Setr044001.GenericIdentification30
    }
    ISO20022.Setr044001.ProprietaryReason4 *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.ProprietaryStatusAndReason6 {
        + PrtryRsn  : global::System.Collections.Generic.List~ISO20022.Setr044001.ProprietaryReason4~
        + PrtrySts  : ISO20022.Setr044001.GenericIdentification30
    }
    ISO20022.Setr044001.ProprietaryStatusAndReason6 *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ProprietaryStatusAndReason6 *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.PurposeCode9Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.PurposeCode9Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.Quantity6Choice {
        + OrgnlAndCurFace  : ISO20022.Setr044001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Setr044001.FinancialInstrumentQuantity1Choice
    }
    ISO20022.Setr044001.Quantity6Choice *-- ISO20022.Setr044001.OriginalAndCurrentQuantities1
    ISO20022.Setr044001.Quantity6Choice *-- ISO20022.Setr044001.FinancialInstrumentQuantity1Choice
    class ISO20022.Setr044001.QuantityBreakdown76 {
        + LotPric  : ISO20022.Setr044001.Price14
        + LotDtTm  : ISO20022.Setr044001.DateAndDateTime1Choice
        + LotQty  : ISO20022.Setr044001.FinancialInstrumentQuantity1Choice
        + LotNb  : ISO20022.Setr044001.GenericIdentification37
    }
    ISO20022.Setr044001.QuantityBreakdown76 *-- ISO20022.Setr044001.Price14
    ISO20022.Setr044001.QuantityBreakdown76 *-- ISO20022.Setr044001.DateAndDateTime1Choice
    ISO20022.Setr044001.QuantityBreakdown76 *-- ISO20022.Setr044001.FinancialInstrumentQuantity1Choice
    ISO20022.Setr044001.QuantityBreakdown76 *-- ISO20022.Setr044001.GenericIdentification37
    class ISO20022.Setr044001.QuantityOrAmount2Choice {
        + Amt  : ISO20022.Setr044001.ActiveCurrencyAndAmount
        + Qty  : ISO20022.Setr044001.FinancialInstrumentQuantity1Choice
    }
    ISO20022.Setr044001.QuantityOrAmount2Choice *-- ISO20022.Setr044001.ActiveCurrencyAndAmount
    ISO20022.Setr044001.QuantityOrAmount2Choice *-- ISO20022.Setr044001.FinancialInstrumentQuantity1Choice
    class ISO20022.Setr044001.RegistrationParameters3 {
        + CertNb  : global::System.Collections.Generic.List~ISO20022.Setr044001.SecuritiesCertificate3~
        + RegarAcct  : String
        + CertfctnDtTm  : ISO20022.Setr044001.DateAndDateTime1Choice
        + CertfctnId  : String
    }
    ISO20022.Setr044001.RegistrationParameters3 *-- ISO20022.Setr044001.SecuritiesCertificate3
    ISO20022.Setr044001.RegistrationParameters3 *-- ISO20022.Setr044001.DateAndDateTime1Choice
    class ISO20022.Setr044001.RejectionReason52Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.RejectionReason52Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.RejectionReason67 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.RejectionReason52Choice
    }
    ISO20022.Setr044001.RejectionReason67 *-- ISO20022.Setr044001.RejectionReason52Choice
    class ISO20022.Setr044001.RejectionReason78Code {
        ICAG = 
        ICUS = 
        DEPT = 
        OTHR = 
        INDT = 
        FAIL = 
        DFLT = 
        GAMN = 
        ACRU = 
        XRAT = 
        RESU = 
        DISE = 
        DISC = 
        CPTY = 
        CADI = 
        SIDE = 
        EQTY = 
        PRIC = 
        INPR = 
        EXLI = 
        UKWN = 
        OPTY = 
        OPNM = 
        INIR = 
        VASU = 
        ULNK = 
        TXST = 
        TQNP = 
        TQHI = 
        TNIU = 
        TNAR = 
        TERM = 
        SETS = 
        SETR = 
        SAFE = 
        RSPR = 
        RERT = 
        REPP = 
        REPO = 
        CTRA = 
        REFE = 
        QUNP = 
        PLCE = 
        ODNP = 
        NCRR = 
        NARR = 
        INNA = 
        IIND = 
        IEXE = 
        FORF = 
        FEEE = 
        DTRD = 
        DSEC = 
        DQUA = 
        DMON = 
        DDEA = 
        DDAT = 
        COMC = 
        CADE = 
        BUSE = 
        ASTM = 
    }
    class ISO20022.Setr044001.RepairReason14 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.RepairReason19Choice
    }
    ISO20022.Setr044001.RepairReason14 *-- ISO20022.Setr044001.RepairReason19Choice
    class ISO20022.Setr044001.RepairReason19Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.RepairReason19Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.RepairReason7Code {
        VASU = 
        ULNK = 
        TXST = 
        TERM = 
        SETS = 
        SETR = 
        SAFE = 
        RTGS = 
        RSPR = 
        RERT = 
        REPP = 
        REPO = 
        CTRA = 
        PLCE = 
        PHYS = 
        NRGN = 
        NRGM = 
        NCRR = 
        NARR = 
        LEOG = 
        INNA = 
        IIND = 
        IEXE = 
        ICUS = 
        ICAG = 
        FORF = 
        FEEE = 
        DTRD = 
        DSEC = 
        DQUA = 
        DMON = 
        DEPT = 
        DDEA = 
        DDAT = 
        COMC = 
        CASY = 
        CASH = 
        CADE = 
        BUSE = 
        BATC = 
        ADEA = 
    }
    class ISO20022.Setr044001.ReplacementProcessingStatus10Choice {
        + PrtrySts  : ISO20022.Setr044001.ProprietaryStatusAndReason6
        + ModReqd  : ISO20022.Setr044001.ProprietaryReason4
        + Rjctd  : ISO20022.Setr044001.ProprietaryReason4
        + RcvdAtStockXchg  : ISO20022.Setr044001.ProprietaryReason4
        + RcvdAtIntrmy  : ISO20022.Setr044001.ProprietaryReason4
        + Pdg  : ISO20022.Setr044001.ProprietaryReason4
        + PrtlRplcmntAccptd  : ISO20022.Setr044001.ProprietaryReason4
        + InRpr  : ISO20022.Setr044001.ProprietaryReason4
        + Dnd  : ISO20022.Setr044001.ProprietaryReason4
        + Cmpltd  : ISO20022.Setr044001.ProprietaryReason4
        + Accptd  : ISO20022.Setr044001.ProprietaryReason4
    }
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryStatusAndReason6
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    ISO20022.Setr044001.ReplacementProcessingStatus10Choice *-- ISO20022.Setr044001.ProprietaryReason4
    class ISO20022.Setr044001.Reporting2Code {
        DEFR = 
        REGU = 
        STEX = 
    }
    class ISO20022.Setr044001.Reporting6Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.Reporting6Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.SecuritiesAccount35 {
        + Nm  : String
        + Tp  : ISO20022.Setr044001.PurposeCode9Choice
        + Id  : String
    }
    ISO20022.Setr044001.SecuritiesAccount35 *-- ISO20022.Setr044001.PurposeCode9Choice
    class ISO20022.Setr044001.SecuritiesAccountPurposeType1Code {
        PHYS = 
        DVPA = 
        CEND = 
        ABRD = 
        SHOR = 
        MARG = 
    }
    class ISO20022.Setr044001.SecuritiesCertificate3 {
        + SchmeNm  : String
        + Issr  : String
        + Nb  : String
    }
    class ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Setr044001.SupplementaryData1~
        # RcvgSttlmPties  : ISO20022.Setr044001.SettlementParties121
        # DlvrgSttlmPties  : ISO20022.Setr044001.SettlementParties121
        # ConfPties  : global::System.Collections.Generic.List~ISO20022.Setr044001.ConfirmationParties9~
        # CtrPtyTradgDtls  : ISO20022.Setr044001.Order23
        # PtyTradgDtls  : ISO20022.Setr044001.Order23
        # CxlPrcgSts  : ISO20022.Setr044001.CancellationProcessingStatus10Choice
        # RplcmntPrcgSts  : ISO20022.Setr044001.ReplacementProcessingStatus10Choice
        # MtchgSts  : ISO20022.Setr044001.MatchingStatus35Choice
        # PrcgSts  : ISO20022.Setr044001.ProcessingStatus98Choice
        # AffirmSts  : ISO20022.Setr044001.AffirmationStatus11Choice
        # Refs  : global::System.Collections.Generic.List~ISO20022.Setr044001.Linkages77~
        # Id  : ISO20022.Setr044001.TransactiontIdentification4
    }
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.SupplementaryData1
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.SettlementParties121
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.SettlementParties121
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.ConfirmationParties9
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.Order23
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.Order23
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.CancellationProcessingStatus10Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.ReplacementProcessingStatus10Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.MatchingStatus35Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.ProcessingStatus98Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.AffirmationStatus11Choice
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.Linkages77
    ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04 *-- ISO20022.Setr044001.TransactiontIdentification4
    class ISO20022.Setr044001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Setr044001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Setr044001.SecurityIdentification19 *-- ISO20022.Setr044001.OtherIdentification1
    class ISO20022.Setr044001.SettlementDate16Choice {
        + Cd  : ISO20022.Setr044001.SettlementDateCode12Choice
        + Dt  : ISO20022.Setr044001.DateAndDateTime1Choice
    }
    ISO20022.Setr044001.SettlementDate16Choice *-- ISO20022.Setr044001.SettlementDateCode12Choice
    ISO20022.Setr044001.SettlementDate16Choice *-- ISO20022.Setr044001.DateAndDateTime1Choice
    class ISO20022.Setr044001.SettlementDate5Code {
        WISS = 
        TBAT = 
        WHID = 
        WDIS = 
        SELL = 
        TFIV = 
        TFOR = 
        TTRE = 
        TTWO = 
        TONE = 
        NXTD = 
        CASH = 
        REGU = 
    }
    class ISO20022.Setr044001.SettlementDateCode12Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.SettlementDateCode12Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.SettlementParties121 {
        + Pty5  : ISO20022.Setr044001.PartyIdentificationAndAccount218
        + Pty4  : ISO20022.Setr044001.PartyIdentificationAndAccount218
        + Pty3  : ISO20022.Setr044001.PartyIdentificationAndAccount218
        + Pty2  : ISO20022.Setr044001.PartyIdentificationAndAccount218
        + Pty1  : ISO20022.Setr044001.PartyIdentificationAndAccount218
        + Dpstry  : ISO20022.Setr044001.PartyIdentification268
    }
    ISO20022.Setr044001.SettlementParties121 *-- ISO20022.Setr044001.PartyIdentificationAndAccount218
    ISO20022.Setr044001.SettlementParties121 *-- ISO20022.Setr044001.PartyIdentificationAndAccount218
    ISO20022.Setr044001.SettlementParties121 *-- ISO20022.Setr044001.PartyIdentificationAndAccount218
    ISO20022.Setr044001.SettlementParties121 *-- ISO20022.Setr044001.PartyIdentificationAndAccount218
    ISO20022.Setr044001.SettlementParties121 *-- ISO20022.Setr044001.PartyIdentificationAndAccount218
    ISO20022.Setr044001.SettlementParties121 *-- ISO20022.Setr044001.PartyIdentification268
    class ISO20022.Setr044001.Side3Code {
        OPEX = 
        BORW = 
        LEND = 
        SSEX = 
        SESH = 
        SEPL = 
        BUMI = 
        TWOS = 
        UNDI = 
        OPPO = 
        DEFI = 
        CSHE = 
        CRSH = 
        CROS = 
        SELL = 
        BUYI = 
    }
    class ISO20022.Setr044001.SimpleIdentificationInformation2 {
        + Id  : String
    }
    class ISO20022.Setr044001.SupplementaryData1 {
        + Envlp  : ISO20022.Setr044001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Setr044001.SupplementaryData1 *-- ISO20022.Setr044001.SupplementaryDataEnvelope1
    class ISO20022.Setr044001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Setr044001.TradeDate7Choice {
        + Val  : ISO20022.Setr044001.TradingDateCode2Choice
        + Dt  : ISO20022.Setr044001.DateAndDateTime1Choice
    }
    ISO20022.Setr044001.TradeDate7Choice *-- ISO20022.Setr044001.TradingDateCode2Choice
    ISO20022.Setr044001.TradeDate7Choice *-- ISO20022.Setr044001.DateAndDateTime1Choice
    class ISO20022.Setr044001.TradeRegulatoryConditions1Code {
        USOL = 
        SOLI = 
    }
    class ISO20022.Setr044001.TradeTransactionCondition9Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.TradeTransactionCondition9Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.TradeType3Code {
        FUTR = 
        FUOP = 
        OPTN = 
        FBBT = 
        BOSU = 
        OFIT = 
        BORE = 
        LABO = 
        BOEN = 
        BOST = 
        ISSU = 
        EMTR = 
        GUAR = 
        AGEN = 
        VWAP = 
        RISK = 
        BRBR = 
        TRAD = 
        PROG = 
        PRAL = 
        LIST = 
        IPOO = 
        INDX = 
        BSKT = 
    }
    class ISO20022.Setr044001.TradeType4Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.TradeType4Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.TradingCapacity4Code {
        TAGT = 
        SINT = 
        RMKT = 
        MLTF = 
        MKTM = 
        INFI = 
        BAGN = 
        PRAG = 
        OAGN = 
        CAGN = 
        AGEN = 
        PROP = 
        RISP = 
        CPRN = 
        PRIN = 
    }
    class ISO20022.Setr044001.TradingCapacity6Code {
        PRIN = 
        PRAG = 
        OAGN = 
        CPRN = 
        CAGN = 
        BAGN = 
        AGEN = 
    }
    class ISO20022.Setr044001.TradingDate1Code {
        VARI = 
    }
    class ISO20022.Setr044001.TradingDateCode2Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.TradingDateCode2Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.TradingPartyCapacity3Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification36
        + Cd  : String
    }
    ISO20022.Setr044001.TradingPartyCapacity3Choice *-- ISO20022.Setr044001.GenericIdentification36
    class ISO20022.Setr044001.TradingPartyCapacity4Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.TradingPartyCapacity4Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.TransactiontIdentification4 {
        + TxId  : String
    }
    class ISO20022.Setr044001.TypeOfIdentification2Code {
        TXID = 
        FIIN = 
        CORP = 
        CHTY = 
        ARNU = 
    }
    class ISO20022.Setr044001.TypeOfPrice3Code {
        RDAV = 
        PARV = 
        NET1 = 
        NET2 = 
        GREX = 
        AVOV = 
        AVER = 
    }
    class ISO20022.Setr044001.TypeOfPrice47Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.TypeOfPrice47Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.UnaffirmedReason1Code {
        NAFF = 
    }
    class ISO20022.Setr044001.UnaffirmedReason3Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.UnaffirmedReason3Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.UnmatchedReason23 {
        + AddtlRsnInf  : String
        + Cd  : ISO20022.Setr044001.UnmatchedReason32Choice
    }
    ISO20022.Setr044001.UnmatchedReason23 *-- ISO20022.Setr044001.UnmatchedReason32Choice
    class ISO20022.Setr044001.UnmatchedReason32Choice {
        + Prtry  : ISO20022.Setr044001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Setr044001.UnmatchedReason32Choice *-- ISO20022.Setr044001.GenericIdentification30
    class ISO20022.Setr044001.UnmatchedReason4Code {
        CLSE = 
        ENFC = 
        LTME = 
        CUFC = 
        INTT = 
        LWCO = 
        TRTR = 
        OPLI = 
        BOIA = 
        TRTE = 
        TRSA = 
        OLID = 
        MADA = 
        DBNM = 
        TACS = 
        CATI = 
        DEAS = 
        ACRS = 
        SHAI = 
        ACRU = 
        SCRA = 
        COID = 
        SDAT = 
        TACR = 
        BOFE = 
        OTHI = 
        COAX = 
        BORT = 
        POSE = 
        VASU = 
        TXST = 
        TERM = 
        SETS = 
        SETR = 
        SAFE = 
        RTGS = 
        RSPR = 
        RERT = 
        REPP = 
        REPO = 
        REPA = 
        PODU = 
        PLCE = 
        PHYS = 
        NARR = 
        MCAN = 
        LEOG = 
        LATE = 
        FORF = 
        EXEC = 
        DTRD = 
        DSEC = 
        DQUA = 
        DMON = 
        DEPT = 
        DELN = 
        DEAL = 
        DDEA = 
        DDAT = 
        CPCA = 
        CMIS = 
        CHAR = 
        CADE = 
        ADEA = 
    }
    class ISO20022.Setr044001.YieldCalculation7 {
        + ClctnDt  : DateTime
        + ValPrd  : ISO20022.Setr044001.DateTimePeriod1Choice
        + ValDt  : DateTime
        + RedPric  : ISO20022.Setr044001.Price14
        + ClctnTp  : String
        + Val  : Decimal
    }
    ISO20022.Setr044001.YieldCalculation7 *-- ISO20022.Setr044001.DateTimePeriod1Choice
    ISO20022.Setr044001.YieldCalculation7 *-- ISO20022.Setr044001.Price14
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

## Value ISO20022.Setr044001.AccountIdentification55Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryAcct|ISO20022.Setr044001.SimpleIdentificationInformation2||XmlElement()||
|+|UPIC|String||XmlElement()||
|+|BBAN|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryAcct),validPattern("""UPIC""",UPIC,"""[0-9]{8,17}"""),validPattern("""BBAN""",BBAN,"""[a-zA-Z0-9]{1,30}"""),validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(PrtryAcct,UPIC,BBAN,IBAN))|

---

## Value ISO20022.Setr044001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr044001.ActiveOrHistoricCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Setr044001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Value ISO20022.Setr044001.AffirmationReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.UnaffirmedReason3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Setr044001.AffirmationReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.AffirmationReason2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(NoSpcfdRsn,Rsn))|

---

## Value ISO20022.Setr044001.AffirmationStatus11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Setr044001.ProprietaryStatusAndReason6||XmlElement()||
|+|Uaffrmd|ISO20022.Setr044001.AffirmationReason2Choice||XmlElement()||
|+|Affrmd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(Uaffrmd),validElement(Affrmd),validChoice(PrtrySts,Uaffrmd,Affrmd))|

---

## Value ISO20022.Setr044001.AllegementMatchingReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.AllegementReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Setr044001.AllegementReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ALG1|Int32||XmlEnum("""ALG1""")||

---

## Value ISO20022.Setr044001.AllegementReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.AlternatePartyIdentification8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|IdTp|ISO20022.Setr044001.IdentificationType43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(IdTp))|

---

## Value ISO20022.Setr044001.AmountAndDirection29


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FXDtls|ISO20022.Setr044001.ForeignExchangeTerms18||XmlElement()||
|+|OrgnlCcyAndOrdrdAmt|ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|Amt|ISO20022.Setr044001.ActiveOrHistoricCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXDtls),validElement(OrgnlCcyAndOrdrdAmt),validElement(Amt))|

---

## Value ISO20022.Setr044001.AmountOrRate2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|Amt|ISO20022.Setr044001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Rate,Amt))|

---

## Enum ISO20022.Setr044001.AwaitingAffirmationReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WAFF|Int32||XmlEnum("""WAFF""")||

---

## Value ISO20022.Setr044001.AwaitingAffirmationReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.AwaitingAffirmationReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Setr044001.AwaitingAffirmationReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.AwaitingCancellationReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WCAN|Int32||XmlEnum("""WCAN""")||

---

## Value ISO20022.Setr044001.AwaitingCancellationReason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.AwaitingCancellationReason2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Setr044001.AwaitingCancellationReason2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.BusinessProcessType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DPLX|Int32||XmlEnum("""DPLX""")||
||IDEL|Int32||XmlEnum("""IDEL""")||
||THRU|Int32||XmlEnum("""THRU""")||
||PROP|Int32||XmlEnum("""PROP""")||
||RSAL|Int32||XmlEnum("""RSAL""")||
||PRAC|Int32||XmlEnum("""PRAC""")||
||NISP|Int32||XmlEnum("""NISP""")||
||ISUP|Int32||XmlEnum("""ISUP""")||

---

## Value ISO20022.Setr044001.BusinessProcessType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.CalculationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WRST|Int32||XmlEnum("""WRST""")||
||TRYL|Int32||XmlEnum("""TRYL""")||
||TTDT|Int32||XmlEnum("""TTDT""")||
||TXQV|Int32||XmlEnum("""TXQV""")||
||SPLL|Int32||XmlEnum("""SPLL""")||
||SHLF|Int32||XmlEnum("""SHLF""")||
||SEMI|Int32||XmlEnum("""SEMI""")||
||PRYL|Int32||XmlEnum("""PRYL""")||
||PRCL|Int32||XmlEnum("""PRCL""")||
||NXPT|Int32||XmlEnum("""NXPT""")||
||PNAV|Int32||XmlEnum("""PNAV""")||
||NXRF|Int32||XmlEnum("""NXRF""")||
||YTMA|Int32||XmlEnum("""YTMA""")||
||MARK|Int32||XmlEnum("""MARK""")||
||LGAL|Int32||XmlEnum("""LGAL""")||
||LSYR|Int32||XmlEnum("""LSYR""")||
||LSQR|Int32||XmlEnum("""LSQR""")||
||LSMT|Int32||XmlEnum("""LSMT""")||
||LSCL|Int32||XmlEnum("""LSCL""")||
||NVFL|Int32||XmlEnum("""NVFL""")||
||FLAS|Int32||XmlEnum("""FLAS""")||
||GVEQ|Int32||XmlEnum("""GVEQ""")||
||TRGR|Int32||XmlEnum("""TRGR""")||
||CUYI|Int32||XmlEnum("""CUYI""")||
||CMPD|Int32||XmlEnum("""CMPD""")||
||CLOS|Int32||XmlEnum("""CLOS""")||
||CHCL|Int32||XmlEnum("""CHCL""")||
||YTNC|Int32||XmlEnum("""YTNC""")||
||BOOK|Int32||XmlEnum("""BOOK""")||
||AVMA|Int32||XmlEnum("""AVMA""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||ANNU|Int32||XmlEnum("""ANNU""")||
||AFTX|Int32||XmlEnum("""AFTX""")||

---

## Enum ISO20022.Setr044001.CallIn1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CFCC|Int32||XmlEnum("""CFCC""")||
||CFST|Int32||XmlEnum("""CFST""")||
||CFAV|Int32||XmlEnum("""CFAV""")||

---

## Value ISO20022.Setr044001.CancellationProcessingStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Setr044001.ProprietaryStatusAndReason6||XmlElement()||
|+|CxlCmpltd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|CxlReqd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|CxlPdg|ISO20022.Setr044001.CancellationReason39Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(CxlCmpltd),validElement(CxlReqd),validElement(CxlPdg),validChoice(PrtrySts,CxlCmpltd,CxlReqd,CxlPdg))|

---

## Value ISO20022.Setr044001.CancellationReason39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.AwaitingCancellationReason2>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Value ISO20022.Setr044001.CashAccountIdentification5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|IBAN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""),validChoice(Prtry,IBAN))|

---

## Enum ISO20022.Setr044001.CashMarginOrder1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MRGC|Int32||XmlEnum("""MRGC""")||
||MRGO|Int32||XmlEnum("""MRGO""")||
||CASH|Int32||XmlEnum("""CASH""")||

---

## Enum ISO20022.Setr044001.ChargeTaxBasis1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PERU|Int32||XmlEnum("""PERU""")||
||FLAT|Int32||XmlEnum("""FLAT""")||

---

## Value ISO20022.Setr044001.ChargeTaxBasisType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.Commission25


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|VATRate|Decimal||XmlElement()||
|+|TtlVATAmt|ISO20022.Setr044001.ActiveCurrencyAndAmount||XmlElement()||
|+|TtlComssn|ISO20022.Setr044001.AmountAndDirection29||XmlElement()||
|+|ClctnDt|DateTime||XmlElement()||
|+|RcptId|ISO20022.Setr044001.PartyIdentification267||XmlElement()||
|+|Comssn|ISO20022.Setr044001.AmountOrRate2Choice||XmlElement()||
|+|Tp|ISO20022.Setr044001.CommissionType6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TtlVATAmt),validElement(TtlComssn),validElement(RcptId),validElement(Comssn),validElement(Tp))|

---

## Value ISO20022.Setr044001.CommissionType6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.CommissionType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PBOC|Int32||XmlEnum("""PBOC""")||
||DFDP|Int32||XmlEnum("""DFDP""")||
||BRKR|Int32||XmlEnum("""BRKR""")||
||PWEU|Int32||XmlEnum("""PWEU""")||
||PWCD|Int32||XmlEnum("""PWCD""")||
||PERU|Int32||XmlEnum("""PERU""")||
||FLAT|Int32||XmlEnum("""FLAT""")||
||PERN|Int32||XmlEnum("""PERN""")||
||SOFT|Int32||XmlEnum("""SOFT""")||
||STEP|Int32||XmlEnum("""STEP""")||
||CLDI|Int32||XmlEnum("""CLDI""")||

---

## Value ISO20022.Setr044001.ConfirmationParties9


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradBnfcryPty|ISO20022.Setr044001.ConfirmationPartyDetails14||XmlElement()||
|+|AffrmgPty|ISO20022.Setr044001.ConfirmationPartyDetails14||XmlElement()||
|+|ExctgBrkr|ISO20022.Setr044001.ConfirmationPartyDetails16||XmlElement()||
|+|ClrFirm|ISO20022.Setr044001.ConfirmationPartyDetails16||XmlElement()||
|+|StepOutFirm|ISO20022.Setr044001.ConfirmationPartyDetails11||XmlElement()||
|+|StepInFirm|ISO20022.Setr044001.ConfirmationPartyDetails11||XmlElement()||
|+|IntrdcgFirm|ISO20022.Setr044001.ConfirmationPartyDetails14||XmlElement()||
|+|BrkrOfCdt|ISO20022.Setr044001.ConfirmationPartyDetails14||XmlElement()||
|+|Lndr|ISO20022.Setr044001.ConfirmationPartyDetails12||XmlElement()||
|+|Sellr|ISO20022.Setr044001.ConfirmationPartyDetails12||XmlElement()||
|+|Brrwr|ISO20022.Setr044001.ConfirmationPartyDetails12||XmlElement()||
|+|Buyr|ISO20022.Setr044001.ConfirmationPartyDetails12||XmlElement()||
|+|Invstr|global::System.Collections.Generic.List<ISO20022.Setr044001.PartyIdentificationAndAccount220>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TradBnfcryPty),validElement(AffrmgPty),validElement(ExctgBrkr),validElement(ClrFirm),validElement(StepOutFirm),validElement(StepInFirm),validElement(IntrdcgFirm),validElement(BrkrOfCdt),validElement(Lndr),validElement(Sellr),validElement(Brrwr),validElement(Buyr),validList("""Invstr""",Invstr),validElement(Invstr))|

---

## Value ISO20022.Setr044001.ConfirmationPartyDetails11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Setr044001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Setr044001.ConfirmationPartyDetails12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TradgPtyCpcty|ISO20022.Setr044001.TradingPartyCapacity4Choice||XmlElement()||
|+|InvstrCpcty|ISO20022.Setr044001.InvestorCapacity4Choice||XmlElement()||
|+|AddtlInf|ISO20022.Setr044001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TradgPtyCpcty),validElement(InvstrCpcty),validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Setr044001.ConfirmationPartyDetails14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCpcty|ISO20022.Setr044001.TradingPartyCapacity3Choice||XmlElement()||
|+|AddtlInf|ISO20022.Setr044001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|CshDtls|ISO20022.Setr044001.AccountIdentification55Choice||XmlElement()||
|+|SfkpgAcct|ISO20022.Setr044001.SecuritiesAccount35||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(AddtlInf),validElement(AltrnId),validElement(CshDtls),validElement(SfkpgAcct),validElement(Id))|

---

## Value ISO20022.Setr044001.ConfirmationPartyDetails16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InvstrPrtcnAssoctnMmbsh|String||XmlElement()||
|+|PtyCpcty|ISO20022.Setr044001.TradingPartyCapacity3Choice||XmlElement()||
|+|AddtlInf|ISO20022.Setr044001.PartyTextInformation5||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|CshDtls|ISO20022.Setr044001.AccountIdentification55Choice||XmlElement()||
|+|SfkpgAcct|ISO20022.Setr044001.SecuritiesAccount35||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PtyCpcty),validElement(AddtlInf),validElement(AltrnId),validElement(CshDtls),validElement(SfkpgAcct),validElement(Id))|

---

## Enum ISO20022.Setr044001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Value ISO20022.Setr044001.CurrencyToBuyOrSell1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CcyToSell|String||XmlElement()||
|+|CcyToBuy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CcyToSell""",CcyToSell,"""[A-Z]{3,3}"""),validPattern("""CcyToBuy""",CcyToBuy,"""[A-Z]{3,3}"""),validChoice(CcyToSell,CcyToBuy))|

---

## Value ISO20022.Setr044001.DateAndDateTime1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Setr044001.DateTimePeriod1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.DateTimePeriod1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTmRg|ISO20022.Setr044001.DateTimePeriod1||XmlElement()||
|+|ToDtTm|DateTime||XmlElement()||
|+|FrDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtTmRg),validChoice(DtTmRg,ToDtTm,FrDtTm))|

---

## Enum ISO20022.Setr044001.DeliveryReceiptType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||APMT|Int32||XmlEnum("""APMT""")||
||FREE|Int32||XmlEnum("""FREE""")||

---

## Type ISO20022.Setr044001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesTradConfStsAdvc|ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesTradConfStsAdvc))|

---

## Value ISO20022.Setr044001.DocumentNumber17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryNb|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|LngNb|String||XmlElement()||
|+|ShrtNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryNb),validPattern("""LngNb""",LngNb,"""[a-z]{4}\.[0-9]{3}\.[0-9]{3}\.[0-9]{2}"""),validPattern("""ShrtNb""",ShrtNb,"""[0-9]{3}"""),validChoice(PrtryNb,LngNb,ShrtNb))|

---

## Enum ISO20022.Setr044001.EUCapitalGain2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||EUSO|Int32||XmlEnum("""EUSO""")||
||EUSI|Int32||XmlEnum("""EUSI""")||

---

## Value ISO20022.Setr044001.EUCapitalGainType3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|EUCptlGn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,EUCptlGn))|

---

## Enum ISO20022.Setr044001.Eligibility1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PROF|Int32||XmlEnum("""PROF""")||
||RETL|Int32||XmlEnum("""RETL""")||
||ELIG|Int32||XmlEnum("""ELIG""")||

---

## Value ISO20022.Setr044001.FinancialInstrumentQuantity1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Setr044001.ForeignExchangeTerms18


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ConvtdAmt|ISO20022.Setr044001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ConvtdAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3}"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Setr044001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4}"""))|

---

## Value ISO20022.Setr044001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.GenericIdentification37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.IdentificationReference16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UnqTxIdr|String||XmlElement()||
|+|CollTxId|String||XmlElement()||
|+|CxlReqId|String||XmlElement()||
|+|CmplcId|String||XmlElement()||
|+|CmonId|String||XmlElement()||
|+|IndxId|String||XmlElement()||
|+|ScndryAllcnId|String||XmlElement()||
|+|IndvAllcnId|String||XmlElement()||
|+|AllcnId|String||XmlElement()||
|+|BlckId|String||XmlElement()||
|+|PoolId|String||XmlElement()||
|+|ClntOrdrLkId|String||XmlElement()||
|+|MktInfrstrctrTxId|String||XmlElement()||
|+|ExctgPtyTxId|String||XmlElement()||
|+|InstgPtyTxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""UnqTxIdr""",UnqTxIdr,"""[A-Z0-9]{18}[0-9]{2}[A-Z0-9]{0,32}"""),validChoice(UnqTxIdr,CollTxId,CxlReqId,CmplcId,CmonId,IndxId,ScndryAllcnId,IndvAllcnId,AllcnId,BlckId,PoolId,ClntOrdrLkId,MktInfrstrctrTxId,ExctgPtyTxId,InstgPtyTxId))|

---

## Value ISO20022.Setr044001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.IdentificationType43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.InstructionProcessingReason3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.RejectionReason67>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(NoSpcfdRsn,Rsn))|

---

## Value ISO20022.Setr044001.InstructionProcessingReason4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.RepairReason14>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(NoSpcfdRsn,Rsn))|

---

## Enum ISO20022.Setr044001.InterestType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||XINT|Int32||XmlEnum("""XINT""")||
||CINT|Int32||XmlEnum("""CINT""")||

---

## Value ISO20022.Setr044001.InvestorCapacity4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.Linkages77


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ref|ISO20022.Setr044001.IdentificationReference16Choice||XmlElement()||
|+|MsgNb|ISO20022.Setr044001.DocumentNumber17Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ref),validElement(MsgNb))|

---

## Value ISO20022.Setr044001.MarketIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4}"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Setr044001.MarketIdentification93


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Setr044001.MarketType18Choice||XmlElement()||
|+|Id|ISO20022.Setr044001.MarketIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Setr044001.MarketIdentification97


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Setr044001.MarketType8Choice||XmlElement()||
|+|Id|ISO20022.Setr044001.MarketIdentification3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp),validElement(Id))|

---

## Value ISO20022.Setr044001.MarketType18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.MarketType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||
||SECM|Int32||XmlEnum("""SECM""")||
||PRIM|Int32||XmlEnum("""PRIM""")||

---

## Enum ISO20022.Setr044001.MarketType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EXCH|Int32||XmlEnum("""EXCH""")||
||VARI|Int32||XmlEnum("""VARI""")||
||OTCO|Int32||XmlEnum("""OTCO""")||

---

## Value ISO20022.Setr044001.MarketType8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.MatchingReason5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.AllegementMatchingReason2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(NoSpcfdRsn,Rsn))|

---

## Value ISO20022.Setr044001.MatchingReason6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NoSpcfdRsn|String||XmlElement()||
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.UnmatchedReason23>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(NoSpcfdRsn,Rsn))|

---

## Enum ISO20022.Setr044001.MatchingStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NMAT|Int32||XmlEnum("""NMAT""")||
||MACH|Int32||XmlEnum("""MACH""")||

---

## Value ISO20022.Setr044001.MatchingStatus27Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.MatchingStatus35Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Setr044001.ProprietaryStatusAndReason6||XmlElement()||
|+|Umtchd|ISO20022.Setr044001.MatchingReason6Choice||XmlElement()||
|+|MtchgAllgd|ISO20022.Setr044001.MatchingReason5Choice||XmlElement()||
|+|MtchdWthTlrnce|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Mtchd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(Umtchd),validElement(MtchgAllgd),validElement(MtchdWthTlrnce),validElement(Mtchd),validChoice(PrtrySts,Umtchd,MtchgAllgd,MtchdWthTlrnce,Mtchd))|

---

## Value ISO20022.Setr044001.NameAndAddress13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Setr044001.PostalAddress8||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Setr044001.NoReasonCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NORE|Int32||XmlEnum("""NORE""")||

---

## Value ISO20022.Setr044001.Order23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcrdIntrstAmt|ISO20022.Setr044001.AmountAndDirection29||XmlElement()||
|+|AddtlTradInstrPrcgInf|String||XmlElement()||
|+|AddtlPhysOrRegnDtls|ISO20022.Setr044001.RegistrationParameters3||XmlElement()||
|+|Rptg|global::System.Collections.Generic.List<ISO20022.Setr044001.Reporting6Choice>||XmlElement()||
|+|YldTp|ISO20022.Setr044001.YieldCalculation7||XmlElement()||
|+|CallInTp|String||XmlElement()||
|+|MtchSts|ISO20022.Setr044001.MatchingStatus27Choice||XmlElement()||
|+|CptlGnTp|ISO20022.Setr044001.EUCapitalGainType3Choice||XmlElement()||
|+|ChrgTaxBsisTp|ISO20022.Setr044001.ChargeTaxBasisType2Choice||XmlElement()||
|+|DerivCvrd|String||XmlElement()||
|+|PosFct|String||XmlElement()||
|+|OrdrOrgtrElgblty|String||XmlElement()||
|+|CcyToBuyOrSell|ISO20022.Setr044001.CurrencyToBuyOrSell1Choice||XmlElement()||
|+|TradRgltryCondsTp|String||XmlElement()||
|+|AcrdIntrstPctg|Decimal||XmlElement()||
|+|IntrstTp|String||XmlElement()||
|+|GvUpNbOfDays|Decimal||XmlElement()||
|+|NbOfDaysAcrd|Decimal||XmlElement()||
|+|Comssn|ISO20022.Setr044001.Commission25||XmlElement()||
|+|CshMrgn|String||XmlElement()||
|+|TpOfPric|ISO20022.Setr044001.TypeOfPrice47Choice||XmlElement()||
|+|DealPric|ISO20022.Setr044001.Price14||XmlElement()||
|+|GrssTradAmt|ISO20022.Setr044001.AmountAndDirection29||XmlElement()||
|+|QtyBrkdwn|global::System.Collections.Generic.List<ISO20022.Setr044001.QuantityBreakdown76>||XmlElement()||
|+|ConfQty|ISO20022.Setr044001.Quantity6Choice||XmlElement()||
|+|PrtlFillDtls|global::System.Collections.Generic.List<ISO20022.Setr044001.PartialFill4>||XmlElement()||
|+|NAVDt|ISO20022.Setr044001.DateAndDateTime1Choice||XmlElement()||
|+|SttlmDt|ISO20022.Setr044001.SettlementDate16Choice||XmlElement()||
|+|PrcgDt|ISO20022.Setr044001.TradeDate7Choice||XmlElement()||
|+|TradDt|ISO20022.Setr044001.TradeDate7Choice||XmlElement()||
|+|TradOrgtnDt|DateTime||XmlElement()||
|+|OrdrBookgDt|DateTime||XmlElement()||
|+|PlcOfTrad|ISO20022.Setr044001.MarketIdentification93||XmlElement()||
|+|PreAdvc|String||XmlElement()||
|+|TradTxCond|global::System.Collections.Generic.List<ISO20022.Setr044001.TradeTransactionCondition9Choice>||XmlElement()||
|+|TradTxTp|ISO20022.Setr044001.TradeType4Choice||XmlElement()||
|+|Pmt|String||XmlElement()||
|+|Sd|String||XmlElement()||
|+|FinInstrmId|ISO20022.Setr044001.SecurityIdentification19||XmlElement()||
|+|ListId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ScndryClntOrdrId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|ClntOrdrId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OrdrId|global::System.Collections.Generic.List<String>||XmlElement()||
|+|BizPrcTp|ISO20022.Setr044001.BusinessProcessType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcrdIntrstAmt),validElement(AddtlPhysOrRegnDtls),validList("""Rptg""",Rptg),validElement(Rptg),validElement(YldTp),validElement(MtchSts),validElement(CptlGnTp),validElement(ChrgTaxBsisTp),validElement(CcyToBuyOrSell),validElement(Comssn),validElement(TpOfPric),validElement(DealPric),validElement(GrssTradAmt),validList("""QtyBrkdwn""",QtyBrkdwn),validElement(QtyBrkdwn),validElement(ConfQty),validList("""PrtlFillDtls""",PrtlFillDtls),validElement(PrtlFillDtls),validElement(NAVDt),validElement(SttlmDt),validElement(PrcgDt),validElement(TradDt),validElement(PlcOfTrad),validList("""TradTxCond""",TradTxCond),validElement(TradTxCond),validElement(TradTxTp),validElement(FinInstrmId),validElement(BizPrcTp))|

---

## Value ISO20022.Setr044001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Setr044001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Setr044001.PartialFill4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MtchIncrmtQty|ISO20022.Setr044001.QuantityOrAmount2Choice||XmlElement()||
|+|RmngQty|ISO20022.Setr044001.QuantityOrAmount2Choice||XmlElement()||
|+|PrevslyExctdQty|ISO20022.Setr044001.QuantityOrAmount2Choice||XmlElement()||
|+|OrgnlOrdrdQty|ISO20022.Setr044001.QuantityOrAmount2Choice||XmlElement()||
|+|PlcOfTrad|ISO20022.Setr044001.MarketIdentification97||XmlElement()||
|+|TradDt|ISO20022.Setr044001.TradeDate7Choice||XmlElement()||
|+|DealPric|ISO20022.Setr044001.Price14||XmlElement()||
|+|ConfQty|ISO20022.Setr044001.Quantity6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MtchIncrmtQty),validElement(RmngQty),validElement(PrevslyExctdQty),validElement(OrgnlOrdrdQty),validElement(PlcOfTrad),validElement(TradDt),validElement(DealPric),validElement(ConfQty))|

---

## Value ISO20022.Setr044001.PartyIdentification240Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr044001.NameAndAddress13||XmlElement()||
|+|PrtryId|ISO20022.Setr044001.GenericIdentification36||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(NmAndAdr,PrtryId,BIC))|

---

## Value ISO20022.Setr044001.PartyIdentification244Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|NmAndAdr|ISO20022.Setr044001.NameAndAddress13||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""),validElement(NmAndAdr),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validChoice(Ctry,NmAndAdr,BIC))|

---

## Value ISO20022.Setr044001.PartyIdentification267


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NmAndAdr|ISO20022.Setr044001.NameAndAddress13||XmlElement()||
|+|PrtryId|ISO20022.Setr044001.GenericIdentification36||XmlElement()||
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NmAndAdr),validElement(PrtryId),validPattern("""BIC""",BIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## Value ISO20022.Setr044001.PartyIdentification268


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Setr044001.PartyTextInformation1||XmlElement()||
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification244Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Setr044001.PartyIdentificationAndAccount218


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SfkpgAcct|String||XmlElement()||
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|AddtlInf|String||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnId),validElement(Id))|

---

## Value ISO20022.Setr044001.PartyIdentificationAndAccount220


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnId|ISO20022.Setr044001.AlternatePartyIdentification8||XmlElement()||
|+|AddtlInf|ISO20022.Setr044001.PartyTextInformation1||XmlElement()||
|+|CtryOfRes|String||XmlElement()||
|+|PrcgId|String||XmlElement()||
|+|CshAcct|ISO20022.Setr044001.CashAccountIdentification5Choice||XmlElement()||
|+|SfkpgAcct|String||XmlElement()||
|+|Id|ISO20022.Setr044001.PartyIdentification240Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnId),validElement(AddtlInf),validPattern("""CtryOfRes""",CtryOfRes,"""[A-Z]{2,2}"""),validElement(CshAcct),validElement(Id))|

---

## Value ISO20022.Setr044001.PartyTextInformation1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RegnDtls|String||XmlElement()||
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.PartyTextInformation5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PtyCtctDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.PendingProcessing2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rsn|global::System.Collections.Generic.List<ISO20022.Setr044001.AwaitingAffirmationReason2>||XmlElement()||
|+|NoSpcfdRsn|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Rsn""",Rsn),validList("""Rsn""",Rsn),validElement(Rsn),validChoice(Rsn,NoSpcfdRsn))|

---

## Enum ISO20022.Setr044001.PositionEffect2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLOA|Int32||XmlEnum("""CLOA""")||
||FIFO|Int32||XmlEnum("""FIFO""")||
||ROLL|Int32||XmlEnum("""ROLL""")||
||CLOS|Int32||XmlEnum("""CLOS""")||
||OPEN|Int32||XmlEnum("""OPEN""")||

---

## Value ISO20022.Setr044001.PostalAddress8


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

## Value ISO20022.Setr044001.Price14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|String||XmlElement()||
|+|Val|ISO20022.Setr044001.PriceRateOrAmount3Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val))|

---

## Value ISO20022.Setr044001.PriceRateOrAmount3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Setr044001.ActiveOrHistoricCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Enum ISO20022.Setr044001.PriceValueType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACTU|Int32||XmlEnum("""ACTU""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||VACT|Int32||XmlEnum("""VACT""")||
||FICT|Int32||XmlEnum("""FICT""")||
||TEDY|Int32||XmlEnum("""TEDY""")||
||TEDP|Int32||XmlEnum("""TEDP""")||
||ABSO|Int32||XmlEnum("""ABSO""")||
||PEUN|Int32||XmlEnum("""PEUN""")||
||SPRE|Int32||XmlEnum("""SPRE""")||
||YIEL|Int32||XmlEnum("""YIEL""")||
||PARV|Int32||XmlEnum("""PARV""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Value ISO20022.Setr044001.ProcessingStatus98Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Setr044001.ProprietaryStatusAndReason6||XmlElement()||
|+|Trtd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|TradgSspdByStockXchg|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|StgInstr|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|SttlmInstrSnt|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Rjctd|ISO20022.Setr044001.InstructionProcessingReason3Choice||XmlElement()||
|+|RcvdAtIntrmy|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|PdgPrcg|ISO20022.Setr044001.PendingProcessing2Choice||XmlElement()||
|+|OpnOrdr|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|NoInstr|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|InRpr|ISO20022.Setr044001.InstructionProcessingReason4Choice||XmlElement()||
|+|Gnrtd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Futr|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|FullyExctdConfSnt|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|ForcdRjctn|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Done|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|DfltActn|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|AlrdyMtchdAndAffrmd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|AckdAccptd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(Trtd),validElement(TradgSspdByStockXchg),validElement(StgInstr),validElement(SttlmInstrSnt),validElement(Rjctd),validElement(RcvdAtIntrmy),validElement(PdgPrcg),validElement(OpnOrdr),validElement(NoInstr),validElement(InRpr),validElement(Gnrtd),validElement(Futr),validElement(FullyExctdConfSnt),validElement(ForcdRjctn),validElement(Done),validElement(DfltActn),validElement(AlrdyMtchdAndAffrmd),validElement(AckdAccptd),validChoice(PrtrySts,Trtd,TradgSspdByStockXchg,StgInstr,SttlmInstrSnt,Rjctd,RcvdAtIntrmy,PdgPrcg,OpnOrdr,NoInstr,InRpr,Gnrtd,Futr,FullyExctdConfSnt,ForcdRjctn,Done,DfltActn,AlrdyMtchdAndAffrmd,AckdAccptd))|

---

## Value ISO20022.Setr044001.ProprietaryReason4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Rsn|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Rsn))|

---

## Value ISO20022.Setr044001.ProprietaryStatusAndReason6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryRsn|global::System.Collections.Generic.List<ISO20022.Setr044001.ProprietaryReason4>||XmlElement()||
|+|PrtrySts|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PrtryRsn""",PrtryRsn),validElement(PrtryRsn),validElement(PrtrySts))|

---

## Value ISO20022.Setr044001.PurposeCode9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.Quantity6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Setr044001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Setr044001.FinancialInstrumentQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Value ISO20022.Setr044001.QuantityBreakdown76


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LotPric|ISO20022.Setr044001.Price14||XmlElement()||
|+|LotDtTm|ISO20022.Setr044001.DateAndDateTime1Choice||XmlElement()||
|+|LotQty|ISO20022.Setr044001.FinancialInstrumentQuantity1Choice||XmlElement()||
|+|LotNb|ISO20022.Setr044001.GenericIdentification37||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LotPric),validElement(LotDtTm),validElement(LotQty),validElement(LotNb))|

---

## Value ISO20022.Setr044001.QuantityOrAmount2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Setr044001.ActiveCurrencyAndAmount||XmlElement()||
|+|Qty|ISO20022.Setr044001.FinancialInstrumentQuantity1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(Qty),validChoice(Amt,Qty))|

---

## Value ISO20022.Setr044001.RegistrationParameters3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertNb|global::System.Collections.Generic.List<ISO20022.Setr044001.SecuritiesCertificate3>||XmlElement()||
|+|RegarAcct|String||XmlElement()||
|+|CertfctnDtTm|ISO20022.Setr044001.DateAndDateTime1Choice||XmlElement()||
|+|CertfctnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CertNb""",CertNb),validElement(CertNb),validElement(CertfctnDtTm))|

---

## Value ISO20022.Setr044001.RejectionReason52Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.RejectionReason67


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.RejectionReason52Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Enum ISO20022.Setr044001.RejectionReason78Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ICAG|Int32||XmlEnum("""ICAG""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||INDT|Int32||XmlEnum("""INDT""")||
||FAIL|Int32||XmlEnum("""FAIL""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||GAMN|Int32||XmlEnum("""GAMN""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||XRAT|Int32||XmlEnum("""XRAT""")||
||RESU|Int32||XmlEnum("""RESU""")||
||DISE|Int32||XmlEnum("""DISE""")||
||DISC|Int32||XmlEnum("""DISC""")||
||CPTY|Int32||XmlEnum("""CPTY""")||
||CADI|Int32||XmlEnum("""CADI""")||
||SIDE|Int32||XmlEnum("""SIDE""")||
||EQTY|Int32||XmlEnum("""EQTY""")||
||PRIC|Int32||XmlEnum("""PRIC""")||
||INPR|Int32||XmlEnum("""INPR""")||
||EXLI|Int32||XmlEnum("""EXLI""")||
||UKWN|Int32||XmlEnum("""UKWN""")||
||OPTY|Int32||XmlEnum("""OPTY""")||
||OPNM|Int32||XmlEnum("""OPNM""")||
||INIR|Int32||XmlEnum("""INIR""")||
||VASU|Int32||XmlEnum("""VASU""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||TXST|Int32||XmlEnum("""TXST""")||
||TQNP|Int32||XmlEnum("""TQNP""")||
||TQHI|Int32||XmlEnum("""TQHI""")||
||TNIU|Int32||XmlEnum("""TNIU""")||
||TNAR|Int32||XmlEnum("""TNAR""")||
||TERM|Int32||XmlEnum("""TERM""")||
||SETS|Int32||XmlEnum("""SETS""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||CTRA|Int32||XmlEnum("""CTRA""")||
||REFE|Int32||XmlEnum("""REFE""")||
||QUNP|Int32||XmlEnum("""QUNP""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||ODNP|Int32||XmlEnum("""ODNP""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||NARR|Int32||XmlEnum("""NARR""")||
||INNA|Int32||XmlEnum("""INNA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FEEE|Int32||XmlEnum("""FEEE""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DMON|Int32||XmlEnum("""DMON""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||COMC|Int32||XmlEnum("""COMC""")||
||CADE|Int32||XmlEnum("""CADE""")||
||BUSE|Int32||XmlEnum("""BUSE""")||
||ASTM|Int32||XmlEnum("""ASTM""")||

---

## Value ISO20022.Setr044001.RepairReason14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.RepairReason19Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Setr044001.RepairReason19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.RepairReason7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VASU|Int32||XmlEnum("""VASU""")||
||ULNK|Int32||XmlEnum("""ULNK""")||
||TXST|Int32||XmlEnum("""TXST""")||
||TERM|Int32||XmlEnum("""TERM""")||
||SETS|Int32||XmlEnum("""SETS""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||CTRA|Int32||XmlEnum("""CTRA""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||NRGN|Int32||XmlEnum("""NRGN""")||
||NRGM|Int32||XmlEnum("""NRGM""")||
||NCRR|Int32||XmlEnum("""NCRR""")||
||NARR|Int32||XmlEnum("""NARR""")||
||LEOG|Int32||XmlEnum("""LEOG""")||
||INNA|Int32||XmlEnum("""INNA""")||
||IIND|Int32||XmlEnum("""IIND""")||
||IEXE|Int32||XmlEnum("""IEXE""")||
||ICUS|Int32||XmlEnum("""ICUS""")||
||ICAG|Int32||XmlEnum("""ICAG""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FEEE|Int32||XmlEnum("""FEEE""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DMON|Int32||XmlEnum("""DMON""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||COMC|Int32||XmlEnum("""COMC""")||
||CASY|Int32||XmlEnum("""CASY""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CADE|Int32||XmlEnum("""CADE""")||
||BUSE|Int32||XmlEnum("""BUSE""")||
||BATC|Int32||XmlEnum("""BATC""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Setr044001.ReplacementProcessingStatus10Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtrySts|ISO20022.Setr044001.ProprietaryStatusAndReason6||XmlElement()||
|+|ModReqd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Rjctd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|RcvdAtStockXchg|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|RcvdAtIntrmy|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Pdg|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|PrtlRplcmntAccptd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|InRpr|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Dnd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Cmpltd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
|+|Accptd|ISO20022.Setr044001.ProprietaryReason4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtrySts),validElement(ModReqd),validElement(Rjctd),validElement(RcvdAtStockXchg),validElement(RcvdAtIntrmy),validElement(Pdg),validElement(PrtlRplcmntAccptd),validElement(InRpr),validElement(Dnd),validElement(Cmpltd),validElement(Accptd),validChoice(PrtrySts,ModReqd,Rjctd,RcvdAtStockXchg,RcvdAtIntrmy,Pdg,PrtlRplcmntAccptd,InRpr,Dnd,Cmpltd,Accptd))|

---

## Enum ISO20022.Setr044001.Reporting2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DEFR|Int32||XmlEnum("""DEFR""")||
||REGU|Int32||XmlEnum("""REGU""")||
||STEX|Int32||XmlEnum("""STEX""")||

---

## Value ISO20022.Setr044001.Reporting6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.SecuritiesAccount35


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nm|String||XmlElement()||
|+|Tp|ISO20022.Setr044001.PurposeCode9Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Enum ISO20022.Setr044001.SecuritiesAccountPurposeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHYS|Int32||XmlEnum("""PHYS""")||
||DVPA|Int32||XmlEnum("""DVPA""")||
||CEND|Int32||XmlEnum("""CEND""")||
||ABRD|Int32||XmlEnum("""ABRD""")||
||SHOR|Int32||XmlEnum("""SHOR""")||
||MARG|Int32||XmlEnum("""MARG""")||

---

## Value ISO20022.Setr044001.SecuritiesCertificate3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Nb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Setr044001.SupplementaryData1>||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Setr044001.SettlementParties121||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Setr044001.SettlementParties121||XmlElement()||
|#|ConfPties|global::System.Collections.Generic.List<ISO20022.Setr044001.ConfirmationParties9>||XmlElement()||
|#|CtrPtyTradgDtls|ISO20022.Setr044001.Order23||XmlElement()||
|#|PtyTradgDtls|ISO20022.Setr044001.Order23||XmlElement()||
|#|CxlPrcgSts|ISO20022.Setr044001.CancellationProcessingStatus10Choice||XmlElement()||
|#|RplcmntPrcgSts|ISO20022.Setr044001.ReplacementProcessingStatus10Choice||XmlElement()||
|#|MtchgSts|ISO20022.Setr044001.MatchingStatus35Choice||XmlElement()||
|#|PrcgSts|ISO20022.Setr044001.ProcessingStatus98Choice||XmlElement()||
|#|AffirmSts|ISO20022.Setr044001.AffirmationStatus11Choice||XmlElement()||
|#|Refs|global::System.Collections.Generic.List<ISO20022.Setr044001.Linkages77>||XmlElement()||
|#|Id|ISO20022.Setr044001.TransactiontIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validList("""ConfPties""",ConfPties),validElement(ConfPties),validElement(CtrPtyTradgDtls),validElement(PtyTradgDtls),validElement(CxlPrcgSts),validElement(RplcmntPrcgSts),validElement(MtchgSts),validElement(PrcgSts),validElement(AffirmSts),validRequired("""Refs""",Refs),validList("""Refs""",Refs),validElement(Refs),validElement(Id))|

---

## Value ISO20022.Setr044001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Setr044001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Setr044001.SettlementDate16Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Cd|ISO20022.Setr044001.SettlementDateCode12Choice||XmlElement()||
|+|Dt|ISO20022.Setr044001.DateAndDateTime1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd),validElement(Dt),validChoice(Cd,Dt))|

---

## Enum ISO20022.Setr044001.SettlementDate5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WISS|Int32||XmlEnum("""WISS""")||
||TBAT|Int32||XmlEnum("""TBAT""")||
||WHID|Int32||XmlEnum("""WHID""")||
||WDIS|Int32||XmlEnum("""WDIS""")||
||SELL|Int32||XmlEnum("""SELL""")||
||TFIV|Int32||XmlEnum("""TFIV""")||
||TFOR|Int32||XmlEnum("""TFOR""")||
||TTRE|Int32||XmlEnum("""TTRE""")||
||TTWO|Int32||XmlEnum("""TTWO""")||
||TONE|Int32||XmlEnum("""TONE""")||
||NXTD|Int32||XmlEnum("""NXTD""")||
||CASH|Int32||XmlEnum("""CASH""")||
||REGU|Int32||XmlEnum("""REGU""")||

---

## Value ISO20022.Setr044001.SettlementDateCode12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.SettlementParties121


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pty5|ISO20022.Setr044001.PartyIdentificationAndAccount218||XmlElement()||
|+|Pty4|ISO20022.Setr044001.PartyIdentificationAndAccount218||XmlElement()||
|+|Pty3|ISO20022.Setr044001.PartyIdentificationAndAccount218||XmlElement()||
|+|Pty2|ISO20022.Setr044001.PartyIdentificationAndAccount218||XmlElement()||
|+|Pty1|ISO20022.Setr044001.PartyIdentificationAndAccount218||XmlElement()||
|+|Dpstry|ISO20022.Setr044001.PartyIdentification268||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Pty5),validElement(Pty4),validElement(Pty3),validElement(Pty2),validElement(Pty1),validElement(Dpstry))|

---

## Enum ISO20022.Setr044001.Side3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||OPEX|Int32||XmlEnum("""OPEX""")||
||BORW|Int32||XmlEnum("""BORW""")||
||LEND|Int32||XmlEnum("""LEND""")||
||SSEX|Int32||XmlEnum("""SSEX""")||
||SESH|Int32||XmlEnum("""SESH""")||
||SEPL|Int32||XmlEnum("""SEPL""")||
||BUMI|Int32||XmlEnum("""BUMI""")||
||TWOS|Int32||XmlEnum("""TWOS""")||
||UNDI|Int32||XmlEnum("""UNDI""")||
||OPPO|Int32||XmlEnum("""OPPO""")||
||DEFI|Int32||XmlEnum("""DEFI""")||
||CSHE|Int32||XmlEnum("""CSHE""")||
||CRSH|Int32||XmlEnum("""CRSH""")||
||CROS|Int32||XmlEnum("""CROS""")||
||SELL|Int32||XmlEnum("""SELL""")||
||BUYI|Int32||XmlEnum("""BUYI""")||

---

## Value ISO20022.Setr044001.SimpleIdentificationInformation2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Setr044001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Setr044001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Setr044001.TradeDate7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Val|ISO20022.Setr044001.TradingDateCode2Choice||XmlElement()||
|+|Dt|ISO20022.Setr044001.DateAndDateTime1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Val),validElement(Dt),validChoice(Val,Dt))|

---

## Enum ISO20022.Setr044001.TradeRegulatoryConditions1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USOL|Int32||XmlEnum("""USOL""")||
||SOLI|Int32||XmlEnum("""SOLI""")||

---

## Value ISO20022.Setr044001.TradeTransactionCondition9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.TradeType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||FUTR|Int32||XmlEnum("""FUTR""")||
||FUOP|Int32||XmlEnum("""FUOP""")||
||OPTN|Int32||XmlEnum("""OPTN""")||
||FBBT|Int32||XmlEnum("""FBBT""")||
||BOSU|Int32||XmlEnum("""BOSU""")||
||OFIT|Int32||XmlEnum("""OFIT""")||
||BORE|Int32||XmlEnum("""BORE""")||
||LABO|Int32||XmlEnum("""LABO""")||
||BOEN|Int32||XmlEnum("""BOEN""")||
||BOST|Int32||XmlEnum("""BOST""")||
||ISSU|Int32||XmlEnum("""ISSU""")||
||EMTR|Int32||XmlEnum("""EMTR""")||
||GUAR|Int32||XmlEnum("""GUAR""")||
||AGEN|Int32||XmlEnum("""AGEN""")||
||VWAP|Int32||XmlEnum("""VWAP""")||
||RISK|Int32||XmlEnum("""RISK""")||
||BRBR|Int32||XmlEnum("""BRBR""")||
||TRAD|Int32||XmlEnum("""TRAD""")||
||PROG|Int32||XmlEnum("""PROG""")||
||PRAL|Int32||XmlEnum("""PRAL""")||
||LIST|Int32||XmlEnum("""LIST""")||
||IPOO|Int32||XmlEnum("""IPOO""")||
||INDX|Int32||XmlEnum("""INDX""")||
||BSKT|Int32||XmlEnum("""BSKT""")||

---

## Value ISO20022.Setr044001.TradeType4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.TradingCapacity4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TAGT|Int32||XmlEnum("""TAGT""")||
||SINT|Int32||XmlEnum("""SINT""")||
||RMKT|Int32||XmlEnum("""RMKT""")||
||MLTF|Int32||XmlEnum("""MLTF""")||
||MKTM|Int32||XmlEnum("""MKTM""")||
||INFI|Int32||XmlEnum("""INFI""")||
||BAGN|Int32||XmlEnum("""BAGN""")||
||PRAG|Int32||XmlEnum("""PRAG""")||
||OAGN|Int32||XmlEnum("""OAGN""")||
||CAGN|Int32||XmlEnum("""CAGN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||
||PROP|Int32||XmlEnum("""PROP""")||
||RISP|Int32||XmlEnum("""RISP""")||
||CPRN|Int32||XmlEnum("""CPRN""")||
||PRIN|Int32||XmlEnum("""PRIN""")||

---

## Enum ISO20022.Setr044001.TradingCapacity6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PRIN|Int32||XmlEnum("""PRIN""")||
||PRAG|Int32||XmlEnum("""PRAG""")||
||OAGN|Int32||XmlEnum("""OAGN""")||
||CPRN|Int32||XmlEnum("""CPRN""")||
||CAGN|Int32||XmlEnum("""CAGN""")||
||BAGN|Int32||XmlEnum("""BAGN""")||
||AGEN|Int32||XmlEnum("""AGEN""")||

---

## Enum ISO20022.Setr044001.TradingDate1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VARI|Int32||XmlEnum("""VARI""")||

---

## Value ISO20022.Setr044001.TradingDateCode2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.TradingPartyCapacity3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification36||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.TradingPartyCapacity4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.TransactiontIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Setr044001.TypeOfIdentification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXID|Int32||XmlEnum("""TXID""")||
||FIIN|Int32||XmlEnum("""FIIN""")||
||CORP|Int32||XmlEnum("""CORP""")||
||CHTY|Int32||XmlEnum("""CHTY""")||
||ARNU|Int32||XmlEnum("""ARNU""")||

---

## Enum ISO20022.Setr044001.TypeOfPrice3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RDAV|Int32||XmlEnum("""RDAV""")||
||PARV|Int32||XmlEnum("""PARV""")||
||NET1|Int32||XmlEnum("""NET1""")||
||NET2|Int32||XmlEnum("""NET2""")||
||GREX|Int32||XmlEnum("""GREX""")||
||AVOV|Int32||XmlEnum("""AVOV""")||
||AVER|Int32||XmlEnum("""AVER""")||

---

## Value ISO20022.Setr044001.TypeOfPrice47Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.UnaffirmedReason1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NAFF|Int32||XmlEnum("""NAFF""")||

---

## Value ISO20022.Setr044001.UnaffirmedReason3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Setr044001.UnmatchedReason23


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlRsnInf|String||XmlElement()||
|+|Cd|ISO20022.Setr044001.UnmatchedReason32Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Cd))|

---

## Value ISO20022.Setr044001.UnmatchedReason32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Setr044001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Setr044001.UnmatchedReason4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CLSE|Int32||XmlEnum("""CLSE""")||
||ENFC|Int32||XmlEnum("""ENFC""")||
||LTME|Int32||XmlEnum("""LTME""")||
||CUFC|Int32||XmlEnum("""CUFC""")||
||INTT|Int32||XmlEnum("""INTT""")||
||LWCO|Int32||XmlEnum("""LWCO""")||
||TRTR|Int32||XmlEnum("""TRTR""")||
||OPLI|Int32||XmlEnum("""OPLI""")||
||BOIA|Int32||XmlEnum("""BOIA""")||
||TRTE|Int32||XmlEnum("""TRTE""")||
||TRSA|Int32||XmlEnum("""TRSA""")||
||OLID|Int32||XmlEnum("""OLID""")||
||MADA|Int32||XmlEnum("""MADA""")||
||DBNM|Int32||XmlEnum("""DBNM""")||
||TACS|Int32||XmlEnum("""TACS""")||
||CATI|Int32||XmlEnum("""CATI""")||
||DEAS|Int32||XmlEnum("""DEAS""")||
||ACRS|Int32||XmlEnum("""ACRS""")||
||SHAI|Int32||XmlEnum("""SHAI""")||
||ACRU|Int32||XmlEnum("""ACRU""")||
||SCRA|Int32||XmlEnum("""SCRA""")||
||COID|Int32||XmlEnum("""COID""")||
||SDAT|Int32||XmlEnum("""SDAT""")||
||TACR|Int32||XmlEnum("""TACR""")||
||BOFE|Int32||XmlEnum("""BOFE""")||
||OTHI|Int32||XmlEnum("""OTHI""")||
||COAX|Int32||XmlEnum("""COAX""")||
||BORT|Int32||XmlEnum("""BORT""")||
||POSE|Int32||XmlEnum("""POSE""")||
||VASU|Int32||XmlEnum("""VASU""")||
||TXST|Int32||XmlEnum("""TXST""")||
||TERM|Int32||XmlEnum("""TERM""")||
||SETS|Int32||XmlEnum("""SETS""")||
||SETR|Int32||XmlEnum("""SETR""")||
||SAFE|Int32||XmlEnum("""SAFE""")||
||RTGS|Int32||XmlEnum("""RTGS""")||
||RSPR|Int32||XmlEnum("""RSPR""")||
||RERT|Int32||XmlEnum("""RERT""")||
||REPP|Int32||XmlEnum("""REPP""")||
||REPO|Int32||XmlEnum("""REPO""")||
||REPA|Int32||XmlEnum("""REPA""")||
||PODU|Int32||XmlEnum("""PODU""")||
||PLCE|Int32||XmlEnum("""PLCE""")||
||PHYS|Int32||XmlEnum("""PHYS""")||
||NARR|Int32||XmlEnum("""NARR""")||
||MCAN|Int32||XmlEnum("""MCAN""")||
||LEOG|Int32||XmlEnum("""LEOG""")||
||LATE|Int32||XmlEnum("""LATE""")||
||FORF|Int32||XmlEnum("""FORF""")||
||EXEC|Int32||XmlEnum("""EXEC""")||
||DTRD|Int32||XmlEnum("""DTRD""")||
||DSEC|Int32||XmlEnum("""DSEC""")||
||DQUA|Int32||XmlEnum("""DQUA""")||
||DMON|Int32||XmlEnum("""DMON""")||
||DEPT|Int32||XmlEnum("""DEPT""")||
||DELN|Int32||XmlEnum("""DELN""")||
||DEAL|Int32||XmlEnum("""DEAL""")||
||DDEA|Int32||XmlEnum("""DDEA""")||
||DDAT|Int32||XmlEnum("""DDAT""")||
||CPCA|Int32||XmlEnum("""CPCA""")||
||CMIS|Int32||XmlEnum("""CMIS""")||
||CHAR|Int32||XmlEnum("""CHAR""")||
||CADE|Int32||XmlEnum("""CADE""")||
||ADEA|Int32||XmlEnum("""ADEA""")||

---

## Value ISO20022.Setr044001.YieldCalculation7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|ClctnDt|DateTime||XmlElement()||
|+|ValPrd|ISO20022.Setr044001.DateTimePeriod1Choice||XmlElement()||
|+|ValDt|DateTime||XmlElement()||
|+|RedPric|ISO20022.Setr044001.Price14||XmlElement()||
|+|ClctnTp|String||XmlElement()||
|+|Val|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ValPrd),validElement(RedPric))|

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

