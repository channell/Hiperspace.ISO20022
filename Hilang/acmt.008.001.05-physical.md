# acmt.008.001.05-physical
```mermaid
classDiagram
    class ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt008001.SupplementaryData1~
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Acmt008001.PartyAndSignature4~
        # RefAcct  : ISO20022.Acmt008001.CashAccount40
        # Grp  : global::System.Collections.Generic.List~ISO20022.Acmt008001.Group6~
        # Mndt  : global::System.Collections.Generic.List~ISO20022.Acmt008001.OperationMandate7~
        # Org  : ISO20022.Acmt008001.Organisation42
        # AcctSvcrId  : ISO20022.Acmt008001.BranchAndFinancialInstitutionIdentification8
        # Acct  : ISO20022.Acmt008001.CustomerAccount4
        # UndrlygMstrAgrmt  : ISO20022.Acmt008001.ContractDocument1
        # CtrctDts  : ISO20022.Acmt008001.AccountContract2
        # Fr  : ISO20022.Acmt008001.OrganisationIdentification39
        # Refs  : ISO20022.Acmt008001.References4
    }
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.SupplementaryData1
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.PartyAndSignature4
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.CashAccount40
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.Group6
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.OperationMandate7
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.Organisation42
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.CustomerAccount4
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.ContractDocument1
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.AccountContract2
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.OrganisationIdentification39
    ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05 *-- ISO20022.Acmt008001.References4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt008001.AccountOpeningAmendmentRequestV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt008001.SupplementaryData1>||XmlElement()||
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Acmt008001.PartyAndSignature4>||XmlElement()||
|#|RefAcct|ISO20022.Acmt008001.CashAccount40||XmlElement()||
|#|Grp|global::System.Collections.Generic.List<ISO20022.Acmt008001.Group6>||XmlElement()||
|#|Mndt|global::System.Collections.Generic.List<ISO20022.Acmt008001.OperationMandate7>||XmlElement()||
|#|Org|ISO20022.Acmt008001.Organisation42||XmlElement()||
|#|AcctSvcrId|ISO20022.Acmt008001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|Acct|ISO20022.Acmt008001.CustomerAccount4||XmlElement()||
|#|UndrlygMstrAgrmt|ISO20022.Acmt008001.ContractDocument1||XmlElement()||
|#|CtrctDts|ISO20022.Acmt008001.AccountContract2||XmlElement()||
|#|Fr|ISO20022.Acmt008001.OrganisationIdentification39||XmlElement()||
|#|Refs|ISO20022.Acmt008001.References4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validElement(RefAcct),validList("""Grp""",Grp),validElement(Grp),validList("""Mndt""",Mndt),validElement(Mndt),validElement(Org),validElement(AcctSvcrId),validElement(Acct),validElement(UndrlygMstrAgrmt),validElement(CtrctDts),validElement(Fr),validElement(Refs))|

