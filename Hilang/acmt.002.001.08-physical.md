# acmt.002.001.08-physical
```mermaid
classDiagram
    class ISO20022.Acmt002001.AccountDetailsConfirmationV08 {
        # MsgId  : ISO20022.Acmt002001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Acmt002001.Extension1~
        + MktPrctcVrsn  : ISO20022.Acmt002001.MarketPracticeVersion1
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Acmt002001.AdditiononalInformation13~
        + SvcLvlAgrmt  : global::System.Collections.Generic.List~ISO20022.Acmt002001.DocumentToSend4~
        + CshSttlm  : global::System.Collections.Generic.List~ISO20022.Acmt002001.CashSettlement3~
        + WdrwlInvstmtPlan  : global::System.Collections.Generic.List~ISO20022.Acmt002001.InvestmentPlan17~
        + SvgsInvstmtPlan  : global::System.Collections.Generic.List~ISO20022.Acmt002001.InvestmentPlan17~
        + NewIsseAllcn  : ISO20022.Acmt002001.NewIssueAllocation2
        + Plcmnt  : ISO20022.Acmt002001.ReferredAgent3
        + Intrmies  : global::System.Collections.Generic.List~ISO20022.Acmt002001.Intermediary46~
        + AcctPties  : ISO20022.Acmt002001.AccountParties17
        + InvstmtAcct  : ISO20022.Acmt002001.InvestmentAccount74
        + ConfDtls  : ISO20022.Acmt002001.AccountManagementConfirmation5
        + RltdRef  : ISO20022.Acmt002001.AdditionalReference13
        + OrdrRef  : ISO20022.Acmt002001.InvestmentFundOrder4
    }
    ISO20022.Acmt002001.AccountDetailsConfirmationV08 *-- ISO20022.Acmt002001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt002001.AccountDetailsConfirmationV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt002001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Acmt002001.Extension1>||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Acmt002001.MarketPracticeVersion1||XmlElement()||
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Acmt002001.AdditiononalInformation13>||XmlElement()||
|+|SvcLvlAgrmt|global::System.Collections.Generic.List<ISO20022.Acmt002001.DocumentToSend4>||XmlElement()||
|+|CshSttlm|global::System.Collections.Generic.List<ISO20022.Acmt002001.CashSettlement3>||XmlElement()||
|+|WdrwlInvstmtPlan|global::System.Collections.Generic.List<ISO20022.Acmt002001.InvestmentPlan17>||XmlElement()||
|+|SvgsInvstmtPlan|global::System.Collections.Generic.List<ISO20022.Acmt002001.InvestmentPlan17>||XmlElement()||
|+|NewIsseAllcn|ISO20022.Acmt002001.NewIssueAllocation2||XmlElement()||
|+|Plcmnt|ISO20022.Acmt002001.ReferredAgent3||XmlElement()||
|+|Intrmies|global::System.Collections.Generic.List<ISO20022.Acmt002001.Intermediary46>||XmlElement()||
|+|AcctPties|ISO20022.Acmt002001.AccountParties17||XmlElement()||
|+|InvstmtAcct|ISO20022.Acmt002001.InvestmentAccount74||XmlElement()||
|+|ConfDtls|ISO20022.Acmt002001.AccountManagementConfirmation5||XmlElement()||
|+|RltdRef|ISO20022.Acmt002001.AdditionalReference13||XmlElement()||
|+|OrdrRef|ISO20022.Acmt002001.InvestmentFundOrder4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""SvcLvlAgrmt""",SvcLvlAgrmt),validListMax("""SvcLvlAgrmt""",SvcLvlAgrmt,30),validElement(SvcLvlAgrmt),validList("""CshSttlm""",CshSttlm),validListMax("""CshSttlm""",CshSttlm,8),validElement(CshSttlm),validList("""WdrwlInvstmtPlan""",WdrwlInvstmtPlan),validListMax("""WdrwlInvstmtPlan""",WdrwlInvstmtPlan,10),validElement(WdrwlInvstmtPlan),validList("""SvgsInvstmtPlan""",SvgsInvstmtPlan),validListMax("""SvgsInvstmtPlan""",SvgsInvstmtPlan,50),validElement(SvgsInvstmtPlan),validElement(NewIsseAllcn),validElement(Plcmnt),validList("""Intrmies""",Intrmies),validElement(Intrmies),validElement(AcctPties),validElement(InvstmtAcct),validElement(ConfDtls),validElement(RltdRef),validElement(OrdrRef),validElement(MsgId))|

