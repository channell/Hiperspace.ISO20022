# sese.037.002.07-physical
```mermaid
classDiagram
    class ISO20022.Sese037002.PortfolioTransferNotification002V07 {
        # TrfNtfctnDtls  : global::System.Collections.Generic.List~ISO20022.Sese037002.SecuritiesTradeDetails139~
        # BlckChainAdrOrWllt  : ISO20022.Sese037002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese037002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Sese037002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Sese037002.Statement68
        # Pgntn  : ISO20022.Sese037002.Pagination1
    }
    ISO20022.Sese037002.PortfolioTransferNotification002V07 *-- ISO20022.Sese037002.SecuritiesTradeDetails139
    ISO20022.Sese037002.PortfolioTransferNotification002V07 *-- ISO20022.Sese037002.BlockChainAddressWallet7
    ISO20022.Sese037002.PortfolioTransferNotification002V07 *-- ISO20022.Sese037002.SecuritiesAccount30
    ISO20022.Sese037002.PortfolioTransferNotification002V07 *-- ISO20022.Sese037002.PartyIdentification156
    ISO20022.Sese037002.PortfolioTransferNotification002V07 *-- ISO20022.Sese037002.Statement68
    ISO20022.Sese037002.PortfolioTransferNotification002V07 *-- ISO20022.Sese037002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese037002.PortfolioTransferNotification002V07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|TrfNtfctnDtls|global::System.Collections.Generic.List<ISO20022.Sese037002.SecuritiesTradeDetails139>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese037002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese037002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Sese037002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Sese037002.Statement68||XmlElement()||
|#|Pgntn|ISO20022.Sese037002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TrfNtfctnDtls""",TrfNtfctnDtls),validElement(TrfNtfctnDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

