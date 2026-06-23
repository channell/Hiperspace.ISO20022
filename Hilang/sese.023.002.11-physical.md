# sese.023.002.11-physical
```mermaid
classDiagram
    class ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese023002.SupplementaryData1~
        # AddtlPhysOrRegnDtls  : ISO20022.Sese023002.RegistrationParameters7
        # OthrBizPties  : ISO20022.Sese023002.OtherParties44
        # OthrAmts  : ISO20022.Sese023002.OtherAmounts43
        # SttlmAmt  : ISO20022.Sese023002.AmountAndDirection96
        # CshPties  : ISO20022.Sese023002.CashParties38
        # RcvgSttlmPties  : ISO20022.Sese023002.SettlementParties105
        # DlvrgSttlmPties  : ISO20022.Sese023002.SettlementParties105
        # StgSttlmInstrDtls  : ISO20022.Sese023002.StandingSettlementInstruction19
        # SttlmParams  : ISO20022.Sese023002.SettlementDetails207
        # QtyAndAcctDtls  : ISO20022.Sese023002.QuantityAndAccount104
        # FinInstrmAttrbts  : ISO20022.Sese023002.FinancialInstrumentAttributes122
        # FinInstrmId  : ISO20022.Sese023002.SecurityIdentification20
        # TradDtls  : ISO20022.Sese023002.SecuritiesTradeDetails131
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Sese023002.Linkages65~
        # NbCounts  : ISO20022.Sese023002.NumberCount2Choice
        # SttlmTpAndAddtlParams  : ISO20022.Sese023002.SettlementTypeAndAdditionalParameters22
        # TxId  : String
    }
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SupplementaryData1
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.RegistrationParameters7
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.OtherParties44
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.OtherAmounts43
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.AmountAndDirection96
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.CashParties38
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SettlementParties105
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SettlementParties105
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.StandingSettlementInstruction19
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SettlementDetails207
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.QuantityAndAccount104
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.FinancialInstrumentAttributes122
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SecurityIdentification20
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SecuritiesTradeDetails131
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.Linkages65
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.NumberCount2Choice
    ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11 *-- ISO20022.Sese023002.SettlementTypeAndAdditionalParameters22
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese023002.SecuritiesSettlementTransactionInstruction002V11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese023002.SupplementaryData1>||XmlElement()||
|#|AddtlPhysOrRegnDtls|ISO20022.Sese023002.RegistrationParameters7||XmlElement()||
|#|OthrBizPties|ISO20022.Sese023002.OtherParties44||XmlElement()||
|#|OthrAmts|ISO20022.Sese023002.OtherAmounts43||XmlElement()||
|#|SttlmAmt|ISO20022.Sese023002.AmountAndDirection96||XmlElement()||
|#|CshPties|ISO20022.Sese023002.CashParties38||XmlElement()||
|#|RcvgSttlmPties|ISO20022.Sese023002.SettlementParties105||XmlElement()||
|#|DlvrgSttlmPties|ISO20022.Sese023002.SettlementParties105||XmlElement()||
|#|StgSttlmInstrDtls|ISO20022.Sese023002.StandingSettlementInstruction19||XmlElement()||
|#|SttlmParams|ISO20022.Sese023002.SettlementDetails207||XmlElement()||
|#|QtyAndAcctDtls|ISO20022.Sese023002.QuantityAndAccount104||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Sese023002.FinancialInstrumentAttributes122||XmlElement()||
|#|FinInstrmId|ISO20022.Sese023002.SecurityIdentification20||XmlElement()||
|#|TradDtls|ISO20022.Sese023002.SecuritiesTradeDetails131||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Sese023002.Linkages65>||XmlElement()||
|#|NbCounts|ISO20022.Sese023002.NumberCount2Choice||XmlElement()||
|#|SttlmTpAndAddtlParams|ISO20022.Sese023002.SettlementTypeAndAdditionalParameters22||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(AddtlPhysOrRegnDtls),validElement(OthrBizPties),validElement(OthrAmts),validElement(SttlmAmt),validElement(CshPties),validElement(RcvgSttlmPties),validElement(DlvrgSttlmPties),validElement(StgSttlmInstrDtls),validElement(SttlmParams),validElement(QtyAndAcctDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(TradDtls),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validElement(SttlmTpAndAddtlParams),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

