# secl
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Secl.Document {
        # TradLegNtfctn  : ISO20022.Secl001001.TradeLegNotificationV04
        # TradLegNtfctnCxl  : ISO20022.Secl002001.TradeLegNotificationCancellationV04
        # TradLegStmt  : ISO20022.Secl003001.TradeLegStatementV04
        # NetPos  : ISO20022.Secl004001.NetPositionV04
        # MrgnRpt  : ISO20022.Secl005001.MarginReportV02
        # DfltFndCntrbtnRpt  : ISO20022.Secl006001.DefaultFundContributionReportV02
        # BuyInNtfctn  : ISO20022.Secl007001.BuyInNotificationV03
        # BuyInRspn  : ISO20022.Secl008001.BuyInResponseV03
        # BuyInConf  : ISO20022.Secl009001.BuyInConfirmationV03
        # SttlmOblgtnRpt  : ISO20022.Secl010001.SettlementObligationReportV04
    }
    ISO20022.Secl.Document --> ISO20022.Secl001001.TradeLegNotificationV04
    ISO20022.Secl.Document --> ISO20022.Secl002001.TradeLegNotificationCancellationV04
    ISO20022.Secl.Document --> ISO20022.Secl003001.TradeLegStatementV04
    ISO20022.Secl.Document --> ISO20022.Secl004001.NetPositionV04
    ISO20022.Secl.Document --> ISO20022.Secl005001.MarginReportV02
    ISO20022.Secl.Document --> ISO20022.Secl006001.DefaultFundContributionReportV02
    ISO20022.Secl.Document --> ISO20022.Secl007001.BuyInNotificationV03
    ISO20022.Secl.Document --> ISO20022.Secl008001.BuyInResponseV03
    ISO20022.Secl.Document --> ISO20022.Secl009001.BuyInConfirmationV03
    ISO20022.Secl.Document --> ISO20022.Secl010001.SettlementObligationReportV04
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

## Entity ISO20022.Secl.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|TradLegNtfctn|ISO20022.Secl001001.TradeLegNotificationV04||XmlElement()||
|#|TradLegNtfctnCxl|ISO20022.Secl002001.TradeLegNotificationCancellationV04||XmlElement()||
|#|TradLegStmt|ISO20022.Secl003001.TradeLegStatementV04||XmlElement()||
|#|NetPos|ISO20022.Secl004001.NetPositionV04||XmlElement()||
|#|MrgnRpt|ISO20022.Secl005001.MarginReportV02||XmlElement()||
|#|DfltFndCntrbtnRpt|ISO20022.Secl006001.DefaultFundContributionReportV02||XmlElement()||
|#|BuyInNtfctn|ISO20022.Secl007001.BuyInNotificationV03||XmlElement()||
|#|BuyInRspn|ISO20022.Secl008001.BuyInResponseV03||XmlElement()||
|#|BuyInConf|ISO20022.Secl009001.BuyInConfirmationV03||XmlElement()||
|#|SttlmOblgtnRpt|ISO20022.Secl010001.SettlementObligationReportV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TradLegNtfctn),validElement(TradLegNtfctnCxl),validElement(TradLegStmt),validElement(NetPos),validElement(MrgnRpt),validElement(DfltFndCntrbtnRpt),validElement(BuyInNtfctn),validElement(BuyInRspn),validElement(BuyInConf),validElement(SttlmOblgtnRpt))|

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

