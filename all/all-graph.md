# all-graph
```mermaid
classDiagram
    class ISO20022.Edge_ {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # TypeName  : String
        + Name  : String
    }
    class ISO20022.Edges {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # FromTypeName  : String
        # ToTypeName  : String
        + Name  : String
    }
    ISO20022.Edges ..|> ISO20022.Edge_
    class ISO20022.Edges2 {
        # From  : Hiperspace.Node
        # To  : Hiperspace.Node
        # FromTypeName  : String
        # ToTypeName  : String
        + Name  : String
    }
    ISO20022.Edges2 ..|> ISO20022.Edge_
    ISO20022.Edges2 ..|> ISO20022.Edges
    class ISO20022.Static.Account {
        # IBAN  : String
        + Name  : String
        + External_Reference  : String
        + External_Node () : Hiperspace.Node
        + Validation () : String
    }
    ISO20022.Static.Account ..|> ISO20022.Edges
    class ISO20022.Static.Bank {
        # AnyBIC  : String
        + Name  : String
        + External_Reference  : String
        + Parent  : ISO20022.Static.Bank
        + External_Node () : Hiperspace.Node
        + Branches () : ISO20022.Static.Bank
        + Validation () : String
    }
    ISO20022.Static.Bank ..|> ISO20022.Edges
    class ISO20022.Static.CashAccount_CdtrAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
        + CreditTransferTransaction_Cube () : ISO20022.Cube.CreditTransferTransaction_Cube
        + Account () : ISO20022.Static.Account
        + Validation () : String
    }
    ISO20022.Static.CashAccount_CdtrAcct ..|> ISO20022.Edges
    class ISO20022.Static.CashAccount_ChrgsAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
        + CreditTransferTransaction_Cube () : ISO20022.Cube.CreditTransferTransaction_Cube
        + Account () : ISO20022.Static.Account
        + Validation () : String
    }
    ISO20022.Static.CashAccount_ChrgsAcct ..|> ISO20022.Edges
    class ISO20022.Static.CashAccount_DbtrAcct {
        # Prxy  : ISO20022.Static.ProxyAccountIdentification
        # Nm  : String
        # Ccy  : String
        # Tp  : ISO20022.Static.CashAccountType
        # Id  : ISO20022.Static.AccountIdentification
        + CreditTransferTransaction_Cube () : ISO20022.Cube.CreditTransferTransaction_Cube
        + Account () : ISO20022.Static.Account
        + Validation () : String
    }
    ISO20022.Static.CashAccount_DbtrAcct ..|> ISO20022.Edges
    class ISO20022.Static.LegalEntity {
        # LEI  : String
        + Name  : String
        + External_Reference  : String
        + Parent  : ISO20022.Static.LegalEntity
        + External_Node () : Hiperspace.Node
        + Parts () : ISO20022.Static.LegalEntity
        + Validation () : String
    }
    ISO20022.Static.LegalEntity ..|> ISO20022.Edges
    class ISO20022.Static.Party {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
        + LEI () : String
        + LegalEntity () : ISO20022.Static.LegalEntity
        + LegalEntityName () : String
        + AnyBIC () : String
        + Bank () : ISO20022.Static.Bank
        + BankName () : String
        + Validation () : String
    }
    ISO20022.Static.Party ..|> ISO20022.Edges
    ISO20022.Static.Party ..|> ISO20022.Edges2
    class ISO20022.Static.Party_Cdtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
        + CreditTransferTransaction_Cube () : ISO20022.Cube.CreditTransferTransaction_Cube
        + LEI () : String
        + LegalEntity () : ISO20022.Static.LegalEntity
        + LegalEntityName () : String
        + AnyBIC () : String
        + Bank () : ISO20022.Static.Bank
        + BankName () : String
        + Validation () : String
    }
    ISO20022.Static.Party_Cdtr ..|> ISO20022.Edges
    ISO20022.Static.Party_Cdtr ..|> ISO20022.Edges2
    class ISO20022.Static.Party_Dbtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
        + CreditTransferTransaction_Cube () : ISO20022.Cube.CreditTransferTransaction_Cube
        + LEI () : String
        + LegalEntity () : ISO20022.Static.LegalEntity
        + LegalEntityName () : String
        + AnyBIC () : String
        + Bank () : ISO20022.Static.Bank
        + BankName () : String
        + Validation () : String
    }
    ISO20022.Static.Party_Dbtr ..|> ISO20022.Edges
    ISO20022.Static.Party_Dbtr ..|> ISO20022.Edges2
    class ISO20022.Static.Party_UltmtCdtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
        + LEI () : String
        + LegalEntity () : ISO20022.Static.LegalEntity
        + LegalEntityName () : String
        + AnyBIC () : String
        + Bank () : ISO20022.Static.Bank
        + BankName () : String
        + Validation () : String
    }
    ISO20022.Static.Party_UltmtCdtr ..|> ISO20022.Edges
    ISO20022.Static.Party_UltmtCdtr ..|> ISO20022.Edges2
    class ISO20022.Static.Party_UltmtDbtr {
        # PrvtId  : ISO20022.Static.PersonIdentification
        # OrgId  : ISO20022.Static.OrganisationIdentification
        + CreditTransferTransaction_Cube () : ISO20022.Cube.CreditTransferTransaction_Cube
        + LEI () : String
        + LegalEntity () : ISO20022.Static.LegalEntity
        + LegalEntityName () : String
        + AnyBIC () : String
        + Bank () : ISO20022.Static.Bank
        + BankName () : String
        + Validation () : String
    }
    ISO20022.Static.Party_UltmtDbtr ..|> ISO20022.Edges
    ISO20022.Static.Party_UltmtDbtr ..|> ISO20022.Edges2
```
> The tables below contain descriptions of the members of each Element. 
> The first column indicates the type of the member:
> A ‘#’ indicates that the field is a key to the element, and a ‘+’ indicates that the field is a value.
> The ‘*’ column contains a description for the element member.  
> The ‘@’ column contains any properties for the member.
> The ‘=’ column contains calculated values; or in the case of an enum, the serialized value.

