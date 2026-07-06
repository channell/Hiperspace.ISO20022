# sese
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Sese.Document {
        # TrfOutInstr  : ISO20022.Sese001001.TransferOutInstructionV09
        # TrfOutCxlReq  : ISO20022.Sese002001.TransferOutCancellationRequestV09
        # TrfOutConf  : ISO20022.Sese003001.TransferOutConfirmationV09
        # RvslOfTrfOutConf  : ISO20022.Sese004001.ReversalOfTransferOutConfirmationV09
        # TrfInInstr  : ISO20022.Sese005001.TransferInInstructionV09
        # TrfInCxlReq  : ISO20022.Sese006001.TransferInCancellationRequestV09
        # TrfInConf  : ISO20022.Sese007001.TransferInConfirmationV09
        # RvslOfTrfInConf  : ISO20022.Sese008001.ReversalOfTransferInConfirmationV09
        # ReqForTrfStsRpt  : ISO20022.Sese009001.RequestForTransferStatusReportV08
        # TrfCxlStsRpt  : ISO20022.Sese010001.TransferCancellationStatusReportV07
        # TrfInstrStsRpt  : ISO20022.Sese011001.TransferInstructionStatusReportV09
        # PrtflTrfInstr  : ISO20022.Sese012001.PortfolioTransferInstructionV11
        # PrtflTrfConf  : ISO20022.Sese013001.PortfolioTransferConfirmationV11
        # PrtflTrfCxlReq  : ISO20022.Sese014001.PortfolioTransferCancellationRequestV09
        # AcctHldgInf  : ISO20022.Sese018001.AccountHoldingInformationV09
        # AcctHldgInfReq  : ISO20022.Sese019001.AccountHoldingInformationRequestV08
        # SctiesTxCxlReq  : ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07
        # SctiesTxStsQry  : ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06
        # SctiesStsOrStmtQryStsAdvc  : ISO20022.Sese022002.SecuritiesStatusOrStatementQueryStatusAdvice002V06
        # SctiesSttlmTxInstr  : ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11
        # SctiesSttlmTxStsAdvc  : ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12
        # SctiesSttlmTxConf  : ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11
        # SctiesSttlmTxRvslAdvc  : ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10
        # SctiesTxCxlReqStsAdvc  : ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07
        # SctiesSttlmTxAllgmtNtfctn  : ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10
        # SctiesSttlmAllgmtRmvlAdvc  : ISO20022.Sese029002.SecuritiesSettlementAllegementRemovalAdvice002V06
        # SctiesSttlmCondsModReq  : ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09
        # SctiesSttlmCondModStsAdvc  : ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09
        # SctiesSttlmTxGnrtnNtfctn  : ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11
        # SctiesFincgInstr  : ISO20022.Sese033002.SecuritiesFinancingInstruction002V11
        # SctiesFincgStsAdvc  : ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09
        # SctiesFincgConf  : ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11
        # SctiesFincgModInstr  : ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08
        # PrtflTrfNtfctn  : ISO20022.Sese037002.PortfolioTransferNotification002V07
        # SctiesSttlmTxModReq  : ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09
        # SctiesSttlmTxModReqStsAdvc  : ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06
        # SctiesSttlmTxCtrPtyRspn  : ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04
        # BuyInRgltryAdvc  : ISO20022.Sese041001.BuyInRegulatoryAdviceV02
        # BuyInRgltryAdvcRspn  : ISO20022.Sese042001.BuyInRegulatoryAdviceResponseV02
        # PrtflTrfCmpltn  : ISO20022.Sese043001.PortfolioTransferCompletionV01
    }
    ISO20022.Sese.Document --> ISO20022.Sese001001.TransferOutInstructionV09
    ISO20022.Sese.Document --> ISO20022.Sese002001.TransferOutCancellationRequestV09
    ISO20022.Sese.Document --> ISO20022.Sese003001.TransferOutConfirmationV09
    ISO20022.Sese.Document --> ISO20022.Sese004001.ReversalOfTransferOutConfirmationV09
    ISO20022.Sese.Document --> ISO20022.Sese005001.TransferInInstructionV09
    ISO20022.Sese.Document --> ISO20022.Sese006001.TransferInCancellationRequestV09
    ISO20022.Sese.Document --> ISO20022.Sese007001.TransferInConfirmationV09
    ISO20022.Sese.Document --> ISO20022.Sese008001.ReversalOfTransferInConfirmationV09
    ISO20022.Sese.Document --> ISO20022.Sese009001.RequestForTransferStatusReportV08
    ISO20022.Sese.Document --> ISO20022.Sese010001.TransferCancellationStatusReportV07
    ISO20022.Sese.Document --> ISO20022.Sese011001.TransferInstructionStatusReportV09
    ISO20022.Sese.Document --> ISO20022.Sese012001.PortfolioTransferInstructionV11
    ISO20022.Sese.Document --> ISO20022.Sese013001.PortfolioTransferConfirmationV11
    ISO20022.Sese.Document --> ISO20022.Sese014001.PortfolioTransferCancellationRequestV09
    ISO20022.Sese.Document --> ISO20022.Sese018001.AccountHoldingInformationV09
    ISO20022.Sese.Document --> ISO20022.Sese019001.AccountHoldingInformationRequestV08
    ISO20022.Sese.Document --> ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07
    ISO20022.Sese.Document --> ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06
    ISO20022.Sese.Document --> ISO20022.Sese022002.SecuritiesStatusOrStatementQueryStatusAdvice002V06
    ISO20022.Sese.Document --> ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11
    ISO20022.Sese.Document --> ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12
    ISO20022.Sese.Document --> ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11
    ISO20022.Sese.Document --> ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10
    ISO20022.Sese.Document --> ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07
    ISO20022.Sese.Document --> ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10
    ISO20022.Sese.Document --> ISO20022.Sese029002.SecuritiesSettlementAllegementRemovalAdvice002V06
    ISO20022.Sese.Document --> ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09
    ISO20022.Sese.Document --> ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09
    ISO20022.Sese.Document --> ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11
    ISO20022.Sese.Document --> ISO20022.Sese033002.SecuritiesFinancingInstruction002V11
    ISO20022.Sese.Document --> ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09
    ISO20022.Sese.Document --> ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11
    ISO20022.Sese.Document --> ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08
    ISO20022.Sese.Document --> ISO20022.Sese037002.PortfolioTransferNotification002V07
    ISO20022.Sese.Document --> ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09
    ISO20022.Sese.Document --> ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06
    ISO20022.Sese.Document --> ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04
    ISO20022.Sese.Document --> ISO20022.Sese041001.BuyInRegulatoryAdviceV02
    ISO20022.Sese.Document --> ISO20022.Sese042001.BuyInRegulatoryAdviceResponseV02
    ISO20022.Sese.Document --> ISO20022.Sese043001.PortfolioTransferCompletionV01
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

