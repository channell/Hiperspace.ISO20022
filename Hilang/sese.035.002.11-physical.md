# sese.035.002.11-physical
```mermaid
classDiagram
    class ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese035002.SupplementaryData1~
        # OthrBizPties  : ISO20022.Sese035002.OtherParties44
        # OthrAmts  : ISO20022.Sese035002.OtherAmounts42
        # SttldAmt  : ISO20022.Sese035002.AmountAndDirection96
        # CshPties  : ISO20022.Sese035002.CashParties38
        # RcvgSttlmPties  : ISO20022.Sese035002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese035002.SettlementParties105
        # SttlmParams  : ISO20022.Sese035002.SettlementDetails151
        # StgSttlmInstrDtls  : ISO20022.Sese035002.StandingSettlementInstruction19
        # SctiesFincgDtls  : ISO20022.Sese035002.SecuritiesFinancingTransactionDetails46
        # QtyAndAcctDtls  : ISO20022.Sese035002.QuantityAndAccount103
        # FinInstrmAttrbts  : ISO20022.Sese035002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese035002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese035002.SecuritiesTradeDetails124
        # AddtlParams  : ISO20022.Sese035002.AdditionalParameters26
        # TxIdDtls  : ISO20022.Sese035002.TransactionTypeAndAdditionalParameters19
    }
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SupplementaryData1
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.OtherParties44
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.OtherAmounts42
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.AmountAndDirection96
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.CashParties38
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SettlementParties105
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SettlementParties105
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SettlementDetails151
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.StandingSettlementInstruction19
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SecuritiesFinancingTransactionDetails46
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.QuantityAndAccount103
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.FinancialInstrumentAttributes122
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SecurityIdentification20
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.SecuritiesTradeDetails124
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.AdditionalParameters26
    ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11 *-- ISO20022.Sese035002.TransactionTypeAndAdditionalParameters19
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese035002.SecuritiesFinancingConfirmation002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese035002.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Sese035002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese035002.OtherAmounts42||XmlElement()||
|#|SttldAmt|ISO20022.Sese035002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese035002.CashParties38||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese035002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese035002.SettlementParties105||XmlElement()||
|#|SttlmParams|ISO20022.Sese035002.SettlementDetails151||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese035002.StandingSettlementInstruction19||XmlElement()||
|#|SctiesFincgDtls|ISO20022.Sese035002.SecuritiesFinancingTransactionDetails46||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese035002.QuantityAndAccount103||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese035002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese035002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese035002.SecuritiesTradeDetails124||XmlElement()||
|#|AddtlParams|ISO20022.Sese035002.AdditionalParameters26||XmlElement()||
|#|TxIdDtls|ISO20022.Sese035002.TransactionTypeAndAdditionalParameters19||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttldAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validElement(StgSttlmInstrDtls),validElement(SctiesFincgDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validElement(AddtlParams),validElement(TxIdDtls))|

