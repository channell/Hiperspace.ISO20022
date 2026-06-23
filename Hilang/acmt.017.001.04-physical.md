# acmt.017.001.04-physical
```mermaid
classDiagram
    class ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt017001.SupplementaryData1~
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Acmt017001.PartyAndSignature4~
        # AddtlMsgInf  : ISO20022.Acmt017001.AdditionalInformation5
        # Grp  : global::System.Collections.Generic.List~ISO20022.Acmt017001.Group5~
        # Mndt  : global::System.Collections.Generic.List~ISO20022.Acmt017001.OperationMandate6~
        # OrgId  : ISO20022.Acmt017001.Organisation44
        # AcctSvcrId  : ISO20022.Acmt017001.BranchAndFinancialInstitutionIdentification8
        # AcctId  : global::System.Collections.Generic.List~ISO20022.Acmt017001.AccountForAction1~
        # UndrlygMstrAgrmt  : ISO20022.Acmt017001.ContractDocument1
        # CtrctDts  : ISO20022.Acmt017001.AccountContract2
        # Fr  : ISO20022.Acmt017001.OrganisationIdentification39
        # Refs  : ISO20022.Acmt017001.References4
    }
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.SupplementaryData1
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.PartyAndSignature4
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.AdditionalInformation5
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.Group5
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.OperationMandate6
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.Organisation44
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.AccountForAction1
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.ContractDocument1
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.AccountContract2
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.OrganisationIdentification39
    ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04 *-- ISO20022.Acmt017001.References4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt017001.AccountMandateMaintenanceRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt017001.SupplementaryData1>||XmlElement()||
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Acmt017001.PartyAndSignature4>||XmlElement()||
|#|AddtlMsgInf|ISO20022.Acmt017001.AdditionalInformation5||XmlElement()||
|#|Grp|global::System.Collections.Generic.List<ISO20022.Acmt017001.Group5>||XmlElement()||
|#|Mndt|global::System.Collections.Generic.List<ISO20022.Acmt017001.OperationMandate6>||XmlElement()||
|#|OrgId|ISO20022.Acmt017001.Organisation44||XmlElement()||
|#|AcctSvcrId|ISO20022.Acmt017001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|AcctId|global::System.Collections.Generic.List<ISO20022.Acmt017001.AccountForAction1>||XmlElement()||
|#|UndrlygMstrAgrmt|ISO20022.Acmt017001.ContractDocument1||XmlElement()||
|#|CtrctDts|ISO20022.Acmt017001.AccountContract2||XmlElement()||
|#|Fr|ISO20022.Acmt017001.OrganisationIdentification39||XmlElement()||
|#|Refs|ISO20022.Acmt017001.References4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validElement(AddtlMsgInf),validList("""Grp""",Grp),validElement(Grp),validRequired("""Mndt""",Mndt),validList("""Mndt""",Mndt),validElement(Mndt),validElement(OrgId),validElement(AcctSvcrId),validRequired("""AcctId""",AcctId),validList("""AcctId""",AcctId),validElement(AcctId),validElement(UndrlygMstrAgrmt),validElement(CtrctDts),validElement(Fr),validElement(Refs))|

