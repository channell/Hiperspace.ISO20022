# semt.005.001.02-physical
```mermaid
classDiagram
    class ISO20022.Semt005001.AccountingStatementOfHoldingsCancellationV02 {
        # MsgId  : ISO20022.Semt005001.MessageIdentification1
        + StmtToBeCanc  : ISO20022.Semt005001.AccountingStatementOfHoldings2
        + MsgPgntn  : ISO20022.Semt005001.Pagination
        + RltdRef  : ISO20022.Semt005001.AdditionalReference2
        + PrvsRef  : ISO20022.Semt005001.AdditionalReference2
    }
    ISO20022.Semt005001.AccountingStatementOfHoldingsCancellationV02 *-- ISO20022.Semt005001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt005001.AccountingStatementOfHoldingsCancellationV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Semt005001.MessageIdentification1||XmlElement()||
|+|StmtToBeCanc|ISO20022.Semt005001.AccountingStatementOfHoldings2||XmlElement()||
|+|MsgPgntn|ISO20022.Semt005001.Pagination||XmlElement()||
|+|RltdRef|ISO20022.Semt005001.AdditionalReference2||XmlElement()||
|+|PrvsRef|ISO20022.Semt005001.AdditionalReference2||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StmtToBeCanc),validElement(MsgPgntn),validElement(RltdRef),validElement(PrvsRef),validElement(MsgId))|

