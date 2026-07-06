# fxtr
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Fxtr.Document {
        # FXTradStsNtfctn  : ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08
        # FXTradWdrwlNtfctn  : ISO20022.Fxtr013001.ForeignExchangeTradeWithdrawalNotificationV03
        # FXTradInstr  : ISO20022.Fxtr014001.ForeignExchangeTradeInstructionV06
        # FXTradInstrAmdmnt  : ISO20022.Fxtr015001.ForeignExchangeTradeInstructionAmendmentV06
        # FXTradInstrCxl  : ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06
        # FXTradStsAndDtlsNtfctn  : ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06
        # FXTradBlkStsNtfctn  : ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06
        # FXTradCaptrRpt  : ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02
        # FXTradCaptrRptReq  : ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02
        # FXTradCaptrRptAck  : ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02
        # FXTradConfReq  : ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02
        # FXTradConfReqAmdmntReq  : ISO20022.Fxtr035001.ForeignExchangeTradeConfirmationRequestAmendmentRequestV02
        # FXTradConfReqCxlReq  : ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02
        # FXTradConfStsAdvc  : ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02
        # FXTradConfStsAdvcAck  : ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02
    }
    ISO20022.Fxtr.Document --> ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08
    ISO20022.Fxtr.Document --> ISO20022.Fxtr013001.ForeignExchangeTradeWithdrawalNotificationV03
    ISO20022.Fxtr.Document --> ISO20022.Fxtr014001.ForeignExchangeTradeInstructionV06
    ISO20022.Fxtr.Document --> ISO20022.Fxtr015001.ForeignExchangeTradeInstructionAmendmentV06
    ISO20022.Fxtr.Document --> ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06
    ISO20022.Fxtr.Document --> ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06
    ISO20022.Fxtr.Document --> ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06
    ISO20022.Fxtr.Document --> ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr035001.ForeignExchangeTradeConfirmationRequestAmendmentRequestV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02
    ISO20022.Fxtr.Document --> ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02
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

## Entity ISO20022.Fxtr.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FXTradStsNtfctn|ISO20022.Fxtr008001.ForeignExchangeTradeStatusNotificationV08||XmlElement()||
|#|FXTradWdrwlNtfctn|ISO20022.Fxtr013001.ForeignExchangeTradeWithdrawalNotificationV03||XmlElement()||
|#|FXTradInstr|ISO20022.Fxtr014001.ForeignExchangeTradeInstructionV06||XmlElement()||
|#|FXTradInstrAmdmnt|ISO20022.Fxtr015001.ForeignExchangeTradeInstructionAmendmentV06||XmlElement()||
|#|FXTradInstrCxl|ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06||XmlElement()||
|#|FXTradStsAndDtlsNtfctn|ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06||XmlElement()||
|#|FXTradBlkStsNtfctn|ISO20022.Fxtr030001.ForeignExchangeTradeBulkStatusNotificationV06||XmlElement()||
|#|FXTradCaptrRpt|ISO20022.Fxtr031001.ForeignExchangeTradeCaptureReportV02||XmlElement()||
|#|FXTradCaptrRptReq|ISO20022.Fxtr032001.ForeignExchangeTradeCaptureReportRequestV02||XmlElement()||
|#|FXTradCaptrRptAck|ISO20022.Fxtr033001.ForeignExchangeTradeCaptureReportAcknowledgementV02||XmlElement()||
|#|FXTradConfReq|ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02||XmlElement()||
|#|FXTradConfReqAmdmntReq|ISO20022.Fxtr035001.ForeignExchangeTradeConfirmationRequestAmendmentRequestV02||XmlElement()||
|#|FXTradConfReqCxlReq|ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02||XmlElement()||
|#|FXTradConfStsAdvc|ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02||XmlElement()||
|#|FXTradConfStsAdvcAck|ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FXTradStsNtfctn),validElement(FXTradWdrwlNtfctn),validElement(FXTradInstr),validElement(FXTradInstrAmdmnt),validElement(FXTradInstrCxl),validElement(FXTradStsAndDtlsNtfctn),validElement(FXTradBlkStsNtfctn),validElement(FXTradCaptrRpt),validElement(FXTradCaptrRptReq),validElement(FXTradCaptrRptAck),validElement(FXTradConfReq),validElement(FXTradConfReqAmdmntReq),validElement(FXTradConfReqCxlReq),validElement(FXTradConfStsAdvc),validElement(FXTradConfStsAdvcAck))|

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

