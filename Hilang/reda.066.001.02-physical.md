# reda.066.001.02-physical
```mermaid
classDiagram
    class ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda066001.SupplementaryData1~
        # ActvtnData  : ISO20022.Reda066001.CreditorInvoice6
        # CdtrEnrlmnt  : global::System.Collections.Generic.List~ISO20022.Reda066001.CreditorEnrolment5~
        # Hdr  : ISO20022.Reda066001.EnrolmentHeader3
    }
    ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02 *-- ISO20022.Reda066001.SupplementaryData1
    ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02 *-- ISO20022.Reda066001.CreditorInvoice6
    ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02 *-- ISO20022.Reda066001.CreditorEnrolment5
    ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02 *-- ISO20022.Reda066001.EnrolmentHeader3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda066001.SupplementaryData1>||XmlElement()||
|#|ActvtnData|ISO20022.Reda066001.CreditorInvoice6||XmlElement()||
|#|CdtrEnrlmnt|global::System.Collections.Generic.List<ISO20022.Reda066001.CreditorEnrolment5>||XmlElement()||
|#|Hdr|ISO20022.Reda066001.EnrolmentHeader3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(ActvtnData),validRequired("""CdtrEnrlmnt""",CdtrEnrlmnt),validList("""CdtrEnrlmnt""",CdtrEnrlmnt),validElement(CdtrEnrlmnt),validElement(Hdr))|

