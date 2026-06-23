# seev.041.002.14-physical
```mermaid
classDiagram
    class ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev041002.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev041002.CorporateActionNarrative19
        # PrtctInstr  : ISO20022.Seev041002.ProtectInstruction8
        # CorpActnInstr  : ISO20022.Seev041002.CorporateActionOption241
        # InstrCxlReqSts  : global::System.Collections.Generic.List~ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice~
        # CorpActnGnlInf  : ISO20022.Seev041002.CorporateActionGeneralInformation186
        # OthrDocId  : global::System.Collections.Generic.List~ISO20022.Seev041002.DocumentIdentification34~
        # InstrCxlReqId  : ISO20022.Seev041002.DocumentIdentification17
    }
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.SupplementaryData1
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.CorporateActionNarrative19
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.ProtectInstruction8
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.CorporateActionOption241
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.CorporateActionGeneralInformation186
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.DocumentIdentification34
    ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14 *-- ISO20022.Seev041002.DocumentIdentification17
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev041002.CorporateActionInstructionCancellationRequestStatusAdvice002V14


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev041002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev041002.CorporateActionNarrative19||XmlElement()||
|#|PrtctInstr|ISO20022.Seev041002.ProtectInstruction8||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev041002.CorporateActionOption241||XmlElement()||
|#|InstrCxlReqSts|global::System.Collections.Generic.List<ISO20022.Seev041002.InstructionCancellationRequestStatus18Choice>||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev041002.CorporateActionGeneralInformation186||XmlElement()||
|#|OthrDocId|global::System.Collections.Generic.List<ISO20022.Seev041002.DocumentIdentification34>||XmlElement()||
|#|InstrCxlReqId|ISO20022.Seev041002.DocumentIdentification17||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validRequired("""InstrCxlReqSts""",InstrCxlReqSts),validList("""InstrCxlReqSts""",InstrCxlReqSts),validElement(InstrCxlReqSts),validElement(CorpActnGnlInf),validList("""OthrDocId""",OthrDocId),validElement(OthrDocId),validElement(InstrCxlReqId))|

