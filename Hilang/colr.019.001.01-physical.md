# colr.019.001.01-physical
```mermaid
classDiagram
    class ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Colr019001.SupplementaryData1~
        # OthrPties  : ISO20022.Colr019001.OtherParties38
        # CshMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr019001.CashMovement8~
        # SctiesMvmnt  : global::System.Collections.Generic.List~ISO20022.Colr019001.SecuritiesMovement9~
        # DealTxDt  : ISO20022.Colr019001.CollateralDate2
        # DealTxDtls  : ISO20022.Colr019001.DealTransactionDetails5
        # CollPties  : ISO20022.Colr019001.CollateralParties10
        # GnlParams  : ISO20022.Colr019001.CollateralParameters10
        # Pgntn  : ISO20022.Colr019001.Pagination1
        # Lnkgs  : global::System.Collections.Generic.List~ISO20022.Colr019001.Linkages58~
        # TxInstrId  : ISO20022.Colr019001.TransactionIdentifications45
    }
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.SupplementaryData1
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.OtherParties38
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CashMovement8
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.SecuritiesMovement9
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CollateralDate2
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.DealTransactionDetails5
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CollateralParties10
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.CollateralParameters10
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.Pagination1
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.Linkages58
    ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01 *-- ISO20022.Colr019001.TransactionIdentifications45
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Colr019001.TripartyCollateralTransactionInstructionV01


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Colr019001.SupplementaryData1>||XmlElement()||
|#|OthrPties|ISO20022.Colr019001.OtherParties38||XmlElement()||
|#|CshMvmnt|global::System.Collections.Generic.List<ISO20022.Colr019001.CashMovement8>||XmlElement()||
|#|SctiesMvmnt|global::System.Collections.Generic.List<ISO20022.Colr019001.SecuritiesMovement9>||XmlElement()||
|#|DealTxDt|ISO20022.Colr019001.CollateralDate2||XmlElement()||
|#|DealTxDtls|ISO20022.Colr019001.DealTransactionDetails5||XmlElement()||
|#|CollPties|ISO20022.Colr019001.CollateralParties10||XmlElement()||
|#|GnlParams|ISO20022.Colr019001.CollateralParameters10||XmlElement()||
|#|Pgntn|ISO20022.Colr019001.Pagination1||XmlElement()||
|#|Lnkgs|global::System.Collections.Generic.List<ISO20022.Colr019001.Linkages58>||XmlElement()||
|#|TxInstrId|ISO20022.Colr019001.TransactionIdentifications45||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validElement(OthrPties),validList("""CshMvmnt""",CshMvmnt),validElement(CshMvmnt),validList("""SctiesMvmnt""",SctiesMvmnt),validElement(SctiesMvmnt),validElement(DealTxDt),validElement(DealTxDtls),validElement(CollPties),validElement(GnlParams),validElement(Pgntn),validList("""Lnkgs""",Lnkgs),validElement(Lnkgs),validElement(TxInstrId))|

