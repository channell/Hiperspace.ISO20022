# tsin
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsin.Document {
        # InvcFincgReq  : ISO20022.Tsin001001.InvoiceFinancingRequestV01
        # InvcFincgReqSts  : ISO20022.Tsin002001.InvoiceFinancingRequestStatusV01
        # InvcFincgCxlReq  : ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01
        # UdrtkgAppl  : ISO20022.Tsin005001.UndertakingApplicationV01
        # InvcAssgnmtReq  : ISO20022.Tsin006001.InvoiceAssignmentRequestV01
        # InvcAssgnmtSts  : ISO20022.Tsin007001.InvoiceAssignmentStatusV01
        # InvcAssgnmtNtfctn  : ISO20022.Tsin008001.InvoiceAssignmentNotificationV01
        # PtyRegnAndGrntReq  : ISO20022.Tsin009001.PartyRegistrationAndGuaranteeRequestV01
        # PtyRegnAndGrntSts  : ISO20022.Tsin010001.PartyRegistrationAndGuaranteeStatusV01
        # PtyRegnAndGrntNtfctn  : ISO20022.Tsin011001.PartyRegistrationAndGuaranteeNotificationV01
        # PtyRegnAndGrntAck  : ISO20022.Tsin012001.PartyRegistrationAndGuaranteeAcknowledgementV01
        # InvcAssgnmtAck  : ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01
    }
    ISO20022.Tsin.Document --> ISO20022.Tsin001001.InvoiceFinancingRequestV01
    ISO20022.Tsin.Document --> ISO20022.Tsin002001.InvoiceFinancingRequestStatusV01
    ISO20022.Tsin.Document --> ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01
    ISO20022.Tsin.Document --> ISO20022.Tsin005001.UndertakingApplicationV01
    ISO20022.Tsin.Document --> ISO20022.Tsin006001.InvoiceAssignmentRequestV01
    ISO20022.Tsin.Document --> ISO20022.Tsin007001.InvoiceAssignmentStatusV01
    ISO20022.Tsin.Document --> ISO20022.Tsin008001.InvoiceAssignmentNotificationV01
    ISO20022.Tsin.Document --> ISO20022.Tsin009001.PartyRegistrationAndGuaranteeRequestV01
    ISO20022.Tsin.Document --> ISO20022.Tsin010001.PartyRegistrationAndGuaranteeStatusV01
    ISO20022.Tsin.Document --> ISO20022.Tsin011001.PartyRegistrationAndGuaranteeNotificationV01
    ISO20022.Tsin.Document --> ISO20022.Tsin012001.PartyRegistrationAndGuaranteeAcknowledgementV01
    ISO20022.Tsin.Document --> ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01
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

## Entity ISO20022.Tsin.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|InvcFincgReq|ISO20022.Tsin001001.InvoiceFinancingRequestV01||XmlElement()||
|#|InvcFincgReqSts|ISO20022.Tsin002001.InvoiceFinancingRequestStatusV01||XmlElement()||
|#|InvcFincgCxlReq|ISO20022.Tsin003001.InvoiceFinancingCancellationRequestV01||XmlElement()||
|#|UdrtkgAppl|ISO20022.Tsin005001.UndertakingApplicationV01||XmlElement()||
|#|InvcAssgnmtReq|ISO20022.Tsin006001.InvoiceAssignmentRequestV01||XmlElement()||
|#|InvcAssgnmtSts|ISO20022.Tsin007001.InvoiceAssignmentStatusV01||XmlElement()||
|#|InvcAssgnmtNtfctn|ISO20022.Tsin008001.InvoiceAssignmentNotificationV01||XmlElement()||
|#|PtyRegnAndGrntReq|ISO20022.Tsin009001.PartyRegistrationAndGuaranteeRequestV01||XmlElement()||
|#|PtyRegnAndGrntSts|ISO20022.Tsin010001.PartyRegistrationAndGuaranteeStatusV01||XmlElement()||
|#|PtyRegnAndGrntNtfctn|ISO20022.Tsin011001.PartyRegistrationAndGuaranteeNotificationV01||XmlElement()||
|#|PtyRegnAndGrntAck|ISO20022.Tsin012001.PartyRegistrationAndGuaranteeAcknowledgementV01||XmlElement()||
|#|InvcAssgnmtAck|ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InvcFincgReq),validElement(InvcFincgReqSts),validElement(InvcFincgCxlReq),validElement(UdrtkgAppl),validElement(InvcAssgnmtReq),validElement(InvcAssgnmtSts),validElement(InvcAssgnmtNtfctn),validElement(PtyRegnAndGrntReq),validElement(PtyRegnAndGrntSts),validElement(PtyRegnAndGrntNtfctn),validElement(PtyRegnAndGrntAck),validElement(InvcAssgnmtAck))|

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

