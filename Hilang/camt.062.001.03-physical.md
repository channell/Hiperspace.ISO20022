# camt.062.001.03-physical
```mermaid
classDiagram
    class ISO20022.Camt062001.PayInScheduleV03 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Camt062001.SupplementaryData1~
        # PayInFctrs  : ISO20022.Camt062001.PayInFactors1
        # PayInSchdlItm  : global::System.Collections.Generic.List~ISO20022.Camt062001.PayInScheduleItems1~
        # PayInSchdlLngBal  : global::System.Collections.Generic.List~ISO20022.Camt062001.BalanceStatus2~
        # RptData  : ISO20022.Camt062001.ReportData4
        # PtyId  : ISO20022.Camt062001.PartyIdentification73Choice
    }
    ISO20022.Camt062001.PayInScheduleV03 *-- ISO20022.Camt062001.SupplementaryData1
    ISO20022.Camt062001.PayInScheduleV03 *-- ISO20022.Camt062001.PayInFactors1
    ISO20022.Camt062001.PayInScheduleV03 *-- ISO20022.Camt062001.PayInScheduleItems1
    ISO20022.Camt062001.PayInScheduleV03 *-- ISO20022.Camt062001.BalanceStatus2
    ISO20022.Camt062001.PayInScheduleV03 *-- ISO20022.Camt062001.ReportData4
    ISO20022.Camt062001.PayInScheduleV03 *-- ISO20022.Camt062001.PartyIdentification73Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Camt062001.PayInScheduleV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Camt062001.SupplementaryData1>||XmlElement()||
|#|PayInFctrs|ISO20022.Camt062001.PayInFactors1||XmlElement()||
|#|PayInSchdlItm|global::System.Collections.Generic.List<ISO20022.Camt062001.PayInScheduleItems1>||XmlElement()||
|#|PayInSchdlLngBal|global::System.Collections.Generic.List<ISO20022.Camt062001.BalanceStatus2>||XmlElement()||
|#|RptData|ISO20022.Camt062001.ReportData4||XmlElement()||
|#|PtyId|ISO20022.Camt062001.PartyIdentification73Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PayInFctrs),validList("""PayInSchdlItm""",PayInSchdlItm),validElement(PayInSchdlItm),validList("""PayInSchdlLngBal""",PayInSchdlLngBal),validElement(PayInSchdlLngBal),validElement(RptData),validElement(PtyId))|

