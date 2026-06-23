# fxtr.034.001.02-physical
```mermaid
classDiagram
    class ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr034001.SupplementaryData1~
        # QryTradSts  : String
        # QryStartNb  : String
        # QryPrd  : ISO20022.Fxtr034001.Period12
        # ConfTp  : String
        # TradDtl  : ISO20022.Fxtr034001.Trade9
        # ReqId  : ISO20022.Fxtr034001.MessageIdentification1
        # Hdr  : ISO20022.Fxtr034001.Header23
    }
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.SupplementaryData1
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.Period12
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.Trade9
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.MessageIdentification1
    ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02 *-- ISO20022.Fxtr034001.Header23
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr034001.ForeignExchangeTradeConfirmationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr034001.SupplementaryData1>||XmlElement()||
|#|QryTradSts|String||XmlElement()||
|#|QryStartNb|String||XmlElement()||
|#|QryPrd|ISO20022.Fxtr034001.Period12||XmlElement()||
|#|ConfTp|String||XmlElement()||
|#|TradDtl|ISO20022.Fxtr034001.Trade9||XmlElement()||
|#|ReqId|ISO20022.Fxtr034001.MessageIdentification1||XmlElement()||
|#|Hdr|ISO20022.Fxtr034001.Header23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validPattern("""QryStartNb""",QryStartNb,"""[0-9]{1,35)"""),validElement(QryPrd),validElement(TradDtl),validElement(ReqId),validElement(Hdr))|

