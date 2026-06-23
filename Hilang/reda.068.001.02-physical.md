# reda.068.001.02-physical
```mermaid
classDiagram
    class ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda068001.SupplementaryData1~
        # CxlData  : global::System.Collections.Generic.List~ISO20022.Reda068001.CreditorEnrolmentCancellation3~
        # Hdr  : ISO20022.Reda068001.EnrolmentHeader3
    }
    ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02 *-- ISO20022.Reda068001.SupplementaryData1
    ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02 *-- ISO20022.Reda068001.CreditorEnrolmentCancellation3
    ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02 *-- ISO20022.Reda068001.EnrolmentHeader3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda068001.SupplementaryData1>||XmlElement()||
|#|CxlData|global::System.Collections.Generic.List<ISO20022.Reda068001.CreditorEnrolmentCancellation3>||XmlElement()||
|#|Hdr|ISO20022.Reda068001.EnrolmentHeader3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CxlData""",CxlData),validList("""CxlData""",CxlData),validElement(CxlData),validElement(Hdr))|

