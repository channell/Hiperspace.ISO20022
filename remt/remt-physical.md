# remt-physical
```mermaid
classDiagram
    class ISO20022.Remt.Document {
        # RmtAdvc  : ISO20022.Remt001001.RemittanceAdviceV06
        # RmtLctnAdvc  : ISO20022.Remt002001.RemittanceLocationAdviceV03
    }
    ISO20022.Remt.Document --> ISO20022.Remt001001.RemittanceAdviceV06
    ISO20022.Remt.Document --> ISO20022.Remt002001.RemittanceLocationAdviceV03
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Remt.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RmtAdvc|ISO20022.Remt001001.RemittanceAdviceV06||XmlElement()||
|#|RmtLctnAdvc|ISO20022.Remt002001.RemittanceLocationAdviceV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RmtAdvc),validElement(RmtLctnAdvc))|

