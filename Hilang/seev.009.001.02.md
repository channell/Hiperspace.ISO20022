# seev.009.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev009001.ActiveCurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Seev009001.AdditionalBusinessProcess9Code {
        INCP = 
        REAC = 
        PPRE = 
        FPRE = 
        PPUT = 
        CONS = 
        SCHM = 
        NPLE = 
        NAMC = 
        CNTR = 
        ATXF = 
        ACLA = 
    }
    class ISO20022.Seev009001.AdditionalBusinessProcessFormat17Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.AdditionalBusinessProcessFormat17Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.AddressType2Code {
        DLVY = 
        MLTO = 
        BIZZ = 
        HOME = 
        PBOX = 
        ADDR = 
    }
    class ISO20022.Seev009001.AgentCANotificationAdviceV02 {
        # AddtlInf  : ISO20022.Seev009001.CorporateActionNarrative2
        # CorpActnOptnDtls  : global::System.Collections.Generic.List~ISO20022.Seev009001.CorporateActionOption235~
        # CorpActnDtls  : ISO20022.Seev009001.CorporateAction83
        # CorpActnGnlInf  : ISO20022.Seev009001.CorporateActionGeneralInformation172
        # AgtInf  : global::System.Collections.Generic.List~ISO20022.Seev009001.CorporateActionAgent2~
        # PrvsNtfctnId  : ISO20022.Seev009001.DocumentIdentification31
        # NtfctnGnlInf  : ISO20022.Seev009001.CorporateActionNotification12
        # Pgntn  : ISO20022.Seev009001.Pagination1
    }
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.CorporateActionNarrative2
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.CorporateActionOption235
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.CorporateAction83
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.CorporateActionGeneralInformation172
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.CorporateActionAgent2
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.DocumentIdentification31
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.CorporateActionNotification12
    ISO20022.Seev009001.AgentCANotificationAdviceV02 *-- ISO20022.Seev009001.Pagination1
    class ISO20022.Seev009001.AmountAndQuantityRatio4 {
        + Qty  : Decimal
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.AmountAndQuantityRatio4 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountAndRateStatus1 {
        + RateSts  : String
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.AmountAndRateStatus1 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountPrice2 {
        + PricVal  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev009001.AmountPrice2 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountPrice3 {
        + PricVal  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev009001.AmountPrice3 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountPrice6 {
        + PricVal  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev009001.AmountPrice6 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountPricePerAmount2 {
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + PricVal  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev009001.AmountPricePerAmount2 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.AmountPricePerAmount2 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10 {
        + FinInstrmQty  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + PricVal  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + AmtPricTp  : String
    }
    ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.AmountPriceType1Code {
        PREM = 
        PLOT = 
        DISC = 
        ACTU = 
    }
    class ISO20022.Seev009001.AmountPriceType2Code {
        ACTU = 
    }
    class ISO20022.Seev009001.AmountPriceType3Code {
        PLOT = 
        ACTU = 
    }
    class ISO20022.Seev009001.AmountToAmountRatio2 {
        + Amt2  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + Amt1  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.AmountToAmountRatio2 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.AmountToAmountRatio2 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.BeneficiaryCertificationType13Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.BeneficiaryCertificationType13Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.BeneficiaryCertificationType6Code {
        DIOR = 
        PAPW = 
        FRAC = 
        PABD = 
        TRBD = 
        QIBB = 
        NCOM = 
        FULL = 
        NDOM = 
        DOMI = 
        ACCI = 
    }
    class ISO20022.Seev009001.BorrowerLendingDeadline5 {
        + Brrwr  : ISO20022.Seev009001.PartyIdentification127Choice
        + StockLndgDdln  : ISO20022.Seev009001.DateFormat43Choice
    }
    ISO20022.Seev009001.BorrowerLendingDeadline5 *-- ISO20022.Seev009001.PartyIdentification127Choice
    ISO20022.Seev009001.BorrowerLendingDeadline5 *-- ISO20022.Seev009001.DateFormat43Choice
    class ISO20022.Seev009001.CapitalGainFormat3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.CapitalGainFormat3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.CashOption108 {
        + PricDtls  : ISO20022.Seev009001.PriceDetails39
        + RateAndAmtDtls  : ISO20022.Seev009001.Rate44
        + NRATaxRptblInd  : String
        + EstmtdRateInd  : String
        + FXDtls  : ISO20022.Seev009001.ForeignExchangeTerms39
        + DtDtls  : ISO20022.Seev009001.CorporateActionDate84
        + AmtDtls  : ISO20022.Seev009001.CorporateActionAmounts71
        + CtryOfIncmSrc  : String
        + PricClctnMtd  : ISO20022.Seev009001.PriceCalculationMethod2Choice
        + XmptnTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.GenericIdentification30~
        + OthrIncmTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.GenericIdentification30~
        + IncmTp  : ISO20022.Seev009001.GenericIdentification30
        + NonElgblPrcdsInd  : ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice
        + CdtDbtInd  : String
    }
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.PriceDetails39
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.Rate44
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.ForeignExchangeTerms39
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.CorporateActionDate84
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.CorporateActionAmounts71
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.PriceCalculationMethod2Choice
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.CashOption108 *-- ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice
    class ISO20022.Seev009001.CertificationFormatType1Code {
        PHYS = 
        ELEC = 
    }
    class ISO20022.Seev009001.CertificationTypeFormat3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.CertificationTypeFormat3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.ClassificationType32Choice {
        + AltrnClssfctn  : ISO20022.Seev009001.GenericIdentification36
        + ClssfctnFinInstrm  : String
    }
    ISO20022.Seev009001.ClassificationType32Choice *-- ISO20022.Seev009001.GenericIdentification36
    class ISO20022.Seev009001.ConsentType1Code {
        DUPY = 
        CTRM = 
    }
    class ISO20022.Seev009001.ConsentTypeFormat4Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.ConsentTypeFormat4Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.ContactIdentification1 {
        + EmailAdr  : String
        + FaxNb  : String
        + PhneNb  : String
        + Role  : String
        + GvnNm  : String
        + NmPrfx  : String
        + Nm  : String
    }
    class ISO20022.Seev009001.CorporateAction83 {
        + AddtlInf  : ISO20022.Seev009001.CorporateActionNarrative58
        + CertDtls  : global::System.Collections.Generic.List~ISO20022.Seev009001.CorporateActionSD26~
        + PrratnRtrMinQtyTrtmnt  : String
        + NtceTp  : String
        + NewPlcOfIncorprtn  : String
        + DtchAuctnTp  : ISO20022.Seev009001.DutchAuctionTypeFormat1Choice
        + TaxOnNonDstrbtdPrcdsInd  : global::System.Collections.Generic.List~ISO20022.Seev009001.GenericIdentification30~
        + InfTp  : ISO20022.Seev009001.InformationTypeFormat4Choice
        + CnsntTp  : ISO20022.Seev009001.ConsentTypeFormat4Choice
        + CertfctnTp  : ISO20022.Seev009001.CertificationTypeFormat3Choice
        + LtryTp  : ISO20022.Seev009001.LotteryTypeFormat4Choice
        + TaxblIncmPerShrClctd  : ISO20022.Seev009001.TaxableIncomePerShareCalculatedFormat3Choice
        + CptlGnInOutInd  : ISO20022.Seev009001.CapitalGainFormat3Choice
        + IntrmdtSctiesDstrbtnTp  : ISO20022.Seev009001.IntermediateSecuritiesDistributionTypeFormat15Choice
        + ChngTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.CorporateActionChangeTypeFormat5Choice~
        + AddtlBizPrcInd  : global::System.Collections.Generic.List~ISO20022.Seev009001.AdditionalBusinessProcessFormat17Choice~
        + EvtStag  : global::System.Collections.Generic.List~ISO20022.Seev009001.CorporateActionEventStageFormat13Choice~
        + RnncblEntitlmntStsTp  : ISO20022.Seev009001.RenounceableEntitlementStatusTypeFormat3Choice
        + OfferTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.OfferTypeFormat14Choice~
        + OcrncTp  : ISO20022.Seev009001.DistributionTypeFormat7Choice
        + DvddTp  : ISO20022.Seev009001.DividendTypeFormat9Choice
        + FrftrOfIntrstInd  : String
        + SplmtryIndctrs  : ISO20022.Seev009001.CorporateActionSupplementaryIndicators1
        + AcrdIntrstInd  : String
        + RstrctnInd  : String
        + ChrgsApldInd  : String
        + AccptncPrtyLvl  : String
        + IntrstAcrdNbOfDays  : Decimal
        + SctiesQty  : ISO20022.Seev009001.CorporateActionQuantity11
        + PricDtls  : ISO20022.Seev009001.CorporateActionPrice85
        + RateAndAmtDtls  : ISO20022.Seev009001.CorporateActionRate122
        + PrdDtls  : ISO20022.Seev009001.CorporateActionPeriod16
        + AmtDtls  : ISO20022.Seev009001.CorporateActionAmounts70
        + EvtBalDtls  : ISO20022.Seev009001.CorporateActionBalanceDetails47
        + DtDtls  : ISO20022.Seev009001.CorporateActionDate83
    }
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionNarrative58
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionSD26
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.DutchAuctionTypeFormat1Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.InformationTypeFormat4Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.ConsentTypeFormat4Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CertificationTypeFormat3Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.LotteryTypeFormat4Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.TaxableIncomePerShareCalculatedFormat3Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CapitalGainFormat3Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.IntermediateSecuritiesDistributionTypeFormat15Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionChangeTypeFormat5Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.AdditionalBusinessProcessFormat17Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionEventStageFormat13Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.RenounceableEntitlementStatusTypeFormat3Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.OfferTypeFormat14Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.DistributionTypeFormat7Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.DividendTypeFormat9Choice
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionSupplementaryIndicators1
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionQuantity11
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionPrice85
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionRate122
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionPeriod16
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionAmounts70
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionBalanceDetails47
    ISO20022.Seev009001.CorporateAction83 *-- ISO20022.Seev009001.CorporateActionDate83
    class ISO20022.Seev009001.CorporateActionAgent2 {
        + RedAgt  : ISO20022.Seev009001.PartyIdentification289
        + TrfAgt  : ISO20022.Seev009001.PartyIdentification289
        + Issr  : ISO20022.Seev009001.PartyIdentification289
        + InfAgt  : ISO20022.Seev009001.PartyIdentification289
        + SlctnAgt  : ISO20022.Seev009001.PartyIdentification289
        + RmktgAgt  : ISO20022.Seev009001.PartyIdentification289
        + Regar  : ISO20022.Seev009001.PartyIdentification289
        + PngAgt  : ISO20022.Seev009001.PartyIdentification289
        + IssrAgt  : ISO20022.Seev009001.PartyIdentification289
    }
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    ISO20022.Seev009001.CorporateActionAgent2 *-- ISO20022.Seev009001.PartyIdentification289
    class ISO20022.Seev009001.CorporateActionAmounts70 {
        + NonRfnddAmt  : Decimal
        + RfnddAmt  : Decimal
    }
    class ISO20022.Seev009001.CorporateActionAmounts71 {
        + BuyUpAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + DmdRyltsAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + DmdIntrstAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + DmdFndAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + DmdDvddAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + FrgnIncmAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + DmdAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + TxTax  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + TaxOnIncmAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + BckUpWhldgTaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + NRATaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + FATCATaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + EqulstnAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + AcrdIntrstAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + EUTaxRtntnAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + StockXchgTax  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + IncmPrtn  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + RedPrmAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + PrncplOrCrps  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + OrgnlAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + EntitldAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + ChrgsAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + ShppgFeesAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + RgltryFeesAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + LclBrkrComssnAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + PngAgtComssnAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + ExctgBrkrAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + FsclStmpAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + ScndLvlTaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + WhldgTaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + AddtlTaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + TaxCdtAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + TaxRclmAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + StmpDtyAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + ValAddedTaxAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + TaxDfrrdAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + TaxFreeAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + SndryOrOthrAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + UfrnkdAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + FullyFrnkdAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + RinvstmtAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + ManfctrdDvddPmtAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + IndmntyAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + IntrstAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + CptlGn  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + CshInLieuOfShr  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + SlctnFees  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + NetAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + GrssAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
    }
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    ISO20022.Seev009001.CorporateActionAmounts71 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    class ISO20022.Seev009001.CorporateActionBalanceDetails47 {
        + TtlAmtOutsdng  : Decimal
        + SctyClldAmt  : Decimal
    }
    class ISO20022.Seev009001.CorporateActionChangeType1Code {
        DECI = 
        TERM = 
        REBE = 
        PHDE = 
        NAME = 
        GTPH = 
        GTGP = 
        GPPH = 
        DEPH = 
        CERT = 
        BERE = 
    }
    class ISO20022.Seev009001.CorporateActionChangeTypeFormat5Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.CorporateActionChangeTypeFormat5Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.CorporateActionDate104 {
        + DcmnttnDdln  : ISO20022.Seev009001.DateFormat43Choice
        + EndOfSctiesBlckgPrd  : ISO20022.Seev009001.DateFormat59Choice
        + BrrwrStockLndgDdln  : global::System.Collections.Generic.List~ISO20022.Seev009001.BorrowerLendingDeadline5~
        + StockLndgDdln  : ISO20022.Seev009001.DateFormat43Choice
        + DpstryCoverXprtnDt  : ISO20022.Seev009001.DateFormat43Choice
        + SbcptCostDbtDt  : ISO20022.Seev009001.DateFormat43Choice
        + XpryDt  : ISO20022.Seev009001.DateFormat43Choice
        + RspnDdln  : ISO20022.Seev009001.DateFormat44Choice
        + MktDdln  : ISO20022.Seev009001.DateFormat43Choice
        + PrtctDdln  : ISO20022.Seev009001.DateFormat43Choice
        + CoverXprtnDdln  : ISO20022.Seev009001.DateFormat43Choice
        + EarlyRspnDdln  : ISO20022.Seev009001.DateFormat43Choice
    }
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat59Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.BorrowerLendingDeadline5
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat44Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate104 *-- ISO20022.Seev009001.DateFormat43Choice
    class ISO20022.Seev009001.CorporateActionDate83 {
        + HrgDt  : ISO20022.Seev009001.DateFormat30Choice
        + FilgDt  : ISO20022.Seev009001.DateFormat30Choice
        + LeadPlntffDdln  : ISO20022.Seev009001.DateFormat43Choice
        + MktClmTrckgEndDt  : ISO20022.Seev009001.DateFormat30Choice
        + EarlyThrdPtyDdln  : ISO20022.Seev009001.DateFormat43Choice
        + ThrdPtyDdln  : ISO20022.Seev009001.DateFormat43Choice
        + PmtDt  : ISO20022.Seev009001.DateFormat30Choice
        + LpsdDt  : ISO20022.Seev009001.DateFormat30Choice
        + ElctnToCtrPtyRspnDdln  : ISO20022.Seev009001.DateFormat43Choice
        + ElctnToCtrPtyMktDdln  : ISO20022.Seev009001.DateFormat43Choice
        + GrntedPrtcptnDt  : ISO20022.Seev009001.DateFormat30Choice
        + SpclExDt  : ISO20022.Seev009001.DateFormat30Choice
        + OffclAnncmntPblctnDt  : ISO20022.Seev009001.DateFormat43Choice
        + ExDvddDt  : ISO20022.Seev009001.DateFormat30Choice
        + WhlyUcondlDt  : ISO20022.Seev009001.DateFormat30Choice
        + UcondlDt  : ISO20022.Seev009001.DateFormat30Choice
        + TradgSspdDt  : ISO20022.Seev009001.DateFormat43Choice
        + DdlnForTaxBrkdwnInstr  : ISO20022.Seev009001.DateFormat43Choice
        + DdlnToSplt  : ISO20022.Seev009001.DateFormat43Choice
        + RsltsPblctnDt  : ISO20022.Seev009001.DateFormat43Choice
        + RegnDdln  : ISO20022.Seev009001.DateFormat43Choice
        + RcrdDt  : ISO20022.Seev009001.DateFormat30Choice
        + PrratnDt  : ISO20022.Seev009001.DateFormat30Choice
        + MrgnFxgDt  : ISO20022.Seev009001.DateFormat30Choice
        + MtgDt  : ISO20022.Seev009001.DateFormat43Choice
        + NewMtrtyDt  : ISO20022.Seev009001.DateFormat30Choice
        + LtryDt  : ISO20022.Seev009001.DateFormat30Choice
        + FxgDt  : ISO20022.Seev009001.DateFormat43Choice
        + FrthrDtldAnncmntDt  : ISO20022.Seev009001.DateFormat43Choice
        + EqulstnDt  : ISO20022.Seev009001.DateFormat30Choice
        + FctvDt  : ISO20022.Seev009001.DateFormat30Choice
        + EarlyClsgDt  : ISO20022.Seev009001.DateFormat43Choice
        + CrtApprvlDt  : ISO20022.Seev009001.DateFormat30Choice
        + CertfctnDdln  : ISO20022.Seev009001.DateFormat43Choice
        + AnncmntDt  : ISO20022.Seev009001.DateFormat43Choice
    }
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate83 *-- ISO20022.Seev009001.DateFormat43Choice
    class ISO20022.Seev009001.CorporateActionDate84 {
        + EarlstPmtDt  : ISO20022.Seev009001.DateFormat30Choice
        + FXRateFxgDt  : ISO20022.Seev009001.DateFormat43Choice
        + ValDt  : ISO20022.Seev009001.DateFormat57Choice
        + PmtDt  : ISO20022.Seev009001.DateFormat30Choice
    }
    ISO20022.Seev009001.CorporateActionDate84 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.CorporateActionDate84 *-- ISO20022.Seev009001.DateFormat43Choice
    ISO20022.Seev009001.CorporateActionDate84 *-- ISO20022.Seev009001.DateFormat57Choice
    ISO20022.Seev009001.CorporateActionDate84 *-- ISO20022.Seev009001.DateFormat30Choice
    class ISO20022.Seev009001.CorporateActionEventProcessingType2Code {
        REOR = 
        REDM = 
        GENL = 
        DISN = 
    }
    class ISO20022.Seev009001.CorporateActionEventStage3Code {
        WHOU = 
        UNAC = 
        SUAP = 
        RESC = 
        PWAL = 
        PART = 
        LAPS = 
        FULL = 
        CLDE = 
        APPD = 
    }
    class ISO20022.Seev009001.CorporateActionEventStageFormat13Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.CorporateActionEventStageFormat13Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.CorporateActionEventStatus1 {
        + EvtConfSts  : String
        + EvtCmpltnsSts  : String
    }
    class ISO20022.Seev009001.CorporateActionEventType105Choice {
        + XtndedCorpEvtTp  : String
        + PlainCorpEvtTp  : String
    }
    class ISO20022.Seev009001.CorporateActionEventType106Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : ISO20022.Seev009001.CorporateActionEventType105Choice
    }
    ISO20022.Seev009001.CorporateActionEventType106Choice *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.CorporateActionEventType106Choice *-- ISO20022.Seev009001.CorporateActionEventType105Choice
    class ISO20022.Seev009001.CorporateActionEventType35Code {
        RCLA = 
        TNDP = 
        INFO = 
        ACCU = 
        WRTH = 
        WTRC = 
        EXWA = 
        SUSP = 
        DLST = 
        TEND = 
        TREC = 
        SPLF = 
        DVSE = 
        SOFF = 
        SMAL = 
        SHPR = 
        DVSC = 
        RHTS = 
        SPLR = 
        BIDS = 
        REMK = 
        REDO = 
        BPUT = 
        PRIO = 
        PDEF = 
        PLAC = 
        PINK = 
        PRED = 
        PCAL = 
        PARI = 
        OTHR = 
        ODLT = 
        CERT = 
        NOOF = 
        MRGR = 
        EXTM = 
        LIQU = 
        RHDI = 
        INTR = 
        PPMT = 
        INCR = 
        MCAL = 
        REDM = 
        EXOF = 
        DTCH = 
        DRAW = 
        DRIP = 
        DVOP = 
        DSCL = 
        DETI = 
        DECR = 
        CREV = 
        CONV = 
        CONS = 
        CLSA = 
        COOP = 
        CHAN = 
        DVCA = 
        DRCA = 
        CAPI = 
        CAPG = 
        CAPD = 
        EXRI = 
        BONU = 
        DFLT = 
        BRUP = 
        ATTI = 
        ACTV = 
    }
    class ISO20022.Seev009001.CorporateActionFrequencyType5Code {
        SPRE = 
        SPEC = 
        REGR = 
        REIN = 
        INTE = 
        FINL = 
    }
    class ISO20022.Seev009001.CorporateActionGeneralInformation172 {
        + UndrlygScty  : global::System.Collections.Generic.List~ISO20022.Seev009001.FinancialInstrumentAttributes126~
        + MndtryVlntryEvtTp  : ISO20022.Seev009001.CorporateActionMandatoryVoluntary3Choice
        + SubEvtTp  : String
        + EvtTp  : ISO20022.Seev009001.CorporateActionEventType106Choice
        + EvtPrcgTp  : String
        + OffclCorpActnEvtId  : String
        + CorpActnEvtId  : String
        + AgtCorpActnEvtId  : String
    }
    ISO20022.Seev009001.CorporateActionGeneralInformation172 *-- ISO20022.Seev009001.FinancialInstrumentAttributes126
    ISO20022.Seev009001.CorporateActionGeneralInformation172 *-- ISO20022.Seev009001.CorporateActionMandatoryVoluntary3Choice
    ISO20022.Seev009001.CorporateActionGeneralInformation172 *-- ISO20022.Seev009001.CorporateActionEventType106Choice
    class ISO20022.Seev009001.CorporateActionInformationType1Code {
        CONF = 
    }
    class ISO20022.Seev009001.CorporateActionMandatoryVoluntary1Code {
        VOLU = 
        CHOS = 
        MAND = 
    }
    class ISO20022.Seev009001.CorporateActionMandatoryVoluntary3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.CorporateActionMandatoryVoluntary3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.CorporateActionNarrative2 {
        + AddtlTxt  : String
        + RegnDtls  : String
        + DclrtnDtls  : String
        + TaxtnConds  : String
        + InfToCmplyWth  : String
        + InfConds  : String
    }
    class ISO20022.Seev009001.CorporateActionNarrative58 {
        + EvtPrcgWebSiteAdr  : String
        + URLAdr  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedURLlnformation6~
        + NewCpnyNm  : String
        + Offerr  : global::System.Collections.Generic.List~String~
    }
    ISO20022.Seev009001.CorporateActionNarrative58 *-- ISO20022.Seev009001.UpdatedURLlnformation6
    class ISO20022.Seev009001.CorporateActionNarrative66 {
        + CertfctnBrkdwn  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation21~
        + TaxtnConds  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation21~
        + SctyRstrctn  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation21~
        + InfToCmplyWth  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation21~
        + InfConds  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation21~
        + NrrtvVrsn  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation19~
        + AddtlTxt  : global::System.Collections.Generic.List~ISO20022.Seev009001.UpdatedAdditionalInformation19~
    }
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation21
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation21
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation21
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation21
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation21
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation19
    ISO20022.Seev009001.CorporateActionNarrative66 *-- ISO20022.Seev009001.UpdatedAdditionalInformation19
    class ISO20022.Seev009001.CorporateActionNotification12 {
        + PrcgSts  : ISO20022.Seev009001.CorporateActionProcessingStatus7Choice
        + NtfctnTp  : String
        + NtfctnId  : String
    }
    ISO20022.Seev009001.CorporateActionNotification12 *-- ISO20022.Seev009001.CorporateActionProcessingStatus7Choice
    class ISO20022.Seev009001.CorporateActionNotificationType1Code {
        RMDR = 
        REPL = 
        NEWM = 
    }
    class ISO20022.Seev009001.CorporateActionOption15Code {
        BOBD = 
        PRUN = 
        SLLE = 
        SECU = 
        QINV = 
        OVER = 
        OTHR = 
        OFFR = 
        NOQU = 
        NOAC = 
        MPUT = 
        LAPS = 
        EXER = 
        CTEN = 
        CONY = 
        CONN = 
        CEXC = 
        CASH = 
        CASE = 
        BUYA = 
        BSPL = 
        ABST = 
    }
    class ISO20022.Seev009001.CorporateActionOption235 {
        + AddtlInf  : ISO20022.Seev009001.CorporateActionNarrative66
        + CshMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev009001.CashOption108~
        + SctiesMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev009001.SecuritiesOption114~
        + PrratnRtrMinQtyTrtmnt  : String
        + PrratnFrctn  : Decimal
        + PrratnRndgInd  : String
        + PrratnBlwMinQty  : ISO20022.Seev009001.ProrationBelowMinimumQuantity2Choice
        + TaxCtgy  : global::System.Collections.Generic.List~ISO20022.Seev009001.TaxCategory1~
        + SctiesQty  : ISO20022.Seev009001.SecuritiesOption81
        + PricDtls  : ISO20022.Seev009001.CorporateActionPrice87
        + RateAndAmtDtls  : ISO20022.Seev009001.CorporateActionRate124
        + PrdDtls  : ISO20022.Seev009001.CorporateActionPeriod12
        + DtDtls  : ISO20022.Seev009001.CorporateActionDate104
        + FinInstrmId  : ISO20022.Seev009001.SecurityIdentification19
        + StepUpChrgInd  : String
        + SbcptChrgInd  : String
        + PrtctChrgInd  : String
        + OvrsbcptChrgInd  : String
        + WdrwlAllwdInd  : String
        + CertfctnBrkdwnInd  : String
        + AccptncPrtyLvl  : String
        + DfltOptnInd  : String
        + CcyOptn  : String
        + CertfctnBrkdwnTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.BeneficiaryCertificationType13Choice~
        + OptnAvlbtySts  : ISO20022.Seev009001.OptionAvailabilityStatus3Choice
        + SplmtryOptnFeatrs  : global::System.Collections.Generic.List~String~
        + OptnFeatrs  : global::System.Collections.Generic.List~ISO20022.Seev009001.OptionFeaturesFormat28Choice~
        + OfferTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.OfferTypeFormat14Choice~
        + FrctnDspstn  : ISO20022.Seev009001.FractionDispositionType26Choice
        + OptnTp  : ISO20022.Seev009001.CorporateActionOption37Choice
        + OptnNb  : String
    }
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CorporateActionNarrative66
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CashOption108
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.SecuritiesOption114
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.ProrationBelowMinimumQuantity2Choice
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.TaxCategory1
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.SecuritiesOption81
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CorporateActionPrice87
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CorporateActionRate124
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CorporateActionPeriod12
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CorporateActionDate104
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.SecurityIdentification19
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.BeneficiaryCertificationType13Choice
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.OptionAvailabilityStatus3Choice
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.OptionFeaturesFormat28Choice
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.OfferTypeFormat14Choice
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.FractionDispositionType26Choice
    ISO20022.Seev009001.CorporateActionOption235 *-- ISO20022.Seev009001.CorporateActionOption37Choice
    class ISO20022.Seev009001.CorporateActionOption37Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.CorporateActionOption37Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.CorporateActionPeriod12 {
        + DpstrySspnsnPrdForWdrwl  : ISO20022.Seev009001.Period6Choice
        + AcctSvcrRvcbltyPrd  : ISO20022.Seev009001.Period6Choice
        + PrvlgSspnsnPrd  : ISO20022.Seev009001.Period6Choice
        + RvcbltyPrd  : ISO20022.Seev009001.Period6Choice
        + ActnPrd  : ISO20022.Seev009001.Period6Choice
        + ParllTradgPrd  : ISO20022.Seev009001.Period6Choice
        + PricClctnPrd  : ISO20022.Seev009001.Period6Choice
    }
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod12 *-- ISO20022.Seev009001.Period6Choice
    class ISO20022.Seev009001.CorporateActionPeriod16 {
        + FsclYrPrd  : ISO20022.Seev009001.Period6Choice
        + SpltPrd  : ISO20022.Seev009001.Period6Choice
        + CoDpstriesSspnsnPrd  : ISO20022.Seev009001.Period6Choice
        + BookClsrPrd  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForWdrwlInStrtNm  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForWdrwlInNmneeNm  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForWdrwlAtAgt  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForSgrtn  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForPldg  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForDpst  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForDpstAtAgt  : ISO20022.Seev009001.Period6Choice
        + DpstrySspnsnPrdForBookNtryTrf  : ISO20022.Seev009001.Period6Choice
        + ClmPrd  : ISO20022.Seev009001.Period6Choice
        + CmplsryPurchsPrd  : ISO20022.Seev009001.Period6Choice
        + IntrstPrd  : ISO20022.Seev009001.Period6Choice
        + PricClctnPrd  : ISO20022.Seev009001.Period6Choice
    }
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.CorporateActionPeriod16 *-- ISO20022.Seev009001.Period6Choice
    class ISO20022.Seev009001.CorporateActionPrice82 {
        + GncCshPricRcvdPerPdct  : ISO20022.Seev009001.PriceFormat72Choice
        + GncCshPricPdPerPdct  : ISO20022.Seev009001.PriceFormat73Choice
        + CshValForTax  : ISO20022.Seev009001.PriceFormat46Choice
        + CshInLieuOfShrPric  : ISO20022.Seev009001.PriceFormat74Choice
        + IndctvOrMktPric  : ISO20022.Seev009001.IndicativeOrMarketPrice12Choice
    }
    ISO20022.Seev009001.CorporateActionPrice82 *-- ISO20022.Seev009001.PriceFormat72Choice
    ISO20022.Seev009001.CorporateActionPrice82 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice82 *-- ISO20022.Seev009001.PriceFormat46Choice
    ISO20022.Seev009001.CorporateActionPrice82 *-- ISO20022.Seev009001.PriceFormat74Choice
    ISO20022.Seev009001.CorporateActionPrice82 *-- ISO20022.Seev009001.IndicativeOrMarketPrice12Choice
    class ISO20022.Seev009001.CorporateActionPrice85 {
        + LastBidIncrmtPric  : ISO20022.Seev009001.PriceFormat73Choice
        + FrstBidIncrmtPric  : ISO20022.Seev009001.PriceFormat73Choice
        + MinPric  : ISO20022.Seev009001.PriceFormat73Choice
        + MaxPric  : ISO20022.Seev009001.PriceFormat73Choice
    }
    ISO20022.Seev009001.CorporateActionPrice85 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice85 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice85 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice85 *-- ISO20022.Seev009001.PriceFormat73Choice
    class ISO20022.Seev009001.CorporateActionPrice87 {
        + LastBidIncrmtPric  : ISO20022.Seev009001.PriceFormat73Choice
        + FrstBidIncrmtPric  : ISO20022.Seev009001.PriceFormat73Choice
        + MinPric  : ISO20022.Seev009001.PriceFormat73Choice
        + MaxPric  : ISO20022.Seev009001.PriceFormat73Choice
        + MinMltplCshToInst  : ISO20022.Seev009001.PriceFormat61Choice
        + MinCshToInst  : ISO20022.Seev009001.PriceFormat61Choice
        + MaxCshToInst  : ISO20022.Seev009001.PriceFormat61Choice
        + OverSbcptDpstPric  : ISO20022.Seev009001.PriceFormat74Choice
        + CshInLieuOfShrPric  : ISO20022.Seev009001.PriceFormat74Choice
    }
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat73Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat61Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat61Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat61Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat74Choice
    ISO20022.Seev009001.CorporateActionPrice87 *-- ISO20022.Seev009001.PriceFormat74Choice
    class ISO20022.Seev009001.CorporateActionProcessingStatus5Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : ISO20022.Seev009001.CorporateActionEventStatus1
    }
    ISO20022.Seev009001.CorporateActionProcessingStatus5Choice *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.CorporateActionProcessingStatus5Choice *-- ISO20022.Seev009001.CorporateActionEventStatus1
    class ISO20022.Seev009001.CorporateActionProcessingStatus7Choice {
        + EvtInfSts  : ISO20022.Seev009001.CorporateActionProcessingStatus5Choice
        + ForInfOnly  : String
    }
    ISO20022.Seev009001.CorporateActionProcessingStatus7Choice *-- ISO20022.Seev009001.CorporateActionProcessingStatus5Choice
    class ISO20022.Seev009001.CorporateActionQuantity11 {
        + IncrmtlDnmtn  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + BaseDnmtn  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + NewDnmtnQty  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + NewBrdLotQty  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + MinQtySght  : ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
        + MaxQty  : ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
    }
    ISO20022.Seev009001.CorporateActionQuantity11 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.CorporateActionQuantity11 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.CorporateActionQuantity11 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.CorporateActionQuantity11 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.CorporateActionQuantity11 *-- ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
    ISO20022.Seev009001.CorporateActionQuantity11 *-- ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
    class ISO20022.Seev009001.CorporateActionRate122 {
        + IndxFctr  : ISO20022.Seev009001.RateAndAmountFormat57Choice
        + DclrdRate  : ISO20022.Seev009001.RateAndAmountFormat59Choice
        + RealsdLoss  : ISO20022.Seev009001.RateAndAmountFormat59Choice
        + IntrstShrtfll  : ISO20022.Seev009001.RateAndAmountFormat59Choice
        + RinvstmtDscntRateToMkt  : ISO20022.Seev009001.RateFormat24Choice
        + NxtFctr  : ISO20022.Seev009001.RateFormat12Choice
        + PrvsFctr  : ISO20022.Seev009001.RateFormat12Choice
        + BidIntrvl  : ISO20022.Seev009001.RateAndAmountFormat58Choice
        + Sprd  : ISO20022.Seev009001.RateFormat24Choice
        + RltdIndx  : ISO20022.Seev009001.RateFormat24Choice
        + PctgSght  : ISO20022.Seev009001.RateFormat25Choice
        + IntrstRate  : ISO20022.Seev009001.RateAndAmountFormat57Choice
    }
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateAndAmountFormat59Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateAndAmountFormat59Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateAndAmountFormat59Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateFormat12Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateFormat12Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateAndAmountFormat58Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateFormat25Choice
    ISO20022.Seev009001.CorporateActionRate122 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    class ISO20022.Seev009001.CorporateActionRate124 {
        + BidIntrvl  : ISO20022.Seev009001.RateAndAmountFormat58Choice
        + TaxOnIncm  : ISO20022.Seev009001.RateAndAmountFormat57Choice
        + IssrDclrdXchgRate  : ISO20022.Seev009001.ForeignExchangeTerms38
        + TaxblIncmPerDvddShr  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateTypeAndAmountAndStatus26~
        + ScndLvlTax  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat56Choice~
        + WhldgTaxRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat56Choice~
        + PrratnRate  : ISO20022.Seev009001.RateFormat24Choice
        + MaxAllwdOvrsbcptRate  : ISO20022.Seev009001.RateFormat24Choice
        + GrssIntrstRateUsdForPmt  : global::System.Collections.Generic.List~ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice~
        + NetDstrbtnRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.NetDividendRateFormat38Choice~
        + GrssDstrbtnRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.GrossDividendRateFormat43Choice~
        + AddtlTax  : ISO20022.Seev009001.RateAndAmountFormat57Choice
    }
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateAndAmountFormat58Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.ForeignExchangeTerms38
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus26
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateAndAmountFormat56Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateAndAmountFormat56Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.NetDividendRateFormat38Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.GrossDividendRateFormat43Choice
    ISO20022.Seev009001.CorporateActionRate124 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    class ISO20022.Seev009001.CorporateActionRate129 {
        + EstmtdRateInd  : String
        + ScndLvlTax  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat56Choice~
        + WhldgTaxRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat56Choice~
        + FinTxTaxRate  : ISO20022.Seev009001.RateFormat24Choice
        + TaxCdtRate  : ISO20022.Seev009001.RateFormat26Choice
        + AplblRate  : ISO20022.Seev009001.RateFormat24Choice
        + FsclStmp  : ISO20022.Seev009001.RateFormat24Choice
        + ChrgsFees  : ISO20022.Seev009001.RateAndAmountFormat57Choice
        + TrfrmatnRate  : Decimal
        + NewToOd  : ISO20022.Seev009001.RatioFormat18Choice
        + AddtlQtyForExstgScties  : ISO20022.Seev009001.RatioFormat17Choice
        + AddtlQtyForSbcbdRsltntScties  : ISO20022.Seev009001.RatioFormat17Choice
    }
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateAndAmountFormat56Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateAndAmountFormat56Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateFormat26Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RatioFormat18Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RatioFormat17Choice
    ISO20022.Seev009001.CorporateActionRate129 *-- ISO20022.Seev009001.RatioFormat17Choice
    class ISO20022.Seev009001.CorporateActionSD26 {
        + CertClldAmt  : Decimal
        + CertPrfx  : String
        + CertNb  : String
    }
    class ISO20022.Seev009001.CorporateActionSupplementaryIndicators1 {
        + EscrwToMtrtyInd  : String
        + RghtsTrfblInd  : String
        + RghtsRndUpPrvlgInd  : String
        + RghtsOvrsbcptInd  : String
        + StepUpPrvlgInd  : String
        + SrrndrShrsToAgtInd  : String
        + SlctnDealrFeeInd  : String
        + CondlPmtAplblInd  : String
    }
    class ISO20022.Seev009001.CorporateActionTaxableIncomePerShareCalculated1Code {
        UKWN = 
        TDIN = 
        TDIY = 
    }
    class ISO20022.Seev009001.CreditDebitCode {
        DBIT = 
        CRDT = 
    }
    class ISO20022.Seev009001.DTCBaseDisbursed1Code {
        DISB = 
        BASE = 
    }
    class ISO20022.Seev009001.DTCCSubEventType9Code {
        SPAC = 
        ECNI = 
        UNIT = 
        QN92 = 
        RCLA = 
        CUPR = 
        CUSP = 
        CONV = 
        C305 = 
        M871 = 
        GDRS = 
        SETE = 
        MITE = 
        COTE = 
        SECU = 
        PREQ = 
        CASH = 
        RDTH = 
        NOTI = 
        REGS = 
        CASE = 
        A144 = 
        CTAX = 
        WITO = 
        WITH = 
        ADRS = 
        FTPR = 
        BTST = 
        CILI = 
        TWRI = 
        OPOF = 
        SHPP = 
        MROS = 
        DRPI = 
        POPI = 
        PRNI = 
        SALE = 
        MBCK = 
        SOPT = 
        XFER = 
        STDT = 
        SHEX = 
        UNWD = 
        RMRK = 
        BLOT = 
        PLCL = 
        DRPD = 
        OPTO = 
    }
    class ISO20022.Seev009001.DateAndDateTime2Choice {
        + DtTm  : DateTime
        + Dt  : DateTime
    }
    class ISO20022.Seev009001.DateCode19Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DateCode19Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DateCode20Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DateCode20Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DateCode21Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DateCode21Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DateCode33Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DateCode33Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DateCodeAndTimeFormat3 {
        + Tm  : DateTime
        + DtCd  : ISO20022.Seev009001.DateCode21Choice
    }
    ISO20022.Seev009001.DateCodeAndTimeFormat3 *-- ISO20022.Seev009001.DateCode21Choice
    class ISO20022.Seev009001.DateFormat30Choice {
        + DtCd  : ISO20022.Seev009001.DateCode19Choice
        + Dt  : DateTime
    }
    ISO20022.Seev009001.DateFormat30Choice *-- ISO20022.Seev009001.DateCode19Choice
    class ISO20022.Seev009001.DateFormat43Choice {
        + DtCd  : ISO20022.Seev009001.DateCode19Choice
        + Dt  : ISO20022.Seev009001.DateAndDateTime2Choice
    }
    ISO20022.Seev009001.DateFormat43Choice *-- ISO20022.Seev009001.DateCode19Choice
    ISO20022.Seev009001.DateFormat43Choice *-- ISO20022.Seev009001.DateAndDateTime2Choice
    class ISO20022.Seev009001.DateFormat44Choice {
        + DtCd  : ISO20022.Seev009001.DateCode19Choice
        + DtCdAndTm  : ISO20022.Seev009001.DateCodeAndTimeFormat3
        + Dt  : ISO20022.Seev009001.DateAndDateTime2Choice
    }
    ISO20022.Seev009001.DateFormat44Choice *-- ISO20022.Seev009001.DateCode19Choice
    ISO20022.Seev009001.DateFormat44Choice *-- ISO20022.Seev009001.DateCodeAndTimeFormat3
    ISO20022.Seev009001.DateFormat44Choice *-- ISO20022.Seev009001.DateAndDateTime2Choice
    class ISO20022.Seev009001.DateFormat45Choice {
        + NotSpcfdDt  : String
        + Dt  : ISO20022.Seev009001.DateAndDateTime2Choice
    }
    ISO20022.Seev009001.DateFormat45Choice *-- ISO20022.Seev009001.DateAndDateTime2Choice
    class ISO20022.Seev009001.DateFormat57Choice {
        + DtCd  : ISO20022.Seev009001.DateCode20Choice
        + Dt  : DateTime
    }
    ISO20022.Seev009001.DateFormat57Choice *-- ISO20022.Seev009001.DateCode20Choice
    class ISO20022.Seev009001.DateFormat59Choice {
        + DtCd  : ISO20022.Seev009001.DateCode33Choice
        + Dt  : ISO20022.Seev009001.DateAndDateTime2Choice
    }
    ISO20022.Seev009001.DateFormat59Choice *-- ISO20022.Seev009001.DateCode33Choice
    ISO20022.Seev009001.DateFormat59Choice *-- ISO20022.Seev009001.DateAndDateTime2Choice
    class ISO20022.Seev009001.DateType1Code {
        UKWN = 
    }
    class ISO20022.Seev009001.DateType7Code {
        ONGO = 
    }
    class ISO20022.Seev009001.DateType8Code {
        ONGO = 
        UKWN = 
    }
    class ISO20022.Seev009001.DateType9Code {
        UKWN = 
        NARR = 
        RDDT = 
        RDTE = 
        PAYD = 
        MEET = 
        MKDT = 
        PWAL = 
    }
    class ISO20022.Seev009001.DeemedRateType1Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DeemedRateType1Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DeemedRateType1Code {
        DERY = 
        DEIT = 
        DEFP = 
        DEDI = 
    }
    class ISO20022.Seev009001.DistributionType3Code {
        ROLL = 
        ONGO = 
        INTE = 
        FINL = 
    }
    class ISO20022.Seev009001.DistributionTypeFormat7Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DistributionTypeFormat7Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DividendRateType1Code {
        TXBL = 
    }
    class ISO20022.Seev009001.DividendTypeFormat9Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DividendTypeFormat9Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.DocumentIdentification31 {
        + LkgTp  : ISO20022.Seev009001.ProcessingPosition7Choice
        + Id  : String
    }
    ISO20022.Seev009001.DocumentIdentification31 *-- ISO20022.Seev009001.ProcessingPosition7Choice
    class ISO20022.Seev009001.DutchAuctionType1Code {
        UNMD = 
        MDFD = 
    }
    class ISO20022.Seev009001.DutchAuctionTypeFormat1Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.DutchAuctionTypeFormat1Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.EUCapitalGain2Code {
        UKWN = 
        EUSO = 
        EUSI = 
    }
    class ISO20022.Seev009001.EventCompletenessStatus1Code {
        INCO = 
        COMP = 
    }
    class ISO20022.Seev009001.EventConfirmationStatus1Code {
        UCON = 
        CONF = 
    }
    class ISO20022.Seev009001.ExtendedEventType7Code {
        TMTN = 
        REDW = 
        FPAY = 
        CDRD = 
    }
    class ISO20022.Seev009001.ExtendedOptionFeature2Code {
        NSHR = 
        FCPX = 
        FCPF = 
        FCPU = 
        FCPP = 
        DRPX = 
        DRPF = 
        DRPU = 
        FORX = 
        FORF = 
        FORU = 
    }
    class ISO20022.Seev009001.FinancialInstrumentAttributes126 {
        + CtrctSz  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + MinNmnlQty  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + WarrtParity  : ISO20022.Seev009001.QuantityToQuantityRatio1
        + NxtFctr  : ISO20022.Seev009001.RateFormat12Choice
        + PrvsFctr  : ISO20022.Seev009001.RateFormat12Choice
        + PctgOfDebtClm  : ISO20022.Seev009001.RateFormat24Choice
        + NxtIntrstRate  : ISO20022.Seev009001.RateFormat24Choice
        + IntrstRate  : ISO20022.Seev009001.RateFormat24Choice
        + ConvsDt  : DateTime
        + DtdDt  : DateTime
        + PutblDt  : DateTime
        + NxtCllblDt  : DateTime
        + IsseDt  : DateTime
        + MtrtyDt  : DateTime
        + FltgRateFxgDt  : DateTime
        + XpryDt  : DateTime
        + NxtCpnDt  : DateTime
        + DnmtnCcy  : String
        + OptnStyle  : ISO20022.Seev009001.OptionStyle8Choice
        + ClssfctnTp  : ISO20022.Seev009001.ClassificationType32Choice
        + DayCntBsis  : ISO20022.Seev009001.InterestComputationMethodFormat4Choice
        + PlcOfListg  : ISO20022.Seev009001.MarketIdentification3Choice
        + FinInstrmId  : ISO20022.Seev009001.SecurityIdentification19
    }
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.QuantityToQuantityRatio1
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.RateFormat12Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.RateFormat12Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.OptionStyle8Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.ClassificationType32Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.InterestComputationMethodFormat4Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.MarketIdentification3Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes126 *-- ISO20022.Seev009001.SecurityIdentification19
    class ISO20022.Seev009001.FinancialInstrumentAttributes130 {
        + BabyBdDnmtn  : Decimal
        + IssePric  : ISO20022.Seev009001.PriceFormat74Choice
        + CtrctSz  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + MinMltplQtyToInst  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + MinQtyToInst  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + MinNmnlQty  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
        + NxtIntrstRate  : ISO20022.Seev009001.RateFormat24Choice
        + IntrstRate  : ISO20022.Seev009001.RateFormat24Choice
        + NxtFctr  : ISO20022.Seev009001.RateFormat12Choice
        + PrvsFctr  : ISO20022.Seev009001.RateFormat12Choice
        + ConvsDt  : DateTime
        + DtdDt  : DateTime
        + PutblDt  : DateTime
        + NxtCllblDt  : DateTime
        + IsseDt  : DateTime
        + MtrtyDt  : DateTime
        + FltgRateFxgDt  : DateTime
        + NxtCpnDt  : DateTime
        + DnmtnCcy  : String
        + OptnStyle  : ISO20022.Seev009001.OptionStyle8Choice
        + ClssfctnTp  : ISO20022.Seev009001.ClassificationType32Choice
        + DayCntBsis  : ISO20022.Seev009001.InterestComputationMethodFormat4Choice
        + PlcOfListg  : ISO20022.Seev009001.MarketIdentification3Choice
        + FinInstrmId  : ISO20022.Seev009001.SecurityIdentification19
    }
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.PriceFormat74Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.RateFormat12Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.RateFormat12Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.OptionStyle8Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.ClassificationType32Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.InterestComputationMethodFormat4Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.MarketIdentification3Choice
    ISO20022.Seev009001.FinancialInstrumentAttributes130 *-- ISO20022.Seev009001.SecurityIdentification19
    class ISO20022.Seev009001.FinancialInstrumentQuantity33Choice {
        + DgtlTknUnit  : Decimal
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev009001.FinancialInstrumentQuantity34Choice {
        + DgtlTknUnit  : Decimal
        + Cd  : String
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev009001.FinancialInstrumentQuantity35Choice {
        + DgtlTknUnit  : Decimal
        + Cd  : String
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
        + Unit  : Decimal
    }
    class ISO20022.Seev009001.ForeignExchangeTerms38 {
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    class ISO20022.Seev009001.ForeignExchangeTerms39 {
        + RsltgAmt  : ISO20022.Seev009001.ActiveCurrencyAndAmount
        + XchgRate  : Decimal
        + QtdCcy  : String
        + UnitCcy  : String
    }
    ISO20022.Seev009001.ForeignExchangeTerms39 *-- ISO20022.Seev009001.ActiveCurrencyAndAmount
    class ISO20022.Seev009001.FractionDispositionType12Code {
        RDUP = 
        RDDN = 
    }
    class ISO20022.Seev009001.FractionDispositionType26Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.FractionDispositionType26Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.FractionDispositionType8Code {
        UKWN = 
        RDUP = 
        STAN = 
        RDDN = 
        DIST = 
        CINL = 
        BUYU = 
    }
    class ISO20022.Seev009001.GenericIdentification30 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev009001.GenericIdentification36 {
        + SchmeNm  : String
        + Issr  : String
        + Id  : String
    }
    class ISO20022.Seev009001.GenericIdentification78 {
        + Id  : String
        + Tp  : ISO20022.Seev009001.GenericIdentification30
    }
    ISO20022.Seev009001.GenericIdentification78 *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.GrossDividendRateFormat38Choice {
        + NotSpcfdRate  : String
        + RateTpAndAmtAndRateSts  : ISO20022.Seev009001.RateTypeAndAmountAndStatus57
        + AmtAndRateSts  : ISO20022.Seev009001.AmountAndRateStatus1
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.GrossDividendRateFormat38Choice *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus57
    ISO20022.Seev009001.GrossDividendRateFormat38Choice *-- ISO20022.Seev009001.AmountAndRateStatus1
    ISO20022.Seev009001.GrossDividendRateFormat38Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.GrossDividendRateFormat43Choice {
        + NotSpcfdRate  : String
        + RateTpAndAmtAndRateSts  : ISO20022.Seev009001.RateTypeAndAmountAndStatus55
        + AmtAndRateSts  : ISO20022.Seev009001.AmountAndRateStatus1
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.GrossDividendRateFormat43Choice *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus55
    ISO20022.Seev009001.GrossDividendRateFormat43Choice *-- ISO20022.Seev009001.AmountAndRateStatus1
    ISO20022.Seev009001.GrossDividendRateFormat43Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.GrossDividendRateType6Code {
        CDFI = 
        UNFR = 
        TXFR = 
        TXDF = 
        TXBL = 
        SOIC = 
        STCG = 
        REES = 
        LTCG = 
        INTR = 
        INCO = 
        FLFR = 
        CAPO = 
    }
    class ISO20022.Seev009001.GrossDividendRateType7Code {
        UNFR = 
        TXFR = 
        TXDF = 
        TXBL = 
        SOIC = 
        STCG = 
        REES = 
        PAPU = 
        LTCG = 
        INTR = 
        INCO = 
        FLFR = 
        FUPU = 
        CDFI = 
        CAPO = 
    }
    class ISO20022.Seev009001.IdentificationSource3Choice {
        + Prtry  : String
        + Cd  : String
    }
    class ISO20022.Seev009001.IndicativeOrMarketPrice12Choice {
        + MktPric  : ISO20022.Seev009001.PriceFormat74Choice
        + IndctvPric  : ISO20022.Seev009001.PriceFormat74Choice
    }
    ISO20022.Seev009001.IndicativeOrMarketPrice12Choice *-- ISO20022.Seev009001.PriceFormat74Choice
    ISO20022.Seev009001.IndicativeOrMarketPrice12Choice *-- ISO20022.Seev009001.PriceFormat74Choice
    class ISO20022.Seev009001.InformationTypeFormat4Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.InformationTypeFormat4Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.InterestComputationMethod2Code {
        NARR = 
        A014 = 
        A013 = 
        A012 = 
        A011 = 
        A010 = 
        A009 = 
        A008 = 
        A007 = 
        A006 = 
        A005 = 
        A004 = 
        A003 = 
        A002 = 
        A001 = 
    }
    class ISO20022.Seev009001.InterestComputationMethodFormat4Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.InterestComputationMethodFormat4Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice {
        + NotSpcfdRate  : String
        + RateTpAndAmtAndRateSts  : ISO20022.Seev009001.RateTypeAndAmountAndStatus24
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus24
    ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.IntermediateSecuritiesDistributionTypeFormat15Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.IntermediateSecuritiesDistributionTypeFormat15Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.IntermediateSecurityDistributionType5Code {
        MRGR = 
        EXOF = 
        BONU = 
        SPLF = 
        SOFF = 
        LIQU = 
        INTR = 
        DVSE = 
        DVSC = 
        PRIO = 
        EXRI = 
        DVOP = 
        DVCA = 
        DRIP = 
        BIDS = 
    }
    class ISO20022.Seev009001.LotteryType1Code {
        SUPP = 
        ORIG = 
    }
    class ISO20022.Seev009001.LotteryTypeFormat4Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.LotteryTypeFormat4Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.MarketIdentification3Choice {
        + Desc  : String
        + MktIdrCd  : String
    }
    class ISO20022.Seev009001.NameAndAddress5 {
        + Adr  : ISO20022.Seev009001.PostalAddress1
        + Nm  : String
    }
    ISO20022.Seev009001.NameAndAddress5 *-- ISO20022.Seev009001.PostalAddress1
    class ISO20022.Seev009001.NamePrefix1Code {
        MADM = 
        MISS = 
        MIST = 
        DOCT = 
    }
    class ISO20022.Seev009001.NetDividendRateFormat38Choice {
        + NotSpcfdRate  : String
        + RateTpAndAmtAndRateSts  : ISO20022.Seev009001.RateTypeAndAmountAndStatus56
        + AmtAndRateSts  : ISO20022.Seev009001.AmountAndRateStatus1
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.NetDividendRateFormat38Choice *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus56
    ISO20022.Seev009001.NetDividendRateFormat38Choice *-- ISO20022.Seev009001.AmountAndRateStatus1
    ISO20022.Seev009001.NetDividendRateFormat38Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.NetDividendRateFormat39Choice {
        + NotSpcfdRate  : String
        + RateTpAndAmtAndRateSts  : ISO20022.Seev009001.RateTypeAndAmountAndStatus58
        + AmtAndRateSts  : ISO20022.Seev009001.AmountAndRateStatus1
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.NetDividendRateFormat39Choice *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus58
    ISO20022.Seev009001.NetDividendRateFormat39Choice *-- ISO20022.Seev009001.AmountAndRateStatus1
    ISO20022.Seev009001.NetDividendRateFormat39Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.NetDividendRateType6Code {
        UNFR = 
        TXFR = 
        TXDF = 
        TXBL = 
        SOIC = 
        REES = 
        INTR = 
        INCO = 
        FLFR = 
        CDFI = 
        CAPO = 
    }
    class ISO20022.Seev009001.NetDividendRateType7Code {
        REES = 
        PAPU = 
        UNFR = 
        TXFR = 
        TXDF = 
        TXBL = 
        SOIC = 
        INTR = 
        INCO = 
        FLFR = 
        FUPU = 
        CDFI = 
        CAPO = 
    }
    class ISO20022.Seev009001.NewSecuritiesIssuanceType5Code {
        REFU = 
        NREF = 
        UKWN = 
        NDEF = 
        NEIS = 
        EXIS = 
        DEFE = 
    }
    class ISO20022.Seev009001.NonEligibleProceedsIndicator2Code {
        NELS = 
        ONEL = 
        ACLI = 
        NELC = 
    }
    class ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.OfferType5Code {
        ACPR = 
        SQUE = 
        ERUN = 
        PART = 
        FCFS = 
        FINL = 
        NDIS = 
        DISS = 
    }
    class ISO20022.Seev009001.OfferTypeFormat14Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.OfferTypeFormat14Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.OptionAvailabilityStatus1Code {
        CANC = 
        INTV = 
    }
    class ISO20022.Seev009001.OptionAvailabilityStatus3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.OptionAvailabilityStatus3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.OptionFeatures13Code {
        RNET = 
        RGRS = 
        SHAR = 
        QCAS = 
        VVPR = 
        PROR = 
        PINS = 
        CAOS = 
        OPLF = 
        NOSE = 
        MAXS = 
        MAXC = 
        COND = 
        BOIS = 
        ASVO = 
    }
    class ISO20022.Seev009001.OptionFeaturesFormat28Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.OptionFeaturesFormat28Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.OptionStyle2Code {
        EURO = 
        AMER = 
    }
    class ISO20022.Seev009001.OptionStyle8Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.OptionStyle8Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.OriginalAndCurrentQuantities1 {
        + AmtsdVal  : Decimal
        + FaceAmt  : Decimal
    }
    class ISO20022.Seev009001.OtherIdentification1 {
        + Tp  : ISO20022.Seev009001.IdentificationSource3Choice
        + Sfx  : String
        + Id  : String
    }
    ISO20022.Seev009001.OtherIdentification1 *-- ISO20022.Seev009001.IdentificationSource3Choice
    class ISO20022.Seev009001.Pagination1 {
        + LastPgInd  : String
        + PgNb  : String
    }
    class ISO20022.Seev009001.PartyIdentification127Choice {
        + PrtryId  : ISO20022.Seev009001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev009001.PartyIdentification127Choice *-- ISO20022.Seev009001.GenericIdentification36
    class ISO20022.Seev009001.PartyIdentification129Choice {
        + LEI  : String
        + NmAndAdr  : ISO20022.Seev009001.NameAndAddress5
        + PrtryId  : ISO20022.Seev009001.GenericIdentification36
        + AnyBIC  : String
    }
    ISO20022.Seev009001.PartyIdentification129Choice *-- ISO20022.Seev009001.NameAndAddress5
    ISO20022.Seev009001.PartyIdentification129Choice *-- ISO20022.Seev009001.GenericIdentification36
    class ISO20022.Seev009001.PartyIdentification289 {
        + CtctPrsnAdr  : ISO20022.Seev009001.PostalAddress1
        + CtctPrsn  : ISO20022.Seev009001.ContactIdentification1
        + PtyId  : ISO20022.Seev009001.PartyIdentification129Choice
    }
    ISO20022.Seev009001.PartyIdentification289 *-- ISO20022.Seev009001.PostalAddress1
    ISO20022.Seev009001.PartyIdentification289 *-- ISO20022.Seev009001.ContactIdentification1
    ISO20022.Seev009001.PartyIdentification289 *-- ISO20022.Seev009001.PartyIdentification129Choice
    class ISO20022.Seev009001.PercentagePrice2 {
        + PricVal  : Decimal
        + PctgPricTp  : String
    }
    class ISO20022.Seev009001.Period11 {
        + EndDt  : ISO20022.Seev009001.DateFormat45Choice
        + StartDt  : ISO20022.Seev009001.DateFormat45Choice
    }
    ISO20022.Seev009001.Period11 *-- ISO20022.Seev009001.DateFormat45Choice
    ISO20022.Seev009001.Period11 *-- ISO20022.Seev009001.DateFormat45Choice
    class ISO20022.Seev009001.Period6Choice {
        + PrdCd  : String
        + Prd  : ISO20022.Seev009001.Period11
    }
    ISO20022.Seev009001.Period6Choice *-- ISO20022.Seev009001.Period11
    class ISO20022.Seev009001.PostalAddress1 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCd  : String
        + BldgNb  : String
        + StrtNm  : String
        + AdrLine  : global::System.Collections.Generic.List~String~
        + AdrTp  : String
    }
    class ISO20022.Seev009001.PriceCalculationMethod1Code {
        AVCL = 
        NAVA = 
        MIMP = 
        NAVF = 
        VWAP = 
    }
    class ISO20022.Seev009001.PriceCalculationMethod2Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.PriceCalculationMethod2Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.PriceDetails39 {
        + RedPric  : ISO20022.Seev009001.PriceFormat74Choice
        + CshInLieuOfShrPric  : ISO20022.Seev009001.PriceFormat74Choice
        + GncCshPricRcvdPerPdct  : ISO20022.Seev009001.PriceFormat72Choice
        + GncCshPricPdPerPdct  : ISO20022.Seev009001.PriceFormat73Choice
    }
    ISO20022.Seev009001.PriceDetails39 *-- ISO20022.Seev009001.PriceFormat74Choice
    ISO20022.Seev009001.PriceDetails39 *-- ISO20022.Seev009001.PriceFormat74Choice
    ISO20022.Seev009001.PriceDetails39 *-- ISO20022.Seev009001.PriceFormat72Choice
    ISO20022.Seev009001.PriceDetails39 *-- ISO20022.Seev009001.PriceFormat73Choice
    class ISO20022.Seev009001.PriceFormat46Choice {
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev009001.AmountPrice2
    }
    ISO20022.Seev009001.PriceFormat46Choice *-- ISO20022.Seev009001.AmountPrice2
    class ISO20022.Seev009001.PriceFormat61Choice {
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev009001.AmountPrice6
    }
    ISO20022.Seev009001.PriceFormat61Choice *-- ISO20022.Seev009001.AmountPrice6
    class ISO20022.Seev009001.PriceFormat72Choice {
        + IndxPts  : Decimal
        + AmtPricPerAmt  : ISO20022.Seev009001.AmountPricePerAmount2
        + AmtPricPerFinInstrmQty  : ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev009001.AmountPrice3
        + PctgPric  : ISO20022.Seev009001.PercentagePrice2
    }
    ISO20022.Seev009001.PriceFormat72Choice *-- ISO20022.Seev009001.AmountPricePerAmount2
    ISO20022.Seev009001.PriceFormat72Choice *-- ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10
    ISO20022.Seev009001.PriceFormat72Choice *-- ISO20022.Seev009001.AmountPrice3
    ISO20022.Seev009001.PriceFormat72Choice *-- ISO20022.Seev009001.PercentagePrice2
    class ISO20022.Seev009001.PriceFormat73Choice {
        + IndxPts  : Decimal
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev009001.AmountPrice3
        + PctgPric  : ISO20022.Seev009001.PercentagePrice2
    }
    ISO20022.Seev009001.PriceFormat73Choice *-- ISO20022.Seev009001.AmountPrice3
    ISO20022.Seev009001.PriceFormat73Choice *-- ISO20022.Seev009001.PercentagePrice2
    class ISO20022.Seev009001.PriceFormat74Choice {
        + NotSpcfdPric  : String
        + AmtPric  : ISO20022.Seev009001.AmountPrice3
        + PctgPric  : ISO20022.Seev009001.PercentagePrice2
    }
    ISO20022.Seev009001.PriceFormat74Choice *-- ISO20022.Seev009001.AmountPrice3
    ISO20022.Seev009001.PriceFormat74Choice *-- ISO20022.Seev009001.PercentagePrice2
    class ISO20022.Seev009001.PriceRateType3Code {
        YIEL = 
        PRCT = 
        PREM = 
        DISC = 
    }
    class ISO20022.Seev009001.PriceValueType10Code {
        UKWN = 
    }
    class ISO20022.Seev009001.PriceValueType8Code {
        NILP = 
        UKWN = 
        UNSP = 
        TBSP = 
    }
    class ISO20022.Seev009001.ProcessingPosition3Code {
        INFO = 
        BEFO = 
        WITH = 
        AFTE = 
    }
    class ISO20022.Seev009001.ProcessingPosition7Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.ProcessingPosition7Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.ProrationBelowMinimumQuantity1Code {
        UKWN = 
        REJT = 
        MILT = 
        MIEX = 
        FULL = 
    }
    class ISO20022.Seev009001.ProrationBelowMinimumQuantity2Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.ProrationBelowMinimumQuantity2Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.ProrationReturnQuantityTreatment1Code {
        REJT = 
        ADJT = 
        ACPT = 
    }
    class ISO20022.Seev009001.Quantity4Code {
        ANYA = 
        UKWN = 
    }
    class ISO20022.Seev009001.Quantity51Choice {
        + OrgnlAndCurFace  : ISO20022.Seev009001.OriginalAndCurrentQuantities1
        + Qty  : ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    }
    ISO20022.Seev009001.Quantity51Choice *-- ISO20022.Seev009001.OriginalAndCurrentQuantities1
    ISO20022.Seev009001.Quantity51Choice *-- ISO20022.Seev009001.FinancialInstrumentQuantity33Choice
    class ISO20022.Seev009001.Quantity5Code {
        UKWN = 
    }
    class ISO20022.Seev009001.QuantityToQuantityRatio1 {
        + Qty2  : Decimal
        + Qty1  : Decimal
    }
    class ISO20022.Seev009001.Rate44 {
        + PrncpleRate  : ISO20022.Seev009001.RateFormat24Choice
        + DmdRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat61Choice~
        + EqulstnRate  : ISO20022.Seev009001.RateAndAmountFormat42Choice
        + TaxRclmRate  : ISO20022.Seev009001.RateFormat24Choice
        + TaxOnPrfts  : ISO20022.Seev009001.RateFormat24Choice
        + TaxOnIncm  : ISO20022.Seev009001.RateAndAmountFormat57Choice
        + TaxCdtRate  : ISO20022.Seev009001.RateFormat26Choice
        + SlctnFeeRate  : ISO20022.Seev009001.SolicitationFeeRateFormat11Choice
        + AplblRate  : ISO20022.Seev009001.RateFormat24Choice
        + NetDstrbtnRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.NetDividendRateFormat39Choice~
        + ThrdPtyIncntivRate  : ISO20022.Seev009001.RateFormat26Choice
        + FsclStmp  : ISO20022.Seev009001.RateFormat24Choice
        + EarlySlctnFeeRate  : ISO20022.Seev009001.SolicitationFeeRateFormat11Choice
        + ChrgsFees  : ISO20022.Seev009001.RateAndAmountFormat57Choice
        + ScndLvlTax  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat56Choice~
        + WhldgTaxRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.RateAndAmountFormat56Choice~
        + GrssIntrstRateUsdForPmt  : global::System.Collections.Generic.List~ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice~
        + GrssDstrbtnRate  : global::System.Collections.Generic.List~ISO20022.Seev009001.GrossDividendRateFormat38Choice~
        + AddtlTax  : ISO20022.Seev009001.RateAndAmountFormat57Choice
    }
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat61Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat42Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat26Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.SolicitationFeeRateFormat11Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.NetDividendRateFormat39Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat26Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateFormat24Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.SolicitationFeeRateFormat11Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat56Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat56Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.GrossDividendRateFormat38Choice
    ISO20022.Seev009001.Rate44 *-- ISO20022.Seev009001.RateAndAmountFormat57Choice
    class ISO20022.Seev009001.RateAndAmountFormat42Choice {
        + NotSpcfdRate  : String
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    }
    ISO20022.Seev009001.RateAndAmountFormat42Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateAndAmountFormat56Choice {
        + RateTpAndRate  : ISO20022.Seev009001.RateTypeAndPercentageRate12
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + NotSpcfdRate  : String
        + Rate  : Decimal
    }
    ISO20022.Seev009001.RateAndAmountFormat56Choice *-- ISO20022.Seev009001.RateTypeAndPercentageRate12
    ISO20022.Seev009001.RateAndAmountFormat56Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateAndAmountFormat57Choice {
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + NotSpcfdRate  : String
        + Rate  : Decimal
    }
    ISO20022.Seev009001.RateAndAmountFormat57Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateAndAmountFormat58Choice {
        + IndxPts  : Decimal
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + NotSpcfdRate  : String
        + Rate  : Decimal
    }
    ISO20022.Seev009001.RateAndAmountFormat58Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateAndAmountFormat59Choice {
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Seev009001.RateAndAmountFormat59Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateAndAmountFormat61Choice {
        + RateTpAndRate  : ISO20022.Seev009001.RateTypeAndPercentageRate14
        + RateTpAndAmtAndRateSts  : ISO20022.Seev009001.RateTypeAndAmountAndStatus37
        + NotSpcfdRate  : String
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Seev009001.RateAndAmountFormat61Choice *-- ISO20022.Seev009001.RateTypeAndPercentageRate14
    ISO20022.Seev009001.RateAndAmountFormat61Choice *-- ISO20022.Seev009001.RateTypeAndAmountAndStatus37
    ISO20022.Seev009001.RateAndAmountFormat61Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateFormat12Choice {
        + NotSpcfdRate  : String
        + Rate  : Decimal
    }
    class ISO20022.Seev009001.RateFormat24Choice {
        + NotSpcfdRate  : String
        + Rate  : Decimal
    }
    class ISO20022.Seev009001.RateFormat25Choice {
        + NotSpcfdRate  : String
        + Rate  : Decimal
    }
    class ISO20022.Seev009001.RateFormat26Choice {
        + NotSpcfdRate  : String
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + Rate  : Decimal
    }
    ISO20022.Seev009001.RateFormat26Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    class ISO20022.Seev009001.RateStatus1Code {
        INDI = 
        ACTU = 
    }
    class ISO20022.Seev009001.RateStatus3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateStatus3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType10Code {
        UKWN = 
        ANYA = 
    }
    class ISO20022.Seev009001.RateType13Code {
        NILP = 
        UKWN = 
    }
    class ISO20022.Seev009001.RateType33Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType33Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType36Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType36Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType42Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType42Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType5Code {
        UKWN = 
    }
    class ISO20022.Seev009001.RateType76Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType76Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType77Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType77Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType78Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType78Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType79Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RateType79Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RateType7Code {
        USCD = 
        SCHD = 
    }
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus24 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.RateType33Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus24 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus24 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus24 *-- ISO20022.Seev009001.RateType33Choice
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus26 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.RateType36Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus26 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus26 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus26 *-- ISO20022.Seev009001.RateType36Choice
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus37 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.DeemedRateType1Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus37 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus37 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus37 *-- ISO20022.Seev009001.DeemedRateType1Choice
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus55 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.RateType76Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus55 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus55 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus55 *-- ISO20022.Seev009001.RateType76Choice
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus56 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.RateType77Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus56 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus56 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus56 *-- ISO20022.Seev009001.RateType77Choice
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus57 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.RateType78Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus57 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus57 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus57 *-- ISO20022.Seev009001.RateType78Choice
    class ISO20022.Seev009001.RateTypeAndAmountAndStatus58 {
        + RateSts  : ISO20022.Seev009001.RateStatus3Choice
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + RateTp  : ISO20022.Seev009001.RateType79Choice
    }
    ISO20022.Seev009001.RateTypeAndAmountAndStatus58 *-- ISO20022.Seev009001.RateStatus3Choice
    ISO20022.Seev009001.RateTypeAndAmountAndStatus58 *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.RateTypeAndAmountAndStatus58 *-- ISO20022.Seev009001.RateType79Choice
    class ISO20022.Seev009001.RateTypeAndPercentageRate12 {
        + Rate  : Decimal
        + RateTp  : ISO20022.Seev009001.RateType42Choice
    }
    ISO20022.Seev009001.RateTypeAndPercentageRate12 *-- ISO20022.Seev009001.RateType42Choice
    class ISO20022.Seev009001.RateTypeAndPercentageRate14 {
        + Rate  : Decimal
        + RateTp  : ISO20022.Seev009001.DeemedRateType1Choice
    }
    ISO20022.Seev009001.RateTypeAndPercentageRate14 *-- ISO20022.Seev009001.DeemedRateType1Choice
    class ISO20022.Seev009001.RateValueType7Code {
        UKWN = 
    }
    class ISO20022.Seev009001.RatioFormat17Choice {
        + AmtToAmt  : ISO20022.Seev009001.AmountToAmountRatio2
        + NotSpcfdRate  : String
        + QtyToQty  : ISO20022.Seev009001.QuantityToQuantityRatio1
    }
    ISO20022.Seev009001.RatioFormat17Choice *-- ISO20022.Seev009001.AmountToAmountRatio2
    ISO20022.Seev009001.RatioFormat17Choice *-- ISO20022.Seev009001.QuantityToQuantityRatio1
    class ISO20022.Seev009001.RatioFormat18Choice {
        + QtyToAmt  : ISO20022.Seev009001.AmountAndQuantityRatio4
        + AmtToQty  : ISO20022.Seev009001.AmountAndQuantityRatio4
        + AmtToAmt  : ISO20022.Seev009001.AmountToAmountRatio2
        + NotSpcfdRate  : String
        + QtyToQty  : ISO20022.Seev009001.QuantityToQuantityRatio1
    }
    ISO20022.Seev009001.RatioFormat18Choice *-- ISO20022.Seev009001.AmountAndQuantityRatio4
    ISO20022.Seev009001.RatioFormat18Choice *-- ISO20022.Seev009001.AmountAndQuantityRatio4
    ISO20022.Seev009001.RatioFormat18Choice *-- ISO20022.Seev009001.AmountToAmountRatio2
    ISO20022.Seev009001.RatioFormat18Choice *-- ISO20022.Seev009001.QuantityToQuantityRatio1
    class ISO20022.Seev009001.RedemptionAnnouncementNoticeType1Code {
        UNVL = 
        DEPT = 
    }
    class ISO20022.Seev009001.ReinvestmentIncomeClassification2Code {
        STCG = 
        ROCA = 
        PRPL = 
        LTCG = 
        INTR = 
        CDPS = 
        DVCA = 
        CAPG = 
    }
    class ISO20022.Seev009001.RenounceableEntitlementStatusTypeFormat3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.RenounceableEntitlementStatusTypeFormat3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.RenounceableStatus1Code {
        RENO = 
        NREN = 
    }
    class ISO20022.Seev009001.SafekeepingPlace1Code {
        SHHE = 
        NCSD = 
        ICSD = 
        CUST = 
    }
    class ISO20022.Seev009001.SafekeepingPlace3Code {
        SHHE = 
    }
    class ISO20022.Seev009001.SafekeepingPlaceFormat41Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification78
        + TpAndId  : ISO20022.Seev009001.SafekeepingPlaceTypeAndIdentification1
        + DgtlLdgrId  : String
        + Ctry  : String
        + Id  : ISO20022.Seev009001.SafekeepingPlaceTypeAndText8
    }
    ISO20022.Seev009001.SafekeepingPlaceFormat41Choice *-- ISO20022.Seev009001.GenericIdentification78
    ISO20022.Seev009001.SafekeepingPlaceFormat41Choice *-- ISO20022.Seev009001.SafekeepingPlaceTypeAndIdentification1
    ISO20022.Seev009001.SafekeepingPlaceFormat41Choice *-- ISO20022.Seev009001.SafekeepingPlaceTypeAndText8
    class ISO20022.Seev009001.SafekeepingPlaceTypeAndIdentification1 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev009001.SafekeepingPlaceTypeAndText8 {
        + Id  : String
        + SfkpgPlcTp  : String
    }
    class ISO20022.Seev009001.SecuritiesOption114 {
        + RinvstmtIncmClssfctn  : String
        + ChrgInd  : String
        + RndgFctr  : Decimal
        + EstmtdPricInd  : String
        + PricBsis  : String
        + PricDtls  : ISO20022.Seev009001.CorporateActionPrice82
        + RateDtls  : ISO20022.Seev009001.CorporateActionRate129
        + DtDtls  : ISO20022.Seev009001.SecurityDate20
        + TradgPrd  : ISO20022.Seev009001.Period6Choice
        + CcyOptn  : String
        + FrctnDspstn  : ISO20022.Seev009001.FractionDispositionType26Choice
        + CtryOfIncmSrc  : String
        + SfkpgPlc  : ISO20022.Seev009001.SafekeepingPlaceFormat41Choice
        + EntitldQty  : ISO20022.Seev009001.Quantity51Choice
        + XmptnTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.GenericIdentification30~
        + OthrIncmTp  : global::System.Collections.Generic.List~ISO20022.Seev009001.GenericIdentification30~
        + IncmTp  : ISO20022.Seev009001.GenericIdentification30
        + NewSctiesIssncInd  : String
        + NonElgblPrcdsInd  : ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice
        + TempFinInstrmInd  : ISO20022.Seev009001.TemporaryFinancialInstrumentIndicator3Choice
        + CdtDbtInd  : String
        + SctyDtls  : ISO20022.Seev009001.FinancialInstrumentAttributes130
    }
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.CorporateActionPrice82
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.CorporateActionRate129
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.SecurityDate20
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.Period6Choice
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.FractionDispositionType26Choice
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.SafekeepingPlaceFormat41Choice
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.Quantity51Choice
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.GenericIdentification30
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.TemporaryFinancialInstrumentIndicator3Choice
    ISO20022.Seev009001.SecuritiesOption114 *-- ISO20022.Seev009001.FinancialInstrumentAttributes130
    class ISO20022.Seev009001.SecuritiesOption81 {
        + BckEndOddLotQty  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + FrntEndOddLotQty  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + NewDnmtnQty  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + NewBrdLotQty  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + MinMltplQtyToInst  : ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
        + MinQtyToInst  : ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
        + MaxQtyToInst  : ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
    }
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity35Choice
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
    ISO20022.Seev009001.SecuritiesOption81 *-- ISO20022.Seev009001.FinancialInstrumentQuantity34Choice
    class ISO20022.Seev009001.SecurityDate20 {
        + LastTradgDt  : ISO20022.Seev009001.DateFormat30Choice
        + PrpssDt  : ISO20022.Seev009001.DateFormat30Choice
        + EarlstPmtDt  : ISO20022.Seev009001.DateFormat30Choice
        + DvddRnkgDt  : ISO20022.Seev009001.DateFormat30Choice
        + AvlblDt  : ISO20022.Seev009001.DateFormat30Choice
        + PmtDt  : ISO20022.Seev009001.DateFormat30Choice
    }
    ISO20022.Seev009001.SecurityDate20 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.SecurityDate20 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.SecurityDate20 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.SecurityDate20 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.SecurityDate20 *-- ISO20022.Seev009001.DateFormat30Choice
    ISO20022.Seev009001.SecurityDate20 *-- ISO20022.Seev009001.DateFormat30Choice
    class ISO20022.Seev009001.SecurityIdentification19 {
        + Desc  : String
        + OthrId  : global::System.Collections.Generic.List~ISO20022.Seev009001.OtherIdentification1~
        + ISIN  : String
    }
    ISO20022.Seev009001.SecurityIdentification19 *-- ISO20022.Seev009001.OtherIdentification1
    class ISO20022.Seev009001.SolicitationFeeRateFormat11Choice {
        + NotSpcfdRate  : String
        + Amt  : ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
        + AmtToQty  : ISO20022.Seev009001.AmountAndQuantityRatio4
        + Rate  : Decimal
    }
    ISO20022.Seev009001.SolicitationFeeRateFormat11Choice *-- ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount
    ISO20022.Seev009001.SolicitationFeeRateFormat11Choice *-- ISO20022.Seev009001.AmountAndQuantityRatio4
    class ISO20022.Seev009001.TaxCategory1 {
        + Ctry  : String
        + Desc  : String
        + Id  : String
    }
    class ISO20022.Seev009001.TaxableIncomePerShareCalculatedFormat3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + Cd  : String
    }
    ISO20022.Seev009001.TaxableIncomePerShareCalculatedFormat3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.TemporaryFinancialInstrumentIndicator3Choice {
        + Prtry  : ISO20022.Seev009001.GenericIdentification30
        + TempInd  : String
    }
    ISO20022.Seev009001.TemporaryFinancialInstrumentIndicator3Choice *-- ISO20022.Seev009001.GenericIdentification30
    class ISO20022.Seev009001.UpdatedAdditionalInformation19 {
        + AddtlInf  : String
        + Lang  : String
    }
    class ISO20022.Seev009001.UpdatedAdditionalInformation21 {
        + AddtlInf  : global::System.Collections.Generic.List~String~
        + Lang  : String
    }
    class ISO20022.Seev009001.UpdatedURLlnformation6 {
        + URLAdr  : String
        + Lang  : String
    }
    class ISO20022.Seev009001.WithholdingTaxRateType1Code {
        NRAT = 
        FTCA = 
        BWIT = 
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

## Value ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Value ISO20022.Seev009001.ActiveCurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Enum ISO20022.Seev009001.AdditionalBusinessProcess9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INCP|Int32||XmlEnum("""INCP""")||
||REAC|Int32||XmlEnum("""REAC""")||
||PPRE|Int32||XmlEnum("""PPRE""")||
||FPRE|Int32||XmlEnum("""FPRE""")||
||PPUT|Int32||XmlEnum("""PPUT""")||
||CONS|Int32||XmlEnum("""CONS""")||
||SCHM|Int32||XmlEnum("""SCHM""")||
||NPLE|Int32||XmlEnum("""NPLE""")||
||NAMC|Int32||XmlEnum("""NAMC""")||
||CNTR|Int32||XmlEnum("""CNTR""")||
||ATXF|Int32||XmlEnum("""ATXF""")||
||ACLA|Int32||XmlEnum("""ACLA""")||

---

## Value ISO20022.Seev009001.AdditionalBusinessProcessFormat17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.AddressType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DLVY|Int32||XmlEnum("""DLVY""")||
||MLTO|Int32||XmlEnum("""MLTO""")||
||BIZZ|Int32||XmlEnum("""BIZZ""")||
||HOME|Int32||XmlEnum("""HOME""")||
||PBOX|Int32||XmlEnum("""PBOX""")||
||ADDR|Int32||XmlEnum("""ADDR""")||

---

## Entity ISO20022.Seev009001.AgentCANotificationAdviceV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AddtlInf|ISO20022.Seev009001.CorporateActionNarrative2||XmlElement()||
|#|CorpActnOptnDtls|global::System.Collections.Generic.List<ISO20022.Seev009001.CorporateActionOption235>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev009001.CorporateAction83||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev009001.CorporateActionGeneralInformation172||XmlElement()||
|#|AgtInf|global::System.Collections.Generic.List<ISO20022.Seev009001.CorporateActionAgent2>||XmlElement()||
|#|PrvsNtfctnId|ISO20022.Seev009001.DocumentIdentification31||XmlElement()||
|#|NtfctnGnlInf|ISO20022.Seev009001.CorporateActionNotification12||XmlElement()||
|#|Pgntn|ISO20022.Seev009001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validList("""CorpActnOptnDtls""",CorpActnOptnDtls),validElement(CorpActnOptnDtls),validElement(CorpActnDtls),validElement(CorpActnGnlInf),validRequired("""AgtInf""",AgtInf),validList("""AgtInf""",AgtInf),validElement(AgtInf),validElement(PrvsNtfctnId),validElement(NtfctnGnlInf),validElement(Pgntn))|

---

## Value ISO20022.Seev009001.AmountAndQuantityRatio4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty|Decimal||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Seev009001.AmountAndRateStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|String||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt))|

---

## Value ISO20022.Seev009001.AmountPrice2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricVal))|

---

## Value ISO20022.Seev009001.AmountPrice3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricVal))|

---

## Value ISO20022.Seev009001.AmountPrice6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricVal))|

---

## Value ISO20022.Seev009001.AmountPricePerAmount2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|PricVal|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(PricVal))|

---

## Value ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FinInstrmQty|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|PricVal|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FinInstrmQty),validElement(PricVal))|

---

## Enum ISO20022.Seev009001.AmountPriceType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PREM|Int32||XmlEnum("""PREM""")||
||PLOT|Int32||XmlEnum("""PLOT""")||
||DISC|Int32||XmlEnum("""DISC""")||
||ACTU|Int32||XmlEnum("""ACTU""")||

---

## Enum ISO20022.Seev009001.AmountPriceType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACTU|Int32||XmlEnum("""ACTU""")||

---

## Enum ISO20022.Seev009001.AmountPriceType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PLOT|Int32||XmlEnum("""PLOT""")||
||ACTU|Int32||XmlEnum("""ACTU""")||

---

## Value ISO20022.Seev009001.AmountToAmountRatio2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt2|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Amt1|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt2),validElement(Amt1))|

---

## Value ISO20022.Seev009001.BeneficiaryCertificationType13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.BeneficiaryCertificationType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DIOR|Int32||XmlEnum("""DIOR""")||
||PAPW|Int32||XmlEnum("""PAPW""")||
||FRAC|Int32||XmlEnum("""FRAC""")||
||PABD|Int32||XmlEnum("""PABD""")||
||TRBD|Int32||XmlEnum("""TRBD""")||
||QIBB|Int32||XmlEnum("""QIBB""")||
||NCOM|Int32||XmlEnum("""NCOM""")||
||FULL|Int32||XmlEnum("""FULL""")||
||NDOM|Int32||XmlEnum("""NDOM""")||
||DOMI|Int32||XmlEnum("""DOMI""")||
||ACCI|Int32||XmlEnum("""ACCI""")||

---

## Value ISO20022.Seev009001.BorrowerLendingDeadline5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Brrwr|ISO20022.Seev009001.PartyIdentification127Choice||XmlElement()||
|+|StockLndgDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Brrwr),validElement(StockLndgDdln))|

---

## Value ISO20022.Seev009001.CapitalGainFormat3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.CashOption108


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricDtls|ISO20022.Seev009001.PriceDetails39||XmlElement()||
|+|RateAndAmtDtls|ISO20022.Seev009001.Rate44||XmlElement()||
|+|NRATaxRptblInd|String||XmlElement()||
|+|EstmtdRateInd|String||XmlElement()||
|+|FXDtls|ISO20022.Seev009001.ForeignExchangeTerms39||XmlElement()||
|+|DtDtls|ISO20022.Seev009001.CorporateActionDate84||XmlElement()||
|+|AmtDtls|ISO20022.Seev009001.CorporateActionAmounts71||XmlElement()||
|+|CtryOfIncmSrc|String||XmlElement()||
|+|PricClctnMtd|ISO20022.Seev009001.PriceCalculationMethod2Choice||XmlElement()||
|+|XmptnTp|global::System.Collections.Generic.List<ISO20022.Seev009001.GenericIdentification30>||XmlElement()||
|+|OthrIncmTp|global::System.Collections.Generic.List<ISO20022.Seev009001.GenericIdentification30>||XmlElement()||
|+|IncmTp|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|NonElgblPrcdsInd|ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricDtls),validElement(RateAndAmtDtls),validElement(FXDtls),validElement(DtDtls),validElement(AmtDtls),validPattern("""CtryOfIncmSrc""",CtryOfIncmSrc,"""[A-Z]{2,2)"""),validElement(PricClctnMtd),validList("""XmptnTp""",XmptnTp),validElement(XmptnTp),validList("""OthrIncmTp""",OthrIncmTp),validElement(OthrIncmTp),validElement(IncmTp),validElement(NonElgblPrcdsInd))|

---

## Enum ISO20022.Seev009001.CertificationFormatType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PHYS|Int32||XmlEnum("""PHYS""")||
||ELEC|Int32||XmlEnum("""ELEC""")||

---

## Value ISO20022.Seev009001.CertificationTypeFormat3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.ClassificationType32Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AltrnClssfctn|ISO20022.Seev009001.GenericIdentification36||XmlElement()||
|+|ClssfctnFinInstrm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AltrnClssfctn),validPattern("""ClssfctnFinInstrm""",ClssfctnFinInstrm,"""[A-Z]{6,6)"""),validChoice(AltrnClssfctn,ClssfctnFinInstrm))|

---

## Enum ISO20022.Seev009001.ConsentType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DUPY|Int32||XmlEnum("""DUPY""")||
||CTRM|Int32||XmlEnum("""CTRM""")||

---

## Value ISO20022.Seev009001.ConsentTypeFormat4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.ContactIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EmailAdr|String||XmlElement()||
|+|FaxNb|String||XmlElement()||
|+|PhneNb|String||XmlElement()||
|+|Role|String||XmlElement()||
|+|GvnNm|String||XmlElement()||
|+|NmPrfx|String||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""FaxNb""",FaxNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""),validPattern("""PhneNb""",PhneNb,"""\+[0-9]{1,3)-[0-9()+\-]{1,30)"""))|

---

## Value ISO20022.Seev009001.CorporateAction83


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Seev009001.CorporateActionNarrative58||XmlElement()||
|+|CertDtls|global::System.Collections.Generic.List<ISO20022.Seev009001.CorporateActionSD26>||XmlElement()||
|+|PrratnRtrMinQtyTrtmnt|String||XmlElement()||
|+|NtceTp|String||XmlElement()||
|+|NewPlcOfIncorprtn|String||XmlElement()||
|+|DtchAuctnTp|ISO20022.Seev009001.DutchAuctionTypeFormat1Choice||XmlElement()||
|+|TaxOnNonDstrbtdPrcdsInd|global::System.Collections.Generic.List<ISO20022.Seev009001.GenericIdentification30>||XmlElement()||
|+|InfTp|ISO20022.Seev009001.InformationTypeFormat4Choice||XmlElement()||
|+|CnsntTp|ISO20022.Seev009001.ConsentTypeFormat4Choice||XmlElement()||
|+|CertfctnTp|ISO20022.Seev009001.CertificationTypeFormat3Choice||XmlElement()||
|+|LtryTp|ISO20022.Seev009001.LotteryTypeFormat4Choice||XmlElement()||
|+|TaxblIncmPerShrClctd|ISO20022.Seev009001.TaxableIncomePerShareCalculatedFormat3Choice||XmlElement()||
|+|CptlGnInOutInd|ISO20022.Seev009001.CapitalGainFormat3Choice||XmlElement()||
|+|IntrmdtSctiesDstrbtnTp|ISO20022.Seev009001.IntermediateSecuritiesDistributionTypeFormat15Choice||XmlElement()||
|+|ChngTp|global::System.Collections.Generic.List<ISO20022.Seev009001.CorporateActionChangeTypeFormat5Choice>||XmlElement()||
|+|AddtlBizPrcInd|global::System.Collections.Generic.List<ISO20022.Seev009001.AdditionalBusinessProcessFormat17Choice>||XmlElement()||
|+|EvtStag|global::System.Collections.Generic.List<ISO20022.Seev009001.CorporateActionEventStageFormat13Choice>||XmlElement()||
|+|RnncblEntitlmntStsTp|ISO20022.Seev009001.RenounceableEntitlementStatusTypeFormat3Choice||XmlElement()||
|+|OfferTp|global::System.Collections.Generic.List<ISO20022.Seev009001.OfferTypeFormat14Choice>||XmlElement()||
|+|OcrncTp|ISO20022.Seev009001.DistributionTypeFormat7Choice||XmlElement()||
|+|DvddTp|ISO20022.Seev009001.DividendTypeFormat9Choice||XmlElement()||
|+|FrftrOfIntrstInd|String||XmlElement()||
|+|SplmtryIndctrs|ISO20022.Seev009001.CorporateActionSupplementaryIndicators1||XmlElement()||
|+|AcrdIntrstInd|String||XmlElement()||
|+|RstrctnInd|String||XmlElement()||
|+|ChrgsApldInd|String||XmlElement()||
|+|AccptncPrtyLvl|String||XmlElement()||
|+|IntrstAcrdNbOfDays|Decimal||XmlElement()||
|+|SctiesQty|ISO20022.Seev009001.CorporateActionQuantity11||XmlElement()||
|+|PricDtls|ISO20022.Seev009001.CorporateActionPrice85||XmlElement()||
|+|RateAndAmtDtls|ISO20022.Seev009001.CorporateActionRate122||XmlElement()||
|+|PrdDtls|ISO20022.Seev009001.CorporateActionPeriod16||XmlElement()||
|+|AmtDtls|ISO20022.Seev009001.CorporateActionAmounts70||XmlElement()||
|+|EvtBalDtls|ISO20022.Seev009001.CorporateActionBalanceDetails47||XmlElement()||
|+|DtDtls|ISO20022.Seev009001.CorporateActionDate83||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validList("""CertDtls""",CertDtls),validElement(CertDtls),validElement(DtchAuctnTp),validList("""TaxOnNonDstrbtdPrcdsInd""",TaxOnNonDstrbtdPrcdsInd),validElement(TaxOnNonDstrbtdPrcdsInd),validElement(InfTp),validElement(CnsntTp),validElement(CertfctnTp),validElement(LtryTp),validElement(TaxblIncmPerShrClctd),validElement(CptlGnInOutInd),validElement(IntrmdtSctiesDstrbtnTp),validList("""ChngTp""",ChngTp),validElement(ChngTp),validList("""AddtlBizPrcInd""",AddtlBizPrcInd),validElement(AddtlBizPrcInd),validList("""EvtStag""",EvtStag),validElement(EvtStag),validElement(RnncblEntitlmntStsTp),validList("""OfferTp""",OfferTp),validElement(OfferTp),validElement(OcrncTp),validElement(DvddTp),validElement(SplmtryIndctrs),validPattern("""AccptncPrtyLvl""",AccptncPrtyLvl,"""[A-Z0-9]{3)"""),validElement(SctiesQty),validElement(PricDtls),validElement(RateAndAmtDtls),validElement(PrdDtls),validElement(AmtDtls),validElement(EvtBalDtls),validElement(DtDtls))|

---

## Value ISO20022.Seev009001.CorporateActionAgent2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RedAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|TrfAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|Issr|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|InfAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|SlctnAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|RmktgAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|Regar|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|PngAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
|+|IssrAgt|ISO20022.Seev009001.PartyIdentification289||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RedAgt),validElement(TrfAgt),validElement(Issr),validElement(InfAgt),validElement(SlctnAgt),validElement(RmktgAgt),validElement(Regar),validElement(PngAgt),validElement(IssrAgt))|

---

## Value ISO20022.Seev009001.CorporateActionAmounts70


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NonRfnddAmt|Decimal||XmlElement()||
|+|RfnddAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.CorporateActionAmounts71


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BuyUpAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|DmdRyltsAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|DmdIntrstAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|DmdFndAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|DmdDvddAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|FrgnIncmAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|DmdAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TxTax|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxOnIncmAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|BckUpWhldgTaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|NRATaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|FATCATaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|EqulstnAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|AcrdIntrstAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|EUTaxRtntnAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|StockXchgTax|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|IncmPrtn|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|RedPrmAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|PrncplOrCrps|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|OrgnlAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|EntitldAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ChrgsAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ShppgFeesAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|RgltryFeesAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|LclBrkrComssnAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|PngAgtComssnAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ExctgBrkrAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|FsclStmpAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ScndLvlTaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|WhldgTaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|AddtlTaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxCdtAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxRclmAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|StmpDtyAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ValAddedTaxAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxDfrrdAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|TaxFreeAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|SndryOrOthrAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|UfrnkdAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|FullyFrnkdAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|RinvstmtAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|ManfctrdDvddPmtAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|IndmntyAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|IntrstAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|CptlGn|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|CshInLieuOfShr|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|SlctnFees|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|NetAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|GrssAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BuyUpAmt),validElement(DmdRyltsAmt),validElement(DmdIntrstAmt),validElement(DmdFndAmt),validElement(DmdDvddAmt),validElement(FrgnIncmAmt),validElement(DmdAmt),validElement(TxTax),validElement(TaxOnIncmAmt),validElement(BckUpWhldgTaxAmt),validElement(NRATaxAmt),validElement(FATCATaxAmt),validElement(EqulstnAmt),validElement(AcrdIntrstAmt),validElement(EUTaxRtntnAmt),validElement(StockXchgTax),validElement(IncmPrtn),validElement(RedPrmAmt),validElement(PrncplOrCrps),validElement(OrgnlAmt),validElement(EntitldAmt),validElement(ChrgsAmt),validElement(ShppgFeesAmt),validElement(RgltryFeesAmt),validElement(LclBrkrComssnAmt),validElement(PngAgtComssnAmt),validElement(ExctgBrkrAmt),validElement(FsclStmpAmt),validElement(ScndLvlTaxAmt),validElement(WhldgTaxAmt),validElement(AddtlTaxAmt),validElement(TaxCdtAmt),validElement(TaxRclmAmt),validElement(StmpDtyAmt),validElement(ValAddedTaxAmt),validElement(TaxDfrrdAmt),validElement(TaxFreeAmt),validElement(SndryOrOthrAmt),validElement(UfrnkdAmt),validElement(FullyFrnkdAmt),validElement(RinvstmtAmt),validElement(ManfctrdDvddPmtAmt),validElement(IndmntyAmt),validElement(IntrstAmt),validElement(CptlGn),validElement(CshInLieuOfShr),validElement(SlctnFees),validElement(NetAmt),validElement(GrssAmt))|

---

## Value ISO20022.Seev009001.CorporateActionBalanceDetails47


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlAmtOutsdng|Decimal||XmlElement()||
|+|SctyClldAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev009001.CorporateActionChangeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DECI|Int32||XmlEnum("""DECI""")||
||TERM|Int32||XmlEnum("""TERM""")||
||REBE|Int32||XmlEnum("""REBE""")||
||PHDE|Int32||XmlEnum("""PHDE""")||
||NAME|Int32||XmlEnum("""NAME""")||
||GTPH|Int32||XmlEnum("""GTPH""")||
||GTGP|Int32||XmlEnum("""GTGP""")||
||GPPH|Int32||XmlEnum("""GPPH""")||
||DEPH|Int32||XmlEnum("""DEPH""")||
||CERT|Int32||XmlEnum("""CERT""")||
||BERE|Int32||XmlEnum("""BERE""")||

---

## Value ISO20022.Seev009001.CorporateActionChangeTypeFormat5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.CorporateActionDate104


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DcmnttnDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|EndOfSctiesBlckgPrd|ISO20022.Seev009001.DateFormat59Choice||XmlElement()||
|+|BrrwrStockLndgDdln|global::System.Collections.Generic.List<ISO20022.Seev009001.BorrowerLendingDeadline5>||XmlElement()||
|+|StockLndgDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|DpstryCoverXprtnDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|SbcptCostDbtDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|XpryDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|RspnDdln|ISO20022.Seev009001.DateFormat44Choice||XmlElement()||
|+|MktDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|PrtctDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|CoverXprtnDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|EarlyRspnDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DcmnttnDdln),validElement(EndOfSctiesBlckgPrd),validList("""BrrwrStockLndgDdln""",BrrwrStockLndgDdln),validElement(BrrwrStockLndgDdln),validElement(StockLndgDdln),validElement(DpstryCoverXprtnDt),validElement(SbcptCostDbtDt),validElement(XpryDt),validElement(RspnDdln),validElement(MktDdln),validElement(PrtctDdln),validElement(CoverXprtnDdln),validElement(EarlyRspnDdln))|

---

## Value ISO20022.Seev009001.CorporateActionDate83


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|HrgDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|FilgDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|LeadPlntffDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|MktClmTrckgEndDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|EarlyThrdPtyDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|ThrdPtyDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|PmtDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|LpsdDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|ElctnToCtrPtyRspnDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|ElctnToCtrPtyMktDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|GrntedPrtcptnDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|SpclExDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|OffclAnncmntPblctnDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|ExDvddDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|WhlyUcondlDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|UcondlDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|TradgSspdDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|DdlnForTaxBrkdwnInstr|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|DdlnToSplt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|RsltsPblctnDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|RegnDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|RcrdDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|PrratnDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|MrgnFxgDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|MtgDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|NewMtrtyDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|LtryDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|FxgDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|FrthrDtldAnncmntDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|EqulstnDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|FctvDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|EarlyClsgDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|CrtApprvlDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|CertfctnDdln|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|AnncmntDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(HrgDt),validElement(FilgDt),validElement(LeadPlntffDdln),validElement(MktClmTrckgEndDt),validElement(EarlyThrdPtyDdln),validElement(ThrdPtyDdln),validElement(PmtDt),validElement(LpsdDt),validElement(ElctnToCtrPtyRspnDdln),validElement(ElctnToCtrPtyMktDdln),validElement(GrntedPrtcptnDt),validElement(SpclExDt),validElement(OffclAnncmntPblctnDt),validElement(ExDvddDt),validElement(WhlyUcondlDt),validElement(UcondlDt),validElement(TradgSspdDt),validElement(DdlnForTaxBrkdwnInstr),validElement(DdlnToSplt),validElement(RsltsPblctnDt),validElement(RegnDdln),validElement(RcrdDt),validElement(PrratnDt),validElement(MrgnFxgDt),validElement(MtgDt),validElement(NewMtrtyDt),validElement(LtryDt),validElement(FxgDt),validElement(FrthrDtldAnncmntDt),validElement(EqulstnDt),validElement(FctvDt),validElement(EarlyClsgDt),validElement(CrtApprvlDt),validElement(CertfctnDdln),validElement(AnncmntDt))|

---

## Value ISO20022.Seev009001.CorporateActionDate84


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EarlstPmtDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|FXRateFxgDt|ISO20022.Seev009001.DateFormat43Choice||XmlElement()||
|+|ValDt|ISO20022.Seev009001.DateFormat57Choice||XmlElement()||
|+|PmtDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EarlstPmtDt),validElement(FXRateFxgDt),validElement(ValDt),validElement(PmtDt))|

---

## Enum ISO20022.Seev009001.CorporateActionEventProcessingType2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REOR|Int32||XmlEnum("""REOR""")||
||REDM|Int32||XmlEnum("""REDM""")||
||GENL|Int32||XmlEnum("""GENL""")||
||DISN|Int32||XmlEnum("""DISN""")||

---

## Enum ISO20022.Seev009001.CorporateActionEventStage3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||WHOU|Int32||XmlEnum("""WHOU""")||
||UNAC|Int32||XmlEnum("""UNAC""")||
||SUAP|Int32||XmlEnum("""SUAP""")||
||RESC|Int32||XmlEnum("""RESC""")||
||PWAL|Int32||XmlEnum("""PWAL""")||
||PART|Int32||XmlEnum("""PART""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||FULL|Int32||XmlEnum("""FULL""")||
||CLDE|Int32||XmlEnum("""CLDE""")||
||APPD|Int32||XmlEnum("""APPD""")||

---

## Value ISO20022.Seev009001.CorporateActionEventStageFormat13Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.CorporateActionEventStatus1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtConfSts|String||XmlElement()||
|+|EvtCmpltnsSts|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.CorporateActionEventType105Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XtndedCorpEvtTp|String||XmlElement()||
|+|PlainCorpEvtTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(XtndedCorpEvtTp,PlainCorpEvtTp))|

---

## Value ISO20022.Seev009001.CorporateActionEventType106Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|ISO20022.Seev009001.CorporateActionEventType105Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Cd),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.CorporateActionEventType35Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RCLA|Int32||XmlEnum("""RCLA""")||
||TNDP|Int32||XmlEnum("""TNDP""")||
||INFO|Int32||XmlEnum("""INFO""")||
||ACCU|Int32||XmlEnum("""ACCU""")||
||WRTH|Int32||XmlEnum("""WRTH""")||
||WTRC|Int32||XmlEnum("""WTRC""")||
||EXWA|Int32||XmlEnum("""EXWA""")||
||SUSP|Int32||XmlEnum("""SUSP""")||
||DLST|Int32||XmlEnum("""DLST""")||
||TEND|Int32||XmlEnum("""TEND""")||
||TREC|Int32||XmlEnum("""TREC""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||SMAL|Int32||XmlEnum("""SMAL""")||
||SHPR|Int32||XmlEnum("""SHPR""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||RHTS|Int32||XmlEnum("""RHTS""")||
||SPLR|Int32||XmlEnum("""SPLR""")||
||BIDS|Int32||XmlEnum("""BIDS""")||
||REMK|Int32||XmlEnum("""REMK""")||
||REDO|Int32||XmlEnum("""REDO""")||
||BPUT|Int32||XmlEnum("""BPUT""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||PDEF|Int32||XmlEnum("""PDEF""")||
||PLAC|Int32||XmlEnum("""PLAC""")||
||PINK|Int32||XmlEnum("""PINK""")||
||PRED|Int32||XmlEnum("""PRED""")||
||PCAL|Int32||XmlEnum("""PCAL""")||
||PARI|Int32||XmlEnum("""PARI""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||ODLT|Int32||XmlEnum("""ODLT""")||
||CERT|Int32||XmlEnum("""CERT""")||
||NOOF|Int32||XmlEnum("""NOOF""")||
||MRGR|Int32||XmlEnum("""MRGR""")||
||EXTM|Int32||XmlEnum("""EXTM""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||RHDI|Int32||XmlEnum("""RHDI""")||
||INTR|Int32||XmlEnum("""INTR""")||
||PPMT|Int32||XmlEnum("""PPMT""")||
||INCR|Int32||XmlEnum("""INCR""")||
||MCAL|Int32||XmlEnum("""MCAL""")||
||REDM|Int32||XmlEnum("""REDM""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||DTCH|Int32||XmlEnum("""DTCH""")||
||DRAW|Int32||XmlEnum("""DRAW""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DSCL|Int32||XmlEnum("""DSCL""")||
||DETI|Int32||XmlEnum("""DETI""")||
||DECR|Int32||XmlEnum("""DECR""")||
||CREV|Int32||XmlEnum("""CREV""")||
||CONV|Int32||XmlEnum("""CONV""")||
||CONS|Int32||XmlEnum("""CONS""")||
||CLSA|Int32||XmlEnum("""CLSA""")||
||COOP|Int32||XmlEnum("""COOP""")||
||CHAN|Int32||XmlEnum("""CHAN""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DRCA|Int32||XmlEnum("""DRCA""")||
||CAPI|Int32||XmlEnum("""CAPI""")||
||CAPG|Int32||XmlEnum("""CAPG""")||
||CAPD|Int32||XmlEnum("""CAPD""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||BONU|Int32||XmlEnum("""BONU""")||
||DFLT|Int32||XmlEnum("""DFLT""")||
||BRUP|Int32||XmlEnum("""BRUP""")||
||ATTI|Int32||XmlEnum("""ATTI""")||
||ACTV|Int32||XmlEnum("""ACTV""")||

---

## Enum ISO20022.Seev009001.CorporateActionFrequencyType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SPRE|Int32||XmlEnum("""SPRE""")||
||SPEC|Int32||XmlEnum("""SPEC""")||
||REGR|Int32||XmlEnum("""REGR""")||
||REIN|Int32||XmlEnum("""REIN""")||
||INTE|Int32||XmlEnum("""INTE""")||
||FINL|Int32||XmlEnum("""FINL""")||

---

## Value ISO20022.Seev009001.CorporateActionGeneralInformation172


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|UndrlygScty|global::System.Collections.Generic.List<ISO20022.Seev009001.FinancialInstrumentAttributes126>||XmlElement()||
|+|MndtryVlntryEvtTp|ISO20022.Seev009001.CorporateActionMandatoryVoluntary3Choice||XmlElement()||
|+|SubEvtTp|String||XmlElement()||
|+|EvtTp|ISO20022.Seev009001.CorporateActionEventType106Choice||XmlElement()||
|+|EvtPrcgTp|String||XmlElement()||
|+|OffclCorpActnEvtId|String||XmlElement()||
|+|CorpActnEvtId|String||XmlElement()||
|+|AgtCorpActnEvtId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""UndrlygScty""",UndrlygScty),validList("""UndrlygScty""",UndrlygScty),validElement(UndrlygScty),validElement(MndtryVlntryEvtTp),validElement(EvtTp))|

---

## Enum ISO20022.Seev009001.CorporateActionInformationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CONF|Int32||XmlEnum("""CONF""")||

---

## Enum ISO20022.Seev009001.CorporateActionMandatoryVoluntary1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||VOLU|Int32||XmlEnum("""VOLU""")||
||CHOS|Int32||XmlEnum("""CHOS""")||
||MAND|Int32||XmlEnum("""MAND""")||

---

## Value ISO20022.Seev009001.CorporateActionMandatoryVoluntary3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.CorporateActionNarrative2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlTxt|String||XmlElement()||
|+|RegnDtls|String||XmlElement()||
|+|DclrtnDtls|String||XmlElement()||
|+|TaxtnConds|String||XmlElement()||
|+|InfToCmplyWth|String||XmlElement()||
|+|InfConds|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.CorporateActionNarrative58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtPrcgWebSiteAdr|String||XmlElement()||
|+|URLAdr|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedURLlnformation6>||XmlElement()||
|+|NewCpnyNm|String||XmlElement()||
|+|Offerr|global::System.Collections.Generic.List<String>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""URLAdr""",URLAdr),validElement(URLAdr))|

---

## Value ISO20022.Seev009001.CorporateActionNarrative66


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertfctnBrkdwn|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation21>||XmlElement()||
|+|TaxtnConds|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation21>||XmlElement()||
|+|SctyRstrctn|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation21>||XmlElement()||
|+|InfToCmplyWth|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation21>||XmlElement()||
|+|InfConds|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation21>||XmlElement()||
|+|NrrtvVrsn|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation19>||XmlElement()||
|+|AddtlTxt|global::System.Collections.Generic.List<ISO20022.Seev009001.UpdatedAdditionalInformation19>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""CertfctnBrkdwn""",CertfctnBrkdwn),validElement(CertfctnBrkdwn),validList("""TaxtnConds""",TaxtnConds),validElement(TaxtnConds),validList("""SctyRstrctn""",SctyRstrctn),validElement(SctyRstrctn),validList("""InfToCmplyWth""",InfToCmplyWth),validElement(InfToCmplyWth),validList("""InfConds""",InfConds),validElement(InfConds),validList("""NrrtvVrsn""",NrrtvVrsn),validElement(NrrtvVrsn),validList("""AddtlTxt""",AddtlTxt),validElement(AddtlTxt))|

---

## Value ISO20022.Seev009001.CorporateActionNotification12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrcgSts|ISO20022.Seev009001.CorporateActionProcessingStatus7Choice||XmlElement()||
|+|NtfctnTp|String||XmlElement()||
|+|NtfctnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrcgSts))|

---

## Enum ISO20022.Seev009001.CorporateActionNotificationType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RMDR|Int32||XmlEnum("""RMDR""")||
||REPL|Int32||XmlEnum("""REPL""")||
||NEWM|Int32||XmlEnum("""NEWM""")||

---

## Enum ISO20022.Seev009001.CorporateActionOption15Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||BOBD|Int32||XmlEnum("""BOBD""")||
||PRUN|Int32||XmlEnum("""PRUN""")||
||SLLE|Int32||XmlEnum("""SLLE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||QINV|Int32||XmlEnum("""QINV""")||
||OVER|Int32||XmlEnum("""OVER""")||
||OTHR|Int32||XmlEnum("""OTHR""")||
||OFFR|Int32||XmlEnum("""OFFR""")||
||NOQU|Int32||XmlEnum("""NOQU""")||
||NOAC|Int32||XmlEnum("""NOAC""")||
||MPUT|Int32||XmlEnum("""MPUT""")||
||LAPS|Int32||XmlEnum("""LAPS""")||
||EXER|Int32||XmlEnum("""EXER""")||
||CTEN|Int32||XmlEnum("""CTEN""")||
||CONY|Int32||XmlEnum("""CONY""")||
||CONN|Int32||XmlEnum("""CONN""")||
||CEXC|Int32||XmlEnum("""CEXC""")||
||CASH|Int32||XmlEnum("""CASH""")||
||CASE|Int32||XmlEnum("""CASE""")||
||BUYA|Int32||XmlEnum("""BUYA""")||
||BSPL|Int32||XmlEnum("""BSPL""")||
||ABST|Int32||XmlEnum("""ABST""")||

---

## Value ISO20022.Seev009001.CorporateActionOption235


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|ISO20022.Seev009001.CorporateActionNarrative66||XmlElement()||
|+|CshMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev009001.CashOption108>||XmlElement()||
|+|SctiesMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev009001.SecuritiesOption114>||XmlElement()||
|+|PrratnRtrMinQtyTrtmnt|String||XmlElement()||
|+|PrratnFrctn|Decimal||XmlElement()||
|+|PrratnRndgInd|String||XmlElement()||
|+|PrratnBlwMinQty|ISO20022.Seev009001.ProrationBelowMinimumQuantity2Choice||XmlElement()||
|+|TaxCtgy|global::System.Collections.Generic.List<ISO20022.Seev009001.TaxCategory1>||XmlElement()||
|+|SctiesQty|ISO20022.Seev009001.SecuritiesOption81||XmlElement()||
|+|PricDtls|ISO20022.Seev009001.CorporateActionPrice87||XmlElement()||
|+|RateAndAmtDtls|ISO20022.Seev009001.CorporateActionRate124||XmlElement()||
|+|PrdDtls|ISO20022.Seev009001.CorporateActionPeriod12||XmlElement()||
|+|DtDtls|ISO20022.Seev009001.CorporateActionDate104||XmlElement()||
|+|FinInstrmId|ISO20022.Seev009001.SecurityIdentification19||XmlElement()||
|+|StepUpChrgInd|String||XmlElement()||
|+|SbcptChrgInd|String||XmlElement()||
|+|PrtctChrgInd|String||XmlElement()||
|+|OvrsbcptChrgInd|String||XmlElement()||
|+|WdrwlAllwdInd|String||XmlElement()||
|+|CertfctnBrkdwnInd|String||XmlElement()||
|+|AccptncPrtyLvl|String||XmlElement()||
|+|DfltOptnInd|String||XmlElement()||
|+|CcyOptn|String||XmlElement()||
|+|CertfctnBrkdwnTp|global::System.Collections.Generic.List<ISO20022.Seev009001.BeneficiaryCertificationType13Choice>||XmlElement()||
|+|OptnAvlbtySts|ISO20022.Seev009001.OptionAvailabilityStatus3Choice||XmlElement()||
|+|SplmtryOptnFeatrs|global::System.Collections.Generic.List<String>||XmlElement()||
|+|OptnFeatrs|global::System.Collections.Generic.List<ISO20022.Seev009001.OptionFeaturesFormat28Choice>||XmlElement()||
|+|OfferTp|global::System.Collections.Generic.List<ISO20022.Seev009001.OfferTypeFormat14Choice>||XmlElement()||
|+|FrctnDspstn|ISO20022.Seev009001.FractionDispositionType26Choice||XmlElement()||
|+|OptnTp|ISO20022.Seev009001.CorporateActionOption37Choice||XmlElement()||
|+|OptnNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AddtlInf),validList("""CshMvmntDtls""",CshMvmntDtls),validElement(CshMvmntDtls),validList("""SctiesMvmntDtls""",SctiesMvmntDtls),validElement(SctiesMvmntDtls),validElement(PrratnBlwMinQty),validList("""TaxCtgy""",TaxCtgy),validListMax("""TaxCtgy""",TaxCtgy,99),validElement(TaxCtgy),validElement(SctiesQty),validElement(PricDtls),validElement(RateAndAmtDtls),validElement(PrdDtls),validElement(DtDtls),validElement(FinInstrmId),validPattern("""AccptncPrtyLvl""",AccptncPrtyLvl,"""[A-Z0-9]{3)"""),validPattern("""CcyOptn""",CcyOptn,"""[A-Z]{3,3)"""),validList("""CertfctnBrkdwnTp""",CertfctnBrkdwnTp),validElement(CertfctnBrkdwnTp),validElement(OptnAvlbtySts),validList("""OptnFeatrs""",OptnFeatrs),validElement(OptnFeatrs),validList("""OfferTp""",OfferTp),validElement(OfferTp),validElement(FrctnDspstn),validElement(OptnTp),validPattern("""OptnNb""",OptnNb,"""[0-9]{3)"""))|

---

## Value ISO20022.Seev009001.CorporateActionOption37Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.CorporateActionPeriod12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DpstrySspnsnPrdForWdrwl|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|AcctSvcrRvcbltyPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|PrvlgSspnsnPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|RvcbltyPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|ActnPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|ParllTradgPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|PricClctnPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DpstrySspnsnPrdForWdrwl),validElement(AcctSvcrRvcbltyPrd),validElement(PrvlgSspnsnPrd),validElement(RvcbltyPrd),validElement(ActnPrd),validElement(ParllTradgPrd),validElement(PricClctnPrd))|

---

## Value ISO20022.Seev009001.CorporateActionPeriod16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|FsclYrPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|SpltPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|CoDpstriesSspnsnPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|BookClsrPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForWdrwlInStrtNm|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForWdrwlInNmneeNm|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForWdrwlAtAgt|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForSgrtn|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForPldg|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForDpst|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForDpstAtAgt|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|DpstrySspnsnPrdForBookNtryTrf|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|ClmPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|CmplsryPurchsPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|IntrstPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|PricClctnPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FsclYrPrd),validElement(SpltPrd),validElement(CoDpstriesSspnsnPrd),validElement(BookClsrPrd),validElement(DpstrySspnsnPrdForWdrwlInStrtNm),validElement(DpstrySspnsnPrdForWdrwlInNmneeNm),validElement(DpstrySspnsnPrdForWdrwlAtAgt),validElement(DpstrySspnsnPrdForSgrtn),validElement(DpstrySspnsnPrdForPldg),validElement(DpstrySspnsnPrdForDpst),validElement(DpstrySspnsnPrdForDpstAtAgt),validElement(DpstrySspnsnPrdForBookNtryTrf),validElement(ClmPrd),validElement(CmplsryPurchsPrd),validElement(IntrstPrd),validElement(PricClctnPrd))|

---

## Value ISO20022.Seev009001.CorporateActionPrice82


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|GncCshPricRcvdPerPdct|ISO20022.Seev009001.PriceFormat72Choice||XmlElement()||
|+|GncCshPricPdPerPdct|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|CshValForTax|ISO20022.Seev009001.PriceFormat46Choice||XmlElement()||
|+|CshInLieuOfShrPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
|+|IndctvOrMktPric|ISO20022.Seev009001.IndicativeOrMarketPrice12Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GncCshPricRcvdPerPdct),validElement(GncCshPricPdPerPdct),validElement(CshValForTax),validElement(CshInLieuOfShrPric),validElement(IndctvOrMktPric))|

---

## Value ISO20022.Seev009001.CorporateActionPrice85


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastBidIncrmtPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|FrstBidIncrmtPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|MinPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|MaxPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LastBidIncrmtPric),validElement(FrstBidIncrmtPric),validElement(MinPric),validElement(MaxPric))|

---

## Value ISO20022.Seev009001.CorporateActionPrice87


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastBidIncrmtPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|FrstBidIncrmtPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|MinPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|MaxPric|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
|+|MinMltplCshToInst|ISO20022.Seev009001.PriceFormat61Choice||XmlElement()||
|+|MinCshToInst|ISO20022.Seev009001.PriceFormat61Choice||XmlElement()||
|+|MaxCshToInst|ISO20022.Seev009001.PriceFormat61Choice||XmlElement()||
|+|OverSbcptDpstPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
|+|CshInLieuOfShrPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LastBidIncrmtPric),validElement(FrstBidIncrmtPric),validElement(MinPric),validElement(MaxPric),validElement(MinMltplCshToInst),validElement(MinCshToInst),validElement(MaxCshToInst),validElement(OverSbcptDpstPric),validElement(CshInLieuOfShrPric))|

---

## Value ISO20022.Seev009001.CorporateActionProcessingStatus5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|ISO20022.Seev009001.CorporateActionEventStatus1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(Cd),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.CorporateActionProcessingStatus7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EvtInfSts|ISO20022.Seev009001.CorporateActionProcessingStatus5Choice||XmlElement()||
|+|ForInfOnly|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EvtInfSts),validChoice(EvtInfSts,ForInfOnly))|

---

## Value ISO20022.Seev009001.CorporateActionQuantity11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IncrmtlDnmtn|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|BaseDnmtn|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|NewDnmtnQty|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|NewBrdLotQty|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|MinQtySght|ISO20022.Seev009001.FinancialInstrumentQuantity34Choice||XmlElement()||
|+|MaxQty|ISO20022.Seev009001.FinancialInstrumentQuantity34Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IncrmtlDnmtn),validElement(BaseDnmtn),validElement(NewDnmtnQty),validElement(NewBrdLotQty),validElement(MinQtySght),validElement(MaxQty))|

---

## Value ISO20022.Seev009001.CorporateActionRate122


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndxFctr|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
|+|DclrdRate|ISO20022.Seev009001.RateAndAmountFormat59Choice||XmlElement()||
|+|RealsdLoss|ISO20022.Seev009001.RateAndAmountFormat59Choice||XmlElement()||
|+|IntrstShrtfll|ISO20022.Seev009001.RateAndAmountFormat59Choice||XmlElement()||
|+|RinvstmtDscntRateToMkt|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|NxtFctr|ISO20022.Seev009001.RateFormat12Choice||XmlElement()||
|+|PrvsFctr|ISO20022.Seev009001.RateFormat12Choice||XmlElement()||
|+|BidIntrvl|ISO20022.Seev009001.RateAndAmountFormat58Choice||XmlElement()||
|+|Sprd|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|RltdIndx|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|PctgSght|ISO20022.Seev009001.RateFormat25Choice||XmlElement()||
|+|IntrstRate|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IndxFctr),validElement(DclrdRate),validElement(RealsdLoss),validElement(IntrstShrtfll),validElement(RinvstmtDscntRateToMkt),validElement(NxtFctr),validElement(PrvsFctr),validElement(BidIntrvl),validElement(Sprd),validElement(RltdIndx),validElement(PctgSght),validElement(IntrstRate))|

---

## Value ISO20022.Seev009001.CorporateActionRate124


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BidIntrvl|ISO20022.Seev009001.RateAndAmountFormat58Choice||XmlElement()||
|+|TaxOnIncm|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
|+|IssrDclrdXchgRate|ISO20022.Seev009001.ForeignExchangeTerms38||XmlElement()||
|+|TaxblIncmPerDvddShr|global::System.Collections.Generic.List<ISO20022.Seev009001.RateTypeAndAmountAndStatus26>||XmlElement()||
|+|ScndLvlTax|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat56Choice>||XmlElement()||
|+|WhldgTaxRate|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat56Choice>||XmlElement()||
|+|PrratnRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|MaxAllwdOvrsbcptRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|GrssIntrstRateUsdForPmt|global::System.Collections.Generic.List<ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice>||XmlElement()||
|+|NetDstrbtnRate|global::System.Collections.Generic.List<ISO20022.Seev009001.NetDividendRateFormat38Choice>||XmlElement()||
|+|GrssDstrbtnRate|global::System.Collections.Generic.List<ISO20022.Seev009001.GrossDividendRateFormat43Choice>||XmlElement()||
|+|AddtlTax|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BidIntrvl),validElement(TaxOnIncm),validElement(IssrDclrdXchgRate),validList("""TaxblIncmPerDvddShr""",TaxblIncmPerDvddShr),validElement(TaxblIncmPerDvddShr),validList("""ScndLvlTax""",ScndLvlTax),validElement(ScndLvlTax),validList("""WhldgTaxRate""",WhldgTaxRate),validElement(WhldgTaxRate),validElement(PrratnRate),validElement(MaxAllwdOvrsbcptRate),validList("""GrssIntrstRateUsdForPmt""",GrssIntrstRateUsdForPmt),validElement(GrssIntrstRateUsdForPmt),validList("""NetDstrbtnRate""",NetDstrbtnRate),validElement(NetDstrbtnRate),validList("""GrssDstrbtnRate""",GrssDstrbtnRate),validElement(GrssDstrbtnRate),validElement(AddtlTax))|

---

## Value ISO20022.Seev009001.CorporateActionRate129


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EstmtdRateInd|String||XmlElement()||
|+|ScndLvlTax|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat56Choice>||XmlElement()||
|+|WhldgTaxRate|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat56Choice>||XmlElement()||
|+|FinTxTaxRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|TaxCdtRate|ISO20022.Seev009001.RateFormat26Choice||XmlElement()||
|+|AplblRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|FsclStmp|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|ChrgsFees|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
|+|TrfrmatnRate|Decimal||XmlElement()||
|+|NewToOd|ISO20022.Seev009001.RatioFormat18Choice||XmlElement()||
|+|AddtlQtyForExstgScties|ISO20022.Seev009001.RatioFormat17Choice||XmlElement()||
|+|AddtlQtyForSbcbdRsltntScties|ISO20022.Seev009001.RatioFormat17Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""ScndLvlTax""",ScndLvlTax),validElement(ScndLvlTax),validList("""WhldgTaxRate""",WhldgTaxRate),validElement(WhldgTaxRate),validElement(FinTxTaxRate),validElement(TaxCdtRate),validElement(AplblRate),validElement(FsclStmp),validElement(ChrgsFees),validElement(NewToOd),validElement(AddtlQtyForExstgScties),validElement(AddtlQtyForSbcbdRsltntScties))|

---

## Value ISO20022.Seev009001.CorporateActionSD26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CertClldAmt|Decimal||XmlElement()||
|+|CertPrfx|String||XmlElement()||
|+|CertNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""CertPrfx""",CertPrfx,"""[a-zA-Z0-9]{1,4)"""),validPattern("""CertNb""",CertNb,"""[a-zA-Z0-9]{1,15)"""))|

---

## Value ISO20022.Seev009001.CorporateActionSupplementaryIndicators1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EscrwToMtrtyInd|String||XmlElement()||
|+|RghtsTrfblInd|String||XmlElement()||
|+|RghtsRndUpPrvlgInd|String||XmlElement()||
|+|RghtsOvrsbcptInd|String||XmlElement()||
|+|StepUpPrvlgInd|String||XmlElement()||
|+|SrrndrShrsToAgtInd|String||XmlElement()||
|+|SlctnDealrFeeInd|String||XmlElement()||
|+|CondlPmtAplblInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Seev009001.CorporateActionTaxableIncomePerShareCalculated1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||TDIN|Int32||XmlEnum("""TDIN""")||
||TDIY|Int32||XmlEnum("""TDIY""")||

---

## Enum ISO20022.Seev009001.CreditDebitCode


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DBIT|Int32||XmlEnum("""DBIT""")||
||CRDT|Int32||XmlEnum("""CRDT""")||

---

## Enum ISO20022.Seev009001.DTCBaseDisbursed1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DISB|Int32||XmlEnum("""DISB""")||
||BASE|Int32||XmlEnum("""BASE""")||

---

## Enum ISO20022.Seev009001.DTCCSubEventType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SPAC|Int32||XmlEnum("""SPAC""")||
||ECNI|Int32||XmlEnum("""ECNI""")||
||UNIT|Int32||XmlEnum("""UNIT""")||
||QN92|Int32||XmlEnum("""QN92""")||
||RCLA|Int32||XmlEnum("""RCLA""")||
||CUPR|Int32||XmlEnum("""CUPR""")||
||CUSP|Int32||XmlEnum("""CUSP""")||
||CONV|Int32||XmlEnum("""CONV""")||
||C305|Int32||XmlEnum("""C305""")||
||M871|Int32||XmlEnum("""M871""")||
||GDRS|Int32||XmlEnum("""GDRS""")||
||SETE|Int32||XmlEnum("""SETE""")||
||MITE|Int32||XmlEnum("""MITE""")||
||COTE|Int32||XmlEnum("""COTE""")||
||SECU|Int32||XmlEnum("""SECU""")||
||PREQ|Int32||XmlEnum("""PREQ""")||
||CASH|Int32||XmlEnum("""CASH""")||
||RDTH|Int32||XmlEnum("""RDTH""")||
||NOTI|Int32||XmlEnum("""NOTI""")||
||REGS|Int32||XmlEnum("""REGS""")||
||CASE|Int32||XmlEnum("""CASE""")||
||A144|Int32||XmlEnum("""A144""")||
||CTAX|Int32||XmlEnum("""CTAX""")||
||WITO|Int32||XmlEnum("""WITO""")||
||WITH|Int32||XmlEnum("""WITH""")||
||ADRS|Int32||XmlEnum("""ADRS""")||
||FTPR|Int32||XmlEnum("""FTPR""")||
||BTST|Int32||XmlEnum("""BTST""")||
||CILI|Int32||XmlEnum("""CILI""")||
||TWRI|Int32||XmlEnum("""TWRI""")||
||OPOF|Int32||XmlEnum("""OPOF""")||
||SHPP|Int32||XmlEnum("""SHPP""")||
||MROS|Int32||XmlEnum("""MROS""")||
||DRPI|Int32||XmlEnum("""DRPI""")||
||POPI|Int32||XmlEnum("""POPI""")||
||PRNI|Int32||XmlEnum("""PRNI""")||
||SALE|Int32||XmlEnum("""SALE""")||
||MBCK|Int32||XmlEnum("""MBCK""")||
||SOPT|Int32||XmlEnum("""SOPT""")||
||XFER|Int32||XmlEnum("""XFER""")||
||STDT|Int32||XmlEnum("""STDT""")||
||SHEX|Int32||XmlEnum("""SHEX""")||
||UNWD|Int32||XmlEnum("""UNWD""")||
||RMRK|Int32||XmlEnum("""RMRK""")||
||BLOT|Int32||XmlEnum("""BLOT""")||
||PLCL|Int32||XmlEnum("""PLCL""")||
||DRPD|Int32||XmlEnum("""DRPD""")||
||OPTO|Int32||XmlEnum("""OPTO""")||

---

## Value ISO20022.Seev009001.DateAndDateTime2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtTm|DateTime||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DtTm,Dt))|

---

## Value ISO20022.Seev009001.DateCode19Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.DateCode20Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.DateCode21Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.DateCode33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.DateCodeAndTimeFormat3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tm|DateTime||XmlElement()||
|+|DtCd|ISO20022.Seev009001.DateCode21Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd))|

---

## Value ISO20022.Seev009001.DateFormat30Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev009001.DateCode19Choice||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validChoice(DtCd,Dt))|

---

## Value ISO20022.Seev009001.DateFormat43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev009001.DateCode19Choice||XmlElement()||
|+|Dt|ISO20022.Seev009001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Value ISO20022.Seev009001.DateFormat44Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev009001.DateCode19Choice||XmlElement()||
|+|DtCdAndTm|ISO20022.Seev009001.DateCodeAndTimeFormat3||XmlElement()||
|+|Dt|ISO20022.Seev009001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(DtCdAndTm),validElement(Dt),validChoice(DtCd,DtCdAndTm,Dt))|

---

## Value ISO20022.Seev009001.DateFormat45Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdDt|String||XmlElement()||
|+|Dt|ISO20022.Seev009001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Dt),validChoice(NotSpcfdDt,Dt))|

---

## Value ISO20022.Seev009001.DateFormat57Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev009001.DateCode20Choice||XmlElement()||
|+|Dt|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validChoice(DtCd,Dt))|

---

## Value ISO20022.Seev009001.DateFormat59Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtCd|ISO20022.Seev009001.DateCode33Choice||XmlElement()||
|+|Dt|ISO20022.Seev009001.DateAndDateTime2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DtCd),validElement(Dt),validChoice(DtCd,Dt))|

---

## Enum ISO20022.Seev009001.DateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Enum ISO20022.Seev009001.DateType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||

---

## Enum ISO20022.Seev009001.DateType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ONGO|Int32||XmlEnum("""ONGO""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Enum ISO20022.Seev009001.DateType9Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||NARR|Int32||XmlEnum("""NARR""")||
||RDDT|Int32||XmlEnum("""RDDT""")||
||RDTE|Int32||XmlEnum("""RDTE""")||
||PAYD|Int32||XmlEnum("""PAYD""")||
||MEET|Int32||XmlEnum("""MEET""")||
||MKDT|Int32||XmlEnum("""MKDT""")||
||PWAL|Int32||XmlEnum("""PWAL""")||

---

## Value ISO20022.Seev009001.DeemedRateType1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.DeemedRateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DERY|Int32||XmlEnum("""DERY""")||
||DEIT|Int32||XmlEnum("""DEIT""")||
||DEFP|Int32||XmlEnum("""DEFP""")||
||DEDI|Int32||XmlEnum("""DEDI""")||

---

## Enum ISO20022.Seev009001.DistributionType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ROLL|Int32||XmlEnum("""ROLL""")||
||ONGO|Int32||XmlEnum("""ONGO""")||
||INTE|Int32||XmlEnum("""INTE""")||
||FINL|Int32||XmlEnum("""FINL""")||

---

## Value ISO20022.Seev009001.DistributionTypeFormat7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.DividendRateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TXBL|Int32||XmlEnum("""TXBL""")||

---

## Value ISO20022.Seev009001.DividendTypeFormat9Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Type ISO20022.Seev009001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AgtCANtfctnAdvc|ISO20022.Seev009001.AgentCANotificationAdviceV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AgtCANtfctnAdvc))|

---

## Value ISO20022.Seev009001.DocumentIdentification31


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LkgTp|ISO20022.Seev009001.ProcessingPosition7Choice||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LkgTp))|

---

## Enum ISO20022.Seev009001.DutchAuctionType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNMD|Int32||XmlEnum("""UNMD""")||
||MDFD|Int32||XmlEnum("""MDFD""")||

---

## Value ISO20022.Seev009001.DutchAuctionTypeFormat1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.EUCapitalGain2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||EUSO|Int32||XmlEnum("""EUSO""")||
||EUSI|Int32||XmlEnum("""EUSI""")||

---

## Enum ISO20022.Seev009001.EventCompletenessStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INCO|Int32||XmlEnum("""INCO""")||
||COMP|Int32||XmlEnum("""COMP""")||

---

## Enum ISO20022.Seev009001.EventConfirmationStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UCON|Int32||XmlEnum("""UCON""")||
||CONF|Int32||XmlEnum("""CONF""")||

---

## Enum ISO20022.Seev009001.ExtendedEventType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TMTN|Int32||XmlEnum("""TMTN""")||
||REDW|Int32||XmlEnum("""REDW""")||
||FPAY|Int32||XmlEnum("""FPAY""")||
||CDRD|Int32||XmlEnum("""CDRD""")||

---

## Enum ISO20022.Seev009001.ExtendedOptionFeature2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NSHR|Int32||XmlEnum("""NSHR""")||
||FCPX|Int32||XmlEnum("""FCPX""")||
||FCPF|Int32||XmlEnum("""FCPF""")||
||FCPU|Int32||XmlEnum("""FCPU""")||
||FCPP|Int32||XmlEnum("""FCPP""")||
||DRPX|Int32||XmlEnum("""DRPX""")||
||DRPF|Int32||XmlEnum("""DRPF""")||
||DRPU|Int32||XmlEnum("""DRPU""")||
||FORX|Int32||XmlEnum("""FORX""")||
||FORF|Int32||XmlEnum("""FORF""")||
||FORU|Int32||XmlEnum("""FORU""")||

---

## Value ISO20022.Seev009001.FinancialInstrumentAttributes126


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtrctSz|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|WarrtParity|ISO20022.Seev009001.QuantityToQuantityRatio1||XmlElement()||
|+|NxtFctr|ISO20022.Seev009001.RateFormat12Choice||XmlElement()||
|+|PrvsFctr|ISO20022.Seev009001.RateFormat12Choice||XmlElement()||
|+|PctgOfDebtClm|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|NxtIntrstRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|IntrstRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|ConvsDt|DateTime||XmlElement()||
|+|DtdDt|DateTime||XmlElement()||
|+|PutblDt|DateTime||XmlElement()||
|+|NxtCllblDt|DateTime||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|MtrtyDt|DateTime||XmlElement()||
|+|FltgRateFxgDt|DateTime||XmlElement()||
|+|XpryDt|DateTime||XmlElement()||
|+|NxtCpnDt|DateTime||XmlElement()||
|+|DnmtnCcy|String||XmlElement()||
|+|OptnStyle|ISO20022.Seev009001.OptionStyle8Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Seev009001.ClassificationType32Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Seev009001.InterestComputationMethodFormat4Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Seev009001.MarketIdentification3Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Seev009001.SecurityIdentification19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtrctSz),validElement(MinNmnlQty),validElement(WarrtParity),validElement(NxtFctr),validElement(PrvsFctr),validElement(PctgOfDebtClm),validElement(NxtIntrstRate),validElement(IntrstRate),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3)"""),validElement(OptnStyle),validElement(ClssfctnTp),validElement(DayCntBsis),validElement(PlcOfListg),validElement(FinInstrmId))|

---

## Value ISO20022.Seev009001.FinancialInstrumentAttributes130


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BabyBdDnmtn|Decimal||XmlElement()||
|+|IssePric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
|+|CtrctSz|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|MinMltplQtyToInst|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|MinQtyToInst|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|MinNmnlQty|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
|+|NxtIntrstRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|IntrstRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|NxtFctr|ISO20022.Seev009001.RateFormat12Choice||XmlElement()||
|+|PrvsFctr|ISO20022.Seev009001.RateFormat12Choice||XmlElement()||
|+|ConvsDt|DateTime||XmlElement()||
|+|DtdDt|DateTime||XmlElement()||
|+|PutblDt|DateTime||XmlElement()||
|+|NxtCllblDt|DateTime||XmlElement()||
|+|IsseDt|DateTime||XmlElement()||
|+|MtrtyDt|DateTime||XmlElement()||
|+|FltgRateFxgDt|DateTime||XmlElement()||
|+|NxtCpnDt|DateTime||XmlElement()||
|+|DnmtnCcy|String||XmlElement()||
|+|OptnStyle|ISO20022.Seev009001.OptionStyle8Choice||XmlElement()||
|+|ClssfctnTp|ISO20022.Seev009001.ClassificationType32Choice||XmlElement()||
|+|DayCntBsis|ISO20022.Seev009001.InterestComputationMethodFormat4Choice||XmlElement()||
|+|PlcOfListg|ISO20022.Seev009001.MarketIdentification3Choice||XmlElement()||
|+|FinInstrmId|ISO20022.Seev009001.SecurityIdentification19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IssePric),validElement(CtrctSz),validElement(MinMltplQtyToInst),validElement(MinQtyToInst),validElement(MinNmnlQty),validElement(NxtIntrstRate),validElement(IntrstRate),validElement(NxtFctr),validElement(PrvsFctr),validPattern("""DnmtnCcy""",DnmtnCcy,"""[A-Z]{3,3)"""),validElement(OptnStyle),validElement(ClssfctnTp),validElement(DayCntBsis),validElement(PlcOfListg),validElement(FinInstrmId))|

---

## Value ISO20022.Seev009001.FinancialInstrumentQuantity33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev009001.FinancialInstrumentQuantity34Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|Cd|String||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,Cd,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev009001.FinancialInstrumentQuantity35Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DgtlTknUnit|Decimal||XmlElement()||
|+|Cd|String||XmlElement()||
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
|+|Unit|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(DgtlTknUnit,Cd,AmtsdVal,FaceAmt,Unit))|

---

## Value ISO20022.Seev009001.ForeignExchangeTerms38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3)"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3)"""))|

