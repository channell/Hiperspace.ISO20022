# seev.005.001.10-physical
```mermaid
classDiagram
    class ISO20022.Seev005001.MeetingInstructionCancellationRequestV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev005001.SupplementaryData1~
        # ToBeCancInstr  : global::System.Collections.Generic.List~ISO20022.Seev005001.CancelInstruction5~
        # FinInstrmId  : ISO20022.Seev005001.SecurityIdentification19
        # MtgRef  : ISO20022.Seev005001.MeetingReference10
        # MtgInstrId  : String
    }
    ISO20022.Seev005001.MeetingInstructionCancellationRequestV10 *-- ISO20022.Seev005001.SupplementaryData1
    ISO20022.Seev005001.MeetingInstructionCancellationRequestV10 *-- ISO20022.Seev005001.CancelInstruction5
    ISO20022.Seev005001.MeetingInstructionCancellationRequestV10 *-- ISO20022.Seev005001.SecurityIdentification19
    ISO20022.Seev005001.MeetingInstructionCancellationRequestV10 *-- ISO20022.Seev005001.MeetingReference10
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev005001.MeetingInstructionCancellationRequestV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev005001.SupplementaryData1>||XmlElement()||
|#|ToBeCancInstr|global::System.Collections.Generic.List<ISO20022.Seev005001.CancelInstruction5>||XmlElement()||
|#|FinInstrmId|ISO20022.Seev005001.SecurityIdentification19||XmlElement()||
|#|MtgRef|ISO20022.Seev005001.MeetingReference10||XmlElement()||
|#|MtgInstrId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""ToBeCancInstr""",ToBeCancInstr),validElement(ToBeCancInstr),validElement(FinInstrmId),validElement(MtgRef))|

