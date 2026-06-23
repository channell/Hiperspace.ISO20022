# caaa.012.001.13-physical
```mermaid
classDiagram
    class ISO20022.Caaa012001.AcceptorBatchTransferResponseV13 {
        # SctyTrlr  : ISO20022.Caaa012001.ContentInformationType37
        # BtchTrfRspn  : ISO20022.Caaa012001.CardPaymentBatchTransferResponse12
        # Hdr  : ISO20022.Caaa012001.Header56
    }
    ISO20022.Caaa012001.AcceptorBatchTransferResponseV13 *-- ISO20022.Caaa012001.ContentInformationType37
    ISO20022.Caaa012001.AcceptorBatchTransferResponseV13 *-- ISO20022.Caaa012001.CardPaymentBatchTransferResponse12
    ISO20022.Caaa012001.AcceptorBatchTransferResponseV13 *-- ISO20022.Caaa012001.Header56
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Caaa012001.AcceptorBatchTransferResponseV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SctyTrlr|ISO20022.Caaa012001.ContentInformationType37||XmlElement()||
|#|BtchTrfRspn|ISO20022.Caaa012001.CardPaymentBatchTransferResponse12||XmlElement()||
|#|Hdr|ISO20022.Caaa012001.Header56||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctyTrlr),validElement(BtchTrfRspn),validElement(Hdr))|

