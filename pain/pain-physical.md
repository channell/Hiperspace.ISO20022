# pain-physical
```mermaid
classDiagram
    class ISO20022.Pain.Document {
        # CstmrCdtTrfInitn  : ISO20022.Pain001001.CustomerCreditTransferInitiationV12
        # CstmrPmtStsRpt  : ISO20022.Pain002001.CustomerPaymentStatusReportV14
        # CstmrPmtRvsl  : ISO20022.Pain007001.CustomerPaymentReversalV12
        # CstmrDrctDbtInitn  : ISO20022.Pain008001.CustomerDirectDebitInitiationV11
        # MndtInitnReq  : ISO20022.Pain009001.MandateInitiationRequestV08
        # MndtAmdmntReq  : ISO20022.Pain010001.MandateAmendmentRequestV08
        # MndtCxlReq  : ISO20022.Pain011001.MandateCancellationRequestV08
        # MndtAccptncRpt  : ISO20022.Pain012001.MandateAcceptanceReportV08
        # CdtrPmtActvtnReq  : ISO20022.Pain013001.CreditorPaymentActivationRequestV11
        # CdtrPmtActvtnReqStsRpt  : ISO20022.Pain014001.CreditorPaymentActivationRequestStatusReportV11
        # MndtCpyReq  : ISO20022.Pain017001.MandateCopyRequestV04
        # MndtSspnsnReq  : ISO20022.Pain018001.MandateSuspensionRequestV04
    }
    ISO20022.Pain.Document --> ISO20022.Pain001001.CustomerCreditTransferInitiationV12
    ISO20022.Pain.Document --> ISO20022.Pain002001.CustomerPaymentStatusReportV14
    ISO20022.Pain.Document --> ISO20022.Pain007001.CustomerPaymentReversalV12
    ISO20022.Pain.Document --> ISO20022.Pain008001.CustomerDirectDebitInitiationV11
    ISO20022.Pain.Document --> ISO20022.Pain009001.MandateInitiationRequestV08
    ISO20022.Pain.Document --> ISO20022.Pain010001.MandateAmendmentRequestV08
    ISO20022.Pain.Document --> ISO20022.Pain011001.MandateCancellationRequestV08
    ISO20022.Pain.Document --> ISO20022.Pain012001.MandateAcceptanceReportV08
    ISO20022.Pain.Document --> ISO20022.Pain013001.CreditorPaymentActivationRequestV11
    ISO20022.Pain.Document --> ISO20022.Pain014001.CreditorPaymentActivationRequestStatusReportV11
    ISO20022.Pain.Document --> ISO20022.Pain017001.MandateCopyRequestV04
    ISO20022.Pain.Document --> ISO20022.Pain018001.MandateSuspensionRequestV04
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pain.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CstmrCdtTrfInitn|ISO20022.Pain001001.CustomerCreditTransferInitiationV12||XmlElement()||
|#|CstmrPmtStsRpt|ISO20022.Pain002001.CustomerPaymentStatusReportV14||XmlElement()||
|#|CstmrPmtRvsl|ISO20022.Pain007001.CustomerPaymentReversalV12||XmlElement()||
|#|CstmrDrctDbtInitn|ISO20022.Pain008001.CustomerDirectDebitInitiationV11||XmlElement()||
|#|MndtInitnReq|ISO20022.Pain009001.MandateInitiationRequestV08||XmlElement()||
|#|MndtAmdmntReq|ISO20022.Pain010001.MandateAmendmentRequestV08||XmlElement()||
|#|MndtCxlReq|ISO20022.Pain011001.MandateCancellationRequestV08||XmlElement()||
|#|MndtAccptncRpt|ISO20022.Pain012001.MandateAcceptanceReportV08||XmlElement()||
|#|CdtrPmtActvtnReq|ISO20022.Pain013001.CreditorPaymentActivationRequestV11||XmlElement()||
|#|CdtrPmtActvtnReqStsRpt|ISO20022.Pain014001.CreditorPaymentActivationRequestStatusReportV11||XmlElement()||
|#|MndtCpyReq|ISO20022.Pain017001.MandateCopyRequestV04||XmlElement()||
|#|MndtSspnsnReq|ISO20022.Pain018001.MandateSuspensionRequestV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CstmrCdtTrfInitn),validElement(CstmrPmtStsRpt),validElement(CstmrPmtRvsl),validElement(CstmrDrctDbtInitn),validElement(MndtInitnReq),validElement(MndtAmdmntReq),validElement(MndtCxlReq),validElement(MndtAccptncRpt),validElement(CdtrPmtActvtnReq),validElement(CdtrPmtActvtnReqStsRpt),validElement(MndtCpyReq),validElement(MndtSspnsnReq))|

