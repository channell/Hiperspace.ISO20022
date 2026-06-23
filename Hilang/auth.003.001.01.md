# auth.003.001.01
```mermaid
classDiagram
    class Edge {
        # From  : Node
        # To  : Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01 {
        # SplmtryData  : List~ISO20022.Auth003001.SupplementaryData1~
        # CnfdtltySts  : String
        # OrgnlBizQry  : String
    }
    ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01 *-- ISO20022.Auth003001.SupplementaryData1
    class ISO20022.Auth003001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth003001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth003001.SupplementaryData1 *-- ISO20022.Auth003001.SupplementaryDataEnvelope1
    class ISO20022.Auth003001.SupplementaryDataEnvelope1 {
    }
    class Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Edge
        + Tos (To = this) : Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Node||||
|#|To|Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Type ISO20022.Auth003001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InfReqStsChngNtfctn|ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InfReqStsChngNtfctn))|

---

## Entity ISO20022.Auth003001.InformationRequestStatusChangeNotificationV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|List<ISO20022.Auth003001.SupplementaryData1>||XmlElement()||
|#|CnfdtltySts|String||XmlElement()||
|#|OrgnlBizQry|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData))|

---

## Value ISO20022.Auth003001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth003001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth003001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## View Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Edge|||From = this|
||Tos|Edge|||To = this|

