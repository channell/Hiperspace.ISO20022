# seev.038.001.09-physical
```mermaid
classDiagram
    class ISO20022.Seev038001.CorporateActionNarrativeV09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev038001.SupplementaryData1~
        # AddtlInf  : global::System.Collections.Generic.List~String~
        # CorpActnGnlInf  : ISO20022.Seev038001.CorporateActionGeneralInformation92
        # UndrlygScty  : ISO20022.Seev038001.SecurityIdentification19
        # AcctDtls  : ISO20022.Seev038001.AccountIdentification72Choice
    }
    ISO20022.Seev038001.CorporateActionNarrativeV09 *-- ISO20022.Seev038001.SupplementaryData1
    ISO20022.Seev038001.CorporateActionNarrativeV09 *-- String
    ISO20022.Seev038001.CorporateActionNarrativeV09 *-- ISO20022.Seev038001.CorporateActionGeneralInformation92
    ISO20022.Seev038001.CorporateActionNarrativeV09 *-- ISO20022.Seev038001.SecurityIdentification19
    ISO20022.Seev038001.CorporateActionNarrativeV09 *-- ISO20022.Seev038001.AccountIdentification72Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev038001.CorporateActionNarrativeV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev038001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|global::System.Collections.Generic.List<String>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev038001.CorporateActionGeneralInformation92||XmlElement()||
|#|UndrlygScty|ISO20022.Seev038001.SecurityIdentification19||XmlElement()||
|#|AcctDtls|ISO20022.Seev038001.AccountIdentification72Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""AddtlInf""",AddtlInf),validElement(CorpActnGnlInf),validElement(UndrlygScty),validElement(AcctDtls))|

