# pacs
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Pacs.Document {
        # FIToFIPmtStsRpt  : ISO20022.Pacs002001.FIToFIPaymentStatusReportV15
        # FIToFICstmrDrctDbt  : ISO20022.Pacs003001.FIToFICustomerDirectDebitV11
        # PmtRtr  : ISO20022.Pacs004001.PaymentReturnV14
        # FIToFIPmtRvsl  : ISO20022.Pacs007001.FIToFIPaymentReversalV13
        # FIToFICstmrCdtTrf  : ISO20022.Pacs008001.FIToFICustomerCreditTransferV13
        # FICdtTrf  : ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12
        # FIDrctDbt  : ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06
        # FIToFIPmtStsReq  : ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06
        # MulSttlmReq  : ISO20022.Pacs029001.MultilateralSettlementRequestV02
    }
    ISO20022.Pacs.Document --> ISO20022.Pacs002001.FIToFIPaymentStatusReportV15
    ISO20022.Pacs.Document --> ISO20022.Pacs003001.FIToFICustomerDirectDebitV11
    ISO20022.Pacs.Document --> ISO20022.Pacs004001.PaymentReturnV14
    ISO20022.Pacs.Document --> ISO20022.Pacs007001.FIToFIPaymentReversalV13
    ISO20022.Pacs.Document --> ISO20022.Pacs008001.FIToFICustomerCreditTransferV13
    ISO20022.Pacs.Document --> ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12
    ISO20022.Pacs.Document --> ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06
    ISO20022.Pacs.Document --> ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06
    ISO20022.Pacs.Document --> ISO20022.Pacs029001.MultilateralSettlementRequestV02
    class Hiperspace.Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = ) : Hiperspace.Edge
        + Tos (To = ) : Hiperspace.Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Hiperspace.Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Entity ISO20022.Pacs.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FIToFIPmtStsRpt|ISO20022.Pacs002001.FIToFIPaymentStatusReportV15||XmlElement()||
|#|FIToFICstmrDrctDbt|ISO20022.Pacs003001.FIToFICustomerDirectDebitV11||XmlElement()||
|#|PmtRtr|ISO20022.Pacs004001.PaymentReturnV14||XmlElement()||
|#|FIToFIPmtRvsl|ISO20022.Pacs007001.FIToFIPaymentReversalV13||XmlElement()||
|#|FIToFICstmrCdtTrf|ISO20022.Pacs008001.FIToFICustomerCreditTransferV13||XmlElement()||
|#|FICdtTrf|ISO20022.Pacs009001.FinancialInstitutionCreditTransferV12||XmlElement()||
|#|FIDrctDbt|ISO20022.Pacs010001.FinancialInstitutionDirectDebitV06||XmlElement()||
|#|FIToFIPmtStsReq|ISO20022.Pacs028001.FIToFIPaymentStatusRequestV06||XmlElement()||
|#|MulSttlmReq|ISO20022.Pacs029001.MultilateralSettlementRequestV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FIToFIPmtStsRpt),validElement(FIToFICstmrDrctDbt),validElement(PmtRtr),validElement(FIToFIPmtRvsl),validElement(FIToFICstmrCdtTrf),validElement(FICdtTrf),validElement(FIDrctDbt),validElement(FIToFIPmtStsReq),validElement(MulSttlmReq))|

---

## View Hiperspace.Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Hiperspace.Edge|||From = |
||Tos|Hiperspace.Edge|||To = |

