# reda.058.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda058001.SupplementaryData1~
        # PrcgSts  : ISO20022.Reda058001.ProcessingStatus43Choice
        # RltdMsgRef  : String
        # SttlmDtls  : ISO20022.Reda058001.PartyOrCurrency1Choice
        # MktId  : ISO20022.Reda058001.MarketIdentificationOrCashPurpose1Choice
        # AcctId  : global::System.Collections.Generic.List~ISO20022.Reda058001.AccountIdentification26~
        # FctvDtDtls  : ISO20022.Reda058001.EffectiveDate1
    }
    ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 *-- ISO20022.Reda058001.SupplementaryData1
    ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 *-- ISO20022.Reda058001.ProcessingStatus43Choice
    ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 *-- ISO20022.Reda058001.PartyOrCurrency1Choice
    ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 *-- ISO20022.Reda058001.MarketIdentificationOrCashPurpose1Choice
    ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 *-- ISO20022.Reda058001.AccountIdentification26
    ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01 *-- ISO20022.Reda058001.EffectiveDate1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda058001.StandingSettlementInstructionStatusAdviceV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda058001.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Reda058001.ProcessingStatus43Choice||XmlElement()||
|#|RltdMsgRef|String||XmlElement()||
|#|SttlmDtls|ISO20022.Reda058001.PartyOrCurrency1Choice||XmlElement()||
|#|MktId|ISO20022.Reda058001.MarketIdentificationOrCashPurpose1Choice||XmlElement()||
|#|AcctId|global::System.Collections.Generic.List<ISO20022.Reda058001.AccountIdentification26>||XmlElement()||
|#|FctvDtDtls|ISO20022.Reda058001.EffectiveDate1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(SttlmDtls),validElement(MktId),validRequired("""AcctId""",AcctId),validList("""AcctId""",AcctId),validElement(AcctId),validElement(FctvDtDtls))|

