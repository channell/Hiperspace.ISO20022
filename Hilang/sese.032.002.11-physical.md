# sese.032.002.11-physical
```mermaid
classDiagram
    class ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese032002.SupplementaryData1~
        # StsAndRsn  : ISO20022.Sese032002.StatusAndReason29
        # GnrtdRsn  : global::System.Collections.Generic.List~ISO20022.Sese032002.GeneratedReason6~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese032002.RegistrationParameters7
        # OthrBizPties  : ISO20022.Sese032002.OtherParties44
        # OthrAmts  : ISO20022.Sese032002.OtherAmounts43
        # SttlmAmt  : ISO20022.Sese032002.AmountAndDirection96
        # CshPties  : ISO20022.Sese032002.CashParties38
        # RcvgSttlmPties  : ISO20022.Sese032002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese032002.SettlementParties105
        # SttlmParams  : ISO20022.Sese032002.SettlementDetails212
        # QtyAndAcctDtls  : global::System.Collections.Generic.List~ISO20022.Sese032002.QuantityAndAccount104~
        # FinInstrmAttrbts  : ISO20022.Sese032002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese032002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese032002.SecuritiesTradeDetails130
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese032002.Linkages68~
        # NbCounts  : ISO20022.Sese032002.NumberCount2Choice
        # TxIdDtls  : ISO20022.Sese032002.SettlementTypeAndIdentification28
    }
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SupplementaryData1
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.StatusAndReason29
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.GeneratedReason6
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.RegistrationParameters7
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.OtherParties44
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.OtherAmounts43
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.AmountAndDirection96
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.CashParties38
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SettlementParties105
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SettlementParties105
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SettlementDetails212
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.QuantityAndAccount104
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.FinancialInstrumentAttributes122
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SecurityIdentification20
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SecuritiesTradeDetails130
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.Linkages68
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.NumberCount2Choice
    ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11 *-- ISO20022.Sese032002.SettlementTypeAndIdentification28
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese032002.SecuritiesSettlementTransactionGenerationNotification002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese032002.SupplementaryData1>||XmlElement()||
|#|StsAndRsn|ISO20022.Sese032002.StatusAndReason29||XmlElement()||
|#|GnrtdRsn|global::System.Collections.Generic.List<ISO20022.Sese032002.GeneratedReason6>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese032002.RegistrationParameters7||XmlElement()||
|#|OthrBizPties|ISO20022.Sese032002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese032002.OtherAmounts43||XmlElement()||
|#|SttlmAmt|ISO20022.Sese032002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese032002.CashParties38||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese032002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese032002.SettlementParties105||XmlElement()||
|#|SttlmParams|ISO20022.Sese032002.SettlementDetails212||XmlElement()||
|#|QtyAndAcctDtls|global::System.Collections.Generic.List<ISO20022.Sese032002.QuantityAndAccount104>||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese032002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese032002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese032002.SecuritiesTradeDetails130||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese032002.Linkages68>||XmlElement()||
|#|NbCounts|ISO20022.Sese032002.NumberCount2Choice||XmlElement()||
|#|TxIdDtls|ISO20022.Sese032002.SettlementTypeAndIdentification28||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(StsAndRsn),validList("""GnrtdRsn""",GnrtdRsn),validElement(GnrtdRsn),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validRequired("""QtyAndAcctDtls""",QtyAndAcctDtls),validList("""QtyAndAcctDtls""",QtyAndAcctDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validElement(TxIdDtls))|

