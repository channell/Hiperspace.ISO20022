# sese.022.001.07-physical
```mermaid
classDiagram
    class ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese022001.SupplementaryData1~
        # PrcgSts  : ISO20022.Sese022001.ProcessingStatus89Choice
        # StsOrStmtReqd  : ISO20022.Sese022001.StatusOrStatement13Choice
        # BlckChainAdrOrWllt  : ISO20022.Sese022001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese022001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese022001.PartyIdentification144
        # QryDtls  : ISO20022.Sese022001.DocumentIdentification54
    }
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.SupplementaryData1
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.ProcessingStatus89Choice
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.StatusOrStatement13Choice
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.BlockChainAddressWallet3
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.SecuritiesAccount19
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.PartyIdentification144
    ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07 *-- ISO20022.Sese022001.DocumentIdentification54
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese022001.SecuritiesStatusOrStatementQueryStatusAdviceV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese022001.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Sese022001.ProcessingStatus89Choice||XmlElement()||
|#|StsOrStmtReqd|ISO20022.Sese022001.StatusOrStatement13Choice||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese022001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese022001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese022001.PartyIdentification144||XmlElement()||
|#|QryDtls|ISO20022.Sese022001.DocumentIdentification54||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(StsOrStmtReqd),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(QryDtls))|

