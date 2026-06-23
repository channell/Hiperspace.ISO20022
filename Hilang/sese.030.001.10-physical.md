# sese.030.001.10-physical
```mermaid
classDiagram
    class ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese030001.SupplementaryData1~
        # AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese030001.AdditionalInformation26~
        # ReqDtls  : global::System.Collections.Generic.List~ISO20022.Sese030001.RequestDetails31~
        # BlckChainAdrOrWllt  : ISO20022.Sese030001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Sese030001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Sese030001.PartyIdentification144
    }
    ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 *-- ISO20022.Sese030001.SupplementaryData1
    ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 *-- ISO20022.Sese030001.AdditionalInformation26
    ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 *-- ISO20022.Sese030001.RequestDetails31
    ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 *-- ISO20022.Sese030001.BlockChainAddressWallet3
    ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 *-- ISO20022.Sese030001.SecuritiesAccount19
    ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10 *-- ISO20022.Sese030001.PartyIdentification144
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese030001.SecuritiesSettlementConditionsModificationRequestV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese030001.SupplementaryData1>||XmlElement()||
|#|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese030001.AdditionalInformation26>||XmlElement()||
|#|ReqDtls|global::System.Collections.Generic.List<ISO20022.Sese030001.RequestDetails31>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese030001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese030001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Sese030001.PartyIdentification144||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validRequired("""ReqDtls""",ReqDtls),validList("""ReqDtls""",ReqDtls),validElement(ReqDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr))|

