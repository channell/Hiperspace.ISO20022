# fxtr.037.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr037001.SupplementaryData1~
        # Ref  : ISO20022.Fxtr037001.AdditionalReferences2
        # ConfInf  : ISO20022.Fxtr037001.Confirmation1
        # TradDtl  : ISO20022.Fxtr037001.Trade8
        # CtrPtySdId  : ISO20022.Fxtr037001.TradePartyIdentification10
        # TradgSdId  : ISO20022.Fxtr037001.TradePartyIdentification9
        # AdvcId  : ISO20022.Fxtr037001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr037001.Header23
    }
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.SupplementaryData1
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.AdditionalReferences2
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.Confirmation1
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.Trade8
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.TradePartyIdentification10
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.TradePartyIdentification9
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.MessageIdentification1
    ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02 *-- ISO20022.Fxtr037001.Header23
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr037001.ForeignExchangeTradeConfirmationStatusAdviceV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr037001.SupplementaryData1>||XmlElement()||
|#|Ref|ISO20022.Fxtr037001.AdditionalReferences2||XmlElement()||
|#|ConfInf|ISO20022.Fxtr037001.Confirmation1||XmlElement()||
|#|TradDtl|ISO20022.Fxtr037001.Trade8||XmlElement()||
|#|CtrPtySdId|ISO20022.Fxtr037001.TradePartyIdentification10||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr037001.TradePartyIdentification9||XmlElement()||
|#|AdvcId|ISO20022.Fxtr037001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr037001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(Ref),validElement(ConfInf),validElement(TradDtl),validElement(CtrPtySdId),validElement(TradgSdId),validElement(AdvcId),validElement(Hdr))|

