# seev.037.001.16-physical
```mermaid
classDiagram
    class ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev037001.SupplementaryData1~
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev037001.PartyIdentification120Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev037001.PartyIdentification120Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev037001.PartyIdentification120Choice~
        # AddtlInf  : ISO20022.Seev037001.CorporateActionNarrative31
        # CorpActnConfDtls  : ISO20022.Seev037001.CorporateActionOption240
        # CorpActnDtls  : ISO20022.Seev037001.CorporateAction70
        # AcctDtls  : ISO20022.Seev037001.AccountAndBalance50
        # CorpActnGnlInf  : ISO20022.Seev037001.CorporateActionGeneralInformation179
        # TxId  : ISO20022.Seev037001.TransactionIdentification15
        # RvslRsn  : ISO20022.Seev037001.CorporateActionReversalReason8
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev037001.CorporateActionEventReference3~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev037001.DocumentIdentification32~
        # MvmntConfId  : ISO20022.Seev037001.DocumentIdentification31
    }
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.SupplementaryData1
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.PartyIdentification120Choice
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.PartyIdentification120Choice
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.PartyIdentification120Choice
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.CorporateActionNarrative31
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.CorporateActionOption240
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.CorporateAction70
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.AccountAndBalance50
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.CorporateActionGeneralInformation179
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.TransactionIdentification15
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.CorporateActionReversalReason8
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.CorporateActionEventReference3
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.DocumentIdentification32
    ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16 *-- ISO20022.Seev037001.DocumentIdentification31
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev037001.CorporateActionMovementReversalAdviceV16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev037001.SupplementaryData1>||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev037001.PartyIdentification120Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev037001.PartyIdentification120Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev037001.PartyIdentification120Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev037001.CorporateActionNarrative31||XmlElement()||
|#|CorpActnConfDtls|ISO20022.Seev037001.CorporateActionOption240||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev037001.CorporateAction70||XmlElement()||
|#|AcctDtls|ISO20022.Seev037001.AccountAndBalance50||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev037001.CorporateActionGeneralInformation179||XmlElement()||
|#|TxId|ISO20022.Seev037001.TransactionIdentification15||XmlElement()||
|#|RvslRsn|ISO20022.Seev037001.CorporateActionReversalReason8||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev037001.CorporateActionEventReference3>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev037001.DocumentIdentification32>||XmlElement()||
|#|MvmntConfId|ISO20022.Seev037001.DocumentIdentification31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validElement(CorpActnConfDtls),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(TxId),validElement(RvslRsn),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(MvmntConfId))|

