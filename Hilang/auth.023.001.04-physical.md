# auth.023.001.04-physical
```mermaid
classDiagram
    class ISO20022.Auth023001.ContractRegistrationStatementRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth023001.SupplementaryData1~
        # StmtReq  : global::System.Collections.Generic.List~ISO20022.Auth023001.ContractRegistrationStatementRequest3~
        # GrpHdr  : ISO20022.Auth023001.CurrencyControlHeader8
    }
    ISO20022.Auth023001.ContractRegistrationStatementRequestV04 *-- ISO20022.Auth023001.SupplementaryData1
    ISO20022.Auth023001.ContractRegistrationStatementRequestV04 *-- ISO20022.Auth023001.ContractRegistrationStatementRequest3
    ISO20022.Auth023001.ContractRegistrationStatementRequestV04 *-- ISO20022.Auth023001.CurrencyControlHeader8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth023001.ContractRegistrationStatementRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth023001.SupplementaryData1>||XmlElement()||
|#|StmtReq|global::System.Collections.Generic.List<ISO20022.Auth023001.ContractRegistrationStatementRequest3>||XmlElement()||
|#|GrpHdr|ISO20022.Auth023001.CurrencyControlHeader8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""StmtReq""",StmtReq),validList("""StmtReq""",StmtReq),validElement(StmtReq),validElement(GrpHdr))|

