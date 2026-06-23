# tsmt.053.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01 {
        # AttchdMsg  : global::System.Collections.Generic.List~ISO20022.Tsmt053001.EncapsulatedBusinessMessage1~
        # CtrlSum  : Decimal
        # ItmCnt  : String
        # RcncltnCnt  : String
        # RcncltnList  : global::System.Collections.Generic.List~ISO20022.Tsmt053001.ReconciliationList1~
        # Hdr  : ISO20022.Tsmt053001.BusinessLetter1
    }
    ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01 *-- ISO20022.Tsmt053001.EncapsulatedBusinessMessage1
    ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01 *-- ISO20022.Tsmt053001.ReconciliationList1
    ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01 *-- ISO20022.Tsmt053001.BusinessLetter1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt053001.InvoicePaymentReconciliationAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AttchdMsg|global::System.Collections.Generic.List<ISO20022.Tsmt053001.EncapsulatedBusinessMessage1>||XmlElement()||
|#|CtrlSum|Decimal||XmlElement()||
|#|ItmCnt|String||XmlElement()||
|#|RcncltnCnt|String||XmlElement()||
|#|RcncltnList|global::System.Collections.Generic.List<ISO20022.Tsmt053001.ReconciliationList1>||XmlElement()||
|#|Hdr|ISO20022.Tsmt053001.BusinessLetter1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AttchdMsg""",AttchdMsg),validElement(AttchdMsg),validPattern("""ItmCnt""",ItmCnt,"""[0-9]{1,15)"""),validPattern("""RcncltnCnt""",RcncltnCnt,"""[0-9]{1,15)"""),validRequired("""RcncltnList""",RcncltnList),validList("""RcncltnList""",RcncltnList),validElement(RcncltnList),validElement(Hdr))|

