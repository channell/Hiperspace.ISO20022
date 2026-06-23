# sese.036.001.09-physical
```mermaid
classDiagram
    class ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese036001.SupplementaryData1~
        # OpngSttlmAmt  : ISO20022.Sese036001.AmountAndDirection49
        # RcvgSttlmPties  : ISO20022.Sese036001.SettlementParties127
        # DlvrgSttlmPties  : ISO20022.Sese036001.SettlementParties127
        # SttlmParams  : ISO20022.Sese036001.SettlementDetails148
        # SctiesFincgAddtlDtls  : ISO20022.Sese036001.SecuritiesFinancingTransactionDetails58
        # QtyAndAcctDtls  : ISO20022.Sese036001.QuantityAndAccount119
        # FinInstrmId  : ISO20022.Sese036001.SecurityIdentification19
        # TradDtls  : ISO20022.Sese036001.SecuritiesTradeDetails100
        # TxTpAndModAddtlParams  : ISO20022.Sese036001.TransactionTypeAndAdditionalParameters23
    }
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SupplementaryData1
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.AmountAndDirection49
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SettlementParties127
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SettlementParties127
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SettlementDetails148
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SecuritiesFinancingTransactionDetails58
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.QuantityAndAccount119
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SecurityIdentification19
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.SecuritiesTradeDetails100
    ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09 *-- ISO20022.Sese036001.TransactionTypeAndAdditionalParameters23
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese036001.SecuritiesFinancingModificationInstructionV09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese036001.SupplementaryData1>||XmlElement()||
|#|OpngSttlmAmt|ISO20022.Sese036001.AmountAndDirection49||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese036001.SettlementParties127||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese036001.SettlementParties127||XmlElement()||
|#|SttlmParams|ISO20022.Sese036001.SettlementDetails148||XmlElement()||
|#|SctiesFincgAddtlDtls|ISO20022.Sese036001.SecuritiesFinancingTransactionDetails58||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese036001.QuantityAndAccount119||XmlElement()||
|#|FinInstrmId|ISO20022.Sese036001.SecurityIdentification19||XmlElement()||
|#|TradDtls|ISO20022.Sese036001.SecuritiesTradeDetails100||XmlElement()||
|#|TxTpAndModAddtlParams|ISO20022.Sese036001.TransactionTypeAndAdditionalParameters23||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OpngSttlmAmt),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validElement(SctiesFincgAddtlDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmId),validElement(TradDtls),validElement(TxTpAndModAddtlParams))|

