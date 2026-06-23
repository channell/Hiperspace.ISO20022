# reda.069.001.02-physical
```mermaid
classDiagram
    class ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda069001.SupplementaryData1~
        # OrgnlEnrlmntAndSts  : global::System.Collections.Generic.List~ISO20022.Reda069001.EnrolmentStatus3~
        # Hdr  : ISO20022.Reda069001.EnrolmentHeader3
    }
    ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02 *-- ISO20022.Reda069001.SupplementaryData1
    ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02 *-- ISO20022.Reda069001.EnrolmentStatus3
    ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02 *-- ISO20022.Reda069001.EnrolmentHeader3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda069001.SupplementaryData1>||XmlElement()||
|#|OrgnlEnrlmntAndSts|global::System.Collections.Generic.List<ISO20022.Reda069001.EnrolmentStatus3>||XmlElement()||
|#|Hdr|ISO20022.Reda069001.EnrolmentHeader3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""OrgnlEnrlmntAndSts""",OrgnlEnrlmntAndSts),validList("""OrgnlEnrlmntAndSts""",OrgnlEnrlmntAndSts),validElement(OrgnlEnrlmntAndSts),validElement(Hdr))|

