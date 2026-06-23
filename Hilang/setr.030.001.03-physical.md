# setr.030.001.03-physical
```mermaid
classDiagram
    class ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Setr030001.SupplementaryData1~
        # ConfPties  : global::System.Collections.Generic.List~ISO20022.Setr030001.ConfirmationParties8~
        # ClrDtls  : ISO20022.Setr030001.Clearing6
        # Sts  : ISO20022.Setr030001.StatusAndReason46
        # Refs  : global::System.Collections.Generic.List~ISO20022.Setr030001.Linkages76~
        # Id  : ISO20022.Setr030001.TransactiontIdentification4
    }
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.SupplementaryData1
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.ConfirmationParties8
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.Clearing6
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.StatusAndReason46
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.Linkages76
    ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03 *-- ISO20022.Setr030001.TransactiontIdentification4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr030001.SecuritiesTradeConfirmationResponseV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Setr030001.SupplementaryData1>||XmlElement()||
|#|ConfPties|global::System.Collections.Generic.List<ISO20022.Setr030001.ConfirmationParties8>||XmlElement()||
|#|ClrDtls|ISO20022.Setr030001.Clearing6||XmlElement()||
|#|Sts|ISO20022.Setr030001.StatusAndReason46||XmlElement()||
|#|Refs|global::System.Collections.Generic.List<ISO20022.Setr030001.Linkages76>||XmlElement()||
|#|Id|ISO20022.Setr030001.TransactiontIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""ConfPties""",ConfPties),validElement(ConfPties),validElement(ClrDtls),validElement(Sts),validRequired("""Refs""",Refs),validList("""Refs""",Refs),validElement(Refs),validElement(Id))|

