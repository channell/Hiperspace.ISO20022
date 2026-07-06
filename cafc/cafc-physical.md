# cafc-physical
```mermaid
classDiagram
    class ISO20022.Cafc.Document {
        # FeeColltnInitn  : ISO20022.Cafc001001.FeeCollectionInitiationV03
        # FeeColltnRspn  : ISO20022.Cafc002001.FeeCollectionResponseV03
    }
    ISO20022.Cafc.Document --> ISO20022.Cafc001001.FeeCollectionInitiationV03
    ISO20022.Cafc.Document --> ISO20022.Cafc002001.FeeCollectionResponseV03
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Cafc.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FeeColltnInitn|ISO20022.Cafc001001.FeeCollectionInitiationV03||XmlElement()||
|#|FeeColltnRspn|ISO20022.Cafc002001.FeeCollectionResponseV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FeeColltnInitn),validElement(FeeColltnRspn))|

