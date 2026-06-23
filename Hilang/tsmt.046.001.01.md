# tsmt.046.001.01
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsmt046001.BaselineStatus3Code {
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
    class ISO20022.Tsmt046001.CurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Tsmt046001.DocumentIdentification7 {
        + DtOfIsse  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt046001.IntentToPayReportV01 {
        # RptdItms  : global::System.Collections.Generic.List~ISO20022.Tsmt046001.ReportLine1~
        # RptId  : ISO20022.Tsmt046001.MessageIdentification1
    }
    ISO20022.Tsmt046001.IntentToPayReportV01 *-- ISO20022.Tsmt046001.ReportLine1
    ISO20022.Tsmt046001.IntentToPayReportV01 *-- ISO20022.Tsmt046001.MessageIdentification1
    class ISO20022.Tsmt046001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt046001.ReportLine1 {
        + AcmltdNetAmt  : ISO20022.Tsmt046001.CurrencyAndAmount
        + PurchsOrdrTtlNetAmt  : ISO20022.Tsmt046001.CurrencyAndAmount
        + PurchsOrdrRef  : ISO20022.Tsmt046001.DocumentIdentification7
        + TxSts  : ISO20022.Tsmt046001.TransactionStatus4
        + TxId  : String
    }
    ISO20022.Tsmt046001.ReportLine1 *-- ISO20022.Tsmt046001.CurrencyAndAmount
    ISO20022.Tsmt046001.ReportLine1 *-- ISO20022.Tsmt046001.CurrencyAndAmount
    ISO20022.Tsmt046001.ReportLine1 *-- ISO20022.Tsmt046001.DocumentIdentification7
    ISO20022.Tsmt046001.ReportLine1 *-- ISO20022.Tsmt046001.TransactionStatus4
    class ISO20022.Tsmt046001.TransactionStatus4 {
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

## Enum ISO20022.Tsmt046001.BaselineStatus3Code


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

## Value ISO20022.Tsmt046001.CurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Type ISO20022.Tsmt046001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|InttToPayRpt|ISO20022.Tsmt046001.IntentToPayReportV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InttToPayRpt))|

---

## Value ISO20022.Tsmt046001.DocumentIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtOfIsse|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Entity ISO20022.Tsmt046001.IntentToPayReportV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RptdItms|global::System.Collections.Generic.List<ISO20022.Tsmt046001.ReportLine1>||XmlElement()||
|#|RptId|ISO20022.Tsmt046001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RptdItms""",RptdItms),validElement(RptdItms),validElement(RptId))|

---

## Value ISO20022.Tsmt046001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt046001.ReportLine1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AcmltdNetAmt|ISO20022.Tsmt046001.CurrencyAndAmount||XmlElement()||
|+|PurchsOrdrTtlNetAmt|ISO20022.Tsmt046001.CurrencyAndAmount||XmlElement()||
|+|PurchsOrdrRef|ISO20022.Tsmt046001.DocumentIdentification7||XmlElement()||
|+|TxSts|ISO20022.Tsmt046001.TransactionStatus4||XmlElement()||
|+|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AcmltdNetAmt),validElement(PurchsOrdrTtlNetAmt),validElement(PurchsOrdrRef),validElement(TxSts))|

---

## Value ISO20022.Tsmt046001.TransactionStatus4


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