---

## Value ISO20022.Seev009001.ForeignExchangeTerms39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RsltgAmt|ISO20022.Seev009001.ActiveCurrencyAndAmount||XmlElement()||
|+|XchgRate|Decimal||XmlElement()||
|+|QtdCcy|String||XmlElement()||
|+|UnitCcy|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RsltgAmt),validPattern("""QtdCcy""",QtdCcy,"""[A-Z]{3,3)"""),validPattern("""UnitCcy""",UnitCcy,"""[A-Z]{3,3)"""))|

---

## Enum ISO20022.Seev009001.FractionDispositionType12Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RDUP|Int32||XmlEnum("""RDUP""")||
||RDDN|Int32||XmlEnum("""RDDN""")||

---

## Value ISO20022.Seev009001.FractionDispositionType26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.FractionDispositionType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||RDUP|Int32||XmlEnum("""RDUP""")||
||STAN|Int32||XmlEnum("""STAN""")||
||RDDN|Int32||XmlEnum("""RDDN""")||
||DIST|Int32||XmlEnum("""DIST""")||
||CINL|Int32||XmlEnum("""CINL""")||
||BUYU|Int32||XmlEnum("""BUYU""")||

---

## Value ISO20022.Seev009001.GenericIdentification30


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[a-zA-Z0-9]{4)"""))|

---

## Value ISO20022.Seev009001.GenericIdentification36


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SchmeNm|String||XmlElement()||
|+|Issr|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.GenericIdentification78


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|Tp|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev009001.GrossDividendRateFormat38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|RateTpAndAmtAndRateSts|ISO20022.Seev009001.RateTypeAndAmountAndStatus57||XmlElement()||
|+|AmtAndRateSts|ISO20022.Seev009001.AmountAndRateStatus1||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndAmtAndRateSts),validElement(AmtAndRateSts),validElement(Amt),validChoice(NotSpcfdRate,RateTpAndAmtAndRateSts,AmtAndRateSts,Amt))|

---

## Value ISO20022.Seev009001.GrossDividendRateFormat43Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|RateTpAndAmtAndRateSts|ISO20022.Seev009001.RateTypeAndAmountAndStatus55||XmlElement()||
|+|AmtAndRateSts|ISO20022.Seev009001.AmountAndRateStatus1||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndAmtAndRateSts),validElement(AmtAndRateSts),validElement(Amt),validChoice(NotSpcfdRate,RateTpAndAmtAndRateSts,AmtAndRateSts,Amt))|

---

## Enum ISO20022.Seev009001.GrossDividendRateType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CDFI|Int32||XmlEnum("""CDFI""")||
||UNFR|Int32||XmlEnum("""UNFR""")||
||TXFR|Int32||XmlEnum("""TXFR""")||
||TXDF|Int32||XmlEnum("""TXDF""")||
||TXBL|Int32||XmlEnum("""TXBL""")||
||SOIC|Int32||XmlEnum("""SOIC""")||
||STCG|Int32||XmlEnum("""STCG""")||
||REES|Int32||XmlEnum("""REES""")||
||LTCG|Int32||XmlEnum("""LTCG""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCO|Int32||XmlEnum("""INCO""")||
||FLFR|Int32||XmlEnum("""FLFR""")||
||CAPO|Int32||XmlEnum("""CAPO""")||

