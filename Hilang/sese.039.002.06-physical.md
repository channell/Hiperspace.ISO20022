# sese.039.002.06-physical
```mermaid
classDiagram
    class ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese039002.SupplementaryData1~
        # TxDtls  : ISO20022.Sese039002.TransactionDetails158
        # ModPrcgSts  : ISO20022.Sese039002.ModificationProcessingStatus11Choice
        # TxId  : ISO20022.Sese039002.TransactionIdentifications37
        # BlckChainAdrOrWllt  : ISO20022.Sese039002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese039002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Sese039002.PartyIdentification156
        # ModReqRef  : String
    }
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.SupplementaryData1
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.TransactionDetails158
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.ModificationProcessingStatus11Choice
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.TransactionIdentifications37
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.BlockChainAddressWallet7
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.SecuritiesAccount30
    ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06 *-- ISO20022.Sese039002.PartyIdentification156
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese039002.SecuritiesSettlementTransactionModificationRequestStatusAdvice002V06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese039002.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese039002.TransactionDetails158||XmlElement()||
|#|ModPrcgSts|ISO20022.Sese039002.ModificationProcessingStatus11Choice||XmlElement()||
|#|TxId|ISO20022.Sese039002.TransactionIdentifications37||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese039002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese039002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Sese039002.PartyIdentification156||XmlElement()||
|#|ModReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(ModPrcgSts),validElement(TxId),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""ModReqRef""",ModReqRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

