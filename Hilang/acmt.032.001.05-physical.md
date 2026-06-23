# acmt.032.001.05-physical
```mermaid
classDiagram
    class ISO20022.Acmt032001.AccountSwitchBalanceTransferAcknowledgementV05 {
        # MsgId  : ISO20022.Acmt032001.MessageIdentification1
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Acmt032001.SupplementaryData1~
        + BalTrf  : global::System.Collections.Generic.List~ISO20022.Acmt032001.BalanceTransfer5~
        + OdAcctBal  : ISO20022.Acmt032001.AmountAndDirection5
        + OdAcct  : ISO20022.Acmt032001.CashAccount43
        + AcctSwtchDtls  : ISO20022.Acmt032001.AccountSwitchDetails1
    }
    ISO20022.Acmt032001.AccountSwitchBalanceTransferAcknowledgementV05 *-- ISO20022.Acmt032001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt032001.AccountSwitchBalanceTransferAcknowledgementV05


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt032001.MessageIdentification1||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Acmt032001.SupplementaryData1>||XmlElement()||
|+|BalTrf|global::System.Collections.Generic.List<ISO20022.Acmt032001.BalanceTransfer5>||XmlElement()||
|+|OdAcctBal|ISO20022.Acmt032001.AmountAndDirection5||XmlElement()||
|+|OdAcct|ISO20022.Acmt032001.CashAccount43||XmlElement()||
|+|AcctSwtchDtls|ISO20022.Acmt032001.AccountSwitchDetails1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""BalTrf""",BalTrf),validElement(BalTrf),validElement(OdAcctBal),validElement(OdAcct),validElement(AcctSwtchDtls),validElement(MsgId))|

