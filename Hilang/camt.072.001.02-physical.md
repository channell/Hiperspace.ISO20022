# camt.072.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt072001.SupplementaryData1~
        # UndrlygIntraBal  : ISO20022.Camt072001.IntraBalance5
        # ReqDtls  : global::System.Collections.Generic.List~ISO20022.Camt072001.RequestDetails22~
        # CshAcctSvcr  : ISO20022.Camt072001.BranchAndFinancialInstitutionIdentification8
        # CshAcctOwnr  : ISO20022.Camt072001.SystemPartyIdentification8
        # CshAcct  : ISO20022.Camt072001.CashAccount40
        # Id  : ISO20022.Camt072001.DocumentIdentification51
    }
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.SupplementaryData1
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.IntraBalance5
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.RequestDetails22
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.SystemPartyIdentification8
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.CashAccount40
    ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02 *-- ISO20022.Camt072001.DocumentIdentification51
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt072001.IntraBalanceMovementModificationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt072001.SupplementaryData1>||XmlElement()||
|#|UndrlygIntraBal|ISO20022.Camt072001.IntraBalance5||XmlElement()||
|#|ReqDtls|global::System.Collections.Generic.List<ISO20022.Camt072001.RequestDetails22>||XmlElement()||
|#|CshAcctSvcr|ISO20022.Camt072001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|CshAcctOwnr|ISO20022.Camt072001.SystemPartyIdentification8||XmlElement()||
|#|CshAcct|ISO20022.Camt072001.CashAccount40||XmlElement()||
|#|Id|ISO20022.Camt072001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(UndrlygIntraBal),validRequired("""ReqDtls""",ReqDtls),validList("""ReqDtls""",ReqDtls),validElement(ReqDtls),validElement(CshAcctSvcr),validElement(CshAcctOwnr),validElement(CshAcct),validElement(Id))|

