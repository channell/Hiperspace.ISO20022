# colr.013.001.05-physical
```mermaid
classDiagram
    class ISO20022.Colr013001.InterestPaymentRequestV05 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr013001.SupplementaryData1~
        # NetAmtDtls  : ISO20022.Colr013001.InterestResult1
        # IntrstDueToB  : ISO20022.Colr013001.InterestAmount4
        # IntrstDueToA  : ISO20022.Colr013001.InterestAmount4
        # Agrmt  : ISO20022.Colr013001.Agreement4
        # Oblgtn  : ISO20022.Colr013001.Obligation9
        # TxId  : String
    }
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.SupplementaryData1
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.InterestResult1
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.InterestAmount4
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.InterestAmount4
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.Agreement4
    ISO20022.Colr013001.InterestPaymentRequestV05 *-- ISO20022.Colr013001.Obligation9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr013001.InterestPaymentRequestV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr013001.SupplementaryData1>||XmlElement()||
|#|NetAmtDtls|ISO20022.Colr013001.InterestResult1||XmlElement()||
|#|IntrstDueToB|ISO20022.Colr013001.InterestAmount4||XmlElement()||
|#|IntrstDueToA|ISO20022.Colr013001.InterestAmount4||XmlElement()||
|#|Agrmt|ISO20022.Colr013001.Agreement4||XmlElement()||
|#|Oblgtn|ISO20022.Colr013001.Obligation9||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(NetAmtDtls),validElement(IntrstDueToB),validElement(IntrstDueToA),validElement(Agrmt),validElement(Oblgtn))|

