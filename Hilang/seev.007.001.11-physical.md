# seev.007.001.11-physical
```mermaid
classDiagram
    class ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Seev007001.SupplementaryData1~
        # VoteInstrsConfURLAdr  : String
        # VoteInstrs  : global::System.Collections.Generic.List~ISO20022.Seev007001.DetailedInstructionStatus19~
        # FinInstrmId  : ISO20022.Seev007001.SecurityIdentification19
        # MtgRef  : ISO20022.Seev007001.MeetingReference10
        # MtgInstrId  : String
        # VoteExctnConfId  : String
        # Pgntn  : ISO20022.Seev007001.Pagination1
    }
    ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11 *-- ISO20022.Seev007001.SupplementaryData1
    ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11 *-- ISO20022.Seev007001.DetailedInstructionStatus19
    ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11 *-- ISO20022.Seev007001.SecurityIdentification19
    ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11 *-- ISO20022.Seev007001.MeetingReference10
    ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11 *-- ISO20022.Seev007001.Pagination1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Seev007001.MeetingVoteExecutionConfirmationV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Seev007001.SupplementaryData1>||XmlElement()||
|#|VoteInstrsConfURLAdr|String||XmlElement()||
|#|VoteInstrs|global::System.Collections.Generic.List<ISO20022.Seev007001.DetailedInstructionStatus19>||XmlElement()||
|#|FinInstrmId|ISO20022.Seev007001.SecurityIdentification19||XmlElement()||
|#|MtgRef|ISO20022.Seev007001.MeetingReference10||XmlElement()||
|#|MtgInstrId|String||XmlElement()||
|#|VoteExctnConfId|String||XmlElement()||
|#|Pgntn|ISO20022.Seev007001.Pagination1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""VoteInstrs""",VoteInstrs),validElement(VoteInstrs),validElement(FinInstrmId),validElement(MtgRef),validElement(Pgntn))|

