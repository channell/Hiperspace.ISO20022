# setr.029.001.02-physical
```mermaid
classDiagram
    class ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Setr029001.SupplementaryData1~
        # OthrBizPties  : ISO20022.Setr029001.OtherParties45
        # Refs  : global::System.Collections.Generic.List~ISO20022.Setr029001.Linkages52~
        # Id  : ISO20022.Setr029001.TransactiontIdentification4
    }
    ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02 *-- ISO20022.Setr029001.SupplementaryData1
    ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02 *-- ISO20022.Setr029001.OtherParties45
    ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02 *-- ISO20022.Setr029001.Linkages52
    ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02 *-- ISO20022.Setr029001.TransactiontIdentification4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Setr029001.SecuritiesTradeConfirmationCancellationV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Setr029001.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Setr029001.OtherParties45||XmlElement()||
|#|Refs|global::System.Collections.Generic.List<ISO20022.Setr029001.Linkages52>||XmlElement()||
|#|Id|ISO20022.Setr029001.TransactiontIdentification4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validList("""Refs""",Refs),validElement(Refs),validElement(Id))|

