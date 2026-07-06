# auth
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth.Document {
        # InfReqOpng  : ISO20022.Auth001001.InformationRequestOpeningV02
        # InfReqRspn  : ISO20022.Auth002001.InformationRequestResponseV02
        # InfReqStsChngNtfctn  : ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01
        # MnyMktScrdMktSttstclRpt  : ISO20022.Auth012001.MoneyMarketSecuredMarketStatisticalReportV02
        # MnyMktUscrdMktSttstclRpt  : ISO20022.Auth013001.MoneyMarketUnsecuredMarketStatisticalReportV02
        # MnyMktFXSwpsSttstclRpt  : ISO20022.Auth014001.MoneyMarketForeignExchangeSwapsStatisticalReportV02
        # MnyMktOvrnghtIndxSwpsSttstclRpt  : ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02
        # FinInstrmRptgTxRpt  : ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03
        # FinInstrmRptgRefDataRpt  : ISO20022.Auth017001.FinancialInstrumentReportingReferenceDataReportV02
        # CtrctRegnReq  : ISO20022.Auth018001.ContractRegistrationRequestV04
        # CtrctRegnConf  : ISO20022.Auth019001.ContractRegistrationConfirmationV04
        # CtrctRegnClsrReq  : ISO20022.Auth020001.ContractRegistrationClosureRequestV04
        # CtrctRegnAmdmntReq  : ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04
        # CtrctRegnStmt  : ISO20022.Auth022001.ContractRegistrationStatementV04
        # CtrctRegnStmtReq  : ISO20022.Auth023001.ContractRegistrationStatementRequestV04
        # PmtRgltryInfNtfctn  : ISO20022.Auth024001.PaymentRegulatoryInformationNotificationV04
        # CcyCtrlSpprtgDocDlvry  : ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04
        # CcyCtrlReqOrLttr  : ISO20022.Auth026001.CurrencyControlRequestOrLetterV04
        # CcyCtrlStsAdvc  : ISO20022.Auth027001.CurrencyControlStatusAdviceV04
        # MnyMktSttstclRptStsAdvc  : ISO20022.Auth028001.MoneyMarketStatisticalReportStatusAdviceV01
        # DerivsTradRptQry  : ISO20022.Auth029001.DerivativesTradeReportQueryV05
        # DerivsTradRpt  : ISO20022.Auth030001.DerivativesTradeReportV04
        # FinInstrmRptgStsAdvc  : ISO20022.Auth031001.FinancialInstrumentReportingStatusAdviceV01
        # FinInstrmRptgEqtyTrnsprncyDataRpt  : ISO20022.Auth032001.FinancialInstrumentReportingEquityTransparencyDataReportV01
        # FinInstrmRptgNonEqtyTrnsprncyDataRpt  : ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03
        # InvcTaxRpt  : ISO20022.Auth034001.InvoiceTaxReportV01
        # FinInstrmRptgTradgVolCapDataRpt  : ISO20022.Auth035001.FinancialInstrumentReportingTradingVolumeCapDataReportV01
        # FinInstrmRptgRefDataDltaRpt  : ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03
        # InvcTaxRptStsAdvc  : ISO20022.Auth038001.InvoiceTaxReportStatusAdviceV01
        # FinInstrmRptgNonWorkgDayRpt  : ISO20022.Auth039001.FinancialInstrumentReportingNonWorkingDayReportV01
        # FinInstrmRptgEqtyTradgActvtyRpt  : ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01
        # FinInstrmRptgNonEqtyTradgActvtyRpt  : ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01
        # FinInstrmRptgInvldRefDataRpt  : ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02
        # FinInstrmRptgRefDataIndxRpt  : ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01
        # FinInstrmRptgEqtyTradgActvtyRslt  : ISO20022.Auth044001.FinancialInstrumentReportingEquityTradingActivityResultV02
        # FinInstrmRptgNonEqtyTradgActvtyRslt  : ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03
        # FinInstrmRptgCtryCdRpt  : ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01
        # FinInstrmRptgCcyCdRpt  : ISO20022.Auth048001.FinancialInstrumentReportingCurrencyCodeReportV01
        # FinInstrmRptgMktIdCdRpt  : ISO20022.Auth049001.FinancialInstrumentReportingMarketIdentificationCodeReportV02
        # FinInstrmRptgInstrmClssfctnRpt  : ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01
        # SctiesFincgRptgTxRpt  : ISO20022.Auth052001.SecuritiesFinancingReportingTransactionReportV02
        # FinInstrmRptgTradgVolCapRsltRpt  : ISO20022.Auth053001.FinancialInstrumentReportingTradingVolumeCapResultReportV01
        # CCPClrMmbRpt  : ISO20022.Auth054001.CCPClearingMemberReportV01
        # CCPMmbRqrmntsRpt  : ISO20022.Auth055001.CCPMemberRequirementsReportV01
        # CCPMmbOblgtnsRpt  : ISO20022.Auth056001.CCPMemberObligationsReportV01
        # CCPPrtflStrssTstgDefRpt  : ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02
        # CCPPrtflStrssTstgRsltRpt  : ISO20022.Auth058001.CCPPortfolioStressTestingResultReportV01
        # CCPIncmStmtAndCptlAdqcyRpt  : ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02
        # CCPDalyCshFlowsRpt  : ISO20022.Auth060001.CCPDailyCashFlowsReportV02
        # CCPInvstmtsRpt  : ISO20022.Auth061001.CCPInvestmentsReportV02
        # CCPLqdtyStrssTstgDefRpt  : ISO20022.Auth062001.CCPLiquidityStressTestingDefinitionReportV01
        # CCPLqdtyStrssTstgRsltRpt  : ISO20022.Auth063001.CCPLiquidityStressTestingResultReportV01
        # CCPAvlblFinRsrcsRpt  : ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02
        # CCPBckTstgDefRpt  : ISO20022.Auth065001.CCPBackTestingDefinitionReportV01
        # CCPBckTstgRsltRpt  : ISO20022.Auth066001.CCPBackTestingResultReportV01
        # CCPCollRpt  : ISO20022.Auth067001.CCPCollateralReportV01
        # CCPAcctPosRpt  : ISO20022.Auth068001.CCPAccountPositionReportV01
        # CCPClrdPdctRpt  : ISO20022.Auth069001.CCPClearedProductReportV02
        # SctiesFincgRptgTxMrgnDataRpt  : ISO20022.Auth070001.SecuritiesFinancingReportingTransactionMarginDataReportV02
        # SctiesFincgRptgTxReusdCollDataRpt  : ISO20022.Auth071001.SecuritiesFinancingReportingTransactionReusedCollateralDataReportV02
        # SttlmIntlrRpt  : ISO20022.Auth072001.SettlementInternaliserReportV01
        # FinSprvsdPtyIdntyRpt  : ISO20022.Auth076001.FinancialSupervisedPartyIdentityReportV01
        # FinBchmkRpt  : ISO20022.Auth077001.FinancialBenchmarkReportV01
        # SctiesFincgRptgPairgReq  : ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02
        # SctiesFincgRptgTxStatRpt  : ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02
        # SctiesFincgRptgRcncltnStsAdvc  : ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02
        # SctiesFincgRptgMssngCollReq  : ISO20022.Auth083001.SecuritiesFinancingReportingMissingCollateralRequestV02
        # SctiesFincgRptgTxStsAdvc  : ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02
        # SctiesFincgRptgMrgnDataTxStatRpt  : ISO20022.Auth085001.SecuritiesFinancingReportingMarginDataTransactionStateReportV02
        # SctiesFincgRptgReusdCollDataTxStatRpt  : ISO20022.Auth086001.SecuritiesFinancingReportingReusedCollateralDataTransactionStateReportV02
        # DerivsTradPosSetRpt  : ISO20022.Auth090001.DerivativesTradePositionSetReportV02
        # DerivsTradRcncltnSttstclRpt  : ISO20022.Auth091001.DerivativesTradeReconciliationStatisticalReportV03
        # DerivsTradRjctnSttstclRpt  : ISO20022.Auth092001.DerivativesTradeRejectionStatisticalReportV04
        # SctiesFincgRptgTxQry  : ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02
        # SttlmFlsMnthlyRpt  : ISO20022.Auth100001.SettlementFailsMonthlyReportV01
        # SttlmFlsAnlRpt  : ISO20022.Auth101001.SettlementFailsAnnualReportV01
        # FinInstrmRptgCxlRpt  : ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01
        # SctiesFincgRptgPosSetRpt  : ISO20022.Auth105001.SecuritiesFinancingReportingPositionSetReportV01
        # DerivsTradWrnngsRpt  : ISO20022.Auth106001.DerivativesTradeWarningsReportV01
        # DerivsTradStatRpt  : ISO20022.Auth107001.DerivativesTradeStateReportV02
        # DerivsTradMrgnDataRpt  : ISO20022.Auth108001.DerivativesTradeMarginDataReportV02
        # DerivsTradMrgnDataTxStatRpt  : ISO20022.Auth109001.DerivativesTradeMarginDataTransactionStateReportV02
        # CCPIntrprbltyRpt  : ISO20022.Auth112001.CCPInteroperabilityReportV01
        # OrdrBookRpt  : ISO20022.Auth113001.OrderBookReportV01
        # RgltryMetadataRpt  : ISO20022.Auth114001.RegulatoryMetadataReportV01
    }
    ISO20022.Auth.Document --> ISO20022.Auth001001.InformationRequestOpeningV02
    ISO20022.Auth.Document --> ISO20022.Auth002001.InformationRequestResponseV02
    ISO20022.Auth.Document --> ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01
    ISO20022.Auth.Document --> ISO20022.Auth012001.MoneyMarketSecuredMarketStatisticalReportV02
    ISO20022.Auth.Document --> ISO20022.Auth013001.MoneyMarketUnsecuredMarketStatisticalReportV02
    ISO20022.Auth.Document --> ISO20022.Auth014001.MoneyMarketForeignExchangeSwapsStatisticalReportV02
    ISO20022.Auth.Document --> ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02
    ISO20022.Auth.Document --> ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03
    ISO20022.Auth.Document --> ISO20022.Auth017001.FinancialInstrumentReportingReferenceDataReportV02
    ISO20022.Auth.Document --> ISO20022.Auth018001.ContractRegistrationRequestV04
    ISO20022.Auth.Document --> ISO20022.Auth019001.ContractRegistrationConfirmationV04
    ISO20022.Auth.Document --> ISO20022.Auth020001.ContractRegistrationClosureRequestV04
    ISO20022.Auth.Document --> ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04
    ISO20022.Auth.Document --> ISO20022.Auth022001.ContractRegistrationStatementV04
    ISO20022.Auth.Document --> ISO20022.Auth023001.ContractRegistrationStatementRequestV04
    ISO20022.Auth.Document --> ISO20022.Auth024001.PaymentRegulatoryInformationNotificationV04
    ISO20022.Auth.Document --> ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04
    ISO20022.Auth.Document --> ISO20022.Auth026001.CurrencyControlRequestOrLetterV04
    ISO20022.Auth.Document --> ISO20022.Auth027001.CurrencyControlStatusAdviceV04
    ISO20022.Auth.Document --> ISO20022.Auth028001.MoneyMarketStatisticalReportStatusAdviceV01
    ISO20022.Auth.Document --> ISO20022.Auth029001.DerivativesTradeReportQueryV05
    ISO20022.Auth.Document --> ISO20022.Auth030001.DerivativesTradeReportV04
    ISO20022.Auth.Document --> ISO20022.Auth031001.FinancialInstrumentReportingStatusAdviceV01
    ISO20022.Auth.Document --> ISO20022.Auth032001.FinancialInstrumentReportingEquityTransparencyDataReportV01
    ISO20022.Auth.Document --> ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03
    ISO20022.Auth.Document --> ISO20022.Auth034001.InvoiceTaxReportV01
    ISO20022.Auth.Document --> ISO20022.Auth035001.FinancialInstrumentReportingTradingVolumeCapDataReportV01
    ISO20022.Auth.Document --> ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03
    ISO20022.Auth.Document --> ISO20022.Auth038001.InvoiceTaxReportStatusAdviceV01
    ISO20022.Auth.Document --> ISO20022.Auth039001.FinancialInstrumentReportingNonWorkingDayReportV01
    ISO20022.Auth.Document --> ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01
    ISO20022.Auth.Document --> ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01
    ISO20022.Auth.Document --> ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02
    ISO20022.Auth.Document --> ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01
    ISO20022.Auth.Document --> ISO20022.Auth044001.FinancialInstrumentReportingEquityTradingActivityResultV02
    ISO20022.Auth.Document --> ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03
    ISO20022.Auth.Document --> ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01
    ISO20022.Auth.Document --> ISO20022.Auth048001.FinancialInstrumentReportingCurrencyCodeReportV01
    ISO20022.Auth.Document --> ISO20022.Auth049001.FinancialInstrumentReportingMarketIdentificationCodeReportV02
    ISO20022.Auth.Document --> ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01
    ISO20022.Auth.Document --> ISO20022.Auth052001.SecuritiesFinancingReportingTransactionReportV02
    ISO20022.Auth.Document --> ISO20022.Auth053001.FinancialInstrumentReportingTradingVolumeCapResultReportV01
    ISO20022.Auth.Document --> ISO20022.Auth054001.CCPClearingMemberReportV01
    ISO20022.Auth.Document --> ISO20022.Auth055001.CCPMemberRequirementsReportV01
    ISO20022.Auth.Document --> ISO20022.Auth056001.CCPMemberObligationsReportV01
    ISO20022.Auth.Document --> ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02
    ISO20022.Auth.Document --> ISO20022.Auth058001.CCPPortfolioStressTestingResultReportV01
    ISO20022.Auth.Document --> ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02
    ISO20022.Auth.Document --> ISO20022.Auth060001.CCPDailyCashFlowsReportV02
    ISO20022.Auth.Document --> ISO20022.Auth061001.CCPInvestmentsReportV02
    ISO20022.Auth.Document --> ISO20022.Auth062001.CCPLiquidityStressTestingDefinitionReportV01
    ISO20022.Auth.Document --> ISO20022.Auth063001.CCPLiquidityStressTestingResultReportV01
    ISO20022.Auth.Document --> ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02
    ISO20022.Auth.Document --> ISO20022.Auth065001.CCPBackTestingDefinitionReportV01
    ISO20022.Auth.Document --> ISO20022.Auth066001.CCPBackTestingResultReportV01
    ISO20022.Auth.Document --> ISO20022.Auth067001.CCPCollateralReportV01
    ISO20022.Auth.Document --> ISO20022.Auth068001.CCPAccountPositionReportV01
    ISO20022.Auth.Document --> ISO20022.Auth069001.CCPClearedProductReportV02
    ISO20022.Auth.Document --> ISO20022.Auth070001.SecuritiesFinancingReportingTransactionMarginDataReportV02
    ISO20022.Auth.Document --> ISO20022.Auth071001.SecuritiesFinancingReportingTransactionReusedCollateralDataReportV02
    ISO20022.Auth.Document --> ISO20022.Auth072001.SettlementInternaliserReportV01
    ISO20022.Auth.Document --> ISO20022.Auth076001.FinancialSupervisedPartyIdentityReportV01
    ISO20022.Auth.Document --> ISO20022.Auth077001.FinancialBenchmarkReportV01
    ISO20022.Auth.Document --> ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02
    ISO20022.Auth.Document --> ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02
    ISO20022.Auth.Document --> ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02
    ISO20022.Auth.Document --> ISO20022.Auth083001.SecuritiesFinancingReportingMissingCollateralRequestV02
    ISO20022.Auth.Document --> ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02
    ISO20022.Auth.Document --> ISO20022.Auth085001.SecuritiesFinancingReportingMarginDataTransactionStateReportV02
    ISO20022.Auth.Document --> ISO20022.Auth086001.SecuritiesFinancingReportingReusedCollateralDataTransactionStateReportV02
    ISO20022.Auth.Document --> ISO20022.Auth090001.DerivativesTradePositionSetReportV02
    ISO20022.Auth.Document --> ISO20022.Auth091001.DerivativesTradeReconciliationStatisticalReportV03
    ISO20022.Auth.Document --> ISO20022.Auth092001.DerivativesTradeRejectionStatisticalReportV04
    ISO20022.Auth.Document --> ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02
    ISO20022.Auth.Document --> ISO20022.Auth100001.SettlementFailsMonthlyReportV01
    ISO20022.Auth.Document --> ISO20022.Auth101001.SettlementFailsAnnualReportV01
    ISO20022.Auth.Document --> ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01
    ISO20022.Auth.Document --> ISO20022.Auth105001.SecuritiesFinancingReportingPositionSetReportV01
    ISO20022.Auth.Document --> ISO20022.Auth106001.DerivativesTradeWarningsReportV01
    ISO20022.Auth.Document --> ISO20022.Auth107001.DerivativesTradeStateReportV02
    ISO20022.Auth.Document --> ISO20022.Auth108001.DerivativesTradeMarginDataReportV02
    ISO20022.Auth.Document --> ISO20022.Auth109001.DerivativesTradeMarginDataTransactionStateReportV02
    ISO20022.Auth.Document --> ISO20022.Auth112001.CCPInteroperabilityReportV01
    ISO20022.Auth.Document --> ISO20022.Auth113001.OrderBookReportV01
    ISO20022.Auth.Document --> ISO20022.Auth114001.RegulatoryMetadataReportV01
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = ) : Hiperspace.Edge
        + Tos (To = ) : Hiperspace.Edge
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

