# acmt.021.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt021001.SupplementaryData1~
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Acmt021001.PartyAndSignature4~
        # TrfAcctSvcrId  : ISO20022.Acmt021001.BranchAndFinancialInstitutionIdentification8
        # BalTrfAcct  : ISO20022.Acmt021001.AccountForAction1
        # AcctSvcrId  : ISO20022.Acmt021001.BranchAndFinancialInstitutionIdentification8
        # AcctId  : ISO20022.Acmt021001.AccountForAction1
        # OrgId  : ISO20022.Acmt021001.OrganisationIdentification39
        # Fr  : ISO20022.Acmt021001.OrganisationIdentification39
        # Refs  : ISO20022.Acmt021001.References3
    }
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.SupplementaryData1
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.PartyAndSignature4
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.AccountForAction1
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.AccountForAction1
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.OrganisationIdentification39
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.OrganisationIdentification39
    ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04 *-- ISO20022.Acmt021001.References3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt021001.AccountClosingAdditionalInformationRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt021001.SupplementaryData1>||XmlElement()||
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Acmt021001.PartyAndSignature4>||XmlElement()||
|#|TrfAcctSvcrId|ISO20022.Acmt021001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|BalTrfAcct|ISO20022.Acmt021001.AccountForAction1||XmlElement()||
|#|AcctSvcrId|ISO20022.Acmt021001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|AcctId|ISO20022.Acmt021001.AccountForAction1||XmlElement()||
|#|OrgId|ISO20022.Acmt021001.OrganisationIdentification39||XmlElement()||
|#|Fr|ISO20022.Acmt021001.OrganisationIdentification39||XmlElement()||
|#|Refs|ISO20022.Acmt021001.References3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validElement(TrfAcctSvcrId),validElement(BalTrfAcct),validElement(AcctSvcrId),validElement(AcctId),validElement(OrgId),validElement(Fr),validElement(Refs))|

