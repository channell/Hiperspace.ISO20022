# seev.041.001.14-physical
```mermaid
classDiagram
    class ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev041001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev041001.CorporateActionNarrative10
        # PrtctInstr  : ISO20022.Seev041001.ProtectInstruction4
        # CorpActnInstr  : ISO20022.Seev041001.CorporateActionOption239
        # InstrCxlReqSts  : global::System.Collections.Generic.List~ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice~
        # CorpActnGnlInf  : ISO20022.Seev041001.CorporateActionGeneralInformation182
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev041001.DocumentIdentification33~
        # InstrCxlReqId  : ISO20022.Seev041001.DocumentIdentification9
    }
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.SupplementaryData1
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.CorporateActionNarrative10
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.ProtectInstruction4
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.CorporateActionOption239
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.CorporateActionGeneralInformation182
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.DocumentIdentification33
    ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14 *-- ISO20022.Seev041001.DocumentIdentification9
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev041001.CorporateActionInstructionCancellationRequestStatusAdviceV14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev041001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev041001.CorporateActionNarrative10||XmlElement()||
|#|PrtctInstr|ISO20022.Seev041001.ProtectInstruction4||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev041001.CorporateActionOption239||XmlElement()||
|#|InstrCxlReqSts|global::System.Collections.Generic.List<ISO20022.Seev041001.InstructionCancellationRequestStatus17Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev041001.CorporateActionGeneralInformation182||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev041001.DocumentIdentification33>||XmlElement()||
|#|InstrCxlReqId|ISO20022.Seev041001.DocumentIdentification9||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrCxlReqSts""",InstrCxlReqSts),validList("""InstrCxlReqSts""",InstrCxlReqSts),validElement(InstrCxlReqSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrCxlReqId))|

