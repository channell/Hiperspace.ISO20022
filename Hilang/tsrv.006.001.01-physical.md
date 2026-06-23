# tsrv.006.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01 {
        # DgtlSgntr  : ISO20022.Tsrv006001.PartyAndSignature2
        # BkToBkInf  : global::System.Collections.Generic.List~String~
        # UdrtkgAmdmntAdvcDtls  : ISO20022.Tsrv006001.Amendment2
        # DtOfAdvc  : DateTime
        # ScndAdvsgPty  : ISO20022.Tsrv006001.PartyIdentification43
        # AdvsgPty  : ISO20022.Tsrv006001.PartyIdentification43
    }
    ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01 *-- ISO20022.Tsrv006001.PartyAndSignature2
    ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01 *-- String
    ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01 *-- ISO20022.Tsrv006001.Amendment2
    ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01 *-- ISO20022.Tsrv006001.PartyIdentification43
    ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01 *-- ISO20022.Tsrv006001.PartyIdentification43
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsrv006001.UndertakingAmendmentAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|DgtlSgntr|ISO20022.Tsrv006001.PartyAndSignature2||XmlElement()||
|#|BkToBkInf|global::System.Collections.Generic.List<String>||XmlElement()||
|#|UdrtkgAmdmntAdvcDtls|ISO20022.Tsrv006001.Amendment2||XmlElement()||
|#|DtOfAdvc|DateTime||XmlElement()||
|#|ScndAdvsgPty|ISO20022.Tsrv006001.PartyIdentification43||XmlElement()||
|#|AdvsgPty|ISO20022.Tsrv006001.PartyIdentification43||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(DgtlSgntr),validListMax("""BkToBkInf""",BkToBkInf,5),validElement(UdrtkgAmdmntAdvcDtls),validElement(ScndAdvsgPty),validElement(AdvsgPty))|

