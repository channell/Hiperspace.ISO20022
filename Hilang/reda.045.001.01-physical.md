# reda.045.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda045001.SupplementaryData1~
        # SctyCSDLk  : global::System.Collections.Generic.List~ISO20022.Reda045001.SecurityCSDLink12~
        # MsgHdr  : ISO20022.Reda045001.MessageHeader1
    }
    ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01 *-- ISO20022.Reda045001.SupplementaryData1
    ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01 *-- ISO20022.Reda045001.SecurityCSDLink12
    ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01 *-- ISO20022.Reda045001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda045001.SupplementaryData1>||XmlElement()||
|#|SctyCSDLk|global::System.Collections.Generic.List<ISO20022.Reda045001.SecurityCSDLink12>||XmlElement()||
|#|MsgHdr|ISO20022.Reda045001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""SctyCSDLk""",SctyCSDLk),validList("""SctyCSDLk""",SctyCSDLk),validElement(SctyCSDLk),validElement(MsgHdr))|

