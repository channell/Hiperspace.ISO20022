# trck-physical
```mermaid
classDiagram
    class ISO20022.Trck.Document {
        # PmtStsTrckrUpd  : ISO20022.Trck001001.PaymentStatusTrackerUpdateV04
        # PmtStsTrckrRpt  : ISO20022.Trck002001.PaymentStatusTrackerReportV03
        # PmtStsCstmrTrckrRpt  : ISO20022.Trck004001.PaymentStatusCustomerTrackerReportV03
    }
    ISO20022.Trck.Document --> ISO20022.Trck001001.PaymentStatusTrackerUpdateV04
    ISO20022.Trck.Document --> ISO20022.Trck002001.PaymentStatusTrackerReportV03
    ISO20022.Trck.Document --> ISO20022.Trck004001.PaymentStatusCustomerTrackerReportV03
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Trck.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PmtStsTrckrUpd|ISO20022.Trck001001.PaymentStatusTrackerUpdateV04||XmlElement()||
|#|PmtStsTrckrRpt|ISO20022.Trck002001.PaymentStatusTrackerReportV03||XmlElement()||
|#|PmtStsCstmrTrckrRpt|ISO20022.Trck004001.PaymentStatusCustomerTrackerReportV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PmtStsTrckrUpd),validElement(PmtStsTrckrRpt),validElement(PmtStsCstmrTrckrRpt))|

