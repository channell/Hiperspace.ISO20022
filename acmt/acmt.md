# acmt
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Acmt.Document {
        # AcctOpngInstr  : ISO20022.Acmt001001.AccountOpeningInstructionV08
        # AcctDtlsConf  : ISO20022.Acmt002001.AccountDetailsConfirmationV08
        # AcctModInstr  : ISO20022.Acmt003001.AccountModificationInstructionV08
        # ReqForAcctMgmtStsRpt  : ISO20022.Acmt005001.RequestForAccountManagementStatusReportV06
        # AcctMgmtStsRpt  : ISO20022.Acmt006001.AccountManagementStatusReportV07
        # AcctOpngReq  : ISO20022.Acmt007001.AccountOpeningRequestV05
        # AcctOpngAmdmntReq  : ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05
        # AcctOpngAddtlInfReq  : ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04
        # AcctReqAck  : ISO20022.Acmt010001.AccountRequestAcknowledgementV04
        # AcctReqRjctn  : ISO20022.Acmt011001.AccountRequestRejectionV04
        # AcctAddtlInfReq  : ISO20022.Acmt012001.AccountAdditionalInformationRequestV04
        # AcctRptReq  : ISO20022.Acmt013001.AccountReportRequestV04
        # AcctRpt  : ISO20022.Acmt014001.AccountReportV05
        # AcctExcldMndtMntncReq  : ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04
        # AcctExcldMndtMntncAmdmntReq  : ISO20022.Acmt016001.AccountExcludedMandateMaintenanceAmendmentRequestV04
        # AcctMndtMntncReq  : ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04
        # AcctMndtMntncAmdmntReq  : ISO20022.Acmt018001.AccountMandateMaintenanceAmendmentRequestV04
        # AcctClsgReq  : ISO20022.Acmt019001.AccountClosingRequestV04
        # AcctClsgAmdmntReq  : ISO20022.Acmt020001.AccountClosingAmendmentRequestV04
        # AcctClsgAddtlInfReq  : ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04
        # IdModAdvc  : ISO20022.Acmt022001.IdentificationModificationAdviceV04
        # IdVrfctnReq  : ISO20022.Acmt023001.IdentificationVerificationRequestV04
        # IdVrfctnRpt  : ISO20022.Acmt024001.IdentificationVerificationReportV04
        # AcctSwtchInfReq  : ISO20022.Acmt027001.AccountSwitchInformationRequestV05
        # AcctSwtchInfRspn  : ISO20022.Acmt028001.AccountSwitchInformationResponseV05
        # AcctSwtchCclExstgPmt  : ISO20022.Acmt029001.AccountSwitchCancelExistingPaymentV05
        # AcctSwtchReqRdrctn  : ISO20022.Acmt030001.AccountSwitchRequestRedirectionV04
        # AcctSwtchReqBalTrf  : ISO20022.Acmt031001.AccountSwitchRequestBalanceTransferV05
        # AcctSwtchBalTrfAck  : ISO20022.Acmt032001.AccountSwitchBalanceTransferAcknowledgementV05
        # AcctSwtchNtfyAcctSwtchCmplt  : ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02
        # AcctSwtchReqPmt  : ISO20022.Acmt034001.AccountSwitchRequestPaymentV05
        # AcctSwtchPmtRspn  : ISO20022.Acmt035001.AccountSwitchPaymentResponseV02
        # AcctSwtchTermntnSwtch  : ISO20022.Acmt036001.AccountSwitchTerminationSwitchV01
        # AcctSwtchTechRjctn  : ISO20022.Acmt037001.AccountSwitchTechnicalRejectionV02
    }
    ISO20022.Acmt.Document --> ISO20022.Acmt001001.AccountOpeningInstructionV08
    ISO20022.Acmt.Document --> ISO20022.Acmt002001.AccountDetailsConfirmationV08
    ISO20022.Acmt.Document --> ISO20022.Acmt003001.AccountModificationInstructionV08
    ISO20022.Acmt.Document --> ISO20022.Acmt005001.RequestForAccountManagementStatusReportV06
    ISO20022.Acmt.Document --> ISO20022.Acmt006001.AccountManagementStatusReportV07
    ISO20022.Acmt.Document --> ISO20022.Acmt007001.AccountOpeningRequestV05
    ISO20022.Acmt.Document --> ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05
    ISO20022.Acmt.Document --> ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt010001.AccountRequestAcknowledgementV04
    ISO20022.Acmt.Document --> ISO20022.Acmt011001.AccountRequestRejectionV04
    ISO20022.Acmt.Document --> ISO20022.Acmt012001.AccountAdditionalInformationRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt013001.AccountReportRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt014001.AccountReportV05
    ISO20022.Acmt.Document --> ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt016001.AccountExcludedMandateMaintenanceAmendmentRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt018001.AccountMandateMaintenanceAmendmentRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt019001.AccountClosingRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt020001.AccountClosingAmendmentRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt022001.IdentificationModificationAdviceV04
    ISO20022.Acmt.Document --> ISO20022.Acmt023001.IdentificationVerificationRequestV04
    ISO20022.Acmt.Document --> ISO20022.Acmt024001.IdentificationVerificationReportV04
    ISO20022.Acmt.Document --> ISO20022.Acmt027001.AccountSwitchInformationRequestV05
    ISO20022.Acmt.Document --> ISO20022.Acmt028001.AccountSwitchInformationResponseV05
    ISO20022.Acmt.Document --> ISO20022.Acmt029001.AccountSwitchCancelExistingPaymentV05
    ISO20022.Acmt.Document --> ISO20022.Acmt030001.AccountSwitchRequestRedirectionV04
    ISO20022.Acmt.Document --> ISO20022.Acmt031001.AccountSwitchRequestBalanceTransferV05
    ISO20022.Acmt.Document --> ISO20022.Acmt032001.AccountSwitchBalanceTransferAcknowledgementV05
    ISO20022.Acmt.Document --> ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02
    ISO20022.Acmt.Document --> ISO20022.Acmt034001.AccountSwitchRequestPaymentV05
    ISO20022.Acmt.Document --> ISO20022.Acmt035001.AccountSwitchPaymentResponseV02
    ISO20022.Acmt.Document --> ISO20022.Acmt036001.AccountSwitchTerminationSwitchV01
    ISO20022.Acmt.Document --> ISO20022.Acmt037001.AccountSwitchTechnicalRejectionV02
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

