# setr
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Setr.Document {
        # RedBlkOrdr  : ISO20022.Setr001001.RedemptionBulkOrderV04
        # RedBlkOrdrCxlReq  : ISO20022.Setr002001.RedemptionBulkOrderCancellationRequestV04
        # RedBlkOrdrConf  : ISO20022.Setr003001.RedemptionBulkOrderConfirmationV04
        # RedOrdr  : ISO20022.Setr004001.RedemptionOrderV04
        # RedOrdrCxlReq  : ISO20022.Setr005001.RedemptionOrderCancellationRequestV04
        # RedOrdrConf  : ISO20022.Setr006001.RedemptionOrderConfirmationV05
        # SbcptBlkOrdr  : ISO20022.Setr007001.SubscriptionBulkOrderV04
        # SbcptBlkOrdrCxlReq  : ISO20022.Setr008001.SubscriptionBulkOrderCancellationRequestV04
        # SbcptBlkOrdrConf  : ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04
        # SbcptOrdr  : ISO20022.Setr010001.SubscriptionOrderV04
        # SbcptOrdrCxlReq  : ISO20022.Setr011001.SubscriptionOrderCancellationRequestV04
        # SbcptOrdrConf  : ISO20022.Setr012001.SubscriptionOrderConfirmationV05
        # SwtchOrdr  : ISO20022.Setr013001.SwitchOrderV04
        # SwtchOrdrCxlReq  : ISO20022.Setr014001.SwitchOrderCancellationRequestV04
        # SwtchOrdrConf  : ISO20022.Setr015001.SwitchOrderConfirmationV04
        # OrdrInstrStsRpt  : ISO20022.Setr016001.OrderInstructionStatusReportV04
        # OrdrCxlStsRpt  : ISO20022.Setr017001.OrderCancellationStatusReportV04
        # ReqForOrdrStsRpt  : ISO20022.Setr018001.RequestForOrderStatusReportV04
        # SctiesTradConf  : ISO20022.Setr027001.SecuritiesTradeConfirmationV05
        # SctiesTradConfCxl  : ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02
        # SctiesTradConfRspn  : ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03
        # SctiesTradConfStsAdvc  : ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04
        # SbcptOrdrConfCxlInstr  : ISO20022.Setr047001.SubscriptionOrderConfirmationCancellationInstructionV02
        # SbcptBlkOrdrConfCxlInstr  : ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02
        # RedOrdrConfCxlInstr  : ISO20022.Setr051001.RedemptionOrderConfirmationCancellationInstructionV02
        # RedBlkOrdrConfCxlInstr  : ISO20022.Setr053001.RedemptionBulkOrderConfirmationCancellationInstructionV02
        # SwtchOrdrConfCxlInstr  : ISO20022.Setr055001.SwitchOrderConfirmationCancellationInstructionV02
        # OrdrConfStsRpt  : ISO20022.Setr057001.OrderConfirmationStatusReportV02
        # ReqForOrdrConfStsRpt  : ISO20022.Setr058001.RequestForOrderConfirmationStatusReportV02
    }
    ISO20022.Setr.Document --> ISO20022.Setr001001.RedemptionBulkOrderV04
    ISO20022.Setr.Document --> ISO20022.Setr002001.RedemptionBulkOrderCancellationRequestV04
    ISO20022.Setr.Document --> ISO20022.Setr003001.RedemptionBulkOrderConfirmationV04
    ISO20022.Setr.Document --> ISO20022.Setr004001.RedemptionOrderV04
    ISO20022.Setr.Document --> ISO20022.Setr005001.RedemptionOrderCancellationRequestV04
    ISO20022.Setr.Document --> ISO20022.Setr006001.RedemptionOrderConfirmationV05
    ISO20022.Setr.Document --> ISO20022.Setr007001.SubscriptionBulkOrderV04
    ISO20022.Setr.Document --> ISO20022.Setr008001.SubscriptionBulkOrderCancellationRequestV04
    ISO20022.Setr.Document --> ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04
    ISO20022.Setr.Document --> ISO20022.Setr010001.SubscriptionOrderV04
    ISO20022.Setr.Document --> ISO20022.Setr011001.SubscriptionOrderCancellationRequestV04
    ISO20022.Setr.Document --> ISO20022.Setr012001.SubscriptionOrderConfirmationV05
    ISO20022.Setr.Document --> ISO20022.Setr013001.SwitchOrderV04
    ISO20022.Setr.Document --> ISO20022.Setr014001.SwitchOrderCancellationRequestV04
    ISO20022.Setr.Document --> ISO20022.Setr015001.SwitchOrderConfirmationV04
    ISO20022.Setr.Document --> ISO20022.Setr016001.OrderInstructionStatusReportV04
    ISO20022.Setr.Document --> ISO20022.Setr017001.OrderCancellationStatusReportV04
    ISO20022.Setr.Document --> ISO20022.Setr018001.RequestForOrderStatusReportV04
    ISO20022.Setr.Document --> ISO20022.Setr027001.SecuritiesTradeConfirmationV05
    ISO20022.Setr.Document --> ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02
    ISO20022.Setr.Document --> ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03
    ISO20022.Setr.Document --> ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04
    ISO20022.Setr.Document --> ISO20022.Setr047001.SubscriptionOrderConfirmationCancellationInstructionV02
    ISO20022.Setr.Document --> ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02
    ISO20022.Setr.Document --> ISO20022.Setr051001.RedemptionOrderConfirmationCancellationInstructionV02
    ISO20022.Setr.Document --> ISO20022.Setr053001.RedemptionBulkOrderConfirmationCancellationInstructionV02
    ISO20022.Setr.Document --> ISO20022.Setr055001.SwitchOrderConfirmationCancellationInstructionV02
    ISO20022.Setr.Document --> ISO20022.Setr057001.OrderConfirmationStatusReportV02
    ISO20022.Setr.Document --> ISO20022.Setr058001.RequestForOrderConfirmationStatusReportV02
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

