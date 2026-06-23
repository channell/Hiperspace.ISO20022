# sese.024.001.13-physical
```mermaid
classDiagram
    class ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese024001.SupplementaryData1~
        # TxDtls  : ISO20022.Sese024001.TransactionDetails166
        # SttlmSts  : ISO20022.Sese024001.SettlementStatus30Choice
        # MtchgSts  : ISO20022.Sese024001.MatchingStatus24Choice
        # IfrrdMtchgSts  : ISO20022.Sese024001.MatchingStatus24Choice
        # PrcgSts  : ISO20022.Sese024001.ProcessingStatus88Choice
        # Lnkgs  : ISO20022.Sese024001.Linkages41
        # TxId  : ISO20022.Sese024001.TransactionIdentifications47
    }
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.SupplementaryData1
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.TransactionDetails166
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.SettlementStatus30Choice
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.MatchingStatus24Choice
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.MatchingStatus24Choice
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.ProcessingStatus88Choice
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.Linkages41
    ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13 *-- ISO20022.Sese024001.TransactionIdentifications47
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese024001.SecuritiesSettlementTransactionStatusAdviceV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese024001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese024001.TransactionDetails166||XmlElement()||
|#|SttlmSts|ISO20022.Sese024001.SettlementStatus30Choice||XmlElement()||
|#|MtchgSts|ISO20022.Sese024001.MatchingStatus24Choice||XmlElement()||
|#|IfrrdMtchgSts|ISO20022.Sese024001.MatchingStatus24Choice||XmlElement()||
|#|PrcgSts|ISO20022.Sese024001.ProcessingStatus88Choice||XmlElement()||
|#|Lnkgs|ISO20022.Sese024001.Linkages41||XmlElement()||
|#|TxId|ISO20022.Sese024001.TransactionIdentifications47||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(SttlmSts),validElement(MtchgSts),validElement(IfrrdMtchgSts),validElement(PrcgSts),validElement(Lnkgs),validElement(TxId))|

