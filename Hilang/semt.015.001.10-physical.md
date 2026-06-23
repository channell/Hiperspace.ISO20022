# semt.015.001.10-physical
```mermaid
classDiagram
    class ISO20022.Semt015001.IntraPositionMovementConfirmationV10 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt015001.SupplementaryData1~
        # IntraPosDtls  : ISO20022.Semt015001.IntraPositionDetails65
        # FinInstrmAttrbts  : ISO20022.Semt015001.FinancialInstrumentAttributes112
        # FinInstrmId  : ISO20022.Semt015001.SecurityIdentification19
        # SfkpgPlc  : ISO20022.Semt015001.SafekeepingPlaceFormat41Choice
        # BlckChainAdrOrWllt  : ISO20022.Semt015001.BlockChainAddressWallet3
        # SfkpgAcct  : ISO20022.Semt015001.SecuritiesAccount19
        # AcctOwnr  : ISO20022.Semt015001.PartyIdentification127Choice
        # Lkg  : ISO20022.Semt015001.Linkages75
        # AddtlParams  : ISO20022.Semt015001.AdditionalParameters33
    }
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.SupplementaryData1
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.IntraPositionDetails65
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.FinancialInstrumentAttributes112
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.SecurityIdentification19
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.SafekeepingPlaceFormat41Choice
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.BlockChainAddressWallet3
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.SecuritiesAccount19
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.PartyIdentification127Choice
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.Linkages75
    ISO20022.Semt015001.IntraPositionMovementConfirmationV10 *-- ISO20022.Semt015001.AdditionalParameters33
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt015001.IntraPositionMovementConfirmationV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt015001.SupplementaryData1>||XmlElement()||
|#|IntraPosDtls|ISO20022.Semt015001.IntraPositionDetails65||XmlElement()||
|#|FinInstrmAttrbts|ISO20022.Semt015001.FinancialInstrumentAttributes112||XmlElement()||
|#|FinInstrmId|ISO20022.Semt015001.SecurityIdentification19||XmlElement()||
|#|SfkpgPlc|ISO20022.Semt015001.SafekeepingPlaceFormat41Choice||XmlElement()||
|#|BlckChainAdrOrWllt|ISO20022.Semt015001.BlockChainAddressWallet3||XmlElement()||
|#|SfkpgAcct|ISO20022.Semt015001.SecuritiesAccount19||XmlElement()||
|#|AcctOwnr|ISO20022.Semt015001.PartyIdentification127Choice||XmlElement()||
|#|Lkg|ISO20022.Semt015001.Linkages75||XmlElement()||
|#|AddtlParams|ISO20022.Semt015001.AdditionalParameters33||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(IntraPosDtls),validElement(FinInstrmAttrbts),validElement(FinInstrmId),validElement(SfkpgPlc),validElement(BlckChainAdrOrWllt),validElement(SfkpgAcct),validElement(AcctOwnr),validElement(Lkg),validElement(AddtlParams))|

