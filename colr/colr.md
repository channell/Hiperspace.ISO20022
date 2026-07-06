# colr
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Colr.Document {
        # CollValQry  : ISO20022.Colr001001.CollateralValueQueryV02
        # CollValRpt  : ISO20022.Colr002001.CollateralValueReportV02
        # MrgnCallReq  : ISO20022.Colr003001.MarginCallRequestV05
        # MrgnCallRspn  : ISO20022.Colr004001.MarginCallResponseV05
        # CollMgmtCxlReq  : ISO20022.Colr005001.CollateralManagementCancellationRequestV06
        # CollMgmtCxlSts  : ISO20022.Colr006001.CollateralManagementCancellationStatusV05
        # CollPrpsl  : ISO20022.Colr007001.CollateralProposalV06
        # CollPrpslRspn  : ISO20022.Colr008001.CollateralProposalResponseV06
        # MrgnCallDsptNtfctn  : ISO20022.Colr009001.MarginCallDisputeNotificationV05
        # CollSbstitnReq  : ISO20022.Colr010001.CollateralSubstitutionRequestV05
        # CollSbstitnRspn  : ISO20022.Colr011001.CollateralSubstitutionResponseV05
        # CollSbstitnConf  : ISO20022.Colr012001.CollateralSubstitutionConfirmationV05
        # IntrstPmtReq  : ISO20022.Colr013001.InterestPaymentRequestV05
        # IntrstPmtRspn  : ISO20022.Colr014001.InterestPaymentResponseV05
        # IntrstPmtStmt  : ISO20022.Colr015001.InterestPaymentStatementV05
        # CollAndXpsrRpt  : ISO20022.Colr016001.CollateralAndExposureReportV05
        # TrptyCollTxInstr  : ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01
        # TrptyCollTxInstrPrcgStsAdvc  : ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01
        # TrptyCollAllgmtNtfctn  : ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01
        # TrptyCollAndXpsrRpt  : ISO20022.Colr022001.TripartyCollateralAndExposureReportV01
        # TrptyCollStsAdvc  : ISO20022.Colr023001.TripartyCollateralStatusAdviceV01
        # TrptyCollAllgmtNtfctnCxlAdvc  : ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01
    }
    ISO20022.Colr.Document --> ISO20022.Colr001001.CollateralValueQueryV02
    ISO20022.Colr.Document --> ISO20022.Colr002001.CollateralValueReportV02
    ISO20022.Colr.Document --> ISO20022.Colr003001.MarginCallRequestV05
    ISO20022.Colr.Document --> ISO20022.Colr004001.MarginCallResponseV05
    ISO20022.Colr.Document --> ISO20022.Colr005001.CollateralManagementCancellationRequestV06
    ISO20022.Colr.Document --> ISO20022.Colr006001.CollateralManagementCancellationStatusV05
    ISO20022.Colr.Document --> ISO20022.Colr007001.CollateralProposalV06
    ISO20022.Colr.Document --> ISO20022.Colr008001.CollateralProposalResponseV06
    ISO20022.Colr.Document --> ISO20022.Colr009001.MarginCallDisputeNotificationV05
    ISO20022.Colr.Document --> ISO20022.Colr010001.CollateralSubstitutionRequestV05
    ISO20022.Colr.Document --> ISO20022.Colr011001.CollateralSubstitutionResponseV05
    ISO20022.Colr.Document --> ISO20022.Colr012001.CollateralSubstitutionConfirmationV05
    ISO20022.Colr.Document --> ISO20022.Colr013001.InterestPaymentRequestV05
    ISO20022.Colr.Document --> ISO20022.Colr014001.InterestPaymentResponseV05
    ISO20022.Colr.Document --> ISO20022.Colr015001.InterestPaymentStatementV05
    ISO20022.Colr.Document --> ISO20022.Colr016001.CollateralAndExposureReportV05
    ISO20022.Colr.Document --> ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01
    ISO20022.Colr.Document --> ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01
    ISO20022.Colr.Document --> ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01
    ISO20022.Colr.Document --> ISO20022.Colr022001.TripartyCollateralAndExposureReportV01
    ISO20022.Colr.Document --> ISO20022.Colr023001.TripartyCollateralStatusAdviceV01
    ISO20022.Colr.Document --> ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01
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

