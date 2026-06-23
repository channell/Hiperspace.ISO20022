# sese.025.001.12-physical
```mermaid
classDiagram
    class ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese025001.SupplementaryData1~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese025001.RegistrationParameters6
        # OthrBizPties  : ISO20022.Sese025001.OtherParties43
        # DgtlNtwkFee  : ISO20022.Sese025001.NetworkFee1
        # OthrAmts  : ISO20022.Sese025001.OtherAmounts46
        # SttldAmt  : ISO20022.Sese025001.AmountAndDirection94
        # CshPties  : ISO20022.Sese025001.CashParties41
        # RcvgSttlmPties  : ISO20022.Sese025001.SettlementParties126
        # DlvrgSttlmPties  : ISO20022.Sese025001.SettlementParties126
        # StgSttlmInstrDtls  : ISO20022.Sese025001.StandingSettlementInstruction20
        # SttlmParams  : ISO20022.Sese025001.SettlementDetails214
        # QtyAndAcctDtls  : ISO20022.Sese025001.QuantityAndAccount115
        # FinInstrmAttrbts  : ISO20022.Sese025001.FinancialInstrumentAttributes111
        # FinInstrmId  : ISO20022.Sese025001.SecurityIdentification19
        # TradDtls  : ISO20022.Sese025001.SecuritiesTradeDetails143
        # AddtlParams  : ISO20022.Sese025001.AdditionalParameters29
        # Lnkgs  : ISO20022.Sese025001.Linkages41
        # TxIdDtls  : ISO20022.Sese025001.SettlementTypeAndIdentification29
    }
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SupplementaryData1
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.RegistrationParameters6
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.OtherParties43
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.NetworkFee1
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.OtherAmounts46
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.AmountAndDirection94
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.CashParties41
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SettlementParties126
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SettlementParties126
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.StandingSettlementInstruction20
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SettlementDetails214
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.QuantityAndAccount115
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.FinancialInstrumentAttributes111
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SecurityIdentification19
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SecuritiesTradeDetails143
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.AdditionalParameters29
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.Linkages41
    ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12 *-- ISO20022.Sese025001.SettlementTypeAndIdentification29
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese025001.SecuritiesSettlementTransactionConfirmationV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese025001.SupplementaryData1>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese025001.RegistrationParameters6||XmlElement()||
|#|OthrBizPties|ISO20022.Sese025001.OtherParties43||XmlElement()||
|#|DgtlNtwkFee|ISO20022.Sese025001.NetworkFee1||XmlElement()||
|#|OthrAmts|ISO20022.Sese025001.OtherAmounts46||XmlElement()||
|#|SttldAmt|ISO20022.Sese025001.AmountAndDirection94||XmlElement()||
|#|CshPties|ISO20022.Sese025001.CashParties41||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese025001.SettlementParties126||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese025001.SettlementParties126||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese025001.StandingSettlementInstruction20||XmlElement()||
|#|SttlmParams|ISO20022.Sese025001.SettlementDetails214||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese025001.QuantityAndAccount115||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese025001.FinancialInstrumentAttributes111||XmlElement()||
|#|FinInstrmId|ISO20022.Sese025001.SecurityIdentification19||XmlElement()||
|#|TradDtls|ISO20022.Sese025001.SecuritiesTradeDetails143||XmlElement()||
|#|AddtlParams|ISO20022.Sese025001.AdditionalParameters29||XmlElement()||
|#|Lnkgs|ISO20022.Sese025001.Linkages41||XmlElement()||
|#|TxIdDtls|ISO20022.Sese025001.SettlementTypeAndIdentification29||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(DgtlNtwkFee),validElement(OthrAmts),validElement(SttldAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validElement(AddtlParams),validElement(Lnkgs),validElement(TxIdDtls))|

