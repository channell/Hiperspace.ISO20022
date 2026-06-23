# seev.036.002.16-physical
```mermaid
classDiagram
    class ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev036002.SupplementaryData1~
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev036002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev036002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev036002.PartyIdentification137Choice~
        # AddtlInf  : ISO20022.Seev036002.CorporateActionNarrative35
        # CorpActnConfDtls  : ISO20022.Seev036002.CorporateActionOption244
        # CorpActnDtls  : ISO20022.Seev036002.CorporateAction86
        # AcctDtls  : ISO20022.Seev036002.AccountAndBalance63
        # CorpActnGnlInf  : ISO20022.Seev036002.CorporateActionGeneralInformation190
        # TxId  : ISO20022.Seev036002.TransactionIdentification1
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev036002.CorporateActionEventReference4~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev036002.DocumentIdentification38~
        # InstrId  : ISO20022.Seev036002.DocumentIdentification17
        # MvmntPrlimryAdvcId  : ISO20022.Seev036002.DocumentIdentification37
        # NtfctnId  : ISO20022.Seev036002.DocumentIdentification37
        # MvmntConfId  : String
        # Pgntn  : ISO20022.Seev036002.Pagination1
    }
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.SupplementaryData1
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.PartyIdentification137Choice
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.PartyIdentification137Choice
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.PartyIdentification137Choice
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.CorporateActionNarrative35
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.CorporateActionOption244
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.CorporateAction86
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.AccountAndBalance63
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.CorporateActionGeneralInformation190
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.TransactionIdentification1
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.CorporateActionEventReference4
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.DocumentIdentification38
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.DocumentIdentification17
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.DocumentIdentification37
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.DocumentIdentification37
    ISO20022.Seev036002.CorporateActionMovementConfirmation002V16 *-- ISO20022.Seev036002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev036002.CorporateActionMovementConfirmation002V16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev036002.SupplementaryData1>||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev036002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev036002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev036002.PartyIdentification137Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev036002.CorporateActionNarrative35||XmlElement()||
|#|CorpActnConfDtls|ISO20022.Seev036002.CorporateActionOption244||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev036002.CorporateAction86||XmlElement()||
|#|AcctDtls|ISO20022.Seev036002.AccountAndBalance63||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev036002.CorporateActionGeneralInformation190||XmlElement()||
|#|TxId|ISO20022.Seev036002.TransactionIdentification1||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev036002.CorporateActionEventReference4>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev036002.DocumentIdentification38>||XmlElement()||
|#|InstrId|ISO20022.Seev036002.DocumentIdentification17||XmlElement()||
|#|MvmntPrlimryAdvcId|ISO20022.Seev036002.DocumentIdentification37||XmlElement()||
|#|NtfctnId|ISO20022.Seev036002.DocumentIdentification37||XmlElement()||
|#|MvmntConfId|String||XmlElement()||
|#|Pgntn|ISO20022.Seev036002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validElement(CorpActnConfDtls),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(TxId),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId),validElement(MvmntPrlimryAdvcId),validElement(NtfctnId),validPattern("""MvmntConfId""",MvmntConfId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(Pgntn))|

