# sese.031.001.10-physical
```mermaid
classDiagram
    class ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese031001.SupplementaryData1~
        # PrcgSts  : ISO20022.Sese031001.ProcessingStatus85Choice
        # ReqDtls  : ISO20022.Sese031001.RequestDetails32
        # BlckChainAdrOrWllt  : ISO20022.Sese031001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese031001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese031001.PartyIdentification144
        # ReqRef  : String
    }
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.SupplementaryData1
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.ProcessingStatus85Choice
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.RequestDetails32
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.BlockChainAddressWallet3
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.SecuritiesAccount19
    ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10 *-- ISO20022.Sese031001.PartyIdentification144
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese031001.SecuritiesSettlementConditionModificationStatusAdviceV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese031001.SupplementaryData1>||XmlElement()||
|#|PrcgSts|ISO20022.Sese031001.ProcessingStatus85Choice||XmlElement()||
|#|ReqDtls|ISO20022.Sese031001.RequestDetails32||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese031001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese031001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese031001.PartyIdentification144||XmlElement()||
|#|ReqRef|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(PrcgSts),validElement(ReqDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr))|

