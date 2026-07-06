# cafm
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Cafm.Document {
        # FileActnInitn  : ISO20022.Cafm001001.FileActionInitiationV03
        # FileActnRspn  : ISO20022.Cafm002001.FileActionResponseV03
    }
    ISO20022.Cafm.Document --> ISO20022.Cafm001001.FileActionInitiationV03
    ISO20022.Cafm.Document --> ISO20022.Cafm002001.FileActionResponseV03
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

## Entity ISO20022.Cafm.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FileActnInitn|ISO20022.Cafm001001.FileActionInitiationV03||XmlElement()||
|#|FileActnRspn|ISO20022.Cafm002001.FileActionResponseV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FileActnInitn),validElement(FileActnRspn))|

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

