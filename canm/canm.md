# canm
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Canm.Document {
        # NtwkMgmtInitn  : ISO20022.Canm001001.NetworkManagementInitiationV04
        # NtwkMgmtRspn  : ISO20022.Canm002001.NetworkManagementResponseV04
        # KeyXchgInitn  : ISO20022.Canm003001.KeyExchangeInitiationV04
        # KeyXchgRspn  : ISO20022.Canm004001.KeyExchangeResponseV04
    }
    ISO20022.Canm.Document --> ISO20022.Canm001001.NetworkManagementInitiationV04
    ISO20022.Canm.Document --> ISO20022.Canm002001.NetworkManagementResponseV04
    ISO20022.Canm.Document --> ISO20022.Canm003001.KeyExchangeInitiationV04
    ISO20022.Canm.Document --> ISO20022.Canm004001.KeyExchangeResponseV04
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

## Entity ISO20022.Canm.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|NtwkMgmtInitn|ISO20022.Canm001001.NetworkManagementInitiationV04||XmlElement()||
|#|NtwkMgmtRspn|ISO20022.Canm002001.NetworkManagementResponseV04||XmlElement()||
|#|KeyXchgInitn|ISO20022.Canm003001.KeyExchangeInitiationV04||XmlElement()||
|#|KeyXchgRspn|ISO20022.Canm004001.KeyExchangeResponseV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtwkMgmtInitn),validElement(NtwkMgmtRspn),validElement(KeyXchgInitn),validElement(KeyXchgRspn))|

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

