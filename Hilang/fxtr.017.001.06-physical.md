# fxtr.017.001.06-physical
```mermaid
classDiagram
    class ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr017001.SupplementaryData1~
        # PstTradEvt  : ISO20022.Fxtr017001.PostTradeEvent1
        # RgltryRptg  : ISO20022.Fxtr017001.RegulatoryReporting8
        # SpltTradInf  : global::System.Collections.Generic.List~ISO20022.Fxtr017001.SplitTradeDetails5~
        # GnlInf  : ISO20022.Fxtr017001.GeneralInformation9
        # CtrPtySdSttlmInstrs  : ISO20022.Fxtr017001.SettlementParties120
        # TradgSdSttlmInstrs  : ISO20022.Fxtr017001.SettlementParties120
        # NDFConds  : ISO20022.Fxtr017001.NonDeliverableForwardConditions2
        # AgrdRate  : ISO20022.Fxtr017001.AgreedRate3
        # TradAmts  : ISO20022.Fxtr017001.AmountsAndValueDate8
        # CtrPtySdId  : ISO20022.Fxtr017001.TradePartyIdentification8
        # TradgSdId  : ISO20022.Fxtr017001.TradePartyIdentification8
        # TradInf  : ISO20022.Fxtr017001.TradeAgreement12
        # StsDtls  : ISO20022.Fxtr017001.TradeData14
    }
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.SupplementaryData1
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.PostTradeEvent1
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.RegulatoryReporting8
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.SplitTradeDetails5
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.GeneralInformation9
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.SettlementParties120
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.SettlementParties120
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.NonDeliverableForwardConditions2
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.AgreedRate3
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.AmountsAndValueDate8
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.TradePartyIdentification8
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.TradePartyIdentification8
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.TradeAgreement12
    ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06 *-- ISO20022.Fxtr017001.TradeData14
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr017001.ForeignExchangeTradeStatusAndDetailsNotificationV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr017001.SupplementaryData1>||XmlElement()||
|#|PstTradEvt|ISO20022.Fxtr017001.PostTradeEvent1||XmlElement()||
|#|RgltryRptg|ISO20022.Fxtr017001.RegulatoryReporting8||XmlElement()||
|#|SpltTradInf|global::System.Collections.Generic.List<ISO20022.Fxtr017001.SplitTradeDetails5>||XmlElement()||
|#|GnlInf|ISO20022.Fxtr017001.GeneralInformation9||XmlElement()||
|#|CtrPtySdSttlmInstrs|ISO20022.Fxtr017001.SettlementParties120||XmlElement()||
|#|TradgSdSttlmInstrs|ISO20022.Fxtr017001.SettlementParties120||XmlElement()||
|#|NDFConds|ISO20022.Fxtr017001.NonDeliverableForwardConditions2||XmlElement()||
|#|AgrdRate|ISO20022.Fxtr017001.AgreedRate3||XmlElement()||
|#|TradAmts|ISO20022.Fxtr017001.AmountsAndValueDate8||XmlElement()||
|#|CtrPtySdId|ISO20022.Fxtr017001.TradePartyIdentification8||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr017001.TradePartyIdentification8||XmlElement()||
|#|TradInf|ISO20022.Fxtr017001.TradeAgreement12||XmlElement()||
|#|StsDtls|ISO20022.Fxtr017001.TradeData14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PstTradEvt),validElement(RgltryRptg),validList("""SpltTradInf""",SpltTradInf),validElement(SpltTradInf),validElement(GnlInf),validElement(CtrPtySdSttlmInstrs),validElement(TradgSdSttlmInstrs),validElement(NDFConds),validElement(AgrdRate),validElement(TradAmts),validElement(CtrPtySdId),validElement(TradgSdId),validElement(TradInf),validElement(StsDtls))|

