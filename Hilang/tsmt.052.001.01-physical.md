# tsmt.052.001.01-physical
```mermaid
classDiagram
    class ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 {
        # ReqForActn  : ISO20022.Tsmt052001.PendingActivity2
        # RjctnRsn  : ISO20022.Tsmt052001.Reason2
        # Initr  : ISO20022.Tsmt052001.BICIdentification1
        # UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt052001.DocumentIdentification5~
        # TxSts  : ISO20022.Tsmt052001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt052001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt052001.SimpleIdentificationInformation
        # NtfctnId  : ISO20022.Tsmt052001.MessageIdentification1
    }
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.PendingActivity2
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.Reason2
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.BICIdentification1
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.DocumentIdentification5
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.TransactionStatus4
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.DocumentIdentification3
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.SimpleIdentificationInformation
    ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01 *-- ISO20022.Tsmt052001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt052001.RoleAndBaselineRejectionNotificationV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt052001.PendingActivity2||XmlElement()||
|#|RjctnRsn|ISO20022.Tsmt052001.Reason2||XmlElement()||
|#|Initr|ISO20022.Tsmt052001.BICIdentification1||XmlElement()||
|#|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt052001.DocumentIdentification5>||XmlElement()||
|#|TxSts|ISO20022.Tsmt052001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt052001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt052001.SimpleIdentificationInformation||XmlElement()||
|#|NtfctnId|ISO20022.Tsmt052001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validElement(RjctnRsn),validElement(Initr),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(NtfctnId))|

