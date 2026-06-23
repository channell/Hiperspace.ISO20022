# semt.016.001.10-physical
```mermaid
classDiagram
    class ISO20022.Semt016001.IntraPositionMovementPostingReportV10 {
        # FinInstrm  : global::System.Collections.Generic.List~ISO20022.Semt016001.FinancialInstrumentDetails47~
        # BlckChainAdrOrWllt  : ISO20022.Semt016001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt016001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt016001.PartyIdentification127Choice
        # StmtGnlDtls  : ISO20022.Semt016001.Statement80
        # Pgntn  : ISO20022.Semt016001.Pagination1
    }
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.FinancialInstrumentDetails47
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.BlockChainAddressWallet3
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.SecuritiesAccount19
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.PartyIdentification127Choice
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.Statement80
    ISO20022.Semt016001.IntraPositionMovementPostingReportV10 *-- ISO20022.Semt016001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt016001.IntraPositionMovementPostingReportV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|FinInstrm|global::System.Collections.Generic.List<ISO20022.Semt016001.FinancialInstrumentDetails47>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt016001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt016001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt016001.PartyIdentification127Choice||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt016001.Statement80||XmlElement()||
|#|Pgntn|ISO20022.Semt016001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""FinInstrm""",FinInstrm),validElement(FinInstrm),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

