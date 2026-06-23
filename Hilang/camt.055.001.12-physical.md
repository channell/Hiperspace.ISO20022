# camt.055.001.12-physical
```mermaid
classDiagram
    class ISO20022.Camt055001.CustomerPaymentCancellationRequestV12 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt055001.SupplementaryData1~
        # Undrlyg  : global::System.Collections.Generic.List~ISO20022.Camt055001.UnderlyingTransaction33~
        # CtrlData  : ISO20022.Camt055001.ControlData1
        # Case  : ISO20022.Camt055001.Case6
        # Assgnmt  : ISO20022.Camt055001.CaseAssignment6
    }
    ISO20022.Camt055001.CustomerPaymentCancellationRequestV12 *-- ISO20022.Camt055001.SupplementaryData1
    ISO20022.Camt055001.CustomerPaymentCancellationRequestV12 *-- ISO20022.Camt055001.UnderlyingTransaction33
    ISO20022.Camt055001.CustomerPaymentCancellationRequestV12 *-- ISO20022.Camt055001.ControlData1
    ISO20022.Camt055001.CustomerPaymentCancellationRequestV12 *-- ISO20022.Camt055001.Case6
    ISO20022.Camt055001.CustomerPaymentCancellationRequestV12 *-- ISO20022.Camt055001.CaseAssignment6
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt055001.CustomerPaymentCancellationRequestV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt055001.SupplementaryData1>||XmlElement()||
|#|Undrlyg|global::System.Collections.Generic.List<ISO20022.Camt055001.UnderlyingTransaction33>||XmlElement()||
|#|CtrlData|ISO20022.Camt055001.ControlData1||XmlElement()||
|#|Case|ISO20022.Camt055001.Case6||XmlElement()||
|#|Assgnmt|ISO20022.Camt055001.CaseAssignment6||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""Undrlyg""",Undrlyg),validList("""Undrlyg""",Undrlyg),validElement(Undrlyg),validElement(CtrlData),validElement(Case),validElement(Assgnmt))|

