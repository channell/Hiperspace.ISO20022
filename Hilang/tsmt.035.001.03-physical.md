# tsmt.035.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt035001.StatusExtensionRequestV03 {
        # StsToBeXtnded  : ISO20022.Tsmt035001.TransactionStatus5
        # SubmitrTxRef  : ISO20022.Tsmt035001.SimpleIdentificationInformation
        # TxId  : ISO20022.Tsmt035001.SimpleIdentificationInformation
        # ReqId  : ISO20022.Tsmt035001.MessageIdentification1
    }
    ISO20022.Tsmt035001.StatusExtensionRequestV03 *-- ISO20022.Tsmt035001.TransactionStatus5
    ISO20022.Tsmt035001.StatusExtensionRequestV03 *-- ISO20022.Tsmt035001.SimpleIdentificationInformation
    ISO20022.Tsmt035001.StatusExtensionRequestV03 *-- ISO20022.Tsmt035001.SimpleIdentificationInformation
    ISO20022.Tsmt035001.StatusExtensionRequestV03 *-- ISO20022.Tsmt035001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt035001.StatusExtensionRequestV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|StsToBeXtnded|ISO20022.Tsmt035001.TransactionStatus5||XmlElement()||
|#|SubmitrTxRef|ISO20022.Tsmt035001.SimpleIdentificationInformation||XmlElement()||
|#|TxId|ISO20022.Tsmt035001.SimpleIdentificationInformation||XmlElement()||
|#|ReqId|ISO20022.Tsmt035001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(StsToBeXtnded),validElement(SubmitrTxRef),validElement(TxId),validElement(ReqId))|

