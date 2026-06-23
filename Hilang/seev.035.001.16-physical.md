# seev.035.001.16-physical
```mermaid
classDiagram
    class ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev035001.SupplementaryData1~
        # TrfAgt  : ISO20022.Seev035001.PartyIdentification129Choice
        # Offerr  : global::System.Collections.Generic.List~ISO20022.Seev035001.PartyIdentification129Choice~
        # Issr  : ISO20022.Seev035001.PartyIdentification129Choice
        # InfAgt  : ISO20022.Seev035001.PartyIdentification120Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev035001.PartyIdentification120Choice~
        # DrpAgt  : ISO20022.Seev035001.PartyIdentification120Choice
        # PhysSctiesAgt  : ISO20022.Seev035001.PartyIdentification120Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev035001.PartyIdentification120Choice~
        # Regar  : ISO20022.Seev035001.PartyIdentification120Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev035001.PartyIdentification120Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev035001.PartyIdentification120Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev035001.PartyIdentification129Choice~
        # AddtlInf  : ISO20022.Seev035001.CorporateActionNarrative56
        # CorpActnMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev035001.CorporateActionOption232~
        # CorpActnDtls  : ISO20022.Seev035001.CorporateAction69
        # AcctDtls  : ISO20022.Seev035001.AccountIdentification70Choice
        # CorpActnGnlInf  : ISO20022.Seev035001.CorporateActionGeneralInformation178
        # RvslRsn  : ISO20022.Seev035001.CorporateActionReversalReason8
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev035001.CorporateActionEventReference3~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev035001.DocumentIdentification32~
        # InstrId  : ISO20022.Seev035001.DocumentIdentification9
        # MvmntConfId  : ISO20022.Seev035001.DocumentIdentification31
        # NtfctnId  : ISO20022.Seev035001.DocumentIdentification31
        # PrvsMvmntPrlimryAdvcId  : ISO20022.Seev035001.DocumentIdentification31
        # MvmntPrlimryAdvcGnlInf  : ISO20022.Seev035001.CorporateActionPreliminaryAdviceType4
        # Pgntn  : ISO20022.Seev035001.Pagination1
    }
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.SupplementaryData1
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification129Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification129Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification129Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification120Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.PartyIdentification129Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateActionNarrative56
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateActionOption232
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateAction69
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.AccountIdentification70Choice
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateActionGeneralInformation178
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateActionReversalReason8
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateActionEventReference3
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.DocumentIdentification32
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.DocumentIdentification9
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.DocumentIdentification31
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.DocumentIdentification31
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.DocumentIdentification31
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.CorporateActionPreliminaryAdviceType4
    ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16 *-- ISO20022.Seev035001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev035001.CorporateActionMovementPreliminaryAdviceV16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev035001.SupplementaryData1>||XmlElement()||
|#|TrfAgt|ISO20022.Seev035001.PartyIdentification129Choice||XmlElement()||
|#|Offerr|global::System.Collections.Generic.List<ISO20022.Seev035001.PartyIdentification129Choice>||XmlElement()||
|#|Issr|ISO20022.Seev035001.PartyIdentification129Choice||XmlElement()||
|#|InfAgt|ISO20022.Seev035001.PartyIdentification120Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev035001.PartyIdentification120Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev035001.PartyIdentification120Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev035001.PartyIdentification120Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev035001.PartyIdentification120Choice>||XmlElement()||
|#|Regar|ISO20022.Seev035001.PartyIdentification120Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev035001.PartyIdentification120Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev035001.PartyIdentification120Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev035001.PartyIdentification129Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev035001.CorporateActionNarrative56||XmlElement()||
|#|CorpActnMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev035001.CorporateActionOption232>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev035001.CorporateAction69||XmlElement()||
|#|AcctDtls|ISO20022.Seev035001.AccountIdentification70Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev035001.CorporateActionGeneralInformation178||XmlElement()||
|#|RvslRsn|ISO20022.Seev035001.CorporateActionReversalReason8||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev035001.CorporateActionEventReference3>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev035001.DocumentIdentification32>||XmlElement()||
|#|InstrId|ISO20022.Seev035001.DocumentIdentification9||XmlElement()||
|#|MvmntConfId|ISO20022.Seev035001.DocumentIdentification31||XmlElement()||
|#|NtfctnId|ISO20022.Seev035001.DocumentIdentification31||XmlElement()||
|#|PrvsMvmntPrlimryAdvcId|ISO20022.Seev035001.DocumentIdentification31||XmlElement()||
|#|MvmntPrlimryAdvcGnlInf|ISO20022.Seev035001.CorporateActionPreliminaryAdviceType4||XmlElement()||
|#|Pgntn|ISO20022.Seev035001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TrfAgt),validList("""Offerr""",Offerr),validElement(Offerr),validElement(Issr),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validList("""CorpActnMvmntDtls""",CorpActnMvmntDtls),validElement(CorpActnMvmntDtls),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(RvslRsn),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId),validElement(MvmntConfId),validElement(NtfctnId),validElement(PrvsMvmntPrlimryAdvcId),validElement(MvmntPrlimryAdvcGnlInf),validElement(Pgntn))|

