# fxtr.038.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr038001.SupplementaryData1~
        # AddtlInf  : ISO20022.Fxtr038001.AdditionalInformation5
        # MktId  : ISO20022.Fxtr038001.MarketIdentification88
        # ConfSts  : String
        # AffirmSts  : String
        # TradgMd  : String
        # TradId  : String
        # TradDt  : DateTime
        # ReqId  : ISO20022.Fxtr038001.MessageIdentification1
        # AdvcAckId  : ISO20022.Fxtr038001.MessageIdentification1
    }
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.SupplementaryData1
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.AdditionalInformation5
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.MarketIdentification88
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.MessageIdentification1
    ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02 *-- ISO20022.Fxtr038001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr038001.ForeignExchangeTradeConfirmationStatusAdviceAcknowledgementV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr038001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Fxtr038001.AdditionalInformation5||XmlElement()||
|#|MktId|ISO20022.Fxtr038001.MarketIdentification88||XmlElement()||
|#|ConfSts|String||XmlElement()||
|#|AffirmSts|String||XmlElement()||
|#|TradgMd|String||XmlElement()||
|#|TradId|String||XmlElement()||
|#|TradDt|DateTime||XmlElement()||
|#|ReqId|ISO20022.Fxtr038001.MessageIdentification1||XmlElement()||
|#|AdvcAckId|ISO20022.Fxtr038001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(MktId),validElement(ReqId),validElement(AdvcAckId))|

