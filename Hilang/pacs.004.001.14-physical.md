# pacs.004.001.14-physical
```mermaid
classDiagram
    class ISO20022.Pacs004001.GroupHeader123 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pacs004001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs004001.BranchAndFinancialInstitutionIdentification8
        + PmtTpInf  : ISO20022.Pacs004001.PaymentTypeInformation28
        + SttlmInf  : ISO20022.Pacs004001.SettlementInstruction15
        + IntrBkSttlmDt  : DateTime
        + TtlRtrdIntrBkSttlmAmt  : ISO20022.Pacs004001.ActiveCurrencyAndAmount
        + GrpRtr  : String
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + BtchBookg  : String
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pacs004001.Authorisation1Choice~
        + CreDtTm  : DateTime
    }
    class ISO20022.Pacs004001.PaymentReturnV14 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs004001.SupplementaryData1~
        # TxInf  : global::System.Collections.Generic.List~ISO20022.Pacs004001.PaymentTransaction163~
        # OrgnlGrpInf  : ISO20022.Pacs004001.OriginalGroupHeader19
        # GrpHdr  : ISO20022.Pacs004001.GroupHeader123
    }
    ISO20022.Pacs004001.PaymentReturnV14 *-- ISO20022.Pacs004001.SupplementaryData1
    ISO20022.Pacs004001.PaymentReturnV14 *-- ISO20022.Pacs004001.PaymentTransaction163
    ISO20022.Pacs004001.PaymentReturnV14 *-- ISO20022.Pacs004001.OriginalGroupHeader19
    ISO20022.Pacs004001.PaymentReturnV14 --> ISO20022.Pacs004001.GroupHeader123
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pacs004001.GroupHeader123


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pacs004001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs004001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|PmtTpInf|ISO20022.Pacs004001.PaymentTypeInformation28||XmlElement()||
|+|SttlmInf|ISO20022.Pacs004001.SettlementInstruction15||XmlElement()||
|+|IntrBkSttlmDt|DateTime||XmlElement()||
|+|TtlRtrdIntrBkSttlmAmt|ISO20022.Pacs004001.ActiveCurrencyAndAmount||XmlElement()||
|+|GrpRtr|String||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|BtchBookg|String||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pacs004001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validElement(PmtTpInf),validElement(SttlmInf),validElement(TtlRtrdIntrBkSttlmAmt),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15}"""),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

---

## EntityImpl ISO20022.Pacs004001.PaymentReturnV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs004001.SupplementaryData1>||XmlElement()||
|#|TxInf|global::System.Collections.Generic.List<ISO20022.Pacs004001.PaymentTransaction163>||XmlElement()||
|#|OrgnlGrpInf|ISO20022.Pacs004001.OriginalGroupHeader19||XmlElement()||
|#|GrpHdr|ISO20022.Pacs004001.GroupHeader123||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""TxInf""",TxInf),validElement(TxInf),validElement(OrgnlGrpInf),validElement(GrpHdr))|

