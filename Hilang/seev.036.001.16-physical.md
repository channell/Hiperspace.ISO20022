# seev.036.001.16-physical
```mermaid
classDiagram
    class ISO20022.Seev036001.CorporateActionMovementConfirmationV16 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev036001.SupplementaryData1~
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev036001.PartyIdentification120Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev036001.PartyIdentification120Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev036001.PartyIdentification120Choice~
        # AddtlInf  : ISO20022.Seev036001.CorporateActionNarrative31
        # CorpActnConfDtls  : ISO20022.Seev036001.CorporateActionOption233
        # CorpActnDtls  : ISO20022.Seev036001.CorporateAction85
        # AcctDtls  : ISO20022.Seev036001.AccountAndBalance58
        # CorpActnGnlInf  : ISO20022.Seev036001.CorporateActionGeneralInformation179
        # TxId  : ISO20022.Seev036001.TransactionIdentification15
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev036001.CorporateActionEventReference3~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev036001.DocumentIdentification32~
        # InstrId  : ISO20022.Seev036001.DocumentIdentification9
        # MvmntPrlimryAdvcId  : ISO20022.Seev036001.DocumentIdentification31
        # NtfctnId  : ISO20022.Seev036001.DocumentIdentification31
        # MvmntConfId  : String
        # Pgntn  : ISO20022.Seev036001.Pagination1
    }
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.SupplementaryData1
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.PartyIdentification120Choice
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.PartyIdentification120Choice
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.PartyIdentification120Choice
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.CorporateActionNarrative31
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.CorporateActionOption233
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.CorporateAction85
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.AccountAndBalance58
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.CorporateActionGeneralInformation179
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.TransactionIdentification15
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.CorporateActionEventReference3
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.DocumentIdentification32
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.DocumentIdentification9
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.DocumentIdentification31
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.DocumentIdentification31
    ISO20022.Seev036001.CorporateActionMovementConfirmationV16 *-- ISO20022.Seev036001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev036001.CorporateActionMovementConfirmationV16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev036001.SupplementaryData1>||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev036001.PartyIdentification120Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev036001.PartyIdentification120Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev036001.PartyIdentification120Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev036001.CorporateActionNarrative31||XmlElement()||
|#|CorpActnConfDtls|ISO20022.Seev036001.CorporateActionOption233||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev036001.CorporateAction85||XmlElement()||
|#|AcctDtls|ISO20022.Seev036001.AccountAndBalance58||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev036001.CorporateActionGeneralInformation179||XmlElement()||
|#|TxId|ISO20022.Seev036001.TransactionIdentification15||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev036001.CorporateActionEventReference3>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev036001.DocumentIdentification32>||XmlElement()||
|#|InstrId|ISO20022.Seev036001.DocumentIdentification9||XmlElement()||
|#|MvmntPrlimryAdvcId|ISO20022.Seev036001.DocumentIdentification31||XmlElement()||
|#|NtfctnId|ISO20022.Seev036001.DocumentIdentification31||XmlElement()||
|#|MvmntConfId|String||XmlElement()||
|#|Pgntn|ISO20022.Seev036001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validElement(CorpActnConfDtls),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(TxId),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId),validElement(MvmntPrlimryAdvcId),validElement(NtfctnId),validElement(Pgntn))|

