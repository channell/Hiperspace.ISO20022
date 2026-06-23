# pacs.007.001.13-physical
```mermaid
classDiagram
    class ISO20022.Pacs007001.FIToFIPaymentReversalV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs007001.SupplementaryData1~
        # TxInf  : global::System.Collections.Generic.List~ISO20022.Pacs007001.PaymentTransaction149~
        # OrgnlGrpInf  : ISO20022.Pacs007001.OriginalGroupHeader20
        # GrpHdr  : ISO20022.Pacs007001.GroupHeader127
    }
    ISO20022.Pacs007001.FIToFIPaymentReversalV13 *-- ISO20022.Pacs007001.SupplementaryData1
    ISO20022.Pacs007001.FIToFIPaymentReversalV13 *-- ISO20022.Pacs007001.PaymentTransaction149
    ISO20022.Pacs007001.FIToFIPaymentReversalV13 *-- ISO20022.Pacs007001.OriginalGroupHeader20
    ISO20022.Pacs007001.FIToFIPaymentReversalV13 --> ISO20022.Pacs007001.GroupHeader127
    class ISO20022.Pacs007001.GroupHeader127 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pacs007001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs007001.BranchAndFinancialInstitutionIdentification8
        + SttlmInf  : ISO20022.Pacs007001.SettlementInstruction15
        + IntrBkSttlmDt  : DateTime
        + TtlRvsdIntrBkSttlmAmt  : ISO20022.Pacs007001.ActiveCurrencyAndAmount
        + GrpRvsl  : String
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + BtchBookg  : String
        + Authstn  : global::System.Collections.Generic.List~ISO20022.Pacs007001.Authorisation1Choice~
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

## EntityImpl ISO20022.Pacs007001.FIToFIPaymentReversalV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs007001.SupplementaryData1>||XmlElement()||
|#|TxInf|global::System.Collections.Generic.List<ISO20022.Pacs007001.PaymentTransaction149>||XmlElement()||
|#|OrgnlGrpInf|ISO20022.Pacs007001.OriginalGroupHeader20||XmlElement()||
|#|GrpHdr|ISO20022.Pacs007001.GroupHeader127||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""TxInf""",TxInf),validElement(TxInf),validElement(OrgnlGrpInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pacs007001.GroupHeader127


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pacs007001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs007001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|SttlmInf|ISO20022.Pacs007001.SettlementInstruction15||XmlElement()||
|+|IntrBkSttlmDt|DateTime||XmlElement()||
|+|TtlRvsdIntrBkSttlmAmt|ISO20022.Pacs007001.ActiveCurrencyAndAmount||XmlElement()||
|+|GrpRvsl|String||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|BtchBookg|String||XmlElement()||
|+|Authstn|global::System.Collections.Generic.List<ISO20022.Pacs007001.Authorisation1Choice>||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt),validElement(SttlmInf),validElement(TtlRvsdIntrBkSttlmAmt),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15)"""),validList("""Authstn""",Authstn),validListMax("""Authstn""",Authstn,2),validElement(Authstn))|

