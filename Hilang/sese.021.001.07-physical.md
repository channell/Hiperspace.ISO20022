# sese.021.001.07-physical
```mermaid
classDiagram
    class ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese021001.SupplementaryData1~
        # BlckChainAdrOrWllt  : ISO20022.Sese021001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese021001.SecuritiesAccount22
        # AcctOwnr  : ISO20022.Sese021001.PartyIdentification144
        # StsAdvcReqd  : ISO20022.Sese021001.DocumentNumber20
    }
    ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07 *-- ISO20022.Sese021001.SupplementaryData1
    ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07 *-- ISO20022.Sese021001.BlockChainAddressWallet3
    ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07 *-- ISO20022.Sese021001.SecuritiesAccount22
    ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07 *-- ISO20022.Sese021001.PartyIdentification144
    ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07 *-- ISO20022.Sese021001.DocumentNumber20
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese021001.SecuritiesTransactionStatusQueryV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese021001.SupplementaryData1>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese021001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese021001.SecuritiesAccount22||XmlElement()||
|#|AcctOwnr|ISO20022.Sese021001.PartyIdentification144||XmlElement()||
|#|StsAdvcReqd|ISO20022.Sese021001.DocumentNumber20||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(StsAdvcReqd))|

