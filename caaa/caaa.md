# caaa
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Caaa.Document {
        # AccptrAuthstnReq  : ISO20022.Caaa001001.AcceptorAuthorisationRequestV14
        # AccptrAuthstnRspn  : ISO20022.Caaa002001.AcceptorAuthorisationResponseV14
        # AccptrCmpltnAdvc  : ISO20022.Caaa003001.AcceptorCompletionAdviceV14
        # AccptrCmpltnAdvcRspn  : ISO20022.Caaa004001.AcceptorCompletionAdviceResponseV13
        # AccptrCxlReq  : ISO20022.Caaa005001.AcceptorCancellationRequestV14
        # AccptrCxlRspn  : ISO20022.Caaa006001.AcceptorCancellationResponseV13
        # AccptrCxlAdvc  : ISO20022.Caaa007001.AcceptorCancellationAdviceV14
        # AccptrCxlAdvcRspn  : ISO20022.Caaa008001.AcceptorCancellationAdviceResponseV13
        # AccptrRcncltnReq  : ISO20022.Caaa009001.AcceptorReconciliationRequestV13
        # AccptrRcncltnRspn  : ISO20022.Caaa010001.AcceptorReconciliationResponseV12
        # AccptrBtchTrf  : ISO20022.Caaa011001.AcceptorBatchTransferV14
        # AccptrBtchTrfRspn  : ISO20022.Caaa012001.AcceptorBatchTransferResponseV13
        # AccptrDgnstcReq  : ISO20022.Caaa013001.AcceptorDiagnosticRequestV13
        # AccptrDgnstcRspn  : ISO20022.Caaa014001.AcceptorDiagnosticResponseV12
        # AccptrRjctn  : ISO20022.Caaa015001.AcceptorRejectionV06
        # AccptrCcyConvsReq  : ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12
        # AccptrCcyConvsRspn  : ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12
        # AccptrCcyConvsAdvc  : ISO20022.Caaa018001.AcceptorCurrencyConversionAdviceV09
        # AccptrCcyConvsAdvcRspn  : ISO20022.Caaa019001.AcceptorCurrencyConversionAdviceResponseV08
        # TxAdvc  : ISO20022.Caaa020001.TransactionAdviceV06
        # TxAdvcRspn  : ISO20022.Caaa021001.TransactionAdviceResponseV06
        # AccptrNonFinReq  : ISO20022.Caaa022001.AcceptorNonFinancialRequestV05
        # AccptrNonFinRspn  : ISO20022.Caaa023001.AcceptorNonFinancialResponseV05
        # AccptrTxLgRptReq  : ISO20022.Caaa024001.AcceptorTransactionLogReportRequestV05
        # AccptrTxLgRptRspn  : ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05
        # AccptrToAcqrrBtchFileXchg  : ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02
        # AcqrrToAccptrBtchFileXchg  : ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02
    }
    ISO20022.Caaa.Document --> ISO20022.Caaa001001.AcceptorAuthorisationRequestV14
    ISO20022.Caaa.Document --> ISO20022.Caaa002001.AcceptorAuthorisationResponseV14
    ISO20022.Caaa.Document --> ISO20022.Caaa003001.AcceptorCompletionAdviceV14
    ISO20022.Caaa.Document --> ISO20022.Caaa004001.AcceptorCompletionAdviceResponseV13
    ISO20022.Caaa.Document --> ISO20022.Caaa005001.AcceptorCancellationRequestV14
    ISO20022.Caaa.Document --> ISO20022.Caaa006001.AcceptorCancellationResponseV13
    ISO20022.Caaa.Document --> ISO20022.Caaa007001.AcceptorCancellationAdviceV14
    ISO20022.Caaa.Document --> ISO20022.Caaa008001.AcceptorCancellationAdviceResponseV13
    ISO20022.Caaa.Document --> ISO20022.Caaa009001.AcceptorReconciliationRequestV13
    ISO20022.Caaa.Document --> ISO20022.Caaa010001.AcceptorReconciliationResponseV12
    ISO20022.Caaa.Document --> ISO20022.Caaa011001.AcceptorBatchTransferV14
    ISO20022.Caaa.Document --> ISO20022.Caaa012001.AcceptorBatchTransferResponseV13
    ISO20022.Caaa.Document --> ISO20022.Caaa013001.AcceptorDiagnosticRequestV13
    ISO20022.Caaa.Document --> ISO20022.Caaa014001.AcceptorDiagnosticResponseV12
    ISO20022.Caaa.Document --> ISO20022.Caaa015001.AcceptorRejectionV06
    ISO20022.Caaa.Document --> ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12
    ISO20022.Caaa.Document --> ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12
    ISO20022.Caaa.Document --> ISO20022.Caaa018001.AcceptorCurrencyConversionAdviceV09
    ISO20022.Caaa.Document --> ISO20022.Caaa019001.AcceptorCurrencyConversionAdviceResponseV08
    ISO20022.Caaa.Document --> ISO20022.Caaa020001.TransactionAdviceV06
    ISO20022.Caaa.Document --> ISO20022.Caaa021001.TransactionAdviceResponseV06
    ISO20022.Caaa.Document --> ISO20022.Caaa022001.AcceptorNonFinancialRequestV05
    ISO20022.Caaa.Document --> ISO20022.Caaa023001.AcceptorNonFinancialResponseV05
    ISO20022.Caaa.Document --> ISO20022.Caaa024001.AcceptorTransactionLogReportRequestV05
    ISO20022.Caaa.Document --> ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05
    ISO20022.Caaa.Document --> ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02
    ISO20022.Caaa.Document --> ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02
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

