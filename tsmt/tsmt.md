# tsmt
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsmt.Document {
        # Ack  : ISO20022.Tsmt001001.AcknowledgementV03
        # ActvtyRpt  : ISO20022.Tsmt002001.ActivityReportV04
        # ActvtyReqRpt  : ISO20022.Tsmt003001.ActivityReportRequestV03
        # ActvtyRptSetUpReq  : ISO20022.Tsmt004001.ActivityReportSetUpRequestV02
        # AmdmntAccptnc  : ISO20022.Tsmt005001.AmendmentAcceptanceV02
        # AmdmntAccptncNtfctn  : ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03
        # AmdmntRjctn  : ISO20022.Tsmt007001.AmendmentRejectionV02
        # AmdmntRjctnNtfctn  : ISO20022.Tsmt008001.AmendmentRejectionNotificationV03
        # BaselnAmdmntReq  : ISO20022.Tsmt009001.BaselineAmendmentRequestV05
        # BaselnMtchRpt  : ISO20022.Tsmt010001.BaselineMatchReportV03
        # BaselnRpt  : ISO20022.Tsmt011001.BaselineReportV04
        # BaselnReSubmissn  : ISO20022.Tsmt012001.BaselineReSubmissionV05
        # DataSetMtchRpt  : ISO20022.Tsmt013001.DataSetMatchReportV03
        # DataSetSubmissn  : ISO20022.Tsmt014001.DataSetSubmissionV05
        # DltaRpt  : ISO20022.Tsmt015001.DeltaReportV03
        # ErrRpt  : ISO20022.Tsmt016001.ErrorReportV03
        # FwdDataSetSubmissnRpt  : ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05
        # FullPushThrghRpt  : ISO20022.Tsmt018001.FullPushThroughReportV05
        # InitlBaselnSubmissn  : ISO20022.Tsmt019001.InitialBaselineSubmissionV05
        # MisMtchAccptnc  : ISO20022.Tsmt020001.MisMatchAcceptanceV02
        # MisMtchAccptncNtfctn  : ISO20022.Tsmt021001.MisMatchAcceptanceNotificationV03
        # MisMtchRjctn  : ISO20022.Tsmt022001.MisMatchRejectionV02
        # MisMtchRjctnNtfctn  : ISO20022.Tsmt023001.MisMatchRejectionNotificationV03
        # ActnRmndr  : ISO20022.Tsmt024001.ActionReminderV03
        # StsChngNtfctn  : ISO20022.Tsmt025001.StatusChangeNotificationV03
        # StsChngReq  : ISO20022.Tsmt026001.StatusChangeRequestV02
        # StsChngReqAccptnc  : ISO20022.Tsmt027001.StatusChangeRequestAcceptanceV02
        # StsChngReqNtfctn  : ISO20022.Tsmt028001.StatusChangeRequestNotificationV03
        # StsChngReqRjctn  : ISO20022.Tsmt029001.StatusChangeRequestRejectionV02
        # StsChngReqRjctnNtfctn  : ISO20022.Tsmt030001.StatusChangeRequestRejectionNotificationV03
        # StsXtnsnReqAccptnc  : ISO20022.Tsmt031001.StatusExtensionRequestAcceptanceV03
        # StsXtnsnNtfctn  : ISO20022.Tsmt032001.StatusExtensionNotificationV03
        # StsXtnsnReqRjctn  : ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03
        # StsXtnsnRjctnNtfctn  : ISO20022.Tsmt034001.StatusExtensionRejectionNotificationV03
        # StsXtnsnReq  : ISO20022.Tsmt035001.StatusExtensionRequestV03
        # StsXtnsnReqNtfctn  : ISO20022.Tsmt036001.StatusExtensionRequestNotificationV03
        # StsRptReq  : ISO20022.Tsmt038001.StatusReportRequestV03
        # TmOutNtfctn  : ISO20022.Tsmt040001.TimeOutNotificationV03
        # TxRpt  : ISO20022.Tsmt041001.TransactionReportV03
        # TxRptReq  : ISO20022.Tsmt042001.TransactionReportRequestV03
        # InttToPayNtfctn  : ISO20022.Tsmt044001.IntentToPayNotificationV02
        # FwdInttToPayNtfctn  : ISO20022.Tsmt045001.ForwardIntentToPayNotificationV02
        # InttToPayRpt  : ISO20022.Tsmt046001.IntentToPayReportV01
        # SpclReq  : ISO20022.Tsmt047001.SpecialRequestV01
        # SpclNtfctn  : ISO20022.Tsmt048001.SpecialNotificationV01
        # RoleAndBaselnAccptnc  : ISO20022.Tsmt049001.RoleAndBaselineAcceptanceV01
        # RoleAndBaselnRjctn  : ISO20022.Tsmt050001.RoleAndBaselineRejectionV01
        # RoleAndBaselnAccptncNtfctn  : ISO20022.Tsmt051001.RoleAndBaselineAcceptanceNotificationV01
        # RoleAndBaselnRjctnNtfctn  : ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01
        # InvcPmtRcncltnAdvc  : ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01
        # InvcPmtRcncltnSts  : ISO20022.Tsmt054001.InvoicePaymentReconciliationStatusV01
        # PtyEvtAdvc  : ISO20022.Tsmt055001.PartyEventAdviceV01
    }
    ISO20022.Tsmt.Document --> ISO20022.Tsmt001001.AcknowledgementV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt002001.ActivityReportV04
    ISO20022.Tsmt.Document --> ISO20022.Tsmt003001.ActivityReportRequestV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt004001.ActivityReportSetUpRequestV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt005001.AmendmentAcceptanceV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt007001.AmendmentRejectionV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt008001.AmendmentRejectionNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt009001.BaselineAmendmentRequestV05
    ISO20022.Tsmt.Document --> ISO20022.Tsmt010001.BaselineMatchReportV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt011001.BaselineReportV04
    ISO20022.Tsmt.Document --> ISO20022.Tsmt012001.BaselineReSubmissionV05
    ISO20022.Tsmt.Document --> ISO20022.Tsmt013001.DataSetMatchReportV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt014001.DataSetSubmissionV05
    ISO20022.Tsmt.Document --> ISO20022.Tsmt015001.DeltaReportV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt016001.ErrorReportV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05
    ISO20022.Tsmt.Document --> ISO20022.Tsmt018001.FullPushThroughReportV05
    ISO20022.Tsmt.Document --> ISO20022.Tsmt019001.InitialBaselineSubmissionV05
    ISO20022.Tsmt.Document --> ISO20022.Tsmt020001.MisMatchAcceptanceV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt021001.MisMatchAcceptanceNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt022001.MisMatchRejectionV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt023001.MisMatchRejectionNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt024001.ActionReminderV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt025001.StatusChangeNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt026001.StatusChangeRequestV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt027001.StatusChangeRequestAcceptanceV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt028001.StatusChangeRequestNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt029001.StatusChangeRequestRejectionV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt030001.StatusChangeRequestRejectionNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt031001.StatusExtensionRequestAcceptanceV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt032001.StatusExtensionNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt034001.StatusExtensionRejectionNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt035001.StatusExtensionRequestV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt036001.StatusExtensionRequestNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt038001.StatusReportRequestV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt040001.TimeOutNotificationV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt041001.TransactionReportV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt042001.TransactionReportRequestV03
    ISO20022.Tsmt.Document --> ISO20022.Tsmt044001.IntentToPayNotificationV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt045001.ForwardIntentToPayNotificationV02
    ISO20022.Tsmt.Document --> ISO20022.Tsmt046001.IntentToPayReportV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt047001.SpecialRequestV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt048001.SpecialNotificationV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt049001.RoleAndBaselineAcceptanceV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt050001.RoleAndBaselineRejectionV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt051001.RoleAndBaselineAcceptanceNotificationV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt054001.InvoicePaymentReconciliationStatusV01
    ISO20022.Tsmt.Document --> ISO20022.Tsmt055001.PartyEventAdviceV01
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