---

## View ISO20022.Edge_
An additional edge helper for ISO20022.Edges

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|TypeName|String||||
|+|Name|String||||

---

## View ISO20022.Edges
Bidirectional Edge, implemented with two ISO20022.Edges

| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|FromTypeName|String||||
|#|ToTypeName|String||||
|+|Name|String||||

---

## View ISO20022.Edges2


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|From|Hiperspace.Node||||
|#|To|Hiperspace.Node||||
|#|FromTypeName|String||||
|#|ToTypeName|String||||
|+|Name|String||||

---

## ReferenceEntityImpl ISO20022.Static.Account


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|IBAN|String||||
|+|Name|String||||
|+|External_Reference|String||||
|+|External_Node|Hiperspace.Node||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.Bank


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|AnyBIC|String||||
|+|Name|String||||
|+|External_Reference|String||||
|+|Parent|ISO20022.Static.Bank||||
|+|External_Node|Hiperspace.Node||||
|+|Branches|ISO20022.Static.Bank||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.CashAccount_CdtrAcct


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||||
|#|Nm|String||||
|#|Ccy|String||||
|#|Tp|ISO20022.Static.CashAccountType||||
|#|Id|ISO20022.Static.AccountIdentification||||
|+|CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube||||
|+|Account|ISO20022.Static.Account||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.CashAccount_ChrgsAcct


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||||
|#|Nm|String||||
|#|Ccy|String||||
|#|Tp|ISO20022.Static.CashAccountType||||
|#|Id|ISO20022.Static.AccountIdentification||||
|+|CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube||||
|+|Account|ISO20022.Static.Account||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.CashAccount_DbtrAcct


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|Prxy|ISO20022.Static.ProxyAccountIdentification||||
|#|Nm|String||||
|#|Ccy|String||||
|#|Tp|ISO20022.Static.CashAccountType||||
|#|Id|ISO20022.Static.AccountIdentification||||
|+|CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube||||
|+|Account|ISO20022.Static.Account||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.LegalEntity


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|LEI|String||||
|+|Name|String||||
|+|External_Reference|String||||
|+|Parent|ISO20022.Static.LegalEntity||||
|+|External_Node|Hiperspace.Node||||
|+|Parts|ISO20022.Static.LegalEntity||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.Party


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||||
|#|OrgId|ISO20022.Static.OrganisationIdentification||||
|+|LEI|String||||
|+|LegalEntity|ISO20022.Static.LegalEntity||||
|+|LegalEntityName|String||||
|+|AnyBIC|String||||
|+|Bank|ISO20022.Static.Bank||||
|+|BankName|String||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.Party_Cdtr


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||||
|#|OrgId|ISO20022.Static.OrganisationIdentification||||
|+|CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube||||
|+|LEI|String||||
|+|LegalEntity|ISO20022.Static.LegalEntity||||
|+|LegalEntityName|String||||
|+|AnyBIC|String||||
|+|Bank|ISO20022.Static.Bank||||
|+|BankName|String||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.Party_Dbtr


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||||
|#|OrgId|ISO20022.Static.OrganisationIdentification||||
|+|CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube||||
|+|LEI|String||||
|+|LegalEntity|ISO20022.Static.LegalEntity||||
|+|LegalEntityName|String||||
|+|AnyBIC|String||||
|+|Bank|ISO20022.Static.Bank||||
|+|BankName|String||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.Party_UltmtCdtr


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||||
|#|OrgId|ISO20022.Static.OrganisationIdentification||||
|+|LEI|String||||
|+|LegalEntity|ISO20022.Static.LegalEntity||||
|+|LegalEntityName|String||||
|+|AnyBIC|String||||
|+|Bank|ISO20022.Static.Bank||||
|+|BankName|String||||
|+|Validation|String||||

---

## ReferenceEntityImpl ISO20022.Static.Party_UltmtDbtr


| |Name|Type|*|@|=|
|-|-|-|-|-|-|
|#|PrvtId|ISO20022.Static.PersonIdentification||||
|#|OrgId|ISO20022.Static.OrganisationIdentification||||
|+|CreditTransferTransaction_Cube|ISO20022.Cube.CreditTransferTransaction_Cube||||
|+|LEI|String||||
|+|LegalEntity|ISO20022.Static.LegalEntity||||
|+|LegalEntityName|String||||
|+|AnyBIC|String||||
|+|Bank|ISO20022.Static.Bank||||
|+|BankName|String||||
|+|Validation|String||||

