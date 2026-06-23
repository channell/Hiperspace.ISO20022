# catm.005.001.11-physical
```mermaid
classDiagram
    class ISO20022.Catm005001.MaintenanceDelegationRequestV11 {
        # SctyTrlr  : ISO20022.Catm005001.ContentInformationType38
        # MntncDlgtnReq  : ISO20022.Catm005001.MaintenanceDelegationRequest11
        # Hdr  : ISO20022.Catm005001.TMSHeader1
    }
    ISO20022.Catm005001.MaintenanceDelegationRequestV11 *-- ISO20022.Catm005001.ContentInformationType38
    ISO20022.Catm005001.MaintenanceDelegationRequestV11 *-- ISO20022.Catm005001.MaintenanceDelegationRequest11
    ISO20022.Catm005001.MaintenanceDelegationRequestV11 *-- ISO20022.Catm005001.TMSHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Catm005001.MaintenanceDelegationRequestV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Catm005001.ContentInformationType38||XmlElement()||
|#|MntncDlgtnReq|ISO20022.Catm005001.MaintenanceDelegationRequest11||XmlElement()||
|#|Hdr|ISO20022.Catm005001.TMSHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(MntncDlgtnReq),validElement(Hdr))|

