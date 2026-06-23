# acmt.001.001.08-physical
```mermaid
classDiagram
    class ISO20022.Acmt001001.AccountOpeningInstructionV08 {
        # MsgId  : ISO20022.Acmt001001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Acmt001001.Extension1~
        + MktPrctcVrsn  : ISO20022.Acmt001001.MarketPracticeVersion1
        + AddtlInf  : global::System.Collections.Generic.List~ISO20022.Acmt001001.AdditiononalInformation13~
        + SvcLvlAgrmt  : global::System.Collections.Generic.List~ISO20022.Acmt001001.DocumentToSend4~
        + CshSttlm  : global::System.Collections.Generic.List~ISO20022.Acmt001001.CashSettlement3~
        + WdrwlInvstmtPlan  : global::System.Collections.Generic.List~ISO20022.Acmt001001.InvestmentPlan17~
        + SvgsInvstmtPlan  : global::System.Collections.Generic.List~ISO20022.Acmt001001.InvestmentPlan17~
        + NewIsseAllcn  : ISO20022.Acmt001001.NewIssueAllocation2
        + Plcmnt  : ISO20022.Acmt001001.ReferredAgent3
        + Intrmies  : global::System.Collections.Generic.List~ISO20022.Acmt001001.Intermediary46~
        + AcctPties  : ISO20022.Acmt001001.AccountParties17
        + InvstmtAcct  : ISO20022.Acmt001001.InvestmentAccount73
        + InstrDtls  : ISO20022.Acmt001001.InvestmentAccountOpening4
        + PrvsRef  : ISO20022.Acmt001001.AdditionalReference13
        + OrdrRef  : ISO20022.Acmt001001.InvestmentFundOrder4
    }
    ISO20022.Acmt001001.AccountOpeningInstructionV08 *-- ISO20022.Acmt001001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Acmt001001.AccountOpeningInstructionV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Acmt001001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Acmt001001.Extension1>||XmlElement()||
|+|MktPrctcVrsn|ISO20022.Acmt001001.MarketPracticeVersion1||XmlElement()||
|+|AddtlInf|global::System.Collections.Generic.List<ISO20022.Acmt001001.AdditiononalInformation13>||XmlElement()||
|+|SvcLvlAgrmt|global::System.Collections.Generic.List<ISO20022.Acmt001001.DocumentToSend4>||XmlElement()||
|+|CshSttlm|global::System.Collections.Generic.List<ISO20022.Acmt001001.CashSettlement3>||XmlElement()||
|+|WdrwlInvstmtPlan|global::System.Collections.Generic.List<ISO20022.Acmt001001.InvestmentPlan17>||XmlElement()||
|+|SvgsInvstmtPlan|global::System.Collections.Generic.List<ISO20022.Acmt001001.InvestmentPlan17>||XmlElement()||
|+|NewIsseAllcn|ISO20022.Acmt001001.NewIssueAllocation2||XmlElement()||
|+|Plcmnt|ISO20022.Acmt001001.ReferredAgent3||XmlElement()||
|+|Intrmies|global::System.Collections.Generic.List<ISO20022.Acmt001001.Intermediary46>||XmlElement()||
|+|AcctPties|ISO20022.Acmt001001.AccountParties17||XmlElement()||
|+|InvstmtAcct|ISO20022.Acmt001001.InvestmentAccount73||XmlElement()||
|+|InstrDtls|ISO20022.Acmt001001.InvestmentAccountOpening4||XmlElement()||
|+|PrvsRef|ISO20022.Acmt001001.AdditionalReference13||XmlElement()||
|+|OrdrRef|ISO20022.Acmt001001.InvestmentFundOrder4||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validList("""SvcLvlAgrmt""",SvcLvlAgrmt),validListMax("""SvcLvlAgrmt""",SvcLvlAgrmt,30),validElement(SvcLvlAgrmt),validList("""CshSttlm""",CshSttlm),validListMax("""CshSttlm""",CshSttlm,8),validElement(CshSttlm),validList("""WdrwlInvstmtPlan""",WdrwlInvstmtPlan),validListMax("""WdrwlInvstmtPlan""",WdrwlInvstmtPlan,10),validElement(WdrwlInvstmtPlan),validList("""SvgsInvstmtPlan""",SvgsInvstmtPlan),validListMax("""SvgsInvstmtPlan""",SvgsInvstmtPlan,50),validElement(SvgsInvstmtPlan),validElement(NewIsseAllcn),validElement(Plcmnt),validList("""Intrmies""",Intrmies),validElement(Intrmies),validElement(AcctPties),validElement(InvstmtAcct),validElement(InstrDtls),validElement(PrvsRef),validElement(OrdrRef),validElement(MsgId))|

