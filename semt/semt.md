# semt
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Semt.Document {
        # SctiesMsgRjctn  : ISO20022.Semt001001.SecuritiesMessageRejectionV04
        # SctiesBalCtdyRpt  : ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11
        # SctiesBalAcctgRpt  : ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11
        # CtdyStmtOfHldgsCxlV02  : ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02
        # AcctgStmtOfHldgsCxlV02  : ISO20022.Semt005001.AccountingStatementOfHoldingsCancellationV02
        # StmtOfInvstmtFndTxs  : ISO20022.Semt006001.StatementOfInvestmentFundTransactionsV03
        # StmtOfInvstmtFndTxsCxl  : ISO20022.Semt007001.StatementOfInvestmentFundTransactionsCancellationV03
        # IntraPosMvmntInstr  : ISO20022.Semt013002.IntraPositionMovementInstruction002V06
        # IntraPosMvmntStsAdvc  : ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07
        # IntraPosMvmntConf  : ISO20022.Semt015002.IntraPositionMovementConfirmation002V09
        # IntraPosMvmntPstngRpt  : ISO20022.Semt016002.IntraPositionMovementPostingReport002V09
        # SctiesTxPstngRpt  : ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12
        # SctiesTxPdgRpt  : ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13
        # SctiesSttlmTxAllgmtRpt  : ISO20022.Semt019002.SecuritiesSettlementTransactionAllegementReport002V10
        # SctiesMsgCxlAdvc  : ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07
        # SctiesStmtQry  : ISO20022.Semt021002.SecuritiesStatementQuery002V08
        # SctiesSttlmTxAudtTrlRpt  : ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05
        # SctiesEndOfPrcRpt  : ISO20022.Semt023001.SecuritiesEndOfProcessReportV02
        # TtlPrtflValtnRpt  : ISO20022.Semt024001.TotalPortfolioValuationReportV01
        # SctiesBalTrnsprncyRpt  : ISO20022.Semt041001.SecuritiesBalanceTransparencyReportV02
        # SctiesBalTrnsprncyRptStsAdvc  : ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01
    }
    ISO20022.Semt.Document --> ISO20022.Semt001001.SecuritiesMessageRejectionV04
    ISO20022.Semt.Document --> ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11
    ISO20022.Semt.Document --> ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11
    ISO20022.Semt.Document --> ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02
    ISO20022.Semt.Document --> ISO20022.Semt005001.AccountingStatementOfHoldingsCancellationV02
    ISO20022.Semt.Document --> ISO20022.Semt006001.StatementOfInvestmentFundTransactionsV03
    ISO20022.Semt.Document --> ISO20022.Semt007001.StatementOfInvestmentFundTransactionsCancellationV03
    ISO20022.Semt.Document --> ISO20022.Semt013002.IntraPositionMovementInstruction002V06
    ISO20022.Semt.Document --> ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07
    ISO20022.Semt.Document --> ISO20022.Semt015002.IntraPositionMovementConfirmation002V09
    ISO20022.Semt.Document --> ISO20022.Semt016002.IntraPositionMovementPostingReport002V09
    ISO20022.Semt.Document --> ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12
    ISO20022.Semt.Document --> ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13
    ISO20022.Semt.Document --> ISO20022.Semt019002.SecuritiesSettlementTransactionAllegementReport002V10
    ISO20022.Semt.Document --> ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07
    ISO20022.Semt.Document --> ISO20022.Semt021002.SecuritiesStatementQuery002V08
    ISO20022.Semt.Document --> ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05
    ISO20022.Semt.Document --> ISO20022.Semt023001.SecuritiesEndOfProcessReportV02
    ISO20022.Semt.Document --> ISO20022.Semt024001.TotalPortfolioValuationReportV01
    ISO20022.Semt.Document --> ISO20022.Semt041001.SecuritiesBalanceTransparencyReportV02
    ISO20022.Semt.Document --> ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01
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

