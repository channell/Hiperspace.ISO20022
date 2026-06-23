# tsmt.018.001.05-physical
```mermaid
classDiagram
    class ISO20022.Tsmt018001.FullPushThroughReportV05 {
        # ReqForActn  : ISO20022.Tsmt018001.PendingActivity2
        # OthrBkCtctPrsn  : global::System.Collections.Generic.List~ISO20022.Tsmt018001.ContactIdentification3~
        # SellrBkCtctPrsn  : global::System.Collections.Generic.List~ISO20022.Tsmt018001.ContactIdentification1~
        # BuyrBkCtctPrsn  : global::System.Collections.Generic.List~ISO20022.Tsmt018001.ContactIdentification1~
        # SellrCtctPrsn  : global::System.Collections.Generic.List~ISO20022.Tsmt018001.ContactIdentification1~
        # BuyrCtctPrsn  : global::System.Collections.Generic.List~ISO20022.Tsmt018001.ContactIdentification1~
        # PushdThrghBaseln  : ISO20022.Tsmt018001.Baseline5
        # RptPurp  : ISO20022.Tsmt018001.ReportType1
        # UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt018001.DocumentIdentification5~
        # TxSts  : ISO20022.Tsmt018001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt018001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt018001.SimpleIdentificationInformation
        # RptId  : ISO20022.Tsmt018001.MessageIdentification1
    }
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.PendingActivity2
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.ContactIdentification3
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.ContactIdentification1
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.ContactIdentification1
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.ContactIdentification1
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.ContactIdentification1
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.Baseline5
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.ReportType1
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.DocumentIdentification5
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.TransactionStatus4
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.DocumentIdentification3
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.SimpleIdentificationInformation
    ISO20022.Tsmt018001.FullPushThroughReportV05 *-- ISO20022.Tsmt018001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt018001.FullPushThroughReportV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt018001.PendingActivity2||XmlElement()||
|#|OthrBkCtctPrsn|global::System.Collections.Generic.List<ISO20022.Tsmt018001.ContactIdentification3>||XmlElement()||
|#|SellrBkCtctPrsn|global::System.Collections.Generic.List<ISO20022.Tsmt018001.ContactIdentification1>||XmlElement()||
|#|BuyrBkCtctPrsn|global::System.Collections.Generic.List<ISO20022.Tsmt018001.ContactIdentification1>||XmlElement()||
|#|SellrCtctPrsn|global::System.Collections.Generic.List<ISO20022.Tsmt018001.ContactIdentification1>||XmlElement()||
|#|BuyrCtctPrsn|global::System.Collections.Generic.List<ISO20022.Tsmt018001.ContactIdentification1>||XmlElement()||
|#|PushdThrghBaseln|ISO20022.Tsmt018001.Baseline5||XmlElement()||
|#|RptPurp|ISO20022.Tsmt018001.ReportType1||XmlElement()||
|#|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt018001.DocumentIdentification5>||XmlElement()||
|#|TxSts|ISO20022.Tsmt018001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt018001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt018001.SimpleIdentificationInformation||XmlElement()||
|#|RptId|ISO20022.Tsmt018001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validList("""OthrBkCtctPrsn""",OthrBkCtctPrsn),validElement(OthrBkCtctPrsn),validList("""SellrBkCtctPrsn""",SellrBkCtctPrsn),validElement(SellrBkCtctPrsn),validList("""BuyrBkCtctPrsn""",BuyrBkCtctPrsn),validElement(BuyrBkCtctPrsn),validList("""SellrCtctPrsn""",SellrCtctPrsn),validElement(SellrCtctPrsn),validList("""BuyrCtctPrsn""",BuyrCtctPrsn),validElement(BuyrCtctPrsn),validElement(PushdThrghBaseln),validElement(RptPurp),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(RptId))|

