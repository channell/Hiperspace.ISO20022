# pacs.003.001.11-physical
```mermaid
classDiagram
    class ISO20022.Pacs003001.FIToFICustomerDirectDebitV11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs003001.SupplementaryData1~
        # DrctDbtTxInf  : global::System.Collections.Generic.List~ISO20022.Pacs003001.DirectDebitTransactionInformation31~
        # GrpHdr  : ISO20022.Pacs003001.GroupHeader125
    }
    ISO20022.Pacs003001.FIToFICustomerDirectDebitV11 *-- ISO20022.Pacs003001.SupplementaryData1
    ISO20022.Pacs003001.FIToFICustomerDirectDebitV11 *-- ISO20022.Pacs003001.DirectDebitTransactionInformation31
    ISO20022.Pacs003001.FIToFICustomerDirectDebitV11 --> ISO20022.Pacs003001.GroupHeader125
    class ISO20022.Pacs003001.GroupHeader125 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pacs003001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs003001.BranchAndFinancialInstitutionIdentification8
        + PmtTpInf  : ISO20022.Pacs003001.PaymentTypeInformation27
        + SttlmInf  : ISO20022.Pacs003001.SettlementInstruction14
        + IntrBkSttlmDt  : DateTime
        + TtlIntrBkSttlmAmt  : ISO20022.Pacs003001.ActiveCurrencyAndAmount
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + BtchBookg  : String
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pacs003001.Authorisation1Choice~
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

## EntityImpl ISO20022.Pacs003001.FIToFICustomerDirectDebitV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs003001.SupplementaryData1>||XmlElement()||
|#|DrctDbtTxInf|global::System.Collections.Generic.List<ISO20022.Pacs003001.DirectDebitTransactionInformation31>||XmlElement()||
|#|GrpHdr|ISO20022.Pacs003001.GroupHeader125||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""DrctDbtTxInf""",DrctDbtTxInf),validList("""DrctDbtTxInf""",DrctDbtTxInf),validElement(DrctDbtTxInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pacs003001.GroupHeader125


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pacs003001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs003001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|PmtTpInf|ISO20022.Pacs003001.PaymentTypeInformation27||XmlElement()||
|+|SttlmInf|ISO20022.Pacs003001.SettlementInstruction14||XmlElement()||
|+|IntrBkSttlmDt|DateTime||XmlElement()||
|+|TtlIntrBkSttlmAmt|ISO20022.Pacs003001.ActiveCurrencyAndAmount||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|BtchBookg|String||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pacs003001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validElement(PmtTpInf),validElement(SttlmInf),validElement(TtlIntrBkSttlmAmt),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15)"""),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

