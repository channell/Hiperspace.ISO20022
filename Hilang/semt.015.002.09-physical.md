# semt.015.002.09-physical
```mermaid
classDiagram
    class ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt015002.SupplementaryData1~
        # IntraPosDtls  : ISO20022.Semt015002.IntraPositionDetails61
        # FinInstrmAttrbts  : ISO20022.Semt015002.FinancialInstrumentAttributes119
        # FinInstrmId  : ISO20022.Semt015002.SecurityIdentification20
        # SfkpgPlc  : ISO20022.Semt015002.SafekeepingPlaceFormat39Choice
        # BlckChainAdrOrWllt  : ISO20022.Semt015002.BlockChainAddressWallet7
        # SfkpgAcct  : ISO20022.Semt015002.SecuritiesAccount30
        # AcctOwnr  : ISO20022.Semt015002.PartyIdentification136Choice
        # AddtlParams  : ISO20022.Semt015002.AdditionalParameters34
    }
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.SupplementaryData1
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.IntraPositionDetails61
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.FinancialInstrumentAttributes119
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.SecurityIdentification20
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.SafekeepingPlaceFormat39Choice
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.BlockChainAddressWallet7
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.SecuritiesAccount30
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.PartyIdentification136Choice
    ISO20022.Semt015002.IntraPositionMovementConfirmation002V09 *-- ISO20022.Semt015002.AdditionalParameters34
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt015002.IntraPositionMovementConfirmation002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt015002.SupplementaryData1>||XmlElement()||
|#|IntraPosDtls|ISO20022.Semt015002.IntraPositionDetails61||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Semt015002.FinancialInstrumentAttributes119||XmlElement()||
|#|FinInstrmId|ISO20022.Semt015002.SecurityIdentification20||XmlElement()||
|#|SfkpgPlc|ISO20022.Semt015002.SafekeepingPlaceFormat39Choice||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt015002.BlockChainAddressWallet7||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt015002.SecuritiesAccount30||XmlElement()||
|#|AcctOwnr|ISO20022.Semt015002.PartyIdentification136Choice||XmlElement()||
|#|AddtlParams|ISO20022.Semt015002.AdditionalParameters34||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(IntraPosDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(AddtlParams))|

