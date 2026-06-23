# reda.074.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01 {
        # SplmtryData  : ISO20022.Reda074001.SupplementaryData1
        # ReqDtls  : ISO20022.Reda074001.RequestDetails28
        # CollSd  : String
        # ClntPtyA  : ISO20022.Reda074001.PartyIdentification232
        # PtyA  : ISO20022.Reda074001.PartyIdentification232
        # RmvlReqId  : String
        # Pgntn  : ISO20022.Reda074001.Pagination1
    }
    ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01 *-- ISO20022.Reda074001.SupplementaryData1
    ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01 *-- ISO20022.Reda074001.RequestDetails28
    ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01 *-- ISO20022.Reda074001.PartyIdentification232
    ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01 *-- ISO20022.Reda074001.PartyIdentification232
    ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01 *-- ISO20022.Reda074001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda074001.TripartyCollateralUnilateralRemovalRequestV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|ISO20022.Reda074001.SupplementaryData1||XmlElement()||
|#|ReqDtls|ISO20022.Reda074001.RequestDetails28||XmlElement()||
|#|CollSd|String||XmlElement()||
|#|ClntPtyA|ISO20022.Reda074001.PartyIdentification232||XmlElement()||
|#|PtyA|ISO20022.Reda074001.PartyIdentification232||XmlElement()||
|#|RmvlReqId|String||XmlElement()||
|#|Pgntn|ISO20022.Reda074001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SplmtryData),validElement(ReqDtls),validElement(ClntPtyA),validElement(PtyA),validElement(Pgntn))|