---

## Enum ISO20022.Seev009001.GrossDividendRateType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNFR|Int32||XmlEnum("""UNFR""")||
||TXFR|Int32||XmlEnum("""TXFR""")||
||TXDF|Int32||XmlEnum("""TXDF""")||
||TXBL|Int32||XmlEnum("""TXBL""")||
||SOIC|Int32||XmlEnum("""SOIC""")||
||STCG|Int32||XmlEnum("""STCG""")||
||REES|Int32||XmlEnum("""REES""")||
||PAPU|Int32||XmlEnum("""PAPU""")||
||LTCG|Int32||XmlEnum("""LTCG""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCO|Int32||XmlEnum("""INCO""")||
||FLFR|Int32||XmlEnum("""FLFR""")||
||FUPU|Int32||XmlEnum("""FUPU""")||
||CDFI|Int32||XmlEnum("""CDFI""")||
||CAPO|Int32||XmlEnum("""CAPO""")||

---

## Value ISO20022.Seev009001.IdentificationSource3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.IndicativeOrMarketPrice12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MktPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
|+|IndctvPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MktPric),validElement(IndctvPric),validChoice(MktPric,IndctvPric))|

---

## Value ISO20022.Seev009001.InformationTypeFormat4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.InterestComputationMethod2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NARR|Int32||XmlEnum("""NARR""")||
||A014|Int32||XmlEnum("""A014""")||
||A013|Int32||XmlEnum("""A013""")||
||A012|Int32||XmlEnum("""A012""")||
||A011|Int32||XmlEnum("""A011""")||
||A010|Int32||XmlEnum("""A010""")||
||A009|Int32||XmlEnum("""A009""")||
||A008|Int32||XmlEnum("""A008""")||
||A007|Int32||XmlEnum("""A007""")||
||A006|Int32||XmlEnum("""A006""")||
||A005|Int32||XmlEnum("""A005""")||
||A004|Int32||XmlEnum("""A004""")||
||A003|Int32||XmlEnum("""A003""")||
||A002|Int32||XmlEnum("""A002""")||
||A001|Int32||XmlEnum("""A001""")||

---

## Value ISO20022.Seev009001.InterestComputationMethodFormat4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|RateTpAndAmtAndRateSts|ISO20022.Seev009001.RateTypeAndAmountAndStatus24||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndAmtAndRateSts),validElement(Amt),validChoice(NotSpcfdRate,RateTpAndAmtAndRateSts,Amt,Rate))|

---

## Value ISO20022.Seev009001.IntermediateSecuritiesDistributionTypeFormat15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.IntermediateSecurityDistributionType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MRGR|Int32||XmlEnum("""MRGR""")||
||EXOF|Int32||XmlEnum("""EXOF""")||
||BONU|Int32||XmlEnum("""BONU""")||
||SPLF|Int32||XmlEnum("""SPLF""")||
||SOFF|Int32||XmlEnum("""SOFF""")||
||LIQU|Int32||XmlEnum("""LIQU""")||
||INTR|Int32||XmlEnum("""INTR""")||
||DVSE|Int32||XmlEnum("""DVSE""")||
||DVSC|Int32||XmlEnum("""DVSC""")||
||PRIO|Int32||XmlEnum("""PRIO""")||
||EXRI|Int32||XmlEnum("""EXRI""")||
||DVOP|Int32||XmlEnum("""DVOP""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||DRIP|Int32||XmlEnum("""DRIP""")||
||BIDS|Int32||XmlEnum("""BIDS""")||

---

## Enum ISO20022.Seev009001.LotteryType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SUPP|Int32||XmlEnum("""SUPP""")||
||ORIG|Int32||XmlEnum("""ORIG""")||

---

## Value ISO20022.Seev009001.LotteryTypeFormat4Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.MarketIdentification3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|MktIdrCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""MktIdrCd""",MktIdrCd,"""[A-Z0-9]{4,4)"""),validChoice(Desc,MktIdrCd))|

---

## Value ISO20022.Seev009001.NameAndAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Adr|ISO20022.Seev009001.PostalAddress1||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Adr))|

---

## Enum ISO20022.Seev009001.NamePrefix1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||MADM|Int32||XmlEnum("""MADM""")||
||MISS|Int32||XmlEnum("""MISS""")||
||MIST|Int32||XmlEnum("""MIST""")||
||DOCT|Int32||XmlEnum("""DOCT""")||

---

## Value ISO20022.Seev009001.NetDividendRateFormat38Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|RateTpAndAmtAndRateSts|ISO20022.Seev009001.RateTypeAndAmountAndStatus56||XmlElement()||
|+|AmtAndRateSts|ISO20022.Seev009001.AmountAndRateStatus1||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndAmtAndRateSts),validElement(AmtAndRateSts),validElement(Amt),validChoice(NotSpcfdRate,RateTpAndAmtAndRateSts,AmtAndRateSts,Amt))|

