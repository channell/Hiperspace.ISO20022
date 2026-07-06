# cain
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cain.Document {
        # AuthstnInitn  : ISO20022.Cain001001.AuthorisationInitiationV04
        # AuthstnRspn  : ISO20022.Cain002001.AuthorisationResponseV04
        # FinInitn  : ISO20022.Cain003001.FinancialInitiationV04
        # FinRspn  : ISO20022.Cain004001.FinancialResponseV04
        # RvslInitn  : ISO20022.Cain005001.ReversalInitiationV04
        # RvslRspn  : ISO20022.Cain006001.ReversalResponseV04
        # RtrvlFlfmtInitn  : ISO20022.Cain014001.RetrievalFulfilmentInitiationV03
        # RtrvlFlfmtRspn  : ISO20022.Cain015001.RetrievalFulfilmentResponseV03
        # NqryInitn  : ISO20022.Cain016001.InquiryInitiationV03
        # NqryRspn  : ISO20022.Cain017001.InquiryResponseV03
        # VrfctnInitn  : ISO20022.Cain018001.VerificationInitiationV03
        # VrfctnRspn  : ISO20022.Cain019001.VerificationResponseV03
        # Amdmnt  : ISO20022.Cain020001.AmendmentV03
        # RtrvlInitn  : ISO20022.Cain021001.RetrievalInitiationV03
        # RtrvlRspn  : ISO20022.Cain022001.RetrievalResponseV03
        # CardMgmtInitn  : ISO20022.Cain023001.CardManagementInitiationV03
        # CardMgmtRspn  : ISO20022.Cain024001.CardManagementResponseV03
        # AdddmInitn  : ISO20022.Cain025001.AddendumInitiationV03
        # AdddmRspn  : ISO20022.Cain026001.AddendumResponseV03
        # ChrgBckInitn  : ISO20022.Cain027001.ChargeBackInitiationV03
        # ChrgBckRspn  : ISO20022.Cain028001.ChargeBackResponseV03
    }
    ISO20022.Cain.Document --> ISO20022.Cain001001.AuthorisationInitiationV04
    ISO20022.Cain.Document --> ISO20022.Cain002001.AuthorisationResponseV04
    ISO20022.Cain.Document --> ISO20022.Cain003001.FinancialInitiationV04
    ISO20022.Cain.Document --> ISO20022.Cain004001.FinancialResponseV04
    ISO20022.Cain.Document --> ISO20022.Cain005001.ReversalInitiationV04
    ISO20022.Cain.Document --> ISO20022.Cain006001.ReversalResponseV04
    ISO20022.Cain.Document --> ISO20022.Cain014001.RetrievalFulfilmentInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain015001.RetrievalFulfilmentResponseV03
    ISO20022.Cain.Document --> ISO20022.Cain016001.InquiryInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain017001.InquiryResponseV03
    ISO20022.Cain.Document --> ISO20022.Cain018001.VerificationInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain019001.VerificationResponseV03
    ISO20022.Cain.Document --> ISO20022.Cain020001.AmendmentV03
    ISO20022.Cain.Document --> ISO20022.Cain021001.RetrievalInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain022001.RetrievalResponseV03
    ISO20022.Cain.Document --> ISO20022.Cain023001.CardManagementInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain024001.CardManagementResponseV03
    ISO20022.Cain.Document --> ISO20022.Cain025001.AddendumInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain026001.AddendumResponseV03
    ISO20022.Cain.Document --> ISO20022.Cain027001.ChargeBackInitiationV03
    ISO20022.Cain.Document --> ISO20022.Cain028001.ChargeBackResponseV03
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

## Entity ISO20022.Cain.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AuthstnInitn|ISO20022.Cain001001.AuthorisationInitiationV04||XmlElement()||
|#|AuthstnRspn|ISO20022.Cain002001.AuthorisationResponseV04||XmlElement()||
|#|FinInitn|ISO20022.Cain003001.FinancialInitiationV04||XmlElement()||
|#|FinRspn|ISO20022.Cain004001.FinancialResponseV04||XmlElement()||
|#|RvslInitn|ISO20022.Cain005001.ReversalInitiationV04||XmlElement()||
|#|RvslRspn|ISO20022.Cain006001.ReversalResponseV04||XmlElement()||
|#|RtrvlFlfmtInitn|ISO20022.Cain014001.RetrievalFulfilmentInitiationV03||XmlElement()||
|#|RtrvlFlfmtRspn|ISO20022.Cain015001.RetrievalFulfilmentResponseV03||XmlElement()||
|#|NqryInitn|ISO20022.Cain016001.InquiryInitiationV03||XmlElement()||
|#|NqryRspn|ISO20022.Cain017001.InquiryResponseV03||XmlElement()||
|#|VrfctnInitn|ISO20022.Cain018001.VerificationInitiationV03||XmlElement()||
|#|VrfctnRspn|ISO20022.Cain019001.VerificationResponseV03||XmlElement()||
|#|Amdmnt|ISO20022.Cain020001.AmendmentV03||XmlElement()||
|#|RtrvlInitn|ISO20022.Cain021001.RetrievalInitiationV03||XmlElement()||
|#|RtrvlRspn|ISO20022.Cain022001.RetrievalResponseV03||XmlElement()||
|#|CardMgmtInitn|ISO20022.Cain023001.CardManagementInitiationV03||XmlElement()||
|#|CardMgmtRspn|ISO20022.Cain024001.CardManagementResponseV03||XmlElement()||
|#|AdddmInitn|ISO20022.Cain025001.AddendumInitiationV03||XmlElement()||
|#|AdddmRspn|ISO20022.Cain026001.AddendumResponseV03||XmlElement()||
|#|ChrgBckInitn|ISO20022.Cain027001.ChargeBackInitiationV03||XmlElement()||
|#|ChrgBckRspn|ISO20022.Cain028001.ChargeBackResponseV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AuthstnInitn),validElement(AuthstnRspn),validElement(FinInitn),validElement(FinRspn),validElement(RvslInitn),validElement(RvslRspn),validElement(RtrvlFlfmtInitn),validElement(RtrvlFlfmtRspn),validElement(NqryInitn),validElement(NqryRspn),validElement(VrfctnInitn),validElement(VrfctnRspn),validElement(Amdmnt),validElement(RtrvlInitn),validElement(RtrvlRspn),validElement(CardMgmtInitn),validElement(CardMgmtRspn),validElement(AdddmInitn),validElement(AdddmRspn),validElement(ChrgBckInitn),validElement(ChrgBckRspn))|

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

