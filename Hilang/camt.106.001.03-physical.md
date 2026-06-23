# camt.106.001.03-physical
```mermaid
classDiagram
    class ISO20022.Camt106001.ChargesPaymentRequestV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt106001.SupplementaryData1~
        # Chrgs  : ISO20022.Camt106001.Charges6Choice
        # GrpHdr  : ISO20022.Camt106001.GroupHeader130
    }
    ISO20022.Camt106001.ChargesPaymentRequestV03 *-- ISO20022.Camt106001.SupplementaryData1
    ISO20022.Camt106001.ChargesPaymentRequestV03 *-- ISO20022.Camt106001.Charges6Choice
    ISO20022.Camt106001.ChargesPaymentRequestV03 --> ISO20022.Camt106001.GroupHeader130
    class ISO20022.Camt106001.GroupHeader130 {
        # MsgId  : String
        + ChrgsAcctAgtAcct  : ISO20022.Camt106001.CashAccount40
        + ChrgsAcctAgt  : ISO20022.Camt106001.BranchAndFinancialInstitutionIdentification8
        + TtlChrgs  : ISO20022.Camt106001.TotalCharges7
        + SttlmInstr  : ISO20022.Camt106001.SettlementInstruction19
        + ChrgsRqstr  : ISO20022.Camt106001.BranchAndFinancialInstitutionIdentification8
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

## EntityImpl ISO20022.Camt106001.ChargesPaymentRequestV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt106001.SupplementaryData1>||XmlElement()||
|#|Chrgs|ISO20022.Camt106001.Charges6Choice||XmlElement()||
|#|GrpHdr|ISO20022.Camt106001.GroupHeader130||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Chrgs),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Camt106001.GroupHeader130


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|ChrgsAcctAgtAcct|ISO20022.Camt106001.CashAccount40||XmlElement()||
|+|ChrgsAcctAgt|ISO20022.Camt106001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|TtlChrgs|ISO20022.Camt106001.TotalCharges7||XmlElement()||
|+|SttlmInstr|ISO20022.Camt106001.SettlementInstruction19||XmlElement()||
|+|ChrgsRqstr|ISO20022.Camt106001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ChrgsAcctAgtAcct),validElement(ChrgsAcctAgt),validElement(TtlChrgs),validElement(SttlmInstr),validElement(ChrgsRqstr))|

