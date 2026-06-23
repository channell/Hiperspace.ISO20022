# tsmt.006.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 {
        # ReqForActn  : ISO20022.Tsmt006001.PendingActivity2
        # Initr  : ISO20022.Tsmt006001.BICIdentification1
        # AccptdAmdmntNb  : ISO20022.Tsmt006001.Count1
        # DltaRptRef  : ISO20022.Tsmt006001.MessageIdentification1
        # UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt006001.DocumentIdentification5~
        # TxSts  : ISO20022.Tsmt006001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt006001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt006001.SimpleIdentificationInformation
        # NtfctnId  : ISO20022.Tsmt006001.MessageIdentification1
    }
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.PendingActivity2
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.BICIdentification1
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.Count1
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.MessageIdentification1
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.DocumentIdentification5
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.TransactionStatus4
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.DocumentIdentification3
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.SimpleIdentificationInformation
    ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03 *-- ISO20022.Tsmt006001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt006001.AmendmentAcceptanceNotificationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt006001.PendingActivity2||XmlElement()||
|#|Initr|ISO20022.Tsmt006001.BICIdentification1||XmlElement()||
|#|AccptdAmdmntNb|ISO20022.Tsmt006001.Count1||XmlElement()||
|#|DltaRptRef|ISO20022.Tsmt006001.MessageIdentification1||XmlElement()||
|#|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt006001.DocumentIdentification5>||XmlElement()||
|#|TxSts|ISO20022.Tsmt006001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt006001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt006001.SimpleIdentificationInformation||XmlElement()||
|#|NtfctnId|ISO20022.Tsmt006001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validElement(Initr),validElement(AccptdAmdmntNb),validElement(DltaRptRef),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(NtfctnId))|