## Entity ISO20022.Caaa.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AccptrAuthstnReq|ISO20022.Caaa001001.AcceptorAuthorisationRequestV14||XmlElement()||
|#|AccptrAuthstnRspn|ISO20022.Caaa002001.AcceptorAuthorisationResponseV14||XmlElement()||
|#|AccptrCmpltnAdvc|ISO20022.Caaa003001.AcceptorCompletionAdviceV14||XmlElement()||
|#|AccptrCmpltnAdvcRspn|ISO20022.Caaa004001.AcceptorCompletionAdviceResponseV13||XmlElement()||
|#|AccptrCxlReq|ISO20022.Caaa005001.AcceptorCancellationRequestV14||XmlElement()||
|#|AccptrCxlRspn|ISO20022.Caaa006001.AcceptorCancellationResponseV13||XmlElement()||
|#|AccptrCxlAdvc|ISO20022.Caaa007001.AcceptorCancellationAdviceV14||XmlElement()||
|#|AccptrCxlAdvcRspn|ISO20022.Caaa008001.AcceptorCancellationAdviceResponseV13||XmlElement()||
|#|AccptrRcncltnReq|ISO20022.Caaa009001.AcceptorReconciliationRequestV13||XmlElement()||
|#|AccptrRcncltnRspn|ISO20022.Caaa010001.AcceptorReconciliationResponseV12||XmlElement()||
|#|AccptrBtchTrf|ISO20022.Caaa011001.AcceptorBatchTransferV14||XmlElement()||
|#|AccptrBtchTrfRspn|ISO20022.Caaa012001.AcceptorBatchTransferResponseV13||XmlElement()||
|#|AccptrDgnstcReq|ISO20022.Caaa013001.AcceptorDiagnosticRequestV13||XmlElement()||
|#|AccptrDgnstcRspn|ISO20022.Caaa014001.AcceptorDiagnosticResponseV12||XmlElement()||
|#|AccptrRjctn|ISO20022.Caaa015001.AcceptorRejectionV06||XmlElement()||
|#|AccptrCcyConvsReq|ISO20022.Caaa016001.AcceptorCurrencyConversionRequestV12||XmlElement()||
|#|AccptrCcyConvsRspn|ISO20022.Caaa017001.AcceptorCurrencyConversionResponseV12||XmlElement()||
|#|AccptrCcyConvsAdvc|ISO20022.Caaa018001.AcceptorCurrencyConversionAdviceV09||XmlElement()||
|#|AccptrCcyConvsAdvcRspn|ISO20022.Caaa019001.AcceptorCurrencyConversionAdviceResponseV08||XmlElement()||
|#|TxAdvc|ISO20022.Caaa020001.TransactionAdviceV06||XmlElement()||
|#|TxAdvcRspn|ISO20022.Caaa021001.TransactionAdviceResponseV06||XmlElement()||
|#|AccptrNonFinReq|ISO20022.Caaa022001.AcceptorNonFinancialRequestV05||XmlElement()||
|#|AccptrNonFinRspn|ISO20022.Caaa023001.AcceptorNonFinancialResponseV05||XmlElement()||
|#|AccptrTxLgRptReq|ISO20022.Caaa024001.AcceptorTransactionLogReportRequestV05||XmlElement()||
|#|AccptrTxLgRptRspn|ISO20022.Caaa025001.AcceptorTransactionLogReportResponseV05||XmlElement()||
|#|AccptrToAcqrrBtchFileXchg|ISO20022.Caaa026001.AcceptorToAcquirerBatchFileExchangeV02||XmlElement()||
|#|AcqrrToAccptrBtchFileXchg|ISO20022.Caaa027001.AcquirerToAcceptorBatchFileExchangeV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(AccptrAuthstnReq),validElement(AccptrAuthstnRspn),validElement(AccptrCmpltnAdvc),validElement(AccptrCmpltnAdvcRspn),validElement(AccptrCxlReq),validElement(AccptrCxlRspn),validElement(AccptrCxlAdvc),validElement(AccptrCxlAdvcRspn),validElement(AccptrRcncltnReq),validElement(AccptrRcncltnRspn),validElement(AccptrBtchTrf),validElement(AccptrBtchTrfRspn),validElement(AccptrDgnstcReq),validElement(AccptrDgnstcRspn),validElement(AccptrRjctn),validElement(AccptrCcyConvsReq),validElement(AccptrCcyConvsRspn),validElement(AccptrCcyConvsAdvc),validElement(AccptrCcyConvsAdvcRspn),validElement(TxAdvc),validElement(TxAdvcRspn),validElement(AccptrNonFinReq),validElement(AccptrNonFinRspn),validElement(AccptrTxLgRptReq),validElement(AccptrTxLgRptRspn),validElement(AccptrToAcqrrBtchFileXchg),validElement(AcqrrToAccptrBtchFileXchg))|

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

