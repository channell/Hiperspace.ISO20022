# casp
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Casp.Document {
        # SaleToPOISvcReq  : ISO20022.Casp001001.SaleToPOIServiceRequestV07
        # SaleToPOISvcRspn  : ISO20022.Casp002001.SaleToPOIServiceResponseV07
        # SaleToPOIRcncltnReq  : ISO20022.Casp003001.SaleToPOIReconciliationRequestV07
        # SaleToPOIRcncltnRspn  : ISO20022.Casp004001.SaleToPOIReconciliationResponseV07
        # SaleToPOISsnMgmtReq  : ISO20022.Casp005001.SaleToPOISessionManagementRequestV07
        # SaleToPOISsnMgmtRspn  : ISO20022.Casp006001.SaleToPOISessionManagementResponseV07
        # SaleToPOIAdmstvReq  : ISO20022.Casp007001.SaleToPOIAdministrativeRequestV07
        # SaleToPOIAdmstvRspn  : ISO20022.Casp008001.SaleToPOIAdministrativeResponseV07
        # SaleToPOIRptReq  : ISO20022.Casp009001.SaleToPOIReportRequestV07
        # SaleToPOIRptRspn  : ISO20022.Casp010001.SaleToPOIReportResponseV07
        # SaleToPOIAbrt  : ISO20022.Casp011001.SaleToPOIAbortV07
        # SaleToPOIEvtNtfctn  : ISO20022.Casp012001.SaleToPOIEventNotificationV07
        # SaleToPOIMsgRjctn  : ISO20022.Casp013001.SaleToPOIMessageRejectionV02
        # SaleToPOIMsgStsReq  : ISO20022.Casp014001.SaleToPOIMessageStatusRequestV07
        # SaleToPOIMsgStsRspn  : ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07
        # SaleToPOIDvcReq  : ISO20022.Casp016001.SaleToPOIDeviceRequestV07
        # SaleToPOIDvcRspn  : ISO20022.Casp017001.SaleToPOIDeviceResponseV07
    }
    ISO20022.Casp.Document --> ISO20022.Casp001001.SaleToPOIServiceRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp002001.SaleToPOIServiceResponseV07
    ISO20022.Casp.Document --> ISO20022.Casp003001.SaleToPOIReconciliationRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp004001.SaleToPOIReconciliationResponseV07
    ISO20022.Casp.Document --> ISO20022.Casp005001.SaleToPOISessionManagementRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp006001.SaleToPOISessionManagementResponseV07
    ISO20022.Casp.Document --> ISO20022.Casp007001.SaleToPOIAdministrativeRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp008001.SaleToPOIAdministrativeResponseV07
    ISO20022.Casp.Document --> ISO20022.Casp009001.SaleToPOIReportRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp010001.SaleToPOIReportResponseV07
    ISO20022.Casp.Document --> ISO20022.Casp011001.SaleToPOIAbortV07
    ISO20022.Casp.Document --> ISO20022.Casp012001.SaleToPOIEventNotificationV07
    ISO20022.Casp.Document --> ISO20022.Casp013001.SaleToPOIMessageRejectionV02
    ISO20022.Casp.Document --> ISO20022.Casp014001.SaleToPOIMessageStatusRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07
    ISO20022.Casp.Document --> ISO20022.Casp016001.SaleToPOIDeviceRequestV07
    ISO20022.Casp.Document --> ISO20022.Casp017001.SaleToPOIDeviceResponseV07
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

## Entity ISO20022.Casp.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SaleToPOISvcReq|ISO20022.Casp001001.SaleToPOIServiceRequestV07||XmlElement()||
|#|SaleToPOISvcRspn|ISO20022.Casp002001.SaleToPOIServiceResponseV07||XmlElement()||
|#|SaleToPOIRcncltnReq|ISO20022.Casp003001.SaleToPOIReconciliationRequestV07||XmlElement()||
|#|SaleToPOIRcncltnRspn|ISO20022.Casp004001.SaleToPOIReconciliationResponseV07||XmlElement()||
|#|SaleToPOISsnMgmtReq|ISO20022.Casp005001.SaleToPOISessionManagementRequestV07||XmlElement()||
|#|SaleToPOISsnMgmtRspn|ISO20022.Casp006001.SaleToPOISessionManagementResponseV07||XmlElement()||
|#|SaleToPOIAdmstvReq|ISO20022.Casp007001.SaleToPOIAdministrativeRequestV07||XmlElement()||
|#|SaleToPOIAdmstvRspn|ISO20022.Casp008001.SaleToPOIAdministrativeResponseV07||XmlElement()||
|#|SaleToPOIRptReq|ISO20022.Casp009001.SaleToPOIReportRequestV07||XmlElement()||
|#|SaleToPOIRptRspn|ISO20022.Casp010001.SaleToPOIReportResponseV07||XmlElement()||
|#|SaleToPOIAbrt|ISO20022.Casp011001.SaleToPOIAbortV07||XmlElement()||
|#|SaleToPOIEvtNtfctn|ISO20022.Casp012001.SaleToPOIEventNotificationV07||XmlElement()||
|#|SaleToPOIMsgRjctn|ISO20022.Casp013001.SaleToPOIMessageRejectionV02||XmlElement()||
|#|SaleToPOIMsgStsReq|ISO20022.Casp014001.SaleToPOIMessageStatusRequestV07||XmlElement()||
|#|SaleToPOIMsgStsRspn|ISO20022.Casp015001.SaleToPOIMessageStatusResponseV07||XmlElement()||
|#|SaleToPOIDvcReq|ISO20022.Casp016001.SaleToPOIDeviceRequestV07||XmlElement()||
|#|SaleToPOIDvcRspn|ISO20022.Casp017001.SaleToPOIDeviceResponseV07||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SaleToPOISvcReq),validElement(SaleToPOISvcRspn),validElement(SaleToPOIRcncltnReq),validElement(SaleToPOIRcncltnRspn),validElement(SaleToPOISsnMgmtReq),validElement(SaleToPOISsnMgmtRspn),validElement(SaleToPOIAdmstvReq),validElement(SaleToPOIAdmstvRspn),validElement(SaleToPOIRptReq),validElement(SaleToPOIRptRspn),validElement(SaleToPOIAbrt),validElement(SaleToPOIEvtNtfctn),validElement(SaleToPOIMsgRjctn),validElement(SaleToPOIMsgStsReq),validElement(SaleToPOIMsgStsRspn),validElement(SaleToPOIDvcReq),validElement(SaleToPOIDvcRspn))|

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