## Entity ISO20022.Setr.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RedBlkOrdr|ISO20022.Setr001001.RedemptionBulkOrderV04||XmlElement()||
|#|RedBlkOrdrCxlReq|ISO20022.Setr002001.RedemptionBulkOrderCancellationRequestV04||XmlElement()||
|#|RedBlkOrdrConf|ISO20022.Setr003001.RedemptionBulkOrderConfirmationV04||XmlElement()||
|#|RedOrdr|ISO20022.Setr004001.RedemptionOrderV04||XmlElement()||
|#|RedOrdrCxlReq|ISO20022.Setr005001.RedemptionOrderCancellationRequestV04||XmlElement()||
|#|RedOrdrConf|ISO20022.Setr006001.RedemptionOrderConfirmationV05||XmlElement()||
|#|SbcptBlkOrdr|ISO20022.Setr007001.SubscriptionBulkOrderV04||XmlElement()||
|#|SbcptBlkOrdrCxlReq|ISO20022.Setr008001.SubscriptionBulkOrderCancellationRequestV04||XmlElement()||
|#|SbcptBlkOrdrConf|ISO20022.Setr009001.SubscriptionBulkOrderConfirmationV04||XmlElement()||
|#|SbcptOrdr|ISO20022.Setr010001.SubscriptionOrderV04||XmlElement()||
|#|SbcptOrdrCxlReq|ISO20022.Setr011001.SubscriptionOrderCancellationRequestV04||XmlElement()||
|#|SbcptOrdrConf|ISO20022.Setr012001.SubscriptionOrderConfirmationV05||XmlElement()||
|#|SwtchOrdr|ISO20022.Setr013001.SwitchOrderV04||XmlElement()||
|#|SwtchOrdrCxlReq|ISO20022.Setr014001.SwitchOrderCancellationRequestV04||XmlElement()||
|#|SwtchOrdrConf|ISO20022.Setr015001.SwitchOrderConfirmationV04||XmlElement()||
|#|OrdrInstrStsRpt|ISO20022.Setr016001.OrderInstructionStatusReportV04||XmlElement()||
|#|OrdrCxlStsRpt|ISO20022.Setr017001.OrderCancellationStatusReportV04||XmlElement()||
|#|ReqForOrdrStsRpt|ISO20022.Setr018001.RequestForOrderStatusReportV04||XmlElement()||
|#|SctiesTradConf|ISO20022.Setr027001.SecuritiesTradeConfirmationV05||XmlElement()||
|#|SctiesTradConfCxl|ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02||XmlElement()||
|#|SctiesTradConfRspn|ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03||XmlElement()||
|#|SctiesTradConfStsAdvc|ISO20022.Setr044001.SecuritiesTradeConfirmationStatusAdviceV04||XmlElement()||
|#|SbcptOrdrConfCxlInstr|ISO20022.Setr047001.SubscriptionOrderConfirmationCancellationInstructionV02||XmlElement()||
|#|SbcptBlkOrdrConfCxlInstr|ISO20022.Setr049001.SubscriptionBulkOrderConfirmationCancellationInstructionV02||XmlElement()||
|#|RedOrdrConfCxlInstr|ISO20022.Setr051001.RedemptionOrderConfirmationCancellationInstructionV02||XmlElement()||
|#|RedBlkOrdrConfCxlInstr|ISO20022.Setr053001.RedemptionBulkOrderConfirmationCancellationInstructionV02||XmlElement()||
|#|SwtchOrdrConfCxlInstr|ISO20022.Setr055001.SwitchOrderConfirmationCancellationInstructionV02||XmlElement()||
|#|OrdrConfStsRpt|ISO20022.Setr057001.OrderConfirmationStatusReportV02||XmlElement()||
|#|ReqForOrdrConfStsRpt|ISO20022.Setr058001.RequestForOrderConfirmationStatusReportV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RedBlkOrdr),validElement(RedBlkOrdrCxlReq),validElement(RedBlkOrdrConf),validElement(RedOrdr),validElement(RedOrdrCxlReq),validElement(RedOrdrConf),validElement(SbcptBlkOrdr),validElement(SbcptBlkOrdrCxlReq),validElement(SbcptBlkOrdrConf),validElement(SbcptOrdr),validElement(SbcptOrdrCxlReq),validElement(SbcptOrdrConf),validElement(SwtchOrdr),validElement(SwtchOrdrCxlReq),validElement(SwtchOrdrConf),validElement(OrdrInstrStsRpt),validElement(OrdrCxlStsRpt),validElement(ReqForOrdrStsRpt),validElement(SctiesTradConf),validElement(SctiesTradConfCxl),validElement(SctiesTradConfRspn),validElement(SctiesTradConfStsAdvc),validElement(SbcptOrdrConfCxlInstr),validElement(SbcptBlkOrdrConfCxlInstr),validElement(RedOrdrConfCxlInstr),validElement(RedBlkOrdrConfCxlInstr),validElement(SwtchOrdrConfCxlInstr),validElement(OrdrConfStsRpt),validElement(ReqForOrdrConfStsRpt))|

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

