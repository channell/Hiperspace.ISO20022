# sese.039.001.07-physical
```mermaid
classDiagram
    class ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese039001.SupplementaryData1~
        # TxDtls  : ISO20022.Sese039001.TransactionDetails171
        # ModPrcgSts  : ISO20022.Sese039001.ModificationProcessingStatus10Choice
        # TxId  : ISO20022.Sese039001.TransactionIdentifications33
        # BlckChainAdrOrWllt  : ISO20022.Sese039001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese039001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese039001.PartyIdentification144
        # ModReqRef  : String
    }
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.SupplementaryData1
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.TransactionDetails171
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.ModificationProcessingStatus10Choice
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.TransactionIdentifications33
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.BlockChainAddressWallet3
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.SecuritiesAccount19
    ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07 *-- ISO20022.Sese039001.PartyIdentification144
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese039001.SecuritiesSettlementTransactionModificationRequestStatusAdviceV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese039001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese039001.TransactionDetails171||XmlElement()||
|#|ModPrcgSts|ISO20022.Sese039001.ModificationProcessingStatus10Choice||XmlElement()||
|#|TxId|ISO20022.Sese039001.TransactionIdentifications33||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese039001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese039001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese039001.PartyIdentification144||XmlElement()||
|#|ModReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(ModPrcgSts),validElement(TxId),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr))|

