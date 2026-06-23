# camt.105.001.03-physical
```mermaid
classDiagram
    class ISO20022.Camt105001.ChargesPaymentNotificationV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt105001.SupplementaryData1~
        # Chrgs  : ISO20022.Camt105001.Charges5Choice
        # GrpHdr  : ISO20022.Camt105001.GroupHeader126
    }
    ISO20022.Camt105001.ChargesPaymentNotificationV03 *-- ISO20022.Camt105001.SupplementaryData1
    ISO20022.Camt105001.ChargesPaymentNotificationV03 *-- ISO20022.Camt105001.Charges5Choice
    ISO20022.Camt105001.ChargesPaymentNotificationV03 --> ISO20022.Camt105001.GroupHeader126
    class ISO20022.Camt105001.GroupHeader126 {
        # MsgId  : String
        + ChrgsAcctOwnr  : ISO20022.Camt105001.BranchAndFinancialInstitutionIdentification8
        + ChrgsAcct  : ISO20022.Camt105001.CashAccount40
        + TtlChrgs  : ISO20022.Camt105001.TotalCharges7
        + ChrgsRqstr  : ISO20022.Camt105001.BranchAndFinancialInstitutionIdentification8
        + CreDtTm  : DateTime
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt105001.ChargesPaymentNotificationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt105001.SupplementaryData1>||XmlElement()||
|#|Chrgs|ISO20022.Camt105001.Charges5Choice||XmlElement()||
|#|GrpHdr|ISO20022.Camt105001.GroupHeader126||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Chrgs),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Camt105001.GroupHeader126


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|ChrgsAcctOwnr|ISO20022.Camt105001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|ChrgsAcct|ISO20022.Camt105001.CashAccount40||XmlElement()||
|+|TtlChrgs|ISO20022.Camt105001.TotalCharges7||XmlElement()||
|+|ChrgsRqstr|ISO20022.Camt105001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ChrgsAcctOwnr),validElement(ChrgsAcct),validElement(TtlChrgs),validElement(ChrgsRqstr))|

