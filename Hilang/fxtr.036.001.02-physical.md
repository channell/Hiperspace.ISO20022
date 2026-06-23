# fxtr.036.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr036001.SupplementaryData1~
        # UndrlygPdctTp  : String
        # TradId  : String
        # CtrPtyRoleId  : ISO20022.Fxtr036001.TradePartyIdentification9
        # TradgSdId  : ISO20022.Fxtr036001.TradePartyIdentification9
        # CxlReqId  : ISO20022.Fxtr036001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr036001.Header23
    }
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.SupplementaryData1
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.TradePartyIdentification9
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.TradePartyIdentification9
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.MessageIdentification1
    ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02 *-- ISO20022.Fxtr036001.Header23
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr036001.ForeignExchangeTradeConfirmationRequestCancellationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr036001.SupplementaryData1>||XmlElement()||
|#|UndrlygPdctTp|String||XmlElement()||
|#|TradId|String||XmlElement()||
|#|CtrPtyRoleId|ISO20022.Fxtr036001.TradePartyIdentification9||XmlElement()||
|#|TradgSdId|ISO20022.Fxtr036001.TradePartyIdentification9||XmlElement()||
|#|CxlReqId|ISO20022.Fxtr036001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr036001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(CtrPtyRoleId),validElement(TradgSdId),validElement(CxlReqId),validElement(Hdr))|

