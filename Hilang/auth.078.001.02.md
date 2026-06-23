# auth.078.001.02
```mermaid
classDiagram
    class Edge {
        # From  : Node
        # To  : Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Auth078001.AgreementType2Choice {
        + Prtry  : String
        + Tp  : String
    }
    class ISO20022.Auth078001.GenericIdentification175 {
        + Issr  : String
        + SchmeNm  : String
        + Id  : String
    }
    class ISO20022.Auth078001.MasterAgreement7 {
        + OthrMstrAgrmtDtls  : String
        + Vrsn  : String
        + Tp  : ISO20022.Auth078001.AgreementType2Choice
    }
    ISO20022.Auth078001.MasterAgreement7 *-- ISO20022.Auth078001.AgreementType2Choice
    class ISO20022.Auth078001.NaturalPersonIdentification2 {
        + Dmcl  : String
        + Nm  : String
        + Id  : ISO20022.Auth078001.GenericIdentification175
    }
    ISO20022.Auth078001.NaturalPersonIdentification2 *-- ISO20022.Auth078001.GenericIdentification175
    class ISO20022.Auth078001.OrganisationIdentification15Choice {
        + AnyBIC  : String
        + Othr  : ISO20022.Auth078001.OrganisationIdentification38
        + LEI  : String
    }
    ISO20022.Auth078001.OrganisationIdentification15Choice *-- ISO20022.Auth078001.OrganisationIdentification38
    class ISO20022.Auth078001.OrganisationIdentification38 {
        + Dmcl  : String
        + Nm  : String
        + Id  : ISO20022.Auth078001.GenericIdentification175
    }
    ISO20022.Auth078001.OrganisationIdentification38 *-- ISO20022.Auth078001.GenericIdentification175
    class ISO20022.Auth078001.PartyIdentification236Choice {
        + Ntrl  : ISO20022.Auth078001.NaturalPersonIdentification2
        + Lgl  : ISO20022.Auth078001.OrganisationIdentification15Choice
    }
    ISO20022.Auth078001.PartyIdentification236Choice *-- ISO20022.Auth078001.NaturalPersonIdentification2
    ISO20022.Auth078001.PartyIdentification236Choice *-- ISO20022.Auth078001.OrganisationIdentification15Choice
    class ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02 {
        # SplmtryData  : List~ISO20022.Auth078001.SupplementaryData1~
        # TxId  : List~ISO20022.Auth078001.TradeTransactionIdentification15~
    }
    ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02 *-- ISO20022.Auth078001.SupplementaryData1
    ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02 *-- ISO20022.Auth078001.TradeTransactionIdentification15
    class ISO20022.Auth078001.SupplementaryData1 {
        + Envlp  : ISO20022.Auth078001.SupplementaryDataEnvelope1
        + PlcAndNm  : String
    }
    ISO20022.Auth078001.SupplementaryData1 *-- ISO20022.Auth078001.SupplementaryDataEnvelope1
    class ISO20022.Auth078001.SupplementaryDataEnvelope1 {
    }
    class ISO20022.Auth078001.TradeTransactionIdentification15 {
        + TrptyAgt  : ISO20022.Auth078001.OrganisationIdentification15Choice
        + AgtLndr  : ISO20022.Auth078001.OrganisationIdentification15Choice
        + MstrAgrmt  : ISO20022.Auth078001.MasterAgreement7
        + UnqTradIdr  : String
        + OthrCtrPty  : ISO20022.Auth078001.PartyIdentification236Choice
        + RptgCtrPty  : ISO20022.Auth078001.OrganisationIdentification15Choice
    }
    ISO20022.Auth078001.TradeTransactionIdentification15 *-- ISO20022.Auth078001.OrganisationIdentification15Choice
    ISO20022.Auth078001.TradeTransactionIdentification15 *-- ISO20022.Auth078001.OrganisationIdentification15Choice
    ISO20022.Auth078001.TradeTransactionIdentification15 *-- ISO20022.Auth078001.MasterAgreement7
    ISO20022.Auth078001.TradeTransactionIdentification15 *-- ISO20022.Auth078001.PartyIdentification236Choice
    ISO20022.Auth078001.TradeTransactionIdentification15 *-- ISO20022.Auth078001.OrganisationIdentification15Choice
    class Node {
        # SKey  : String
        + TypeName  : String
        + Name  : String
        + Froms (From = this) : Edge
        + Tos (To = this) : Edge
    }
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View Edge
edge between nodes

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Node||||
|#|To|Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## Value ISO20022.Auth078001.AgreementType2Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Prtry|String||XmlElement()||
|+|Tp|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validChoice(Prtry,Tp))|

---

## Type ISO20022.Auth078001.Document


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|SctiesFincgRptgPairgReq|ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(SctiesFincgRptgPairgReq))|

---

## Value ISO20022.Auth078001.GenericIdentification175


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Issr|String||XmlElement()||
|+|SchmeNm|String||XmlElement()||
|+|Id|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth078001.MasterAgreement7


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|OthrMstrAgrmtDtls|String||XmlElement()||
|+|Vrsn|String||XmlElement()||
|+|Tp|ISO20022.Auth078001.AgreementType2Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Tp))|

---

## Value ISO20022.Auth078001.NaturalPersonIdentification2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dmcl|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Auth078001.GenericIdentification175||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Auth078001.OrganisationIdentification15Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|AnyBIC|String||XmlElement()||
|+|Othr|ISO20022.Auth078001.OrganisationIdentification38||XmlElement()||
|+|LEI|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""),validElement(Othr),validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""),validChoice(AnyBIC,Othr,LEI))|

---

## Value ISO20022.Auth078001.OrganisationIdentification38


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Dmcl|String||XmlElement()||
|+|Nm|String||XmlElement()||
|+|Id|ISO20022.Auth078001.GenericIdentification175||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Id))|

---

## Value ISO20022.Auth078001.PartyIdentification236Choice


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Ntrl|ISO20022.Auth078001.NaturalPersonIdentification2||XmlElement()||
|+|Lgl|ISO20022.Auth078001.OrganisationIdentification15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Ntrl),validElement(Lgl),validChoice(Ntrl,Lgl))|

---

## Entity ISO20022.Auth078001.SecuritiesFinancingReportingPairingRequestV02


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SplmtryData|List<ISO20022.Auth078001.SupplementaryData1>||XmlElement()||
|#|TxId|List<ISO20022.Auth078001.TradeTransactionIdentification15>||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validList("""SplmtryData""",SplmtryData),validElement(SplmtryData),validRequired("""TxId""",TxId),validList("""TxId""",TxId),validElement(TxId))|

---

## Value ISO20022.Auth078001.SupplementaryData1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|Envlp|ISO20022.Auth078001.SupplementaryDataEnvelope1||XmlElement()||
|+|PlcAndNm|String||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Envlp))|

---

## Value ISO20022.Auth078001.SupplementaryDataEnvelope1


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|""|

---

## Value ISO20022.Auth078001.TradeTransactionIdentification15


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|+|TrptyAgt|ISO20022.Auth078001.OrganisationIdentification15Choice||XmlElement()||
|+|AgtLndr|ISO20022.Auth078001.OrganisationIdentification15Choice||XmlElement()||
|+|MstrAgrmt|ISO20022.Auth078001.MasterAgreement7||XmlElement()||
|+|UnqTradIdr|String||XmlElement()||
|+|OthrCtrPty|ISO20022.Auth078001.PartyIdentification236Choice||XmlElement()||
|+|RptgCtrPty|ISO20022.Auth078001.OrganisationIdentification15Choice||XmlElement()||
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(TrptyAgt),validElement(AgtLndr),validElement(MstrAgrmt),validElement(OthrCtrPty),validElement(RptgCtrPty))|

---

## View Node
node in a graph view of data

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|SKey|String||||
|+|TypeName|String||||
|+|Name|String||||
||Froms|Edge|||From = this|
||Tos|Edge|||To = this|

