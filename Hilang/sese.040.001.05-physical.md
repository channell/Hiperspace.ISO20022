# sese.040.001.05-physical
```mermaid
classDiagram
    class ISO20022.Sese040001.SecuritiesSettlementTransactionCounterpartyResponseV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese040001.SupplementaryData1~
        # TxDtls  : ISO20022.Sese040001.TransactionDetails173
        # RspnSts  : ISO20022.Sese040001.ResponseStatus6Choice
        # TxId  : ISO20022.Sese040001.TransactionIdentification6
    }
    ISO20022.Sese040001.SecuritiesSettlementTransactionCounterpartyResponseV05 *-- ISO20022.Sese040001.SupplementaryData1
    ISO20022.Sese040001.SecuritiesSettlementTransactionCounterpartyResponseV05 *-- ISO20022.Sese040001.TransactionDetails173
    ISO20022.Sese040001.SecuritiesSettlementTransactionCounterpartyResponseV05 *-- ISO20022.Sese040001.ResponseStatus6Choice
    ISO20022.Sese040001.SecuritiesSettlementTransactionCounterpartyResponseV05 *-- ISO20022.Sese040001.TransactionIdentification6
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese040001.SecuritiesSettlementTransactionCounterpartyResponseV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese040001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese040001.TransactionDetails173||XmlElement()||
|#|RspnSts|ISO20022.Sese040001.ResponseStatus6Choice||XmlElement()||
|#|TxId|ISO20022.Sese040001.TransactionIdentification6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(RspnSts),validElement(TxId))|

