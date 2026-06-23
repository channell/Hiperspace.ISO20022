# sese.027.001.08-physical
```mermaid
classDiagram
    class ISO20022.Sese027001.SecuritiesTransactionCancellationRequestStatusAdviceV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese027001.SupplementaryData1~
        # TxDtls  : ISO20022.Sese027001.TransactionDetails174
        # PrcgSts  : ISO20022.Sese027001.ProcessingStatus84Choice
        # TxId  : ISO20022.Sese027001.TransactionIdentifications52
        # CxlReqRef  : String
    }
    ISO20022.Sese027001.SecuritiesTransactionCancellationRequestStatusAdviceV08 *-- ISO20022.Sese027001.SupplementaryData1
    ISO20022.Sese027001.SecuritiesTransactionCancellationRequestStatusAdviceV08 *-- ISO20022.Sese027001.TransactionDetails174
    ISO20022.Sese027001.SecuritiesTransactionCancellationRequestStatusAdviceV08 *-- ISO20022.Sese027001.ProcessingStatus84Choice
    ISO20022.Sese027001.SecuritiesTransactionCancellationRequestStatusAdviceV08 *-- ISO20022.Sese027001.TransactionIdentifications52
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese027001.SecuritiesTransactionCancellationRequestStatusAdviceV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese027001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese027001.TransactionDetails174||XmlElement()||
|#|PrcgSts|ISO20022.Sese027001.ProcessingStatus84Choice||XmlElement()||
|#|TxId|ISO20022.Sese027001.TransactionIdentifications52||XmlElement()||
|#|CxlReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(PrcgSts),validElement(TxId))|

