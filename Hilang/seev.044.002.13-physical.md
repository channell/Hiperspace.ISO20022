# seev.044.002.13-physical
```mermaid
classDiagram
    class ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev044002.SupplementaryData1~
        # InfAgt  : ISO20022.Seev044002.PartyIdentification137Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev044002.PartyIdentification137Choice~
        # DrpAgt  : ISO20022.Seev044002.PartyIdentification137Choice
        # PhysSctiesAgt  : ISO20022.Seev044002.PartyIdentification137Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev044002.PartyIdentification137Choice~
        # Regar  : ISO20022.Seev044002.PartyIdentification137Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev044002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev044002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev044002.PartyIdentification137Choice~
        # CorpActnDtls  : ISO20022.Seev044002.CorporateAction76
        # AcctDtls  : ISO20022.Seev044002.AccountIdentification75Choice
        # CorpActnGnlInf  : ISO20022.Seev044002.CorporateActionGeneralInformation191
        # MvmntPrlimryAdvcId  : ISO20022.Seev044002.DocumentIdentification37
    }
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.SupplementaryData1
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.PartyIdentification137Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.CorporateAction76
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.AccountIdentification75Choice
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.CorporateActionGeneralInformation191
    ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13 *-- ISO20022.Seev044002.DocumentIdentification37
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev044002.CorporateActionMovementPreliminaryAdviceCancellationAdvice002V13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev044002.SupplementaryData1>||XmlElement()||
|#|InfAgt|ISO20022.Seev044002.PartyIdentification137Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev044002.PartyIdentification137Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev044002.PartyIdentification137Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev044002.PartyIdentification137Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev044002.PartyIdentification137Choice>||XmlElement()||
|#|Regar|ISO20022.Seev044002.PartyIdentification137Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev044002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev044002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev044002.PartyIdentification137Choice>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev044002.CorporateAction76||XmlElement()||
|#|AcctDtls|ISO20022.Seev044002.AccountIdentification75Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev044002.CorporateActionGeneralInformation191||XmlElement()||
|#|MvmntPrlimryAdvcId|ISO20022.Seev044002.DocumentIdentification37||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(MvmntPrlimryAdvcId))|

