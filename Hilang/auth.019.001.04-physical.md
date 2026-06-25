# auth.019.001.04-physical
```mermaid
classDiagram
    class ISO20022.Auth019001.ContractRegistrationConfirmationV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth019001.SupplementaryData1~
        # RegdCtrct  : global::System.Collections.Generic.List~ISO20022.Auth019001.RegisteredContract20~
        # GrpHdr  : ISO20022.Auth019001.CurrencyControlHeader7
    }
    ISO20022.Auth019001.ContractRegistrationConfirmationV04 *-- ISO20022.Auth019001.SupplementaryData1
    ISO20022.Auth019001.ContractRegistrationConfirmationV04 *-- ISO20022.Auth019001.RegisteredContract20
    ISO20022.Auth019001.ContractRegistrationConfirmationV04 *-- ISO20022.Auth019001.CurrencyControlHeader7
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth019001.ContractRegistrationConfirmationV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth019001.SupplementaryData1>||XmlElement()||
|#|RegdCtrct|global::System.Collections.Generic.List<ISO20022.Auth019001.RegisteredContract20>||XmlElement()||
|#|GrpHdr|ISO20022.Auth019001.CurrencyControlHeader7||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""RegdCtrct""",RegdCtrct),validList("""RegdCtrct""",RegdCtrct),validElement(RegdCtrct),validElement(GrpHdr))|

