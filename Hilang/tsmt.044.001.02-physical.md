# tsmt.044.001.02-physical
```mermaid
classDiagram
    class ISO20022.Tsmt044001.IntentToPayNotificationV02 {
        # InttToPay  : ISO20022.Tsmt044001.IntentToPay2
        # SellrBk  : ISO20022.Tsmt044001.BICIdentification1
        # BuyrBk  : ISO20022.Tsmt044001.BICIdentification1
        # SubmitrTxRef  : ISO20022.Tsmt044001.SimpleIdentificationInformation
        # TxId  : ISO20022.Tsmt044001.SimpleIdentificationInformation
        # NtfctnId  : ISO20022.Tsmt044001.MessageIdentification1
    }
    ISO20022.Tsmt044001.IntentToPayNotificationV02 *-- ISO20022.Tsmt044001.IntentToPay2
    ISO20022.Tsmt044001.IntentToPayNotificationV02 *-- ISO20022.Tsmt044001.BICIdentification1
    ISO20022.Tsmt044001.IntentToPayNotificationV02 *-- ISO20022.Tsmt044001.BICIdentification1
    ISO20022.Tsmt044001.IntentToPayNotificationV02 *-- ISO20022.Tsmt044001.SimpleIdentificationInformation
    ISO20022.Tsmt044001.IntentToPayNotificationV02 *-- ISO20022.Tsmt044001.SimpleIdentificationInformation
    ISO20022.Tsmt044001.IntentToPayNotificationV02 *-- ISO20022.Tsmt044001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt044001.IntentToPayNotificationV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|InttToPay|ISO20022.Tsmt044001.IntentToPay2||XmlElement()||
|#|SellrBk|ISO20022.Tsmt044001.BICIdentification1||XmlElement()||
|#|BuyrBk|ISO20022.Tsmt044001.BICIdentification1||XmlElement()||
|#|SubmitrTxRef|ISO20022.Tsmt044001.SimpleIdentificationInformation||XmlElement()||
|#|TxId|ISO20022.Tsmt044001.SimpleIdentificationInformation||XmlElement()||
|#|NtfctnId|ISO20022.Tsmt044001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(InttToPay),validElement(SellrBk),validElement(BuyrBk),validElement(SubmitrTxRef),validElement(TxId),validElement(NtfctnId))|