---

## Value ISO20022.Seev009001.NetDividendRateFormat39Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|RateTpAndAmtAndRateSts|ISO20022.Seev009001.RateTypeAndAmountAndStatus58||XmlElement()||
|+|AmtAndRateSts|ISO20022.Seev009001.AmountAndRateStatus1||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndAmtAndRateSts),validElement(AmtAndRateSts),validElement(Amt),validChoice(NotSpcfdRate,RateTpAndAmtAndRateSts,AmtAndRateSts,Amt))|

---

## Enum ISO20022.Seev009001.NetDividendRateType6Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNFR|Int32||XmlEnum("""UNFR""")||
||TXFR|Int32||XmlEnum("""TXFR""")||
||TXDF|Int32||XmlEnum("""TXDF""")||
||TXBL|Int32||XmlEnum("""TXBL""")||
||SOIC|Int32||XmlEnum("""SOIC""")||
||REES|Int32||XmlEnum("""REES""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCO|Int32||XmlEnum("""INCO""")||
||FLFR|Int32||XmlEnum("""FLFR""")||
||CDFI|Int32||XmlEnum("""CDFI""")||
||CAPO|Int32||XmlEnum("""CAPO""")||

---

## Enum ISO20022.Seev009001.NetDividendRateType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REES|Int32||XmlEnum("""REES""")||
||PAPU|Int32||XmlEnum("""PAPU""")||
||UNFR|Int32||XmlEnum("""UNFR""")||
||TXFR|Int32||XmlEnum("""TXFR""")||
||TXDF|Int32||XmlEnum("""TXDF""")||
||TXBL|Int32||XmlEnum("""TXBL""")||
||SOIC|Int32||XmlEnum("""SOIC""")||
||INTR|Int32||XmlEnum("""INTR""")||
||INCO|Int32||XmlEnum("""INCO""")||
||FLFR|Int32||XmlEnum("""FLFR""")||
||FUPU|Int32||XmlEnum("""FUPU""")||
||CDFI|Int32||XmlEnum("""CDFI""")||
||CAPO|Int32||XmlEnum("""CAPO""")||

---

## Enum ISO20022.Seev009001.NewSecuritiesIssuanceType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REFU|Int32||XmlEnum("""REFU""")||
||NREF|Int32||XmlEnum("""NREF""")||
||UKWN|Int32||XmlEnum("""UKWN""")||
||NDEF|Int32||XmlEnum("""NDEF""")||
||NEIS|Int32||XmlEnum("""NEIS""")||
||EXIS|Int32||XmlEnum("""EXIS""")||
||DEFE|Int32||XmlEnum("""DEFE""")||

---

## Enum ISO20022.Seev009001.NonEligibleProceedsIndicator2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NELS|Int32||XmlEnum("""NELS""")||
||ONEL|Int32||XmlEnum("""ONEL""")||
||ACLI|Int32||XmlEnum("""ACLI""")||
||NELC|Int32||XmlEnum("""NELC""")||

---

## Value ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.OfferType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ACPR|Int32||XmlEnum("""ACPR""")||
||SQUE|Int32||XmlEnum("""SQUE""")||
||ERUN|Int32||XmlEnum("""ERUN""")||
||PART|Int32||XmlEnum("""PART""")||
||FCFS|Int32||XmlEnum("""FCFS""")||
||FINL|Int32||XmlEnum("""FINL""")||
||NDIS|Int32||XmlEnum("""NDIS""")||
||DISS|Int32||XmlEnum("""DISS""")||

---

## Value ISO20022.Seev009001.OfferTypeFormat14Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.OptionAvailabilityStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CANC|Int32||XmlEnum("""CANC""")||
||INTV|Int32||XmlEnum("""INTV""")||

---

## Value ISO20022.Seev009001.OptionAvailabilityStatus3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.OptionFeatures13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RNET|Int32||XmlEnum("""RNET""")||
||RGRS|Int32||XmlEnum("""RGRS""")||
||SHAR|Int32||XmlEnum("""SHAR""")||
||QCAS|Int32||XmlEnum("""QCAS""")||
||VVPR|Int32||XmlEnum("""VVPR""")||
||PROR|Int32||XmlEnum("""PROR""")||
||PINS|Int32||XmlEnum("""PINS""")||
||CAOS|Int32||XmlEnum("""CAOS""")||
||OPLF|Int32||XmlEnum("""OPLF""")||
||NOSE|Int32||XmlEnum("""NOSE""")||
||MAXS|Int32||XmlEnum("""MAXS""")||
||MAXC|Int32||XmlEnum("""MAXC""")||
||COND|Int32||XmlEnum("""COND""")||
||BOIS|Int32||XmlEnum("""BOIS""")||
||ASVO|Int32||XmlEnum("""ASVO""")||

---

## Value ISO20022.Seev009001.OptionFeaturesFormat28Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.OptionStyle2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EURO|Int32||XmlEnum("""EURO""")||
||AMER|Int32||XmlEnum("""AMER""")||

---

## Value ISO20022.Seev009001.OptionStyle8Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.OriginalAndCurrentQuantities1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtsdVal|Decimal||XmlElement()||
|+|FaceAmt|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.OtherIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Tp|ISO20022.Seev009001.IdentificationSource3Choice||XmlElement()||
|+|Sfx|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Seev009001.Pagination1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastPgInd|String||XmlElement()||
|+|PgNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""PgNb""",PgNb,"""[0-9]{1,5)"""))|

