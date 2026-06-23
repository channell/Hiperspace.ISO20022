# seev.037.002.16-physical
```mermaid
classDiagram
    class ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev037002.SupplementaryData1~
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev037002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev037002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev037002.PartyIdentification137Choice~
        # AddtlInf  : ISO20022.Seev037002.CorporateActionNarrative35
        # CorpActnConfDtls  : ISO20022.Seev037002.CorporateActionOption246
        # CorpActnDtls  : ISO20022.Seev037002.CorporateAction78
        # AcctDtls  : ISO20022.Seev037002.AccountAndBalance54
        # CorpActnGnlInf  : ISO20022.Seev037002.CorporateActionGeneralInformation193
        # TxId  : ISO20022.Seev037002.TransactionIdentification1
        # RvslRsn  : ISO20022.Seev037002.CorporateActionReversalReason10
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev037002.CorporateActionEventReference4~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev037002.DocumentIdentification38~
        # MvmntConfId  : ISO20022.Seev037002.DocumentIdentification37
    }
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.SupplementaryData1
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.PartyIdentification137Choice
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.PartyIdentification137Choice
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.PartyIdentification137Choice
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.CorporateActionNarrative35
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.CorporateActionOption246
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.CorporateAction78
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.AccountAndBalance54
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.CorporateActionGeneralInformation193
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.TransactionIdentification1
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.CorporateActionReversalReason10
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.CorporateActionEventReference4
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.DocumentIdentification38
    ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16 *-- ISO20022.Seev037002.DocumentIdentification37
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev037002.CorporateActionMovementReversalAdvice002V16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev037002.SupplementaryData1>||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev037002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev037002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev037002.PartyIdentification137Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev037002.CorporateActionNarrative35||XmlElement()||
|#|CorpActnConfDtls|ISO20022.Seev037002.CorporateActionOption246||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev037002.CorporateAction78||XmlElement()||
|#|AcctDtls|ISO20022.Seev037002.AccountAndBalance54||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev037002.CorporateActionGeneralInformation193||XmlElement()||
|#|TxId|ISO20022.Seev037002.TransactionIdentification1||XmlElement()||
|#|RvslRsn|ISO20022.Seev037002.CorporateActionReversalReason10||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev037002.CorporateActionEventReference4>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev037002.DocumentIdentification38>||XmlElement()||
|#|MvmntConfId|ISO20022.Seev037002.DocumentIdentification37||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validElement(CorpActnConfDtls),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(TxId),validElement(RvslRsn),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(MvmntConfId))|

