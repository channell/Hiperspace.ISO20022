# fxtr.016.001.06-physical
```mermaid
classDiagram
    class ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr016001.SupplementaryData1~
        # PstTradEvt  : ISO20022.Fxtr016001.PostTradeEvent1
        # RgltryRptg  : ISO20022.Fxtr016001.RegulatoryReporting8
        # TradAmts  : ISO20022.Fxtr016001.AmountsAndValueDate8
        # OptnlGnlInf  : ISO20022.Fxtr016001.GeneralInformation9
        # CtrPtySdSttlmInstrs  : ISO20022.Fxtr016001.SettlementParties120
        # TradgSdSttlmInstrs  : ISO20022.Fxtr016001.SettlementParties120
        # NDFConds  : ISO20022.Fxtr016001.NonDeliverableForwardConditions1
        # AgrdRate  : ISO20022.Fxtr016001.AgreedRate3
        # CtrPtySdId  : ISO20022.Fxtr016001.TradePartyIdentification8
        # TradgSdId  : ISO20022.Fxtr016001.TradePartyIdentification8
        # TradInf  : ISO20022.Fxtr016001.TradeAgreement15
    }
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.SupplementaryData1
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.PostTradeEvent1
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.RegulatoryReporting8
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.AmountsAndValueDate8
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.GeneralInformation9
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.SettlementParties120
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.SettlementParties120
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.NonDeliverableForwardConditions1
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.AgreedRate3
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.TradePartyIdentification8
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.TradePartyIdentification8
    ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06 *-- ISO20022.Fxtr016001.TradeAgreement15
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr016001.ForeignExchangeTradeInstructionCancellationV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr016001.SupplementaryData1>||XmlElement()||
|#|PstTradEvt|ISO20022.Fxtr016001.PostTradeEvent1||XmlElement()||
|#|RgltryRptg|ISO20022.Fxtr016001.RegulatoryReporting8||XmlElement()||
|#|TradAmts|ISO20022.Fxtr016001.AmountsAndValueDate8||XmlElement()||
|#|OptnlGnlInf|ISO20022.Fxtr016001.GeneralInformation9||XmlElement()||
|#|CtrPtySdSttlmInstrs|ISO20022.Fxtr016001.SettlementParties120||XmlElement()||
|#|TradgSdSttlmInstrs|ISO20022.Fxtr016001.SettlementParties120||XmlElement()||
|#|NDFConds|ISO20022.Fxtr016001.NonDeliverableForwardConditions1||XmlElement()||
|#|AgrdRate|ISO20022.Fxtr016001.AgreedRate3||XmlElement()||
|#|CtrPtySdId|ISO20022.Fxtr016001.TradePartyIdentification8||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr016001.TradePartyIdentification8||XmlElement()||
|#|TradInf|ISO20022.Fxtr016001.TradeAgreement15||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PstTradEvt),validElement(RgltryRptg),validElement(TradAmts),validElement(OptnlGnlInf),validElement(CtrPtySdSttlmInstrs),validElement(TradgSdSttlmInstrs),validElement(NDFConds),validElement(AgrdRate),validElement(CtrPtySdId),validElement(TradgSdId),validElement(TradInf))|

