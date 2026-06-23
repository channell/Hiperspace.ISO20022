# seev.046.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev046001.SupplementaryData1~
        # Issr  : ISO20022.Seev046001.PartyIdentification129Choice
        # CxlRsn  : String
        # IssrDsclsrReqRef  : ISO20022.Seev046001.DisclosureRequestIdentification1
    }
    ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01 *-- ISO20022.Seev046001.SupplementaryData1
    ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01 *-- ISO20022.Seev046001.PartyIdentification129Choice
    ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01 *-- ISO20022.Seev046001.DisclosureRequestIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev046001.SupplementaryData1>||XmlElement()||
|#|Issr|ISO20022.Seev046001.PartyIdentification129Choice||XmlElement()||
|#|CxlRsn|String||XmlElement()||
|#|IssrDsclsrReqRef|ISO20022.Seev046001.DisclosureRequestIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Issr),validElement(IssrDsclsrReqRef))|

