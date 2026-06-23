# sese.020.001.08-physical
```mermaid
classDiagram
    class ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese020001.SupplementaryData1~
        # FxCxl  : ISO20022.Sese020001.FXCancellation3Choice
        # CxlRsn  : ISO20022.Sese020001.CancellationReason23
        # TxDtls  : ISO20022.Sese020001.TransactionDetails172
        # BlckChainAdrOrWllt  : ISO20022.Sese020001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese020001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese020001.PartyIdentification144
        # NonceId  : String
        # PrcrTxId  : String
        # MktInfrstrctrTxId  : String
        # AcctSvcrTxId  : String
        # AcctOwnrTxId  : ISO20022.Sese020001.References45Choice
    }
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.SupplementaryData1
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.FXCancellation3Choice
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.CancellationReason23
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.TransactionDetails172
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.BlockChainAddressWallet3
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.SecuritiesAccount19
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.PartyIdentification144
    ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08 *-- ISO20022.Sese020001.References45Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese020001.SecuritiesTransactionCancellationRequestV08


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese020001.SupplementaryData1>||XmlElement()||
|#|FxCxl|ISO20022.Sese020001.FXCancellation3Choice||XmlElement()||
|#|CxlRsn|ISO20022.Sese020001.CancellationReason23||XmlElement()||
|#|TxDtls|ISO20022.Sese020001.TransactionDetails172||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese020001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese020001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese020001.PartyIdentification144||XmlElement()||
|#|NonceId|String||XmlElement()||
|#|PrcrTxId|String||XmlElement()||
|#|MktInfrstrctrTxId|String||XmlElement()||
|#|AcctSvcrTxId|String||XmlElement()||
|#|AcctOwnrTxId|ISO20022.Sese020001.References45Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(FxCxl),validElement(CxlRsn),validElement(TxDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(AcctOwnrTxId))|

