# camt
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Camt.Document {
        # GetAcct  : ISO20022.Camt003001.GetAccountV08
        # RtrAcct  : ISO20022.Camt004001.ReturnAccountV10
        # GetTx  : ISO20022.Camt005001.GetTransactionV11
        # RtrTx  : ISO20022.Camt006001.ReturnTransactionV11
        # ModfyTx  : ISO20022.Camt007001.ModifyTransactionV10
        # CclTx  : ISO20022.Camt008001.CancelTransactionV11
        # GetLmt  : ISO20022.Camt009001.GetLimitV08
        # RtrLmt  : ISO20022.Camt010001.ReturnLimitV09
        # ModfyLmt  : ISO20022.Camt011001.ModifyLimitV08
        # DelLmt  : ISO20022.Camt012001.DeleteLimitV08
        # GetMmb  : ISO20022.Camt013001.GetMemberV04
        # RtrMmb  : ISO20022.Camt014001.ReturnMemberV05
        # ModfyMmb  : ISO20022.Camt015001.ModifyMemberV04
        # GetCcyXchgRate  : ISO20022.Camt016001.GetCurrencyExchangeRateV04
        # RtrCcyXchgRate  : ISO20022.Camt017001.ReturnCurrencyExchangeRateV05
        # GetBizDayInf  : ISO20022.Camt018001.GetBusinessDayInformationV05
        # RtrBizDayInf  : ISO20022.Camt019001.ReturnBusinessDayInformationV07
        # GetGnlBizInf  : ISO20022.Camt020001.GetGeneralBusinessInformationV04
        # RtrGnlBizInf  : ISO20022.Camt021001.ReturnGeneralBusinessInformationV06
        # BckpPmt  : ISO20022.Camt023001.BackupPaymentV07
        # ModfyStgOrdr  : ISO20022.Camt024001.ModifyStandingOrderV08
        # Rct  : ISO20022.Camt025001.ReceiptV09
        # UblToApply  : ISO20022.Camt026001.UnableToApplyV10
        # ClmNonRct  : ISO20022.Camt027001.ClaimNonReceiptV10
        # AddtlPmtInf  : ISO20022.Camt028001.AdditionalPaymentInformationV12
        # RsltnOfInvstgtn  : ISO20022.Camt029001.ResolutionOfInvestigationV13
        # NtfctnOfCaseAssgnmt  : ISO20022.Camt030001.NotificationOfCaseAssignmentV06
        # RjctInvstgtn  : ISO20022.Camt031001.RejectInvestigationV07
        # CclCaseAssgnmt  : ISO20022.Camt032001.CancelCaseAssignmentV05
        # ReqForDplct  : ISO20022.Camt033001.RequestForDuplicateV07
        # Dplct  : ISO20022.Camt034001.DuplicateV07
        # PrtryFrmtInvstgtn  : ISO20022.Camt035001.ProprietaryFormatInvestigationV06
        # DbtAuthstnRspn  : ISO20022.Camt036001.DebitAuthorisationResponseV06
        # DbtAuthstnReq  : ISO20022.Camt037001.DebitAuthorisationRequestV10
        # CaseStsRptReq  : ISO20022.Camt038001.CaseStatusReportRequestV05
        # CaseStsRpt  : ISO20022.Camt039001.CaseStatusReportV06
        # FndEstmtdCshFcstRpt  : ISO20022.Camt040001.FundEstimatedCashForecastReportV04
        # FndConfdCshFcstRpt  : ISO20022.Camt041001.FundConfirmedCashForecastReportV04
        # FndDtldEstmtdCshFcstRpt  : ISO20022.Camt042001.FundDetailedEstimatedCashForecastReportV04
        # FndDtldConfdCshFcstRpt  : ISO20022.Camt043001.FundDetailedConfirmedCashForecastReportV04
        # FndConfdCshFcstRptCxl  : ISO20022.Camt044001.FundConfirmedCashForecastReportCancellationV03
        # FndDtldConfdCshFcstRptCxl  : ISO20022.Camt045001.FundDetailedConfirmedCashForecastReportCancellationV03
        # GetRsvatn  : ISO20022.Camt046001.GetReservationV08
        # RtrRsvatn  : ISO20022.Camt047001.ReturnReservationV08
        # ModfyRsvatn  : ISO20022.Camt048001.ModifyReservationV07
        # DelRsvatn  : ISO20022.Camt049001.DeleteReservationV07
        # LqdtyCdtTrf  : ISO20022.Camt050001.LiquidityCreditTransferV07
        # LqdtyDbtTrf  : ISO20022.Camt051001.LiquidityDebitTransferV07
        # BkToCstmrAcctRpt  : ISO20022.Camt052001.BankToCustomerAccountReportV13
        # BkToCstmrStmt  : ISO20022.Camt053001.BankToCustomerStatementV13
        # BkToCstmrDbtCdtNtfctn  : ISO20022.Camt054001.BankToCustomerDebitCreditNotificationV13
        # CstmrPmtCxlReq  : ISO20022.Camt055001.CustomerPaymentCancellationRequestV12
        # FIToFIPmtCxlReq  : ISO20022.Camt056001.FIToFIPaymentCancellationRequestV11
        # NtfctnToRcv  : ISO20022.Camt057001.NotificationToReceiveV08
        # NtfctnToRcvCxlAdvc  : ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09
        # NtfctnToRcvStsRpt  : ISO20022.Camt059001.NotificationToReceiveStatusReportV08
        # AcctRptgReq  : ISO20022.Camt060001.AccountReportingRequestV07
        # PayInCall  : ISO20022.Camt061001.PayInCallV02
        # PayInSchdl  : ISO20022.Camt062001.PayInScheduleV03
        # PayInEvtAck  : ISO20022.Camt063001.PayInEventAcknowledgementV02
        # LmtUtlstnJrnlQry  : ISO20022.Camt064001.LimitUtilisationJournalQueryV01
        # LmtUtlstnJrnlRpt  : ISO20022.Camt065001.LimitUtilisationJournalReportV01
        # IntraBalMvmntInstr  : ISO20022.Camt066001.IntraBalanceMovementInstructionV02
        # IntraBalMvmntStsAdvc  : ISO20022.Camt067001.IntraBalanceMovementStatusAdviceV02
        # IntraBalMvmntConf  : ISO20022.Camt068001.IntraBalanceMovementConfirmationV02
        # GetStgOrdr  : ISO20022.Camt069001.GetStandingOrderV05
        # RtrStgOrdr  : ISO20022.Camt070001.ReturnStandingOrderV06
        # DelStgOrdr  : ISO20022.Camt071001.DeleteStandingOrderV05
        # IntraBalMvmntModReq  : ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02
        # IntraBalMvmntModReqStsAdvc  : ISO20022.Camt073001.IntraBalanceMovementModificationRequestStatusAdviceV02
        # IntraBalMvmntCxlReq  : ISO20022.Camt074001.IntraBalanceMovementCancellationRequestV02
        # IntraBalMvmntCxlReqStsAdvc  : ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02
        # IntraBalMvmntQry  : ISO20022.Camt078001.IntraBalanceMovementQueryV02
        # IntraBalMvmntQryRspn  : ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02
        # IntraBalMvmntModQry  : ISO20022.Camt080001.IntraBalanceMovementModificationQueryV02
        # IntraBalMvmntModRpt  : ISO20022.Camt081001.IntraBalanceMovementModificationReportV02
        # IntraBalMvmntCxlQry  : ISO20022.Camt082001.IntraBalanceMovementCancellationQueryV02
        # IntraBalMvmntCxlRpt  : ISO20022.Camt083001.IntraBalanceMovementCancellationReportV02
        # IntraBalMvmntPstngRpt  : ISO20022.Camt084001.IntraBalanceMovementPostingReportV02
        # IntraBalMvmntPdgRpt  : ISO20022.Camt085001.IntraBalanceMovementPendingReportV02
        # BkSvcsBllgStmt  : ISO20022.Camt086001.BankServicesBillingStatementV05
        # ReqToModfyPmt  : ISO20022.Camt087001.RequestToModifyPaymentV09
        # NetRpt  : ISO20022.Camt088001.NetReportV03
        # CretLmt  : ISO20022.Camt101001.CreateLimitV02
        # CretStgOrdr  : ISO20022.Camt102001.CreateStandingOrderV03
        # CretRsvatn  : ISO20022.Camt103001.CreateReservationV03
        # CretMmb  : ISO20022.Camt104001.CreateMemberV01
        # ChrgsPmtNtfctn  : ISO20022.Camt105001.ChargesPaymentNotificationV03
        # ChrgsPmtReq  : ISO20022.Camt106001.ChargesPaymentRequestV03
        # ChqPresntmntNtfctn  : ISO20022.Camt107001.ChequePresentmentNotificationV02
        # ChqCxlOrStopReq  : ISO20022.Camt108001.ChequeCancellationOrStopRequestV02
        # ChqCxlOrStopRpt  : ISO20022.Camt109001.ChequeCancellationOrStopReportV02
        # InvstgtnReq  : ISO20022.Camt110001.InvestigationRequestV01
        # InvstgtnRspn  : ISO20022.Camt111001.InvestigationResponseV02
    }
    ISO20022.Camt.Document --> ISO20022.Camt003001.GetAccountV08
    ISO20022.Camt.Document --> ISO20022.Camt004001.ReturnAccountV10
    ISO20022.Camt.Document --> ISO20022.Camt005001.GetTransactionV11
    ISO20022.Camt.Document --> ISO20022.Camt006001.ReturnTransactionV11
    ISO20022.Camt.Document --> ISO20022.Camt007001.ModifyTransactionV10
    ISO20022.Camt.Document --> ISO20022.Camt008001.CancelTransactionV11
    ISO20022.Camt.Document --> ISO20022.Camt009001.GetLimitV08
    ISO20022.Camt.Document --> ISO20022.Camt010001.ReturnLimitV09
    ISO20022.Camt.Document --> ISO20022.Camt011001.ModifyLimitV08
    ISO20022.Camt.Document --> ISO20022.Camt012001.DeleteLimitV08
    ISO20022.Camt.Document --> ISO20022.Camt013001.GetMemberV04
    ISO20022.Camt.Document --> ISO20022.Camt014001.ReturnMemberV05
    ISO20022.Camt.Document --> ISO20022.Camt015001.ModifyMemberV04
    ISO20022.Camt.Document --> ISO20022.Camt016001.GetCurrencyExchangeRateV04
    ISO20022.Camt.Document --> ISO20022.Camt017001.ReturnCurrencyExchangeRateV05
    ISO20022.Camt.Document --> ISO20022.Camt018001.GetBusinessDayInformationV05
    ISO20022.Camt.Document --> ISO20022.Camt019001.ReturnBusinessDayInformationV07
    ISO20022.Camt.Document --> ISO20022.Camt020001.GetGeneralBusinessInformationV04
    ISO20022.Camt.Document --> ISO20022.Camt021001.ReturnGeneralBusinessInformationV06
    ISO20022.Camt.Document --> ISO20022.Camt023001.BackupPaymentV07
    ISO20022.Camt.Document --> ISO20022.Camt024001.ModifyStandingOrderV08
    ISO20022.Camt.Document --> ISO20022.Camt025001.ReceiptV09
    ISO20022.Camt.Document --> ISO20022.Camt026001.UnableToApplyV10
    ISO20022.Camt.Document --> ISO20022.Camt027001.ClaimNonReceiptV10
    ISO20022.Camt.Document --> ISO20022.Camt028001.AdditionalPaymentInformationV12
    ISO20022.Camt.Document --> ISO20022.Camt029001.ResolutionOfInvestigationV13
    ISO20022.Camt.Document --> ISO20022.Camt030001.NotificationOfCaseAssignmentV06
    ISO20022.Camt.Document --> ISO20022.Camt031001.RejectInvestigationV07
    ISO20022.Camt.Document --> ISO20022.Camt032001.CancelCaseAssignmentV05
    ISO20022.Camt.Document --> ISO20022.Camt033001.RequestForDuplicateV07
    ISO20022.Camt.Document --> ISO20022.Camt034001.DuplicateV07
    ISO20022.Camt.Document --> ISO20022.Camt035001.ProprietaryFormatInvestigationV06
    ISO20022.Camt.Document --> ISO20022.Camt036001.DebitAuthorisationResponseV06
    ISO20022.Camt.Document --> ISO20022.Camt037001.DebitAuthorisationRequestV10
    ISO20022.Camt.Document --> ISO20022.Camt038001.CaseStatusReportRequestV05
    ISO20022.Camt.Document --> ISO20022.Camt039001.CaseStatusReportV06
    ISO20022.Camt.Document --> ISO20022.Camt040001.FundEstimatedCashForecastReportV04
    ISO20022.Camt.Document --> ISO20022.Camt041001.FundConfirmedCashForecastReportV04
    ISO20022.Camt.Document --> ISO20022.Camt042001.FundDetailedEstimatedCashForecastReportV04
    ISO20022.Camt.Document --> ISO20022.Camt043001.FundDetailedConfirmedCashForecastReportV04
    ISO20022.Camt.Document --> ISO20022.Camt044001.FundConfirmedCashForecastReportCancellationV03
    ISO20022.Camt.Document --> ISO20022.Camt045001.FundDetailedConfirmedCashForecastReportCancellationV03
    ISO20022.Camt.Document --> ISO20022.Camt046001.GetReservationV08
    ISO20022.Camt.Document --> ISO20022.Camt047001.ReturnReservationV08
    ISO20022.Camt.Document --> ISO20022.Camt048001.ModifyReservationV07
    ISO20022.Camt.Document --> ISO20022.Camt049001.DeleteReservationV07
    ISO20022.Camt.Document --> ISO20022.Camt050001.LiquidityCreditTransferV07
    ISO20022.Camt.Document --> ISO20022.Camt051001.LiquidityDebitTransferV07
    ISO20022.Camt.Document --> ISO20022.Camt052001.BankToCustomerAccountReportV13
    ISO20022.Camt.Document --> ISO20022.Camt053001.BankToCustomerStatementV13
    ISO20022.Camt.Document --> ISO20022.Camt054001.BankToCustomerDebitCreditNotificationV13
    ISO20022.Camt.Document --> ISO20022.Camt055001.CustomerPaymentCancellationRequestV12
    ISO20022.Camt.Document --> ISO20022.Camt056001.FIToFIPaymentCancellationRequestV11
    ISO20022.Camt.Document --> ISO20022.Camt057001.NotificationToReceiveV08
    ISO20022.Camt.Document --> ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09
    ISO20022.Camt.Document --> ISO20022.Camt059001.NotificationToReceiveStatusReportV08
    ISO20022.Camt.Document --> ISO20022.Camt060001.AccountReportingRequestV07
    ISO20022.Camt.Document --> ISO20022.Camt061001.PayInCallV02
    ISO20022.Camt.Document --> ISO20022.Camt062001.PayInScheduleV03
    ISO20022.Camt.Document --> ISO20022.Camt063001.PayInEventAcknowledgementV02
    ISO20022.Camt.Document --> ISO20022.Camt064001.LimitUtilisationJournalQueryV01
    ISO20022.Camt.Document --> ISO20022.Camt065001.LimitUtilisationJournalReportV01
    ISO20022.Camt.Document --> ISO20022.Camt066001.IntraBalanceMovementInstructionV02
    ISO20022.Camt.Document --> ISO20022.Camt067001.IntraBalanceMovementStatusAdviceV02
    ISO20022.Camt.Document --> ISO20022.Camt068001.IntraBalanceMovementConfirmationV02
    ISO20022.Camt.Document --> ISO20022.Camt069001.GetStandingOrderV05
    ISO20022.Camt.Document --> ISO20022.Camt070001.ReturnStandingOrderV06
    ISO20022.Camt.Document --> ISO20022.Camt071001.DeleteStandingOrderV05
    ISO20022.Camt.Document --> ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02
    ISO20022.Camt.Document --> ISO20022.Camt073001.IntraBalanceMovementModificationRequestStatusAdviceV02
    ISO20022.Camt.Document --> ISO20022.Camt074001.IntraBalanceMovementCancellationRequestV02
    ISO20022.Camt.Document --> ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02
    ISO20022.Camt.Document --> ISO20022.Camt078001.IntraBalanceMovementQueryV02
    ISO20022.Camt.Document --> ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02
    ISO20022.Camt.Document --> ISO20022.Camt080001.IntraBalanceMovementModificationQueryV02
    ISO20022.Camt.Document --> ISO20022.Camt081001.IntraBalanceMovementModificationReportV02
    ISO20022.Camt.Document --> ISO20022.Camt082001.IntraBalanceMovementCancellationQueryV02
    ISO20022.Camt.Document --> ISO20022.Camt083001.IntraBalanceMovementCancellationReportV02
    ISO20022.Camt.Document --> ISO20022.Camt084001.IntraBalanceMovementPostingReportV02
    ISO20022.Camt.Document --> ISO20022.Camt085001.IntraBalanceMovementPendingReportV02
    ISO20022.Camt.Document --> ISO20022.Camt086001.BankServicesBillingStatementV05
    ISO20022.Camt.Document --> ISO20022.Camt087001.RequestToModifyPaymentV09
    ISO20022.Camt.Document --> ISO20022.Camt088001.NetReportV03
    ISO20022.Camt.Document --> ISO20022.Camt101001.CreateLimitV02
    ISO20022.Camt.Document --> ISO20022.Camt102001.CreateStandingOrderV03
    ISO20022.Camt.Document --> ISO20022.Camt103001.CreateReservationV03
    ISO20022.Camt.Document --> ISO20022.Camt104001.CreateMemberV01
    ISO20022.Camt.Document --> ISO20022.Camt105001.ChargesPaymentNotificationV03
    ISO20022.Camt.Document --> ISO20022.Camt106001.ChargesPaymentRequestV03
    ISO20022.Camt.Document --> ISO20022.Camt107001.ChequePresentmentNotificationV02
    ISO20022.Camt.Document --> ISO20022.Camt108001.ChequeCancellationOrStopRequestV02
    ISO20022.Camt.Document --> ISO20022.Camt109001.ChequeCancellationOrStopReportV02
    ISO20022.Camt.Document --> ISO20022.Camt110001.InvestigationRequestV01
    ISO20022.Camt.Document --> ISO20022.Camt111001.InvestigationResponseV02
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

