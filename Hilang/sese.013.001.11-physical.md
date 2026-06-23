# sese.013.001.11-physical
```mermaid
classDiagram
    class ISO20022.Sese013001.PortfolioTransferConfirmationV11 {
        # Xtnsn  : global::System.Collections.Generic.List~ISO20022.Sese013001.Extension1~
        # MktPrctcVrsn  : ISO20022.Sese013001.MarketPracticeVersion1
        # PdctTrf  : global::System.Collections.Generic.List~ISO20022.Sese013001.PortfolioTransfer10~
        # Trfee  : ISO20022.Sese013001.PartyIdentification132
        # NmneeAcct  : ISO20022.Sese013001.InvestmentAccount69
        # TrfrAcct  : ISO20022.Sese013001.InvestmentAccount69
        # OthrCorpInvstr  : global::System.Collections.Generic.List~ISO20022.Sese013001.Organisation36~
        # ScndryCorpInvstr  : ISO20022.Sese013001.Organisation36
        # PmryCorpInvstr  : ISO20022.Sese013001.Organisation36
        # OthrIndvInvstr  : global::System.Collections.Generic.List~ISO20022.Sese013001.IndividualPerson8~
        # ScndryIndvInvstr  : ISO20022.Sese013001.IndividualPerson8
        # RegdHldr  : ISO20022.Sese013001.IndividualPerson8
        # PmryIndvInvstr  : ISO20022.Sese013001.IndividualPerson8
        # RltdRef  : ISO20022.Sese013001.AdditionalReference10
        # PrvsRef  : ISO20022.Sese013001.AdditionalReference10
        # PoolRef  : ISO20022.Sese013001.AdditionalReference11
        # MsgRef  : ISO20022.Sese013001.MessageIdentification1
    }
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.Extension1
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.MarketPracticeVersion1
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.PortfolioTransfer10
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.PartyIdentification132
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.InvestmentAccount69
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.InvestmentAccount69
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.Organisation36
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.Organisation36
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.Organisation36
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.IndividualPerson8
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.IndividualPerson8
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.IndividualPerson8
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.IndividualPerson8
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.AdditionalReference10
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.AdditionalReference10
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.AdditionalReference11
    ISO20022.Sese013001.PortfolioTransferConfirmationV11 *-- ISO20022.Sese013001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese013001.PortfolioTransferConfirmationV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Xtnsn|global::System.Collections.Generic.List<ISO20022.Sese013001.Extension1>||XmlElement()||
|#|MktPrctcVrsn|ISO20022.Sese013001.MarketPracticeVersion1||XmlElement()||
|#|PdctTrf|global::System.Collections.Generic.List<ISO20022.Sese013001.PortfolioTransfer10>||XmlElement()||
|#|Trfee|ISO20022.Sese013001.PartyIdentification132||XmlElement()||
|#|NmneeAcct|ISO20022.Sese013001.InvestmentAccount69||XmlElement()||
|#|TrfrAcct|ISO20022.Sese013001.InvestmentAccount69||XmlElement()||
|#|OthrCorpInvstr|global::System.Collections.Generic.List<ISO20022.Sese013001.Organisation36>||XmlElement()||
|#|ScndryCorpInvstr|ISO20022.Sese013001.Organisation36||XmlElement()||
|#|PmryCorpInvstr|ISO20022.Sese013001.Organisation36||XmlElement()||
|#|OthrIndvInvstr|global::System.Collections.Generic.List<ISO20022.Sese013001.IndividualPerson8>||XmlElement()||
|#|ScndryIndvInvstr|ISO20022.Sese013001.IndividualPerson8||XmlElement()||
|#|RegdHldr|ISO20022.Sese013001.IndividualPerson8||XmlElement()||
|#|PmryIndvInvstr|ISO20022.Sese013001.IndividualPerson8||XmlElement()||
|#|RltdRef|ISO20022.Sese013001.AdditionalReference10||XmlElement()||
|#|PrvsRef|ISO20022.Sese013001.AdditionalReference10||XmlElement()||
|#|PoolRef|ISO20022.Sese013001.AdditionalReference11||XmlElement()||
|#|MsgRef|ISO20022.Sese013001.MessageIdentification1||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validElement(MktPrctcVrsn),validRequired("""PdctTrf""",PdctTrf),validList("""PdctTrf""",PdctTrf),validElement(PdctTrf),validElement(Trfee),validElement(NmneeAcct),validElement(TrfrAcct),validList("""OthrCorpInvstr""",OthrCorpInvstr),validElement(OthrCorpInvstr),validElement(ScndryCorpInvstr),validElement(PmryCorpInvstr),validList("""OthrIndvInvstr""",OthrIndvInvstr),validElement(OthrIndvInvstr),validElement(ScndryIndvInvstr),validElement(RegdHldr),validElement(PmryIndvInvstr),validElement(RltdRef),validElement(PrvsRef),validElement(PoolRef),validElement(MsgRef))|

