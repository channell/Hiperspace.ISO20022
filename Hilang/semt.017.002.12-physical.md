# semt.017.002.12-physical
```mermaid
classDiagram
    class ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 {
        # SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt017002.SubAccountIdentification70~
        # FinInstrmDtls  : global::System.Collections.Generic.List~ISO20022.Semt017002.FinancialInstrumentDetails43~
        # IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Semt017002.Intermediary45~
        # BlckChainAdrOrWllt  : ISO20022.Semt017002.BlockChainAddressWallet8
        # SfkpgAcct  : ISO20022.Semt017002.SecuritiesAccount40
        # AcctOwnr  : ISO20022.Semt017002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Semt017002.Statement82
        # Pgntn  : ISO20022.Semt017002.Pagination1
    }
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.SubAccountIdentification70
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.FinancialInstrumentDetails43
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.Intermediary45
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.BlockChainAddressWallet8
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.SecuritiesAccount40
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.PartyIdentification156
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.Statement82
    ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12 *-- ISO20022.Semt017002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt017002.SecuritiesTransactionPostingReport002V12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt017002.SubAccountIdentification70>||XmlElement()||
|#|FinInstrmDtls|global::System.Collections.Generic.List<ISO20022.Semt017002.FinancialInstrumentDetails43>||XmlElement()||
|#|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Semt017002.Intermediary45>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt017002.BlockChainAddressWallet8||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt017002.SecuritiesAccount40||XmlElement()||
|#|AcctOwnr|ISO20022.Semt017002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt017002.Statement82||XmlElement()||
|#|Pgntn|ISO20022.Semt017002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""FinInstrmDtls""",FinInstrmDtls),validElement(FinInstrmDtls),validList("""IntrmyInf""",IntrmyInf),validListMax("""IntrmyInf""",IntrmyInf,10),validElement(IntrmyInf),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

