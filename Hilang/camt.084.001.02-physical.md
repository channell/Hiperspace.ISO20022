# camt.084.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 {
        # SubBal  : global::System.Collections.Generic.List~ISO20022.Camt084001.IntraBalancePosting5~
        # CshAcctSvcr  : ISO20022.Camt084001.BranchAndFinancialInstitutionIdentification8
        # CshAcctOwnr  : ISO20022.Camt084001.SystemPartyIdentification8
        # CshAcct  : ISO20022.Camt084001.CashAccount40
        # RptGnlDtls  : ISO20022.Camt084001.IntraBalanceReport6
        # Pgntn  : ISO20022.Camt084001.Pagination1
        # Id  : ISO20022.Camt084001.DocumentIdentification51
    }
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.IntraBalancePosting5
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.SystemPartyIdentification8
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.CashAccount40
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.IntraBalanceReport6
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.Pagination1
    ISO20022.Camt084001.IntraBalanceMovementPostingReportV02 *-- ISO20022.Camt084001.DocumentIdentification51
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt084001.IntraBalanceMovementPostingReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SubBal|global::System.Collections.Generic.List<ISO20022.Camt084001.IntraBalancePosting5>||XmlElement()||
|#|CshAcctSvcr|ISO20022.Camt084001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|CshAcctOwnr|ISO20022.Camt084001.SystemPartyIdentification8||XmlElement()||
|#|CshAcct|ISO20022.Camt084001.CashAccount40||XmlElement()||
|#|RptGnlDtls|ISO20022.Camt084001.IntraBalanceReport6||XmlElement()||
|#|Pgntn|ISO20022.Camt084001.Pagination1||XmlElement()||
|#|Id|ISO20022.Camt084001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SubBal""",SubBal),validElement(SubBal),validElement(CshAcctSvcr),validElement(CshAcctOwnr),validElement(CshAcct),validElement(RptGnlDtls),validElement(Pgntn),validElement(Id))|