## Entity ISO20022.Acmt.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AcctOpngInstr|ISO20022.Acmt001001.AccountOpeningInstructionV08||XmlElement()||
|#|AcctDtlsConf|ISO20022.Acmt002001.AccountDetailsConfirmationV08||XmlElement()||
|#|AcctModInstr|ISO20022.Acmt003001.AccountModificationInstructionV08||XmlElement()||
|#|ReqForAcctMgmtStsRpt|ISO20022.Acmt005001.RequestForAccountManagementStatusReportV06||XmlElement()||
|#|AcctMgmtStsRpt|ISO20022.Acmt006001.AccountManagementStatusReportV07||XmlElement()||
|#|AcctOpngReq|ISO20022.Acmt007001.AccountOpeningRequestV05||XmlElement()||
|#|AcctOpngAmdmntReq|ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05||XmlElement()||
|#|AcctOpngAddtlInfReq|ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04||XmlElement()||
|#|AcctReqAck|ISO20022.Acmt010001.AccountRequestAcknowledgementV04||XmlElement()||
|#|AcctReqRjctn|ISO20022.Acmt011001.AccountRequestRejectionV04||XmlElement()||
|#|AcctAddtlInfReq|ISO20022.Acmt012001.AccountAdditionalInformationRequestV04||XmlElement()||
|#|AcctRptReq|ISO20022.Acmt013001.AccountReportRequestV04||XmlElement()||
|#|AcctRpt|ISO20022.Acmt014001.AccountReportV05||XmlElement()||
|#|AcctExcldMndtMntncReq|ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04||XmlElement()||
|#|AcctExcldMndtMntncAmdmntReq|ISO20022.Acmt016001.AccountExcludedMandateMaintenanceAmendmentRequestV04||XmlElement()||
|#|AcctMndtMntncReq|ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04||XmlElement()||
|#|AcctMndtMntncAmdmntReq|ISO20022.Acmt018001.AccountMandateMaintenanceAmendmentRequestV04||XmlElement()||
|#|AcctClsgReq|ISO20022.Acmt019001.AccountClosingRequestV04||XmlElement()||
|#|AcctClsgAmdmntReq|ISO20022.Acmt020001.AccountClosingAmendmentRequestV04||XmlElement()||
|#|AcctClsgAddtlInfReq|ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04||XmlElement()||
|#|IdModAdvc|ISO20022.Acmt022001.IdentificationModificationAdviceV04||XmlElement()||
|#|IdVrfctnReq|ISO20022.Acmt023001.IdentificationVerificationRequestV04||XmlElement()||
|#|IdVrfctnRpt|ISO20022.Acmt024001.IdentificationVerificationReportV04||XmlElement()||
|#|AcctSwtchInfReq|ISO20022.Acmt027001.AccountSwitchInformationRequestV05||XmlElement()||
|#|AcctSwtchInfRspn|ISO20022.Acmt028001.AccountSwitchInformationResponseV05||XmlElement()||
|#|AcctSwtchCclExstgPmt|ISO20022.Acmt029001.AccountSwitchCancelExistingPaymentV05||XmlElement()||
|#|AcctSwtchReqRdrctn|ISO20022.Acmt030001.AccountSwitchRequestRedirectionV04||XmlElement()||
|#|AcctSwtchReqBalTrf|ISO20022.Acmt031001.AccountSwitchRequestBalanceTransferV05||XmlElement()||
|#|AcctSwtchBalTrfAck|ISO20022.Acmt032001.AccountSwitchBalanceTransferAcknowledgementV05||XmlElement()||
|#|AcctSwtchNtfyAcctSwtchCmplt|ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02||XmlElement()||
|#|AcctSwtchReqPmt|ISO20022.Acmt034001.AccountSwitchRequestPaymentV05||XmlElement()||
|#|AcctSwtchPmtRspn|ISO20022.Acmt035001.AccountSwitchPaymentResponseV02||XmlElement()||
|#|AcctSwtchTermntnSwtch|ISO20022.Acmt036001.AccountSwitchTerminationSwitchV01||XmlElement()||
|#|AcctSwtchTechRjctn|ISO20022.Acmt037001.AccountSwitchTechnicalRejectionV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctOpngInstr),validElement(AcctDtlsConf),validElement(AcctModInstr),validElement(ReqForAcctMgmtStsRpt),validElement(AcctMgmtStsRpt),validElement(AcctOpngReq),validElement(AcctOpngAmdmntReq),validElement(AcctOpngAddtlInfReq),validElement(AcctReqAck),validElement(AcctReqRjctn),validElement(AcctAddtlInfReq),validElement(AcctRptReq),validElement(AcctRpt),validElement(AcctExcldMndtMntncReq),validElement(AcctExcldMndtMntncAmdmntReq),validElement(AcctMndtMntncReq),validElement(AcctMndtMntncAmdmntReq),validElement(AcctClsgReq),validElement(AcctClsgAmdmntReq),validElement(AcctClsgAddtlInfReq),validElement(IdModAdvc),validElement(IdVrfctnReq),validElement(IdVrfctnRpt),validElement(AcctSwtchInfReq),validElement(AcctSwtchInfRspn),validElement(AcctSwtchCclExstgPmt),validElement(AcctSwtchReqRdrctn),validElement(AcctSwtchReqBalTrf),validElement(AcctSwtchBalTrfAck),validElement(AcctSwtchNtfyAcctSwtchCmplt),validElement(AcctSwtchReqPmt),validElement(AcctSwtchPmtRspn),validElement(AcctSwtchTermntnSwtch),validElement(AcctSwtchTechRjctn))|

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

