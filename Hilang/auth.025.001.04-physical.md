# auth.025.001.04-physical
```mermaid
classDiagram
    class ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Auth025001.SupplementaryData1~
        # SpprtgDoc  : global::System.Collections.Generic.List~ISO20022.Auth025001.SupportingDocument4~
        # GrpHdr  : ISO20022.Auth025001.CurrencyControlHeader9
    }
    ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04 *-- ISO20022.Auth025001.SupplementaryData1
    ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04 *-- ISO20022.Auth025001.SupportingDocument4
    ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04 *-- ISO20022.Auth025001.CurrencyControlHeader9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Auth025001.CurrencyControlSupportingDocumentDeliveryV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Auth025001.SupplementaryData1>||XmlElement()||
|#|SpprtgDoc|global::System.Collections.Generic.List<ISO20022.Auth025001.SupportingDocument4>||XmlElement()||
|#|GrpHdr|ISO20022.Auth025001.CurrencyControlHeader9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""SpprtgDoc""",SpprtgDoc),validList("""SpprtgDoc""",SpprtgDoc),validElement(SpprtgDoc),validElement(GrpHdr))|

