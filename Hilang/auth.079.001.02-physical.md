# auth.079.001.02-physical
```mermaid
classDiagram
    class ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth079001.SupplementaryData1~
        # TradData  : ISO20022.Auth079001.TradeStateReport5Choice
    }
    ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02 *-- ISO20022.Auth079001.SupplementaryData1
    ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02 *-- ISO20022.Auth079001.TradeStateReport5Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth079001.SecuritiesFinancingReportingTransactionStateReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth079001.SupplementaryData1>||XmlElement()||
|#|TradData|ISO20022.Auth079001.TradeStateReport5Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TradData))|

