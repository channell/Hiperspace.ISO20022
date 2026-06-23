# tsrv.005.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsrv005001.UndertakingAmendmentV01 {
        # DgtlSgntr  : global::System.Collections.Generic.List~ISO20022.Tsrv005001.PartyAndSignature2~
        # BkToBkInf  : global::System.Collections.Generic.List~String~
        # UdrtkgAmdmntDtls  : ISO20022.Tsrv005001.Amendment1
    }
    ISO20022.Tsrv005001.UndertakingAmendmentV01 *-- ISO20022.Tsrv005001.PartyAndSignature2
    ISO20022.Tsrv005001.UndertakingAmendmentV01 *-- String
    ISO20022.Tsrv005001.UndertakingAmendmentV01 *-- ISO20022.Tsrv005001.Amendment1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsrv005001.UndertakingAmendmentV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DgtlSgntr|global::System.Collections.Generic.List<ISO20022.Tsrv005001.PartyAndSignature2>||XmlElement()||
|#|BkToBkInf|global::System.Collections.Generic.List<String>||XmlElement()||
|#|UdrtkgAmdmntDtls|ISO20022.Tsrv005001.Amendment1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""DgtlSgntr""",DgtlSgntr),validElement(DgtlSgntr),validListMax("""BkToBkInf""",BkToBkInf,5),validElement(UdrtkgAmdmntDtls))|