## Entity ISO20022.Sese.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|TrfOutInstr|ISO20022.Sese001001.TransferOutInstructionV09||XmlElement()||
|#|TrfOutCxlReq|ISO20022.Sese002001.TransferOutCancellationRequestV09||XmlElement()||
|#|TrfOutConf|ISO20022.Sese003001.TransferOutConfirmationV09||XmlElement()||
|#|RvslOfTrfOutConf|ISO20022.Sese004001.ReversalOfTransferOutConfirmationV09||XmlElement()||
|#|TrfInInstr|ISO20022.Sese005001.TransferInInstructionV09||XmlElement()||
|#|TrfInCxlReq|ISO20022.Sese006001.TransferInCancellationRequestV09||XmlElement()||
|#|TrfInConf|ISO20022.Sese007001.TransferInConfirmationV09||XmlElement()||
|#|RvslOfTrfInConf|ISO20022.Sese008001.ReversalOfTransferInConfirmationV09||XmlElement()||
|#|ReqForTrfStsRpt|ISO20022.Sese009001.RequestForTransferStatusReportV08||XmlElement()||
|#|TrfCxlStsRpt|ISO20022.Sese010001.TransferCancellationStatusReportV07||XmlElement()||
|#|TrfInstrStsRpt|ISO20022.Sese011001.TransferInstructionStatusReportV09||XmlElement()||
|#|PrtflTrfInstr|ISO20022.Sese012001.PortfolioTransferInstructionV11||XmlElement()||
|#|PrtflTrfConf|ISO20022.Sese013001.PortfolioTransferConfirmationV11||XmlElement()||
|#|PrtflTrfCxlReq|ISO20022.Sese014001.PortfolioTransferCancellationRequestV09||XmlElement()||
|#|AcctHldgInf|ISO20022.Sese018001.AccountHoldingInformationV09||XmlElement()||
|#|AcctHldgInfReq|ISO20022.Sese019001.AccountHoldingInformationRequestV08||XmlElement()||
|#|SctiesTxCxlReq|ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07||XmlElement()||
|#|SctiesTxStsQry|ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06||XmlElement()||
|#|SctiesStsOrStmtQryStsAdvc|ISO20022.Sese022002.SecuritiesStatusOrStatementQueryStatusAdvice002V06||XmlElement()||
|#|SctiesSttlmTxInstr|ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11||XmlElement()||
|#|SctiesSttlmTxStsAdvc|ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12||XmlElement()||
|#|SctiesSttlmTxConf|ISO20022.Sese025002.SecuritiesSettlementTransactionConfirmation002V11||XmlElement()||
|#|SctiesSttlmTxRvslAdvc|ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10||XmlElement()||
|#|SctiesTxCxlReqStsAdvc|ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07||XmlElement()||
|#|SctiesSttlmTxAllgmtNtfctn|ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10||XmlElement()||
|#|SctiesSttlmAllgmtRmvlAdvc|ISO20022.Sese029002.SecuritiesSettlementAllegementRemovalAdvice002V06||XmlElement()||
|#|SctiesSttlmCondsModReq|ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09||XmlElement()||
|#|SctiesSttlmCondModStsAdvc|ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09||XmlElement()||
|#|SctiesSttlmTxGnrtnNtfctn|ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11||XmlElement()||
|#|SctiesFincgInstr|ISO20022.Sese033002.SecuritiesFinancingInstruction002V11||XmlElement()||
|#|SctiesFincgStsAdvc|ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09||XmlElement()||
|#|SctiesFincgConf|ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11||XmlElement()||
|#|SctiesFincgModInstr|ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08||XmlElement()||
|#|PrtflTrfNtfctn|ISO20022.Sese037002.PortfolioTransferNotification002V07||XmlElement()||
|#|SctiesSttlmTxModReq|ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09||XmlElement()||
|#|SctiesSttlmTxModReqStsAdvc|ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06||XmlElement()||
|#|SctiesSttlmTxCtrPtyRspn|ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04||XmlElement()||
|#|BuyInRgltryAdvc|ISO20022.Sese041001.BuyInRegulatoryAdviceV02||XmlElement()||
|#|BuyInRgltryAdvcRspn|ISO20022.Sese042001.BuyInRegulatoryAdviceResponseV02||XmlElement()||
|#|PrtflTrfCmpltn|ISO20022.Sese043001.PortfolioTransferCompletionV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrfOutInstr),validElement(TrfOutCxlReq),validElement(TrfOutConf),validElement(RvslOfTrfOutConf),validElement(TrfInInstr),validElement(TrfInCxlReq),validElement(TrfInConf),validElement(RvslOfTrfInConf),validElement(ReqForTrfStsRpt),validElement(TrfCxlStsRpt),validElement(TrfInstrStsRpt),validElement(PrtflTrfInstr),validElement(PrtflTrfConf),validElement(PrtflTrfCxlReq),validElement(AcctHldgInf),validElement(AcctHldgInfReq),validElement(SctiesTxCxlReq),validElement(SctiesTxStsQry),validElement(SctiesStsOrStmtQryStsAdvc),validElement(SctiesSttlmTxInstr),validElement(SctiesSttlmTxStsAdvc),validElement(SctiesSttlmTxConf),validElement(SctiesSttlmTxRvslAdvc),validElement(SctiesTxCxlReqStsAdvc),validElement(SctiesSttlmTxAllgmtNtfctn),validElement(SctiesSttlmAllgmtRmvlAdvc),validElement(SctiesSttlmCondsModReq),validElement(SctiesSttlmCondModStsAdvc),validElement(SctiesSttlmTxGnrtnNtfctn),validElement(SctiesFincgInstr),validElement(SctiesFincgStsAdvc),validElement(SctiesFincgConf),validElement(SctiesFincgModInstr),validElement(PrtflTrfNtfctn),validElement(SctiesSttlmTxModReq),validElement(SctiesSttlmTxModReqStsAdvc),validElement(SctiesSttlmTxCtrPtyRspn),validElement(BuyInRgltryAdvc),validElement(BuyInRgltryAdvcRspn),validElement(PrtflTrfCmpltn))|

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

