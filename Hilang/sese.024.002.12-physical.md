# sese.024.002.12-physical
```mermaid
classDiagram
    class ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese024002.SupplementaryData1~
        # TxDtls  : ISO20022.Sese024002.TransactionDetails161
        # SttlmSts  : ISO20022.Sese024002.SettlementStatus31Choice
        # MtchgSts  : ISO20022.Sese024002.MatchingStatus32Choice
        # IfrrdMtchgSts  : ISO20022.Sese024002.MatchingStatus32Choice
        # PrcgSts  : ISO20022.Sese024002.ProcessingStatus94Choice
        # Lnkgs  : ISO20022.Sese024002.Linkages50
        # TxId  : ISO20022.Sese024002.TransactionIdentifications49
    }
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.SupplementaryData1
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.TransactionDetails161
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.SettlementStatus31Choice
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.MatchingStatus32Choice
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.MatchingStatus32Choice
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.ProcessingStatus94Choice
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.Linkages50
    ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12 *-- ISO20022.Sese024002.TransactionIdentifications49
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese024002.SecuritiesSettlementTransactionStatusAdvice002V12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese024002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese024002.TransactionDetails161||XmlElement()||
|#|SttlmSts|ISO20022.Sese024002.SettlementStatus31Choice||XmlElement()||
|#|MtchgSts|ISO20022.Sese024002.MatchingStatus32Choice||XmlElement()||
|#|IfrrdMtchgSts|ISO20022.Sese024002.MatchingStatus32Choice||XmlElement()||
|#|PrcgSts|ISO20022.Sese024002.ProcessingStatus94Choice||XmlElement()||
|#|Lnkgs|ISO20022.Sese024002.Linkages50||XmlElement()||
|#|TxId|ISO20022.Sese024002.TransactionIdentifications49||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(SttlmSts),validElement(MtchgSts),validElement(IfrrdMtchgSts),validElement(PrcgSts),validElement(Lnkgs),validElement(TxId))|

