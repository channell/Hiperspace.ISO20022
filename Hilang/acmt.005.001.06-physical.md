# acmt.005.001.06-physical
```mermaid
classDiagram
    class ISO20022.Acmt005001.RequestForAccountManagementStatusReportV06 {
        # MsgId  : ISO20022.Acmt005001.MessageIdentification1
        + ReqDtls  : ISO20022.Acmt005001.AccountManagementMessageReference5
    }
    ISO20022.Acmt005001.RequestForAccountManagementStatusReportV06 *-- ISO20022.Acmt005001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt005001.RequestForAccountManagementStatusReportV06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt005001.MessageIdentification1||XmlElement()||
|+|ReqDtls|ISO20022.Acmt005001.AccountManagementMessageReference5||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqDtls),validElement(MsgId))|

