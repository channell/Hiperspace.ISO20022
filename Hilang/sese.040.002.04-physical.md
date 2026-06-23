# sese.040.002.04-physical
```mermaid
classDiagram
    class ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese040002.SupplementaryData1~
        # TxDtls  : ISO20022.Sese040002.TransactionDetails157
        # RspnSts  : ISO20022.Sese040002.ResponseStatus8Choice
        # TxId  : ISO20022.Sese040002.TransactionIdentification7
    }
    ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04 *-- ISO20022.Sese040002.SupplementaryData1
    ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04 *-- ISO20022.Sese040002.TransactionDetails157
    ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04 *-- ISO20022.Sese040002.ResponseStatus8Choice
    ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04 *-- ISO20022.Sese040002.TransactionIdentification7
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese040002.SecuritiesSettlementTransactionCounterpartyResponse002V04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese040002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese040002.TransactionDetails157||XmlElement()||
|#|RspnSts|ISO20022.Sese040002.ResponseStatus8Choice||XmlElement()||
|#|TxId|ISO20022.Sese040002.TransactionIdentification7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(RspnSts),validElement(TxId))|

