# pacs.009.001.12-physical
```mermaid
classDiagram
    class ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs009001.SupplementaryData1~
        # CdtTrfTxInf  : global::System.Collections.Generic.List~ISO20022.Pacs009001.CreditTransferTransaction67~
        # GrpHdr  : ISO20022.Pacs009001.GroupHeader131
    }
    ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12 *-- ISO20022.Pacs009001.SupplementaryData1
    ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12 *-- ISO20022.Pacs009001.CreditTransferTransaction67
    ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12 --> ISO20022.Pacs009001.GroupHeader131
    class ISO20022.Pacs009001.GroupHeader131 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pacs009001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs009001.BranchAndFinancialInstitutionIdentification8
        + PmtTpInf  : ISO20022.Pacs009001.PaymentTypeInformation28
        + SttlmInf  : ISO20022.Pacs009001.SettlementInstruction15
        + IntrBkSttlmDt  : DateTime
        + TtlIntrBkSttlmAmt  : ISO20022.Pacs009001.ActiveCurrencyAndAmount
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + BtchBookg  : String
        + XpryDtTm  : DateTime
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

## EntityImpl ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs009001.SupplementaryData1>||XmlElement()||
|#|CdtTrfTxInf|global::System.Collections.Generic.List<ISO20022.Pacs009001.CreditTransferTransaction67>||XmlElement()||
|#|GrpHdr|ISO20022.Pacs009001.GroupHeader131||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CdtTrfTxInf""",CdtTrfTxInf),validList("""CdtTrfTxInf""",CdtTrfTxInf),validElement(CdtTrfTxInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pacs009001.GroupHeader131


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pacs009001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs009001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|PmtTpInf|ISO20022.Pacs009001.PaymentTypeInformation28||XmlElement()||
|+|SttlmInf|ISO20022.Pacs009001.SettlementInstruction15||XmlElement()||
|+|IntrBkSttlmDt|DateTime||XmlElement()||
|+|TtlIntrBkSttlmAmt|ISO20022.Pacs009001.ActiveCurrencyAndAmount||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|BtchBookg|String||XmlElement()||
|+|XpryDtTm|DateTime||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validElement(PmtTpInf),validElement(SttlmInf),validElement(TtlIntrBkSttlmAmt),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15)"""))|