## Entity ISO20022.Auth.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|InfReqOpng|ISO20022.Auth001001.InformationRequestOpeningV02||XmlElement()||
|#|InfReqRspn|ISO20022.Auth002001.InformationRequestResponseV02||XmlElement()||
|#|InfReqStsChngNtfctn|ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01||XmlElement()||
|#|MnyMktScrdMktSttstclRpt|ISO20022.Auth012001.MoneyMarketSecuredMarketStatisticalReportV02||XmlElement()||
|#|MnyMktUscrdMktSttstclRpt|ISO20022.Auth013001.MoneyMarketUnsecuredMarketStatisticalReportV02||XmlElement()||
|#|MnyMktFXSwpsSttstclRpt|ISO20022.Auth014001.MoneyMarketForeignExchangeSwapsStatisticalReportV02||XmlElement()||
|#|MnyMktOvrnghtIndxSwpsSttstclRpt|ISO20022.Auth015001.MoneyMarketOvernightIndexSwapsStatisticalReportV02||XmlElement()||
|#|FinInstrmRptgTxRpt|ISO20022.Auth016001.FinancialInstrumentReportingTransactionReportV03||XmlElement()||
|#|FinInstrmRptgRefDataRpt|ISO20022.Auth017001.FinancialInstrumentReportingReferenceDataReportV02||XmlElement()||
|#|CtrctRegnReq|ISO20022.Auth018001.ContractRegistrationRequestV04||XmlElement()||
|#|CtrctRegnConf|ISO20022.Auth019001.ContractRegistrationConfirmationV04||XmlElement()||
|#|CtrctRegnClsrReq|ISO20022.Auth020001.ContractRegistrationClosureRequestV04||XmlElement()||
|#|CtrctRegnAmdmntReq|ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04||XmlElement()||
|#|CtrctRegnStmt|ISO20022.Auth022001.ContractRegistrationStatementV04||XmlElement()||
|#|CtrctRegnStmtReq|ISO20022.Auth023001.ContractRegistrationStatementRequestV04||XmlElement()||
|#|PmtRgltryInfNtfctn|ISO20022.Auth024001.PaymentRegulatoryInformationNotificationV04||XmlElement()||
|#|CcyCtrlSpprtgDocDlvry|ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04||XmlElement()||
|#|CcyCtrlReqOrLttr|ISO20022.Auth026001.CurrencyControlRequestOrLetterV04||XmlElement()||
|#|CcyCtrlStsAdvc|ISO20022.Auth027001.CurrencyControlStatusAdviceV04||XmlElement()||
|#|MnyMktSttstclRptStsAdvc|ISO20022.Auth028001.MoneyMarketStatisticalReportStatusAdviceV01||XmlElement()||
|#|DerivsTradRptQry|ISO20022.Auth029001.DerivativesTradeReportQueryV05||XmlElement()||
|#|DerivsTradRpt|ISO20022.Auth030001.DerivativesTradeReportV04||XmlElement()||
|#|FinInstrmRptgStsAdvc|ISO20022.Auth031001.FinancialInstrumentReportingStatusAdviceV01||XmlElement()||
|#|FinInstrmRptgEqtyTrnsprncyDataRpt|ISO20022.Auth032001.FinancialInstrumentReportingEquityTransparencyDataReportV01||XmlElement()||
|#|FinInstrmRptgNonEqtyTrnsprncyDataRpt|ISO20022.Auth033001.FinancialInstrumentReportingNonEquityTransparencyDataReportV03||XmlElement()||
|#|InvcTaxRpt|ISO20022.Auth034001.InvoiceTaxReportV01||XmlElement()||
|#|FinInstrmRptgTradgVolCapDataRpt|ISO20022.Auth035001.FinancialInstrumentReportingTradingVolumeCapDataReportV01||XmlElement()||
|#|FinInstrmRptgRefDataDltaRpt|ISO20022.Auth036001.FinancialInstrumentReportingReferenceDataDeltaReportV03||XmlElement()||
|#|InvcTaxRptStsAdvc|ISO20022.Auth038001.InvoiceTaxReportStatusAdviceV01||XmlElement()||
|#|FinInstrmRptgNonWorkgDayRpt|ISO20022.Auth039001.FinancialInstrumentReportingNonWorkingDayReportV01||XmlElement()||
|#|FinInstrmRptgEqtyTradgActvtyRpt|ISO20022.Auth040001.FinancialInstrumentReportingEquityTradingActivityReportV01||XmlElement()||
|#|FinInstrmRptgNonEqtyTradgActvtyRpt|ISO20022.Auth041001.FinancialInstrumentReportingNonEquityTradingActivityReportV01||XmlElement()||
|#|FinInstrmRptgInvldRefDataRpt|ISO20022.Auth042001.FinancialInstrumentReportingInvalidReferenceDataReportV02||XmlElement()||
|#|FinInstrmRptgRefDataIndxRpt|ISO20022.Auth043001.FinancialInstrumentReportingReferenceDataIndexReportV01||XmlElement()||
|#|FinInstrmRptgEqtyTradgActvtyRslt|ISO20022.Auth044001.FinancialInstrumentReportingEquityTradingActivityResultV02||XmlElement()||
|#|FinInstrmRptgNonEqtyTradgActvtyRslt|ISO20022.Auth045001.FinancialInstrumentReportingNonEquityTradingActivityResultV03||XmlElement()||
|#|FinInstrmRptgCtryCdRpt|ISO20022.Auth047001.FinancialInstrumentReportingCountryCodeReportV01||XmlElement()||
|#|FinInstrmRptgCcyCdRpt|ISO20022.Auth048001.FinancialInstrumentReportingCurrencyCodeReportV01||XmlElement()||
|#|FinInstrmRptgMktIdCdRpt|ISO20022.Auth049001.FinancialInstrumentReportingMarketIdentificationCodeReportV02||XmlElement()||
|#|FinInstrmRptgInstrmClssfctnRpt|ISO20022.Auth050001.FinancialInstrumentReportingInstrumentClassificationReportV01||XmlElement()||
|#|SctiesFincgRptgTxRpt|ISO20022.Auth052001.SecuritiesFinancingReportingTransactionReportV02||XmlElement()||
|#|FinInstrmRptgTradgVolCapRsltRpt|ISO20022.Auth053001.FinancialInstrumentReportingTradingVolumeCapResultReportV01||XmlElement()||
|#|CCPClrMmbRpt|ISO20022.Auth054001.CCPClearingMemberReportV01||XmlElement()||
|#|CCPMmbRqrmntsRpt|ISO20022.Auth055001.CCPMemberRequirementsReportV01||XmlElement()||
|#|CCPMmbOblgtnsRpt|ISO20022.Auth056001.CCPMemberObligationsReportV01||XmlElement()||
|#|CCPPrtflStrssTstgDefRpt|ISO20022.Auth057001.CCPPortfolioStressTestingDefinitionReportV02||XmlElement()||
|#|CCPPrtflStrssTstgRsltRpt|ISO20022.Auth058001.CCPPortfolioStressTestingResultReportV01||XmlElement()||
|#|CCPIncmStmtAndCptlAdqcyRpt|ISO20022.Auth059001.CCPIncomeStatementAndCapitalAdequacyReportV02||XmlElement()||
|#|CCPDalyCshFlowsRpt|ISO20022.Auth060001.CCPDailyCashFlowsReportV02||XmlElement()||
|#|CCPInvstmtsRpt|ISO20022.Auth061001.CCPInvestmentsReportV02||XmlElement()||
|#|CCPLqdtyStrssTstgDefRpt|ISO20022.Auth062001.CCPLiquidityStressTestingDefinitionReportV01||XmlElement()||
|#|CCPLqdtyStrssTstgRsltRpt|ISO20022.Auth063001.CCPLiquidityStressTestingResultReportV01||XmlElement()||
|#|CCPAvlblFinRsrcsRpt|ISO20022.Auth064001.CCPAvailableFinancialResourcesReportV02||XmlElement()||
|#|CCPBckTstgDefRpt|ISO20022.Auth065001.CCPBackTestingDefinitionReportV01||XmlElement()||
|#|CCPBckTstgRsltRpt|ISO20022.Auth066001.CCPBackTestingResultReportV01||XmlElement()||
|#|CCPCollRpt|ISO20022.Auth067001.CCPCollateralReportV01||XmlElement()||
|#|CCPAcctPosRpt|ISO20022.Auth068001.CCPAccountPositionReportV01||XmlElement()||
|#|CCPClrdPdctRpt|ISO20022.Auth069001.CCPClearedProductReportV02||XmlElement()||
|#|SctiesFincgRptgTxMrgnDataRpt|ISO20022.Auth070001.SecuritiesFinancingReportingTransactionMarginDataReportV02||XmlElement()||
|#|SctiesFincgRptgTxReusdCollDataRpt|ISO20022.Auth071001.SecuritiesFinancingReportingTransactionReusedCollateralDataReportV02||XmlElement()||
|#|SttlmIntlrRpt|ISO20022.Auth072001.SettlementInternaliserReportV01||XmlElement()||
|#|FinSprvsdPtyIdntyRpt|ISO20022.Auth076001.FinancialSupervisedPartyIdentityReportV01||XmlElement()||
|#|FinBchmkRpt|ISO20022.Auth077001.FinancialBenchmarkReportV01||XmlElement()||
|#|SctiesFincgRptgPairgReq|ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02||XmlElement()||
|#|SctiesFincgRptgTxStatRpt|ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02||XmlElement()||
|#|SctiesFincgRptgRcncltnStsAdvc|ISO20022.Auth080001.SecuritiesFinancingReportingReconciliationStatusAdviceV02||XmlElement()||
|#|SctiesFincgRptgMssngCollReq|ISO20022.Auth083001.SecuritiesFinancingReportingMissingCollateralRequestV02||XmlElement()||
|#|SctiesFincgRptgTxStsAdvc|ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02||XmlElement()||
|#|SctiesFincgRptgMrgnDataTxStatRpt|ISO20022.Auth085001.SecuritiesFinancingReportingMarginDataTransactionStateReportV02||XmlElement()||
|#|SctiesFincgRptgReusdCollDataTxStatRpt|ISO20022.Auth086001.SecuritiesFinancingReportingReusedCollateralDataTransactionStateReportV02||XmlElement()||
|#|DerivsTradPosSetRpt|ISO20022.Auth090001.DerivativesTradePositionSetReportV02||XmlElement()||
|#|DerivsTradRcncltnSttstclRpt|ISO20022.Auth091001.DerivativesTradeReconciliationStatisticalReportV03||XmlElement()||
|#|DerivsTradRjctnSttstclRpt|ISO20022.Auth092001.DerivativesTradeRejectionStatisticalReportV04||XmlElement()||
|#|SctiesFincgRptgTxQry|ISO20022.Auth094001.SecuritiesFinancingReportingTransactionQueryV02||XmlElement()||
|#|SttlmFlsMnthlyRpt|ISO20022.Auth100001.SettlementFailsMonthlyReportV01||XmlElement()||
|#|SttlmFlsAnlRpt|ISO20022.Auth101001.SettlementFailsAnnualReportV01||XmlElement()||
|#|FinInstrmRptgCxlRpt|ISO20022.Auth102001.FinancialInstrumentReportingCancellationReportV01||XmlElement()||
|#|SctiesFincgRptgPosSetRpt|ISO20022.Auth105001.SecuritiesFinancingReportingPositionSetReportV01||XmlElement()||
|#|DerivsTradWrnngsRpt|ISO20022.Auth106001.DerivativesTradeWarningsReportV01||XmlElement()||
|#|DerivsTradStatRpt|ISO20022.Auth107001.DerivativesTradeStateReportV02||XmlElement()||
|#|DerivsTradMrgnDataRpt|ISO20022.Auth108001.DerivativesTradeMarginDataReportV02||XmlElement()||
|#|DerivsTradMrgnDataTxStatRpt|ISO20022.Auth109001.DerivativesTradeMarginDataTransactionStateReportV02||XmlElement()||
|#|CCPIntrprbltyRpt|ISO20022.Auth112001.CCPInteroperabilityReportV01||XmlElement()||
|#|OrdrBookRpt|ISO20022.Auth113001.OrderBookReportV01||XmlElement()||
|#|RgltryMetadataRpt|ISO20022.Auth114001.RegulatoryMetadataReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InfReqOpng),validElement(InfReqRspn),validElement(InfReqStsChngNtfctn),validElement(MnyMktScrdMktSttstclRpt),validElement(MnyMktUscrdMktSttstclRpt),validElement(MnyMktFXSwpsSttstclRpt),validElement(MnyMktOvrnghtIndxSwpsSttstclRpt),validElement(FinInstrmRptgTxRpt),validElement(FinInstrmRptgRefDataRpt),validElement(CtrctRegnReq),validElement(CtrctRegnConf),validElement(CtrctRegnClsrReq),validElement(CtrctRegnAmdmntReq),validElement(CtrctRegnStmt),validElement(CtrctRegnStmtReq),validElement(PmtRgltryInfNtfctn),validElement(CcyCtrlSpprtgDocDlvry),validElement(CcyCtrlReqOrLttr),validElement(CcyCtrlStsAdvc),validElement(MnyMktSttstclRptStsAdvc),validElement(DerivsTradRptQry),validElement(DerivsTradRpt),validElement(FinInstrmRptgStsAdvc),validElement(FinInstrmRptgEqtyTrnsprncyDataRpt),validElement(FinInstrmRptgNonEqtyTrnsprncyDataRpt),validElement(InvcTaxRpt),validElement(FinInstrmRptgTradgVolCapDataRpt),validElement(FinInstrmRptgRefDataDltaRpt),validElement(InvcTaxRptStsAdvc),validElement(FinInstrmRptgNonWorkgDayRpt),validElement(FinInstrmRptgEqtyTradgActvtyRpt),validElement(FinInstrmRptgNonEqtyTradgActvtyRpt),validElement(FinInstrmRptgInvldRefDataRpt),validElement(FinInstrmRptgRefDataIndxRpt),validElement(FinInstrmRptgEqtyTradgActvtyRslt),validElement(FinInstrmRptgNonEqtyTradgActvtyRslt),validElement(FinInstrmRptgCtryCdRpt),validElement(FinInstrmRptgCcyCdRpt),validElement(FinInstrmRptgMktIdCdRpt),validElement(FinInstrmRptgInstrmClssfctnRpt),validElement(SctiesFincgRptgTxRpt),validElement(FinInstrmRptgTradgVolCapRsltRpt),validElement(CCPClrMmbRpt),validElement(CCPMmbRqrmntsRpt),validElement(CCPMmbOblgtnsRpt),validElement(CCPPrtflStrssTstgDefRpt),validElement(CCPPrtflStrssTstgRsltRpt),validElement(CCPIncmStmtAndCptlAdqcyRpt),validElement(CCPDalyCshFlowsRpt),validElement(CCPInvstmtsRpt),validElement(CCPLqdtyStrssTstgDefRpt),validElement(CCPLqdtyStrssTstgRsltRpt),validElement(CCPAvlblFinRsrcsRpt),validElement(CCPBckTstgDefRpt),validElement(CCPBckTstgRsltRpt),validElement(CCPCollRpt),validElement(CCPAcctPosRpt),validElement(CCPClrdPdctRpt),validElement(SctiesFincgRptgTxMrgnDataRpt),validElement(SctiesFincgRptgTxReusdCollDataRpt),validElement(SttlmIntlrRpt),validElement(FinSprvsdPtyIdntyRpt),validElement(FinBchmkRpt),validElement(SctiesFincgRptgPairgReq),validElement(SctiesFincgRptgTxStatRpt),validElement(SctiesFincgRptgRcncltnStsAdvc),validElement(SctiesFincgRptgMssngCollReq),validElement(SctiesFincgRptgTxStsAdvc),validElement(SctiesFincgRptgMrgnDataTxStatRpt),validElement(SctiesFincgRptgReusdCollDataTxStatRpt),validElement(DerivsTradPosSetRpt),validElement(DerivsTradRcncltnSttstclRpt),validElement(DerivsTradRjctnSttstclRpt),validElement(SctiesFincgRptgTxQry),validElement(SttlmFlsMnthlyRpt),validElement(SttlmFlsAnlRpt),validElement(FinInstrmRptgCxlRpt),validElement(SctiesFincgRptgPosSetRpt),validElement(DerivsTradWrnngsRpt),validElement(DerivsTradStatRpt),validElement(DerivsTradMrgnDataRpt),validElement(DerivsTradMrgnDataTxStatRpt),validElement(CCPIntrprbltyRpt),validElement(OrdrBookRpt),validElement(RgltryMetadataRpt))|

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = |
||Tos|Hiperspace.Edge|||To = |

