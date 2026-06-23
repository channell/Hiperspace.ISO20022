# seev.034.002.15-physical
```mermaid
classDiagram
    class ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev034002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev034002.CorporateActionNarrative19
        # PrtctInstr  : ISO20022.Seev034002.ProtectInstruction6
        # CorpActnInstr  : ISO20022.Seev034002.CorporateActionOption242
        # InstrPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev034002.InstructionProcessingStatus58Choice~
        # CorpActnGnlInf  : ISO20022.Seev034002.CorporateActionGeneralInformation188
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev034002.DocumentIdentification34~
        # InstrId  : ISO20022.Seev034002.DocumentIdentification17
    }
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.SupplementaryData1
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.CorporateActionNarrative19
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.ProtectInstruction6
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.CorporateActionOption242
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.InstructionProcessingStatus58Choice
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.CorporateActionGeneralInformation188
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.DocumentIdentification34
    ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15 *-- ISO20022.Seev034002.DocumentIdentification17
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev034002.CorporateActionInstructionStatusAdvice002V15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev034002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev034002.CorporateActionNarrative19||XmlElement()||
|#|PrtctInstr|ISO20022.Seev034002.ProtectInstruction6||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev034002.CorporateActionOption242||XmlElement()||
|#|InstrPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev034002.InstructionProcessingStatus58Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev034002.CorporateActionGeneralInformation188||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev034002.DocumentIdentification34>||XmlElement()||
|#|InstrId|ISO20022.Seev034002.DocumentIdentification17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrPrcgSts""",InstrPrcgSts),validList("""InstrPrcgSts""",InstrPrcgSts),validElement(InstrPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId))|

