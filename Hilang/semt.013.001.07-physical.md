# semt.013.001.07-physical
```mermaid
classDiagram
    class ISO20022.Semt013001.IntraPositionMovementInstructionV07 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt013001.SupplementaryData1~
        # IntraPosDtls  : ISO20022.Semt013001.IntraPositionDetails58
        # FinInstrmAttrbts  : ISO20022.Semt013001.FinancialInstrumentAttributes112
        # FinInstrmId  : ISO20022.Semt013001.SecurityIdentification19
        # SfkpgPlc  : ISO20022.Semt013001.SafekeepingPlaceFormat41Choice
        # BlckChainAdrOrWllt  : ISO20022.Semt013001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt013001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt013001.PartyIdentification127Choice
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Semt013001.Linkages59~
        # NbCounts  : ISO20022.Semt013001.NumberCount1Choice
        # CorpActnEvtId  : String
        # TxId  : String
    }
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.SupplementaryData1
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.IntraPositionDetails58
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.FinancialInstrumentAttributes112
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.SecurityIdentification19
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.SafekeepingPlaceFormat41Choice
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.BlockChainAddressWallet3
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.SecuritiesAccount19
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.PartyIdentification127Choice
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.Linkages59
    ISO20022.Semt013001.IntraPositionMovementInstructionV07 *-- ISO20022.Semt013001.NumberCount1Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt013001.IntraPositionMovementInstructionV07


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt013001.SupplementaryData1>||XmlElement()||
|#|IntraPosDtls|ISO20022.Semt013001.IntraPositionDetails58||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Semt013001.FinancialInstrumentAttributes112||XmlElement()||
|#|FinInstrmId|ISO20022.Semt013001.SecurityIdentification19||XmlElement()||
|#|SfkpgPlc|ISO20022.Semt013001.SafekeepingPlaceFormat41Choice||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt013001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt013001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt013001.PartyIdentification127Choice||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Semt013001.Linkages59>||XmlElement()||
|#|NbCounts|ISO20022.Semt013001.NumberCount1Choice||XmlElement()||
|#|CorpActnEvtId|String||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(IntraPosDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts))|

