# seev.047.001.03-physical
```mermaid
classDiagram
    class ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev047001.SupplementaryData1~
        # DsclsrInf  : ISO20022.Seev047001.Disclosure3Choice
        # RspndgIntrmy  : ISO20022.Seev047001.PartyIdentification219
        # DsclsrRspnId  : String
        # IssrDsclsrReqRef  : ISO20022.Seev047001.DisclosureRequestIdentification1
        # Pgntn  : ISO20022.Seev047001.Pagination1
    }
    ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03 *-- ISO20022.Seev047001.SupplementaryData1
    ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03 *-- ISO20022.Seev047001.Disclosure3Choice
    ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03 *-- ISO20022.Seev047001.PartyIdentification219
    ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03 *-- ISO20022.Seev047001.DisclosureRequestIdentification1
    ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03 *-- ISO20022.Seev047001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev047001.SupplementaryData1>||XmlElement()||
|#|DsclsrInf|ISO20022.Seev047001.Disclosure3Choice||XmlElement()||
|#|RspndgIntrmy|ISO20022.Seev047001.PartyIdentification219||XmlElement()||
|#|DsclsrRspnId|String||XmlElement()||
|#|IssrDsclsrReqRef|ISO20022.Seev047001.DisclosureRequestIdentification1||XmlElement()||
|#|Pgntn|ISO20022.Seev047001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(DsclsrInf),validElement(RspndgIntrmy),validElement(IssrDsclsrReqRef),validElement(Pgntn))|

