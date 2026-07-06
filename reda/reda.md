# reda
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Reda.Document {
        # PricRpt  : ISO20022.Reda001001.PriceReportV04
        # PricRptCxl  : ISO20022.Reda002001.PriceReportCancellationV04
        # FndRefDataRpt  : ISO20022.Reda004001.FundReferenceDataReportV07
        # InvstmtFndRptReq  : ISO20022.Reda005001.InvestmentFundReportRequestV03
        # SctyCreReq  : ISO20022.Reda006001.SecurityCreationRequestV01
        # SctyMntncReq  : ISO20022.Reda007001.SecurityMaintenanceRequestV01
        # SctyCreStsAdvc  : ISO20022.Reda008001.SecurityCreationStatusAdviceV01
        # SctyActvtyAdvc  : ISO20022.Reda009001.SecurityActivityAdviceV01
        # SctyQry  : ISO20022.Reda010001.SecurityQueryV01
        # SctyRpt  : ISO20022.Reda012001.SecurityReportV01
        # SctyDeltnReq  : ISO20022.Reda013001.SecurityDeletionRequestV01
        # PtyCreReq  : ISO20022.Reda014001.PartyCreationRequestV02
        # PtyQry  : ISO20022.Reda015001.PartyQueryV01
        # PtyStsAdvc  : ISO20022.Reda016001.PartyStatusAdviceV01
        # PtyRpt  : ISO20022.Reda017001.PartyReportV02
        # SctiesAcctCreReq  : ISO20022.Reda018001.SecuritiesAccountCreationRequestV01
        # SctiesAcctQry  : ISO20022.Reda019001.SecuritiesAccountQueryV01
        # SctiesAcctStsAdvc  : ISO20022.Reda020001.SecuritiesAccountStatusAdviceV01
        # SctiesAcctRpt  : ISO20022.Reda021001.SecuritiesAccountReportV01
        # PtyModReq  : ISO20022.Reda022001.PartyModificationRequestV02
        # SctiesAcctModReq  : ISO20022.Reda023001.SecuritiesAccountModificationRequestV01
        # CollValCreReq  : ISO20022.Reda024001.CollateralValueCreationRequestV01
        # ElgblSctiesCreReq  : ISO20022.Reda025001.EligibleSecuritiesCreationRequestV01
        # ElgblCntrptCSDCreReq  : ISO20022.Reda026001.EligibleCounterpartCSDCreationRequestV01
        # ClsLkCreReq  : ISO20022.Reda027001.CloseLinkCreationRequestV01
        # CollDataStsAdvc  : ISO20022.Reda028001.CollateralDataStatusAdviceV01
        # SctyMntncStsAdvc  : ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01
        # SctyDeltnStsAdvc  : ISO20022.Reda030001.SecurityDeletionStatusAdviceV01
        # PtyDeltnReq  : ISO20022.Reda031001.PartyDeletionRequestV01
        # SctiesAcctDeltnReq  : ISO20022.Reda032001.SecuritiesAccountDeletionRequestV01
        # SctiesAudtTrlQry  : ISO20022.Reda033001.SecuritiesAuditTrailQueryV01
        # SctiesAudtTrlRpt  : ISO20022.Reda034001.SecuritiesAuditTrailReportV01
        # SctiesAcctActvtyAdvc  : ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01
        # SctiesAcctAudtTrlQry  : ISO20022.Reda036001.SecuritiesAccountAuditTrailQueryV01
        # SctiesAcctAudtTrlRpt  : ISO20022.Reda037001.SecuritiesAccountAuditTrailReportV01
        # PtyActvtyAdvc  : ISO20022.Reda041001.PartyActivityAdviceV02
        # PtyAudtTrlQry  : ISO20022.Reda042001.PartyAuditTrailQueryV01
        # PtyAudtTrlRpt  : ISO20022.Reda043001.PartyAuditTrailReportV02
        # ElgblCntrptCSDStsAdvc  : ISO20022.Reda044001.EligibleCounterpartCSDStatusAdviceV01
        # SctyCSDLkCreReq  : ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01
        # SctyCSDLkMntncReq  : ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01
        # SctyCSDLkStsAdvc  : ISO20022.Reda047001.SecurityCSDLinkStatusAdviceV01
        # AcctLkCreReq  : ISO20022.Reda049001.AccountLinkCreationRequestV01
        # AcctLkMntncReq  : ISO20022.Reda050001.AccountLinkMaintenanceRequestV01
        # AcctLkStsAdvc  : ISO20022.Reda051001.AccountLinkStatusAdviceV01
        # StgSttlmInstr  : ISO20022.Reda056001.StandingSettlementInstructionV01
        # StgSttlmInstrDeltn  : ISO20022.Reda057001.StandingSettlementInstructionDeletionV01
        # StgSttlmInstrStsAdvc  : ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01
        # StgSttlmInstrCxl  : ISO20022.Reda059001.StandingSettlementInstructionCancellationV01
        # NetgCutOffRefDataUpdReq  : ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02
        # NetgCutOffRefDataRpt  : ISO20022.Reda061001.NettingCutOffReferenceDataReportV02
        # CalQry  : ISO20022.Reda064001.CalendarQueryV02
        # CalRpt  : ISO20022.Reda065001.CalendarReportV02
        # ReqToPayCdtrEnrlmntReq  : ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02
        # ReqToPayCdtrEnrlmntAmdmntReq  : ISO20022.Reda067001.RequestToPayCreditorEnrolmentAmendmentRequestV02
        # ReqToPayCdtrEnrlmntCxlReq  : ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02
        # ReqToPayCdtrEnrlmntStsRpt  : ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02
        # ReqToPayDbtrActvtnReq  : ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02
        # ReqToPayDbtrActvtnAmdmntReq  : ISO20022.Reda071001.RequestToPayDebtorActivationAmendmentRequestV02
        # ReqToPayDbtrActvtnCxlReq  : ISO20022.Reda072001.RequestToPayDebtorActivationCancellationRequestV02
        # ReqToPayDbtrActvtnStsRpt  : ISO20022.Reda073001.RequestToPayDebtorActivationStatusReportV02
        # TrptyCollUnltrlRmvlReq  : ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01
        # ElgblSctiesDeltnReq  : ISO20022.Reda075001.EligibleSecuritiesDeletionRequestV01
        # ClsLkDeltnReq  : ISO20022.Reda077001.CloseLinkDeletionRequestV01
    }
    ISO20022.Reda.Document --> ISO20022.Reda001001.PriceReportV04
    ISO20022.Reda.Document --> ISO20022.Reda002001.PriceReportCancellationV04
    ISO20022.Reda.Document --> ISO20022.Reda004001.FundReferenceDataReportV07
    ISO20022.Reda.Document --> ISO20022.Reda005001.InvestmentFundReportRequestV03
    ISO20022.Reda.Document --> ISO20022.Reda006001.SecurityCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda007001.SecurityMaintenanceRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda008001.SecurityCreationStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda009001.SecurityActivityAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda010001.SecurityQueryV01
    ISO20022.Reda.Document --> ISO20022.Reda012001.SecurityReportV01
    ISO20022.Reda.Document --> ISO20022.Reda013001.SecurityDeletionRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda014001.PartyCreationRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda015001.PartyQueryV01
    ISO20022.Reda.Document --> ISO20022.Reda016001.PartyStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda017001.PartyReportV02
    ISO20022.Reda.Document --> ISO20022.Reda018001.SecuritiesAccountCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda019001.SecuritiesAccountQueryV01
    ISO20022.Reda.Document --> ISO20022.Reda020001.SecuritiesAccountStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda021001.SecuritiesAccountReportV01
    ISO20022.Reda.Document --> ISO20022.Reda022001.PartyModificationRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda023001.SecuritiesAccountModificationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda024001.CollateralValueCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda025001.EligibleSecuritiesCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda026001.EligibleCounterpartCSDCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda027001.CloseLinkCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda028001.CollateralDataStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda030001.SecurityDeletionStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda031001.PartyDeletionRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda032001.SecuritiesAccountDeletionRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda033001.SecuritiesAuditTrailQueryV01
    ISO20022.Reda.Document --> ISO20022.Reda034001.SecuritiesAuditTrailReportV01
    ISO20022.Reda.Document --> ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda036001.SecuritiesAccountAuditTrailQueryV01
    ISO20022.Reda.Document --> ISO20022.Reda037001.SecuritiesAccountAuditTrailReportV01
    ISO20022.Reda.Document --> ISO20022.Reda041001.PartyActivityAdviceV02
    ISO20022.Reda.Document --> ISO20022.Reda042001.PartyAuditTrailQueryV01
    ISO20022.Reda.Document --> ISO20022.Reda043001.PartyAuditTrailReportV02
    ISO20022.Reda.Document --> ISO20022.Reda044001.EligibleCounterpartCSDStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda047001.SecurityCSDLinkStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda049001.AccountLinkCreationRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda050001.AccountLinkMaintenanceRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda051001.AccountLinkStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda056001.StandingSettlementInstructionV01
    ISO20022.Reda.Document --> ISO20022.Reda057001.StandingSettlementInstructionDeletionV01
    ISO20022.Reda.Document --> ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01
    ISO20022.Reda.Document --> ISO20022.Reda059001.StandingSettlementInstructionCancellationV01
    ISO20022.Reda.Document --> ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda061001.NettingCutOffReferenceDataReportV02
    ISO20022.Reda.Document --> ISO20022.Reda064001.CalendarQueryV02
    ISO20022.Reda.Document --> ISO20022.Reda065001.CalendarReportV02
    ISO20022.Reda.Document --> ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda067001.RequestToPayCreditorEnrolmentAmendmentRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02
    ISO20022.Reda.Document --> ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda071001.RequestToPayDebtorActivationAmendmentRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda072001.RequestToPayDebtorActivationCancellationRequestV02
    ISO20022.Reda.Document --> ISO20022.Reda073001.RequestToPayDebtorActivationStatusReportV02
    ISO20022.Reda.Document --> ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda075001.EligibleSecuritiesDeletionRequestV01
    ISO20022.Reda.Document --> ISO20022.Reda077001.CloseLinkDeletionRequestV01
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