---

## Value ISO20022.Seev009001.PartyIdentification127Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrtryId|ISO20022.Seev009001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(PrtryId,AnyBIC))|

---

## Value ISO20022.Seev009001.PartyIdentification129Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LEI|String||XmlElement()||
|+|NmAndAdr|ISO20022.Seev009001.NameAndAddress5||XmlElement()||
|+|PrtryId|ISO20022.Seev009001.GenericIdentification36||XmlElement()||
|+|AnyBIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18)[0-9]{2,2)"""),validElement(NmAndAdr),validElement(PrtryId),validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""),validChoice(LEI,NmAndAdr,PrtryId,AnyBIC))|

---

## Value ISO20022.Seev009001.PartyIdentification289


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CtctPrsnAdr|ISO20022.Seev009001.PostalAddress1||XmlElement()||
|+|CtctPrsn|ISO20022.Seev009001.ContactIdentification1||XmlElement()||
|+|PtyId|ISO20022.Seev009001.PartyIdentification129Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CtctPrsnAdr),validElement(CtctPrsn),validElement(PtyId))|

---

## Value ISO20022.Seev009001.PercentagePrice2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PricVal|Decimal||XmlElement()||
|+|PctgPricTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.Period11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|EndDt|ISO20022.Seev009001.DateFormat45Choice||XmlElement()||
|+|StartDt|ISO20022.Seev009001.DateFormat45Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(EndDt),validElement(StartDt))|

---

## Value ISO20022.Seev009001.Period6Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrdCd|String||XmlElement()||
|+|Prd|ISO20022.Seev009001.Period11||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prd),validChoice(PrdCd,Prd))|

---

## Value ISO20022.Seev009001.PostalAddress1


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
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validListMax("""AdrLine""",AdrLine,5))|

---

## Enum ISO20022.Seev009001.PriceCalculationMethod1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||AVCL|Int32||XmlEnum("""AVCL""")||
||NAVA|Int32||XmlEnum("""NAVA""")||
||MIMP|Int32||XmlEnum("""MIMP""")||
||NAVF|Int32||XmlEnum("""NAVF""")||
||VWAP|Int32||XmlEnum("""VWAP""")||

---

## Value ISO20022.Seev009001.PriceCalculationMethod2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.PriceDetails39


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RedPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
|+|CshInLieuOfShrPric|ISO20022.Seev009001.PriceFormat74Choice||XmlElement()||
|+|GncCshPricRcvdPerPdct|ISO20022.Seev009001.PriceFormat72Choice||XmlElement()||
|+|GncCshPricPdPerPdct|ISO20022.Seev009001.PriceFormat73Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RedPric),validElement(CshInLieuOfShrPric),validElement(GncCshPricRcvdPerPdct),validElement(GncCshPricPdPerPdct))|

---

## Value ISO20022.Seev009001.PriceFormat46Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev009001.AmountPrice2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPric),validChoice(NotSpcfdPric,AmtPric))|

---

## Value ISO20022.Seev009001.PriceFormat61Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev009001.AmountPrice6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPric),validChoice(NotSpcfdPric,AmtPric))|

---

## Value ISO20022.Seev009001.PriceFormat72Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndxPts|Decimal||XmlElement()||
|+|AmtPricPerAmt|ISO20022.Seev009001.AmountPricePerAmount2||XmlElement()||
|+|AmtPricPerFinInstrmQty|ISO20022.Seev009001.AmountPricePerFinancialInstrumentQuantity10||XmlElement()||
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev009001.AmountPrice3||XmlElement()||
|+|PctgPric|ISO20022.Seev009001.PercentagePrice2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPricPerAmt),validElement(AmtPricPerFinInstrmQty),validElement(AmtPric),validElement(PctgPric),validChoice(IndxPts,AmtPricPerAmt,AmtPricPerFinInstrmQty,NotSpcfdPric,AmtPric,PctgPric))|

---

## Value ISO20022.Seev009001.PriceFormat73Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndxPts|Decimal||XmlElement()||
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev009001.AmountPrice3||XmlElement()||
|+|PctgPric|ISO20022.Seev009001.PercentagePrice2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPric),validElement(PctgPric),validChoice(IndxPts,NotSpcfdPric,AmtPric,PctgPric))|

---

## Value ISO20022.Seev009001.PriceFormat74Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdPric|String||XmlElement()||
|+|AmtPric|ISO20022.Seev009001.AmountPrice3||XmlElement()||
|+|PctgPric|ISO20022.Seev009001.PercentagePrice2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtPric),validElement(PctgPric),validChoice(NotSpcfdPric,AmtPric,PctgPric))|

---

## Enum ISO20022.Seev009001.PriceRateType3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||YIEL|Int32||XmlEnum("""YIEL""")||
||PRCT|Int32||XmlEnum("""PRCT""")||
||PREM|Int32||XmlEnum("""PREM""")||
||DISC|Int32||XmlEnum("""DISC""")||

---

## Enum ISO20022.Seev009001.PriceValueType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Enum ISO20022.Seev009001.PriceValueType8Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NILP|Int32||XmlEnum("""NILP""")||
||UKWN|Int32||XmlEnum("""UKWN""")||
||UNSP|Int32||XmlEnum("""UNSP""")||
||TBSP|Int32||XmlEnum("""TBSP""")||

---

## Enum ISO20022.Seev009001.ProcessingPosition3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INFO|Int32||XmlEnum("""INFO""")||
||BEFO|Int32||XmlEnum("""BEFO""")||
||WITH|Int32||XmlEnum("""WITH""")||
||AFTE|Int32||XmlEnum("""AFTE""")||

---

## Value ISO20022.Seev009001.ProcessingPosition7Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.ProrationBelowMinimumQuantity1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||REJT|Int32||XmlEnum("""REJT""")||
||MILT|Int32||XmlEnum("""MILT""")||
||MIEX|Int32||XmlEnum("""MIEX""")||
||FULL|Int32||XmlEnum("""FULL""")||

---

## Value ISO20022.Seev009001.ProrationBelowMinimumQuantity2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.ProrationReturnQuantityTreatment1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||REJT|Int32||XmlEnum("""REJT""")||
||ADJT|Int32||XmlEnum("""ADJT""")||
||ACPT|Int32||XmlEnum("""ACPT""")||

---

## Enum ISO20022.Seev009001.Quantity4Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||ANYA|Int32||XmlEnum("""ANYA""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev009001.Quantity51Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OrgnlAndCurFace|ISO20022.Seev009001.OriginalAndCurrentQuantities1||XmlElement()||
|+|Qty|ISO20022.Seev009001.FinancialInstrumentQuantity33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(OrgnlAndCurFace),validElement(Qty),validChoice(OrgnlAndCurFace,Qty))|

