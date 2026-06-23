# sese.021.002.06-physical
```mermaid
classDiagram
    class ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese021002.SupplementaryData1~
        # BlckChainAdrOrWllt  : ISO20022.Sese021002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese021002.SecuritiesAccount37
        # AcctOwnr  : ISO20022.Sese021002.PartyIdentification156
        # StsAdvcReqd  : ISO20022.Sese021002.DocumentNumber19
    }
    ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06 *-- ISO20022.Sese021002.SupplementaryData1
    ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06 *-- ISO20022.Sese021002.BlockChainAddressWallet7
    ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06 *-- ISO20022.Sese021002.SecuritiesAccount37
    ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06 *-- ISO20022.Sese021002.PartyIdentification156
    ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06 *-- ISO20022.Sese021002.DocumentNumber19
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese021002.SecuritiesTransactionStatusQuery002V06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese021002.SupplementaryData1>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese021002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese021002.SecuritiesAccount37||XmlElement()||
|#|AcctOwnr|ISO20022.Sese021002.PartyIdentification156||XmlElement()||
|#|StsAdvcReqd|ISO20022.Sese021002.DocumentNumber19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StsAdvcReqd))|

