# acmt.009.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt009001.SupplementaryData1~
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Acmt009001.PartyAndSignature4~
        # UndrlygMstrAgrmt  : ISO20022.Acmt009001.ContractDocument1
        # AcctSvcrId  : ISO20022.Acmt009001.BranchAndFinancialInstitutionIdentification8
        # Acct  : ISO20022.Acmt009001.CustomerAccount4
        # OrgId  : ISO20022.Acmt009001.OrganisationIdentification39
        # Fr  : ISO20022.Acmt009001.OrganisationIdentification39
        # Refs  : ISO20022.Acmt009001.References3
    }
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.SupplementaryData1
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.PartyAndSignature4
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.ContractDocument1
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.CustomerAccount4
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.OrganisationIdentification39
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.OrganisationIdentification39
    ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04 *-- ISO20022.Acmt009001.References3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt009001.AccountOpeningAdditionalInformationRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt009001.SupplementaryData1>||XmlElement()||
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Acmt009001.PartyAndSignature4>||XmlElement()||
|#|UndrlygMstrAgrmt|ISO20022.Acmt009001.ContractDocument1||XmlElement()||
|#|AcctSvcrId|ISO20022.Acmt009001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|Acct|ISO20022.Acmt009001.CustomerAccount4||XmlElement()||
|#|OrgId|ISO20022.Acmt009001.OrganisationIdentification39||XmlElement()||
|#|Fr|ISO20022.Acmt009001.OrganisationIdentification39||XmlElement()||
|#|Refs|ISO20022.Acmt009001.References3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validElement(UndrlygMstrAgrmt),validElement(AcctSvcrId),validElement(Acct),validElement(OrgId),validElement(Fr),validElement(Refs))|

