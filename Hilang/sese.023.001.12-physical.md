# sese.023.001.12-physical
```mermaid
classDiagram
    class ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese023001.SupplementaryData1~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese023001.RegistrationParameters6
        # OthrBizPties  : ISO20022.Sese023001.OtherParties43
        # DgtlNtwkFee  : ISO20022.Sese023001.NetworkFee1
        # OthrAmts  : ISO20022.Sese023001.OtherAmounts45
        # SttlmAmt  : ISO20022.Sese023001.AmountAndDirection94
        # CshPties  : ISO20022.Sese023001.CashParties41
        # RcvgSttlmPties  : ISO20022.Sese023001.SettlementParties126
        # DlvrgSttlmPties  : ISO20022.Sese023001.SettlementParties126
        # StgSttlmInstrDtls  : ISO20022.Sese023001.StandingSettlementInstruction20
        # SttlmParams  : ISO20022.Sese023001.SettlementDetails219
        # QtyAndAcctDtls  : ISO20022.Sese023001.QuantityAndAccount117
        # FinInstrmAttrbts  : ISO20022.Sese023001.FinancialInstrumentAttributes111
        # FinInstrmId  : ISO20022.Sese023001.SecurityIdentification19
        # TradDtls  : ISO20022.Sese023001.SecuritiesTradeDetails142
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese023001.Linkages64~
        # NbCounts  : ISO20022.Sese023001.NumberCount2Choice
        # SttlmTpAndAddtlParams  : ISO20022.Sese023001.SettlementTypeAndAdditionalParameters23
        # TxId  : String
    }
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SupplementaryData1
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.RegistrationParameters6
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.OtherParties43
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.NetworkFee1
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.OtherAmounts45
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.AmountAndDirection94
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.CashParties41
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SettlementParties126
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SettlementParties126
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.StandingSettlementInstruction20
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SettlementDetails219
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.QuantityAndAccount117
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.FinancialInstrumentAttributes111
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SecurityIdentification19
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SecuritiesTradeDetails142
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.Linkages64
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.NumberCount2Choice
    ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12 *-- ISO20022.Sese023001.SettlementTypeAndAdditionalParameters23
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese023001.SecuritiesSettlementTransactionInstructionV12


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese023001.SupplementaryData1>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese023001.RegistrationParameters6||XmlElement()||
|#|OthrBizPties|ISO20022.Sese023001.OtherParties43||XmlElement()||
|#|DgtlNtwkFee|ISO20022.Sese023001.NetworkFee1||XmlElement()||
|#|OthrAmts|ISO20022.Sese023001.OtherAmounts45||XmlElement()||
|#|SttlmAmt|ISO20022.Sese023001.AmountAndDirection94||XmlElement()||
|#|CshPties|ISO20022.Sese023001.CashParties41||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese023001.SettlementParties126||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese023001.SettlementParties126||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese023001.StandingSettlementInstruction20||XmlElement()||
|#|SttlmParams|ISO20022.Sese023001.SettlementDetails219||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese023001.QuantityAndAccount117||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese023001.FinancialInstrumentAttributes111||XmlElement()||
|#|FinInstrmId|ISO20022.Sese023001.SecurityIdentification19||XmlElement()||
|#|TradDtls|ISO20022.Sese023001.SecuritiesTradeDetails142||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese023001.Linkages64>||XmlElement()||
|#|NbCounts|ISO20022.Sese023001.NumberCount2Choice||XmlElement()||
|#|SttlmTpAndAddtlParams|ISO20022.Sese023001.SettlementTypeAndAdditionalParameters23||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(DgtlNtwkFee),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validElement(SttlmTpAndAddtlParams))|

