# sese.027.002.07-physical
```mermaid
classDiagram
    class ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese027002.SupplementaryData1~
        # TxDtls  : ISO20022.Sese027002.TransactionDetails162
        # PrcgSts  : ISO20022.Sese027002.ProcessingStatus96Choice
        # TxId  : ISO20022.Sese027002.TransactionIdentifications50
        # CxlReqRef  : String
    }
    ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07 *-- ISO20022.Sese027002.SupplementaryData1
    ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07 *-- ISO20022.Sese027002.TransactionDetails162
    ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07 *-- ISO20022.Sese027002.ProcessingStatus96Choice
    ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07 *-- ISO20022.Sese027002.TransactionIdentifications50
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese027002.SecuritiesTransactionCancellationRequestStatusAdvice002V07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese027002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese027002.TransactionDetails162||XmlElement()||
|#|PrcgSts|ISO20022.Sese027002.ProcessingStatus96Choice||XmlElement()||
|#|TxId|ISO20022.Sese027002.TransactionIdentifications50||XmlElement()||
|#|CxlReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(PrcgSts),validElement(TxId),validPattern("""CxlReqRef""",CxlReqRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

