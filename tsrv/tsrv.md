# tsrv
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsrv.Document {
        # UdrtkgIssnc  : ISO20022.Tsrv001001.UndertakingIssuanceV01
        # UdrtkgIssncAdvc  : ISO20022.Tsrv002001.UndertakingIssuanceAdviceV01
        # UdrtkgIssncNtfctn  : ISO20022.Tsrv003001.UndertakingIssuanceNotificationV01
        # UdrtkgAmdmntReq  : ISO20022.Tsrv004001.UndertakingAmendmentRequestV01
        # UdrtkgAmdmnt  : ISO20022.Tsrv005001.UndertakingAmendmentV01
        # UdrtkgAmdmntAdvc  : ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01
        # UdrtkgAmdmntNtfctn  : ISO20022.Tsrv007001.UndertakingAmendmentNotificationV01
        # UdrtkgAmdmntRspn  : ISO20022.Tsrv008001.UndertakingAmendmentResponseV01
        # UdrtkgAmdmntRspnNtfctn  : ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01
        # UdrtkgNonXtnsnReq  : ISO20022.Tsrv010001.UndertakingNonExtensionRequestV01
        # UdrtkgNonXtnsnNtfctn  : ISO20022.Tsrv011001.UndertakingNonExtensionNotificationV01
        # UdrtkgTermntnNtfctn  : ISO20022.Tsrv012001.UndertakingTerminationNotificationV01
        # UdrtkgDmnd  : ISO20022.Tsrv013001.UndertakingDemandV01
        # XtndOrPayReq  : ISO20022.Tsrv014001.ExtendOrPayRequestV01
        # XtndOrPayRspn  : ISO20022.Tsrv015001.ExtendOrPayResponseV01
        # DmndRfslNtfctn  : ISO20022.Tsrv016001.DemandRefusalNotificationV01
        # DmndWdrwlNtfctn  : ISO20022.Tsrv017001.DemandWithdrawalNotificationV01
        # TradStsRpt  : ISO20022.Tsrv018001.TradeStatusReportV01
        # UdrtkgStsRpt  : ISO20022.Tsrv019001.UndertakingStatusReportV01
    }
    ISO20022.Tsrv.Document --> ISO20022.Tsrv001001.UndertakingIssuanceV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv002001.UndertakingIssuanceAdviceV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv003001.UndertakingIssuanceNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv004001.UndertakingAmendmentRequestV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv005001.UndertakingAmendmentV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv007001.UndertakingAmendmentNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv008001.UndertakingAmendmentResponseV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv010001.UndertakingNonExtensionRequestV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv011001.UndertakingNonExtensionNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv012001.UndertakingTerminationNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv013001.UndertakingDemandV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv014001.ExtendOrPayRequestV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv015001.ExtendOrPayResponseV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv016001.DemandRefusalNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv017001.DemandWithdrawalNotificationV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv018001.TradeStatusReportV01
    ISO20022.Tsrv.Document --> ISO20022.Tsrv019001.UndertakingStatusReportV01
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

## Entity ISO20022.Tsrv.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|UdrtkgIssnc|ISO20022.Tsrv001001.UndertakingIssuanceV01||XmlElement()||
|#|UdrtkgIssncAdvc|ISO20022.Tsrv002001.UndertakingIssuanceAdviceV01||XmlElement()||
|#|UdrtkgIssncNtfctn|ISO20022.Tsrv003001.UndertakingIssuanceNotificationV01||XmlElement()||
|#|UdrtkgAmdmntReq|ISO20022.Tsrv004001.UndertakingAmendmentRequestV01||XmlElement()||
|#|UdrtkgAmdmnt|ISO20022.Tsrv005001.UndertakingAmendmentV01||XmlElement()||
|#|UdrtkgAmdmntAdvc|ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01||XmlElement()||
|#|UdrtkgAmdmntNtfctn|ISO20022.Tsrv007001.UndertakingAmendmentNotificationV01||XmlElement()||
|#|UdrtkgAmdmntRspn|ISO20022.Tsrv008001.UndertakingAmendmentResponseV01||XmlElement()||
|#|UdrtkgAmdmntRspnNtfctn|ISO20022.Tsrv009001.UndertakingAmendmentResponseNotificationV01||XmlElement()||
|#|UdrtkgNonXtnsnReq|ISO20022.Tsrv010001.UndertakingNonExtensionRequestV01||XmlElement()||
|#|UdrtkgNonXtnsnNtfctn|ISO20022.Tsrv011001.UndertakingNonExtensionNotificationV01||XmlElement()||
|#|UdrtkgTermntnNtfctn|ISO20022.Tsrv012001.UndertakingTerminationNotificationV01||XmlElement()||
|#|UdrtkgDmnd|ISO20022.Tsrv013001.UndertakingDemandV01||XmlElement()||
|#|XtndOrPayReq|ISO20022.Tsrv014001.ExtendOrPayRequestV01||XmlElement()||
|#|XtndOrPayRspn|ISO20022.Tsrv015001.ExtendOrPayResponseV01||XmlElement()||
|#|DmndRfslNtfctn|ISO20022.Tsrv016001.DemandRefusalNotificationV01||XmlElement()||
|#|DmndWdrwlNtfctn|ISO20022.Tsrv017001.DemandWithdrawalNotificationV01||XmlElement()||
|#|TradStsRpt|ISO20022.Tsrv018001.TradeStatusReportV01||XmlElement()||
|#|UdrtkgStsRpt|ISO20022.Tsrv019001.UndertakingStatusReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(UdrtkgIssnc),validElement(UdrtkgIssncAdvc),validElement(UdrtkgIssncNtfctn),validElement(UdrtkgAmdmntReq),validElement(UdrtkgAmdmnt),validElement(UdrtkgAmdmntAdvc),validElement(UdrtkgAmdmntNtfctn),validElement(UdrtkgAmdmntRspn),validElement(UdrtkgAmdmntRspnNtfctn),validElement(UdrtkgNonXtnsnReq),validElement(UdrtkgNonXtnsnNtfctn),validElement(UdrtkgTermntnNtfctn),validElement(UdrtkgDmnd),validElement(XtndOrPayReq),validElement(XtndOrPayRspn),validElement(DmndRfslNtfctn),validElement(DmndWdrwlNtfctn),validElement(TradStsRpt),validElement(UdrtkgStsRpt))|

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

