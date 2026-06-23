# sese.038.001.10-physical
```mermaid
classDiagram
    class ISO20022.Sese038001.SecuritiesSettlementTransactionModificationRequestV10 {
        # UpdTp  : global::System.Collections.Generic.List~ISO20022.Sese038001.UpdateType39Choice~
        # ModfdTxDtls  : ISO20022.Sese038001.TransactionDetails176
    }
    ISO20022.Sese038001.SecuritiesSettlementTransactionModificationRequestV10 *-- ISO20022.Sese038001.UpdateType39Choice
    ISO20022.Sese038001.SecuritiesSettlementTransactionModificationRequestV10 *-- ISO20022.Sese038001.TransactionDetails176
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Sese038001.SecuritiesSettlementTransactionModificationRequestV10


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|UpdTp|global::System.Collections.Generic.List<ISO20022.Sese038001.UpdateType39Choice>||XmlElement()||
|#|ModfdTxDtls|ISO20022.Sese038001.TransactionDetails176||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validRequired("""UpdTp""",UpdTp),validList("""UpdTp""",UpdTp),validListMax("""UpdTp""",UpdTp,3),validElement(UpdTp),validElement(ModfdTxDtls))|

