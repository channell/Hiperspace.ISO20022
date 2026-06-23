# sese.028.002.10-physical
```mermaid
classDiagram
    class ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese028002.SupplementaryData1~
        # OthrBizPties  : ISO20022.Sese028002.OtherParties37
        # OthrAmts  : ISO20022.Sese028002.OtherAmounts36
        # SttlmAmt  : ISO20022.Sese028002.AmountAndDirection92
        # CshPties  : ISO20022.Sese028002.CashParties40
        # RcvgSttlmPties  : ISO20022.Sese028002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese028002.SettlementParties105
        # SttlmParams  : ISO20022.Sese028002.SettlementDetails191
        # SctiesFincgDtls  : ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50
        # QtyAndAcctDtls  : ISO20022.Sese028002.QuantityAndAccount106
        # FinInstrmAttrbts  : ISO20022.Sese028002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese028002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese028002.SecuritiesTradeDetails126
        # CtrPtyMktInfrstrctrTxId  : String
        # MktInfrstrctrTxId  : String
        # SttlmTpAndAddtlParams  : ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15
        # TxId  : String
    }
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SupplementaryData1
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.OtherParties37
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.OtherAmounts36
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.AmountAndDirection92
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.CashParties40
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementParties105
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementParties105
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementDetails191
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.QuantityAndAccount106
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.FinancialInstrumentAttributes122
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SecurityIdentification20
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SecuritiesTradeDetails126
    ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10 *-- ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese028002.SecuritiesSettlementTransactionAllegementNotification002V10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese028002.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Sese028002.OtherParties37||XmlElement()||
|#|OthrAmts|ISO20022.Sese028002.OtherAmounts36||XmlElement()||
|#|SttlmAmt|ISO20022.Sese028002.AmountAndDirection92||XmlElement()||
|#|CshPties|ISO20022.Sese028002.CashParties40||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese028002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese028002.SettlementParties105||XmlElement()||
|#|SttlmParams|ISO20022.Sese028002.SettlementDetails191||XmlElement()||
|#|SctiesFincgDtls|ISO20022.Sese028002.SecuritiesFinancingTransactionDetails50||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese028002.QuantityAndAccount106||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese028002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese028002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese028002.SecuritiesTradeDetails126||XmlElement()||
|#|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|#|MktInfrstrctrTxId|String||XmlElement()||
|#|SttlmTpAndAddtlParams|ISO20022.Sese028002.SettlementTypeAndAdditionalParameters15||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validElement(SctiesFincgDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(SttlmTpAndAddtlParams),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

