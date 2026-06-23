# camt.068.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt068001.SupplementaryData1~
        # IntraBal  : ISO20022.Camt068001.IntraBalance6
        # CshAcctSvcr  : ISO20022.Camt068001.BranchAndFinancialInstitutionIdentification8
        # CshAcctOwnr  : ISO20022.Camt068001.SystemPartyIdentification8
        # CshAcct  : ISO20022.Camt068001.CashAccount40
        # AddtlParams  : ISO20022.Camt068001.AdditionalParameters16
        # Id  : ISO20022.Camt068001.DocumentIdentification51
    }
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.SupplementaryData1
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.IntraBalance6
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.SystemPartyIdentification8
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.CashAccount40
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.AdditionalParameters16
    ISO20022.Camt068001.IntraBalanceMovementConfirmationV02 *-- ISO20022.Camt068001.DocumentIdentification51
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt068001.IntraBalanceMovementConfirmationV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt068001.SupplementaryData1>||XmlElement()||
|#|IntraBal|ISO20022.Camt068001.IntraBalance6||XmlElement()||
|#|CshAcctSvcr|ISO20022.Camt068001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|CshAcctOwnr|ISO20022.Camt068001.SystemPartyIdentification8||XmlElement()||
|#|CshAcct|ISO20022.Camt068001.CashAccount40||XmlElement()||
|#|AddtlParams|ISO20022.Camt068001.AdditionalParameters16||XmlElement()||
|#|Id|ISO20022.Camt068001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(IntraBal),validElement(CshAcctSvcr),validElement(CshAcctOwnr),validElement(CshAcct),validElement(AddtlParams),validElement(Id))|