## Entity ISO20022.Tsmt.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Ack|ISO20022.Tsmt001001.AcknowledgementV03||XmlElement()||
|#|ActvtyRpt|ISO20022.Tsmt002001.ActivityReportV04||XmlElement()||
|#|ActvtyReqRpt|ISO20022.Tsmt003001.ActivityReportRequestV03||XmlElement()||
|#|ActvtyRptSetUpReq|ISO20022.Tsmt004001.ActivityReportSetUpRequestV02||XmlElement()||
|#|AmdmntAccptnc|ISO20022.Tsmt005001.AmendmentAcceptanceV02||XmlElement()||
|#|AmdmntAccptncNtfctn|ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03||XmlElement()||
|#|AmdmntRjctn|ISO20022.Tsmt007001.AmendmentRejectionV02||XmlElement()||
|#|AmdmntRjctnNtfctn|ISO20022.Tsmt008001.AmendmentRejectionNotificationV03||XmlElement()||
|#|BaselnAmdmntReq|ISO20022.Tsmt009001.BaselineAmendmentRequestV05||XmlElement()||
|#|BaselnMtchRpt|ISO20022.Tsmt010001.BaselineMatchReportV03||XmlElement()||
|#|BaselnRpt|ISO20022.Tsmt011001.BaselineReportV04||XmlElement()||
|#|BaselnReSubmissn|ISO20022.Tsmt012001.BaselineReSubmissionV05||XmlElement()||
|#|DataSetMtchRpt|ISO20022.Tsmt013001.DataSetMatchReportV03||XmlElement()||
|#|DataSetSubmissn|ISO20022.Tsmt014001.DataSetSubmissionV05||XmlElement()||
|#|DltaRpt|ISO20022.Tsmt015001.DeltaReportV03||XmlElement()||
|#|ErrRpt|ISO20022.Tsmt016001.ErrorReportV03||XmlElement()||
|#|FwdDataSetSubmissnRpt|ISO20022.Tsmt017001.ForwardDataSetSubmissionReportV05||XmlElement()||
|#|FullPushThrghRpt|ISO20022.Tsmt018001.FullPushThroughReportV05||XmlElement()||
|#|InitlBaselnSubmissn|ISO20022.Tsmt019001.InitialBaselineSubmissionV05||XmlElement()||
|#|MisMtchAccptnc|ISO20022.Tsmt020001.MisMatchAcceptanceV02||XmlElement()||
|#|MisMtchAccptncNtfctn|ISO20022.Tsmt021001.MisMatchAcceptanceNotificationV03||XmlElement()||
|#|MisMtchRjctn|ISO20022.Tsmt022001.MisMatchRejectionV02||XmlElement()||
|#|MisMtchRjctnNtfctn|ISO20022.Tsmt023001.MisMatchRejectionNotificationV03||XmlElement()||
|#|ActnRmndr|ISO20022.Tsmt024001.ActionReminderV03||XmlElement()||
|#|StsChngNtfctn|ISO20022.Tsmt025001.StatusChangeNotificationV03||XmlElement()||
|#|StsChngReq|ISO20022.Tsmt026001.StatusChangeRequestV02||XmlElement()||
|#|StsChngReqAccptnc|ISO20022.Tsmt027001.StatusChangeRequestAcceptanceV02||XmlElement()||
|#|StsChngReqNtfctn|ISO20022.Tsmt028001.StatusChangeRequestNotificationV03||XmlElement()||
|#|StsChngReqRjctn|ISO20022.Tsmt029001.StatusChangeRequestRejectionV02||XmlElement()||
|#|StsChngReqRjctnNtfctn|ISO20022.Tsmt030001.StatusChangeRequestRejectionNotificationV03||XmlElement()||
|#|StsXtnsnReqAccptnc|ISO20022.Tsmt031001.StatusExtensionRequestAcceptanceV03||XmlElement()||
|#|StsXtnsnNtfctn|ISO20022.Tsmt032001.StatusExtensionNotificationV03||XmlElement()||
|#|StsXtnsnReqRjctn|ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03||XmlElement()||
|#|StsXtnsnRjctnNtfctn|ISO20022.Tsmt034001.StatusExtensionRejectionNotificationV03||XmlElement()||
|#|StsXtnsnReq|ISO20022.Tsmt035001.StatusExtensionRequestV03||XmlElement()||
|#|StsXtnsnReqNtfctn|ISO20022.Tsmt036001.StatusExtensionRequestNotificationV03||XmlElement()||
|#|StsRptReq|ISO20022.Tsmt038001.StatusReportRequestV03||XmlElement()||
|#|TmOutNtfctn|ISO20022.Tsmt040001.TimeOutNotificationV03||XmlElement()||
|#|TxRpt|ISO20022.Tsmt041001.TransactionReportV03||XmlElement()||
|#|TxRptReq|ISO20022.Tsmt042001.TransactionReportRequestV03||XmlElement()||
|#|InttToPayNtfctn|ISO20022.Tsmt044001.IntentToPayNotificationV02||XmlElement()||
|#|FwdInttToPayNtfctn|ISO20022.Tsmt045001.ForwardIntentToPayNotificationV02||XmlElement()||
|#|InttToPayRpt|ISO20022.Tsmt046001.IntentToPayReportV01||XmlElement()||
|#|SpclReq|ISO20022.Tsmt047001.SpecialRequestV01||XmlElement()||
|#|SpclNtfctn|ISO20022.Tsmt048001.SpecialNotificationV01||XmlElement()||
|#|RoleAndBaselnAccptnc|ISO20022.Tsmt049001.RoleAndBaselineAcceptanceV01||XmlElement()||
|#|RoleAndBaselnRjctn|ISO20022.Tsmt050001.RoleAndBaselineRejectionV01||XmlElement()||
|#|RoleAndBaselnAccptncNtfctn|ISO20022.Tsmt051001.RoleAndBaselineAcceptanceNotificationV01||XmlElement()||
|#|RoleAndBaselnRjctnNtfctn|ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01||XmlElement()||
|#|InvcPmtRcncltnAdvc|ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01||XmlElement()||
|#|InvcPmtRcncltnSts|ISO20022.Tsmt054001.InvoicePaymentReconciliationStatusV01||XmlElement()||
|#|PtyEvtAdvc|ISO20022.Tsmt055001.PartyEventAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ack),validElement(ActvtyRpt),validElement(ActvtyReqRpt),validElement(ActvtyRptSetUpReq),validElement(AmdmntAccptnc),validElement(AmdmntAccptncNtfctn),validElement(AmdmntRjctn),validElement(AmdmntRjctnNtfctn),validElement(BaselnAmdmntReq),validElement(BaselnMtchRpt),validElement(BaselnRpt),validElement(BaselnReSubmissn),validElement(DataSetMtchRpt),validElement(DataSetSubmissn),validElement(DltaRpt),validElement(ErrRpt),validElement(FwdDataSetSubmissnRpt),validElement(FullPushThrghRpt),validElement(InitlBaselnSubmissn),validElement(MisMtchAccptnc),validElement(MisMtchAccptncNtfctn),validElement(MisMtchRjctn),validElement(MisMtchRjctnNtfctn),validElement(ActnRmndr),validElement(StsChngNtfctn),validElement(StsChngReq),validElement(StsChngReqAccptnc),validElement(StsChngReqNtfctn),validElement(StsChngReqRjctn),validElement(StsChngReqRjctnNtfctn),validElement(StsXtnsnReqAccptnc),validElement(StsXtnsnNtfctn),validElement(StsXtnsnReqRjctn),validElement(StsXtnsnRjctnNtfctn),validElement(StsXtnsnReq),validElement(StsXtnsnReqNtfctn),validElement(StsRptReq),validElement(TmOutNtfctn),validElement(TxRpt),validElement(TxRptReq),validElement(InttToPayNtfctn),validElement(FwdInttToPayNtfctn),validElement(InttToPayRpt),validElement(SpclReq),validElement(SpclNtfctn),validElement(RoleAndBaselnAccptnc),validElement(RoleAndBaselnRjctn),validElement(RoleAndBaselnAccptncNtfctn),validElement(RoleAndBaselnRjctnNtfctn),validElement(InvcPmtRcncltnAdvc),validElement(InvcPmtRcncltnSts),validElement(PtyEvtAdvc))|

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

