# sese.033.002.11-physical
```mermaid
classDiagram
    class ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese033002.SupplementaryData1~
        # OthrBizPties  : ISO20022.Sese033002.OtherParties44
        # OthrAmts  : ISO20022.Sese033002.OtherAmounts43
        # OpngSttlmAmt  : ISO20022.Sese033002.AmountAndDirection96
        # CshPties  : ISO20022.Sese033002.CashParties38
        # RcvgSttlmPties  : ISO20022.Sese033002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese033002.SettlementParties105
        # StgSttlmInstrDtls  : ISO20022.Sese033002.StandingSettlementInstruction19
        # SttlmParams  : ISO20022.Sese033002.SettlementDetails152
        # SctiesFincgDtls  : ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46
        # QtyAndAcctDtls  : ISO20022.Sese033002.QuantityAndAccount104
        # FinInstrmAttrbts  : ISO20022.Sese033002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese033002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese033002.SecuritiesTradeDetails125
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese033002.Linkages65~
        # NbCounts  : ISO20022.Sese033002.NumberCount2Choice
        # TxTpAndAddtlParams  : ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18
        # TxId  : String
    }
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SupplementaryData1
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.OtherParties44
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.OtherAmounts43
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.AmountAndDirection96
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.CashParties38
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SettlementParties105
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SettlementParties105
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.StandingSettlementInstruction19
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SettlementDetails152
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.QuantityAndAccount104
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.FinancialInstrumentAttributes122
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SecurityIdentification20
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.SecuritiesTradeDetails125
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.Linkages65
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.NumberCount2Choice
    ISO20022.Sese033002.SecuritiesFinancingInstruction002V11 *-- ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese033002.SecuritiesFinancingInstruction002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese033002.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Sese033002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese033002.OtherAmounts43||XmlElement()||
|#|OpngSttlmAmt|ISO20022.Sese033002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese033002.CashParties38||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese033002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese033002.SettlementParties105||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese033002.StandingSettlementInstruction19||XmlElement()||
|#|SttlmParams|ISO20022.Sese033002.SettlementDetails152||XmlElement()||
|#|SctiesFincgDtls|ISO20022.Sese033002.SecuritiesFinancingTransactionDetails46||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese033002.QuantityAndAccount104||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese033002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese033002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese033002.SecuritiesTradeDetails125||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese033002.Linkages65>||XmlElement()||
|#|NbCounts|ISO20022.Sese033002.NumberCount2Choice||XmlElement()||
|#|TxTpAndAddtlParams|ISO20022.Sese033002.TransactionTypeAndAdditionalParameters18||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validElement(OthrAmts),validElement(OpngSttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(SctiesFincgDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validElement(TxTpAndAddtlParams),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

