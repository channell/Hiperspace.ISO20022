# tsmt.041.001.03
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Tsmt041001.Action2Code {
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
    class ISO20022.Tsmt041001.BICIdentification1 {
        + BIC  : String
    }
    class ISO20022.Tsmt041001.BaselineStatus3Code {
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
    class ISO20022.Tsmt041001.CurrencyAndAmount {
        + Value  : Decimal
        + Ccy  : String
    }
    class ISO20022.Tsmt041001.DocumentIdentification3 {
        + Vrsn  : Decimal
        + Id  : String
    }
    class ISO20022.Tsmt041001.DocumentIdentification5 {
        + IdIssr  : ISO20022.Tsmt041001.BICIdentification1
        + Id  : String
    }
    ISO20022.Tsmt041001.DocumentIdentification5 *-- ISO20022.Tsmt041001.BICIdentification1
    class ISO20022.Tsmt041001.DocumentIdentification7 {
        + DtOfIsse  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt041001.GenericIdentification4 {
        + IdTp  : String
        + Id  : String
    }
    class ISO20022.Tsmt041001.MessageIdentification1 {
        + CreDtTm  : DateTime
        + Id  : String
    }
    class ISO20022.Tsmt041001.PartyIdentification26 {
        + PstlAdr  : ISO20022.Tsmt041001.PostalAddress5
        + PrtryId  : ISO20022.Tsmt041001.GenericIdentification4
        + Nm  : String
    }
    ISO20022.Tsmt041001.PartyIdentification26 *-- ISO20022.Tsmt041001.PostalAddress5
    ISO20022.Tsmt041001.PartyIdentification26 *-- ISO20022.Tsmt041001.GenericIdentification4
    class ISO20022.Tsmt041001.PendingActivity2 {
        + Desc  : String
        + Tp  : String
    }
    class ISO20022.Tsmt041001.PostalAddress5 {
        + Ctry  : String
        + CtrySubDvsn  : String
        + TwnNm  : String
        + PstCdId  : String
        + StrtNm  : String
    }
    class ISO20022.Tsmt041001.TransactionReportItems3 {
        + PdgReqForActn  : global::System.Collections.Generic.List~ISO20022.Tsmt041001.PendingActivity2~
        + TtlNetAmt  : ISO20022.Tsmt041001.CurrencyAndAmount
        + OutsdngAmt  : ISO20022.Tsmt041001.CurrencyAndAmount
        + SubmitgBk  : global::System.Collections.Generic.List~ISO20022.Tsmt041001.BICIdentification1~
        + OblgrBk  : global::System.Collections.Generic.List~ISO20022.Tsmt041001.BICIdentification1~
        + SellrBkCtry  : String
        + SellrBk  : ISO20022.Tsmt041001.BICIdentification1
        + BuyrBkCtry  : String
        + BuyrBk  : ISO20022.Tsmt041001.BICIdentification1
        + Sellr  : ISO20022.Tsmt041001.PartyIdentification26
        + Buyr  : ISO20022.Tsmt041001.PartyIdentification26
        + PurchsOrdrRef  : ISO20022.Tsmt041001.DocumentIdentification7
        + UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt041001.DocumentIdentification5~
        + TxSts  : ISO20022.Tsmt041001.TransactionStatus4
        + EstblishdBaselnId  : ISO20022.Tsmt041001.DocumentIdentification3
        + TxId  : String
    }
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.PendingActivity2
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.CurrencyAndAmount
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.CurrencyAndAmount
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.BICIdentification1
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.BICIdentification1
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.BICIdentification1
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.BICIdentification1
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.PartyIdentification26
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.PartyIdentification26
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.DocumentIdentification7
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.DocumentIdentification5
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.TransactionStatus4
    ISO20022.Tsmt041001.TransactionReportItems3 *-- ISO20022.Tsmt041001.DocumentIdentification3
    class ISO20022.Tsmt041001.TransactionReportV03 {
        # RptdItms  : global::System.Collections.Generic.List~ISO20022.Tsmt041001.TransactionReportItems3~
        # RltdMsgRef  : ISO20022.Tsmt041001.MessageIdentification1
        # RptId  : ISO20022.Tsmt041001.MessageIdentification1
    }
    ISO20022.Tsmt041001.TransactionReportV03 *-- ISO20022.Tsmt041001.TransactionReportItems3
    ISO20022.Tsmt041001.TransactionReportV03 *-- ISO20022.Tsmt041001.MessageIdentification1
    ISO20022.Tsmt041001.TransactionReportV03 *-- ISO20022.Tsmt041001.MessageIdentification1
    class ISO20022.Tsmt041001.TransactionStatus4 {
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

## Enum ISO20022.Tsmt041001.Action2Code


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

## Value ISO20022.Tsmt041001.BICIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|BIC|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""BIC""",BIC,"""[A-Z]{6,6}[A-Z2-9][A-NP-Z0-9]([A-Z0-9]{3,3}){0,1}"""))|

---

## Enum ISO20022.Tsmt041001.BaselineStatus3Code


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

## Value ISO20022.Tsmt041001.CurrencyAndAmount


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Value|Decimal||XmlText()||
|+|Ccy|String||XmlAttribute()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""Value""",Value),validRequired("""Ccy""",Ccy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""))|

---

## Type ISO20022.Tsmt041001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TxRpt|ISO20022.Tsmt041001.TransactionReportV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TxRpt))|

---

## Value ISO20022.Tsmt041001.DocumentIdentification3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Vrsn|Decimal||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt041001.DocumentIdentification5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdIssr|ISO20022.Tsmt041001.BICIdentification1||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(IdIssr))|

---

## Value ISO20022.Tsmt041001.DocumentIdentification7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|DtOfIsse|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt041001.GenericIdentification4


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|IdTp|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt041001.MessageIdentification1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|CreDtTm|DateTime||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt041001.PartyIdentification26


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PstlAdr|ISO20022.Tsmt041001.PostalAddress5||XmlElement()||
|+|PrtryId|ISO20022.Tsmt041001.GenericIdentification4||XmlElement()||
|+|Nm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PstlAdr),validElement(PrtryId))|

---

## Value ISO20022.Tsmt041001.PendingActivity2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Desc|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Tsmt041001.PostalAddress5


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ctry|String||XmlElement()||
|+|CtrySubDvsn|String||XmlElement()||
|+|TwnNm|String||XmlElement()||
|+|PstCdId|String||XmlElement()||
|+|StrtNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""Ctry""",Ctry,"""[A-Z]{2,2}"""))|

---

## Value ISO20022.Tsmt041001.TransactionReportItems3


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|PdgReqForActn|global::System.Collections.Generic.List<ISO20022.Tsmt041001.PendingActivity2>||XmlElement()||
|+|TtlNetAmt|ISO20022.Tsmt041001.CurrencyAndAmount||XmlElement()||
|+|OutsdngAmt|ISO20022.Tsmt041001.CurrencyAndAmount||XmlElement()||
|+|SubmitgBk|global::System.Collections.Generic.List<ISO20022.Tsmt041001.BICIdentification1>||XmlElement()||
|+|OblgrBk|global::System.Collections.Generic.List<ISO20022.Tsmt041001.BICIdentification1>||XmlElement()||
|+|SellrBkCtry|String||XmlElement()||
|+|SellrBk|ISO20022.Tsmt041001.BICIdentification1||XmlElement()||
|+|BuyrBkCtry|String||XmlElement()||
|+|BuyrBk|ISO20022.Tsmt041001.BICIdentification1||XmlElement()||
|+|Sellr|ISO20022.Tsmt041001.PartyIdentification26||XmlElement()||
|+|Buyr|ISO20022.Tsmt041001.PartyIdentification26||XmlElement()||
|+|PurchsOrdrRef|ISO20022.Tsmt041001.DocumentIdentification7||XmlElement()||
|+|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt041001.DocumentIdentification5>||XmlElement()||
|+|TxSts|ISO20022.Tsmt041001.TransactionStatus4||XmlElement()||
|+|EstblishdBaselnId|ISO20022.Tsmt041001.DocumentIdentification3||XmlElement()||
|+|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""PdgReqForActn""",PdgReqForActn),validElement(PdgReqForActn),validElement(TtlNetAmt),validElement(OutsdngAmt),validList("""SubmitgBk""",SubmitgBk),validElement(SubmitgBk),validList("""OblgrBk""",OblgrBk),validElement(OblgrBk),validPattern("""SellrBkCtry""",SellrBkCtry,"""[A-Z]{2,2}"""),validElement(SellrBk),validPattern("""BuyrBkCtry""",BuyrBkCtry,"""[A-Z]{2,2}"""),validElement(BuyrBk),validElement(Sellr),validElement(Buyr),validElement(PurchsOrdrRef),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId))|

---

## Entity ISO20022.Tsmt041001.TransactionReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RptdItms|global::System.Collections.Generic.List<ISO20022.Tsmt041001.TransactionReportItems3>||XmlElement()||
|#|RltdMsgRef|ISO20022.Tsmt041001.MessageIdentification1||XmlElement()||
|#|RptId|ISO20022.Tsmt041001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""RptdItms""",RptdItms),validElement(RptdItms),validElement(RltdMsgRef),validElement(RptId))|

---

## Value ISO20022.Tsmt041001.TransactionStatus4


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

