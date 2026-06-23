# pain.013.001.11-physical
```mermaid
classDiagram
    class ISO20022.Pain013001.CreditorPaymentActivationRequestV11 {
        # GrpHdr  : ISO20022.Pain013001.GroupHeader112
        + SplmtryData  : global::System.Collections.Generic.List~ISO20022.Pain013001.SupplementaryData1~
        + PmtInf  : global::System.Collections.Generic.List~ISO20022.Pain013001.PaymentInstruction46~
    }
    ISO20022.Pain013001.CreditorPaymentActivationRequestV11 --> ISO20022.Pain013001.GroupHeader112
    class ISO20022.Pain013001.GroupHeader112 {
        # MsgId  : String
        + FwdgAgt  : ISO20022.Pain013001.BranchAndFinancialInstitutionIdentification8
        + InitgPty  : ISO20022.Pain013001.PartyIdentification272
        + CtrlSum  : Decimal
        + NbOfTxs  : String
        + CreDtTm  : DateTime
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Pain013001.CreditorPaymentActivationRequestV11


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|GrpHdr|ISO20022.Pain013001.GroupHeader112||XmlElement()||
|+|SplmtryData|global::System.Collections.Generic.List<ISO20022.Pain013001.SupplementaryData1>||XmlElement()||
|+|PmtInf|global::System.Collections.Generic.List<ISO20022.Pain013001.PaymentInstruction46>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""PmtInf""",PmtInf),validList("""PmtInf""",PmtInf),validElement(PmtInf),validElement(GrpHdr))|

---

## EntityImpl ISO20022.Pain013001.GroupHeader112


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|MsgId|String||XmlElement()||
|+|FwdgAgt|ISO20022.Pain013001.BranchAndFinancialInstitutionIdentification8||XmlElement()||
|+|InitgPty|ISO20022.Pain013001.PartyIdentification272||XmlElement()||
|+|CtrlSum|Decimal||XmlElement()||
|+|NbOfTxs|String||XmlElement()||
|+|CreDtTm|DateTime||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(FwdgAgt),validElement(InitgPty),validPattern("""NbOfTxs""",NbOfTxs,"""[0-9]{1,15}"""))|

