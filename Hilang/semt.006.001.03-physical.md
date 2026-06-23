# semt.006.001.03-physical
```mermaid
classDiagram
    class ISO20022.Semt006001.StatementOfInvestmentFundTransactionsV03 {
        # MsgId  : ISO20022.Semt006001.MessageIdentification1
        + Xtnsn  : global::System.Collections.Generic.List~ISO20022.Semt006001.Extension1~
        + SubAcctDtls  : global::System.Collections.Generic.List~ISO20022.Semt006001.SubAccountIdentification36~
        + TxOnAcct  : global::System.Collections.Generic.List~ISO20022.Semt006001.InvestmentFundTransactionsByFund3~
        + InvstmtAcctDtls  : ISO20022.Semt006001.InvestmentAccount43
        + StmtGnlDtls  : ISO20022.Semt006001.Statement8
        + MsgPgntn  : ISO20022.Semt006001.Pagination
        + RltdRef  : global::System.Collections.Generic.List~ISO20022.Semt006001.AdditionalReference2~
        + PrvsRef  : global::System.Collections.Generic.List~ISO20022.Semt006001.AdditionalReference2~
    }
    ISO20022.Semt006001.StatementOfInvestmentFundTransactionsV03 *-- ISO20022.Semt006001.MessageIdentification1
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Semt006001.StatementOfInvestmentFundTransactionsV03


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|ISO20022.Semt006001.MessageIdentification1||XmlElement()||
|+|Xtnsn|global::System.Collections.Generic.List<ISO20022.Semt006001.Extension1>||XmlElement()||
|+|SubAcctDtls|global::System.Collections.Generic.List<ISO20022.Semt006001.SubAccountIdentification36>||XmlElement()||
|+|TxOnAcct|global::System.Collections.Generic.List<ISO20022.Semt006001.InvestmentFundTransactionsByFund3>||XmlElement()||
|+|InvstmtAcctDtls|ISO20022.Semt006001.InvestmentAccount43||XmlElement()||
|+|StmtGnlDtls|ISO20022.Semt006001.Statement8||XmlElement()||
|+|MsgPgntn|ISO20022.Semt006001.Pagination||XmlElement()||
|+|RltdRef|global::System.Collections.Generic.List<ISO20022.Semt006001.AdditionalReference2>||XmlElement()||
|+|PrvsRef|global::System.Collections.Generic.List<ISO20022.Semt006001.AdditionalReference2>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""Xtnsn""",Xtnsn),validElement(Xtnsn),validList("""SubAcctDtls""",SubAcctDtls),validElement(SubAcctDtls),validList("""TxOnAcct""",TxOnAcct),validElement(TxOnAcct),validElement(InvstmtAcctDtls),validElement(StmtGnlDtls),validElement(MsgPgntn),validList("""RltdRef""",RltdRef),validElement(RltdRef),validList("""PrvsRef""",PrvsRef),validElement(PrvsRef),validElement(MsgId))|

