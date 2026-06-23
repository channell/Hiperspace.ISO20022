# tsmt.033.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsmt033001.BaselineStatus3Code {
        DARQ = 
        SERQ = 
        SCRQ = 
        CLRQ = 
        RARQ = 
        AMRQ = 
        COMP = 
        ACTV = 
        ESTD = 
        PMTC = 
        CLSD = 
        PROP = 
    }
    class ISO20022.Tsmt033001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt033001.Reason2 {
        + Desc  : String
    }
    class ISO20022.Tsmt033001.SimpleIdentificationInformation {
        + Id  : String
    }
    class ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03 {
        # RjctnRsn  : ISO20022.Tsmt033001.Reason2
        # StsNotToBeXtnded  : ISO20022.Tsmt033001.TransactionStatus4
        # SubmitrTxRef  : ISO20022.Tsmt033001.SimpleIdentificationInformation
        # TxId  : ISO20022.Tsmt033001.SimpleIdentificationInformation
        # RjctnId  : ISO20022.Tsmt033001.MessageIdentification1
    }
    ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03 *-- ISO20022.Tsmt033001.Reason2
    ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03 *-- ISO20022.Tsmt033001.TransactionStatus4
    ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03 *-- ISO20022.Tsmt033001.SimpleIdentificationInformation
    ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03 *-- ISO20022.Tsmt033001.SimpleIdentificationInformation
    ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03 *-- ISO20022.Tsmt033001.MessageIdentification1
    class ISO20022.Tsmt033001.TransactionStatus4 {
        + Sts  : String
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

## Enum ISO20022.Tsmt033001.BaselineStatus3Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||DARQ|Int32||XmlEnum("""DARQ""")||
||SERQ|Int32||XmlEnum("""SERQ""")||
||SCRQ|Int32||XmlEnum("""SCRQ""")||
||CLRQ|Int32||XmlEnum("""CLRQ""")||
||RARQ|Int32||XmlEnum("""RARQ""")||
||AMRQ|Int32||XmlEnum("""AMRQ""")||
||COMP|Int32||XmlEnum("""COMP""")||
||ACTV|Int32||XmlEnum("""ACTV""")||
||ESTD|Int32||XmlEnum("""ESTD""")||
||PMTC|Int32||XmlEnum("""PMTC""")||
||CLSD|Int32||XmlEnum("""CLSD""")||
||PROP|Int32||XmlEnum("""PROP""")||

---

## Type ISO20022.Tsmt033001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|StsXtnsnReqRjctn|ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsXtnsnReqRjctn))|

---

## Value ISO20022.Tsmt033001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt033001.Reason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt033001.SimpleIdentificationInformation


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Tsmt033001.StatusExtensionRequestRejectionV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RjctnRsn|ISO20022.Tsmt033001.Reason2||XmlElement()||
|#|StsNotToBeXtnded|ISO20022.Tsmt033001.TransactionStatus4||XmlElement()||
|#|SubmitrTxRef|ISO20022.Tsmt033001.SimpleIdentificationInformation||XmlElement()||
|#|TxId|ISO20022.Tsmt033001.SimpleIdentificationInformation||XmlElement()||
|#|RjctnId|ISO20022.Tsmt033001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctnRsn),validElement(StsNotToBeXtnded),validElement(SubmitrTxRef),validElement(TxId),validElement(RjctnId))|

---

## Value ISO20022.Tsmt033001.TransactionStatus4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Sts|String||XmlElement()||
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

