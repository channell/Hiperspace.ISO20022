# acmt.015.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt015001.SupplementaryData1~
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Acmt015001.PartyAndSignature4~
        # AddtlMsgInf  : ISO20022.Acmt015001.AdditionalInformation5
        # Org  : ISO20022.Acmt015001.OrganisationModification3
        # AcctSvcrId  : ISO20022.Acmt015001.BranchAndFinancialInstitutionIdentification8
        # Acct  : ISO20022.Acmt015001.CustomerAccountModification1
        # UndrlygMstrAgrmt  : ISO20022.Acmt015001.ContractDocument1
        # CtrctDts  : ISO20022.Acmt015001.AccountContract2
        # Fr  : ISO20022.Acmt015001.OrganisationIdentification39
        # Refs  : ISO20022.Acmt015001.References4
    }
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.SupplementaryData1
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.PartyAndSignature4
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.AdditionalInformation5
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.OrganisationModification3
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.CustomerAccountModification1
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.ContractDocument1
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.AccountContract2
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.OrganisationIdentification39
    ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04 *-- ISO20022.Acmt015001.References4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt015001.AccountExcludedMandateMaintenanceRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt015001.SupplementaryData1>||XmlElement()||
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Acmt015001.PartyAndSignature4>||XmlElement()||
|#|AddtlMsgInf|ISO20022.Acmt015001.AdditionalInformation5||XmlElement()||
|#|Org|ISO20022.Acmt015001.OrganisationModification3||XmlElement()||
|#|AcctSvcrId|ISO20022.Acmt015001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|Acct|ISO20022.Acmt015001.CustomerAccountModification1||XmlElement()||
|#|UndrlygMstrAgrmt|ISO20022.Acmt015001.ContractDocument1||XmlElement()||
|#|CtrctDts|ISO20022.Acmt015001.AccountContract2||XmlElement()||
|#|Fr|ISO20022.Acmt015001.OrganisationIdentification39||XmlElement()||
|#|Refs|ISO20022.Acmt015001.References4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validElement(AddtlMsgInf),validElement(Org),validElement(AcctSvcrId),validElement(Acct),validElement(UndrlygMstrAgrmt),validElement(CtrctDts),validElement(Fr),validElement(Refs))|

