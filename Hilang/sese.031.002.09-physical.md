# sese.031.002.09-physical
```mermaid
classDiagram
    class ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese031002.SupplementaryData1~
        # PrcgSts  : ISO20022.Sese031002.ProcessingStatus91Choice
        # ReqDtls  : ISO20022.Sese031002.RequestDetails29
        # BlckChainAdrOrWllt  : ISO20022.Sese031002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese031002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Sese031002.PartyIdentification156
        # ReqRef  : String
    }
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.SupplementaryData1
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.ProcessingStatus91Choice
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.RequestDetails29
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.BlockChainAddressWallet7
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.SecuritiesAccount30
    ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09 *-- ISO20022.Sese031002.PartyIdentification156
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese031002.SecuritiesSettlementConditionModificationStatusAdvice002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese031002.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Sese031002.ProcessingStatus91Choice||XmlElement()||
|#|ReqDtls|ISO20022.Sese031002.RequestDetails29||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese031002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese031002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Sese031002.PartyIdentification156||XmlElement()||
|#|ReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(ReqDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validPattern("""ReqRef""",ReqRef,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

