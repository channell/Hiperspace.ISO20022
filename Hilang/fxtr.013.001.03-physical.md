# fxtr.013.001.03-physical
```mermaid
classDiagram
    class ISO20022.Fxtr013001.ForeignExchangeTradeWithdrawalNotificationV03 {
        # MsgId  : String
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Fxtr013001.SupplementaryData1~
        + SttlmSsnIdr  : String
        + WdrwlRsn  : ISO20022.Fxtr013001.WithdrawalReason1
        + MtchgSysUnqRef  : String
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Fxtr013001.ForeignExchangeTradeWithdrawalNotificationV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Fxtr013001.SupplementaryData1>||XmlElement()||
|+|SttlmSsnIdr|String||XmlElement()||
|+|WdrwlRsn|ISO20022.Fxtr013001.WithdrawalReason1||XmlElement()||
|+|MtchgSysUnqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validPattern("""SttlmSsnIdr""",SttlmSsnIdr,"""[a-zA-Z0-9]{4}"""),validElement(WdrwlRsn))|

