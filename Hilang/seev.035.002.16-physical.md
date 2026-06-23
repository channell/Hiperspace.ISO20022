# seev.035.002.16-physical
```mermaid
classDiagram
    class ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev035002.SupplementaryData1~
        # TrfAgt  : ISO20022.Seev035002.PartyIdentification151Choice
        # Offerr  : global::System.Collections.Generic.List~ISO20022.Seev035002.PartyIdentification151Choice~
        # Issr  : ISO20022.Seev035002.PartyIdentification151Choice
        # InfAgt  : ISO20022.Seev035002.PartyIdentification137Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev035002.PartyIdentification137Choice~
        # DrpAgt  : ISO20022.Seev035002.PartyIdentification137Choice
        # PhysSctiesAgt  : ISO20022.Seev035002.PartyIdentification137Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev035002.PartyIdentification137Choice~
        # Regar  : ISO20022.Seev035002.PartyIdentification137Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev035002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev035002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev035002.PartyIdentification151Choice~
        # AddtlInf  : ISO20022.Seev035002.CorporateActionNarrative62
        # CorpActnMvmntDtls  : global::System.Collections.Generic.List~ISO20022.Seev035002.CorporateActionOption245~
        # CorpActnDtls  : ISO20022.Seev035002.CorporateAction77
        # AcctDtls  : ISO20022.Seev035002.AccountIdentification76Choice
        # CorpActnGnlInf  : ISO20022.Seev035002.CorporateActionGeneralInformation192
        # RvslRsn  : ISO20022.Seev035002.CorporateActionReversalReason9
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev035002.CorporateActionEventReference4~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev035002.DocumentIdentification38~
        # InstrId  : ISO20022.Seev035002.DocumentIdentification17
        # MvmntConfId  : ISO20022.Seev035002.DocumentIdentification37
        # NtfctnId  : ISO20022.Seev035002.DocumentIdentification37
        # PrvsMvmntPrlimryAdvcId  : ISO20022.Seev035002.DocumentIdentification37
        # MvmntPrlimryAdvcGnlInf  : ISO20022.Seev035002.CorporateActionPreliminaryAdviceType5
        # Pgntn  : ISO20022.Seev035002.Pagination1
    }
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.SupplementaryData1
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification151Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification151Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification151Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification137Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.PartyIdentification151Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateActionNarrative62
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateActionOption245
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateAction77
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.AccountIdentification76Choice
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateActionGeneralInformation192
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateActionReversalReason9
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateActionEventReference4
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.DocumentIdentification38
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.DocumentIdentification17
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.DocumentIdentification37
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.DocumentIdentification37
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.DocumentIdentification37
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.CorporateActionPreliminaryAdviceType5
    ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16 *-- ISO20022.Seev035002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev035002.CorporateActionMovementPreliminaryAdvice002V16


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev035002.SupplementaryData1>||XmlElement()||
|#|TrfAgt|ISO20022.Seev035002.PartyIdentification151Choice||XmlElement()||
|#|Offerr|global::System.Collections.Generic.List<ISO20022.Seev035002.PartyIdentification151Choice>||XmlElement()||
|#|Issr|ISO20022.Seev035002.PartyIdentification151Choice||XmlElement()||
|#|InfAgt|ISO20022.Seev035002.PartyIdentification137Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev035002.PartyIdentification137Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev035002.PartyIdentification137Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev035002.PartyIdentification137Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev035002.PartyIdentification137Choice>||XmlElement()||
|#|Regar|ISO20022.Seev035002.PartyIdentification137Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev035002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev035002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev035002.PartyIdentification151Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev035002.CorporateActionNarrative62||XmlElement()||
|#|CorpActnMvmntDtls|global::System.Collections.Generic.List<ISO20022.Seev035002.CorporateActionOption245>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev035002.CorporateAction77||XmlElement()||
|#|AcctDtls|ISO20022.Seev035002.AccountIdentification76Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev035002.CorporateActionGeneralInformation192||XmlElement()||
|#|RvslRsn|ISO20022.Seev035002.CorporateActionReversalReason9||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev035002.CorporateActionEventReference4>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev035002.DocumentIdentification38>||XmlElement()||
|#|InstrId|ISO20022.Seev035002.DocumentIdentification17||XmlElement()||
|#|MvmntConfId|ISO20022.Seev035002.DocumentIdentification37||XmlElement()||
|#|NtfctnId|ISO20022.Seev035002.DocumentIdentification37||XmlElement()||
|#|PrvsMvmntPrlimryAdvcId|ISO20022.Seev035002.DocumentIdentification37||XmlElement()||
|#|MvmntPrlimryAdvcGnlInf|ISO20022.Seev035002.CorporateActionPreliminaryAdviceType5||XmlElement()||
|#|Pgntn|ISO20022.Seev035002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TrfAgt),validList("""Offerr""",Offerr),validElement(Offerr),validElement(Issr),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validList("""CorpActnMvmntDtls""",CorpActnMvmntDtls),validElement(CorpActnMvmntDtls),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(RvslRsn),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId),validElement(MvmntConfId),validElement(NtfctnId),validElement(PrvsMvmntPrlimryAdvcId),validElement(MvmntPrlimryAdvcGnlInf),validElement(Pgntn))|

