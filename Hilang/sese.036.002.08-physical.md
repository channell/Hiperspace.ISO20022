# sese.036.002.08-physical
```mermaid
classDiagram
    class ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese036002.SupplementaryData1~
        # OpngSttlmAmt  : ISO20022.Sese036002.AmountAndDirection66
        # RcvgSttlmPties  : ISO20022.Sese036002.SettlementParties107
        # DlvrgSttlmPties  : ISO20022.Sese036002.SettlementParties107
        # SttlmParams  : ISO20022.Sese036002.SettlementDetails172
        # SctiesFincgAddtlDtls  : ISO20022.Sese036002.SecuritiesFinancingTransactionDetails48
        # QtyAndAcctDtls  : ISO20022.Sese036002.QuantityAndAccount105
        # FinInstrmId  : ISO20022.Sese036002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese036002.SecuritiesTradeDetails103
        # TxTpAndModAddtlParams  : ISO20022.Sese036002.TransactionTypeAndAdditionalParameters20
    }
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SupplementaryData1
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.AmountAndDirection66
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SettlementParties107
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SettlementParties107
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SettlementDetails172
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SecuritiesFinancingTransactionDetails48
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.QuantityAndAccount105
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SecurityIdentification20
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.SecuritiesTradeDetails103
    ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08 *-- ISO20022.Sese036002.TransactionTypeAndAdditionalParameters20
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese036002.SecuritiesFinancingModificationInstruction002V08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese036002.SupplementaryData1>||XmlElement()||
|#|OpngSttlmAmt|ISO20022.Sese036002.AmountAndDirection66||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese036002.SettlementParties107||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese036002.SettlementParties107||XmlElement()||
|#|SttlmParams|ISO20022.Sese036002.SettlementDetails172||XmlElement()||
|#|SctiesFincgAddtlDtls|ISO20022.Sese036002.SecuritiesFinancingTransactionDetails48||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese036002.QuantityAndAccount105||XmlElement()||
|#|FinInstrmId|ISO20022.Sese036002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese036002.SecuritiesTradeDetails103||XmlElement()||
|#|TxTpAndModAddtlParams|ISO20022.Sese036002.TransactionTypeAndAdditionalParameters20||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OpngSttlmAmt),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validElement(SctiesFincgAddtlDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmId),validElement(TradDtls),validElement(TxTpAndModAddtlParams))|

