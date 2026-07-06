# seev
```mermaid
classDiagram
    class Hiperspace.Edge {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Seev.Document {
        # MtgNtfctn  : ISO20022.Seev001001.MeetingNotificationV12
        # MtgCxl  : ISO20022.Seev002001.MeetingCancellationV10
        # MtgEntitlmntNtfctn  : ISO20022.Seev003001.MeetingEntitlementNotificationV10
        # MtgInstr  : ISO20022.Seev004001.MeetingInstructionV10
        # MtgInstrCxlReq  : ISO20022.Seev005001.MeetingInstructionCancellationRequestV10
        # MtgInstrSts  : ISO20022.Seev006001.MeetingInstructionStatusV11
        # MtgVoteExctnConf  : ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11
        # MtgRsltDssmntn  : ISO20022.Seev008001.MeetingResultDisseminationV10
        # AgtCANtfctnAdvc  : ISO20022.Seev009001.AgentCANotificationAdviceV02
        # AgtCANtfctnCxlReq  : ISO20022.Seev010001.AgentCANotificationCancellationRequestV01
        # AgtCANtfctnStsAdvc  : ISO20022.Seev011001.AgentCANotificationStatusAdviceV03
        # AgtCAElctnAdvc  : ISO20022.Seev012001.AgentCAElectionAdviceV01
        # AgtCAElctnAmdmntReq  : ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01
        # AgtCAElctnCxlReq  : ISO20022.Seev014001.AgentCAElectionCancellationRequestV01
        # AgtCAElctnStsAdvc  : ISO20022.Seev015001.AgentCAElectionStatusAdviceV01
        # AgtCADstrbtnBrkdwnAdvc  : ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01
        # AgtCAGblDstrbtnAuthstnReq  : ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01
        # AgtCAGblDstrbtnStsAdvc  : ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01
        # AgtCAMvmntInstr  : ISO20022.Seev019001.AgentCAMovementInstructionV01
        # AgtCAMvmntCxlReq  : ISO20022.Seev020001.AgentCAMovementCancellationRequestV01
        # AgtCAMvmntConf  : ISO20022.Seev021001.AgentCAMovementConfirmationV01
        # AgtCAMvmntStsAdvc  : ISO20022.Seev022001.AgentCAMovementStatusAdviceV01
        # AgtCAInfAdvc  : ISO20022.Seev023001.AgentCAInformationAdviceV01
        # AgtCAInfStsAdvc  : ISO20022.Seev024001.AgentCAInformationStatusAdviceV01
        # AgtCAStgInstrReq  : ISO20022.Seev025001.AgentCAStandingInstructionRequestV01
        # AgtCAStgInstrCxlReq  : ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01
        # AgtCAStgInstrStsAdvc  : ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01
        # AgtCADeactvtnInstr  : ISO20022.Seev028001.AgentCADeactivationInstructionV01
        # AgtCADeactvtnCxlReq  : ISO20022.Seev029001.AgentCADeactivationCancellationRequestV01
        # AgtCADeactvtnStsAdvc  : ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01
        # CorpActnNtfctn  : ISO20022.Seev031002.CorporateActionNotification002V15
        # CorpActnEvtPrcgStsAdvc  : ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09
        # CorpActnInstr  : ISO20022.Seev033002.CorporateActionInstruction002V13
        # CorpActnInstrStsAdvc  : ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15
        # CorpActnMvmntPrlimryAdvc  : ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16
        # CorpActnMvmntConf  : ISO20022.Seev036002.CorporateActionMovementConfirmation002V16
        # CorpActnMvmntRvslAdvc  : ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16
        # CorpActnNrrtv  : ISO20022.Seev038002.CorporateActionNarrative002V09
        # CorpActnCxlAdvc  : ISO20022.Seev039002.CorporateActionCancellationAdvice002V13
        # CorpActnInstrCxlReq  : ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13
        # CorpActnInstrCxlReqStsAdvc  : ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14
        # CorpActnInstrStmtRpt  : ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13
        # CorpActnMvmntPrlimryAdvcCxlAdvc  : ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13
        # ShrhldrsIdDsclsrReq  : ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04
        # ShrhldrsIdDsclsrReqCxlAdvc  : ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01
        # ShrhldrsIdDsclsrRspn  : ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03
        # ShrhldrIdDsclsrRspnCxlAdvc  : ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01
        # ShrhldrIdDsclsrRspnStsAdvc  : ISO20022.Seev049001.ShareholderIdentificationDisclosureResponseStatusAdviceV01
        # MktClmCre  : ISO20022.Seev050001.MarketClaimCreationV03
        # MktClmCxlReq  : ISO20022.Seev051001.MarketClaimCancellationRequestV02
        # MktClmStsAdvc  : ISO20022.Seev052001.MarketClaimStatusAdviceV03
        # MktClmCxlReqStsAdvc  : ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03
    }
    ISO20022.Seev.Document --> ISO20022.Seev001001.MeetingNotificationV12
    ISO20022.Seev.Document --> ISO20022.Seev002001.MeetingCancellationV10
    ISO20022.Seev.Document --> ISO20022.Seev003001.MeetingEntitlementNotificationV10
    ISO20022.Seev.Document --> ISO20022.Seev004001.MeetingInstructionV10
    ISO20022.Seev.Document --> ISO20022.Seev005001.MeetingInstructionCancellationRequestV10
    ISO20022.Seev.Document --> ISO20022.Seev006001.MeetingInstructionStatusV11
    ISO20022.Seev.Document --> ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11
    ISO20022.Seev.Document --> ISO20022.Seev008001.MeetingResultDisseminationV10
    ISO20022.Seev.Document --> ISO20022.Seev009001.AgentCANotificationAdviceV02
    ISO20022.Seev.Document --> ISO20022.Seev010001.AgentCANotificationCancellationRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev011001.AgentCANotificationStatusAdviceV03
    ISO20022.Seev.Document --> ISO20022.Seev012001.AgentCAElectionAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev014001.AgentCAElectionCancellationRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev015001.AgentCAElectionStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev019001.AgentCAMovementInstructionV01
    ISO20022.Seev.Document --> ISO20022.Seev020001.AgentCAMovementCancellationRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev021001.AgentCAMovementConfirmationV01
    ISO20022.Seev.Document --> ISO20022.Seev022001.AgentCAMovementStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev023001.AgentCAInformationAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev024001.AgentCAInformationStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev025001.AgentCAStandingInstructionRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev028001.AgentCADeactivationInstructionV01
    ISO20022.Seev.Document --> ISO20022.Seev029001.AgentCADeactivationCancellationRequestV01
    ISO20022.Seev.Document --> ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev031002.CorporateActionNotification002V15
    ISO20022.Seev.Document --> ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09
    ISO20022.Seev.Document --> ISO20022.Seev033002.CorporateActionInstruction002V13
    ISO20022.Seev.Document --> ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15
    ISO20022.Seev.Document --> ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16
    ISO20022.Seev.Document --> ISO20022.Seev036002.CorporateActionMovementConfirmation002V16
    ISO20022.Seev.Document --> ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16
    ISO20022.Seev.Document --> ISO20022.Seev038002.CorporateActionNarrative002V09
    ISO20022.Seev.Document --> ISO20022.Seev039002.CorporateActionCancellationAdvice002V13
    ISO20022.Seev.Document --> ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13
    ISO20022.Seev.Document --> ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14
    ISO20022.Seev.Document --> ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13
    ISO20022.Seev.Document --> ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13
    ISO20022.Seev.Document --> ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04
    ISO20022.Seev.Document --> ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03
    ISO20022.Seev.Document --> ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev049001.ShareholderIdentificationDisclosureResponseStatusAdviceV01
    ISO20022.Seev.Document --> ISO20022.Seev050001.MarketClaimCreationV03
    ISO20022.Seev.Document --> ISO20022.Seev051001.MarketClaimCancellationRequestV02
    ISO20022.Seev.Document --> ISO20022.Seev052001.MarketClaimStatusAdviceV03
    ISO20022.Seev.Document --> ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03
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

## Entity ISO20022.Seev.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MtgNtfctn|ISO20022.Seev001001.MeetingNotificationV12||XmlElement()||
|#|MtgCxl|ISO20022.Seev002001.MeetingCancellationV10||XmlElement()||
|#|MtgEntitlmntNtfctn|ISO20022.Seev003001.MeetingEntitlementNotificationV10||XmlElement()||
|#|MtgInstr|ISO20022.Seev004001.MeetingInstructionV10||XmlElement()||
|#|MtgInstrCxlReq|ISO20022.Seev005001.MeetingInstructionCancellationRequestV10||XmlElement()||
|#|MtgInstrSts|ISO20022.Seev006001.MeetingInstructionStatusV11||XmlElement()||
|#|MtgVoteExctnConf|ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11||XmlElement()||
|#|MtgRsltDssmntn|ISO20022.Seev008001.MeetingResultDisseminationV10||XmlElement()||
|#|AgtCANtfctnAdvc|ISO20022.Seev009001.AgentCANotificationAdviceV02||XmlElement()||
|#|AgtCANtfctnCxlReq|ISO20022.Seev010001.AgentCANotificationCancellationRequestV01||XmlElement()||
|#|AgtCANtfctnStsAdvc|ISO20022.Seev011001.AgentCANotificationStatusAdviceV03||XmlElement()||
|#|AgtCAElctnAdvc|ISO20022.Seev012001.AgentCAElectionAdviceV01||XmlElement()||
|#|AgtCAElctnAmdmntReq|ISO20022.Seev013001.AgentCAElectionAmendmentRequestV01||XmlElement()||
|#|AgtCAElctnCxlReq|ISO20022.Seev014001.AgentCAElectionCancellationRequestV01||XmlElement()||
|#|AgtCAElctnStsAdvc|ISO20022.Seev015001.AgentCAElectionStatusAdviceV01||XmlElement()||
|#|AgtCADstrbtnBrkdwnAdvc|ISO20022.Seev016001.AgentCADistributionBreakdownAdviceV01||XmlElement()||
|#|AgtCAGblDstrbtnAuthstnReq|ISO20022.Seev017001.AgentCAGlobalDistributionAuthorisationRequestV01||XmlElement()||
|#|AgtCAGblDstrbtnStsAdvc|ISO20022.Seev018001.AgentCAGlobalDistributionStatusAdviceV01||XmlElement()||
|#|AgtCAMvmntInstr|ISO20022.Seev019001.AgentCAMovementInstructionV01||XmlElement()||
|#|AgtCAMvmntCxlReq|ISO20022.Seev020001.AgentCAMovementCancellationRequestV01||XmlElement()||
|#|AgtCAMvmntConf|ISO20022.Seev021001.AgentCAMovementConfirmationV01||XmlElement()||
|#|AgtCAMvmntStsAdvc|ISO20022.Seev022001.AgentCAMovementStatusAdviceV01||XmlElement()||
|#|AgtCAInfAdvc|ISO20022.Seev023001.AgentCAInformationAdviceV01||XmlElement()||
|#|AgtCAInfStsAdvc|ISO20022.Seev024001.AgentCAInformationStatusAdviceV01||XmlElement()||
|#|AgtCAStgInstrReq|ISO20022.Seev025001.AgentCAStandingInstructionRequestV01||XmlElement()||
|#|AgtCAStgInstrCxlReq|ISO20022.Seev026001.AgentCAStandingInstructionCancellationRequestV01||XmlElement()||
|#|AgtCAStgInstrStsAdvc|ISO20022.Seev027001.AgentCAStandingInstructionStatusAdviceV01||XmlElement()||
|#|AgtCADeactvtnInstr|ISO20022.Seev028001.AgentCADeactivationInstructionV01||XmlElement()||
|#|AgtCADeactvtnCxlReq|ISO20022.Seev029001.AgentCADeactivationCancellationRequestV01||XmlElement()||
|#|AgtCADeactvtnStsAdvc|ISO20022.Seev030001.AgentCADeactivationStatusAdviceV01||XmlElement()||
|#|CorpActnNtfctn|ISO20022.Seev031002.CorporateActionNotification002V15||XmlElement()||
|#|CorpActnEvtPrcgStsAdvc|ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev033002.CorporateActionInstruction002V13||XmlElement()||
|#|CorpActnInstrStsAdvc|ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15||XmlElement()||
|#|CorpActnMvmntPrlimryAdvc|ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16||XmlElement()||
|#|CorpActnMvmntConf|ISO20022.Seev036002.CorporateActionMovementConfirmation002V16||XmlElement()||
|#|CorpActnMvmntRvslAdvc|ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16||XmlElement()||
|#|CorpActnNrrtv|ISO20022.Seev038002.CorporateActionNarrative002V09||XmlElement()||
|#|CorpActnCxlAdvc|ISO20022.Seev039002.CorporateActionCancellationAdvice002V13||XmlElement()||
|#|CorpActnInstrCxlReq|ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13||XmlElement()||
|#|CorpActnInstrCxlReqStsAdvc|ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14||XmlElement()||
|#|CorpActnInstrStmtRpt|ISO20022.Seev042002.CorporateActionInstructionStatementReport002V13||XmlElement()||
|#|CorpActnMvmntPrlimryAdvcCxlAdvc|ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13||XmlElement()||
|#|ShrhldrsIdDsclsrReq|ISO20022.Seev045001.ShareholdersIdentificationDisclosureRequestV04||XmlElement()||
|#|ShrhldrsIdDsclsrReqCxlAdvc|ISO20022.Seev046001.ShareholdersIdentificationDisclosureRequestCancellationAdviceV01||XmlElement()||
|#|ShrhldrsIdDsclsrRspn|ISO20022.Seev047001.ShareholdersIdentificationDisclosureResponseV03||XmlElement()||
|#|ShrhldrIdDsclsrRspnCxlAdvc|ISO20022.Seev048001.ShareholderIdentificationDisclosureResponseCancellationAdviceV01||XmlElement()||
|#|ShrhldrIdDsclsrRspnStsAdvc|ISO20022.Seev049001.ShareholderIdentificationDisclosureResponseStatusAdviceV01||XmlElement()||
|#|MktClmCre|ISO20022.Seev050001.MarketClaimCreationV03||XmlElement()||
|#|MktClmCxlReq|ISO20022.Seev051001.MarketClaimCancellationRequestV02||XmlElement()||
|#|MktClmStsAdvc|ISO20022.Seev052001.MarketClaimStatusAdviceV03||XmlElement()||
|#|MktClmCxlReqStsAdvc|ISO20022.Seev053001.MarketClaimCancellationRequestStatusAdviceV03||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MtgNtfctn),validElement(MtgCxl),validElement(MtgEntitlmntNtfctn),validElement(MtgInstr),validElement(MtgInstrCxlReq),validElement(MtgInstrSts),validElement(MtgVoteExctnConf),validElement(MtgRsltDssmntn),validElement(AgtCANtfctnAdvc),validElement(AgtCANtfctnCxlReq),validElement(AgtCANtfctnStsAdvc),validElement(AgtCAElctnAdvc),validElement(AgtCAElctnAmdmntReq),validElement(AgtCAElctnCxlReq),validElement(AgtCAElctnStsAdvc),validElement(AgtCADstrbtnBrkdwnAdvc),validElement(AgtCAGblDstrbtnAuthstnReq),validElement(AgtCAGblDstrbtnStsAdvc),validElement(AgtCAMvmntInstr),validElement(AgtCAMvmntCxlReq),validElement(AgtCAMvmntConf),validElement(AgtCAMvmntStsAdvc),validElement(AgtCAInfAdvc),validElement(AgtCAInfStsAdvc),validElement(AgtCAStgInstrReq),validElement(AgtCAStgInstrCxlReq),validElement(AgtCAStgInstrStsAdvc),validElement(AgtCADeactvtnInstr),validElement(AgtCADeactvtnCxlReq),validElement(AgtCADeactvtnStsAdvc),validElement(CorpActnNtfctn),validElement(CorpActnEvtPrcgStsAdvc),validElement(CorpActnInstr),validElement(CorpActnInstrStsAdvc),validElement(CorpActnMvmntPrlimryAdvc),validElement(CorpActnMvmntConf),validElement(CorpActnMvmntRvslAdvc),validElement(CorpActnNrrtv),validElement(CorpActnCxlAdvc),validElement(CorpActnInstrCxlReq),validElement(CorpActnInstrCxlReqStsAdvc),validElement(CorpActnInstrStmtRpt),validElement(CorpActnMvmntPrlimryAdvcCxlAdvc),validElement(ShrhldrsIdDsclsrReq),validElement(ShrhldrsIdDsclsrReqCxlAdvc),validElement(ShrhldrsIdDsclsrRspn),validElement(ShrhldrIdDsclsrRspnCxlAdvc),validElement(ShrhldrIdDsclsrRspnStsAdvc),validElement(MktClmCre),validElement(MktClmCxlReq),validElement(MktClmStsAdvc),validElement(MktClmCxlReqStsAdvc))|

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

