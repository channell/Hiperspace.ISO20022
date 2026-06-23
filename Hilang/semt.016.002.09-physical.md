# semt.016.002.09-physical
```mermaid
classDiagram
    class ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 {
        # FinInstrm  : global::System.Collections.Generic.List~ISO20022.Semt016002.FinancialInstrumentDetails44~
        # BlckChainAdrOrWllt  : ISO20022.Semt016002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt016002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt016002.PartyIdentification136Choice
        # StmtGnlDtls  : ISO20022.Semt016002.Statement81
        # Pgntn  : ISO20022.Semt016002.Pagination1
    }
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.FinancialInstrumentDetails44
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.BlockChainAddressWallet7
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.SecuritiesAccount30
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.PartyIdentification136Choice
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.Statement81
    ISO20022.Semt016002.IntraPositionMovementPostingReport002V09 *-- ISO20022.Semt016002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt016002.IntraPositionMovementPostingReport002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FinInstrm|global::System.Collections.Generic.List<ISO20022.Semt016002.FinancialInstrumentDetails44>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt016002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt016002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt016002.PartyIdentification136Choice||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt016002.Statement81||XmlElement()||
|#|Pgntn|ISO20022.Semt016002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FinInstrm""",FinInstrm),validElement(FinInstrm),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

