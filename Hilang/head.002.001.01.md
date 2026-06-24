# head.002.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Head002001.ApplicationSpecifics1 {
        + TtlNbOfDocs  : Decimal
        + Sgntr  : ISO20022.Head002001.SignatureEnvelope
        + SysUsr  : String
    }
    ISO20022.Head002001.ApplicationSpecifics1 *-- ISO20022.Head002001.SignatureEnvelope
    class ISO20022.Head002001.BusinessFileHeaderV01 {
        + Pyld  : global::System.Collections.Generic.List~ISO20022.Head002001.LaxPayload~
        + PyldDesc  : ISO20022.Head002001.PayloadDescription2
    }
    ISO20022.Head002001.BusinessFileHeaderV01 *-- ISO20022.Head002001.LaxPayload
    ISO20022.Head002001.BusinessFileHeaderV01 *-- ISO20022.Head002001.PayloadDescription2
    class ISO20022.Head002001.LaxPayload {
    }
    class ISO20022.Head002001.ManifestData2 {
        + NbOfDocs  : Decimal
        + DocTp  : String
    }
    class ISO20022.Head002001.PayloadData2 {
        + PssblDplctFlg  : String
        + CreDtAndTm  : DateTime
        + PyldIdr  : String
    }
    class ISO20022.Head002001.PayloadDescription2 {
        + MnfstData  : global::System.Collections.Generic.List~ISO20022.Head002001.ManifestData2~
        + PyldTp  : String
        + ApplSpcfcs  : ISO20022.Head002001.ApplicationSpecifics1
        + PyldData  : ISO20022.Head002001.PayloadData2
    }
    ISO20022.Head002001.PayloadDescription2 *-- ISO20022.Head002001.ManifestData2
    ISO20022.Head002001.PayloadDescription2 *-- ISO20022.Head002001.ApplicationSpecifics1
    ISO20022.Head002001.PayloadDescription2 *-- ISO20022.Head002001.PayloadData2
    class ISO20022.Head002001.SignatureEnvelope {
    }
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Hiperspace.Edge
        + Tos (To = this) : Hiperspace.Edge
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

## Value ISO20022.Head002001.ApplicationSpecifics1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TtlNbOfDocs|Decimal||XmlElement()||
|+|Sgntr|ISO20022.Head002001.SignatureEnvelope||XmlElement()||
|+|SysUsr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Sgntr))|

---

## Value ISO20022.Head002001.BusinessFileHeaderV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Pyld|global::System.Collections.Generic.List<ISO20022.Head002001.LaxPayload>||XmlElement()||
|+|PyldDesc|ISO20022.Head002001.PayloadDescription2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Pyld""",Pyld),validElement(Pyld),validElement(PyldDesc))|

---

## Value ISO20022.Head002001.LaxPayload


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Head002001.ManifestData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|NbOfDocs|Decimal||XmlElement()||
|+|DocTp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Head002001.PayloadData2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PssblDplctFlg|String||XmlElement()||
|+|CreDtAndTm|DateTime||XmlElement()||
|+|PyldIdr|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Head002001.PayloadDescription2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|MnfstData|global::System.Collections.Generic.List<ISO20022.Head002001.ManifestData2>||XmlElement()||
|+|PyldTp|String||XmlElement()||
|+|ApplSpcfcs|ISO20022.Head002001.ApplicationSpecifics1||XmlElement()||
|+|PyldData|ISO20022.Head002001.PayloadData2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""MnfstData""",MnfstData),validElement(MnfstData),validElement(ApplSpcfcs),validElement(PyldData))|

---

## Value ISO20022.Head002001.SignatureEnvelope


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = this|
||Tos|Hiperspace.Edge|||To = this|

