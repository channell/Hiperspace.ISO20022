# reda.046.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda046001.SupplementaryData1~
        # Upd  : ISO20022.Reda046001.SecurityCSDLinkUpdate3
        # SctyCSDLkId  : ISO20022.Reda046001.SecurityCSDLink9
        # MsgHdr  : ISO20022.Reda046001.MessageHeader1
    }
    ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01 *-- ISO20022.Reda046001.SupplementaryData1
    ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01 *-- ISO20022.Reda046001.SecurityCSDLinkUpdate3
    ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01 *-- ISO20022.Reda046001.SecurityCSDLink9
    ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01 *-- ISO20022.Reda046001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda046001.SupplementaryData1>||XmlElement()||
|#|Upd|ISO20022.Reda046001.SecurityCSDLinkUpdate3||XmlElement()||
|#|SctyCSDLkId|ISO20022.Reda046001.SecurityCSDLink9||XmlElement()||
|#|MsgHdr|ISO20022.Reda046001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Upd),validElement(SctyCSDLkId),validElement(MsgHdr))|

