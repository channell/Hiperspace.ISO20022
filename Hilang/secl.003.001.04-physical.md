# secl.003.001.04-physical
```mermaid
classDiagram
    class ISO20022.Secl003001.TradeLegStatementV04 {
        # SplmtryData  : global::System.Collections.Generic.List~ISO20022.Secl003001.SupplementaryData1~
        # StmtDtls  : global::System.Collections.Generic.List~ISO20022.Secl003001.TradeLegStatement4~
        # ClrAcct  : ISO20022.Secl003001.SecuritiesAccount18
        # ClrMmb  : ISO20022.Secl003001.PartyIdentification253Choice
        # Pgntn  : ISO20022.Secl003001.Pagination1
        # StmtParams  : ISO20022.Secl003001.Statement86
    }
    ISO20022.Secl003001.TradeLegStatementV04 *-- ISO20022.Secl003001.SupplementaryData1
    ISO20022.Secl003001.TradeLegStatementV04 *-- ISO20022.Secl003001.TradeLegStatement4
    ISO20022.Secl003001.TradeLegStatementV04 *-- ISO20022.Secl003001.SecuritiesAccount18
    ISO20022.Secl003001.TradeLegStatementV04 *-- ISO20022.Secl003001.PartyIdentification253Choice
    ISO20022.Secl003001.TradeLegStatementV04 *-- ISO20022.Secl003001.Pagination1
    ISO20022.Secl003001.TradeLegStatementV04 *-- ISO20022.Secl003001.Statement86
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Secl003001.TradeLegStatementV04


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|global::System.Collections.Generic.List<ISO20022.Secl003001.SupplementaryData1>||XmlElement()||
|#|StmtDtls|global::System.Collections.Generic.List<ISO20022.Secl003001.TradeLegStatement4>||XmlElement()||
|#|ClrAcct|ISO20022.Secl003001.SecuritiesAccount18||XmlElement()||
|#|ClrMmb|ISO20022.Secl003001.PartyIdentification253Choice||XmlElement()||
|#|Pgntn|ISO20022.Secl003001.Pagination1||XmlElement()||
|#|StmtParams|ISO20022.Secl003001.Statement86||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""StmtDtls""",StmtDtls),validList("""StmtDtls""",StmtDtls),validElement(StmtDtls),validElement(ClrAcct),validElement(ClrMmb),validElement(Pgntn),validElement(StmtParams))|

