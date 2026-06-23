# acmt.033.001.02
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Acmt033001.AccountSwitchDetails1 {
        + Rspn  : global::System.Collections.Generic.List~ISO20022.Acmt033001.ResponseDetails1~
        + BalTrfWndw  : String
        + SwtchSts  : String
        + SwtchTp  : String
        + SwtchDt  : DateTime
        + SwtchRcvdDtTm  : DateTime
        + RtgUnqRefNb  : String
        + UnqRefNb  : String
    }
    ISO20022.Acmt033001.AccountSwitchDetails1 *-- ISO20022.Acmt033001.ResponseDetails1
    class ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02 {
        # MsgId  : ISO20022.Acmt033001.MessageIdentification1
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt033001.SupplementaryData1~
        + AcctSwtchDtls  : ISO20022.Acmt033001.AccountSwitchDetails1
    }
    ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02 *-- ISO20022.Acmt033001.MessageIdentification1
    ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02 *-- ISO20022.Acmt033001.SupplementaryData1
    ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02 *-- ISO20022.Acmt033001.AccountSwitchDetails1
    class ISO20022.Acmt033001.BalanceTransferWindow1Code {
        EARL = 
        DAYH = 
    }
    class ISO20022.Acmt033001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Acmt033001.ResponseDetails1 {
        + AddtlDtls  : String
        + RspnCd  : String
    }
    class ISO20022.Acmt033001.SupplementaryData1 {
        + Envlp  : ISO20022.Acmt033001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Acmt033001.SupplementaryData1 *-- ISO20022.Acmt033001.SupplementaryDataEnvelope1
    class ISO20022.Acmt033001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Acmt033001.SwitchStatus1Code {
        TMTN = 
        REQU = 
        REJT = 
        REDE = 
        REDT = 
        COMP = 
        BTRS = 
        BTRQ = 
        ACPT = 
    }
    class ISO20022.Acmt033001.SwitchType1Code {
        PART = 
        FULL = 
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

## Value ISO20022.Acmt033001.AccountSwitchDetails1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Rspn|global::System.Collections.Generic.List<ISO20022.Acmt033001.ResponseDetails1>||XmlElement()||
|+|BalTrfWndw|String||XmlElement()||
|+|SwtchSts|String||XmlElement()||
|+|SwtchTp|String||XmlElement()||
|+|SwtchDt|DateTime||XmlElement()||
|+|SwtchRcvdDtTm|DateTime||XmlElement()||
|+|RtgUnqRefNb|String||XmlElement()||
|+|UnqRefNb|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Rspn""",Rspn),validElement(Rspn))|

---

## Entity ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt033001.MessageIdentification1||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt033001.SupplementaryData1>||XmlElement()||
|+|AcctSwtchDtls|ISO20022.Acmt033001.AccountSwitchDetails1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AcctSwtchDtls),validElement(MsgId))|

---

## Enum ISO20022.Acmt033001.BalanceTransferWindow1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||EARL|Int32||XmlEnum("""EARL""")||
||DAYH|Int32||XmlEnum("""DAYH""")||

---

## Type ISO20022.Acmt033001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcctSwtchNtfyAcctSwtchCmplt|ISO20022.Acmt033001.AccountSwitchNotifyAccountSwitchCompleteV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcctSwtchNtfyAcctSwtchCmplt))|

---

## Value ISO20022.Acmt033001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt033001.ResponseDetails1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AddtlDtls|String||XmlElement()||
|+|RspnCd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Acmt033001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Acmt033001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Acmt033001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Enum ISO20022.Acmt033001.SwitchStatus1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||TMTN|Int32||XmlEnum("""TMTN""")||
||REQU|Int32||XmlEnum("""REQU""")||
||REJT|Int32||XmlEnum("""REJT""")||
||REDE|Int32||XmlEnum("""REDE""")||
||REDT|Int32||XmlEnum("""REDT""")||
||COMP|Int32||XmlEnum("""COMP""")||
||BTRS|Int32||XmlEnum("""BTRS""")||
||BTRQ|Int32||XmlEnum("""BTRQ""")||
||ACPT|Int32||XmlEnum("""ACPT""")||

---

## Enum ISO20022.Acmt033001.SwitchType1Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||PART|Int32||XmlEnum("""PART""")||
||FULL|Int32||XmlEnum("""FULL""")||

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

