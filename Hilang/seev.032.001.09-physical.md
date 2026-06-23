# seev.032.001.09-physical
```mermaid
classDiagram
    class ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev032001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev032001.CorporateActionNarrative10
        # EvtPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev032001.EventProcessingStatus7Choice~
        # CorpActnGnlInf  : ISO20022.Seev032001.CorporateActionGeneralInformation182
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev032001.DocumentIdentification33~
        # NtfctnId  : ISO20022.Seev032001.DocumentIdentification9
    }
    ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 *-- ISO20022.Seev032001.SupplementaryData1
    ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 *-- ISO20022.Seev032001.CorporateActionNarrative10
    ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 *-- ISO20022.Seev032001.EventProcessingStatus7Choice
    ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 *-- ISO20022.Seev032001.CorporateActionGeneralInformation182
    ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 *-- ISO20022.Seev032001.DocumentIdentification33
    ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09 *-- ISO20022.Seev032001.DocumentIdentification9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev032001.CorporateActionEventProcessingStatusAdviceV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev032001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev032001.CorporateActionNarrative10||XmlElement()||
|#|EvtPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev032001.EventProcessingStatus7Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev032001.CorporateActionGeneralInformation182||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev032001.DocumentIdentification33>||XmlElement()||
|#|NtfctnId|ISO20022.Seev032001.DocumentIdentification9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validRequired("""EvtPrcgSts""",EvtPrcgSts),validList("""EvtPrcgSts""",EvtPrcgSts),validElement(EvtPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(NtfctnId))|

