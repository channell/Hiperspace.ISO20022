# catp
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Catp.Document {
        # ATMWdrwlReq  : ISO20022.Catp001001.ATMWithdrawalRequestV03
        # ATMWdrwlRspn  : ISO20022.Catp002001.ATMWithdrawalResponseV03
        # ATMWdrwlCmpltnAdvc  : ISO20022.Catp003001.ATMWithdrawalCompletionAdviceV03
        # ATMWdrwlCmpltnAck  : ISO20022.Catp004001.ATMWithdrawalCompletionAcknowledgementV03
        # ATMRjct  : ISO20022.Catp005001.ATMRejectV02
        # ATMNqryReq  : ISO20022.Catp006001.ATMInquiryRequestV03
        # ATMNqryRspn  : ISO20022.Catp007001.ATMInquiryResponseV03
        # ATMCmpltnAdvc  : ISO20022.Catp008001.ATMCompletionAdviceV03
        # ATMCmpltnAck  : ISO20022.Catp009001.ATMCompletionAcknowledgementV03
        # ATMPINMgmtReq  : ISO20022.Catp010001.ATMPINManagementRequestV03
        # ATMPINMgmtRspn  : ISO20022.Catp011001.ATMPINManagementResponseV03
        # ATMDpstReq  : ISO20022.Catp012001.ATMDepositRequestV02
        # ATMDpstRspn  : ISO20022.Catp013001.ATMDepositResponseV02
        # ATMDpstCmpltnAdvc  : ISO20022.Catp014001.ATMDepositCompletionAdviceV02
        # ATMDpstCmpltnAck  : ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02
        # ATMTrfReq  : ISO20022.Catp016001.ATMTransferRequestV02
        # ATMTrfRspn  : ISO20022.Catp017001.ATMTransferResponseV02
    }
    ISO20022.Catp.Document --> ISO20022.Catp001001.ATMWithdrawalRequestV03
    ISO20022.Catp.Document --> ISO20022.Catp002001.ATMWithdrawalResponseV03
    ISO20022.Catp.Document --> ISO20022.Catp003001.ATMWithdrawalCompletionAdviceV03
    ISO20022.Catp.Document --> ISO20022.Catp004001.ATMWithdrawalCompletionAcknowledgementV03
    ISO20022.Catp.Document --> ISO20022.Catp005001.ATMRejectV02
    ISO20022.Catp.Document --> ISO20022.Catp006001.ATMInquiryRequestV03
    ISO20022.Catp.Document --> ISO20022.Catp007001.ATMInquiryResponseV03
    ISO20022.Catp.Document --> ISO20022.Catp008001.ATMCompletionAdviceV03
    ISO20022.Catp.Document --> ISO20022.Catp009001.ATMCompletionAcknowledgementV03
    ISO20022.Catp.Document --> ISO20022.Catp010001.ATMPINManagementRequestV03
    ISO20022.Catp.Document --> ISO20022.Catp011001.ATMPINManagementResponseV03
    ISO20022.Catp.Document --> ISO20022.Catp012001.ATMDepositRequestV02
    ISO20022.Catp.Document --> ISO20022.Catp013001.ATMDepositResponseV02
    ISO20022.Catp.Document --> ISO20022.Catp014001.ATMDepositCompletionAdviceV02
    ISO20022.Catp.Document --> ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02
    ISO20022.Catp.Document --> ISO20022.Catp016001.ATMTransferRequestV02
    ISO20022.Catp.Document --> ISO20022.Catp017001.ATMTransferResponseV02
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

## Entity ISO20022.Catp.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ATMWdrwlReq|ISO20022.Catp001001.ATMWithdrawalRequestV03||XmlElement()||
|#|ATMWdrwlRspn|ISO20022.Catp002001.ATMWithdrawalResponseV03||XmlElement()||
|#|ATMWdrwlCmpltnAdvc|ISO20022.Catp003001.ATMWithdrawalCompletionAdviceV03||XmlElement()||
|#|ATMWdrwlCmpltnAck|ISO20022.Catp004001.ATMWithdrawalCompletionAcknowledgementV03||XmlElement()||
|#|ATMRjct|ISO20022.Catp005001.ATMRejectV02||XmlElement()||
|#|ATMNqryReq|ISO20022.Catp006001.ATMInquiryRequestV03||XmlElement()||
|#|ATMNqryRspn|ISO20022.Catp007001.ATMInquiryResponseV03||XmlElement()||
|#|ATMCmpltnAdvc|ISO20022.Catp008001.ATMCompletionAdviceV03||XmlElement()||
|#|ATMCmpltnAck|ISO20022.Catp009001.ATMCompletionAcknowledgementV03||XmlElement()||
|#|ATMPINMgmtReq|ISO20022.Catp010001.ATMPINManagementRequestV03||XmlElement()||
|#|ATMPINMgmtRspn|ISO20022.Catp011001.ATMPINManagementResponseV03||XmlElement()||
|#|ATMDpstReq|ISO20022.Catp012001.ATMDepositRequestV02||XmlElement()||
|#|ATMDpstRspn|ISO20022.Catp013001.ATMDepositResponseV02||XmlElement()||
|#|ATMDpstCmpltnAdvc|ISO20022.Catp014001.ATMDepositCompletionAdviceV02||XmlElement()||
|#|ATMDpstCmpltnAck|ISO20022.Catp015001.ATMDepositCompletionAcknowledgementV02||XmlElement()||
|#|ATMTrfReq|ISO20022.Catp016001.ATMTransferRequestV02||XmlElement()||
|#|ATMTrfRspn|ISO20022.Catp017001.ATMTransferResponseV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMWdrwlReq),validElement(ATMWdrwlRspn),validElement(ATMWdrwlCmpltnAdvc),validElement(ATMWdrwlCmpltnAck),validElement(ATMRjct),validElement(ATMNqryReq),validElement(ATMNqryRspn),validElement(ATMCmpltnAdvc),validElement(ATMCmpltnAck),validElement(ATMPINMgmtReq),validElement(ATMPINMgmtRspn),validElement(ATMDpstReq),validElement(ATMDpstRspn),validElement(ATMDpstCmpltnAdvc),validElement(ATMDpstCmpltnAck),validElement(ATMTrfReq),validElement(ATMTrfRspn))|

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

