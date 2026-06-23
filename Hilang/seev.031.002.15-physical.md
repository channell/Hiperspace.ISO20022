# seev.031.002.15-physical
```mermaid
classDiagram
    class ISO20022.Seev031002.CorporateActionNotification002V15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev031002.SupplementaryData1~
        # TrfAgt  : ISO20022.Seev031002.PartyIdentification151Choice
        # Offerr  : global::System.Collections.Generic.List~ISO20022.Seev031002.PartyIdentification151Choice~
        # Issr  : ISO20022.Seev031002.PartyIdentification151Choice
        # InfAgt  : ISO20022.Seev031002.PartyIdentification137Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev031002.PartyIdentification137Choice~
        # DrpAgt  : ISO20022.Seev031002.PartyIdentification137Choice
        # PhysSctiesAgt  : ISO20022.Seev031002.PartyIdentification137Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev031002.PartyIdentification137Choice~
        # Regar  : ISO20022.Seev031002.PartyIdentification137Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev031002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev031002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev031002.PartyIdentification151Choice~
        # AddtlInf  : ISO20022.Seev031002.CorporateActionNarrative65
        # CorpActnOptnDtls  : global::System.Collections.Generic.List~ISO20022.Seev031002.CorporateActionOption247~
        # CorpActnDtls  : ISO20022.Seev031002.CorporateAction87
        # IntrmdtScty  : ISO20022.Seev031002.FinancialInstrumentAttributes117
        # AcctDtls  : ISO20022.Seev031002.AccountIdentification78Choice
        # CorpActnGnlInf  : ISO20022.Seev031002.CorporateActionGeneralInformation194
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev031002.CorporateActionEventReference4~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev031002.DocumentIdentification38~
        # InstrId  : ISO20022.Seev031002.DocumentIdentification17
        # PrvsNtfctnId  : ISO20022.Seev031002.DocumentIdentification37
        # NtfctnGnlInf  : ISO20022.Seev031002.CorporateActionNotification11
        # Pgntn  : ISO20022.Seev031002.Pagination1
    }
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.SupplementaryData1
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification151Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification151Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification151Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification137Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.PartyIdentification151Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.CorporateActionNarrative65
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.CorporateActionOption247
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.CorporateAction87
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.FinancialInstrumentAttributes117
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.AccountIdentification78Choice
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.CorporateActionGeneralInformation194
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.CorporateActionEventReference4
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.DocumentIdentification38
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.DocumentIdentification17
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.DocumentIdentification37
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.CorporateActionNotification11
    ISO20022.Seev031002.CorporateActionNotification002V15 *-- ISO20022.Seev031002.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev031002.CorporateActionNotification002V15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev031002.SupplementaryData1>||XmlElement()||
|#|TrfAgt|ISO20022.Seev031002.PartyIdentification151Choice||XmlElement()||
|#|Offerr|global::System.Collections.Generic.List<ISO20022.Seev031002.PartyIdentification151Choice>||XmlElement()||
|#|Issr|ISO20022.Seev031002.PartyIdentification151Choice||XmlElement()||
|#|InfAgt|ISO20022.Seev031002.PartyIdentification137Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev031002.PartyIdentification137Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev031002.PartyIdentification137Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev031002.PartyIdentification137Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev031002.PartyIdentification137Choice>||XmlElement()||
|#|Regar|ISO20022.Seev031002.PartyIdentification137Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev031002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev031002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev031002.PartyIdentification151Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev031002.CorporateActionNarrative65||XmlElement()||
|#|CorpActnOptnDtls|global::System.Collections.Generic.List<ISO20022.Seev031002.CorporateActionOption247>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev031002.CorporateAction87||XmlElement()||
|#|IntrmdtScty|ISO20022.Seev031002.FinancialInstrumentAttributes117||XmlElement()||
|#|AcctDtls|ISO20022.Seev031002.AccountIdentification78Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev031002.CorporateActionGeneralInformation194||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev031002.CorporateActionEventReference4>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev031002.DocumentIdentification38>||XmlElement()||
|#|InstrId|ISO20022.Seev031002.DocumentIdentification17||XmlElement()||
|#|PrvsNtfctnId|ISO20022.Seev031002.DocumentIdentification37||XmlElement()||
|#|NtfctnGnlInf|ISO20022.Seev031002.CorporateActionNotification11||XmlElement()||
|#|Pgntn|ISO20022.Seev031002.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TrfAgt),validList("""Offerr""",Offerr),validElement(Offerr),validElement(Issr),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validList("""CorpActnOptnDtls""",CorpActnOptnDtls),validElement(CorpActnOptnDtls),validElement(CorpActnDtls),validElement(IntrmdtScty),validElement(AcctDtls),validElement(CorpActnGnlInf),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId),validElement(PrvsNtfctnId),validElement(NtfctnGnlInf),validElement(Pgntn))|

