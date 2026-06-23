# seev.048.001.01-physical
```mermaid
classDiagram
    class ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev048001.SupplementaryData1~
        # RspndgIntrmy  : ISO20022.Seev048001.PartyIdentification215
        # IssrDsclsrReqRef  : ISO20022.Seev048001.DisclosureRequestIdentification1
        # DsclsrRspnId  : String
    }
    ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01 *-- ISO20022.Seev048001.SupplementaryData1
    ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01 *-- ISO20022.Seev048001.PartyIdentification215
    ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01 *-- ISO20022.Seev048001.DisclosureRequestIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev048001.SupplementaryData1>||XmlElement()||
|#|RspndgIntrmy|ISO20022.Seev048001.PartyIdentification215||XmlElement()||
|#|IssrDsclsrReqRef|ISO20022.Seev048001.DisclosureRequestIdentification1||XmlElement()||
|#|DsclsrRspnId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(RspndgIntrmy),validElement(IssrDsclsrReqRef))|

