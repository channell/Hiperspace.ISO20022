# sese.034.002.09-physical
```mermaid
classDiagram
    class ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese034002.SupplementaryData1~
        # TxDtls  : ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53
        # RepoCallReqSts  : ISO20022.Sese034002.RepoCallRequestStatus9Choice
        # SttlmSts  : ISO20022.Sese034002.SettlementStatus21Choice
        # IfrrdMtchgSts  : ISO20022.Sese034002.MatchingStatus29Choice
        # MtchgSts  : ISO20022.Sese034002.MatchingStatus29Choice
        # PrcgSts  : ISO20022.Sese034002.ProcessingStatus90Choice
        # TxId  : ISO20022.Sese034002.TransactionIdentifications35
    }
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.SupplementaryData1
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.RepoCallRequestStatus9Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.SettlementStatus21Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.MatchingStatus29Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.MatchingStatus29Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.ProcessingStatus90Choice
    ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09 *-- ISO20022.Sese034002.TransactionIdentifications35
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese034002.SecuritiesFinancingStatusAdvice002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese034002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese034002.SecuritiesFinancingTransactionDetails53||XmlElement()||
|#|RepoCallReqSts|ISO20022.Sese034002.RepoCallRequestStatus9Choice||XmlElement()||
|#|SttlmSts|ISO20022.Sese034002.SettlementStatus21Choice||XmlElement()||
|#|IfrrdMtchgSts|ISO20022.Sese034002.MatchingStatus29Choice||XmlElement()||
|#|MtchgSts|ISO20022.Sese034002.MatchingStatus29Choice||XmlElement()||
|#|PrcgSts|ISO20022.Sese034002.ProcessingStatus90Choice||XmlElement()||
|#|TxId|ISO20022.Sese034002.TransactionIdentifications35||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(RepoCallReqSts),validElement(SttlmSts),validElement(IfrrdMtchgSts),validElement(MtchgSts),validElement(PrcgSts),validElement(TxId))|

