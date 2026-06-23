# camt.075.001.02-physical
```mermaid
classDiagram
    class ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt075001.SupplementaryData1~
        # UndrlygIntraBal  : ISO20022.Camt075001.IntraBalance5
        # CshAcctSvcr  : ISO20022.Camt075001.BranchAndFinancialInstitutionIdentification8
        # CshAcctOwnr  : ISO20022.Camt075001.SystemPartyIdentification8
        # CshAcct  : ISO20022.Camt075001.CashAccount40
        # PrcgSts  : ISO20022.Camt075001.ProcessingStatus69Choice
        # TxId  : ISO20022.Camt075001.References14
        # ReqRef  : String
        # Id  : ISO20022.Camt075001.DocumentIdentification51
    }
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.SupplementaryData1
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.IntraBalance5
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.BranchAndFinancialInstitutionIdentification8
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.SystemPartyIdentification8
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.CashAccount40
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.ProcessingStatus69Choice
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.References14
    ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02 *-- ISO20022.Camt075001.DocumentIdentification51
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt075001.IntraBalanceMovementCancellationRequestStatusAdviceV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt075001.SupplementaryData1>||XmlElement()||
|#|UndrlygIntraBal|ISO20022.Camt075001.IntraBalance5||XmlElement()||
|#|CshAcctSvcr|ISO20022.Camt075001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|#|CshAcctOwnr|ISO20022.Camt075001.SystemPartyIdentification8||XmlElement()||
|#|CshAcct|ISO20022.Camt075001.CashAccount40||XmlElement()||
|#|PrcgSts|ISO20022.Camt075001.ProcessingStatus69Choice||XmlElement()||
|#|TxId|ISO20022.Camt075001.References14||XmlElement()||
|#|ReqRef|String||XmlElement()||
|#|Id|ISO20022.Camt075001.DocumentIdentification51||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(UndrlygIntraBal),validElement(CshAcctSvcr),validElement(CshAcctOwnr),validElement(CshAcct),validElement(PrcgSts),validElement(TxId),validElement(Id))|