## Entity ISO20022.Colr.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|CollValQry|ISO20022.Colr001001.CollateralValueQueryV02||XmlElement()||
|#|CollValRpt|ISO20022.Colr002001.CollateralValueReportV02||XmlElement()||
|#|MrgnCallReq|ISO20022.Colr003001.MarginCallRequestV05||XmlElement()||
|#|MrgnCallRspn|ISO20022.Colr004001.MarginCallResponseV05||XmlElement()||
|#|CollMgmtCxlReq|ISO20022.Colr005001.CollateralManagementCancellationRequestV06||XmlElement()||
|#|CollMgmtCxlSts|ISO20022.Colr006001.CollateralManagementCancellationStatusV05||XmlElement()||
|#|CollPrpsl|ISO20022.Colr007001.CollateralProposalV06||XmlElement()||
|#|CollPrpslRspn|ISO20022.Colr008001.CollateralProposalResponseV06||XmlElement()||
|#|MrgnCallDsptNtfctn|ISO20022.Colr009001.MarginCallDisputeNotificationV05||XmlElement()||
|#|CollSbstitnReq|ISO20022.Colr010001.CollateralSubstitutionRequestV05||XmlElement()||
|#|CollSbstitnRspn|ISO20022.Colr011001.CollateralSubstitutionResponseV05||XmlElement()||
|#|CollSbstitnConf|ISO20022.Colr012001.CollateralSubstitutionConfirmationV05||XmlElement()||
|#|IntrstPmtReq|ISO20022.Colr013001.InterestPaymentRequestV05||XmlElement()||
|#|IntrstPmtRspn|ISO20022.Colr014001.InterestPaymentResponseV05||XmlElement()||
|#|IntrstPmtStmt|ISO20022.Colr015001.InterestPaymentStatementV05||XmlElement()||
|#|CollAndXpsrRpt|ISO20022.Colr016001.CollateralAndExposureReportV05||XmlElement()||
|#|TrptyCollTxInstr|ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01||XmlElement()||
|#|TrptyCollTxInstrPrcgStsAdvc|ISO20022.Colr020001.TripartyCollateralTransactionInstructionProcessingStatusAdviceV01||XmlElement()||
|#|TrptyCollAllgmtNtfctn|ISO20022.Colr021001.TripartyCollateralAllegementNotificationV01||XmlElement()||
|#|TrptyCollAndXpsrRpt|ISO20022.Colr022001.TripartyCollateralAndExposureReportV01||XmlElement()||
|#|TrptyCollStsAdvc|ISO20022.Colr023001.TripartyCollateralStatusAdviceV01||XmlElement()||
|#|TrptyCollAllgmtNtfctnCxlAdvc|ISO20022.Colr024001.TripartyCollateralAllegementNotificationCancellationAdviceV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(CollValQry),validElement(CollValRpt),validElement(MrgnCallReq),validElement(MrgnCallRspn),validElement(CollMgmtCxlReq),validElement(CollMgmtCxlSts),validElement(CollPrpsl),validElement(CollPrpslRspn),validElement(MrgnCallDsptNtfctn),validElement(CollSbstitnReq),validElement(CollSbstitnRspn),validElement(CollSbstitnConf),validElement(IntrstPmtReq),validElement(IntrstPmtRspn),validElement(IntrstPmtStmt),validElement(CollAndXpsrRpt),validElement(TrptyCollTxInstr),validElement(TrptyCollTxInstrPrcgStsAdvc),validElement(TrptyCollAllgmtNtfctn),validElement(TrptyCollAndXpsrRpt),validElement(TrptyCollStsAdvc),validElement(TrptyCollAllgmtNtfctnCxlAdvc))|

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

