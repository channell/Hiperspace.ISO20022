# seev.039.001.13-physical
```mermaid
classDiagram
    class ISO20022.Seev039001.CorporateActionCancellationAdviceV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev039001.SupplementaryData1~
        # InfAgt  : ISO20022.Seev039001.PartyIdentification120Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev039001.PartyIdentification120Choice~
        # DrpAgt  : ISO20022.Seev039001.PartyIdentification120Choice
        # PhysSctiesAgt  : ISO20022.Seev039001.PartyIdentification120Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039001.PartyIdentification120Choice~
        # Regar  : ISO20022.Seev039001.PartyIdentification120Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039001.PartyIdentification120Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039001.PartyIdentification120Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev039001.PartyIdentification120Choice~
        # AddtlTxt  : global::System.Collections.Generic.List~String~
        # CorpActnDtls  : ISO20022.Seev039001.CorporateAction72
        # AcctsDtls  : ISO20022.Seev039001.AccountIdentification73Choice
        # CorpActnGnlInf  : ISO20022.Seev039001.CorporateActionGeneralInformation174
        # CxlAdvcGnlInf  : ISO20022.Seev039001.CorporateActionCancellation3
    }
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.SupplementaryData1
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.PartyIdentification120Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- String
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.CorporateAction72
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.AccountIdentification73Choice
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.CorporateActionGeneralInformation174
    ISO20022.Seev039001.CorporateActionCancellationAdviceV13 *-- ISO20022.Seev039001.CorporateActionCancellation3
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev039001.CorporateActionCancellationAdviceV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev039001.SupplementaryData1>||XmlElement()||
|#|InfAgt|ISO20022.Seev039001.PartyIdentification120Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev039001.PartyIdentification120Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev039001.PartyIdentification120Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev039001.PartyIdentification120Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev039001.PartyIdentification120Choice>||XmlElement()||
|#|Regar|ISO20022.Seev039001.PartyIdentification120Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev039001.PartyIdentification120Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev039001.PartyIdentification120Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev039001.PartyIdentification120Choice>||XmlElement()||
|#|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev039001.CorporateAction72||XmlElement()||
|#|AcctsDtls|ISO20022.Seev039001.AccountIdentification73Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev039001.CorporateActionGeneralInformation174||XmlElement()||
|#|CxlAdvcGnlInf|ISO20022.Seev039001.CorporateActionCancellation3||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validElement(CorpActnDtls),validElement(AcctsDtls),validElement(CorpActnGnlInf),validElement(CxlAdvcGnlInf))|

