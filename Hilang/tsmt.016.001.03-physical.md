# tsmt.016.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt016001.ErrorReportV03 {
        # ReqForActn  : ISO20022.Tsmt016001.PendingActivity2
        # ErrDesc  : global::System.Collections.Generic.List~ISO20022.Tsmt016001.ValidationResult3~
        # NbOfErrs  : ISO20022.Tsmt016001.Count1
        # RjctdMsgRef  : ISO20022.Tsmt016001.MessageIdentification1
        # UsrTxRef  : ISO20022.Tsmt016001.DocumentIdentification5
        # TxSts  : ISO20022.Tsmt016001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt016001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt016001.SimpleIdentificationInformation
        # RptId  : ISO20022.Tsmt016001.MessageIdentification1
    }
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.PendingActivity2
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.ValidationResult3
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.Count1
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.MessageIdentification1
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.DocumentIdentification5
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.TransactionStatus4
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.DocumentIdentification3
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.SimpleIdentificationInformation
    ISO20022.Tsmt016001.ErrorReportV03 *-- ISO20022.Tsmt016001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt016001.ErrorReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt016001.PendingActivity2||XmlElement()||
|#|ErrDesc|global::System.Collections.Generic.List<ISO20022.Tsmt016001.ValidationResult3>||XmlElement()||
|#|NbOfErrs|ISO20022.Tsmt016001.Count1||XmlElement()||
|#|RjctdMsgRef|ISO20022.Tsmt016001.MessageIdentification1||XmlElement()||
|#|UsrTxRef|ISO20022.Tsmt016001.DocumentIdentification5||XmlElement()||
|#|TxSts|ISO20022.Tsmt016001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt016001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt016001.SimpleIdentificationInformation||XmlElement()||
|#|RptId|ISO20022.Tsmt016001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validRequired("""ErrDesc""",ErrDesc),validList("""ErrDesc""",ErrDesc),validElement(ErrDesc),validElement(NbOfErrs),validElement(RjctdMsgRef),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(RptId))|

