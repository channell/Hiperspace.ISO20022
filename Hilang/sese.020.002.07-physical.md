# sese.020.002.07-physical
```mermaid
classDiagram
    class ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese020002.SupplementaryData1~
        # FxCxl  : ISO20022.Sese020002.FXCancellation4Choice
        # CxlRsn  : ISO20022.Sese020002.CancellationReason27
        # TxDtls  : ISO20022.Sese020002.TransactionDetails160
        # BlckChainAdrOrWllt  : ISO20022.Sese020002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese020002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Sese020002.PartyIdentification156
        # PrcrTxId  : String
        # MktInfrstrctrTxId  : String
        # AcctSvcrTxId  : String
        # AcctOwnrTxId  : ISO20022.Sese020002.References60Choice
    }
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.SupplementaryData1
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.FXCancellation4Choice
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.CancellationReason27
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.TransactionDetails160
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.BlockChainAddressWallet7
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.SecuritiesAccount30
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.PartyIdentification156
    ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07 *-- ISO20022.Sese020002.References60Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese020002.SecuritiesTransactionCancellationRequest002V07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese020002.SupplementaryData1>||XmlElement()||
|#|FxCxl|ISO20022.Sese020002.FXCancellation4Choice||XmlElement()||
|#|CxlRsn|ISO20022.Sese020002.CancellationReason27||XmlElement()||
|#|TxDtls|ISO20022.Sese020002.TransactionDetails160||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese020002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese020002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Sese020002.PartyIdentification156||XmlElement()||
|#|PrcrTxId|String||XmlElement()||
|#|MktInfrstrctrTxId|String||XmlElement()||
|#|AcctSvcrTxId|String||XmlElement()||
|#|AcctOwnrTxId|ISO20022.Sese020002.References60Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(FxCxl),validElement(CxlRsn),validElement(TxDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""PrcrTxId""",PrcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""MktInfrstrctrTxId""",MktInfrstrctrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""AcctSvcrTxId""",AcctSvcrTxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validElement(AcctOwnrTxId))|

