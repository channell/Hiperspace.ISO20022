# sese.032.001.12-physical
```mermaid
classDiagram
    class ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese032001.SupplementaryData1~
        # StsAndRsn  : ISO20022.Sese032001.StatusAndReason48
        # GnrtdRsn  : global::System.Collections.Generic.List~ISO20022.Sese032001.GeneratedReason5~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese032001.RegistrationParameters6
        # OthrBizPties  : ISO20022.Sese032001.OtherParties43
        # DgtlNtwkFee  : ISO20022.Sese032001.NetworkFee1
        # OthrAmts  : ISO20022.Sese032001.OtherAmounts45
        # SttlmAmt  : ISO20022.Sese032001.AmountAndDirection94
        # CshPties  : ISO20022.Sese032001.CashParties41
        # RcvgSttlmPties  : ISO20022.Sese032001.SettlementParties126
        # DlvrgSttlmPties  : ISO20022.Sese032001.SettlementParties126
        # SttlmParams  : ISO20022.Sese032001.SettlementDetails217
        # QtyAndAcctDtls  : global::System.Collections.Generic.List~ISO20022.Sese032001.QuantityAndAccount117~
        # FinInstrmAttrbts  : ISO20022.Sese032001.FinancialInstrumentAttributes111
        # FinInstrmId  : ISO20022.Sese032001.SecurityIdentification19
        # TradDtls  : ISO20022.Sese032001.SecuritiesTradeDetails145
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese032001.Linkages61~
        # NbCounts  : ISO20022.Sese032001.NumberCount2Choice
        # TxIdDtls  : ISO20022.Sese032001.SettlementTypeAndIdentification29
    }
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SupplementaryData1
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.StatusAndReason48
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.GeneratedReason5
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.RegistrationParameters6
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.OtherParties43
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.NetworkFee1
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.OtherAmounts45
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.AmountAndDirection94
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.CashParties41
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SettlementParties126
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SettlementParties126
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SettlementDetails217
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.QuantityAndAccount117
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.FinancialInstrumentAttributes111
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SecurityIdentification19
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SecuritiesTradeDetails145
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.Linkages61
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.NumberCount2Choice
    ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12 *-- ISO20022.Sese032001.SettlementTypeAndIdentification29
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese032001.SecuritiesSettlementTransactionGenerationNotificationV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese032001.SupplementaryData1>||XmlElement()||
|#|StsAndRsn|ISO20022.Sese032001.StatusAndReason48||XmlElement()||
|#|GnrtdRsn|global::System.Collections.Generic.List<ISO20022.Sese032001.GeneratedReason5>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese032001.RegistrationParameters6||XmlElement()||
|#|OthrBizPties|ISO20022.Sese032001.OtherParties43||XmlElement()||
|#|DgtlNtwkFee|ISO20022.Sese032001.NetworkFee1||XmlElement()||
|#|OthrAmts|ISO20022.Sese032001.OtherAmounts45||XmlElement()||
|#|SttlmAmt|ISO20022.Sese032001.AmountAndDirection94||XmlElement()||
|#|CshPties|ISO20022.Sese032001.CashParties41||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese032001.SettlementParties126||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese032001.SettlementParties126||XmlElement()||
|#|SttlmParams|ISO20022.Sese032001.SettlementDetails217||XmlElement()||
|#|QtyAndAcctDtls|global::System.Collections.Generic.List<ISO20022.Sese032001.QuantityAndAccount117>||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese032001.FinancialInstrumentAttributes111||XmlElement()||
|#|FinInstrmId|ISO20022.Sese032001.SecurityIdentification19||XmlElement()||
|#|TradDtls|ISO20022.Sese032001.SecuritiesTradeDetails145||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese032001.Linkages61>||XmlElement()||
|#|NbCounts|ISO20022.Sese032001.NumberCount2Choice||XmlElement()||
|#|TxIdDtls|ISO20022.Sese032001.SettlementTypeAndIdentification29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(StsAndRsn),validList("""GnrtdRsn""",GnrtdRsn),validElement(GnrtdRsn),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(DgtlNtwkFee),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validRequired("""QtyAndAcctDtls""",QtyAndAcctDtls),validList("""QtyAndAcctDtls""",QtyAndAcctDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validElement(TxIdDtls))|