---

## Enum ISO20022.Seev009001.Quantity5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev009001.QuantityToQuantityRatio1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Qty2|Decimal||XmlElement()||
|+|Qty1|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.Rate44


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PrncpleRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|DmdRate|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat61Choice>||XmlElement()||
|+|EqulstnRate|ISO20022.Seev009001.RateAndAmountFormat42Choice||XmlElement()||
|+|TaxRclmRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|TaxOnPrfts|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|TaxOnIncm|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
|+|TaxCdtRate|ISO20022.Seev009001.RateFormat26Choice||XmlElement()||
|+|SlctnFeeRate|ISO20022.Seev009001.SolicitationFeeRateFormat11Choice||XmlElement()||
|+|AplblRate|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|NetDstrbtnRate|global::System.Collections.Generic.List<ISO20022.Seev009001.NetDividendRateFormat39Choice>||XmlElement()||
|+|ThrdPtyIncntivRate|ISO20022.Seev009001.RateFormat26Choice||XmlElement()||
|+|FsclStmp|ISO20022.Seev009001.RateFormat24Choice||XmlElement()||
|+|EarlySlctnFeeRate|ISO20022.Seev009001.SolicitationFeeRateFormat11Choice||XmlElement()||
|+|ChrgsFees|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
|+|ScndLvlTax|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat56Choice>||XmlElement()||
|+|WhldgTaxRate|global::System.Collections.Generic.List<ISO20022.Seev009001.RateAndAmountFormat56Choice>||XmlElement()||
|+|GrssIntrstRateUsdForPmt|global::System.Collections.Generic.List<ISO20022.Seev009001.InterestRateUsedForPaymentFormat11Choice>||XmlElement()||
|+|GrssDstrbtnRate|global::System.Collections.Generic.List<ISO20022.Seev009001.GrossDividendRateFormat38Choice>||XmlElement()||
|+|AddtlTax|ISO20022.Seev009001.RateAndAmountFormat57Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrncpleRate),validList("""DmdRate""",DmdRate),validElement(DmdRate),validElement(EqulstnRate),validElement(TaxRclmRate),validElement(TaxOnPrfts),validElement(TaxOnIncm),validElement(TaxCdtRate),validElement(SlctnFeeRate),validElement(AplblRate),validList("""NetDstrbtnRate""",NetDstrbtnRate),validElement(NetDstrbtnRate),validElement(ThrdPtyIncntivRate),validElement(FsclStmp),validElement(EarlySlctnFeeRate),validElement(ChrgsFees),validList("""ScndLvlTax""",ScndLvlTax),validElement(ScndLvlTax),validList("""WhldgTaxRate""",WhldgTaxRate),validElement(WhldgTaxRate),validList("""GrssIntrstRateUsdForPmt""",GrssIntrstRateUsdForPmt),validElement(GrssIntrstRateUsdForPmt),validList("""GrssDstrbtnRate""",GrssDstrbtnRate),validElement(GrssDstrbtnRate),validElement(AddtlTax))|

