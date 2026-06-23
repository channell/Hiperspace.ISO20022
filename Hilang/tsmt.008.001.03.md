# tsmt.008.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsmt008001.Action2Code {
        CINR = 
        ARRO = 
        ARBA = 
        SBDS = 
        UPDT = 
        WAIT = 
        ARES = 
        ARCS = 
        ARDM = 
        RSBS = 
        RSTW = 
        SBTW = 
    }
    class ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 {
        # ReqForActn  : ISO20022.Tsmt008001.PendingActivity2
        # RjctnRsn  : ISO20022.Tsmt008001.RejectionReason1Choice
        # Initr  : ISO20022.Tsmt008001.BICIdentification1
        # RjctdAmdmntNb  : ISO20022.Tsmt008001.Count1
        # DltaRptRef  : ISO20022.Tsmt008001.MessageIdentification1
        # UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt008001.DocumentIdentification5~
        # TxSts  : ISO20022.Tsmt008001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt008001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt008001.SimpleIdentificationInformation
        # NtfctnId  : ISO20022.Tsmt008001.MessageIdentification1
    }
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.PendingActivity2
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.RejectionReason1Choice
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.BICIdentification1
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.Count1
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.MessageIdentification1
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.DocumentIdentification5
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.TransactionStatus4
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.DocumentIdentification3
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.SimpleIdentificationInformation
    ISO20022.Tsmt008001.AmendmentRejectionNotificationV03 *-- ISO20022.Tsmt008001.MessageIdentification1
    class ISO20022.Tsmt008001.BICIdentification1 {
        + BIC  : String
    }
    class ISO20022.Tsmt008001.BaselineStatus3Code {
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
    class ISO20022.Tsmt008001.Count1 {
        + Nb  : Decimal
    }
    class ISO20022.Tsmt008001.DocumentIdentification3 {
        + Vrsn  : Decimal
        + Id  : String
    }
    class ISO20022.Tsmt008001.DocumentIdentification5 {
        + IdIssr  : ISO20022.Tsmt008001.BICIdentification1
        + Id  : String
    }
    ISO20022.Tsmt008001.DocumentIdentification5 *-- ISO20022.Tsmt008001.BICIdentification1
    class ISO20022.Tsmt008001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt008001.PendingActivity2 {
        + Desc  : String
        + Tp  : String
    }
    class ISO20022.Tsmt008001.Reason2 {
        + Desc  : String
    }
    class ISO20022.Tsmt008001.RejectedElement1 {
        + IndvRjctnRsn  : String
        + ElmtSeqNb  : Decimal
    }
    class ISO20022.Tsmt008001.RejectionReason1Choice {
        + RjctdElmt  : global::System.Collections.Generic.List~ISO20022.Tsmt008001.RejectedElement1~
        + GblRjctnRsn  : ISO20022.Tsmt008001.Reason2
    }
    ISO20022.Tsmt008001.RejectionReason1Choice *-- ISO20022.Tsmt008001.RejectedElement1
    ISO20022.Tsmt008001.RejectionReason1Choice *-- ISO20022.Tsmt008001.Reason2
    class ISO20022.Tsmt008001.SimpleIdentificationInformation {
        + Id  : String
    }
    class ISO20022.Tsmt008001.TransactionStatus4 {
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

## Enum ISO20022.Tsmt008001.Action2Code


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||CINR|Int32||XmlEnum("""CINR""")||
||ARRO|Int32||XmlEnum("""ARRO""")||
||ARBA|Int32||XmlEnum("""ARBA""")||
||SBDS|Int32||XmlEnum("""SBDS""")||
||UPDT|Int32||XmlEnum("""UPDT""")||
||WAIT|Int32||XmlEnum("""WAIT""")||
||ARES|Int32||XmlEnum("""ARES""")||
||ARCS|Int32||XmlEnum("""ARCS""")||
||ARDM|Int32||XmlEnum("""ARDM""")||
||RSBS|Int32||XmlEnum("""RSBS""")||
||RSTW|Int32||XmlEnum("""RSTW""")||
||SBTW|Int32||XmlEnum("""SBTW""")||

---

## Entity ISO20022.Tsmt008001.AmendmentRejectionNotificationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt008001.PendingActivity2||XmlElement()||
|#|RjctnRsn|ISO20022.Tsmt008001.RejectionReason1Choice||XmlElement()||
|#|Initr|ISO20022.Tsmt008001.BICIdentification1||XmlElement()||
|#|RjctdAmdmntNb|ISO20022.Tsmt008001.Count1||XmlElement()||
|#|DltaRptRef|ISO20022.Tsmt008001.MessageIdentification1||XmlElement()||
|#|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt008001.DocumentIdentification5>||XmlElement()||
|#|TxSts|ISO20022.Tsmt008001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt008001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt008001.SimpleIdentificationInformation||XmlElement()||
|#|NtfctnId|ISO20022.Tsmt008001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validElement(RjctnRsn),validElement(Initr),validElement(RjctdAmdmntNb),validElement(DltaRptRef),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(NtfctnId))|

---

## Value ISO20022.Tsmt008001.BICIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""BIC""",BIC,"""[A-Z]{6,6)[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3)){0,1)"""))|

---

## Enum ISO20022.Tsmt008001.BaselineStatus3Code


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

## Value ISO20022.Tsmt008001.Count1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Nb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Type ISO20022.Tsmt008001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AmdmntRjctnNtfctn|ISO20022.Tsmt008001.AmendmentRejectionNotificationV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AmdmntRjctnNtfctn))|

---

## Value ISO20022.Tsmt008001.DocumentIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt008001.DocumentIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdIssr|ISO20022.Tsmt008001.BICIdentification1||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdIssr))|

---

## Value ISO20022.Tsmt008001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt008001.PendingActivity2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt008001.Reason2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt008001.RejectedElement1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IndvRjctnRsn|String||XmlElement()||
|+|ElmtSeqNb|Decimal||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt008001.RejectionReason1Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|RjctdElmt|global::System.Collections.Generic.List<ISO20022.Tsmt008001.RejectedElement1>||XmlElement()||
|+|GblRjctnRsn|ISO20022.Tsmt008001.Reason2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""RjctdElmt""",RjctdElmt),validList("""RjctdElmt""",RjctdElmt),validElement(RjctdElmt),validElement(GblRjctnRsn),validChoice(RjctdElmt,GblRjctnRsn))|

---

## Value ISO20022.Tsmt008001.SimpleIdentificationInformation


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt008001.TransactionStatus4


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

