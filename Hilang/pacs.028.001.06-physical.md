# pacs.028.001.06-physical
```mermaid
classDiagram
    class ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pacs028001.SupplementaryData1~
        # TxInf  : global::System.Collections.Generic.List~ISO20022.Pacs028001.PaymentTransaction158~
        # OrgnlGrpInf  : global::System.Collections.Generic.List~ISO20022.Pacs028001.OriginalGroupInformation27~
        # GrpHdr  : ISO20022.Pacs028001.GroupHeader109
    }
    ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06 *-- ISO20022.Pacs028001.SupplementaryData1
    ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06 *-- ISO20022.Pacs028001.PaymentTransaction158
    ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06 *-- ISO20022.Pacs028001.OriginalGroupInformation27
    ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06 --> ISO20022.Pacs028001.GroupHeader109
    class ISO20022.Pacs028001.GroupHeader109 {
        # MsgId  : String
        + InstdAgt  : ISO20022.Pacs028001.BranchAndFinancialInstitutionIdentification8
        + InstgAgt  : ISO20022.Pacs028001.BranchAndFinancialInstitutionIdentification8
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

## EntityImpl ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pacs028001.SupplementaryData1>||XmlElement()||
|#|TxInf|global::System.Collections.Generic.List<ISO20022.Pacs028001.PaymentTransaction158>||XmlElement()||
|#|OrgnlGrpInf|global::System.Collections.Generic.List<ISO20022.Pacs028001.OriginalGroupInformation27>||XmlElement()||
|#|GrpHdr|ISO20022.Pacs028001.GroupHeader109||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""TxInf""",TxInf),validElement(TxInf),validList("""OrgnlGrpInf""",OrgnlGrpInf),validElement(OrgnlGrpInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pacs028001.GroupHeader109


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|InstdAgt|ISO20022.Pacs028001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InstgAgt|ISO20022.Pacs028001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InstdAgt),validElement(InstgAgt))|

