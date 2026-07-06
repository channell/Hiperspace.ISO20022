# canm-physical
```mermaid
classDiagram
    class ISO20022.Canm.Document {
        # NtwkMgmtInitn  : ISO20022.Canm001001.NetworkManagementInitiationV04
        # NtwkMgmtRspn  : ISO20022.Canm002001.NetworkManagementResponseV04
        # KeyXchgInitn  : ISO20022.Canm003001.KeyExchangeInitiationV04
        # KeyXchgRspn  : ISO20022.Canm004001.KeyExchangeResponseV04
    }
    ISO20022.Canm.Document --> ISO20022.Canm001001.NetworkManagementInitiationV04
    ISO20022.Canm.Document --> ISO20022.Canm002001.NetworkManagementResponseV04
    ISO20022.Canm.Document --> ISO20022.Canm003001.KeyExchangeInitiationV04
    ISO20022.Canm.Document --> ISO20022.Canm004001.KeyExchangeResponseV04
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Canm.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|NtwkMgmtInitn|ISO20022.Canm001001.NetworkManagementInitiationV04||XmlElement()||
|#|NtwkMgmtRspn|ISO20022.Canm002001.NetworkManagementResponseV04||XmlElement()||
|#|KeyXchgInitn|ISO20022.Canm003001.KeyExchangeInitiationV04||XmlElement()||
|#|KeyXchgRspn|ISO20022.Canm004001.KeyExchangeResponseV04||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(NtwkMgmtInitn),validElement(NtwkMgmtRspn),validElement(KeyXchgInitn),validElement(KeyXchgRspn))|

