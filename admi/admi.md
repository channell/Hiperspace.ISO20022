# admi
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Admi.Document {
        # SysEvtNtfctn  : ISO20022.Admi004001.SystemEventNotificationV02
        # RptQryReq  : ISO20022.Admi005001.ReportQueryRequestV02
        # RsndReq  : ISO20022.Admi006001.ResendRequestV01
        # RctAck  : ISO20022.Admi007001.ReceiptAcknowledgementV01
        # NtfctnOfCrspdc  : ISO20022.Admi024001.NotificationOfCorrespondenceV01
    }
    ISO20022.Admi.Document --> ISO20022.Admi004001.SystemEventNotificationV02
    ISO20022.Admi.Document --> ISO20022.Admi005001.ReportQueryRequestV02
    ISO20022.Admi.Document --> ISO20022.Admi006001.ResendRequestV01
    ISO20022.Admi.Document --> ISO20022.Admi007001.ReceiptAcknowledgementV01
    ISO20022.Admi.Document --> ISO20022.Admi024001.NotificationOfCorrespondenceV01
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

## Entity ISO20022.Admi.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SysEvtNtfctn|ISO20022.Admi004001.SystemEventNotificationV02||XmlElement()||
|#|RptQryReq|ISO20022.Admi005001.ReportQueryRequestV02||XmlElement()||
|#|RsndReq|ISO20022.Admi006001.ResendRequestV01||XmlElement()||
|#|RctAck|ISO20022.Admi007001.ReceiptAcknowledgementV01||XmlElement()||
|#|NtfctnOfCrspdc|ISO20022.Admi024001.NotificationOfCorrespondenceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SysEvtNtfctn),validElement(RptQryReq),validElement(RsndReq),validElement(RctAck),validElement(NtfctnOfCrspdc))|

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

