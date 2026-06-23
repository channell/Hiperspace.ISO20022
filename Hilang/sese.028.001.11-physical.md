# sese.028.001.11-physical
```mermaid
classDiagram
    class ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese028001.SupplementaryData1~
        # OthrBizPties  : ISO20022.Sese028001.OtherParties34
        # OthrAmts  : ISO20022.Sese028001.OtherAmounts32
        # SttlmAmt  : ISO20022.Sese028001.AmountAndDirection88
        # CshPties  : ISO20022.Sese028001.CashParties42
        # RcvgSttlmPties  : ISO20022.Sese028001.SettlementParties126
        # DlvrgSttlmPties  : ISO20022.Sese028001.SettlementParties126
        # SttlmParams  : ISO20022.Sese028001.SettlementDetails187
        # SctiesFincgDtls  : ISO20022.Sese028001.SecuritiesFinancingTransactionDetails55
        # QtyAndAcctDtls  : ISO20022.Sese028001.QuantityAndAccount116
        # FinInstrmAttrbts  : ISO20022.Sese028001.FinancialInstrumentAttributes111
        # FinInstrmId  : ISO20022.Sese028001.SecurityIdentification19
        # TradDtls  : ISO20022.Sese028001.SecuritiesTradeDetails144
        # CtrPtyMktInfrstrctrTxId  : String
        # MktInfrstrctrTxId  : String
        # SttlmTpAndAddtlParams  : ISO20022.Sese028001.SettlementTypeAndAdditionalParameters12
        # TxId  : String
    }
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SupplementaryData1
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.OtherParties34
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.OtherAmounts32
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.AmountAndDirection88
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.CashParties42
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SettlementParties126
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SettlementParties126
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SettlementDetails187
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SecuritiesFinancingTransactionDetails55
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.QuantityAndAccount116
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.FinancialInstrumentAttributes111
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SecurityIdentification19
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SecuritiesTradeDetails144
    ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11 *-- ISO20022.Sese028001.SettlementTypeAndAdditionalParameters12
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese028001.SecuritiesSettlementTransactionAllegementNotificationV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese028001.SupplementaryData1>||XmlElement()||
|#|OthrBizPties|ISO20022.Sese028001.OtherParties34||XmlElement()||
|#|OthrAmts|ISO20022.Sese028001.OtherAmounts32||XmlElement()||
|#|SttlmAmt|ISO20022.Sese028001.AmountAndDirection88||XmlElement()||
|#|CshPties|ISO20022.Sese028001.CashParties42||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese028001.SettlementParties126||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese028001.SettlementParties126||XmlElement()||
|#|SttlmParams|ISO20022.Sese028001.SettlementDetails187||XmlElement()||
|#|SctiesFincgDtls|ISO20022.Sese028001.SecuritiesFinancingTransactionDetails55||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese028001.QuantityAndAccount116||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese028001.FinancialInstrumentAttributes111||XmlElement()||
|#|FinInstrmId|ISO20022.Sese028001.SecurityIdentification19||XmlElement()||
|#|TradDtls|ISO20022.Sese028001.SecuritiesTradeDetails144||XmlElement()||
|#|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|#|MktInfrstrctrTxId|String||XmlElement()||
|#|SttlmTpAndAddtlParams|ISO20022.Sese028001.SettlementTypeAndAdditionalParameters12||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(SttlmParams),validElement(SctiesFincgDtls),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validElement(SttlmTpAndAddtlParams))|

