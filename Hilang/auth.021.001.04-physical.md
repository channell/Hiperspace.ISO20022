# auth.021.001.04-physical
```mermaid
classDiagram
    class ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth021001.SupplementaryData1~
        # CtrctRegnAmdmnt  : global::System.Collections.Generic.List~ISO20022.Auth021001.RegisteredContract16~
        # GrpHdr  : ISO20022.Auth021001.CurrencyControlHeader8
    }
    ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04 *-- ISO20022.Auth021001.SupplementaryData1
    ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04 *-- ISO20022.Auth021001.RegisteredContract16
    ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04 *-- ISO20022.Auth021001.CurrencyControlHeader8
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth021001.ContractRegistrationAmendmentRequestV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth021001.SupplementaryData1>||XmlElement()||
|#|CtrctRegnAmdmnt|global::System.Collections.Generic.List<ISO20022.Auth021001.RegisteredContract16>||XmlElement()||
|#|GrpHdr|ISO20022.Auth021001.CurrencyControlHeader8||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""CtrctRegnAmdmnt""",CtrctRegnAmdmnt),validList("""CtrctRegnAmdmnt""",CtrctRegnAmdmnt),validElement(CtrctRegnAmdmnt),validElement(GrpHdr))|

