# catp.005.001.02-physical
```mermaid
classDiagram
    class ISO20022.Catp005001.ATMRejectV02 {
        # ATMRjct  : ISO20022.Catp005001.ATMReject2
        # Hdr  : ISO20022.Catp005001.Header33
    }
    ISO20022.Catp005001.ATMRejectV02 *-- ISO20022.Catp005001.ATMReject2
    ISO20022.Catp005001.ATMRejectV02 *-- ISO20022.Catp005001.Header33
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catp005001.ATMRejectV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ATMRjct|ISO20022.Catp005001.ATMReject2||XmlElement()||
|#|Hdr|ISO20022.Catp005001.Header33||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ATMRjct),validElement(Hdr))|

