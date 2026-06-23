# tsmt.015.001.03-physical
```mermaid
classDiagram
    class ISO20022.Tsmt015001.DeltaReportV03 {
        # ReqForActn  : ISO20022.Tsmt015001.PendingActivity2
        # UpdtdElmt  : global::System.Collections.Generic.List~ISO20022.Tsmt015001.ComparisonResult2~
        # SubmitrPropsdBaselnRef  : ISO20022.Tsmt015001.DocumentIdentification1
        # SellrBk  : ISO20022.Tsmt015001.BICIdentification1
        # BuyrBk  : ISO20022.Tsmt015001.BICIdentification1
        # Sellr  : ISO20022.Tsmt015001.PartyIdentification26
        # Buyr  : ISO20022.Tsmt015001.PartyIdentification26
        # UsrTxRef  : global::System.Collections.Generic.List~ISO20022.Tsmt015001.DocumentIdentification5~
        # AmdmntNb  : ISO20022.Tsmt015001.Count1
        # TxSts  : ISO20022.Tsmt015001.TransactionStatus4
        # EstblishdBaselnId  : ISO20022.Tsmt015001.DocumentIdentification3
        # TxId  : ISO20022.Tsmt015001.SimpleIdentificationInformation
        # RptId  : ISO20022.Tsmt015001.MessageIdentification1
    }
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.PendingActivity2
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.ComparisonResult2
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.DocumentIdentification1
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.BICIdentification1
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.BICIdentification1
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.PartyIdentification26
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.PartyIdentification26
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.DocumentIdentification5
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.Count1
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.TransactionStatus4
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.DocumentIdentification3
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.SimpleIdentificationInformation
    ISO20022.Tsmt015001.DeltaReportV03 *-- ISO20022.Tsmt015001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Tsmt015001.DeltaReportV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|ReqForActn|ISO20022.Tsmt015001.PendingActivity2||XmlElement()||
|#|UpdtdElmt|global::System.Collections.Generic.List<ISO20022.Tsmt015001.ComparisonResult2>||XmlElement()||
|#|SubmitrPropsdBaselnRef|ISO20022.Tsmt015001.DocumentIdentification1||XmlElement()||
|#|SellrBk|ISO20022.Tsmt015001.BICIdentification1||XmlElement()||
|#|BuyrBk|ISO20022.Tsmt015001.BICIdentification1||XmlElement()||
|#|Sellr|ISO20022.Tsmt015001.PartyIdentification26||XmlElement()||
|#|Buyr|ISO20022.Tsmt015001.PartyIdentification26||XmlElement()||
|#|UsrTxRef|global::System.Collections.Generic.List<ISO20022.Tsmt015001.DocumentIdentification5>||XmlElement()||
|#|AmdmntNb|ISO20022.Tsmt015001.Count1||XmlElement()||
|#|TxSts|ISO20022.Tsmt015001.TransactionStatus4||XmlElement()||
|#|EstblishdBaselnId|ISO20022.Tsmt015001.DocumentIdentification3||XmlElement()||
|#|TxId|ISO20022.Tsmt015001.SimpleIdentificationInformation||XmlElement()||
|#|RptId|ISO20022.Tsmt015001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(ReqForActn),validRequired("""UpdtdElmt""",UpdtdElmt),validList("""UpdtdElmt""",UpdtdElmt),validElement(UpdtdElmt),validElement(SubmitrPropsdBaselnRef),validElement(SellrBk),validElement(BuyrBk),validElement(Sellr),validElement(Buyr),validList("""UsrTxRef""",UsrTxRef),validListMax("""UsrTxRef""",UsrTxRef,2),validElement(UsrTxRef),validElement(AmdmntNb),validElement(TxSts),validElement(EstblishdBaselnId),validElement(TxId),validElement(RptId))|

