# seev.032.002.09-physical
```mermaid
classDiagram
    class ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev032002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev032002.CorporateActionNarrative19
        # EvtPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev032002.EventProcessingStatus8Choice~
        # CorpActnGnlInf  : ISO20022.Seev032002.CorporateActionGeneralInformation185
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev032002.DocumentIdentification34~
        # NtfctnId  : ISO20022.Seev032002.DocumentIdentification17
    }
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.SupplementaryData1
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.CorporateActionNarrative19
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.EventProcessingStatus8Choice
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.CorporateActionGeneralInformation185
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.DocumentIdentification34
    ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09 *-- ISO20022.Seev032002.DocumentIdentification17
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev032002.CorporateActionEventProcessingStatusAdvice002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev032002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev032002.CorporateActionNarrative19||XmlElement()||
|#|EvtPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev032002.EventProcessingStatus8Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev032002.CorporateActionGeneralInformation185||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev032002.DocumentIdentification34>||XmlElement()||
|#|NtfctnId|ISO20022.Seev032002.DocumentIdentification17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validRequired("""EvtPrcgSts""",EvtPrcgSts),validList("""EvtPrcgSts""",EvtPrcgSts),validElement(EvtPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(NtfctnId))|

