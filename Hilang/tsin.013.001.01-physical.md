# tsin.013.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01 {
        # AttchdMsg  : global::System.Collections.Generic.List~ISO20022.Tsin013001.EncapsulatedBusinessMessage1~
        # CtrlSum  : Decimal
        # ItmCnt  : String
        # PmtStsCnt  : String
        # PmtStsList  : global::System.Collections.Generic.List~ISO20022.Tsin013001.FinancingItemList1~
        # Hdr  : ISO20022.Tsin013001.BusinessLetter1
    }
    ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01 *-- ISO20022.Tsin013001.EncapsulatedBusinessMessage1
    ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01 *-- ISO20022.Tsin013001.FinancingItemList1
    ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01 *-- ISO20022.Tsin013001.BusinessLetter1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsin013001.InvoiceAssignmentAcknowledgementV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AttchdMsg|global::System.Collections.Generic.List<ISO20022.Tsin013001.EncapsulatedBusinessMessage1>||XmlElement()||
|#|CtrlSum|Decimal||XmlElement()||
|#|ItmCnt|String||XmlElement()||
|#|PmtStsCnt|String||XmlElement()||
|#|PmtStsList|global::System.Collections.Generic.List<ISO20022.Tsin013001.FinancingItemList1>||XmlElement()||
|#|Hdr|ISO20022.Tsin013001.BusinessLetter1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""AttchdMsg""",AttchdMsg),validElement(AttchdMsg),validPattern("""ItmCnt""",ItmCnt,"""[0-9]{1,15)"""),validPattern("""PmtStsCnt""",PmtStsCnt,"""[0-9]{1,15)"""),validRequired("""PmtStsList""",PmtStsList),validList("""PmtStsList""",PmtStsList),validElement(PmtStsList),validElement(Hdr))|

