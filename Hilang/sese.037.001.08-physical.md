# sese.037.001.08-physical
```mermaid
classDiagram
    class ISO20022.Sese037001.PortfolioTransferNotificationV08 {
        # TrfNtfctnDtls  : global::System.Collections.Generic.List~ISO20022.Sese037001.SecuritiesTradeDetails148~
        # BlckChainAdrOrWllt  : ISO20022.Sese037001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese037001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese037001.PartyIdentification144
        # StmtGnlDtls  : ISO20022.Sese037001.Statement62
        # Pgntn  : ISO20022.Sese037001.Pagination1
    }
    ISO20022.Sese037001.PortfolioTransferNotificationV08 *-- ISO20022.Sese037001.SecuritiesTradeDetails148
    ISO20022.Sese037001.PortfolioTransferNotificationV08 *-- ISO20022.Sese037001.BlockChainAddressWallet3
    ISO20022.Sese037001.PortfolioTransferNotificationV08 *-- ISO20022.Sese037001.SecuritiesAccount19
    ISO20022.Sese037001.PortfolioTransferNotificationV08 *-- ISO20022.Sese037001.PartyIdentification144
    ISO20022.Sese037001.PortfolioTransferNotificationV08 *-- ISO20022.Sese037001.Statement62
    ISO20022.Sese037001.PortfolioTransferNotificationV08 *-- ISO20022.Sese037001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese037001.PortfolioTransferNotificationV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|TrfNtfctnDtls|global::System.Collections.Generic.List<ISO20022.Sese037001.SecuritiesTradeDetails148>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese037001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese037001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese037001.PartyIdentification144||XmlElement()||
|#|StmtGnlDtls|ISO20022.Sese037001.Statement62||XmlElement()||
|#|Pgntn|ISO20022.Sese037001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""TrfNtfctnDtls""",TrfNtfctnDtls),validElement(TrfNtfctnDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