---

## Value ISO20022.Seev009001.RateAndAmountFormat42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(NotSpcfdRate,Amt))|

---

## Value ISO20022.Seev009001.RateAndAmountFormat56Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateTpAndRate|ISO20022.Seev009001.RateTypeAndPercentageRate12||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|NotSpcfdRate|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndRate),validElement(Amt),validChoice(RateTpAndRate,Amt,NotSpcfdRate,Rate))|

---

## Value ISO20022.Seev009001.RateAndAmountFormat57Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|NotSpcfdRate|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,NotSpcfdRate,Rate))|

---

## Value ISO20022.Seev009001.RateAndAmountFormat58Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndxPts|Decimal||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|NotSpcfdRate|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(IndxPts,Amt,NotSpcfdRate,Rate))|

---

## Value ISO20022.Seev009001.RateAndAmountFormat59Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(Amt,Rate))|

---

## Value ISO20022.Seev009001.RateAndAmountFormat61Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateTpAndRate|ISO20022.Seev009001.RateTypeAndPercentageRate14||XmlElement()||
|+|RateTpAndAmtAndRateSts|ISO20022.Seev009001.RateTypeAndAmountAndStatus37||XmlElement()||
|+|NotSpcfdRate|String||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTpAndRate),validElement(RateTpAndAmtAndRateSts),validElement(Amt),validChoice(RateTpAndRate,RateTpAndAmtAndRateSts,NotSpcfdRate,Amt,Rate))|

