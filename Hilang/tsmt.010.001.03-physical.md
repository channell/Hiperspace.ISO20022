# tsmt.010.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt010001.BaselineMatchReportV03 {
        # ReqForActn  : ISO20022.Tsmt010001.PendingActivity2
        # Rpt  : ISO20022.Tsmt010001.MisMatchReport3
        # CmpardDocRef  : global::System.Collections.Generic.List~ISO20022.Tsmt010001.DocumentIdentification4~
        # BaselnEstblishmtTrils  : ISO20022.Tsmt010001.Limit1
        # SellrBk  : ISO20022.Tsmt010001.BICIdentification1
        # BuyrBk  : ISO20022.Tsmt010001.BICIdentification1
        # Sellr  : ISO20022.Tsmt010001.PartyIdentification26
        # Buyr  : ISO20022.Tsmt010001.PartyIdentification26
        # UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt010001.DocumentIdentification5~
        # TxSts  : ISO20022.Tsmt010001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt010001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt010001.SimpleIdentificationInformation
        # RptId  : ISO20022.Tsmt010001.MessageIdentification1
    }
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.PendingActivity2
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.MisMatchReport3
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.DocumentIdentification4
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.Limit1
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.BICIdentification1
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.BICIdentification1
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.PartyIdentification26
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.PartyIdentification26
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.DocumentIdentification5
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.TransactionStatus4
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.DocumentIdentification3
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.SimpleIdentificationInformation
    ISO20022.Tsmt010001.BaselineMatchReportV03 *-- ISO20022.Tsmt010001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt010001.BaselineMatchReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt010001.PendingActivity2||XmlElement()||
|#|Rpt|ISO20022.Tsmt010001.MisMatchReport3||XmlElement()||
|#|CmpardDocRef|global::System.Collections.Generic.List<ISO20022.Tsmt010001.DocumentIdentification4>||XmlElement()||
|#|BaselnEstblishmtTrils|ISO20022.Tsmt010001.Limit1||XmlElement()||
|#|SellrBk|ISO20022.Tsmt010001.BICIdentification1||XmlElement()||
|#|BuyrBk|ISO20022.Tsmt010001.BICIdentification1||XmlElement()||
|#|Sellr|ISO20022.Tsmt010001.PartyIdentification26||XmlElement()||
|#|Buyr|ISO20022.Tsmt010001.PartyIdentification26||XmlElement()||
|#|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt010001.DocumentIdentification5>||XmlElement()||
|#|TxSts|ISO20022.Tsmt010001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt010001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt010001.SimpleIdentificationInformation||XmlElement()||
|#|RptId|ISO20022.Tsmt010001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validElement(Rpt),validList("""CmpardDocRef""",CmpardDocRef),validListMin("""CmpardDocRef""",CmpardDocRef,2),validListMax("""CmpardDocRef""",CmpardDocRef,2),validElement(CmpardDocRef),validElement(BaselnEstblishmtTrils),validElement(SellrBk),validElement(BuyrBk),validElement(Sellr),validElement(Buyr),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(RptId))|

