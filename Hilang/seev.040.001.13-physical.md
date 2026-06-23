# seev.040.001.13-physical
```mermaid
classDiagram
    class ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev040001.SupplementaryData1~
        # AddtlInf  : ISO20022.Seev040001.CorporateActionNarrative10
        # PrtctInstr  : ISO20022.Seev040001.ProtectInstruction3
        # CorpActnInstr  : ISO20022.Seev040001.CorporateActionOption200
        # AcctDtls  : ISO20022.Seev040001.AccountIdentification69
        # CorpActnGnlInf  : ISO20022.Seev040001.CorporateActionGeneralInformation183
        # InstrId  : ISO20022.Seev040001.DocumentIdentification31
        # ChngInstrInd  : String
    }
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.SupplementaryData1
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.CorporateActionNarrative10
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.ProtectInstruction3
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.CorporateActionOption200
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.AccountIdentification69
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.CorporateActionGeneralInformation183
    ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13 *-- ISO20022.Seev040001.DocumentIdentification31
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev040001.CorporateActionInstructionCancellationRequestV13


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev040001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|ISO20022.Seev040001.CorporateActionNarrative10||XmlElement()||
|#|PrtctInstr|ISO20022.Seev040001.ProtectInstruction3||XmlElement()||
|#|CorpActnInstr|ISO20022.Seev040001.CorporateActionOption200||XmlElement()||
|#|AcctDtls|ISO20022.Seev040001.AccountIdentification69||XmlElement()||
|#|CorpActnGnlInf|ISO20022.Seev040001.CorporateActionGeneralInformation183||XmlElement()||
|#|InstrId|ISO20022.Seev040001.DocumentIdentification31||XmlElement()||
|#|ChngInstrInd|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlInf),validElement(PrtctInstr),validElement(CorpActnInstr),validElement(AcctDtls),validElement(CorpActnGnlInf),validElement(InstrId))|

