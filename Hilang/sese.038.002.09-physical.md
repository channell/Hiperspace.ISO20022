# sese.038.002.09-physical
```mermaid
classDiagram
    class ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09 {
        # UpdTp  : global::System.Collections.Generic.List~ISO20022.Sese038002.UpdateType38Choice~
        # ModfdTxDtls  : ISO20022.Sese038002.TransactionDetails159
    }
    ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09 *-- ISO20022.Sese038002.UpdateType38Choice
    ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09 *-- ISO20022.Sese038002.TransactionDetails159
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese038002.SecuritiesSettlementTransactionModificationRequest002V09


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|UpdTp|global::System.Collections.Generic.List<ISO20022.Sese038002.UpdateType38Choice>||XmlElement()||
|#|ModfdTxDtls|ISO20022.Sese038002.TransactionDetails159||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""UpdTp""",UpdTp),validList("""UpdTp""",UpdTp),validListMax("""UpdTp""",UpdTp,3),validElement(UpdTp),validElement(ModfdTxDtls))|

