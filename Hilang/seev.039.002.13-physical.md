# seev.039.002.13-physical
```mermaid
classDiagram
    class ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev039002.SupplementaryData1~
        # InfAgt  : ISO20022.Seev039002.PartyIdentification137Choice
        # SlctnAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # DrpAgt  : ISO20022.Seev039002.PartyIdentification137Choice
        # PhysSctiesAgt  : ISO20022.Seev039002.PartyIdentification137Choice
        # RsellngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # Regar  : ISO20022.Seev039002.PartyIdentification137Choice
        # SubPngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # PngAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # IssrAgt  : global::System.Collections.Generic.List~ISO20022.Seev039002.PartyIdentification137Choice~
        # AddtlTxt  : global::System.Collections.Generic.List~String~
        # CorpActnDtls  : ISO20022.Seev039002.CorporateAction74
        # AcctsDtls  : ISO20022.Seev039002.AccountIdentification74Choice
        # CorpActnGnlInf  : ISO20022.Seev039002.CorporateActionGeneralInformation184
        # CxlAdvcGnlInf  : ISO20022.Seev039002.CorporateActionCancellation4
    }
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.SupplementaryData1
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.PartyIdentification137Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- String
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.CorporateAction74
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.AccountIdentification74Choice
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.CorporateActionGeneralInformation184
    ISO20022.Seev039002.CorporateActionCancellationAdvice002V13 *-- ISO20022.Seev039002.CorporateActionCancellation4
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev039002.CorporateActionCancellationAdvice002V13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev039002.SupplementaryData1>||XmlElement()||
|#|InfAgt|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|SlctnAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|DrpAgt|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|PhysSctiesAgt|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|RsellngAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|Regar|ISO20022.Seev039002.PartyIdentification137Choice||XmlElement()||
|#|SubPngAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|PngAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|IssrAgt|global::System.Collections.Generic.List<ISO20022.Seev039002.PartyIdentification137Choice>||XmlElement()||
|#|AddtlTxt|global::System.Collections.Generic.List<String>||XmlElement()||
|#|CorpActnDtls|ISO20022.Seev039002.CorporateAction74||XmlElement()||
|#|AcctsDtls|ISO20022.Seev039002.AccountIdentification74Choice||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev039002.CorporateActionGeneralInformation184||XmlElement()||
|#|CxlAdvcGnlInf|ISO20022.Seev039002.CorporateActionCancellation4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(InfAgt),validList("""SlctnAgt""",SlctnAgt),validElement(SlctnAgt),validElement(DrpAgt),validElement(PhysSctiesAgt),validList("""RsellngAgt""",RsellngAgt),validElement(RsellngAgt),validElement(Regar),validList("""SubPngAgt""",SubPngAgt),validElement(SubPngAgt),validList("""PngAgt""",PngAgt),validElement(PngAgt),validList("""IssrAgt""",IssrAgt),validElement(IssrAgt),validPattern("""AddtlTxt""",AddtlTxt,"""[0-9a-zA-Z!"%&\*;<> \.,\(\)\n\r/='\+:\?@\{\-_]{1,8000)"""),validElement(CorpActnDtls),validElement(AcctsDtls),validElement(CorpActnGnlInf),validElement(CxlAdvcGnlInf))|

