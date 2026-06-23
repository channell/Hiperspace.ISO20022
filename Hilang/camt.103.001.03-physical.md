# camt.103.001.03-physical
```mermaid
classDiagram
    class ISO20022.Camt103001.CreateReservationV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt103001.SupplementaryData1~
        # ValSet  : ISO20022.Camt103001.Reservation4
        # RsvatnId  : ISO20022.Camt103001.ReservationIdentification4
        # MsgHdr  : ISO20022.Camt103001.MessageHeader1
    }
    ISO20022.Camt103001.CreateReservationV03 *-- ISO20022.Camt103001.SupplementaryData1
    ISO20022.Camt103001.CreateReservationV03 *-- ISO20022.Camt103001.Reservation4
    ISO20022.Camt103001.CreateReservationV03 *-- ISO20022.Camt103001.ReservationIdentification4
    ISO20022.Camt103001.CreateReservationV03 *-- ISO20022.Camt103001.MessageHeader1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt103001.CreateReservationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt103001.SupplementaryData1>||XmlElement()||
|#|ValSet|ISO20022.Camt103001.Reservation4||XmlElement()||
|#|RsvatnId|ISO20022.Camt103001.ReservationIdentification4||XmlElement()||
|#|MsgHdr|ISO20022.Camt103001.MessageHeader1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(ValSet),validElement(RsvatnId),validElement(MsgHdr))|