## Entity ISO20022.Semt.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctiesMsgRjctn|ISO20022.Semt001001.SecuritiesMessageRejectionV04||XmlElement()||
|#|SctiesBalCtdyRpt|ISO20022.Semt002002.SecuritiesBalanceCustodyReport002V11||XmlElement()||
|#|SctiesBalAcctgRpt|ISO20022.Semt003002.SecuritiesBalanceAccountingReport002V11||XmlElement()||
|#|CtdyStmtOfHldgsCxlV02|ISO20022.Semt004001.CustodyStatementOfHoldingsCancellationV02||XmlElement()||
|#|AcctgStmtOfHldgsCxlV02|ISO20022.Semt005001.AccountingStatementOfHoldingsCancellationV02||XmlElement()||
|#|StmtOfInvstmtFndTxs|ISO20022.Semt006001.StatementOfInvestmentFundTransactionsV03||XmlElement()||
|#|StmtOfInvstmtFndTxsCxl|ISO20022.Semt007001.StatementOfInvestmentFundTransactionsCancellationV03||XmlElement()||
|#|IntraPosMvmntInstr|ISO20022.Semt013002.IntraPositionMovementInstruction002V06||XmlElement()||
|#|IntraPosMvmntStsAdvc|ISO20022.Semt014002.IntraPositionMovementStatusAdvice002V07||XmlElement()||
|#|IntraPosMvmntConf|ISO20022.Semt015002.IntraPositionMovementConfirmation002V09||XmlElement()||
|#|IntraPosMvmntPstngRpt|ISO20022.Semt016002.IntraPositionMovementPostingReport002V09||XmlElement()||
|#|SctiesTxPstngRpt|ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12||XmlElement()||
|#|SctiesTxPdgRpt|ISO20022.Semt018002.SecuritiesTransactionPendingReport002V13||XmlElement()||
|#|SctiesSttlmTxAllgmtRpt|ISO20022.Semt019002.SecuritiesSettlementTransactionAllegementReport002V10||XmlElement()||
|#|SctiesMsgCxlAdvc|ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07||XmlElement()||
|#|SctiesStmtQry|ISO20022.Semt021002.SecuritiesStatementQuery002V08||XmlElement()||
|#|SctiesSttlmTxAudtTrlRpt|ISO20022.Semt022002.SecuritiesSettlementTransactionAuditTrailReport002V05||XmlElement()||
|#|SctiesEndOfPrcRpt|ISO20022.Semt023001.SecuritiesEndOfProcessReportV02||XmlElement()||
|#|TtlPrtflValtnRpt|ISO20022.Semt024001.TotalPortfolioValuationReportV01||XmlElement()||
|#|SctiesBalTrnsprncyRpt|ISO20022.Semt041001.SecuritiesBalanceTransparencyReportV02||XmlElement()||
|#|SctiesBalTrnsprncyRptStsAdvc|ISO20022.Semt042001.SecuritiesBalanceTransparencyReportStatusAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesMsgRjctn),validElement(SctiesBalCtdyRpt),validElement(SctiesBalAcctgRpt),validElement(CtdyStmtOfHldgsCxlV02),validElement(AcctgStmtOfHldgsCxlV02),validElement(StmtOfInvstmtFndTxs),validElement(StmtOfInvstmtFndTxsCxl),validElement(IntraPosMvmntInstr),validElement(IntraPosMvmntStsAdvc),validElement(IntraPosMvmntConf),validElement(IntraPosMvmntPstngRpt),validElement(SctiesTxPstngRpt),validElement(SctiesTxPdgRpt),validElement(SctiesSttlmTxAllgmtRpt),validElement(SctiesMsgCxlAdvc),validElement(SctiesStmtQry),validElement(SctiesSttlmTxAudtTrlRpt),validElement(SctiesEndOfPrcRpt),validElement(TtlPrtflValtnRpt),validElement(SctiesBalTrnsprncyRpt),validElement(SctiesBalTrnsprncyRptStsAdvc))|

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

