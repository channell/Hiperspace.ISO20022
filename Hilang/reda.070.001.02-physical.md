# reda.070.001.02-physical
```mermaid
classDiagram
    class ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda070001.SupplementaryData1~
        # ElctrncInvcData  : ISO20022.Reda070001.ElectronicInvoice1
        # DbtrActvtn  : global::System.Collections.Generic.List~ISO20022.Reda070001.DebtorActivation5~
        # Hdr  : ISO20022.Reda070001.ActivationHeader3
    }
    ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02 *-- ISO20022.Reda070001.SupplementaryData1
    ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02 *-- ISO20022.Reda070001.ElectronicInvoice1
    ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02 *-- ISO20022.Reda070001.DebtorActivation5
    ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02 *-- ISO20022.Reda070001.ActivationHeader3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda070001.RequestToPayDebtorActivationRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda070001.SupplementaryData1>||XmlElement()||
|#|ElctrncInvcData|ISO20022.Reda070001.ElectronicInvoice1||XmlElement()||
|#|DbtrActvtn|global::System.Collections.Generic.List<ISO20022.Reda070001.DebtorActivation5>||XmlElement()||
|#|Hdr|ISO20022.Reda070001.ActivationHeader3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(ElctrncInvcData),validRequired("""DbtrActvtn""",DbtrActvtn),validList("""DbtrActvtn""",DbtrActvtn),validElement(DbtrActvtn),validElement(Hdr))|

