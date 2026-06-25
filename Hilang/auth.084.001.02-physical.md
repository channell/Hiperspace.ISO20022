# auth.084.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth084001.SupplementaryData1~
        # TxRptStsAndRsn  : global::System.Collections.Generic.List~ISO20022.Auth084001.TradeData35Choice~
    }
    ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02 *-- ISO20022.Auth084001.SupplementaryData1
    ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02 *-- ISO20022.Auth084001.TradeData35Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth084001.SecuritiesFinancingReportingTransactionStatusAdviceV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth084001.SupplementaryData1>||XmlElement()||
|#|TxRptStsAndRsn|global::System.Collections.Generic.List<ISO20022.Auth084001.TradeData35Choice>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""TxRptStsAndRsn""",TxRptStsAndRsn),validList("""TxRptStsAndRsn""",TxRptStsAndRsn),validElement(TxRptStsAndRsn))|

