# reda.056.001.01-physical
```mermaid
classDiagram
    class ISO20022.Reda056001.StandingSettlementInstructionV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Reda056001.SupplementaryData1~
        # SttlmDtls  : ISO20022.Reda056001.SecuritiesOrCash1Choice
        # SttlmCcy  : String
        # MktId  : ISO20022.Reda056001.MarketIdentificationOrCashPurpose1Choice
        # AcctId  : global::System.Collections.Generic.List~ISO20022.Reda056001.AccountIdentification26~
        # FctvDtDtls  : ISO20022.Reda056001.EffectiveDate1
        # MsgRefId  : String
    }
    ISO20022.Reda056001.StandingSettlementInstructionV01 *-- ISO20022.Reda056001.SupplementaryData1
    ISO20022.Reda056001.StandingSettlementInstructionV01 *-- ISO20022.Reda056001.SecuritiesOrCash1Choice
    ISO20022.Reda056001.StandingSettlementInstructionV01 *-- ISO20022.Reda056001.MarketIdentificationOrCashPurpose1Choice
    ISO20022.Reda056001.StandingSettlementInstructionV01 *-- ISO20022.Reda056001.AccountIdentification26
    ISO20022.Reda056001.StandingSettlementInstructionV01 *-- ISO20022.Reda056001.EffectiveDate1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Reda056001.StandingSettlementInstructionV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Reda056001.SupplementaryData1>||XmlElement()||
|#|SttlmDtls|ISO20022.Reda056001.SecuritiesOrCash1Choice||XmlElement()||
|#|SttlmCcy|String||XmlElement()||
|#|MktId|ISO20022.Reda056001.MarketIdentificationOrCashPurpose1Choice||XmlElement()||
|#|AcctId|global::System.Collections.Generic.List<ISO20022.Reda056001.AccountIdentification26>||XmlElement()||
|#|FctvDtDtls|ISO20022.Reda056001.EffectiveDate1||XmlElement()||
|#|MsgRefId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(SttlmDtls),validPattern("""SttlmCcy""",SttlmCcy,"""[A-Z]{3,3)"""),validElement(MktId),validRequired("""AcctId""",AcctId),validList("""AcctId""",AcctId),validElement(AcctId),validElement(FctvDtDtls))|

