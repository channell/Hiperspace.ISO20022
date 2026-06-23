# seev.044.001.13-physical
```mermaid
classDiagram
    class ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev044001.SupplementaryData1~
        # InfAgt  : ISO20022.Seev044001.PartyIdentification120Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev044001.PartyIdentification120Choice~
        # DrpAgt  : ISO20022.Seev044001.PartyIdentification120Choice
        # PhysSctiesAgt  : ISO20022.Seev044001.PartyIdentification120Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev044001.PartyIdentification120Choice~
        # Regar  : ISO20022.Seev044001.PartyIdentification120Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev044001.PartyIdentification120Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev044001.PartyIdentification120Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev044001.PartyIdentification120Choice~
        # CorpActnDtls  : ISO20022.Seev044001.CorporateAction71
        # AcctDtls  : ISO20022.Seev044001.AccountIdentification73Choice
        # CorpActnGnlInf  : ISO20022.Seev044001.CorporateActionGeneralInformation177
        # MvmntPrlimryAdvcId  : ISO20022.Seev044001.DocumentIdentification31
    }
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.SupplementaryData1
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.PartyIdentification120Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.CorporateAction71
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.AccountIdentification73Choice
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.CorporateActionGeneralInformation177
    ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13 *-- ISO20022.Seev044001.DocumentIdentification31
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev044001.CorporateActionMovementPreliminaryAdviceCancellationAdviceV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev044001.SupplementaryData1>||XmlElement()||
|#|InfAgt|ISO20022.Seev044001.PartyIdentification120Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev044001.PartyIdentification120Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev044001.PartyIdentification120Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev044001.PartyIdentification120Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev044001.PartyIdentification120Choice>||XmlElement()||
|#|Regar|ISO20022.Seev044001.PartyIdentification120Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev044001.PartyIdentification120Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev044001.PartyIdentification120Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev044001.PartyIdentification120Choice>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev044001.CorporateAction71||XmlElement()||
|#|AcctDtls|ISO20022.Seev044001.AccountIdentification73Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev044001.CorporateActionGeneralInformation177||XmlElement()||
|#|MvmntPrlimryAdvcId|ISO20022.Seev044001.DocumentIdentification31||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(CorpActnDtls),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(MvmntPrlimryAdvcId))|

