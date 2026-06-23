# sese.030.002.09-physical
```mermaid
classDiagram
    class ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Sese030002.SupplementaryData1~
        # AddtlInf  : global::System.Collections.Generic.List~ISO20022.Sese030002.AdditionalInformation28~
        # ReqDtls  : global::System.Collections.Generic.List~ISO20022.Sese030002.RequestDetails29~
        # BlckChainAdrOrWllt  : ISO20022.Sese030002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Sese030002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Sese030002.PartyIdentification156
    }
    ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 *-- ISO20022.Sese030002.SupplementaryData1
    ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 *-- ISO20022.Sese030002.AdditionalInformation28
    ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 *-- ISO20022.Sese030002.RequestDetails29
    ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 *-- ISO20022.Sese030002.BlockChainAddressWallet7
    ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 *-- ISO20022.Sese030002.SecuritiesAccount30
    ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09 *-- ISO20022.Sese030002.PartyIdentification156
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese030002.SecuritiesSettlementConditionsModificationRequest002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Sese030002.SupplementaryData1>||XmlElement()||
|#|AddtlInf|global::System.Collections.Generic.List<ISO20022.Sese030002.AdditionalInformation28>||XmlElement()||
|#|ReqDtls|global::System.Collections.Generic.List<ISO20022.Sese030002.RequestDetails29>||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Sese030002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Sese030002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Sese030002.PartyIdentification156||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""AddtlInf""",AddtlInf),validElement(AddtlInf),validRequired("""ReqDtls""",ReqDtls),validList("""ReqDtls""",ReqDtls),validElement(ReqDtls),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr))|

