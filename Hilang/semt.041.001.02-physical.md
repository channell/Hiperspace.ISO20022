# semt.041.001.02-physical
```mermaid
classDiagram
    class ISO20022.Semt041001.SecuritiesBalanceTransparencyReportV02 {
        # MsgId  : ISO20022.Semt041001.MessageIdentification1
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Semt041001.SupplementaryData1~
        + SfkpgAcctAndHldgs  : global::System.Collections.Generic.List~ISO20022.Semt041001.SafekeepingAccount7~
        + StmtGnlDtls  : ISO20022.Semt041001.Statement59
        + Pgntn  : ISO20022.Semt041001.Pagination
        + RcvrId  : ISO20022.Semt041001.PartyIdentification100
        + SndrId  : ISO20022.Semt041001.PartyIdentification100
    }
    ISO20022.Semt041001.SecuritiesBalanceTransparencyReportV02 *-- ISO20022.Semt041001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt041001.SecuritiesBalanceTransparencyReportV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Semt041001.MessageIdentification1||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Semt041001.SupplementaryData1>||XmlElement()||
|+|SfkpgAcctAndHldgs|global::System.Collections.Generic.List<ISO20022.Semt041001.SafekeepingAccount7>||XmlElement()||
|+|StmtGnlDtls|ISO20022.Semt041001.Statement59||XmlElement()||
|+|Pgntn|ISO20022.Semt041001.Pagination||XmlElement()||
|+|RcvrId|ISO20022.Semt041001.PartyIdentification100||XmlElement()||
|+|SndrId|ISO20022.Semt041001.PartyIdentification100||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validList("""SfkpgAcctAndHldgs""",SfkpgAcctAndHldgs),validElement(SfkpgAcctAndHldgs),validElement(StmtGnlDtls),validElement(Pgntn),validElement(RcvrId),validElement(SndrId),validElement(MsgId))|