## Entity ISO20022.Camt.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GetAcct|ISO20022.Camt003001.GetAccountV08||XmlElement()||
|#|RtrAcct|ISO20022.Camt004001.ReturnAccountV10||XmlElement()||
|#|GetTx|ISO20022.Camt005001.GetTransactionV11||XmlElement()||
|#|RtrTx|ISO20022.Camt006001.ReturnTransactionV11||XmlElement()||
|#|ModfyTx|ISO20022.Camt007001.ModifyTransactionV10||XmlElement()||
|#|CclTx|ISO20022.Camt008001.CancelTransactionV11||XmlElement()||
|#|GetLmt|ISO20022.Camt009001.GetLimitV08||XmlElement()||
|#|RtrLmt|ISO20022.Camt010001.ReturnLimitV09||XmlElement()||
|#|ModfyLmt|ISO20022.Camt011001.ModifyLimitV08||XmlElement()||
|#|DelLmt|ISO20022.Camt012001.DeleteLimitV08||XmlElement()||
|#|GetMmb|ISO20022.Camt013001.GetMemberV04||XmlElement()||
|#|RtrMmb|ISO20022.Camt014001.ReturnMemberV05||XmlElement()||
|#|ModfyMmb|ISO20022.Camt015001.ModifyMemberV04||XmlElement()||
|#|GetCcyXchgRate|ISO20022.Camt016001.GetCurrencyExchangeRateV04||XmlElement()||
|#|RtrCcyXchgRate|ISO20022.Camt017001.ReturnCurrencyExchangeRateV05||XmlElement()||
|#|GetBizDayInf|ISO20022.Camt018001.GetBusinessDayInformationV05||XmlElement()||
|#|RtrBizDayInf|ISO20022.Camt019001.ReturnBusinessDayInformationV07||XmlElement()||
|#|GetGnlBizInf|ISO20022.Camt020001.GetGeneralBusinessInformationV04||XmlElement()||
|#|RtrGnlBizInf|ISO20022.Camt021001.ReturnGeneralBusinessInformationV06||XmlElement()||
|#|BckpPmt|ISO20022.Camt023001.BackupPaymentV07||XmlElement()||
|#|ModfyStgOrdr|ISO20022.Camt024001.ModifyStandingOrderV08||XmlElement()||
|#|Rct|ISO20022.Camt025001.ReceiptV09||XmlElement()||
|#|UblToApply|ISO20022.Camt026001.UnableToApplyV10||XmlElement()||
|#|ClmNonRct|ISO20022.Camt027001.ClaimNonReceiptV10||XmlElement()||
|#|AddtlPmtInf|ISO20022.Camt028001.AdditionalPaymentInformationV12||XmlElement()||
|#|RsltnOfInvstgtn|ISO20022.Camt029001.ResolutionOfInvestigationV13||XmlElement()||
|#|NtfctnOfCaseAssgnmt|ISO20022.Camt030001.NotificationOfCaseAssignmentV06||XmlElement()||
|#|RjctInvstgtn|ISO20022.Camt031001.RejectInvestigationV07||XmlElement()||
|#|CclCaseAssgnmt|ISO20022.Camt032001.CancelCaseAssignmentV05||XmlElement()||
|#|ReqForDplct|ISO20022.Camt033001.RequestForDuplicateV07||XmlElement()||
|#|Dplct|ISO20022.Camt034001.DuplicateV07||XmlElement()||
|#|PrtryFrmtInvstgtn|ISO20022.Camt035001.ProprietaryFormatInvestigationV06||XmlElement()||
|#|DbtAuthstnRspn|ISO20022.Camt036001.DebitAuthorisationResponseV06||XmlElement()||
|#|DbtAuthstnReq|ISO20022.Camt037001.DebitAuthorisationRequestV10||XmlElement()||
|#|CaseStsRptReq|ISO20022.Camt038001.CaseStatusReportRequestV05||XmlElement()||
|#|CaseStsRpt|ISO20022.Camt039001.CaseStatusReportV06||XmlElement()||
|#|FndEstmtdCshFcstRpt|ISO20022.Camt040001.FundEstimatedCashForecastReportV04||XmlElement()||
|#|FndConfdCshFcstRpt|ISO20022.Camt041001.FundConfirmedCashForecastReportV04||XmlElement()||
|#|FndDtldEstmtdCshFcstRpt|ISO20022.Camt042001.FundDetailedEstimatedCashForecastReportV04||XmlElement()||
|#|FndDtldConfdCshFcstRpt|ISO20022.Camt043001.FundDetailedConfirmedCashForecastReportV04||XmlElement()||
|#|FndConfdCshFcstRptCxl|ISO20022.Camt044001.FundConfirmedCashForecastReportCancellationV03||XmlElement()||
|#|FndDtldConfdCshFcstRptCxl|ISO20022.Camt045001.FundDetailedConfirmedCashForecastReportCancellationV03||XmlElement()||
|#|GetRsvatn|ISO20022.Camt046001.GetReservationV08||XmlElement()||
|#|RtrRsvatn|ISO20022.Camt047001.ReturnReservationV08||XmlElement()||
|#|ModfyRsvatn|ISO20022.Camt048001.ModifyReservationV07||XmlElement()||
|#|DelRsvatn|ISO20022.Camt049001.DeleteReservationV07||XmlElement()||
|#|LqdtyCdtTrf|ISO20022.Camt050001.LiquidityCreditTransferV07||XmlElement()||
|#|LqdtyDbtTrf|ISO20022.Camt051001.LiquidityDebitTransferV07||XmlElement()||
|#|BkToCstmrAcctRpt|ISO20022.Camt052001.BankToCustomerAccountReportV13||XmlElement()||
|#|BkToCstmrStmt|ISO20022.Camt053001.BankToCustomerStatementV13||XmlElement()||
|#|BkToCstmrDbtCdtNtfctn|ISO20022.Camt054001.BankToCustomerDebitCreditNotificationV13||XmlElement()||
|#|CstmrPmtCxlReq|ISO20022.Camt055001.CustomerPaymentCancellationRequestV12||XmlElement()||
|#|FIToFIPmtCxlReq|ISO20022.Camt056001.FIToFIPaymentCancellationRequestV11||XmlElement()||
|#|NtfctnToRcv|ISO20022.Camt057001.NotificationToReceiveV08||XmlElement()||
|#|NtfctnToRcvCxlAdvc|ISO20022.Camt058001.NotificationToReceiveCancellationAdviceV09||XmlElement()||
|#|NtfctnToRcvStsRpt|ISO20022.Camt059001.NotificationToReceiveStatusReportV08||XmlElement()||
|#|AcctRptgReq|ISO20022.Camt060001.AccountReportingRequestV07||XmlElement()||
|#|PayInCall|ISO20022.Camt061001.PayInCallV02||XmlElement()||
|#|PayInSchdl|ISO20022.Camt062001.PayInScheduleV03||XmlElement()||
|#|PayInEvtAck|ISO20022.Camt063001.PayInEventAcknowledgementV02||XmlElement()||
|#|LmtUtlstnJrnlQry|ISO20022.Camt064001.LimitUtilisationJournalQueryV01||XmlElement()||
|#|LmtUtlstnJrnlRpt|ISO20022.Camt065001.LimitUtilisationJournalReportV01||XmlElement()||
|#|IntraBalMvmntInstr|ISO20022.Camt066001.IntraBalanceMovementInstructionV02||XmlElement()||
|#|IntraBalMvmntStsAdvc|ISO20022.Camt067001.IntraBalanceMovementStatusAdviceV02||XmlElement()||
|#|IntraBalMvmntConf|ISO20022.Camt068001.IntraBalanceMovementConfirmationV02||XmlElement()||
|#|GetStgOrdr|ISO20022.Camt069001.GetStandingOrderV05||XmlElement()||
|#|RtrStgOrdr|ISO20022.Camt070001.ReturnStandingOrderV06||XmlElement()||
|#|DelStgOrdr|ISO20022.Camt071001.DeleteStandingOrderV05||XmlElement()||
|#|IntraBalMvmntModReq|ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02||XmlElement()||
|#|IntraBalMvmntModReqStsAdvc|ISO20022.Camt073001.IntraBalanceMovementModificationRequestStatusAdviceV02||XmlElement()||
|#|IntraBalMvmntCxlReq|ISO20022.Camt074001.IntraBalanceMovementCancellationRequestV02||XmlElement()||
|#|IntraBalMvmntCxlReqStsAdvc|ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02||XmlElement()||
|#|IntraBalMvmntQry|ISO20022.Camt078001.IntraBalanceMovementQueryV02||XmlElement()||
|#|IntraBalMvmntQryRspn|ISO20022.Camt079001.IntraBalanceMovementQueryResponseV02||XmlElement()||
|#|IntraBalMvmntModQry|ISO20022.Camt080001.IntraBalanceMovementModificationQueryV02||XmlElement()||
|#|IntraBalMvmntModRpt|ISO20022.Camt081001.IntraBalanceMovementModificationReportV02||XmlElement()||
|#|IntraBalMvmntCxlQry|ISO20022.Camt082001.IntraBalanceMovementCancellationQueryV02||XmlElement()||
|#|IntraBalMvmntCxlRpt|ISO20022.Camt083001.IntraBalanceMovementCancellationReportV02||XmlElement()||
|#|IntraBalMvmntPstngRpt|ISO20022.Camt084001.IntraBalanceMovementPostingReportV02||XmlElement()||
|#|IntraBalMvmntPdgRpt|ISO20022.Camt085001.IntraBalanceMovementPendingReportV02||XmlElement()||
|#|BkSvcsBllgStmt|ISO20022.Camt086001.BankServicesBillingStatementV05||XmlElement()||
|#|ReqToModfyPmt|ISO20022.Camt087001.RequestToModifyPaymentV09||XmlElement()||
|#|NetRpt|ISO20022.Camt088001.NetReportV03||XmlElement()||
|#|CretLmt|ISO20022.Camt101001.CreateLimitV02||XmlElement()||
|#|CretStgOrdr|ISO20022.Camt102001.CreateStandingOrderV03||XmlElement()||
|#|CretRsvatn|ISO20022.Camt103001.CreateReservationV03||XmlElement()||
|#|CretMmb|ISO20022.Camt104001.CreateMemberV01||XmlElement()||
|#|ChrgsPmtNtfctn|ISO20022.Camt105001.ChargesPaymentNotificationV03||XmlElement()||
|#|ChrgsPmtReq|ISO20022.Camt106001.ChargesPaymentRequestV03||XmlElement()||
|#|ChqPresntmntNtfctn|ISO20022.Camt107001.ChequePresentmentNotificationV02||XmlElement()||
|#|ChqCxlOrStopReq|ISO20022.Camt108001.ChequeCancellationOrStopRequestV02||XmlElement()||
|#|ChqCxlOrStopRpt|ISO20022.Camt109001.ChequeCancellationOrStopReportV02||XmlElement()||
|#|InvstgtnReq|ISO20022.Camt110001.InvestigationRequestV01||XmlElement()||
|#|InvstgtnRspn|ISO20022.Camt111001.InvestigationResponseV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(GetAcct),validElement(RtrAcct),validElement(GetTx),validElement(RtrTx),validElement(ModfyTx),validElement(CclTx),validElement(GetLmt),validElement(RtrLmt),validElement(ModfyLmt),validElement(DelLmt),validElement(GetMmb),validElement(RtrMmb),validElement(ModfyMmb),validElement(GetCcyXchgRate),validElement(RtrCcyXchgRate),validElement(GetBizDayInf),validElement(RtrBizDayInf),validElement(GetGnlBizInf),validElement(RtrGnlBizInf),validElement(BckpPmt),validElement(ModfyStgOrdr),validElement(Rct),validElement(UblToApply),validElement(ClmNonRct),validElement(AddtlPmtInf),validElement(RsltnOfInvstgtn),validElement(NtfctnOfCaseAssgnmt),validElement(RjctInvstgtn),validElement(CclCaseAssgnmt),validElement(ReqForDplct),validElement(Dplct),validElement(PrtryFrmtInvstgtn),validElement(DbtAuthstnRspn),validElement(DbtAuthstnReq),validElement(CaseStsRptReq),validElement(CaseStsRpt),validElement(FndEstmtdCshFcstRpt),validElement(FndConfdCshFcstRpt),validElement(FndDtldEstmtdCshFcstRpt),validElement(FndDtldConfdCshFcstRpt),validElement(FndConfdCshFcstRptCxl),validElement(FndDtldConfdCshFcstRptCxl),validElement(GetRsvatn),validElement(RtrRsvatn),validElement(ModfyRsvatn),validElement(DelRsvatn),validElement(LqdtyCdtTrf),validElement(LqdtyDbtTrf),validElement(BkToCstmrAcctRpt),validElement(BkToCstmrStmt),validElement(BkToCstmrDbtCdtNtfctn),validElement(CstmrPmtCxlReq),validElement(FIToFIPmtCxlReq),validElement(NtfctnToRcv),validElement(NtfctnToRcvCxlAdvc),validElement(NtfctnToRcvStsRpt),validElement(AcctRptgReq),validElement(PayInCall),validElement(PayInSchdl),validElement(PayInEvtAck),validElement(LmtUtlstnJrnlQry),validElement(LmtUtlstnJrnlRpt),validElement(IntraBalMvmntInstr),validElement(IntraBalMvmntStsAdvc),validElement(IntraBalMvmntConf),validElement(GetStgOrdr),validElement(RtrStgOrdr),validElement(DelStgOrdr),validElement(IntraBalMvmntModReq),validElement(IntraBalMvmntModReqStsAdvc),validElement(IntraBalMvmntCxlReq),validElement(IntraBalMvmntCxlReqStsAdvc),validElement(IntraBalMvmntQry),validElement(IntraBalMvmntQryRspn),validElement(IntraBalMvmntModQry),validElement(IntraBalMvmntModRpt),validElement(IntraBalMvmntCxlQry),validElement(IntraBalMvmntCxlRpt),validElement(IntraBalMvmntPstngRpt),validElement(IntraBalMvmntPdgRpt),validElement(BkSvcsBllgStmt),validElement(ReqToModfyPmt),validElement(NetRpt),validElement(CretLmt),validElement(CretStgOrdr),validElement(CretRsvatn),validElement(CretMmb),validElement(ChrgsPmtNtfctn),validElement(ChrgsPmtReq),validElement(ChqPresntmntNtfctn),validElement(ChqCxlOrStopReq),validElement(ChqCxlOrStopRpt),validElement(InvstgtnReq),validElement(InvstgtnRspn))|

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

