# seev.034.001.15-physical
```mermaid
classDiagram
    class ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev034001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev034001.CorporateActionNarrative10
        # PrtctInstr  : ISO20022.Seev034001.ProtectInstruction2
        # CorpActnInstr  : ISO20022.Seev034001.CorporateActionOption238
        # InstrPrcgSts  : global::System.Collections.Generic.List~ISO20022.Seev034001.InstructionProcessingStatus55Choice~
        # CorpActnGnlInf  : ISO20022.Seev034001.CorporateActionGeneralInformation182
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev034001.DocumentIdentification33~
        # InstrId  : ISO20022.Seev034001.DocumentIdentification9
    }
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.SupplementaryData1
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.CorporateActionNarrative10
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.ProtectInstruction2
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.CorporateActionOption238
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.InstructionProcessingStatus55Choice
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.CorporateActionGeneralInformation182
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.DocumentIdentification33
    ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15 *-- ISO20022.Seev034001.DocumentIdentification9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev034001.CorporateActionInstructionStatusAdviceV15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev034001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev034001.CorporateActionNarrative10||XmlElement()||
|#|PrtctInstr|ISO20022.Seev034001.ProtectInstruction2||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev034001.CorporateActionOption238||XmlElement()||
|#|InstrPrcgSts|global::System.Collections.Generic.List<ISO20022.Seev034001.InstructionProcessingStatus55Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev034001.CorporateActionGeneralInformation182||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev034001.DocumentIdentification33>||XmlElement()||
|#|InstrId|ISO20022.Seev034001.DocumentIdentification9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrPrcgSts""",InstrPrcgSts),validList("""InstrPrcgSts""",InstrPrcgSts),validElement(InstrPrcgSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrId))|

