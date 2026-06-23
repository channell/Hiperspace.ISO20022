# sese.014.001.09-physical
```mermaid
classDiagram
    class ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 {
        # MktPrctcVrsn  : ISO20022.Sese014001.MarketPracticeVersion1
        # TrfRefs  : ISO20022.Sese014001.TransferReference14
        # MstrRef  : String
        # RltdRef  : ISO20022.Sese014001.AdditionalReference10
        # PrvsRef  : ISO20022.Sese014001.AdditionalReference10
        # PoolRef  : ISO20022.Sese014001.AdditionalReference11
        # MsgRef  : ISO20022.Sese014001.MessageIdentification1
    }
    ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 *-- ISO20022.Sese014001.MarketPracticeVersion1
    ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 *-- ISO20022.Sese014001.TransferReference14
    ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 *-- ISO20022.Sese014001.AdditionalReference10
    ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 *-- ISO20022.Sese014001.AdditionalReference10
    ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 *-- ISO20022.Sese014001.AdditionalReference11
    ISO20022.Sese014001.PortfolioTransferCancellationRequestV09 *-- ISO20022.Sese014001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese014001.PortfolioTransferCancellationRequestV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MktPrctcVrsn|ISO20022.Sese014001.MarketPracticeVersion1||XmlElement()||
|#|TrfRefs|ISO20022.Sese014001.TransferReference14||XmlElement()||
|#|MstrRef|String||XmlElement()||
|#|RltdRef|ISO20022.Sese014001.AdditionalReference10||XmlElement()||
|#|PrvsRef|ISO20022.Sese014001.AdditionalReference10||XmlElement()||
|#|PoolRef|ISO20022.Sese014001.AdditionalReference11||XmlElement()||
|#|MsgRef|ISO20022.Sese014001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(MktPrctcVrsn),validElement(TrfRefs),validElement(RltdRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgRef))|

