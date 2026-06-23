# seev.031.001.15-physical
```mermaid
classDiagram
    class ISO20022.Seev031001.CorporateActionNotificationV15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev031001.SupplementaryData1~
        # TrfAgt  : ISO20022.Seev031001.PartyIdentification129Choice
        # Offerr  : global::System.Collections.Generic.List~ISO20022.Seev031001.PartyIdentification129Choice~
        # Issr  : ISO20022.Seev031001.PartyIdentification129Choice
        # InfAgt  : ISO20022.Seev031001.PartyIdentification120Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev031001.PartyIdentification120Choice~
        # DrpAgt  : ISO20022.Seev031001.PartyIdentification120Choice
        # PhysSctiesAgt  : ISO20022.Seev031001.PartyIdentification120Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev031001.PartyIdentification120Choice~
        # Regar  : ISO20022.Seev031001.PartyIdentification120Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev031001.PartyIdentification120Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev031001.PartyIdentification120Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev031001.PartyIdentification129Choice~
        # AddtlInf  : ISO20022.Seev031001.CorporateActionNarrative60
        # CorpActnOptnDtls  : global::System.Collections.Generic.List~ISO20022.Seev031001.CorporateActionOption236~
        # CorpActnDtls  : ISO20022.Seev031001.CorporateAction84
        # IntrmdtScty  : ISO20022.Seev031001.FinancialInstrumentAttributes110
        # AcctDtls  : ISO20022.Seev031001.AccountIdentification71Choice
        # CorpActnGnlInf  : ISO20022.Seev031001.CorporateActionGeneralInformation176
        # EvtsLkg  : global::System.Collections.Generic.List~ISO20022.Seev031001.CorporateActionEventReference3~
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev031001.DocumentIdentification32~
        # InstrId  : ISO20022.Seev031001.DocumentIdentification9
        # PrvsNtfctnId  : ISO20022.Seev031001.DocumentIdentification31
        # NtfctnGnlInf  : ISO20022.Seev031001.CorporateActionNotification9
        # Pgntn  : ISO20022.Seev031001.Pagination1
    }
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.SupplementaryData1
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification129Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification129Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification129Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification120Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.PartyIdentification129Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.CorporateActionNarrative60
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.CorporateActionOption236
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.CorporateAction84
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.FinancialInstrumentAttributes110
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.AccountIdentification71Choice
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.CorporateActionGeneralInformation176
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.CorporateActionEventReference3
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.DocumentIdentification32
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.DocumentIdentification9
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.DocumentIdentification31
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.CorporateActionNotification9
    ISO20022.Seev031001.CorporateActionNotificationV15 *-- ISO20022.Seev031001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev031001.CorporateActionNotificationV15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev031001.SupplementaryData1>||XmlElement()||
|#|TrfAgt|ISO20022.Seev031001.PartyIdentification129Choice||XmlElement()||
|#|Offerr|global::System.Collections.Generic.List<ISO20022.Seev031001.PartyIdentification129Choice>||XmlElement()||
|#|Issr|ISO20022.Seev031001.PartyIdentification129Choice||XmlElement()||
|#|InfAgt|ISO20022.Seev031001.PartyIdentification120Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev031001.PartyIdentification120Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev031001.PartyIdentification120Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev031001.PartyIdentification120Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev031001.PartyIdentification120Choice>||XmlElement()||
|#|Regar|ISO20022.Seev031001.PartyIdentification120Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev031001.PartyIdentification120Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev031001.PartyIdentification120Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev031001.PartyIdentification129Choice>||XmlElement()||
|#|AddtlInf|ISO20022.Seev031001.CorporateActionNarrative60||XmlElement()||
|#|CorpActnOptnDtls|global::System.Collections.Generic.List<ISO20022.Seev031001.CorporateActionOption236>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev031001.CorporateAction84||XmlElement()||
|#|IntrmdtScty|ISO20022.Seev031001.FinancialInstrumentAttributes110||XmlElement()||
|#|AcctDtls|ISO20022.Seev031001.AccountIdentification71Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev031001.CorporateActionGeneralInformation176||XmlElement()||
|#|EvtsLkg|global::System.Collections.Generic.List<ISO20022.Seev031001.CorporateActionEventReference3>||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev031001.DocumentIdentification32>||XmlElement()||
|#|InstrId|ISO20022.Seev031001.DocumentIdentification9||XmlElement()||
|#|PrvsNtfctnId|ISO20022.Seev031001.DocumentIdentification31||XmlElement()||
|#|NtfctnGnlInf|ISO20022.Seev031001.CorporateActionNotification9||XmlElement()||
|#|Pgntn|ISO20022.Seev031001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TrfAgt),validList("""Offerr""",Offerr),validElement(Offerr),validElement(Issr),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(AddtlInf),validList("""CorpActnOptnDtls""",CorpActnOptnDtls),validElement(CorpActnOptnDtls),validElement(CorpActnDtls),validElement(IntrmdtScty),validElement(AcctDtls),validElement(CorpActnGnlInf),validList("""EvtsLkg""",EvtsLkg),validElement(EvtsLkg),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId),validElement(PrvsNtfctnId),validElement(NtfctnGnlInf),validElement(Pgntn))|

