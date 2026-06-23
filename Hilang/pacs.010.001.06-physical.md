# pacs.010.001.06-physical
```mermaid
classDiagram
    class ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs010001.SupplementaryData1~
        # CdtInstr  : global::System.Collections.Generic.List~ISO20022.Pacs010001.CreditTransferTransaction66~
        # GrpHdr  : ISO20022.Pacs010001.GroupHeader119
    }
    ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06 *-- ISO20022.Pacs010001.SupplementaryData1
    ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06 *-- ISO20022.Pacs010001.CreditTransferTransaction66
    ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06 --> ISO20022.Pacs010001.GroupHeader119
    class ISO20022.Pacs010001.GroupHeader119 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pacs010001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs010001.BranchAndFinancialInstitutionIdentification8
        + CtrlSum  : Decimal
        + NbOfTxs  : String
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

## EntityImpl ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs010001.SupplementaryData1>||XmlElement()||
|#|CdtInstr|global::System.Collections.Generic.List<ISO20022.Pacs010001.CreditTransferTransaction66>||XmlElement()||
|#|GrpHdr|ISO20022.Pacs010001.GroupHeader119||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CdtInstr""",CdtInstr),validList("""CdtInstr""",CdtInstr),validElement(CdtInstr),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pacs010001.GroupHeader119


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pacs010001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs010001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15)"""))|

