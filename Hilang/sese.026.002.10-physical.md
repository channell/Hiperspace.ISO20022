# sese.026.002.10-physical
```mermaid
classDiagram
    class ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese026002.SupplementaryData1~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese026002.RegistrationParameters7
        # OthrBizPties  : ISO20022.Sese026002.OtherParties44
        # OthrAmts  : ISO20022.Sese026002.OtherAmounts44
        # SttldAmt  : ISO20022.Sese026002.AmountAndDirection96
        # CshPties  : ISO20022.Sese026002.CashParties40
        # RcvgSttlmPties  : ISO20022.Sese026002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese026002.SettlementParties105
        # StgSttlmInstrDtls  : ISO20022.Sese026002.StandingSettlementInstruction19
        # SttlmParams  : ISO20022.Sese026002.SettlementDetails209
        # QtyAndAcctDtls  : ISO20022.Sese026002.QuantityAndAccount108
        # FinInstrmAttrbts  : ISO20022.Sese026002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese026002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese026002.SecuritiesTradeDetails128
        # AddtlParams  : ISO20022.Sese026002.AdditionalParameters32
        # ConfRef  : String
        # TxIdDtls  : ISO20022.Sese026002.SettlementTypeAndIdentification28
    }
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SupplementaryData1
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.RegistrationParameters7
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.OtherParties44
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.OtherAmounts44
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.AmountAndDirection96
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.CashParties40
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SettlementParties105
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SettlementParties105
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.StandingSettlementInstruction19
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SettlementDetails209
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.QuantityAndAccount108
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.FinancialInstrumentAttributes122
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SecurityIdentification20
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SecuritiesTradeDetails128
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.AdditionalParameters32
    ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10 *-- ISO20022.Sese026002.SettlementTypeAndIdentification28
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese026002.SecuritiesSettlementTransactionReversalAdvice002V10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese026002.SupplementaryData1>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese026002.RegistrationParameters7||XmlElement()||
|#|OthrBizPties|ISO20022.Sese026002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese026002.OtherAmounts44||XmlElement()||
|#|SttldAmt|ISO20022.Sese026002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese026002.CashParties40||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese026002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese026002.SettlementParties105||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese026002.StandingSettlementInstruction19||XmlElement()||
|#|SttlmParams|ISO20022.Sese026002.SettlementDetails209||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese026002.QuantityAndAccount108||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese026002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese026002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese026002.SecuritiesTradeDetails128||XmlElement()||
|#|AddtlParams|ISO20022.Sese026002.AdditionalParameters32||XmlElement()||
|#|ConfRef|String||XmlElement()||
|#|TxIdDtls|ISO20022.Sese026002.SettlementTypeAndIdentification28||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttldAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validElement(AddtlParams),validPattern("""ConfRef""",ConfRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(TxIdDtls))|

