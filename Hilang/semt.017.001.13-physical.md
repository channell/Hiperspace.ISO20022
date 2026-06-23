# semt.017.001.13-physical
```mermaid
classDiagram
    class ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 {
        # SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt017001.SubAccountIdentification73~
        # FinInstrmDtls  : global::System.Collections.Generic.List~ISO20022.Semt017001.FinancialInstrumentDetails46~
        # IntrmyInf  : global::System.Collections.Generic.List~ISO20022.Semt017001.Intermediary44~
        # BlckChainAdrOrWllt  : ISO20022.Semt017001.BlockChainAddressWallet4
        # SfkpgAcct  : ISO20022.Semt017001.SecuritiesAccount36
        # AcctOwnr  : ISO20022.Semt017001.PartyIdentification144
        # StmtGnlDtls  : ISO20022.Semt017001.Statement79
        # Pgntn  : ISO20022.Semt017001.Pagination1
    }
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.SubAccountIdentification73
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.FinancialInstrumentDetails46
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.Intermediary44
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.BlockChainAddressWallet4
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.SecuritiesAccount36
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.PartyIdentification144
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.Statement79
    ISO20022.Semt017001.SecuritiesTransactionPostingReportV13 *-- ISO20022.Semt017001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt017001.SecuritiesTransactionPostingReportV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt017001.SubAccountIdentification73>||XmlElement()||
|#|FinInstrmDtls|global::System.Collections.Generic.List<ISO20022.Semt017001.FinancialInstrumentDetails46>||XmlElement()||
|#|IntrmyInf|global::System.Collections.Generic.List<ISO20022.Semt017001.Intermediary44>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt017001.BlockChainAddressWallet4||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt017001.SecuritiesAccount36||XmlElement()||
|#|AcctOwnr|ISO20022.Semt017001.PartyIdentification144||XmlElement()||
|#|StmtGnlDtls|ISO20022.Semt017001.Statement79||XmlElement()||
|#|Pgntn|ISO20022.Semt017001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""FinInstrmDtls""",FinInstrmDtls),validElement(FinInstrmDtls),validList("""IntrmyInf""",IntrmyInf),validListMax("""IntrmyInf""",IntrmyInf,10),validElement(IntrmyInf),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StmtGnlDtls),validElement(Pgntn))|

