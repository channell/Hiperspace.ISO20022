# tsmt.022.001.02-physical
```mermaid
classDiagram
    class ISO20022.Tsmt022001.MisMatchRejectionV02 {
        # RjctnRsn  : ISO20022.Tsmt022001.RejectionReason1Choice
        # DataSetMtchRptRef  : ISO20022.Tsmt022001.MessageIdentification1
        # SubmitrTxRef  : ISO20022.Tsmt022001.SimpleIdentificationInformation
        # TxId  : ISO20022.Tsmt022001.SimpleIdentificationInformation
        # RjctnId  : ISO20022.Tsmt022001.MessageIdentification1
    }
    ISO20022.Tsmt022001.MisMatchRejectionV02 *-- ISO20022.Tsmt022001.RejectionReason1Choice
    ISO20022.Tsmt022001.MisMatchRejectionV02 *-- ISO20022.Tsmt022001.MessageIdentification1
    ISO20022.Tsmt022001.MisMatchRejectionV02 *-- ISO20022.Tsmt022001.SimpleIdentificationInformation
    ISO20022.Tsmt022001.MisMatchRejectionV02 *-- ISO20022.Tsmt022001.SimpleIdentificationInformation
    ISO20022.Tsmt022001.MisMatchRejectionV02 *-- ISO20022.Tsmt022001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt022001.MisMatchRejectionV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|RjctnRsn|ISO20022.Tsmt022001.RejectionReason1Choice||XmlElement()||
|#|DataSetMtchRptRef|ISO20022.Tsmt022001.MessageIdentification1||XmlElement()||
|#|SubmitrTxRef|ISO20022.Tsmt022001.SimpleIdentificationInformation||XmlElement()||
|#|TxId|ISO20022.Tsmt022001.SimpleIdentificationInformation||XmlElement()||
|#|RjctnId|ISO20022.Tsmt022001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(RjctnRsn),validElement(DataSetMtchRptRef),validElement(SubmitrTxRef),validElement(TxId),validElement(RjctnId))|

