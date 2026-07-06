# caad
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caad.Document {
        # BtchMgmtInitn  : ISO20022.Caad001001.BatchManagementInitiationV03
        # BtchMgmtRspn  : ISO20022.Caad002001.BatchManagementResponseV03
        # BtchTrfInitn  : ISO20022.Caad003001.BatchTransferInitiationV03
        # BtchTrfRspn  : ISO20022.Caad004001.BatchTransferResponseV03
        # RcncltnInitn  : ISO20022.Caad005001.ReconciliationInitiationV04
        # RcncltnRspn  : ISO20022.Caad006001.ReconciliationResponseV04
        # Err  : ISO20022.Caad007001.ErrorV04
        # AdmstvInitn  : ISO20022.Caad008001.AdministrativeInitiationV02
        # AdmstvRspn  : ISO20022.Caad009001.AdministrativeResponseV02
        # CstmRpt  : ISO20022.Caad010001.CustomReportV02
    }
    ISO20022.Caad.Document --> ISO20022.Caad001001.BatchManagementInitiationV03
    ISO20022.Caad.Document --> ISO20022.Caad002001.BatchManagementResponseV03
    ISO20022.Caad.Document --> ISO20022.Caad003001.BatchTransferInitiationV03
    ISO20022.Caad.Document --> ISO20022.Caad004001.BatchTransferResponseV03
    ISO20022.Caad.Document --> ISO20022.Caad005001.ReconciliationInitiationV04
    ISO20022.Caad.Document --> ISO20022.Caad006001.ReconciliationResponseV04
    ISO20022.Caad.Document --> ISO20022.Caad007001.ErrorV04
    ISO20022.Caad.Document --> ISO20022.Caad008001.AdministrativeInitiationV02
    ISO20022.Caad.Document --> ISO20022.Caad009001.AdministrativeResponseV02
    ISO20022.Caad.Document --> ISO20022.Caad010001.CustomReportV02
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

## Entity ISO20022.Caad.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BtchMgmtInitn|ISO20022.Caad001001.BatchManagementInitiationV03||XmlElement()||
|#|BtchMgmtRspn|ISO20022.Caad002001.BatchManagementResponseV03||XmlElement()||
|#|BtchTrfInitn|ISO20022.Caad003001.BatchTransferInitiationV03||XmlElement()||
|#|BtchTrfRspn|ISO20022.Caad004001.BatchTransferResponseV03||XmlElement()||
|#|RcncltnInitn|ISO20022.Caad005001.ReconciliationInitiationV04||XmlElement()||
|#|RcncltnRspn|ISO20022.Caad006001.ReconciliationResponseV04||XmlElement()||
|#|Err|ISO20022.Caad007001.ErrorV04||XmlElement()||
|#|AdmstvInitn|ISO20022.Caad008001.AdministrativeInitiationV02||XmlElement()||
|#|AdmstvRspn|ISO20022.Caad009001.AdministrativeResponseV02||XmlElement()||
|#|CstmRpt|ISO20022.Caad010001.CustomReportV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BtchMgmtInitn),validElement(BtchMgmtRspn),validElement(BtchTrfInitn),validElement(BtchTrfRspn),validElement(RcncltnInitn),validElement(RcncltnRspn),validElement(Err),validElement(AdmstvInitn),validElement(AdmstvRspn),validElement(CstmRpt))|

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

