# caam
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caam.Document {
        # ATMDvcRpt  : ISO20022.Caam001001.ATMDeviceReportV04
        # ATMDvcCtrl  : ISO20022.Caam002001.ATMDeviceControlV04
        # ATMKeyDwnldReq  : ISO20022.Caam003001.ATMKeyDownloadRequestV04
        # ATMKeyDwnldRspn  : ISO20022.Caam004001.ATMKeyDownloadResponseV04
        # ATMDgnstcReq  : ISO20022.Caam005001.ATMDiagnosticRequestV03
        # ATMDgnstcRspn  : ISO20022.Caam006001.ATMDiagnosticResponseV02
        # HstToATMReq  : ISO20022.Caam007001.HostToATMRequestV01
        # HstToATMAck  : ISO20022.Caam008001.HostToATMAcknowledgementV01
        # ATMRcncltnAdvc  : ISO20022.Caam009001.ATMReconciliationAdviceV03
        # ATMRcncltnAck  : ISO20022.Caam010001.ATMReconciliationAcknowledgementV03
        # ATMXcptnAdvc  : ISO20022.Caam011001.ATMExceptionAdviceV02
        # ATMXcptnAck  : ISO20022.Caam012001.ATMExceptionAcknowledgementV02
        # ATMCfgtnRpt  : ISO20022.Caam013001.ATMConfigurationReportV01
        # ATMCfgtnCtrl  : ISO20022.Caam014001.ATMConfigurationControlV01
        # ATMRcncltnReq  : ISO20022.Caam015001.ATMReconciliationRequestV01
        # ATMRcncltnRspn  : ISO20022.Caam016001.ATMReconciliationResponseV01
    }
    ISO20022.Caam.Document --> ISO20022.Caam001001.ATMDeviceReportV04
    ISO20022.Caam.Document --> ISO20022.Caam002001.ATMDeviceControlV04
    ISO20022.Caam.Document --> ISO20022.Caam003001.ATMKeyDownloadRequestV04
    ISO20022.Caam.Document --> ISO20022.Caam004001.ATMKeyDownloadResponseV04
    ISO20022.Caam.Document --> ISO20022.Caam005001.ATMDiagnosticRequestV03
    ISO20022.Caam.Document --> ISO20022.Caam006001.ATMDiagnosticResponseV02
    ISO20022.Caam.Document --> ISO20022.Caam007001.HostToATMRequestV01
    ISO20022.Caam.Document --> ISO20022.Caam008001.HostToATMAcknowledgementV01
    ISO20022.Caam.Document --> ISO20022.Caam009001.ATMReconciliationAdviceV03
    ISO20022.Caam.Document --> ISO20022.Caam010001.ATMReconciliationAcknowledgementV03
    ISO20022.Caam.Document --> ISO20022.Caam011001.ATMExceptionAdviceV02
    ISO20022.Caam.Document --> ISO20022.Caam012001.ATMExceptionAcknowledgementV02
    ISO20022.Caam.Document --> ISO20022.Caam013001.ATMConfigurationReportV01
    ISO20022.Caam.Document --> ISO20022.Caam014001.ATMConfigurationControlV01
    ISO20022.Caam.Document --> ISO20022.Caam015001.ATMReconciliationRequestV01
    ISO20022.Caam.Document --> ISO20022.Caam016001.ATMReconciliationResponseV01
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

## Entity ISO20022.Caam.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ATMDvcRpt|ISO20022.Caam001001.ATMDeviceReportV04||XmlElement()||
|#|ATMDvcCtrl|ISO20022.Caam002001.ATMDeviceControlV04||XmlElement()||
|#|ATMKeyDwnldReq|ISO20022.Caam003001.ATMKeyDownloadRequestV04||XmlElement()||
|#|ATMKeyDwnldRspn|ISO20022.Caam004001.ATMKeyDownloadResponseV04||XmlElement()||
|#|ATMDgnstcReq|ISO20022.Caam005001.ATMDiagnosticRequestV03||XmlElement()||
|#|ATMDgnstcRspn|ISO20022.Caam006001.ATMDiagnosticResponseV02||XmlElement()||
|#|HstToATMReq|ISO20022.Caam007001.HostToATMRequestV01||XmlElement()||
|#|HstToATMAck|ISO20022.Caam008001.HostToATMAcknowledgementV01||XmlElement()||
|#|ATMRcncltnAdvc|ISO20022.Caam009001.ATMReconciliationAdviceV03||XmlElement()||
|#|ATMRcncltnAck|ISO20022.Caam010001.ATMReconciliationAcknowledgementV03||XmlElement()||
|#|ATMXcptnAdvc|ISO20022.Caam011001.ATMExceptionAdviceV02||XmlElement()||
|#|ATMXcptnAck|ISO20022.Caam012001.ATMExceptionAcknowledgementV02||XmlElement()||
|#|ATMCfgtnRpt|ISO20022.Caam013001.ATMConfigurationReportV01||XmlElement()||
|#|ATMCfgtnCtrl|ISO20022.Caam014001.ATMConfigurationControlV01||XmlElement()||
|#|ATMRcncltnReq|ISO20022.Caam015001.ATMReconciliationRequestV01||XmlElement()||
|#|ATMRcncltnRspn|ISO20022.Caam016001.ATMReconciliationResponseV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMDvcRpt),validElement(ATMDvcCtrl),validElement(ATMKeyDwnldReq),validElement(ATMKeyDwnldRspn),validElement(ATMDgnstcReq),validElement(ATMDgnstcRspn),validElement(HstToATMReq),validElement(HstToATMAck),validElement(ATMRcncltnAdvc),validElement(ATMRcncltnAck),validElement(ATMXcptnAdvc),validElement(ATMXcptnAck),validElement(ATMCfgtnRpt),validElement(ATMCfgtnCtrl),validElement(ATMRcncltnReq),validElement(ATMRcncltnRspn))|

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

