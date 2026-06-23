# pacs.029.001.02-physical
```mermaid
classDiagram
    class ISO20022.Pacs029001.GroupHeader104 {
        # MsgId  : String
        + SttlmInf  : ISO20022.Pacs029001.SettlementInstruction14
        + CtrlSum  : Decimal
        + NbOfSttlmReqs  : String
        + CreDtTm  : DateTime
    }
    class ISO20022.Pacs029001.MultilateralSettlementRequestV02 {
        # SplmtryData  : ISO20022.Pacs029001.SupplementaryData1
        # SttlmReq  : global::System.Collections.Generic.List~ISO20022.Pacs029001.MultilateralSettlementRequest3~
        # GrpHdr  : ISO20022.Pacs029001.GroupHeader104
    }
    ISO20022.Pacs029001.MultilateralSettlementRequestV02 *-- ISO20022.Pacs029001.SupplementaryData1
    ISO20022.Pacs029001.MultilateralSettlementRequestV02 *-- ISO20022.Pacs029001.MultilateralSettlementRequest3
    ISO20022.Pacs029001.MultilateralSettlementRequestV02 --> ISO20022.Pacs029001.GroupHeader104
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pacs029001.GroupHeader104


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|SttlmInf|ISO20022.Pacs029001.SettlementInstruction14||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfSttlmReqs|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SttlmInf),validPattern("""NbOfSttlmReqs""",NbOfSttlmReqs,"""[0-9]{1,15}"""))|

---

## EntityImpl ISO20022.Pacs029001.MultilateralSettlementRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|ISO20022.Pacs029001.SupplementaryData1||XmlElement()||
|#|SttlmReq|global::System.Collections.Generic.List<ISO20022.Pacs029001.MultilateralSettlementRequest3>||XmlElement()||
|#|GrpHdr|ISO20022.Pacs029001.GroupHeader104||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SplmtryData),validRequired("""SttlmReq""",SttlmReq),validList("""SttlmReq""",SttlmReq),validElement(SttlmReq),validElement(GrpHdr))|