## Entity ISO20022.Reda.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PricRpt|ISO20022.Reda001001.PriceReportV04||XmlElement()||
|#|PricRptCxl|ISO20022.Reda002001.PriceReportCancellationV04||XmlElement()||
|#|FndRefDataRpt|ISO20022.Reda004001.FundReferenceDataReportV07||XmlElement()||
|#|InvstmtFndRptReq|ISO20022.Reda005001.InvestmentFundReportRequestV03||XmlElement()||
|#|SctyCreReq|ISO20022.Reda006001.SecurityCreationRequestV01||XmlElement()||
|#|SctyMntncReq|ISO20022.Reda007001.SecurityMaintenanceRequestV01||XmlElement()||
|#|SctyCreStsAdvc|ISO20022.Reda008001.SecurityCreationStatusAdviceV01||XmlElement()||
|#|SctyActvtyAdvc|ISO20022.Reda009001.SecurityActivityAdviceV01||XmlElement()||
|#|SctyQry|ISO20022.Reda010001.SecurityQueryV01||XmlElement()||
|#|SctyRpt|ISO20022.Reda012001.SecurityReportV01||XmlElement()||
|#|SctyDeltnReq|ISO20022.Reda013001.SecurityDeletionRequestV01||XmlElement()||
|#|PtyCreReq|ISO20022.Reda014001.PartyCreationRequestV02||XmlElement()||
|#|PtyQry|ISO20022.Reda015001.PartyQueryV01||XmlElement()||
|#|PtyStsAdvc|ISO20022.Reda016001.PartyStatusAdviceV01||XmlElement()||
|#|PtyRpt|ISO20022.Reda017001.PartyReportV02||XmlElement()||
|#|SctiesAcctCreReq|ISO20022.Reda018001.SecuritiesAccountCreationRequestV01||XmlElement()||
|#|SctiesAcctQry|ISO20022.Reda019001.SecuritiesAccountQueryV01||XmlElement()||
|#|SctiesAcctStsAdvc|ISO20022.Reda020001.SecuritiesAccountStatusAdviceV01||XmlElement()||
|#|SctiesAcctRpt|ISO20022.Reda021001.SecuritiesAccountReportV01||XmlElement()||
|#|PtyModReq|ISO20022.Reda022001.PartyModificationRequestV02||XmlElement()||
|#|SctiesAcctModReq|ISO20022.Reda023001.SecuritiesAccountModificationRequestV01||XmlElement()||
|#|CollValCreReq|ISO20022.Reda024001.CollateralValueCreationRequestV01||XmlElement()||
|#|ElgblSctiesCreReq|ISO20022.Reda025001.EligibleSecuritiesCreationRequestV01||XmlElement()||
|#|ElgblCntrptCSDCreReq|ISO20022.Reda026001.EligibleCounterpartCSDCreationRequestV01||XmlElement()||
|#|ClsLkCreReq|ISO20022.Reda027001.CloseLinkCreationRequestV01||XmlElement()||
|#|CollDataStsAdvc|ISO20022.Reda028001.CollateralDataStatusAdviceV01||XmlElement()||
|#|SctyMntncStsAdvc|ISO20022.Reda029001.SecurityMaintenanceStatusAdviceV01||XmlElement()||
|#|SctyDeltnStsAdvc|ISO20022.Reda030001.SecurityDeletionStatusAdviceV01||XmlElement()||
|#|PtyDeltnReq|ISO20022.Reda031001.PartyDeletionRequestV01||XmlElement()||
|#|SctiesAcctDeltnReq|ISO20022.Reda032001.SecuritiesAccountDeletionRequestV01||XmlElement()||
|#|SctiesAudtTrlQry|ISO20022.Reda033001.SecuritiesAuditTrailQueryV01||XmlElement()||
|#|SctiesAudtTrlRpt|ISO20022.Reda034001.SecuritiesAuditTrailReportV01||XmlElement()||
|#|SctiesAcctActvtyAdvc|ISO20022.Reda035001.SecuritiesAccountActivityAdviceV01||XmlElement()||
|#|SctiesAcctAudtTrlQry|ISO20022.Reda036001.SecuritiesAccountAuditTrailQueryV01||XmlElement()||
|#|SctiesAcctAudtTrlRpt|ISO20022.Reda037001.SecuritiesAccountAuditTrailReportV01||XmlElement()||
|#|PtyActvtyAdvc|ISO20022.Reda041001.PartyActivityAdviceV02||XmlElement()||
|#|PtyAudtTrlQry|ISO20022.Reda042001.PartyAuditTrailQueryV01||XmlElement()||
|#|PtyAudtTrlRpt|ISO20022.Reda043001.PartyAuditTrailReportV02||XmlElement()||
|#|ElgblCntrptCSDStsAdvc|ISO20022.Reda044001.EligibleCounterpartCSDStatusAdviceV01||XmlElement()||
|#|SctyCSDLkCreReq|ISO20022.Reda045001.SecurityCSDLinkCreationRequestV01||XmlElement()||
|#|SctyCSDLkMntncReq|ISO20022.Reda046001.SecurityCSDLinkMaintenanceRequestV01||XmlElement()||
|#|SctyCSDLkStsAdvc|ISO20022.Reda047001.SecurityCSDLinkStatusAdviceV01||XmlElement()||
|#|AcctLkCreReq|ISO20022.Reda049001.AccountLinkCreationRequestV01||XmlElement()||
|#|AcctLkMntncReq|ISO20022.Reda050001.AccountLinkMaintenanceRequestV01||XmlElement()||
|#|AcctLkStsAdvc|ISO20022.Reda051001.AccountLinkStatusAdviceV01||XmlElement()||
|#|StgSttlmInstr|ISO20022.Reda056001.StandingSettlementInstructionV01||XmlElement()||
|#|StgSttlmInstrDeltn|ISO20022.Reda057001.StandingSettlementInstructionDeletionV01||XmlElement()||
|#|StgSttlmInstrStsAdvc|ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01||XmlElement()||
|#|StgSttlmInstrCxl|ISO20022.Reda059001.StandingSettlementInstructionCancellationV01||XmlElement()||
|#|NetgCutOffRefDataUpdReq|ISO20022.Reda060001.NettingCutOffReferenceDataUpdateRequestV02||XmlElement()||
|#|NetgCutOffRefDataRpt|ISO20022.Reda061001.NettingCutOffReferenceDataReportV02||XmlElement()||
|#|CalQry|ISO20022.Reda064001.CalendarQueryV02||XmlElement()||
|#|CalRpt|ISO20022.Reda065001.CalendarReportV02||XmlElement()||
|#|ReqToPayCdtrEnrlmntReq|ISO20022.Reda066001.RequestToPayCreditorEnrolmentRequestV02||XmlElement()||
|#|ReqToPayCdtrEnrlmntAmdmntReq|ISO20022.Reda067001.RequestToPayCreditorEnrolmentAmendmentRequestV02||XmlElement()||
|#|ReqToPayCdtrEnrlmntCxlReq|ISO20022.Reda068001.RequestToPayCreditorEnrolmentCancellationRequestV02||XmlElement()||
|#|ReqToPayCdtrEnrlmntStsRpt|ISO20022.Reda069001.RequestToPayCreditorEnrolmentStatusReportV02||XmlElement()||
|#|ReqToPayDbtrActvtnReq|ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02||XmlElement()||
|#|ReqToPayDbtrActvtnAmdmntReq|ISO20022.Reda071001.RequestToPayDebtorActivationAmendmentRequestV02||XmlElement()||
|#|ReqToPayDbtrActvtnCxlReq|ISO20022.Reda072001.RequestToPayDebtorActivationCancellationRequestV02||XmlElement()||
|#|ReqToPayDbtrActvtnStsRpt|ISO20022.Reda073001.RequestToPayDebtorActivationStatusReportV02||XmlElement()||
|#|TrptyCollUnltrlRmvlReq|ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01||XmlElement()||
|#|ElgblSctiesDeltnReq|ISO20022.Reda075001.EligibleSecuritiesDeletionRequestV01||XmlElement()||
|#|ClsLkDeltnReq|ISO20022.Reda077001.CloseLinkDeletionRequestV01||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PricRpt),validElement(PricRptCxl),validElement(FndRefDataRpt),validElement(InvstmtFndRptReq),validElement(SctyCreReq),validElement(SctyMntncReq),validElement(SctyCreStsAdvc),validElement(SctyActvtyAdvc),validElement(SctyQry),validElement(SctyRpt),validElement(SctyDeltnReq),validElement(PtyCreReq),validElement(PtyQry),validElement(PtyStsAdvc),validElement(PtyRpt),validElement(SctiesAcctCreReq),validElement(SctiesAcctQry),validElement(SctiesAcctStsAdvc),validElement(SctiesAcctRpt),validElement(PtyModReq),validElement(SctiesAcctModReq),validElement(CollValCreReq),validElement(ElgblSctiesCreReq),validElement(ElgblCntrptCSDCreReq),validElement(ClsLkCreReq),validElement(CollDataStsAdvc),validElement(SctyMntncStsAdvc),validElement(SctyDeltnStsAdvc),validElement(PtyDeltnReq),validElement(SctiesAcctDeltnReq),validElement(SctiesAudtTrlQry),validElement(SctiesAudtTrlRpt),validElement(SctiesAcctActvtyAdvc),validElement(SctiesAcctAudtTrlQry),validElement(SctiesAcctAudtTrlRpt),validElement(PtyActvtyAdvc),validElement(PtyAudtTrlQry),validElement(PtyAudtTrlRpt),validElement(ElgblCntrptCSDStsAdvc),validElement(SctyCSDLkCreReq),validElement(SctyCSDLkMntncReq),validElement(SctyCSDLkStsAdvc),validElement(AcctLkCreReq),validElement(AcctLkMntncReq),validElement(AcctLkStsAdvc),validElement(StgSttlmInstr),validElement(StgSttlmInstrDeltn),validElement(StgSttlmInstrStsAdvc),validElement(StgSttlmInstrCxl),validElement(NetgCutOffRefDataUpdReq),validElement(NetgCutOffRefDataRpt),validElement(CalQry),validElement(CalRpt),validElement(ReqToPayCdtrEnrlmntReq),validElement(ReqToPayCdtrEnrlmntAmdmntReq),validElement(ReqToPayCdtrEnrlmntCxlReq),validElement(ReqToPayCdtrEnrlmntStsRpt),validElement(ReqToPayDbtrActvtnReq),validElement(ReqToPayDbtrActvtnAmdmntReq),validElement(ReqToPayDbtrActvtnCxlReq),validElement(ReqToPayDbtrActvtnStsRpt),validElement(TrptyCollUnltrlRmvlReq),validElement(ElgblSctiesDeltnReq),validElement(ClsLkDeltnReq))|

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

