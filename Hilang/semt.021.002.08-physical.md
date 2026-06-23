# semt.021.002.08-physical
```mermaid
classDiagram
    class ISO20022.Semt021002.SecuritiesStatementQuery002V08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt021002.SupplementaryData1~
        # AddtlQryParams  : global::System.Collections.Generic.List~ISO20022.Semt021002.AdditionalQueryParameters14~
        # BlckChainAdrOrWllt  : ISO20022.Semt021002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt021002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt021002.PartyIdentification156
        # StmtGnlDtls  : ISO20022.Semt021002.Statement84
        # StmtReqd  : ISO20022.Semt021002.DocumentNumber14
    }
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.SupplementaryData1
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.AdditionalQueryParameters14
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.BlockChainAddressWallet7
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.SecuritiesAccount30
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.PartyIdentification156
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.Statement84
    ISO20022.Semt021002.SecuritiesStatementQuery002V08 *-- ISO20022.Semt021002.DocumentNumber14
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt021002.SecuritiesStatementQuery002V08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt021002.SupplementaryData1>||XmlElement()||
|#|AddtlQryParams|global::System.Collections.Generic.List<ISO20022.Semt021002.AdditionalQueryParameters14>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt021002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt021002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt021002.PartyIdentification156||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt021002.Statement84||XmlElement()||
|#|StmtReqd|ISO20022.Semt021002.DocumentNumber14||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""AddtlQryParams""",AddtlQryParams),validElement(AddtlQryParams),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(StmtReqd))|

