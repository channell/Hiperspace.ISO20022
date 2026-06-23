# seev.040.002.13-physical
```mermaid
classDiagram
    class ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev040002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev040002.CorporateActionNarrative19
        # PrtctInstr  : ISO20022.Seev040002.ProtectInstruction7
        # CorpActnInstr  : ISO20022.Seev040002.CorporateActionOption202
        # AcctDtls  : ISO20022.Seev040002.AccountIdentification73
        # CorpActnGnlInf  : ISO20022.Seev040002.CorporateActionGeneralInformation187
        # InstrId  : ISO20022.Seev040002.DocumentIdentification37
        # ChngInstrInd  : String
    }
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.SupplementaryData1
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.CorporateActionNarrative19
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.ProtectInstruction7
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.CorporateActionOption202
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.AccountIdentification73
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.CorporateActionGeneralInformation187
    ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13 *-- ISO20022.Seev040002.DocumentIdentification37
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev040002.CorporateActionInstructionCancellationRequest002V13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev040002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev040002.CorporateActionNarrative19||XmlElement()||
|#|PrtctInstr|ISO20022.Seev040002.ProtectInstruction7||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev040002.CorporateActionOption202||XmlElement()||
|#|AcctDtls|ISO20022.Seev040002.AccountIdentification73||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev040002.CorporateActionGeneralInformation187||XmlElement()||
|#|InstrId|ISO20022.Seev040002.DocumentIdentification37||XmlElement()||
|#|ChngInstrInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(InstrId))|

