# acmt.012.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt012001.SupplementaryData1~
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Acmt012001.PartyAndSignature4~
        # AcctId  : global::System.Collections.Generic.List~ISO20022.Acmt012001.AccountForAction1~
        # AcctSvcrId  : ISO20022.Acmt012001.BranchAndFinancialInstitutionIdentification8
        # OrgId  : ISO20022.Acmt012001.OrganisationIdentification39
        # Fr  : ISO20022.Acmt012001.OrganisationIdentification39
        # Refs  : ISO20022.Acmt012001.References3
    }
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.SupplementaryData1
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.PartyAndSignature4
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.AccountForAction1
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.OrganisationIdentification39
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.OrganisationIdentification39
    ISO20022.Acmt012001.AccountAdditionalInformationRequestV04 *-- ISO20022.Acmt012001.References3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt012001.AccountAdditionalInformationRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt012001.SupplementaryData1>||XmlElement()||
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Acmt012001.PartyAndSignature4>||XmlElement()||
|#|AcctId|global::System.Collections.Generic.List<ISO20022.Acmt012001.AccountForAction1>||XmlElement()||
|#|AcctSvcrId|ISO20022.Acmt012001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|OrgId|ISO20022.Acmt012001.OrganisationIdentification39||XmlElement()||
|#|Fr|ISO20022.Acmt012001.OrganisationIdentification39||XmlElement()||
|#|Refs|ISO20022.Acmt012001.References3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validRequired("""AcctId""",AcctId),validList("""AcctId""",AcctId),validElement(AcctId),validElement(AcctSvcrId),validElement(OrgId),validElement(Fr),validElement(Refs))|

