# semt.013.002.06-physical
```mermaid
classDiagram
    class ISO20022.Semt013002.IntraPositionMovementInstruction002V06 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt013002.SupplementaryData1~
        # IntraPosDtls  : ISO20022.Semt013002.IntraPositionDetails62
        # FinInstrmAttrbts  : ISO20022.Semt013002.FinancialInstrumentAttributes119
        # FinInstrmId  : ISO20022.Semt013002.SecurityIdentification20
        # SfkpgPlc  : ISO20022.Semt013002.SafekeepingPlaceFormat39Choice
        # BlckChainAdrOrWllt  : ISO20022.Semt013002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt013002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt013002.PartyIdentification136Choice
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Semt013002.Linkages60~
        # NbCounts  : ISO20022.Semt013002.NumberCount1Choice
        # CorpActnEvtId  : String
        # TxId  : String
    }
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.SupplementaryData1
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.IntraPositionDetails62
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.FinancialInstrumentAttributes119
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.SecurityIdentification20
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.SafekeepingPlaceFormat39Choice
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.BlockChainAddressWallet7
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.SecuritiesAccount30
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.PartyIdentification136Choice
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.Linkages60
    ISO20022.Semt013002.IntraPositionMovementInstruction002V06 *-- ISO20022.Semt013002.NumberCount1Choice
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt013002.IntraPositionMovementInstruction002V06


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt013002.SupplementaryData1>||XmlElement()||
|#|IntraPosDtls|ISO20022.Semt013002.IntraPositionDetails62||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Semt013002.FinancialInstrumentAttributes119||XmlElement()||
|#|FinInstrmId|ISO20022.Semt013002.SecurityIdentification20||XmlElement()||
|#|SfkpgPlc|ISO20022.Semt013002.SafekeepingPlaceFormat39Choice||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt013002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt013002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt013002.PartyIdentification136Choice||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Semt013002.Linkages60>||XmlElement()||
|#|NbCounts|ISO20022.Semt013002.NumberCount1Choice||XmlElement()||
|#|CorpActnEvtId|String||XmlElement()||
|#|TxId|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(IntraPosDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(NbCounts),validPattern("""CorpActnEvtId""",CorpActnEvtId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""),validPattern("""TxId""",TxId,"""([0-9a-zA-Z\-\?:\(\)\.,'\+ ]([0-9a-zA-Z\-\?:\(\)\.,'\+ ]*(/[0-9a-zA-Z\-\?:\(\)\.,'\+ ])?)*)"""))|

