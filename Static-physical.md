# Static-physical
```mermaid
classDiagram
    class ISO20022.Static.Account {
        # IBAN  : String
        + Name  : String
        + External_Reference  : String
    }
    class ISO20022.Static.Bank {
        # AnyBIC  : String
        + Name  : String
        + External_Reference  : String
        + Parent  : ISO20022.Static.Bank
    }
    class ISO20022.Static.BranchAndFinancialInstitution {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.BranchAndFinancialInstitution_ChrgsAcctAgt {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution_ChrgsAcctAgt *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution_ChrgsAcctAgt *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.BranchAndFinancialInstitution_DbtrAgt {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution_DbtrAgt *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution_DbtrAgt *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1 {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1 *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1 *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2 {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2 *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2 *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3 {
        # BrnchId  : ISO20022.Static.BranchData
        # FinInstnId  : ISO20022.Static.FinancialInstitution
    }
    ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3 *-- ISO20022.Static.BranchData
    ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3 *-- ISO20022.Static.FinancialInstitution
    class ISO20022.Static.CashAccount_CdtrAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_CdtrAcct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_CdtrAcct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_CdtrAcct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_CdtrAgtAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_CdtrAgtAcct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_CdtrAgtAcct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_CdtrAgtAcct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_ChrgsAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_ChrgsAcct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_ChrgsAcct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_ChrgsAcct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_DbtrAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_DbtrAcct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_DbtrAcct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_DbtrAcct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_DbtrAgtAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_DbtrAgtAcct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_DbtrAgtAcct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_DbtrAgtAcct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_IntrmyAgt1Acct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_IntrmyAgt1Acct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_IntrmyAgt1Acct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_IntrmyAgt1Acct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_IntrmyAgt2Acct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_IntrmyAgt2Acct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_IntrmyAgt2Acct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_IntrmyAgt2Acct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.CashAccount_IntrmyAgt3Acct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
    }
    ISO20022.Static.CashAccount_IntrmyAgt3Acct *-- ISO20022.Static.ProxyAccountIdentification
    ISO20022.Static.CashAccount_IntrmyAgt3Acct *-- ISO20022.Static.CashAccountType
    ISO20022.Static.CashAccount_IntrmyAgt3Acct *-- ISO20022.Static.AccountIdentification
    class ISO20022.Static.LegalEntity {
        # LEI  : String
        + Name  : String
        + External_Reference  : String
        + Parent  : ISO20022.Static.LegalEntity
    }
    class ISO20022.Static.Party {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
    }
    ISO20022.Static.Party *-- ISO20022.Static.PersonIdentification
    ISO20022.Static.Party *-- ISO20022.Static.OrganisationIdentification
    class ISO20022.Static.Party_Cdtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
    }
    ISO20022.Static.Party_Cdtr *-- ISO20022.Static.PersonIdentification
    ISO20022.Static.Party_Cdtr *-- ISO20022.Static.OrganisationIdentification
    class ISO20022.Static.Party_Dbtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
    }
    ISO20022.Static.Party_Dbtr *-- ISO20022.Static.PersonIdentification
    ISO20022.Static.Party_Dbtr *-- ISO20022.Static.OrganisationIdentification
    class ISO20022.Static.Party_UltmtCdtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
    }
    ISO20022.Static.Party_UltmtCdtr *-- ISO20022.Static.PersonIdentification
    ISO20022.Static.Party_UltmtCdtr *-- ISO20022.Static.OrganisationIdentification
    class ISO20022.Static.Party_UltmtDbtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
    }
    ISO20022.Static.Party_UltmtDbtr *-- ISO20022.Static.PersonIdentification
    ISO20022.Static.Party_UltmtDbtr *-- ISO20022.Static.OrganisationIdentification
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## EntityImpl ISO20022.Static.Account


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|IBAN|String||||
|+|Name|String||||
|+|External_Reference|String|Reference to a Node in Data-Warehouse Space|XmlIgnore(), JsonIgnore()||
||External_Node|Some(Hiperspace.Node)||XmlIgnore(), JsonIgnore()|externalnode(External_Reference)|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""IBAN""",IBAN,"""[A-Z]{2,2}[0-9]{2,2}[a-zA-Z0-9]{1,30}"""))|

---

## EntityImpl ISO20022.Static.Bank


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AnyBIC|String||||
|+|Name|String||||
|+|External_Reference|String|Reference to a Node in Data-Warehouse Space|||
|+|Parent|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()||
||External_Node|Some(Hiperspace.Node)||XmlIgnore(), JsonIgnore()|externalnode(External_Reference)|
||Branches|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|Parent = |
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""AnyBIC""",AnyBIC,"""[A-Z0-9]{4,4}[A-Z]{2,2}[A-Z0-9]{2,2}([A-Z0-9]{3,3}){0,1}"""))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution_CdtrAgt
Financial Institution in trhe role of CdtrAgt, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81015""", BranchAndFinancialInstitution_CdtrAgt = this, ContextLabel = contextlabel()|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution_ChrgsAcctAgt
Financial Institution in trhe role of CdtrAgt, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution_DbtrAgt
Financial Institution in trhe role of CdtrAgt, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt1
Financial Institution in trhe role of IntrmyAgt1, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81018""", BranchAndFinancialInstitution_IntrmyAgt1 = this, ContextLabel = contextlabel()|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt2
Financial Institution in trhe role of IntrmyAgt2, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81017""", BranchAndFinancialInstitution_IntrmyAgt2 = this, ContextLabel = contextlabel()|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.BranchAndFinancialInstitution_IntrmyAgt3
Financial Institution in trhe role of IntrmyAgt3, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|BrnchId|ISO20022.Static.BranchData||XmlElement()||
|#|FinInstnId|ISO20022.Static.FinancialInstitution||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81016""", BranchAndFinancialInstitution_IntrmyAgt3 = this, ContextLabel = contextlabel()|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = FinInstnId?.BICFI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = FinInstnId?.LEI|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(BrnchId),validElement(FinInstnId))|

---

## EntityImpl ISO20022.Static.CashAccount_CdtrAcct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """80681""", CashAccount_CdtrAcct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_CdtrAgtAcct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81011""", CashAccount_CdtrAgtAcct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_ChrgsAcct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """80678""", CashAccount_ChrgsAcct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_DbtrAcct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """80684""", CashAccount_DbtrAcct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_DbtrAgtAcct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_IntrmyAgt1Acct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81014""", CashAccount_IntrmyAgt1Acct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_IntrmyAgt2Acct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81013""", CashAccount_IntrmyAgt2Acct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.CashAccount_IntrmyAgt3Acct
CashAccount in the role of ChrgsAcct, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||XmlElement()||
|#|Nm|String||XmlElement()||
|#|Ccy|String||XmlElement()||
|#|Tp|ISO20022.Static.CashAccountType||XmlElement()||
|#|Id|ISO20022.Static.AccountIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """81012""", CashAccount_IntrmyAgt3Acct = this, ContextLabel = contextlabel()|
||Account|ISO20022.Static.Account||XmlIgnore(), JsonIgnore()|IBAN = Id?.IBAN|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(Prxy),validPattern("""Ccy""",Ccy,"""[A-Z]{3,3}"""),validElement(Tp),validElement(Id))|

---

## EntityImpl ISO20022.Static.LegalEntity


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|LEI|String||||
|+|Name|String||||
|+|External_Reference|String|Reference to a Node in Data-Warehouse Space|||
|+|Parent|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()||
||External_Node|Some(Hiperspace.Node)||XmlIgnore(), JsonIgnore()|externalnode(External_Reference)|
||Parts|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|Parent = |
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validPattern("""LEI""",LEI,"""[A-Z0-9]{18,18}[0-9]{2,2}"""))|

---

## EntityImpl ISO20022.Static.Party
Common static definition of a Party in the ISO20022 model

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||XmlElement()||
|#|OrgId|ISO20022.Static.OrganisationIdentification||XmlElement()||
||LEI|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.LEI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = LEI|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||AnyBIC|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.AnyBIC|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = AnyBIC|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## EntityImpl ISO20022.Static.Party_Cdtr
Party in the role of Cbtr, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||XmlElement()||
|#|OrgId|ISO20022.Static.OrganisationIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """80659""", Party_Cdtr = this, ContextLabel = contextlabel()|
||LEI|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.LEI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = LEI|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||AnyBIC|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.AnyBIC|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = AnyBIC|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## EntityImpl ISO20022.Static.Party_Dbtr
Party in the role of Dbtr, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||XmlElement()||
|#|OrgId|ISO20022.Static.OrganisationIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """80643""", Party_Dbtr = this, ContextLabel = contextlabel()|
||LEI|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.LEI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = LEI|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||AnyBIC|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.AnyBIC|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = AnyBIC|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## EntityImpl ISO20022.Static.Party_UltmtCdtr
Party in the role of UltmtCbtr, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||XmlElement()||
|#|OrgId|ISO20022.Static.OrganisationIdentification||XmlElement()||
||LEI|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.LEI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = LEI|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||AnyBIC|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.AnyBIC|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = AnyBIC|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

---

## EntityImpl ISO20022.Static.Party_UltmtDbtr
Party in the role of UltmtDbtr, providing a distinct dimension

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||XmlElement()||
|#|OrgId|ISO20022.Static.OrganisationIdentification||XmlElement()||
||CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube|Reference to the dimension|CubeFactReference()|CubeSlice = """80651""", Party_UltmtDbtr = this, ContextLabel = contextlabel()|
||LEI|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.LEI|
||LegalEntity|ISO20022.Static.LegalEntity||XmlIgnore(), JsonIgnore()|LEI = LEI|
||LegalEntityName|Some(String)||XmlIgnore(), JsonIgnore()|LegalEntity?.Name|
||AnyBIC|Some(String)||XmlIgnore(), JsonIgnore()|OrgId?.AnyBIC|
||Bank|ISO20022.Static.Bank||XmlIgnore(), JsonIgnore()|AnyBIC = AnyBIC|
||BankName|Some(String)||XmlIgnore(), JsonIgnore()|Bank?.Name|
||Validation|Some(String)||XmlIgnore(), JsonIgnore()|validation(validElement(PrvtId),validElement(OrgId),validChoice(PrvtId,OrgId))|

