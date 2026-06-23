# semt.020.002.07-physical
```mermaid
classDiagram
    class ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt020002.SupplementaryData1~
        # BlckChainAdrOrWllt  : ISO20022.Semt020002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt020002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt020002.PartyIdentification156
        # Ref  : ISO20022.Semt020002.References79Choice
    }
    ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07 *-- ISO20022.Semt020002.SupplementaryData1
    ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07 *-- ISO20022.Semt020002.BlockChainAddressWallet7
    ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07 *-- ISO20022.Semt020002.SecuritiesAccount30
    ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07 *-- ISO20022.Semt020002.PartyIdentification156
    ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07 *-- ISO20022.Semt020002.References79Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt020002.SecuritiesMessageCancellationAdvice002V07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt020002.SupplementaryData1>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt020002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt020002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt020002.PartyIdentification156||XmlElement()||
|#|Ref|ISO20022.Semt020002.References79Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(Ref))|

