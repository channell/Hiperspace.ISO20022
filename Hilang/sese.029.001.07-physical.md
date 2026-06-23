# sese.029.001.07-physical
```mermaid
classDiagram
    class ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese029001.SupplementaryData1~
        # TxDtls  : ISO20022.Sese029001.TransactionDetails175
        # BlckChainAdrOrWllt  : ISO20022.Sese029001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese029001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese029001.PartyIdentification144
        # CtrPtyMktInfrstrctrTxId  : String
        # MktInfrstrctrTxId  : String
        # AcctSvcrTxId  : ISO20022.Sese029001.SettlementTypeAndIdentification18
    }
    ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 *-- ISO20022.Sese029001.SupplementaryData1
    ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 *-- ISO20022.Sese029001.TransactionDetails175
    ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 *-- ISO20022.Sese029001.BlockChainAddressWallet3
    ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 *-- ISO20022.Sese029001.SecuritiesAccount19
    ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 *-- ISO20022.Sese029001.PartyIdentification144
    ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07 *-- ISO20022.Sese029001.SettlementTypeAndIdentification18
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese029001.SecuritiesSettlementAllegementRemovalAdviceV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese029001.SupplementaryData1>||XmlElement()||
|#|TxDtls|ISO20022.Sese029001.TransactionDetails175||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese029001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese029001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese029001.PartyIdentification144||XmlElement()||
|#|CtrPtyMktInfrstrctrTxId|String||XmlElement()||
|#|MktInfrstrctrTxId|String||XmlElement()||
|#|AcctSvcrTxId|ISO20022.Sese029001.SettlementTypeAndIdentification18||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(TxDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(AcctSvcrTxId))|