---

## Value ISO20022.Seev009001.RateFormat12Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(NotSpcfdRate,Rate))|

---

## Value ISO20022.Seev009001.RateFormat24Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(NotSpcfdRate,Rate))|

---

## Value ISO20022.Seev009001.RateFormat25Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(NotSpcfdRate,Rate))|

---

## Value ISO20022.Seev009001.RateFormat26Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validChoice(NotSpcfdRate,Amt,Rate))|

---

## Enum ISO20022.Seev009001.RateStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||INDI|Int32||XmlEnum("""INDI""")||
||ACTU|Int32||XmlEnum("""ACTU""")||

---

## Value ISO20022.Seev009001.RateStatus3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.RateType10Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||
||ANYA|Int32||XmlEnum("""ANYA""")||

---

## Enum ISO20022.Seev009001.RateType13Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NILP|Int32||XmlEnum("""NILP""")||
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev009001.RateType33Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.RateType36Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.RateType42Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.RateType5Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev009001.RateType76Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.RateType77Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.RateType78Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.RateType79Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.RateType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||USCD|Int32||XmlEnum("""USCD""")||
||SCHD|Int32||XmlEnum("""SCHD""")||

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus24


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType33Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType36Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus37


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.DeemedRateType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus55


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType76Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus56


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType77Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus57


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType78Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndAmountAndStatus58


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RateSts|ISO20022.Seev009001.RateStatus3Choice||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType79Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateSts),validElement(Amt),validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndPercentageRate12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|RateTp|ISO20022.Seev009001.RateType42Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTp))|

---

## Value ISO20022.Seev009001.RateTypeAndPercentageRate14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rate|Decimal||XmlElement()||
|+|RateTp|ISO20022.Seev009001.DeemedRateType1Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RateTp))|

---

## Enum ISO20022.Seev009001.RateValueType7Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UKWN|Int32||XmlEnum("""UKWN""")||

---

## Value ISO20022.Seev009001.RatioFormat17Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmtToAmt|ISO20022.Seev009001.AmountToAmountRatio2||XmlElement()||
|+|NotSpcfdRate|String||XmlElement()||
|+|QtyToQty|ISO20022.Seev009001.QuantityToQuantityRatio1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmtToAmt),validElement(QtyToQty),validChoice(AmtToAmt,NotSpcfdRate,QtyToQty))|

---

## Value ISO20022.Seev009001.RatioFormat18Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|QtyToAmt|ISO20022.Seev009001.AmountAndQuantityRatio4||XmlElement()||
|+|AmtToQty|ISO20022.Seev009001.AmountAndQuantityRatio4||XmlElement()||
|+|AmtToAmt|ISO20022.Seev009001.AmountToAmountRatio2||XmlElement()||
|+|NotSpcfdRate|String||XmlElement()||
|+|QtyToQty|ISO20022.Seev009001.QuantityToQuantityRatio1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(QtyToAmt),validElement(AmtToQty),validElement(AmtToAmt),validElement(QtyToQty),validChoice(QtyToAmt,AmtToQty,AmtToAmt,NotSpcfdRate,QtyToQty))|

---

## Enum ISO20022.Seev009001.RedemptionAnnouncementNoticeType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||UNVL|Int32||XmlEnum("""UNVL""")||
||DEPT|Int32||XmlEnum("""DEPT""")||

---

## Enum ISO20022.Seev009001.ReinvestmentIncomeClassification2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||STCG|Int32||XmlEnum("""STCG""")||
||ROCA|Int32||XmlEnum("""ROCA""")||
||PRPL|Int32||XmlEnum("""PRPL""")||
||LTCG|Int32||XmlEnum("""LTCG""")||
||INTR|Int32||XmlEnum("""INTR""")||
||CDPS|Int32||XmlEnum("""CDPS""")||
||DVCA|Int32||XmlEnum("""DVCA""")||
||CAPG|Int32||XmlEnum("""CAPG""")||

---

## Value ISO20022.Seev009001.RenounceableEntitlementStatusTypeFormat3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Enum ISO20022.Seev009001.RenounceableStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||RENO|Int32||XmlEnum("""RENO""")||
||NREN|Int32||XmlEnum("""NREN""")||

---

## Enum ISO20022.Seev009001.SafekeepingPlace1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||
||NCSD|Int32||XmlEnum("""NCSD""")||
||ICSD|Int32||XmlEnum("""ICSD""")||
||CUST|Int32||XmlEnum("""CUST""")||

---

## Enum ISO20022.Seev009001.SafekeepingPlace3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||SHHE|Int32||XmlEnum("""SHHE""")||

---

## Value ISO20022.Seev009001.SafekeepingPlaceFormat41Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification78||XmlElement()||
|+|TpAndId|ISO20022.Seev009001.SafekeepingPlaceTypeAndIdentification1||XmlElement()||
|+|DgtlLdgrId|String||XmlElement()||
|+|Ctry|String||XmlElement()||
|+|Id|ISO20022.Seev009001.SafekeepingPlaceTypeAndText8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validElement(TpAndId),validPattern("""DgtlLdgrId""",DgtlLdgrId,"""[1-9B-DF-HJ-NP-TV-XZ][0-9B-DF-HJ-NP-TV-XZ]{8,8)"""),validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validElement(Id),validChoice(Prtry,TpAndId,DgtlLdgrId,Ctry,Id))|

---

## Value ISO20022.Seev009001.SafekeepingPlaceTypeAndIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Id""",Id,"""[A-Z0-9]{4,4)[A-Z]{2,2)[A-Z0-9]{2,2)([A-Z0-9]{3,3)){0,1)"""))|

---

## Value ISO20022.Seev009001.SafekeepingPlaceTypeAndText8


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
|+|SfkpgPlcTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Seev009001.SecuritiesOption114


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RinvstmtIncmClssfctn|String||XmlElement()||
|+|ChrgInd|String||XmlElement()||
|+|RndgFctr|Decimal||XmlElement()||
|+|EstmtdPricInd|String||XmlElement()||
|+|PricBsis|String||XmlElement()||
|+|PricDtls|ISO20022.Seev009001.CorporateActionPrice82||XmlElement()||
|+|RateDtls|ISO20022.Seev009001.CorporateActionRate129||XmlElement()||
|+|DtDtls|ISO20022.Seev009001.SecurityDate20||XmlElement()||
|+|TradgPrd|ISO20022.Seev009001.Period6Choice||XmlElement()||
|+|CcyOptn|String||XmlElement()||
|+|FrctnDspstn|ISO20022.Seev009001.FractionDispositionType26Choice||XmlElement()||
|+|CtryOfIncmSrc|String||XmlElement()||
|+|SfkpgPlc|ISO20022.Seev009001.SafekeepingPlaceFormat41Choice||XmlElement()||
|+|EntitldQty|ISO20022.Seev009001.Quantity51Choice||XmlElement()||
|+|XmptnTp|global::System.Collections.Generic.List<ISO20022.Seev009001.GenericIdentification30>||XmlElement()||
|+|OthrIncmTp|global::System.Collections.Generic.List<ISO20022.Seev009001.GenericIdentification30>||XmlElement()||
|+|IncmTp|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|NewSctiesIssncInd|String||XmlElement()||
|+|NonElgblPrcdsInd|ISO20022.Seev009001.NonEligibleProceedsIndicator5Choice||XmlElement()||
|+|TempFinInstrmInd|ISO20022.Seev009001.TemporaryFinancialInstrumentIndicator3Choice||XmlElement()||
|+|CdtDbtInd|String||XmlElement()||
|+|SctyDtls|ISO20022.Seev009001.FinancialInstrumentAttributes130||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricDtls),validElement(RateDtls),validElement(DtDtls),validElement(TradgPrd),validPattern("""CcyOptn""",CcyOptn,"""[A-Z]{3,3)"""),validElement(FrctnDspstn),validPattern("""CtryOfIncmSrc""",CtryOfIncmSrc,"""[A-Z]{2,2)"""),validElement(SfkpgPlc),validElement(EntitldQty),validList("""XmptnTp""",XmptnTp),validElement(XmptnTp),validList("""OthrIncmTp""",OthrIncmTp),validElement(OthrIncmTp),validElement(IncmTp),validElement(NonElgblPrcdsInd),validElement(TempFinInstrmInd),validElement(SctyDtls))|

---

## Value ISO20022.Seev009001.SecuritiesOption81


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BckEndOddLotQty|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|FrntEndOddLotQty|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|NewDnmtnQty|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|NewBrdLotQty|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|MinMltplQtyToInst|ISO20022.Seev009001.FinancialInstrumentQuantity35Choice||XmlElement()||
|+|MinQtyToInst|ISO20022.Seev009001.FinancialInstrumentQuantity34Choice||XmlElement()||
|+|MaxQtyToInst|ISO20022.Seev009001.FinancialInstrumentQuantity34Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BckEndOddLotQty),validElement(FrntEndOddLotQty),validElement(NewDnmtnQty),validElement(NewBrdLotQty),validElement(MinMltplQtyToInst),validElement(MinQtyToInst),validElement(MaxQtyToInst))|

---

## Value ISO20022.Seev009001.SecurityDate20


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|LastTradgDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|PrpssDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|EarlstPmtDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|DvddRnkgDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|AvlblDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
|+|PmtDt|ISO20022.Seev009001.DateFormat30Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(LastTradgDt),validElement(PrpssDt),validElement(EarlstPmtDt),validElement(DvddRnkgDt),validElement(AvlblDt),validElement(PmtDt))|

---

## Value ISO20022.Seev009001.SecurityIdentification19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|OthrId|global::System.Collections.Generic.List<ISO20022.Seev009001.OtherIdentification1>||XmlElement()||
|+|ISIN|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""OthrId""",OthrId),validElement(OthrId),validPattern("""ISIN""",ISIN,"""[A-Z]{2,2)[A-Z0-9]{9,9)[0-9]{1,1)"""))|

---

## Value ISO20022.Seev009001.SolicitationFeeRateFormat11Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NotSpcfdRate|String||XmlElement()||
|+|Amt|ISO20022.Seev009001.ActiveCurrencyAnd13DecimalAmount||XmlElement()||
|+|AmtToQty|ISO20022.Seev009001.AmountAndQuantityRatio4||XmlElement()||
|+|Rate|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Amt),validElement(AmtToQty),validChoice(NotSpcfdRate,Amt,AmtToQty,Rate))|

---

## Value ISO20022.Seev009001.TaxCategory1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|Desc|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2)"""),validPattern("""Id""",Id,"""[0-9]{1,2)"""))|

---

## Value ISO20022.Seev009001.TaxableIncomePerShareCalculatedFormat3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|Cd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,Cd))|

---

## Value ISO20022.Seev009001.TemporaryFinancialInstrumentIndicator3Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|ISO20022.Seev009001.GenericIdentification30||XmlElement()||
|+|TempInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prtry),validChoice(Prtry,TempInd))|

---

## Value ISO20022.Seev009001.UpdatedAdditionalInformation19


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,2)"""))|

---

## Value ISO20022.Seev009001.UpdatedAdditionalInformation21


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlInf|global::System.Collections.Generic.List<String>||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""AddtlInf""",AddtlInf),validPattern("""Lang""",Lang,"""[a-z]{2,2)"""))|

---

## Value ISO20022.Seev009001.UpdatedURLlnformation6


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|URLAdr|String||XmlElement()||
|+|Lang|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Lang""",Lang,"""[a-z]{2,2)"""))|

---

## Enum ISO20022.Seev009001.WithholdingTaxRateType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||NRAT|Int32||XmlEnum("""NRAT""")||
||FTCA|Int32||XmlEnum("""FTCA""")||
||BWIT|Int32||XmlEnum("""BWIT""")||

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

